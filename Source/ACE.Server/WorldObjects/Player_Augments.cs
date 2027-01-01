using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network.GameEvent.Events;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: augmentations. See Luminarch/AUGMENTATIONS.md
    partial class Player
    {
        public long GetAugments(Augment augment) => GetProperty(Augments.GetProperty(augment)) ?? 0;

        /// <returns>The number the character has, times the effect that is set for it</returns>
        public double GetAugmentPoints(Augment augment)
        {
            var count = GetAugments(augment);

            return count > 0 ? Math.Min(count, Augments.HighestMax) * (Augments.GetTerms(augment)?.Effect ?? 1) : 0;
        }

        public override float GetAugmentDamage(CombatType combatType) => (float)GetAugmentPoints(combatType == CombatType.Missile ? Augment.Missile : Augment.Melee);

        public override uint GetAugmentDefense(CombatType combatType) => (uint)GetAugmentPoints(combatType switch
        {
            CombatType.Magic => Augment.MagicDefense,
            CombatType.Missile => Augment.MissileDefense,
            _ => Augment.MeleeDefense,
        });

        /// <summary>
        /// The damage added to each hit of a spell, or the change to a vital
        /// </summary>
        public int GetAugmentSpellPower(MagicSchool school) => school switch
        {
            MagicSchool.WarMagic => (int)GetAugmentPoints(Augment.War),
            MagicSchool.VoidMagic => (int)GetAugmentPoints(Augment.Void),
            MagicSchool.LifeMagic => (int)GetAugmentPoints(Augment.Life),
            _ => 0,
        };

        /// <returns>The strength of an enchantment this player casts, from the strength without augmentations</returns>
        public float GetAugmentedStrength(Spell spell, float value)
        {
            if (spell.IsFellowshipSpell || spell.IsDamageOverTime || Augments.GetForEnchantments(spell.School) is not Augment augment)
                return value;

            return Augments.GetStrength(spell.School, spell.StatModType, spell.StatModKey, spell.IsBeneficial, spell.IsSelfTargeted, value, GetAugmentPoints(augment),
                PropertyManager.GetDouble("aug_aura_rate").Item);
        }

        /// <summary>
        /// How much longer spells last: 20% for each of ACE's augmentations, and 5% for each of ours
        /// </summary>
        public float SpellDurationBonus => AugmentationIncreasedSpellDuration * 0.2f + (float)(GetAugmentPoints(Augment.Duration) * 0.05);

        /// <returns>What it costs now, or null if the character can't have that many</returns>
        public AugmentPrice GetAugmentPrice(Augment augment, int amount)
        {
            var price = Augments.GetPrice(Augments.GetTerms(augment), GetAugments(augment), amount);

            return price == null || PropertyManager.GetBool("aug_gems").Item ? price : price with { Gems = 0 };
        }

        public static string Describe(AugmentPrice price, int levels = 1)
        {
            var parts = new List<string>();

            if (CountGems(price, levels) is > 0 and var gems)
                parts.Add($"{gems:N0} {(gems == 1 ? "gem" : "gems")}");
            if (price.Luminance > 0)
                parts.Add($"{price.Luminance:N0} luminance");
            if (price.Radiance > 0)
                parts.Add($"{price.Radiance:N0} Radiance");

            return parts.Count switch { 0 => "nothing", 1 => parts[0], _ => $"{string.Join(", ", parts.SkipLast(1))} and {parts[^1]}" };
        }

        /// <returns>How many gems of a size pay for a price. A gem of 10 levels counts as 10 gems</returns>
        private static int CountGems(AugmentPrice price, int levels) => (int)(((long)price.Gems + levels - 1) / levels);

        /// <returns>What the player doesn't have enough of, or null</returns>
        private string GetMissingFor(Augment augment, int levels, AugmentPrice price)
        {
            var missing = new List<string>();

            // without a price in gems, the number of levels doesn't have to be the size of one
            if (CountGems(price, levels) is > 0 and var gems && gems - GetNumInventoryItemsOfWCID(Augments.GetGem(augment, levels)) is > 0 and var noGems)
                missing.Add($"{noGems:N0} more of these gems");
            if (price.Luminance - (GetSpendableLuminance() ?? 0) is > 0 and var noLuminance)
                missing.Add($"{noLuminance:N0} more luminance");
            if (price.Radiance > 0 && price.Radiance - GetBanked(Bank.Radiance) is > 0 and var noRadiance)
                missing.Add($"{noRadiance:N0} more Radiance");

            return missing.Count > 0 ? $"You need {string.Join(" and ", missing)}." : null;
        }

        /// <summary>
        /// Shows what it costs, and asks before taking that. If something is missing, shows what
        /// </summary>
        public void AskToRaiseAugment(Augment augment, int levels)
        {
            if (!PropertyManager.GetBool("aug_command").Item)
            {
                ShowAboutAugments("Raising augmentations is turned off on this server.");
                return;
            }

            var owned = GetAugments(augment);

            if (GetAugmentPrice(augment, levels) is not { } price)
            {
                var room = (Augments.GetTerms(augment)?.Max ?? 0) - owned;

                ShowAboutAugments(room > 0 ? $"You have {owned:N0} {augment} augmentations, and only {room:N0} more are possible. Use a smaller gem." : $"You can't have more {augment} augmentations. You have {owned:N0}.");
                return;
            }

            var text = $"Raise {augment} from {owned:N0} to {owned + levels:N0}\n\nCost: {Describe(price, levels)}";

            if (GetMissingFor(augment, levels, price) is { } missing)
                ShowAboutAugments($"{text}\n\n{missing}");
            else if (!ConfirmationManager.EnqueueSend(new Confirmation_Custom(Guid, () => RaiseAugment(augment, levels, price)), $"{text}\n\nDo you want to pay that?"))
                SendWeenieError(WeenieError.ConfirmationInProgress);
        }

        /// <summary>
        /// Called when the player has agreed to the price
        /// </summary>
        private void RaiseAugment(Augment augment, int levels, AugmentPrice price)
        {
            if (IsBusy || Teleporting || IsLoggingOut || IsDead || IsTrading || TradeTransferInProgress)
            {
                TellAboutAugments("You are too busy to do that.");
                return;
            }

            if (!PropertyManager.GetBool("aug_command").Item || GetAugmentPrice(augment, levels) != price || GetMissingFor(augment, levels, price) != null)
            {
                TellAboutAugments("Something has changed in the meantime. Try again.");
                return;
            }

            // what the character carries first, and the rest from the bank
            var carried = Math.Min(price.Luminance, AvailableLuminance ?? 0);
            var changes = new List<BankChange>();

            if (price.Luminance > carried)
                changes.Add(new BankChange(BankAccountId, Bank.Luminance, carried - price.Luminance, $"{levels} x {augment}"));
            if (price.Radiance > 0)
                changes.Add(new BankChange(BankAccountId, Bank.Radiance, -price.Radiance, $"{levels} x {augment}"));

            if (changes.Count > 0 && Bank.Apply("augment", Name, changes.ToArray()) != BankResult.Ok)
            {
                TellAboutAugments("The bank is closed at the moment.");
                return;
            }

            if (carried > 0)
                SpendLuminance(carried);

            if (price.Gems > 0 && !TakeAugmentGems(augment, levels, price))
                return;

            var count = GetAugments(augment) + levels;

            SetProperty(Augments.GetProperty(augment), count);
            SaveBiotaToDatabase();

            Session.Network.EnqueueSend(new GameMessageSound(Guid, Sound.RaiseTrait));
            Session.Network.EnqueueSend(new GameMessageSystemChat($"You now have {count:N0} {augment} {(count == 1 ? "augmentation" : "augmentations")}! You paid {Describe(price, levels)}.", ChatMessageType.Advancement));
            Achievements.CountCharacter(this);
        }

        private bool TakeAugmentGems(Augment augment, int levels, AugmentPrice price)
        {
            var left = CountGems(price, levels);

            // small stacks first, so that fewer are left
            foreach (var stack in GetInventoryItemsOfWCID(Augments.GetGem(augment, levels)).OrderBy(s => s.StackSize ?? 1).ToList())
            {
                var taken = Math.Min(left, stack.StackSize ?? 1);
                var isPart = taken < (stack.StackSize ?? 1);

                if (left == 0 || !TryConsumeFromInventoryWithNetworking(stack, taken))
                    break;

                // otherwise it would only be saved with the player, some minutes later
                if (isPart)
                    stack.SaveBiotaToDatabase();

                left -= taken;
            }

            if (left > 0)
            {
                log.LogError("[AUGMENT] {Name} has paid, but {Left} of {Gems} gems for {Amount} x {Augment} couldn't be taken", Name, left, CountGems(price, levels), levels, augment);
                TellAboutAugments("That didn't work. Tell an admin if gems are missing.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// A window in the middle of the screen, with a button to close it
        /// </summary>
        private void ShowAboutAugments(string text) => Session.Network.EnqueueSend(new GameEventPopupString(Session, text));

        private void TellAboutAugments(string text) => Session.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));
    }
}
