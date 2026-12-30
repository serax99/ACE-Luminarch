using System;

using ACE.Entity.Enum;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: fellowships. See Luminarch/FELLOWSHIPS.md
    partial class Player
    {
        /// <summary>
        /// What multiplies the experience and luminance this player earns: spells and gear, the augmentation, the quest bonus and enlightenment
        /// </summary>
        public double GetOwnBonuses(XpType xpType) => GetXPAndLuminanceModifier(xpType) * GetQuestBonusModifier() * GetEnlightenmentModifier();

        /// <summary>
        /// Divides what this player has earned among the fellowship, and lets each member's own bonuses raise their share
        /// </summary>
        /// <param name="amount">Without this player's bonuses</param>
        /// <returns>False if it isn't shared, or is to be shared with this player's bonuses</returns>
        private bool TryShareBeforeBonuses(double amount, XpType xpType, ShareType shareType, bool isLuminance)
        {
            var fellowship = Fellowship;

            if (IsOlthoiPlayer || fellowship == null || !fellowship.ShareXP || !shareType.HasFlag(ShareType.Fellowship) || amount < 0 || !PropertyManager.GetBool("fellowship_own_bonuses").Item)
                return false;

            var rounded = (ulong)Math.Round(amount);

            if (isLuminance)
                fellowship.SplitLuminance(rounded, xpType, shareType, this, true);
            else
                fellowship.SplitXp(rounded, xpType, shareType, this, true);

            return true;
        }
    }
}
