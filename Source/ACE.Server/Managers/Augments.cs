using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;

namespace ACE.Server.Managers
{
    public enum Augment
    {
        Creature,
        Item,
        Life,
        War,
        Void,
        Melee,
        Missile,
        Summon,
        MeleeDefense,
        MissileDefense,
        MagicDefense,
        Duration,
        Specialize,
    }

    /// <summary>
    /// Luminarch: augmentations. See Luminarch/AUGMENTATIONS.md<para />
    /// The prices of the augmentations that players buy with luminance, and what they do to spells
    /// </summary>
    public static class Augments
    {
        private static readonly ILogger log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static readonly Augment[] All = Enum.GetValues<Augment>();

        /// <summary>
        /// Keep all numbers in combat far below where they could overflow
        /// </summary>
        public const int HighestMax = 100_000;
        public const double HighestEffect = 100;

        /// <summary>
        /// In the order of <see cref="All"/>
        /// </summary>
        private static volatile AugmentTerms[] terms;

        /// <returns>The terms, or null if they can't be read at the moment</returns>
        public static AugmentTerms GetTerms(Augment augment)
        {
            try
            {
                return (terms ??= Load())[(int)augment];
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Could not read the augmentations");
                return null;
            }
        }

        private static AugmentTerms[] Load()
        {
            var rows = AugmentDatabase.GetTerms();

            // without a row, it can't be bought but keeps working
            return All.Select(a => rows.Find(r => r.Name == a.ToString()) ?? new AugmentTerms(a.ToString(), 0, 0, 0, 1)).ToArray();
        }

        public static void Save(AugmentTerms changed)
        {
            AugmentDatabase.Save(changed);
            terms = null;
        }

        /// <summary>
        /// The property that counts how many a character has
        /// </summary>
        public static PropertyInt64 GetProperty(Augment augment) => PropertyInt64.AugCreature + (ushort)augment;

        /// <summary>
        /// Returns the luminance for an amount, or null if the character can't have that many
        /// </summary>
        public static long? GetPrice(AugmentTerms terms, long owned, int amount)
        {
            if (terms == null || amount < 1 || owned + amount > terms.Max)
                return null;

            var price = (Int128)amount * terms.Cost + terms.Step * ((Int128)amount * owned + (Int128)amount * (amount - 1) / 2);

            return price <= long.MaxValue ? (long)price : null;
        }

        /// <summary>
        /// Finds a name, or the only one that starts with at least three letters
        /// </summary>
        public static Augment? Find(string text)
        {
            foreach (var augment in All)
                if (augment.ToString().Equals(text, StringComparison.OrdinalIgnoreCase))
                    return augment;

            var matches = text.Length < 3 ? [] : All.Where(a => a.ToString().StartsWith(text, StringComparison.OrdinalIgnoreCase)).ToList();

            return matches.Count == 1 ? matches[0] : null;
        }

        /// <summary>
        /// The augmentation for the enchantments of a school of magic
        /// </summary>
        public static Augment? GetForEnchantments(MagicSchool school) => school switch
        {
            MagicSchool.CreatureEnchantment => Augment.Creature,
            MagicSchool.ItemEnchantment => Augment.Item,
            MagicSchool.LifeMagic => Augment.Life,
            _ => null,
        };

        /// <summary>
        /// Returns the strength of an enchantment that a player casts.
        /// Spells on oneself get better, and harmful spells get worse for their target. Other spells for others stay the same.
        /// </summary>
        /// <param name="value">The strength without augmentations</param>
        /// <param name="points">The number of augmentations, times their effect</param>
        public static float GetStrength(MagicSchool school, EnchantmentTypeFlags type, uint key, bool beneficial, bool self, float value, double points)
        {
            if (points <= 0)
                return value;

            var isInt = type.HasFlag(EnchantmentTypeFlags.Int);
            var isFloat = type.HasFlag(EnchantmentTypeFlags.Float);

            switch (school)
            {
                // attributes and skills
                case MagicSchool.CreatureEnchantment when type.HasFlag(EnchantmentTypeFlags.Additive) && (self || !beneficial):
                    return value + (float)(beneficial ? points : -points);

                // armor and what protects it are cast on items, so nobody is the target
                case MagicSchool.ItemEnchantment when isInt && key == (uint)PropertyInt.ArmorLevel:
                    return value + (float)(beneficial ? points : -points);
                case MagicSchool.ItemEnchantment when isFloat && beneficial && (PropertyFloat)key is >= PropertyFloat.ArmorModVsSlash and <= PropertyFloat.ArmorModVsElectric or PropertyFloat.ArmorModVsNether:
                    return value + (float)(points * 0.01);

                // auras
                case MagicSchool.ItemEnchantment when isInt && beneficial && self && key == (uint)PropertyInt.WeaponAuraDamage:
                    return value + (float)(points * 0.5);
                case MagicSchool.ItemEnchantment when isInt && beneficial && self && key == (uint)PropertyInt.WeaponAuraSpeed:
                    return value - (float)points;
                case MagicSchool.ItemEnchantment when isFloat && beneficial && self:
                    return value + (float)((PropertyFloat)key switch
                    {
                        PropertyFloat.WeaponAuraElemental => points * 0.005,
                        PropertyFloat.WeaponAuraManaConv => points * 0.01,
                        PropertyFloat.WeaponAuraOffense or PropertyFloat.WeaponAuraDefense => GetAuraBonus(points),
                        _ => 0,
                    });

                case MagicSchool.LifeMagic when type.HasFlag(EnchantmentTypeFlags.BodyArmorValue) && (self || !beneficial):
                    return value + (float)(beneficial ? points : -points);
                case MagicSchool.LifeMagic when isFloat && (PropertyFloat)key is >= PropertyFloat.ResistSlash and <= PropertyFloat.ResistElectric:
                    if (!beneficial)
                        return value + (float)(points * 0.01);
                    return self ? Math.Max(Math.Min(value, 0.05f), value - (float)GetProtectionBonus(points)) : value;
                case MagicSchool.LifeMagic when isFloat && beneficial && self && (PropertyFloat)key is PropertyFloat.HealthRate or PropertyFloat.StaminaRate or PropertyFloat.ManaRate:
                    return value + (float)(points * 0.1);
            }

            return value;
        }

        /// <summary>
        /// 1% for each of the first 100. After that every 50 add less, down to 0.1% each
        /// </summary>
        public static double GetAuraBonus(double points)
        {
            var bonus = Math.Min(points, 100) * 0.01;
            var rate = 0.0075;

            for (var start = 100; points > start; start += 50, rate *= 0.75)
            {
                if (rate <= 0.001)
                    return bonus + (points - start) * 0.001;

                bonus += Math.Min(points - start, 50) * rate;
            }

            return bonus;
        }

        /// <summary>
        /// Comes ever closer to 25%, but never makes protection complete
        /// </summary>
        public static double GetProtectionBonus(double points) => 0.25 * (1 - Math.Pow(1 - 0.0034597, points));
    }
}
