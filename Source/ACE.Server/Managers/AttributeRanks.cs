using System;
using System.Collections.Generic;
using System.Linq;

using ACE.DatLoader;
using ACE.Entity.Models;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: attributes. See Luminarch/ATTRIBUTES.md<para />
    /// The prices of ranks in attributes and vitals, also above the last rank in the game's files
    /// </summary>
    public static class AttributeRanks
    {
        /// <summary>
        /// The end if prices rise so slowly that they never become too large
        /// </summary>
        public const int HighestRank = 10_000;

        /// <summary>
        /// Prices end just below what an Int128 holds
        /// </summary>
        private const double MaxExperience = 1e38;

        /// <summary>
        /// Shown when a player has reached the last rank that the game client can raise something to
        /// </summary>
        public static string Hint => PropertyManager.GetBool("attr_command").Item ? ". Type /attr to go beyond it" : "";

        /// <summary>
        /// Returns the experience that a rank costs in total, or null if there is no such rank
        /// </summary>
        /// <param name="table">The total for each rank in the game's files</param>
        /// <param name="growth">How much the total rises with each rank after the table. 0.077 is 7.7%</param>
        public static Int128? GetTotal(IReadOnlyList<uint> table, long rank, double growth)
        {
            var last = table.Count - 1;

            if (rank <= last)
                return table[(int)rank];

            if (!(growth > 0) || rank > HighestRank)
                return null;

            var total = table[last] * Math.Pow(1 + growth, rank - last);

            // the second part keeps every rank from being free, however low the growth
            return total < MaxExperience ? (Int128)Math.Round(total) + (rank - last) : null;
        }

        /// <summary>
        /// Returns what it costs to raise something by an amount of ranks, or null if it can't be raised that far
        /// </summary>
        /// <param name="spent">The experience that ACE counted for it, which stops at the end of the table</param>
        /// <param name="maxRank">The highest rank, or 0 for no limit. Ranks in the table are always allowed</param>
        public static Int128? GetPrice(IReadOnlyList<uint> table, uint rank, uint spent, int amount, double growth, long maxRank)
        {
            var target = (long)rank + amount;

            if (amount < 1 || maxRank > 0 && target > Math.Max(maxRank, table.Count - 1))
                return null;

            var paid = rank < table.Count - 1 ? spent : GetTotal(table, rank, growth);

            return GetTotal(table, target, growth) - paid;
        }

        /// <summary>
        /// ACE calculates ranks from the experience it counted, so it finds no more than the end of the table
        /// </summary>
        public static int GetCorrectRank(int calculated, uint rank, IReadOnlyList<uint> table)
        {
            return calculated == table.Count - 1 && rank > calculated ? (int)rank : calculated;
        }

        /// <summary>
        /// Returns if ranks were bought that ACE didn't count the experience for
        /// </summary>
        public static bool HasRanksAboveTable(Biota biota)
        {
            var table = DatManager.PortalDat.XpTable;

            return biota.PropertiesAttribute?.Values.Any(a => a.LevelFromCP >= table.AttributeXpList.Count) == true
                || biota.PropertiesAttribute2nd?.Values.Any(v => v.LevelFromCP >= table.VitalXpList.Count) == true;
        }
    }
}
