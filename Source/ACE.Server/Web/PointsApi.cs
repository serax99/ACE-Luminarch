using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Server.Managers;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. What the editor of the quest points gets and sends. Only for admins. See Luminarch/WEBSITE.md
    /// </summary>
    public static class PointsApi
    {
        public const string Path = "/api/points";

        /// <summary>
        /// Quests with many steps are larger than anything that players send
        /// </summary>
        public const int MaxSize = 65536;

        private const int MaxFound = 30;

        private static readonly ILogger log = LogManager.GetLogger(typeof(PointsApi));

        private record SaveRequest(string Version, string Name, QuestPoints.Quest Quest);
        private record TypesRequest(string Version, Dictionary<string, int> Points);
        private record UndoRequest(string Version);

        /// <param name="Id">For a flag, its name</param>
        /// <param name="Ids">Weenies that are the same for players</param>
        /// <param name="Takes">For an NPC, the items it takes</param>
        public record Found(string Name, string Hint, string Id = null, IReadOnlyList<uint> Ids = null, IReadOnlyList<Found> Takes = null);

        /// <param name="forAdmin">Runs it for an admin, and turns everybody else away</param>
        public static void Map(WebApplication site, Func<HttpContext, Func<WebUser, Task<IResult>>, Task<IResult>> forAdmin)
        {
            site.MapGet(Path, (Delegate)((HttpContext context) => forAdmin(context, _ => Task.FromResult(Get()))));

            site.MapPost($"{Path}save", (HttpContext context, SaveRequest request) => forAdmin(context, user => Task.FromResult(Change(user, request.Quest?.Name ?? $"{request.Name} removed", e => e.SetQuest(request.Version, request.Name, request.Quest), request.Quest))));
            site.MapPost($"{Path}types", (HttpContext context, TypesRequest request) => forAdmin(context, user => Task.FromResult(Change(user, "what the types are worth", e => e.SetPoints(request.Version, request.Points)))));
            site.MapPost($"{Path}undo", (HttpContext context, UndoRequest request) => forAdmin(context, user => Task.FromResult(Change(user, "back to before the last change", e => e.Undo(request.Version)))));

            site.MapGet($"{Path}find", (HttpContext context, string kind, string q) => forAdmin(context, async _ =>
            {
                var places = await WorldPlacesLoader.Start();

                return Results.Json(new { ok = true, found = Find(places, kind, q ?? "") });
            }));
        }

        private static IResult Get()
        {
            try
            {
                var (version, list, undo) = QuestBonus.Editor.Get();

                return Results.Json(new
                {
                    ok = true,
                    version,
                    undo,
                    points = list.Points,
                    quests = list.Quests,
                    enabled = PropertyManager.GetBool("quest_bonus_enabled").Item,
                    perPoint = PropertyManager.GetDouble("quest_bonus_per_point").Item,
                    max = PropertyManager.GetDouble("quest_bonus_max").Item,
                });
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                return Results.Json(new { ok = false, text = $"The list can't be read: {ex.Message}" });
            }
        }

        private static IResult Change(WebUser user, string what, Func<QuestPointsEditor, string> change, QuestPoints.Quest quest = null)
        {
            if (change(QuestBonus.Editor) is { } error)
                return Results.Json(new { ok = false, text = error });

            log.LogInformation("[WEB] {Character} changed the quest points: {What}", user.Character, what);

            return Results.Json(new { ok = true, text = "Saved. Everybody's points are counted again.", warnings = quest == null ? [] : GetWarnings(quest) });
        }

        /// <summary>
        /// What is allowed, but probably a mistake
        /// </summary>
        private static List<string> GetWarnings(QuestPoints.Quest quest)
        {
            var ids = quest.Steps.Select(s => s.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var warnings = QuestTurnIn.Check(QuestBonus.List).Where(p => ids.Any(id => p.StartsWith($"{id}: ", StringComparison.OrdinalIgnoreCase))).ToList();

            if (WorldPlacesLoader.Start() is { IsCompletedSuccessfully: true } places)
                warnings.AddRange(quest.Steps.Where(s => !s.Item.HasValue && !s.Pickup.HasValue && !places.Result.Flags.ContainsKey(s.Id)).Select(s => $"{s.Id}: nothing in the world gives this flag, as far as the website knows."));

            return warnings;
        }

        internal static List<Found> Find(WorldPlacesLoader.Places places, string kind, string search)
        {
            var words = search.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (words.Length == 0)
                return [];

            bool Has(string text) => words.All(w => text.Contains(w, StringComparison.OrdinalIgnoreCase));

            var found = kind switch
            {
                "flag" => places.Flags.Where(f => QuestBonus.List?.Find(f.Key) == null && Has($"{f.Key} {f.Value}")).Select(f => new Found(f.Key, f.Value, Id: f.Key)),
                "item" when places.Items != null => places.Items.Entries.Values.Where(e => places.Items.Has(e.Name) && Has(e.Name)).Select(e => new Found(e.Name, $"{e.Category}, {e.Id}", Ids: [e.Id])),
                "npc" when places.Npcs != null => places.Npcs.Npcs.Values.Where(n => Has(n.Name)).SelectMany(n => n.Variants.Select(v => new Found(n.Name, v.At, Ids: v.Ids, Takes: v.Takes.Select(i => new Found(places.Items.Entries.GetValueOrDefault(i)?.Name ?? $"Item {i}", $"{i}", Ids: [i])).OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase).ToList()))),
                _ => []
            };

            return found.OrderBy(f => !f.Name.StartsWith(search.Trim(), StringComparison.OrdinalIgnoreCase)).ThenBy(f => f.Name, StringComparer.OrdinalIgnoreCase).Take(MaxFound).ToList();
        }
    }
}
