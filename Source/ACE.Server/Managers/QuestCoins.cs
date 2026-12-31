using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: quest coins. Which rewards of NPCs come with Luminarch Coins and Radiance. See Luminarch/AUGMENTATIONS.md and Luminarch/RADIANCE.md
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

        /// <summary>
        /// The egg hunt and the gift boxes for new characters, which give coins but aren't for high levels
        /// </summary>
        public const string DefaultNoRadianceFrom = "42977,87237-87248";

        private static Tuple<string, List<(uint From, uint To)>> items, notFrom, noRadianceFrom;

        /// <summary>
        /// The coins that come with something an NPC gives. If it gives several of the items at once, only the first counts
        /// </summary>
        public static int GetCoins(uint npc, PropertiesEmote set, PropertiesEmoteAction give)
        {
            var coins = PropertyManager.GetLong("coin_quest_reward").Item;

            if (coins <= 0)
                return 0;

            return IsRewarded(npc, set, give) ? (int)Math.Min(coins, 1000) : 0;
        }

        /// <summary>
        /// The Radiance that comes with something an NPC gives: with the same rewards as the coins, but only for high levels.
        /// Our own trophies have an amount of their own
        /// </summary>
        public static long GetRadiance(uint npc, int level, PropertiesEmote set, PropertiesEmoteAction give)
        {
            if (set?.WeenieClassId is { } trophy && DatabaseManager.World.GetCachedWeenie(trophy)?.GetProperty(PropertyFloat.RadianceAward) is { } own)
                return IsFirstGift(set, give) ? (long)own : 0;

            var radiance = PropertyManager.GetLong("radiance_quest_reward").Item;

            if (radiance <= 0 || level < PropertyManager.GetLong("radiance_quest_min_level").Item || !IsRewarded(npc, set, give))
                return 0;

            return Contains(GetRanges(ref noRadianceFrom, PropertyManager.GetString("radiance_quest_not_from").Item), npc) ? 0 : radiance;
        }

        private static bool IsRewarded(uint npc, PropertiesEmote set, PropertiesEmoteAction give)
        {
            return IsRewarded(npc, set, give, GetRanges(ref items, PropertyManager.GetString("coin_quest_items").Item), GetRanges(ref notFrom, PropertyManager.GetString("coin_quest_not_from").Item));
        }

        public static bool IsRewarded(uint npc, PropertiesEmote set, PropertiesEmoteAction give, List<(uint From, uint To)> items, List<(uint From, uint To)> notFrom)
        {
            bool Counts(PropertiesEmoteAction a) => a.Type == (uint)EmoteType.Give && a.WeenieClassId is { } id && Contains(items, id);

            return Counts(give) && !Contains(notFrom, npc) && ReferenceEquals(set?.PropertiesEmoteAction.FirstOrDefault(Counts) ?? give, give);
        }

        /// <summary>
        /// Is this the first thing that comes with a reward? Then what is given once comes with it
        /// </summary>
        public static bool IsFirstGift(PropertiesEmote set, PropertiesEmoteAction give) => ReferenceEquals(set.PropertiesEmoteAction.FirstOrDefault(a => a.Type == (uint)EmoteType.Give), give);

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
