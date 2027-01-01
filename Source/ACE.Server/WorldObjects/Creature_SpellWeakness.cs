using System;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: spell damage. See Luminarch/SPELL-DAMAGE.md
    partial class Creature
    {
        private static readonly DamageType[] VulnerabilityTypes =
            [DamageType.Slash, DamageType.Pierce, DamageType.Bludgeon, DamageType.Cold, DamageType.Fire, DamageType.Acid, DamageType.Electric];

        /// <summary>
        /// What Imperil and vulnerabilities on this monster multiply the damage of a player's war or void spell by,
        /// besides what the original game has. 1 for players
        /// </summary>
        /// <param name="rending">What the caster's rending has multiplied it by already</param>
        public float GetSpellWeaknessMod(DamageType damageType, float rending = 1.0f)
        {
            if (this is Player)
                return 1.0f;

            var mod = GetImperilSpellMod(GetAverageArmor(damageType), EnchantmentManager.GetBodyArmorMod(false), PropertyManager.GetDouble("spell_imperil_share").Item);

            if (damageType == DamageType.Nether)
                mod *= GetNetherWeaknessMod(rending);

            return mod;
        }

        /// <summary>
        /// The original game has no vulnerability to nether, so a part of the strongest other one counts. For void spells and weapons that do nether damage
        /// </summary>
        /// <param name="rending">What rending has multiplied the damage by already</param>
        public float GetNetherWeaknessMod(float rending) =>
            GetStronger(GetShare(VulnerabilityTypes.Max(EnchantmentManager.GetVulnerabilityResistanceMod), PropertyManager.GetDouble("void_vulnerability_share").Item), rending);

        /// <summary>
        /// How much of this creature's armor counts against a weapon. The original game has no weapons that do nether damage, and its monsters
        /// have all of their armor against it. So a player's weapon meets the average of what they have against the other elements, but never more than all of it
        /// </summary>
        public double GetArmorModVsWeapon(DamageType damageType, Creature attacker) =>
            damageType == DamageType.Nether && attacker is Player && this is not Player ? Math.Min(1.0, VulnerabilityTypes.Average(GetArmorVsType)) : GetArmorVsType(damageType);

        /// <summary>
        /// The armor a weapon would meet, on average of all body parts
        /// </summary>
        private float GetAverageArmor(DamageType damageType)
        {
            if (Biota.PropertiesBodyPart is not { Count: > 0 } parts)
                return 0;

            return parts.Average(p =>
            {
                var part = new Creature_BodyPart(this, p);

                return part.GetEffectiveArmorVsType(damageType, part.GetArmorLayers(p.Key), null, null);
            });
        }

        /// <param name="armor">The armor with Imperil</param>
        /// <param name="imperil">What Imperil has changed it by, below 0</param>
        /// <returns>How many times more damage a weapon does because of Imperil, or the part of that which share says</returns>
        public static float GetImperilSpellMod(float armor, float imperil, double share)
        {
            if (imperil >= 0)
                return 1.0f;

            return GetShare(SkillFormula.CalcArmorMod(armor) / SkillFormula.CalcArmorMod(armor - imperil), share);
        }

        /// <summary>
        /// As for the other elements, only the stronger one of a vulnerability and rending counts
        /// </summary>
        /// <returns>What is missing from rending to the vulnerability, or 1 if rending is stronger</returns>
        public static float GetStronger(float vulnerability, float rending) => Math.Max(1.0f, vulnerability / Math.Max(1.0f, rending));

        /// <returns>3 with a share of 0.5 is 2, as half of what it adds counts</returns>
        public static float GetShare(float mod, double share) => 1.0f + Math.Max(0, mod - 1.0f) * (float)Math.Max(0, share);
    }
}
