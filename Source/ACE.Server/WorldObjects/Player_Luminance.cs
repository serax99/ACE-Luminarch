using System;

using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    partial class Player
    {
        /// <summary>
        /// Applies luminance modifiers before adding luminance
        /// </summary>
        public void EarnLuminance(long amount, XpType xpType, ShareType shareType = ShareType.All)
        {
            if (IsOlthoiPlayer)
                return;

            // following the same model as Player_Xp
            var questModifier = PropertyManager.GetDouble("quest_lum_modifier").Item;
            var modifier = PropertyManager.GetDouble("luminance_modifier").Item;
            if (xpType == XpType.Quest)
                modifier *= questModifier;

            if (TryShareBeforeBonuses(amount * modifier, xpType, shareType, true)) // Luminarch: fellowships
                return;

            // should this be passed upstream to fellowship?
            var enchantment = GetXPAndLuminanceModifier(xpType);

            var m_amount = (long)Math.Round(amount * enchantment * modifier * GetQuestBonusModifier() * GetEnlightenmentModifier()); // Luminarch: quest bonus, enlightenment

            GrantLuminance(m_amount, xpType, shareType);
        }

        /// <summary>
        /// Directly grants luminance to the player, without any additional luminance modifiers
        /// </summary>
        public void GrantLuminance(long amount, XpType xpType, ShareType shareType = ShareType.All)
        {
            if (IsOlthoiPlayer)
                return;

            if (Fellowship != null && Fellowship.ShareXP && shareType.HasFlag(ShareType.Fellowship))
            {
                // this will divy up the luminance, and re-call this function
                // with ShareType.Fellowship removed
                Fellowship.SplitLuminance((ulong)amount, xpType, shareType, this);
            }
            else
                AddLuminance(amount, xpType);
        }

        private void AddLuminance(long amount, XpType xpType)
        {
            var available = AvailableLuminance ?? 0;
            var maximum = MaximumLuminance ?? 0;

            var isBanked = maximum > 0 && amount > 0 && TryBankLuminance(amount, xpType); // Luminarch: bank

            if (available == maximum && !isBanked) // Luminarch: bank
                return;

            // this is similar to Player_Xp.UpdateXpAndLevel()

            var remaining = maximum - available;

            var addAmount = isBanked ? amount : Math.Min(amount, remaining); // Luminarch: bank

            if (!isBanked) AvailableLuminance = available + addAmount; // Luminarch: bank
            if (xpType != XpType.Admin) Achievements.Add(this, Achievements.Luminance, addAmount); // Luminarch: achievements

            if (xpType == XpType.Quest)
                Session.Network.EnqueueSend(new GameMessageSystemChat($"You've earned {amount:N0} Luminance.", ChatMessageType.Broadcast));

            UpdateLuminance();
        }

        /// <summary>
        /// Spends the amount of luminance specified, deducting it from available luminance
        /// </summary>
        public bool SpendLuminance(long amount)
        {
            return PayLuminance(amount); // Luminarch: bank
        }

        /// <summary>
        /// Sends network message to update luminance
        /// </summary>
        private void UpdateLuminance()
        {
            Session.Network.EnqueueSend(new GameMessagePrivateUpdatePropertyInt64(this, PropertyInt64.AvailableLuminance, AvailableLuminance ?? 0));
        }
    }
}
