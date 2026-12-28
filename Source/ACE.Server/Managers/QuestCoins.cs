using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Entity.Models;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: quest coins. Which rewards of NPCs come with Luminarch Coins. See Luminarch/AUGMENTATIONS.md
    /// </summary>
    public static class QuestCoins
    {
        /// <summary>
        /// The keys, coins and tokens that the original game rewards its later quests with
        /// </summary>
        public const string DefaultItems = "35383,38234,38236,38237,44240,48746-48750,48914,51558,51586,51648,51954,51963,52010,72048,72338,72474,72600,72628,72635,72669,72807,87168";

        /// <summary>
        /// The officers who trade ribbons, the armorsmiths who take society armor back, and the statue that pays for killed players. None of that is a quest
        /// </summary>
        public const string DefaultNotFrom = "38231-38233,38547-38573,80102";

        private static Tuple<string, List<(uint From, uint To)>> items, notFrom;

        /// <summary>
        /// The coins that come with something an NPC gives. If it gives several of the items at once, only the first counts
        /// </summary>
        public static int GetCoins(uint npc, PropertiesEmote set, PropertiesEmoteAction give)
        {
            var coins = PropertyManager.GetLong("coin_quest_reward").Item;

            if (coins <= 0)
                return 0;

            var wanted = GetRanges(ref items, PropertyManager.GetString("coin_quest_items").Item);
            var refused = GetRanges(ref notFrom, PropertyManager.GetString("coin_quest_not_from").Item);

            return IsRewarded(npc, set, give, wanted, refused) ? (int)Math.Min(coins, 1000) : 0;
        }

        public static bool IsRewarded(uint npc, PropertiesEmote set, PropertiesEmoteAction give, List<(uint From, uint To)> items, List<(uint From, uint To)> notFrom)
        {
            bool Counts(PropertiesEmoteAction a) => a.Type == (uint)EmoteType.Give && a.WeenieClassId is { } id && Contains(items, id);

            return Counts(give) && !Contains(notFrom, npc) && ReferenceEquals(set?.PropertiesEmoteAction.FirstOrDefault(Counts) ?? give, give);
        }

        public static bool Contains(List<(uint From, uint To)> ranges, uint id) => ranges.Any(r => id >= r.From && id <= r.To);

        private static List<(uint From, uint To)> GetRanges(ref Tuple<string, List<(uint From, uint To)>> known, string text)
        {
            var current = known;

            if (current == null || current.Item1 != text)
                known = current = Tuple.Create(text, Parse(text));

            return current.Item2;
        }

        /// <summary>
        /// Reads numbers and ranges, such as 5,10-12. What isn't one is left out
        /// </summary>
        public static List<(uint From, uint To)> Parse(string text)
        {
            var ranges = new List<(uint, uint)>();

            foreach (var part in (text ?? "").Split([',', ' '], StringSplitOptions.RemoveEmptyEntries))
            {
                var ends = part.Split('-');

                if (ends.Length <= 2 && uint.TryParse(ends[0], out var from) && uint.TryParse(ends[^1], out var to) && from <= to)
                    ranges.Add((from, to));
            }

            return ranges;
        }
    }
}
