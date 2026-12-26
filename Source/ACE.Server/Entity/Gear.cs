using System;
using System.Collections.Generic;
using System.Linq;

using ACE.DatLoader;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Factories.Tables;
using ACE.Server.WorldObjects;

namespace ACE.Server.Entity
{
    /// <summary>
    /// Luminarch: suit builder. What the search for a suit has to know of armor, clothing and jewelry. Listings of the market keep it as JSON.
    /// </summary>
    /// <param name="Parts">What it covers: the bits of CoverageMask, and those below for jewelry. Two items with the same part can't be worn together</param>
    /// <param name="Cuts">What tailoring can reduce it to: the part, and the tool (0 main, 1 lower, 2 middle)</param>
    /// <param name="Cantrips">Id of the cantrip (see CantripNames) and its level, 1 minor to 4 legendary</param>
    /// <param name="Ratings">In the order of RatingNames</param>
    /// <param name="Requires">Type, skill and difficulty of each requirement to wield it</param>
    /// <param name="Heritage">Only this heritage can wear it</param>
    /// <param name="Wielder">Only this character can wear it</param>
    public record Gear(uint Parts, uint[][] Cuts, int Armor, int Set, int[][] Cantrips, int[] Ratings, int[][] Requires, int? Heritage, uint? Wielder)
    {
        private const uint Neck = 1 << 17, Wrists = 3 << 18, Fingers = 3 << 20, Trinket = 1 << 22, Cloak = 1 << 23;

        public static readonly string[] RatingNames = ["Damage", "Damage resistance", "Critical", "Critical resistance", "Critical damage", "Critical damage resistance", "Healing boost", "Health"];

        /// <summary>
        /// The names by the category of the spells, as spells of the same category don't stack
        /// </summary>
        public static IReadOnlyDictionary<int, string> CantripNames => cantrips.Value.ToDictionary(c => c.Key, c => c.Value.Name);

        private static readonly Lazy<Dictionary<int, (string Name, uint[] Power)>> cantrips = new(() =>
        {
            var found = new Dictionary<int, (string, uint[])>();

            foreach (var levels in ArmorCantrips.Table.Concat(JewelryCantrips.Table))
            {
                var spells = levels.Select(l => DatManager.PortalDat.SpellTable.Spells.GetValueOrDefault((uint)l)).ToList();

                // those of the item school only change the item itself
                if (!spells.Contains(null) && spells[0].School != MagicSchool.ItemEnchantment)
                    found[(int)spells[0].Category] = (spells[0].Name.Replace("Minor ", ""), spells.Select(s => s.Power).ToArray());
            }

            return found;
        });

        /// <returns>null if it isn't something for a suit</returns>
        public static Gear From(WorldObject item)
        {
            var slots = item.ValidLocations ?? EquipMask.None;
            var parts = GetParts(slots, item is Clothing ? item.ClothingPriority ?? 0 : 0);

            if (parts == 0)
                return null;

            var spells = (item.Biota.PropertiesSpellBook?.Keys ?? Enumerable.Empty<int>())
                .Select(s => DatManager.PortalDat.SpellTable.Spells.GetValueOrDefault((uint)s))
                .Where(s => s != null && cantrips.Value.ContainsKey((int)s.Category))
                .Select(s => new[] { (int)s.Category, cantrips.Value[(int)s.Category].Power.Count(p => p <= s.Power) })
                .Where(s => s[1] > 0).GroupBy(s => s[0]).Select(g => g.MaxBy(s => s[1])).ToArray();

            var requires = new (WieldRequirement Type, int? Skill, int? Difficulty)[]
            {
                (item.WieldRequirements, item.WieldSkillType, item.WieldDifficulty),
                (item.WieldRequirements2, item.WieldSkillType2, item.WieldDifficulty2),
                (item.WieldRequirements3, item.WieldSkillType3, item.WieldDifficulty3),
                (item.WieldRequirements4, item.WieldSkillType4, item.WieldDifficulty4),
            };

            return new Gear(parts,
                item.ItemWorkmanship == null ? [] : GetCuts(slots, parts),
                (parts & (Neck | Wrists | Fingers | Trinket | Cloak)) == 0 ? item.ArmorLevel ?? 0 : 0,
                // sets of cloaks count levels instead of pieces
                (item.ItemXpStyle ?? 0) == 0 ? item.GetProperty(PropertyInt.EquipmentSetId) ?? 0 : 0,
                spells,
                [item.GearDamage ?? 0, item.GearDamageResist ?? 0, item.GearCrit ?? 0, item.GearCritResist ?? 0, item.GearCritDamage ?? 0, item.GearCritDamageResist ?? 0, item.GearHealingBoost ?? 0, item.GearMaxHealth ?? 0],
                requires.Where(r => r.Type != WieldRequirement.Invalid).Select(r => new[] { (int)r.Type, r.Skill ?? 0, r.Difficulty ?? 0 }).ToArray(),
                item.GetProperty(PropertyInt.HeritageSpecificArmor),
                item.GetProperty(PropertyInstanceId.AllowedWielder));
        }

        /// <summary>
        /// Clothes and armor are in each other's way if they cover the same, and jewelry if it goes in the same slot, as in Creature.GetEquippedItems
        /// </summary>
        public static uint GetParts(EquipMask slots, CoverageMask covers)
        {
            if ((slots & EquipMask.Cloak) != 0)
                return Cloak;
            if ((slots & EquipMask.NeckWear) != 0)
                return Neck;
            if ((slots & EquipMask.WristWear) != 0)
                return Wrists;
            if ((slots & EquipMask.FingerWear) != 0)
                return Fingers;
            if ((slots & EquipMask.TrinketOne) != 0)
                return Trinket;

            return (slots & (EquipMask.Clothing | EquipMask.Armor)) == 0 ? 0 : (uint)(covers & ~CoverageMask.Unknown);
        }

        /// <summary>
        /// The same rules as Tailoring.TailorReduceArmor
        /// </summary>
        public static uint[][] GetCuts(EquipMask slots, uint parts)
        {
            var cuts = new List<uint[]>();

            void Add(CoverageMask part, uint tool)
            {
                if ((uint)part != parts)
                    cuts.Add([(uint)part, tool]);
            }

            if (slots.HasFlag(EquipMask.ChestArmor))
                Add(CoverageMask.OuterwearChest, 0);
            else if (slots.HasFlag(EquipMask.UpperArmArmor))
                Add(CoverageMask.OuterwearUpperArms, 0);
            else if (slots.HasFlag(EquipMask.AbdomenArmor))
                Add(CoverageMask.OuterwearAbdomen, 0);

            if (!slots.HasFlag(EquipMask.ChestArmor))
            {
                if (slots.HasFlag(EquipMask.UpperArmArmor))
                    Add(CoverageMask.OuterwearLowerArms, 1);
                else if (slots.HasFlag(EquipMask.UpperLegArmor))
                    Add(CoverageMask.OuterwearLowerLegs, 1);
                else if (slots.HasFlag(EquipMask.LowerLegArmor | EquipMask.FootWear))
                    Add(CoverageMask.Feet, 1);
            }

            if (slots.HasFlag(EquipMask.UpperLegArmor))
                Add(CoverageMask.OuterwearUpperLegs, 2);

            return cuts.ToArray();
        }
    }
}
