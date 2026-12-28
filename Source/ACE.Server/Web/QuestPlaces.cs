using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Server.Managers;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: quest bonus. Which steps of quests can be done in a dungeon, or somewhere in the open. See Luminarch/QUEST-BONUS.md
    /// </summary>
    public class QuestPlaces
    {
        /// <param name="Quest">The names of the quest and the step, as the list can change</param>
        /// <param name="Hint">What to look for, if the name of the step doesn't say it. Empty if it does</param>
        public record Step(string Quest, string Id, string Hint);

        /// <summary>
        /// What can be had in more places than this belongs to none of them, such as the hides that all beasts of a kind carry
        /// </summary>
        public const int MostAreas = 20;

        private readonly Dictionary<WorldPlaces.Area, List<Step>> steps = new();
        private readonly WorldPlaces world;

        private QuestPlaces(WorldPlaces world) => this.world = world;

        /// <returns>What players call the dungeon, or null</returns>
        public string GetDungeonName(ushort block) => world.GetDungeonName(block);

        public bool IsDungeon(ushort block, bool indoors) => world.IsDungeon(block) || world.IsCave(block, indoors);

        /// <summary>
        /// The steps in a dungeon. In the open, those in the landblocks around it as well, so about 200 to 400 meters each way
        /// </summary>
        public List<Step> Get(ushort block, bool indoors)
        {
            if (IsDungeon(block, indoors))
                return steps.GetValueOrDefault(new(block, world.IsCave(block, indoors))) ?? [];

            var found = new List<Step>();

            foreach (var x in new[] { 0, -1, 1 })
                foreach (var y in new[] { 0, -1, 1 })
                    if ((block >> 8) + x is >= 0 and <= 0xFF and var east && (block & 0xFF) + y is >= 0 and <= 0xFF and var north && !world.IsDungeon((ushort)(east << 8 | north)))
                        found.AddRange(steps.GetValueOrDefault(new((ushort)(east << 8 | north), false)) ?? []);

            return found.DistinctBy(s => (s.Quest, s.Id)).ToList();
        }

        public static QuestPlaces From(QuestPoints list, WorldPlaces world)
        {
            var result = new QuestPlaces(world);

            foreach (var quest in list?.Quests ?? [])
            {
                var pickups = quest.Steps.SelectMany(s => world.GetFlagItems(s.Id).Concat(s.Pickup.HasValue ? [s.Pickup.Value] : [])).ToHashSet();

                foreach (var step in quest.Steps.Where(s => s.Worth > 0))
                {
                    var here = step.Npcs != null ? world.GetNpcs(step.Npcs, int.MaxValue) : step.Pickup.HasValue ? world.GetItem([step.Pickup.Value], int.MaxValue) : world.GetFlag(step.Id, int.MaxValue);
                    var brought = world.GetItem((step.Npcs != null ? step.GetItems() : world.GetHandIns(step.Id)).Where(i => !pickups.Contains(i)), int.MaxValue);

                    // the first hint for an area counts, so those who give the points come before what has to be brought to them
                    var sources = here.OrderBy(s => s.Item != "").Select(s => (Source: s, Hint: s.Item == "" ? "" : Describe(s, false))).Concat(brought.Select(s => (Source: s, Hint: Describe(s, true))));
                    var seen = new HashSet<WorldPlaces.Area>();

                    foreach (var (source, hint) in sources)
                    {
                        if (source.How is "sold" or "made" || source.Item != "" && source.Areas.Count > MostAreas)
                            continue;

                        foreach (var area in source.Areas.Where(seen.Add))
                        {
                            if (!result.steps.TryGetValue(area, out var known))
                                result.steps[area] = known = new();

                            known.Add(new(quest.Name, step.Id, hint));
                        }
                    }
                }
            }

            return result;
        }

        private static string Describe(WorldPlaces.Source source, bool isBrought)
        {
            var where = source.How switch
            {
                "chest" => $"in {source.Who}",
                "drop" => $"dropped by {source.Who}",
                "given" => $"from {source.Who}",
                _ => "",
            };

            if (isBrought || source.Part)
                return $"{source.Item} is here{(where == "" ? "" : ", " + where)}";

            return where;
        }
    }
}
