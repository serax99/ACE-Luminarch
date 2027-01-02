using System;
using System.Collections.Generic;

using ACE.Entity.Enum;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: tinkering. More than ten tinkers on an item, and bags that imbue a weapon with three effects. See Luminarch/TINKERING.md
    /// </summary>
    public static class Tinkering
    {
        /// <summary>
        /// The limit that the game's own recipes have
        /// </summary>
        public const int OriginalMaxTinkers = 10;

        public const uint Crucible = 4_500_430;

        /// <summary>
        /// Salvage that had no use in the original game. Ours imbues with Nether Rending, by a recipe of our own
        /// </summary>
        public const uint Onyx = 21064, OnyxRecipe = 4_500_001;

        /// <summary>
        /// The original game has foolproof salvage of every other kind that imbues, so this one is ours
        /// </summary>
        public const uint FoolproofOnyx = 4_500_450;

        /// <summary>
        /// Salvage that had no use in the original game. Ours lowers the workmanship of an item
        /// </summary>
        public const uint WhiteQuartz = 21085;

        /// <summary>
        /// The salvage must be at least as good as the item, which can't go below 1
        /// </summary>
        public static bool CanPolish(float salvage, int item) => item > 1 && salvage >= item;

        /// <summary>
        /// The lowest tier of our bosses that can have a crucible
        /// </summary>
        public const int LowestCrucibleTier = 6;

        /// <summary>
        /// The salvage that decides the third effect. The place in the list is part of the number of the bag, so never change the order. New ones go at the end
        /// </summary>
        public static readonly IReadOnlyList<(MaterialType Salvage, ImbuedEffectType Effect, DamageType Damage)> Kinds =
        [
            (MaterialType.Sunstone, ImbuedEffectType.ArmorRending, DamageType.Undef),
            (MaterialType.Emerald, ImbuedEffectType.AcidRending, DamageType.Acid),
            (MaterialType.WhiteSapphire, ImbuedEffectType.BludgeonRending, DamageType.Bludgeon),
            (MaterialType.Aquamarine, ImbuedEffectType.ColdRending, DamageType.Cold),
            (MaterialType.Jet, ImbuedEffectType.ElectricRending, DamageType.Electric),
            (MaterialType.RedGarnet, ImbuedEffectType.FireRending, DamageType.Fire),
            (MaterialType.BlackGarnet, ImbuedEffectType.PierceRending, DamageType.Pierce),
            (MaterialType.ImperialTopaz, ImbuedEffectType.SlashRending, DamageType.Slash),
            (MaterialType.Onyx, ImbuedEffectType.NetherRending, DamageType.Nether)
        ];

        /// <summary>
        /// Bags of salvage that have a recipe for weapons
        /// </summary>
        private static readonly Dictionary<uint, MaterialType> salvageBags = new()
        {
            [21037] = MaterialType.Aquamarine, [29571] = MaterialType.Aquamarine,
            [21039] = MaterialType.BlackGarnet,
            [21040] = MaterialType.BlackOpal, [29573] = MaterialType.BlackOpal,
            [21048] = MaterialType.Emerald, [29574] = MaterialType.Emerald,
            [21049] = MaterialType.FireOpal, [29575] = MaterialType.FireOpal,
            [21054] = MaterialType.ImperialTopaz, [29577] = MaterialType.ImperialTopaz,
            [21056] = MaterialType.Jet,
            [Onyx] = MaterialType.Onyx,
            [21069] = MaterialType.RedGarnet,
            [21079] = MaterialType.Sunstone, [29582] = MaterialType.Sunstone,
            [21086] = MaterialType.WhiteSapphire, [30260] = MaterialType.WhiteSapphire
        };

        /// <summary>
        /// Salvage that never fails on its own: the rare ones, and the ones that were for sale in the original game
        /// </summary>
        private static readonly Dictionary<uint, MaterialType> foolproofBags = new()
        {
            [30094] = MaterialType.Aquamarine, [36619] = MaterialType.Aquamarine,
            [30095] = MaterialType.BlackGarnet, [36620] = MaterialType.BlackGarnet,
            [30096] = MaterialType.BlackOpal, [36621] = MaterialType.BlackOpal,
            [30097] = MaterialType.Emerald, [36622] = MaterialType.Emerald,
            [30098] = MaterialType.FireOpal, [36623] = MaterialType.FireOpal,
            [30099] = MaterialType.ImperialTopaz, [36624] = MaterialType.ImperialTopaz,
            [30100] = MaterialType.Jet, [36625] = MaterialType.Jet,
            [FoolproofOnyx] = MaterialType.Onyx,
            [30102] = MaterialType.RedGarnet, [36626] = MaterialType.RedGarnet,
            [30103] = MaterialType.Sunstone, [36627] = MaterialType.Sunstone,
            [30104] = MaterialType.WhiteSapphire, [36628] = MaterialType.WhiteSapphire
        };

        /// <summary>
        /// How many salvages go into a bag
        /// </summary>
        public const int Parts = 3;

        public static MaterialType? GetSalvage(uint weenieClassId) =>
            salvageBags.TryGetValue(weenieClassId, out var material) || foolproofBags.TryGetValue(weenieClassId, out material) ? material : null;

        public static bool IsFoolproof(uint weenieClassId) => foolproofBags.ContainsKey(weenieClassId);

        /// <summary>
        /// Each foolproof salvage takes away a third of the risk, so three leave none
        /// </summary>
        public static double AddFoolproof(double chance, int foolproof) =>
            foolproof >= Parts ? 1 : chance + (1 - chance) * Math.Max(0, foolproof) / Parts;

        /// <returns>The place in the list of kinds, or null if this salvage is for something else</returns>
        public static int? FindKind(MaterialType? salvage)
        {
            for (var i = 0; i < Kinds.Count; i++)
            {
                if (Kinds[i].Salvage == salvage)
                    return i;
            }

            return null;
        }

        public static uint GetBag(int kind) => kind >= 0 && kind < Kinds.Count ? Crucible + 1 + (uint)kind : throw new ArgumentOutOfRangeException(nameof(kind), kind, null);

        /// <returns>The place in the list of kinds, or null if this isn't one of our bags</returns>
        public static int? FromBag(uint weenieClassId) => weenieClassId > Crucible && weenieClassId <= Crucible + Kinds.Count ? (int)(weenieClassId - Crucible) - 1 : null;

        /// <summary>
        /// The effects a bag gives to a weapon, or null if its third one would do nothing there
        /// </summary>
        /// <param name="damage">The weapon's own type of damage, which most bows and some casters don't have</param>
        public static ImbuedEffectType? GetEffects(int kind, bool isCaster, DamageType damage)
        {
            const ImbuedEffectType crits = ImbuedEffectType.CriticalStrike | ImbuedEffectType.CripplingBlow;

            var (_, effect, needs) = Kinds[kind];

            if (effect == ImbuedEffectType.NetherRending)
                return TakesNetherRending(isCaster, damage) ? crits | effect : null;

            // from before Onyx had a use: every other bag fits too, and gives two effects
            if (damage == DamageType.Nether)
                return crits;

            // spells don't meet armor in the way that weapons do
            if (effect == ImbuedEffectType.ArmorRending)
                return isCaster ? null : crits | effect;

            return damage == DamageType.Undef || (damage & needs) != 0 ? crits | effect : null;
        }

        /// <summary>
        /// Void spells can be cast with a caster that has no type of damage. A bow without one takes the damage of its arrows, and there are none that do nether
        /// </summary>
        public static bool TakesNetherRending(bool isCaster, DamageType damage) => damage == DamageType.Nether || isCaster && damage == DamageType.Undef;

        /// <summary>
        /// How much harder each tinker on the same item is. The game has a list for ten, and ours goes on with its last step
        /// </summary>
        /// <param name="tinkered">How many the item has</param>
        public static float GetDifficultyMod(int tinkered)
        {
            var original = RecipeManager.TinkeringDifficulty;

            return tinkered < original.Count ? original[Math.Max(0, tinkered)] : original[^1] + 0.5f * (tinkered - original.Count + 1);
        }

        /// <summary>
        /// The limit to check an item against: ours, if the recipe has the one of the original game
        /// </summary>
        public static double GetLimit(int stat, int compareType, int value, long maxTinkers)
        {
            return stat == (int)ACE.Entity.Enum.Properties.PropertyInt.NumTimesTinkered && compareType == (int)CompareType.GreaterThanEqual && value == OriginalMaxTinkers ? maxTinkers : value;
        }

        /// <summary>
        /// What remains of a critical hit imbue on a weapon that has both of them
        /// </summary>
        /// <param name="without">What the weapon would do without the imbue</param>
        /// <param name="with">What it would do with this imbue alone</param>
        public static float Soften(float without, float with, double share) => without + (with - without) * (float)Math.Clamp(share, 0.0, 1.0);
    }
}
