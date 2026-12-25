using System;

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

            return Augments.GetStrength(spell.School, spell.StatModType, spell.StatModKey, spell.IsBeneficial, spell.IsSelfTargeted, value, GetAugmentPoints(augment));
        }

        /// <summary>
        /// How much longer spells last: 20% for each of ACE's augmentations, and 5% for each of ours
        /// </summary>
        public float SpellDurationBonus => AugmentationIncreasedSpellDuration * 0.2f + (float)(GetAugmentPoints(Augment.Duration) * 0.05);

        /// <summary>
        /// Called when the player has agreed to the price
        /// </summary>
        public void BuyAugments(Augment augment, int amount, long agreedPrice)
        {
            var owned = GetAugments(augment);

            if (!PropertyManager.GetBool("aug_command").Item || Augments.GetPrice(Augments.GetTerms(augment), owned, amount) != agreedPrice)
            {
                TellAboutAugments("The price has changed. Type /aug again.");
                return;
            }

            // what the character carries first, and the rest from the bank
            var carried = Math.Min(agreedPrice, AvailableLuminance ?? 0);

            if (agreedPrice > carried)
            {
                var result = Bank.Apply("augment", Name, new BankChange(BankAccountId, Bank.Luminance, carried - agreedPrice, $"{amount} x {augment}"));

                if (result != BankResult.Ok)
                {
                    TellAboutAugments(result == BankResult.TooLittle ? "You don't have enough luminance." : "The bank is closed at the moment.");
                    return;
                }
            }

            if (carried > 0)
                SpendLuminance(carried);

            SetProperty(Augments.GetProperty(augment), owned + amount);
            SaveBiotaToDatabase();

            Session.Network.EnqueueSend(new GameMessageSound(Guid, Sound.RaiseTrait));
            Session.Network.EnqueueSend(new GameMessageSystemChat($"You now have {owned + amount:N0} {augment} augmentations! You spent {agreedPrice:N0} luminance.", ChatMessageType.Advancement));
        }

        private void TellAboutAugments(string text) => Session.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));
    }
}
