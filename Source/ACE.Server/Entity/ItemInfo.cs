using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using ACE.DatLoader;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.WorldObjects;

namespace ACE.Server.Entity
{
    /// <summary>
    /// Luminarch: market. What the market and the website show of an item
    /// </summary>
    /// <param name="Search">Everything a search looks at</param>
    public record ItemInfo(string Name, int Amount, string Category, List<string> Details, List<string> Spells, string Text, string Search)
    {
        /// <summary>
        /// null if it isn't armor, clothing or jewelry
        /// </summary>
        public Gear Gear { get; init; }

        public static readonly string[] Categories = ["Weapons", "Armor", "Clothing", "Jewelry", "Aetheria and gems", "Salvage", "Magic supplies", "Other"];

        public static ItemInfo From(WorldObject item)
        {
            var details = new List<string>();

            void Add(string name, object value, string unit = "")
            {
                if (value != null && value is not 0 and not 0L && !(value is double d && Math.Abs(d) < 0.0005))
                    details.Add($"{name}: {(value is int i ? i.ToString("N0") : value is double x ? x.ToString("+0.#;-0.#") : value)}{unit}");
            }

            // of a multiplier, as the client shows it
            static double? Percent(double? modifier) => modifier == null ? null : Math.Round((modifier.Value - 1) * 100, 1);

            if (item.Damage > 0)
            {
                var low = item.Damage.Value * (1 - (item.DamageVariance ?? 0));
                Add("Damage", $"{low:0.#} - {item.Damage} {(item.W_DamageType == DamageType.Undef ? "" : item.W_DamageType)}".TrimEnd());
            }

            if (item is MissileLauncher)
                Add("Damage modifier", Percent(item.DamageMod), "%");

            if (item.ElementalDamageMod > 1)
                Add($"{item.W_DamageType} damage", Percent(item.ElementalDamageMod), "%");

            Add("Elemental damage bonus", item.ElementalDamageBonus);

            if (item.GetProperty(PropertyInt.WeaponSkill) is int skill)
                Add("Skill", ((Skill)skill).ToSentence());

            Add("Speed", item.WeaponTime);
            Add("Attack skill", Percent(item.WeaponOffense), "%");
            Add("Melee defense", Percent(item.WeaponDefense), "%");
            Add("Missile defense", Percent(item.GetProperty(PropertyFloat.WeaponMissileDefense)), "%");
            Add("Magic defense", Percent(item.GetProperty(PropertyFloat.WeaponMagicDefense)), "%");
            Add("Mana conversion", Math.Round((item.ManaConversionMod ?? 0) * 100, 1), "%");
            Add("Armor level", item.ArmorLevel);

            if (item.GetProperty(PropertyInt.EquipmentSetId) is int set)
                Add("Set", Spaced((EquipmentSet)set));

            Add("Damage rating", item.GearDamage);
            Add("Damage resistance rating", item.GearDamageResist);
            Add("Critical rating", item.GearCrit);
            Add("Critical resistance rating", item.GearCritResist);
            Add("Critical damage rating", item.GearCritDamage);
            Add("Critical damage resistance rating", item.GearCritDamageResist);
            Add("Healing boost rating", item.GearHealingBoost);
            Add("Health rating", item.GearMaxHealth);

            if (item.ImbuedEffect != ImbuedEffectType.Undef)
                Add("Imbued", Spaced(item.ImbuedEffect));

            Add("Workmanship", item.Workmanship is float work ? work.ToString("0.##") : null);
            Add("Tinkered", item.NumTimesTinkered, " times");

            if (item.WieldRequirements != WieldRequirement.Invalid && item.WieldDifficulty > 0)
                Add("Wield requires", DescribeWield(item));

            Add("Activation requires arcane lore", item.ItemDifficulty);
            Add("Spellcraft", item.ItemSpellcraft);
            Add("Mana", item.ItemMaxMana > 0 ? $"{item.ItemCurMana ?? 0:N0} of {item.ItemMaxMana:N0}" : null);
            Add("Uses left", item.MaxStructure > 0 ? $"{item.Structure ?? 0:N0} of {item.MaxStructure:N0}" : null);
            Add("Burden", item.EncumbranceVal);
            Add("Value", item.Value);

            var spells = (item.Biota.PropertiesSpellBook?.Keys ?? Enumerable.Empty<int>()).Select(s => (uint)s);

            if (item.SpellDID != null)
                spells = spells.Append(item.SpellDID.Value);

            var names = spells.Distinct().Select(s => DatManager.PortalDat.SpellTable.Spells.TryGetValue(s, out var spell) ? spell.Name : $"Spell {s}").ToList();

            var category = GetCategory(item.ItemType);

            return new ItemInfo(item.NameWithMaterial.Trim(), item.StackSize ?? 1, category, details, names, item.LongDesc ?? "", $"{Vault.GetSearchText(item)}\n{category}\n{string.Join('\n', details)}") { Gear = Gear.From(item) };
        }

        /// <summary>
        /// The name of a value with spaces: Critical Strike
        /// </summary>
        public static string Spaced(Enum value) => Regex.Replace(value.ToString(), "(?<=[a-z])(?=[A-Z0-9])", " ");

        private static string DescribeWield(WorldObject item)
        {
            var type = item.WieldSkillType ?? 0;

            var what = item.WieldRequirements switch
            {
                WieldRequirement.Skill => ((Skill)type).ToSentence(),
                WieldRequirement.RawSkill => $"base {((Skill)type).ToSentence()}",
                WieldRequirement.Attrib => $"{(PropertyAttribute)type}",
                WieldRequirement.RawAttrib => $"base {(PropertyAttribute)type}",
                WieldRequirement.SecondaryAttrib => $"{(PropertyAttribute2nd)type}",
                WieldRequirement.RawSecondaryAttrib => $"base {(PropertyAttribute2nd)type}",
                WieldRequirement.Level => "level",
                WieldRequirement.Training => $"training in {((Skill)type).ToSentence()}",
                var other => other.ToString(),
            };

            return item.WieldRequirements == WieldRequirement.Training ? what : $"{what} {item.WieldDifficulty:N0}";
        }

        public static string GetCategory(ItemType type)
        {
            if ((type & ItemType.WeaponOrCaster) != 0)
                return "Weapons";
            if ((type & ItemType.Armor) != 0)
                return "Armor";
            if ((type & ItemType.Clothing) != 0)
                return "Clothing";
            if ((type & ItemType.Jewelry) != 0)
                return "Jewelry";
            if ((type & ItemType.Gem) != 0)
                return "Aetheria and gems";
            if ((type & ItemType.TinkeringMaterial) != 0)
                return "Salvage";
            if ((type & (ItemType.SpellComponents | ItemType.Writable | ItemType.ManaStone)) != 0)
                return "Magic supplies";

            return "Other";
        }
    }
}
