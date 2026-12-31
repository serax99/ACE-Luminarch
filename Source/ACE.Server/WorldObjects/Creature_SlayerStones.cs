using System.Collections.Generic;
using System.Linq;

using ACE.Common;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Factories;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: slayer stones. See Luminarch/SLAYER-STONES.md
    partial class Creature
    {
        /// <summary>
        /// The tier of our own creatures, 1 to 10, for the cores they drop
        /// </summary>
        public int? CreatureTier => GetProperty(PropertyInt.CreatureTier);

        /// <summary>
        /// Makes this a boss that gives essences of its kind
        /// </summary>
        public bool GivesEssences => GetProperty(PropertyBool.GivesEssences) ?? false;

        /// <returns>The core this creature drops this time, or null for none</returns>
        private WorldObject CreateCore()
        {
            if (CreatureTier is not (>= 1 and <= SlayerStones.HighestTier) || ThreadSafeRandom.Next(0.0f, 1.0f) >= PropertyManager.GetDouble("slayer_core_chance").Item)
                return null;

            return WorldObjectFactory.CreateNewWorldObject(SlayerStones.GetCore(CreatureTier.Value));
        }

        /// <summary>
        /// Everybody who has hurt the boss gets essences, themselves or with a summoned creature
        /// </summary>
        private void OnDeath_GiveEssences()
        {
            if (!GivesEssences || CreatureTier is not (>= 1 and <= SlayerStones.HighestTier) || CreatureType is not { } kind || !SlayerStones.Kinds.Contains(kind))
                return;

            var done = new HashSet<ObjectGuid>();

            foreach (var damager in DamageHistory.TotalDamage.Values)
            {
                if (damager.TotalDamage > 0 && (damager.TryGetAttacker() as Player ?? damager.TryGetPetOwner()) is { } player && done.Add(player.Guid))
                    player.GiveEssences(this, CreatureTier.Value, kind);
            }
        }
    }
}
