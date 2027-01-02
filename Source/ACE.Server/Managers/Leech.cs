using System;

using ACE.Entity.Enum;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: leech. Serpentine lets a weapon give back some of its damage as health. See Luminarch/TINKERING.md
    /// </summary>
    public static class Leech
    {
        /// <summary>
        /// Salvage that had no use in the original game. Ours has a recipe of our own
        /// </summary>
        public const uint Serpentine = 21075, Recipe = 4_500_002;

        /// <summary>
        /// What a wielder gets, compared with one who has trained Healing
        /// </summary>
        public static double GetStrength(SkillAdvancementClass healing, double untrained, double specialized) => healing switch
        {
            SkillAdvancementClass.Specialized => Math.Max(0, specialized),
            SkillAdvancementClass.Trained => 1,
            _ => Math.Max(0, untrained)
        };
    }

    /// <summary>
    /// How much health a player has got from leech lately, so that fast and strong weapons give no more than slow ones
    /// </summary>
    public sealed class LeechLimit
    {
        /// <summary>
        /// How many seconds of healing can be saved up. Enough for one slow spell or swing to give as much as many fast ones
        /// </summary>
        public const double SavedSeconds = 5;

        private double last = double.NegativeInfinity, allowed, owed;

        /// <param name="now">The time in seconds</param>
        /// <param name="damage">What the target really lost</param>
        /// <param name="share">How much of the damage is given back. 0.01 is one percent</param>
        /// <param name="perSecond">The most health in a second</param>
        /// <param name="missing">The health that the player lacks. Nothing is used up beyond it</param>
        /// <returns>The health to give. Less than a whole point is kept for the next hit</returns>
        public int Take(double now, double damage, double share, double perSecond, uint missing)
        {
            var most = Math.Max(0, perSecond) * SavedSeconds;

            allowed = Math.Min(most, allowed + Math.Clamp(now - last, 0, SavedSeconds) * Math.Max(0, perSecond));
            last = now;

            if (missing == 0)
            {
                owed = 0;
                return 0;
            }

            owed = Math.Min(allowed, owed + Math.Max(0, damage) * Math.Max(0, share));

            var health = (int)Math.Min(Math.Floor(owed), missing);

            owed -= health;
            allowed -= health;

            return health;
        }
    }
}
