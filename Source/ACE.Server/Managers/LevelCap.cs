using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.DatLoader;
using ACE.DatLoader.FileTypes;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: level cap. See Luminarch/LEVELS.md<para />
    /// Adds levels to the end of the level table that ACE reads from the game's files, and knows the experience for levels that need more than ACE can count.
    /// </summary>
    public static class LevelCap
    {
        private static readonly ILogger log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The last level in the game's files
        /// </summary>
        public const int RetailMaxLevel = 275;

        /// <summary>
        /// Keeps the table small when levels cost so little that the experience never runs out
        /// </summary>
        public const int HighestLevel = 100_000;

        /// <summary>
        /// The experience at which the table ends, just below what an Int128 holds
        /// </summary>
        private const double MaxExperience = 1e38;

        /// <summary>
        /// The experience needed for each level
        /// </summary>
        private static IReadOnlyList<Int128> levels;

        /// <summary>
        /// Called once, when the server starts and its settings are loaded
        /// </summary>
        public static void Initialize()
        {
            levels = Extend(DatManager.PortalDat.XpTable, PropertyManager.GetLong("max_level").Item, PropertyManager.GetDouble("level_xp_growth").Item, PropertyManager.GetLong("level_skill_credit_interval").Item);

            log.LogInformation("The highest level is {Level:N0}", levels.Count - 1);
        }

        /// <summary>
        /// Adds the levels to ACE's table and returns the experience for each level.
        /// In ACE's table, levels that need more than a long holds all have long.MaxValue.
        /// </summary>
        /// <param name="maxLevel">The highest level, or 0 for no limit</param>
        /// <param name="growth">How much more each level costs than the one before it: 0.01 is 1%</param>
        /// <param name="creditInterval">Gives a skill credit at each multiple of this level, or never at 0</param>
        public static List<Int128> Extend(XpTable xpTable, long maxLevel, double growth, long creditInterval)
        {
            var result = xpTable.CharacterLevelXPList.Take(RetailMaxLevel + 1).Select(x => (Int128)x).ToList();

            xpTable.CharacterLevelXPList.RemoveRange(result.Count, xpTable.CharacterLevelXPList.Count - result.Count);
            xpTable.CharacterLevelSkillCreditList.RemoveRange(result.Count, xpTable.CharacterLevelSkillCreditList.Count - result.Count);

            if (maxLevel <= 0 || maxLevel > HighestLevel)
                maxLevel = HighestLevel;

            if (!(growth > 0))
                growth = 0;

            var total = result[RetailMaxLevel];
            var cost = (double)(total - result[RetailMaxLevel - 1]);

            for (var level = RetailMaxLevel + 1; level <= maxLevel; level++)
            {
                cost *= 1 + growth;

                if (cost > MaxExperience - (double)total)
                    break;

                total += (Int128)Math.Round(cost);

                result.Add(total);
                xpTable.CharacterLevelXPList.Add((ulong)Int128.Min(total, long.MaxValue));
                xpTable.CharacterLevelSkillCreditList.Add(creditInterval > 0 && level % creditInterval == 0 ? 1u : 0u);
            }

            return result;
        }

        /// <summary>
        /// Returns the experience a character needs in total for a level
        /// </summary>
        public static Int128 GetExperience(int level)
        {
            return levels != null ? levels[level] : DatManager.PortalDat.XpTable.CharacterLevelXPList[level];
        }

        /// <summary>
        /// Returns the highest level that passes a level limit of an NPC. ACE's content uses 275, 999 and 9999 for "no limit".
        /// </summary>
        public static int GetHighestAllowed(int? max)
        {
            return max == null || max >= RetailMaxLevel ? int.MaxValue : max.Value;
        }

        /// <summary>
        /// Returns the skill credits from the levels after 275, up to this one
        /// </summary>
        public static int GetAddedSkillCredits(int level)
        {
            return (int)DatManager.PortalDat.XpTable.CharacterLevelSkillCreditList.Take(level + 1).Skip(RetailMaxLevel + 1).Sum(c => c);
        }
    }
}
