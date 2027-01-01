using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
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

        public static string Describe(AugmentPrice price)
        {
            var parts = new List<string>();

            if (price.Gems > 0)
                parts.Add($"{price.Gems:N0} {(price.Gems == 1 ? "gem" : "gems")}");
            if (price.Luminance > 0)
                parts.Add($"{price.Luminance:N0} luminance");
            if (price.Radiance > 0)
                parts.Add($"{price.Radiance:N0} Radiance");

            return parts.Count switch { 0 => "nothing", 1 => parts[0], _ => $"{string.Join(", ", parts.SkipLast(1))} and {parts[^1]}" };
        }

        /// <returns>What the player doesn't have enough of, or null</returns>
        private string GetMissingFor(Augment augment, AugmentPrice price)
        {
            var missing = new List<string>();

            if (GetNumInventoryItemsOfWCID(Augments.GetGem(augment)) is var gems && gems < price.Gems)
                missing.Add($"You carry {gems:N0} of these gems.");
            if (GetSpendableLuminance() is var luminance && (luminance ?? 0) < price.Luminance)
                missing.Add($"You have {luminance ?? 0:N0} luminance.");
            if (GetBanked(Bank.Radiance) is var radiance && radiance < price.Radiance)
                missing.Add($"You have {radiance:N0} Radiance.");

            return missing.Count > 0 ? string.Join(' ', missing) : null;
        }

        /// <summary>
        /// Tells what it costs, and asks before taking that
        /// </summary>
        public void AskToRaiseAugment(Augment augment, int amount)
        {
            if (!PropertyManager.GetBool("aug_command").Item)
            {
                TellAboutAugments("Raising augmentations is turned off on this server.");
                return;
            }

            if (GetAugmentPrice(augment, amount) is not { } price)
            {
                TellAboutAugments($"You can't have that many {augment} augmentations.");
                return;
            }

            var text = $"{(amount == 1 ? $"Your next {augment} augmentation takes" : $"{amount:N0} more {augment} augmentations take")} {Describe(price)}.";

            if (GetMissingFor(augment, price) is { } missing)
                TellAboutAugments($"{text} {missing}");
            else if (!ConfirmationManager.EnqueueSend(new Confirmation_Custom(Guid, () => RaiseAugment(augment, amount, price)), $"{text} Do you want to pay that?"))
                SendWeenieError(WeenieError.ConfirmationInProgress);
        }

        /// <summary>
        /// Called when the player has agreed to the price
        /// </summary>
        private void RaiseAugment(Augment augment, int amount, AugmentPrice price)
        {
            if (IsBusy || Teleporting || IsLoggingOut || IsDead || IsTrading || TradeTransferInProgress)
            {
                TellAboutAugments("You are too busy to do that.");
                return;
            }

            if (!PropertyManager.GetBool("aug_command").Item || GetAugmentPrice(augment, amount) != price || GetMissingFor(augment, price) != null)
            {
                TellAboutAugments("Something has changed in the meantime. Try again.");
                return;
            }

            // what the character carries first, and the rest from the bank
            var carried = Math.Min(price.Luminance, AvailableLuminance ?? 0);
            var changes = new List<BankChange>();

            if (price.Luminance > carried)
                changes.Add(new BankChange(BankAccountId, Bank.Luminance, carried - price.Luminance, $"{amount} x {augment}"));
            if (price.Radiance > 0)
                changes.Add(new BankChange(BankAccountId, Bank.Radiance, -price.Radiance, $"{amount} x {augment}"));

            if (changes.Count > 0 && Bank.Apply("augment", Name, changes.ToArray()) != BankResult.Ok)
            {
                TellAboutAugments("The bank is closed at the moment.");
                return;
            }

            if (carried > 0)
                SpendLuminance(carried);

            if (price.Gems > 0 && !TakeAugmentGems(augment, amount, price))
                return;

            var count = GetAugments(augment) + amount;

            SetProperty(Augments.GetProperty(augment), count);
            SaveBiotaToDatabase();

            Session.Network.EnqueueSend(new GameMessageSound(Guid, Sound.RaiseTrait));
            Session.Network.EnqueueSend(new GameMessageSystemChat($"You now have {count:N0} {augment} {(count == 1 ? "augmentation" : "augmentations")}! You paid {Describe(price)}.", ChatMessageType.Advancement));
            Achievements.CountCharacter(this);
        }

        private bool TakeAugmentGems(Augment augment, int amount, AugmentPrice price)
        {
            var left = price.Gems;

            // small stacks first, so that fewer are left
            foreach (var stack in GetInventoryItemsOfWCID(Augments.GetGem(augment)).OrderBy(s => s.StackSize ?? 1).ToList())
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
                log.LogError("[AUGMENT] {Name} has paid, but {Left} of {Gems} gems for {Amount} x {Augment} couldn't be taken", Name, left, price.Gems, amount, augment);
                TellAboutAugments("That didn't work. Tell an admin if gems are missing.");
                return false;
            }

            return true;
        }

        private void TellAboutAugments(string text) => Session.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));
    }
}
