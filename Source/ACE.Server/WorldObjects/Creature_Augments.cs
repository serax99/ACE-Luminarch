using System;

using ACE.Entity.Enum;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: augmentations. See Luminarch/AUGMENTATIONS.md
    partial class Creature
    {
        /// <summary>
        /// The damage that augmentations add to each hit, before anything multiplies it
        /// </summary>
        public virtual float GetAugmentDamage(CombatType combatType) => 0;

        /// <summary>
        /// What augmentations add to the defense against an attack
        /// </summary>
        public virtual uint GetAugmentDefense(CombatType combatType) => 0;
    }

    partial class CombatPet
    {
        private float augmentDamage;

        public override float GetAugmentDamage(CombatType combatType) => augmentDamage;

        /// <summary>
        /// Makes a new pet stronger, by the augmentations its owner has now
        /// </summary>
        private void ApplyAugments(Player owner)
        {
            var points = (uint)owner.GetAugmentPoints(Augment.Summon);

            if (points == 0)
                return;

            augmentDamage = points;

            foreach (var attribute in Attributes.Values)
                attribute.StartingValue += points;

            SetMaxVitals();
        }
    }
}
