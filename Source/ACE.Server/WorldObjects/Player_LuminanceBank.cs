using System;

using ACE.Entity.Enum;
using ACE.Server.Entity.Actions;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: bank. Luminance goes straight into the bank, and is paid from there. See Luminarch/BANK.md
    partial class Player
    {
        private bool CanBankLuminance => !IsOlthoiPlayer && PropertyManager.GetBool("luminance_to_bank").Item && !Bank.IsLocked(BankAccountId) && Bank.GetBalance(BankAccountId, Bank.Luminance) != null;

        /// <returns>False if the character has to carry it, as in the original game</returns>
        private bool TryBankLuminance(long amount, XpType xpType)
        {
            if (!CanBankLuminance)
                return false;

            // kills would fill the log
            return (xpType is XpType.Quest or XpType.Admin
                ? Bank.Apply(xpType.ToString().ToLowerInvariant(), Name, new BankChange(BankAccountId, Bank.Luminance, amount))
                : Bank.Earn(BankAccountId, Bank.Luminance, amount)) == BankResult.Ok;
        }

        /// <summary>
        /// What the player can pay with: what the character carries, and what is in the bank. null if the character never had any
        /// </summary>
        public long? GetSpendableLuminance()
        {
            var banked = IsOlthoiPlayer ? 0 : GetBanked(Bank.Luminance);

            return banked == 0 ? AvailableLuminance : (long)Int128.Min((Int128)banked + (AvailableLuminance ?? 0), long.MaxValue);
        }

        /// <summary>
        /// If the player has at least so much luminance. The NPCs of the original game also ask for no more than a character can carry, which means nothing here.
        /// </summary>
        public static bool IsLuminanceInRange(long luminance, long? min, long? max, long canCarry)
        {
            return luminance >= (min ?? long.MinValue) && (luminance <= (max ?? long.MaxValue) || max >= canCarry);
        }

        /// <summary>
        /// Pays with what the character carries first, and the rest from the bank
        /// </summary>
        private bool PayLuminance(long amount)
        {
            var carried = Math.Min(amount, AvailableLuminance ?? 0);

            if (amount > carried && (IsOlthoiPlayer || Bank.Apply("npc", Name, new BankChange(BankAccountId, Bank.Luminance, carried - amount)) != BankResult.Ok))
                return false;

            if (carried > 0)
            {
                AvailableLuminance -= carried;
                UpdateLuminance();
            }

            return true;
        }

        /// <summary>
        /// Puts what a character still carries from before into the bank. It waits until the client can show messages.
        /// </summary>
        private void BankLuminanceAfterLogin()
        {
            var chain = new ActionChain();
            chain.AddDelaySeconds(5);
            chain.AddAction(this, () =>
            {
                if (AvailableLuminance > 0 && CanBankLuminance && DepositLuminance() is > 0 and var amount)
                    Session?.Network.EnqueueSend(new GameMessageSystemChat($"Your {amount:N0} luminance is in your bank now. What you earn goes there too, and is paid from there. Type /bank to see it.", ChatMessageType.Broadcast));
            });
            chain.EnqueueChain();
        }
    }
}
