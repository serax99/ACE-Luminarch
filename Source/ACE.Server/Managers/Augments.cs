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

    /// <param name="Gems">Of the augmentation's own kind, in gems of one level</param>
    public record AugmentPrice(int Gems, long Luminance, long Radiance);

    /// <summary>
    /// Luminarch: augmentations. See Luminarch/AUGMENTATIONS.md<para />
    /// What the augmentations cost, and what they do to spells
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
        public const double HighestCurve = 3;

        /// <summary>
        /// How many levels the gems give, and the weenie of the first gem of each size. The others follow in the order of <see cref="All"/>
        /// </summary>
        public static readonly (int Levels, uint First)[] GemSizes = [(1, 4500101), (10, 4500131), (50, 4500151), (100, 4500171)];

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
            return All.Select(a => rows.Find(r => r.Name == a.ToString()) ?? new AugmentTerms(a.ToString(), 0, 1, 0, 1)).ToArray();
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
        /// Returns what an amount costs together, or null if the character can't have that many
        /// </summary>
        public static AugmentPrice GetPrice(AugmentTerms terms, long owned, int amount)
        {
            if (terms == null || amount < 1 || owned + amount > terms.Max)
                return null;

            Int128 gems = 0, luminance = 0, radiance = 0;

            for (var number = owned + 1; number <= owned + amount; number++)
            {
                gems += 1 + (terms.GemStep > 0 ? (number - 1) / terms.GemStep : 0);
                luminance += GetLuminance(terms, number);
                radiance += (Int128)terms.Radiance * Math.Max(0, number - terms.RadianceFrom);
            }

            return gems <= int.MaxValue && luminance <= long.MaxValue && radiance <= long.MaxValue ? new((int)gems, (long)luminance, (long)radiance) : null;
        }

        /// <summary>
        /// The luminance for one, with three digits that aren't 0, as nobody could read the others
        /// </summary>
        private static Int128 GetLuminance(AugmentTerms terms, long number)
        {
            var exact = terms.Cost * Math.Pow(number, terms.Curve);

            if (exact < 1000)
                return (Int128)Math.Round(exact);

            var unit = Math.Pow(10, Math.Floor(Math.Log10(exact)) - 2);

            return (Int128)Math.Round(exact / unit) * (Int128)unit;
        }

        public static uint GetGem(Augment augment, int levels) => GemSizes.First(s => s.Levels == levels).First + (uint)augment;

        /// <returns>What a gem is for and how many levels it gives, or null for anything else</returns>
        public static (Augment Augment, int Levels)? FromGem(uint wcid)
        {
            foreach (var (levels, first) in GemSizes)
                if (wcid >= first && wcid < first + All.Length)
                    return ((Augment)(wcid - first), levels);

            return null;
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
        /// <param name="auraRate">See <see cref="GetAuraBonus"/></param>
        public static float GetStrength(MagicSchool school, EnchantmentTypeFlags type, uint key, bool beneficial, bool self, float value, double points, double auraRate = 0.015)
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
                        PropertyFloat.WeaponAuraOffense or PropertyFloat.WeaponAuraDefense => GetAuraBonus(points, auraRate),
                        _ => 0,
                    });

                case MagicSchool.LifeMagic when type.HasFlag(EnchantmentTypeFlags.BodyArmorValue) && (self || !beneficial):
                    return value + (float)(beneficial ? points : -GetWeakeningPoints(points));
                case MagicSchool.LifeMagic when isFloat && (PropertyFloat)key is >= PropertyFloat.ResistSlash and <= PropertyFloat.ResistElectric:
                    if (!beneficial)
                        return value + (float)(GetWeakeningPoints(points) * 0.01);
                    return self ? Math.Max(Math.Min(value, 0.05f), value - (float)GetProtectionBonus(points)) : value;
                case MagicSchool.LifeMagic when isFloat && beneficial && self && (PropertyFloat)key is PropertyFloat.HealthRate or PropertyFloat.StaminaRate or PropertyFloat.ManaRate:
                    return value + (float)(points * 0.1);
            }

            return value;
        }

        /// <summary>
        /// What Heart Seeker and Defender gain. Each one adds a little less than the one before it, but it never ends: with a rate of 1.5%, 100 add 15%,
        /// 400 add 30% and 1,600 add 60%
        /// </summary>
        public static double GetAuraBonus(double points, double rate) => rate * Math.Sqrt(points);

        /// <summary>
        /// How many augmentations count for life magic that weakens enemies, such as Imperil and vulnerabilities. The first 100 count fully, and later ones
        /// less and less: 1,000 as 330 and 2,000 as 400. Otherwise they would take the armor of enemies so far below zero that nothing could survive a hit
        /// </summary>
        public static double GetWeakeningPoints(double points) => points <= 100 ? points : 100 * (1 + Math.Log(points / 100));

        /// <summary>
        /// Comes ever closer to 25%, but never makes protection complete
        /// </summary>
        public static double GetProtectionBonus(double points) => 0.25 * (1 - Math.Pow(1 - 0.0034597, points));
    }
}
