using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Managers;
using ACE.Server.WorldObjects;

namespace ACE.Server.Entity
{
    /// <summary>
    /// Luminarch: fellowships. What changes when a fellowship can have more than nine members. See Luminarch/FELLOWSHIPS.md
    /// </summary>
    public static class FellowshipRules
    {
        /// <summary>
        /// No setting allows more than this. Each change sends every member the whole list, so the cost grows with the square of the size.
        /// </summary>
        public const int SizeLimit = 100;

        /// <summary>
        /// The share of each member in a fellowship of nine, the largest that ACE has a number for
        /// </summary>
        private const double ShareOfNine = 0.3;

        /// <summary>
        /// The most members a fellowship can have. Lowering the setting removes nobody.
        /// </summary>
        public static int MaxSize => (int)Math.Clamp(PropertyManager.GetLong("fellowship_max_size").Item, 2, SizeLimit);

        /// <summary>
        /// The part of the experience that each of more than nine sharers gets, when it is shared evenly
        /// </summary>
        public static double GetLargeSharePercent(int sharers) => GetLargeSharePercent(sharers, PropertyManager.GetDouble("fellowship_max_total_share").Item);

        /// <summary>
        /// Everybody together gets at most maxTotal times the experience, however many they are. And nobody gets more than in a fellowship of nine.
        /// </summary>
        public static double GetLargeSharePercent(int sharers, double maxTotal) => Math.Min(ShareOfNine, Math.Max(1.0, maxTotal) / sharers);

        /// <summary>
        /// The members that experience is divided among
        /// </summary>
        public static List<Player> GetXpSharers(Fellowship fellowship, Player earner, XpType xpType)
        {
            var members = fellowship.GetFellowshipMembers().Values;

            if (!PropertyManager.GetBool("fellowship_count_in_range").Item)
                return members.ToList();

            return members.Where(m => m == earner || fellowship.GetDistanceScalar(earner, m, xpType) > 0).ToList();
        }

        /// <summary>
        /// The members that luminance is divided among. ACE then gives it only to those in range.
        /// </summary>
        public static List<Player> GetLuminanceSharers(Fellowship fellowship, Player earner)
        {
            return PropertyManager.GetBool("fellowship_count_in_range").Item
                ? fellowship.WithinRange(earner, true)
                : fellowship.GetFellowshipMembers().Values.ToList();
        }
    }
}
