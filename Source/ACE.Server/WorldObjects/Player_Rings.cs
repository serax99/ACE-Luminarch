using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Factories;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: ring spells. See Luminarch/RING-SPELLS.md
    partial class Player
    {
        /// <summary>
        /// Closer than this, a line of sight starts inside the monster and can't find it
        /// </summary>
        private const float RingTouch = 1.0f;

        /// <summary>
        /// Whether a spell of this kind hits every monster around a player once, instead of those that its projectiles meet
        /// </summary>
        public static bool IsAreaRing(Spell spell, ProjectileSpellType spellType)
        {
            return spellType == ProjectileSpellType.Ring && spell.School is (MagicSchool.WarMagic or MagicSchool.VoidMagic) && PropertyManager.GetBool("ring_area").Item;
        }

        /// <summary>
        /// Hits every monster around this player that they can see, once each
        /// </summary>
        public void HitRingArea(Spell spell, WorldObject target, WorldObject weapon, bool isWeaponSpell, bool fromProc)
        {
            // never enters the world. It only carries what the damage is calculated from
            if (WorldObjectFactory.CreateNewWorldObject(spell.Wcid) is not SpellProjectile ring)
                return;

            ring.Spell = spell;
            ring.SpellType = ProjectileSpellType.Ring;
            ring.HitsArea = true;
            ring.ProjectileSource = this;
            ring.ProjectileLauncher = weapon;
            ring.IsWeaponSpell = isWeaponSpell;
            ring.FromProc = fromProc;

            foreach (var creature in PhysicsObj.ObjMaint.GetVisibleObjectsValuesOfTypeCreature())
            {
                if (creature is Player || creature.IsDead || !CanDamage(creature) || !IsInRing(creature))
                    continue;

                // what goes off on a hit still does so only for the target, as with projectiles
                ring.ProjectileTarget = creature == target ? target : null;
                ring.OnCollideObject(creature);
            }

            ring.Destroy();
        }

        private bool IsInRing(Creature creature)
        {
            var distance = GetCylinderDistance(creature);

            return distance + PhysicsObj.GetPhysicsRadius() <= PropertyManager.GetDouble("ring_area_radius").Item && (distance < RingTouch || IsDirectVisible(creature));
        }
    }
}
