using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.DatLoader;
using ACE.DatLoader.FileTypes;
using ACE.Entity.Enum;
using ACE.Entity.Models;
using ACE.Server.Managers;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. What the editor of the achievements gets and sends. Only for admins. See Luminarch/WEBSITE.md
    /// </summary>
    public static partial class AchievementsApi
    {
        public const string Path = "/api/achievements";

        private const int MaxFound = 30;

        private static readonly ILogger log = LogManager.GetLogger(typeof(AchievementsApi));

        private record SaveRequest(string Version, List<string> Ranks, List<AchievementList.Achievement> Achievements, List<AchievementList.Milestone> Milestones);
        private record UndoRequest(string Version);

        /// <param name="forAdmin">Runs it for an admin, and turns everybody else away</param>
        public static void Map(WebApplication site, Func<HttpContext, Func<WebUser, Task<IResult>>, Task<IResult>> forAdmin)
        {
            site.MapGet($"{Path}edit", (Delegate)((HttpContext context) => forAdmin(context, _ => Task.FromResult(Get()))));
            site.MapPost($"{Path}save", (HttpContext context, SaveRequest request) => forAdmin(context, user => Task.FromResult(Change(user, "saved", e => e.Set(request.Version, request.Ranks, request.Achievements, request.Milestones)))));
            site.MapPost($"{Path}undo", (HttpContext context, UndoRequest request) => forAdmin(context, user => Task.FromResult(Change(user, "back to before the last change", e => e.Undo(request.Version)))));

            site.MapGet($"{Path}find", (HttpContext context, string kind, string q) => forAdmin(context, async _ => Results.Json(new
            {
                ok = true,
                found = kind == "title" ? FindTitles(q ?? "") : PointsApi.Find(await WorldPlacesLoader.Start(), "item", q ?? ""),
            })));
        }

        private static IResult Get()
        {
            try
            {
                var (version, list, undo) = Achievements.Editor.Get();
                var portals = AchievementDatabase.GetPortals().Select(p => p.Milestone).Concat(VariationDatabase.GetPortalsWithMilestone().Select(p => p.PortalMilestone));

                return Results.Json(new
                {
                    ok = true,
                    version,
                    undo,
                    ranks = list.Ranks,
                    achievements = list.All,
                    milestones = list.Milestones,
                    kinds = Achievements.Kinds,
                    currencies = Bank.GetCurrencies(),
                    // what the rewards are called, and how many portals ask for each milestone
                    items = list.All.SelectMany(a => a.Rewards ?? []).Concat(list.Milestones).SelectMany(r => r.Items ?? []).Select(i => i.Item).Distinct().ToDictionary(i => i, i => DatabaseManager.World.GetCachedWeenie(i)?.GetName() ?? $"Item {i}"),
                    portals = portals.GroupBy(p => p).ToDictionary(p => p.Key, p => p.Count()),
                    enabled = Achievements.IsEnabled,
                });
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                return Results.Json(new { ok = false, text = $"The list can't be read: {ex.Message}" });
            }
        }

        private static IResult Change(WebUser user, string what, Func<AchievementEditor, string> change)
        {
            if (change(Achievements.Editor) is { } error)
                return Results.Json(new { ok = false, text = error });

            log.LogInformation("[WEB] {Character} changed the achievements: {What}", user.Character, what);

            return Results.Json(new { ok = true, text = "Saved. It counts at once." });
        }

        [GeneratedRegex("(?<=[a-z])(?=[A-Z])")]
        private static partial Regex WordStart();

        /// <summary>
        /// The titles as the game client shows them, found like in Player.GetTitle. Those without a text there are left out
        /// </summary>
        private static readonly Lazy<List<PointsApi.Found>> titles = new(() =>
        {
            var all = Enum.GetValues<CharacterTitle>().Where(t => t != CharacterTitle.Invalid).Distinct();

            if (DatManager.LanguageDat == null)
                return all.Select(t => new PointsApi.Found(WordStart().Replace($"{t}", " "), $"{t}", Id: $"{t}")).ToList();

            var keys = DatManager.PortalDat.ReadFromDat<EnumMapper>(0x22000041).IdToStringMap;
            var texts = DatManager.LanguageDat.CharacterTitles.StringTableData.GroupBy(t => t.Id).ToDictionary(t => t.Key, t => t.First().Strings.FirstOrDefault()?.Trim());

            return all.Select(t => (Title: $"{t}", Text: keys.TryGetValue((uint)t, out var key) ? texts.GetValueOrDefault(SpellTable.ComputeHash(key)) : null))
                .Where(t => !string.IsNullOrEmpty(t.Text)).Select(t => new PointsApi.Found(t.Text, t.Title, Id: t.Title)).ToList();
        });

        /// <summary>
        /// The game client only knows these titles
        /// </summary>
        public static List<PointsApi.Found> FindTitles(string search)
        {
            var words = search.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (words.Length == 0)
                return [];

            return titles.Value.Where(t => words.All(w => t.Name.Contains(w, StringComparison.OrdinalIgnoreCase) || t.Id.Contains(w, StringComparison.OrdinalIgnoreCase)))
                .OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).Take(MaxFound).ToList();
        }
    }
}
