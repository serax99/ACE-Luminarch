using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.World;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;
using ACE.Server.WorldObjects;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. Reads the creatures from the world database, with the same rules as when they are in the world. See Luminarch/WEBSITE.md
    /// </summary>
    public static class BestiaryLoader
    {
        private record Weapon(string Name, WeenieType Type, DamageType DamageType, int Damage, double DamageMod, bool IsBow, bool IsFinesse);

        public static readonly IReadOnlyDictionary<DamageType, (PropertyFloat Armor, PropertyFloat Resist)> Mods = new Dictionary<DamageType, (PropertyFloat Armor, PropertyFloat Resist)>
        {
            [DamageType.Slash] = (PropertyFloat.ArmorModVsSlash, PropertyFloat.ResistSlash),
            [DamageType.Pierce] = (PropertyFloat.ArmorModVsPierce, PropertyFloat.ResistPierce),
            [DamageType.Bludgeon] = (PropertyFloat.ArmorModVsBludgeon, PropertyFloat.ResistBludgeon),
            [DamageType.Fire] = (PropertyFloat.ArmorModVsFire, PropertyFloat.ResistFire),
            [DamageType.Cold] = (PropertyFloat.ArmorModVsCold, PropertyFloat.ResistCold),
            [DamageType.Acid] = (PropertyFloat.ArmorModVsAcid, PropertyFloat.ResistAcid),
            [DamageType.Electric] = (PropertyFloat.ArmorModVsElectric, PropertyFloat.ResistElectric),
            [DamageType.Nether] = (PropertyFloat.ArmorModVsNether, PropertyFloat.ResistNether)
        };

        /// <param name="world">Has the names, the levels of what can be fought, and the places</param>
        /// <param name="quests">The quests for each creature</param>
        public static Bestiary Load(WorldPlaces world, ILookup<string, string> quests)
        {
            using var context = new WorldDbContext();
            context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

            var ids = world.Levels.Keys.Where(id => !string.IsNullOrWhiteSpace(world.Names.GetValueOrDefault(id))).ToHashSet();
            var weapons = LoadWeapons(context, world);

            var intTypes = new[] { PropertyInt.CreatureType, PropertyInt.XpOverride, PropertyInt.DamageRating }.Select(t => (ushort)t).ToArray();
            var ints = context.WeeniePropertiesInt.Where(i => intTypes.Contains(i.Type)).Select(i => new { i.ObjectId, i.Type, i.Value }).AsEnumerable().Where(i => ids.Contains(i.ObjectId)).ToDictionary(i => (i.ObjectId, (PropertyInt)i.Type), i => i.Value);

            var floatTypes = Mods.Values.SelectMany(m => new[] { m.Armor, m.Resist }).Select(t => (ushort)t).ToArray();
            var floats = context.WeeniePropertiesFloat.Where(f => floatTypes.Contains(f.Type)).Select(f => new { f.ObjectId, f.Type, f.Value }).AsEnumerable().Where(f => ids.Contains(f.ObjectId)).ToDictionary(f => (f.ObjectId, (PropertyFloat)f.Type), f => f.Value);

            var didTypes = new[] { (ushort)PropertyDataId.DeathTreasureType, (ushort)PropertyDataId.WieldedTreasureType };
            var dids = context.WeeniePropertiesDID.Where(d => didTypes.Contains(d.Type)).Select(d => new { d.ObjectId, d.Type, d.Value }).AsEnumerable().Where(d => ids.Contains(d.ObjectId)).ToDictionary(d => (d.ObjectId, (PropertyDataId)d.Type), d => d.Value);

            var attributes = context.WeeniePropertiesAttribute.Select(a => new { a.ObjectId, a.Type, Value = a.InitLevel + a.LevelFromCP }).AsEnumerable().Where(a => ids.Contains(a.ObjectId)).ToDictionary(a => (a.ObjectId, (PropertyAttribute)a.Type), a => (int)a.Value);

            var maxHealth = (ushort)PropertyAttribute2nd.MaxHealth;
            var health = context.WeeniePropertiesAttribute2nd.Where(a => a.Type == maxHealth).Select(a => new { a.ObjectId, Value = a.InitLevel + a.LevelFromCP }).AsEnumerable().Where(a => ids.Contains(a.ObjectId)).ToDictionary(a => a.ObjectId, a => (int)a.Value);

            var parts = context.WeeniePropertiesBodyPart.Select(p => new { p.ObjectId, p.DType, p.DVal, p.BaseArmor, Weight = p.HLF + p.MLF + p.LLF + p.HRF + p.MRF + p.LRF + p.HLB + p.MLB + p.LLB + p.HRB + p.MRB + p.LRB })
                .AsEnumerable().Where(p => ids.Contains(p.ObjectId)).ToLookup(p => p.ObjectId);

            var carried = context.WeeniePropertiesCreateList.OrderBy(c => c.Id).Select(c => new { c.ObjectId, c.WeenieClassId, c.StackSize, c.Shade, c.DestinationType }).AsEnumerable().Where(c => ids.Contains(c.ObjectId))
                .Select(c => (c.ObjectId, c.WeenieClassId, c.StackSize, c.Shade, To: (DestinationType)c.DestinationType)).ToLookup(c => c.ObjectId);

            var tiers = context.TreasureDeath.Select(t => new { t.TreasureType, t.Tier }).AsEnumerable().GroupBy(t => t.TreasureType).ToDictionary(g => g.Key, g => g.First().Tier);
            var wielded = context.TreasureWielded.Where(t => t.Probability > 0).Select(t => new { t.TreasureType, t.WeenieClassId }).AsEnumerable().ToLookup(t => t.TreasureType, t => t.WeenieClassId);

            var give = (uint)EmoteType.Give;
            var death = (uint)EmoteCategory.Death;
            var given = context.WeeniePropertiesEmoteAction.Where(a => a.Type == give && a.WeenieClassId > 0 && a.Emote.Category == death).Select(a => new { a.Emote.ObjectId, a.WeenieClassId, a.StackSize }).AsEnumerable()
                .Where(a => ids.Contains(a.ObjectId)).ToLookup(a => a.ObjectId);

            // what it generates when it dies. Other creatures aren't its loot
            var generated = context.WeeniePropertiesGenerator.Select(g => new { g.ObjectId, g.WeenieClassId }).AsEnumerable().Where(g => ids.Contains(g.ObjectId)).ToLookup(g => g.ObjectId, g => g.WeenieClassId);
            var creature = (int)WeenieType.Creature;
            var generators = context.WeeniePropertiesGenerator.Select(g => g.ObjectId).Distinct().ToHashSet();
            var noLoot = context.Weenie.Where(w => w.Type == creature).Select(w => w.ClassId).AsEnumerable().Concat(generators).ToHashSet();

            var spells = context.Spell.Select(s => new { s.Id, s.Name, DamageType = s.EType ?? (uint?)s.DamageType, s.BaseIntensity, s.Variance }).ToDictionary(s => s.Id);
            var casts = context.WeeniePropertiesSpellBook.Select(s => new { s.ObjectId, s.Spell }).AsEnumerable().Where(s => ids.Contains(s.ObjectId)).ToLookup(s => s.ObjectId, s => (uint)s.Spell);

            var rate = PropertyManager.GetDouble("trophy_drop_rate").Item;
            var dropsWielded = PropertyManager.GetBool("creatures_drop_createlist_wield").Item ? DestinationType.WieldTreasure : DestinationType.Treasure;

            string NameOf(uint id) => world.Names.GetValueOrDefault(id);

            Bestiary.Stats GetStats(uint id)
            {
                // Creature.GetAttributeMod
                double AttributeMod(bool isBow, bool isFinesse) => SkillFormula.GetAttributeMod(attributes.GetValueOrDefault((id, isBow || isFinesse ? PropertyAttribute.Coordination : PropertyAttribute.Strength)), isBow);

                var rating = 1 + Math.Max(0, ints.GetValueOrDefault((id, PropertyInt.DamageRating))) / 100.0;
                var attacks = new List<Bestiary.Attack>();

                void AddAttack(string how, string name, DamageType type, double max)
                {
                    if (max >= 1 && Bestiary.NameOf(type) is { Length: > 0 } types)
                        attacks.Add(new(how, name, types, (int)Math.Round(max)));
                }

                var items = carried[id].ToList();
                var sure = items.Where(i => i.To.HasFlag(DestinationType.Wield) && !(i.To.HasFlag(DestinationType.Treasure) && i.Shade != 0)).Select(i => i.WeenieClassId).ToList();
                var held = items.Where(i => i.To.HasFlag(DestinationType.Wield)).Select(i => i.WeenieClassId).Concat(dids.TryGetValue((id, PropertyDataId.WieldedTreasureType), out var set) ? wielded[set] : [])
                    .Distinct().Select(i => weapons.GetValueOrDefault(i)).Where(w => w != null).ToList();

                // with a weapon it doesn't use its claws
                if (!sure.Any(i => weapons.GetValueOrDefault(i)?.Type == WeenieType.MeleeWeapon))
                    foreach (var part in parts[id].Where(p => p.DVal > 0))
                        AddAttack("hit", "", (DamageType)part.DType, part.DVal * AttributeMod(false, false) * rating);

                foreach (var weapon in held.Where(w => w.Type == WeenieType.MeleeWeapon))
                    AddAttack("hit", weapon.Name, weapon.DamageType, weapon.Damage * AttributeMod(false, weapon.IsFinesse) * rating);

                foreach (var missile in held.Where(w => w.Type is WeenieType.Missile or WeenieType.Ammunition))
                {
                    var launcher = missile.Type == WeenieType.Ammunition ? held.Where(w => w.Type == WeenieType.MissileLauncher).MaxBy(w => w.DamageMod) : null;
                    AddAttack("missile", missile.Name, missile.DamageType, missile.Damage * (launcher?.DamageMod ?? 1) * AttributeMod(launcher?.IsBow == true, (launcher ?? missile).IsFinesse) * rating);
                }

                var others = new SortedSet<string>(StringComparer.Ordinal);

                foreach (var spell in casts[id].Select(s => spells.GetValueOrDefault(s)).Where(s => s != null))
                    if (spell.BaseIntensity > 0 && Bestiary.NameOf((DamageType)(spell.DamageType ?? 0)) != "")
                        AddAttack("spell", spell.Name, (DamageType)spell.DamageType, (spell.BaseIntensity.Value + (spell.Variance ?? 0)) * rating);
                    else
                        others.Add(spell.Name);

                // of the same kind, only the strongest
                attacks = attacks.GroupBy(a => (a.How, a.Type)).Select(g => g.OrderByDescending(a => a.Max).ThenBy(a => a.Name, StringComparer.Ordinal).First()).OrderByDescending(a => a.Max).ThenBy(a => a.How).ThenBy(a => a.Type).ToList();

                var armor = parts[id].Select(p => (p.BaseArmor, p.Weight)).ToList();
                var damages = Bestiary.Types.Select(t => Bestiary.GetDamage(t, armor, floats.GetValueOrDefault((id, Mods[t].Armor), 1), floats.GetValueOrDefault((id, Mods[t].Resist), 1))).ToList();

                (string, int, float, bool) ToDrop((uint ObjectId, uint WeenieClassId, int StackSize, float Shade, DestinationType To) i) => (NameOf(i.WeenieClassId), i.StackSize, i.Shade, i.To.HasFlag(DestinationType.Treasure) && i.Shade != 0);

                var inPacks = items.Where(i => i.To.HasFlag(DestinationType.Contain) || i.To.HasFlag(DestinationType.Treasure) && !i.To.HasFlag(DestinationType.Wield));
                var worn = items.Where(i => i.To.HasFlag(DestinationType.Wield)).ToList();
                var wornDrops = worn.Where(i => (i.To & dropsWielded) != 0).Select(i => (NameOf(i.WeenieClassId), Math.Max(1, i.StackSize))).ToHashSet();

                var drops = Bestiary.GetDrops(inPacks.Select(ToDrop), rate).Concat(Bestiary.GetDrops(worn.Select(ToDrop), rate).Where(d => wornDrops.Contains((d.Name, d.Count))))
                    .Concat(given[id].Where(g => NameOf(g.WeenieClassId.Value) != null).Select(g => new Bestiary.Drop(NameOf(g.WeenieClassId.Value), Math.Max(1, g.StackSize ?? 1), null, true)))
                    .Concat(generated[id].Where(g => !noLoot.Contains(g) && NameOf(g) != null).Select(g => new Bestiary.Drop(NameOf(g), 1, null)))
                    .Distinct().OrderByDescending(d => d.Given).ThenByDescending(d => d.Chance ?? 0).ThenBy(d => d.Name, StringComparer.Ordinal).ToList();

                var endurance = attributes.GetValueOrDefault((id, PropertyAttribute.Endurance));

                return new(world.Levels[id], health.GetValueOrDefault(id) + (int)Math.Round(endurance / 2.0, MidpointRounding.AwayFromZero), ints.TryGetValue((id, PropertyInt.XpOverride), out var xp) ? xp : null,
                    dids.TryGetValue((id, PropertyDataId.DeathTreasureType), out var loot) && tiers.TryGetValue(loot, out var tier) ? tier : null, damages, attacks, others.ToList(), drops);
            }

            var all = ids.Where(world.IsSomewhere).Select(id => (id, world.Names[id].Trim(), ToKind(ints.GetValueOrDefault((id, PropertyInt.CreatureType))), GetStats(id)));

            return new Bestiary(all.ToList(), world.GetHomes, quests);
        }

        private static string ToKind(int type) => type == 0 || !Enum.IsDefined((CreatureType)type) ? "" : Regex.Replace(((CreatureType)type).ToString(), "(?<=[a-z])(?=[A-Z])", " ");

        private static Dictionary<uint, Weapon> LoadWeapons(WorldDbContext context, WorldPlaces world)
        {
            var types = new[] { WeenieType.MeleeWeapon, WeenieType.MissileLauncher, WeenieType.Missile, WeenieType.Ammunition }.Select(t => (int)t).ToArray();
            var all = context.Weenie.Where(w => types.Contains(w.Type)).Select(w => new { w.ClassId, w.Type }).ToDictionary(w => w.ClassId, w => (WeenieType)w.Type);

            var intTypes = new[] { PropertyInt.Damage, PropertyInt.DamageType, PropertyInt.WeaponSkill, PropertyInt.DefaultCombatStyle }.Select(t => (ushort)t).ToArray();
            var ints = context.WeeniePropertiesInt.Where(i => intTypes.Contains(i.Type)).Select(i => new { i.ObjectId, i.Type, i.Value }).AsEnumerable().Where(i => all.ContainsKey(i.ObjectId)).ToDictionary(i => (i.ObjectId, (PropertyInt)i.Type), i => i.Value);

            var damageMod = (ushort)PropertyFloat.DamageMod;
            var damageMods = context.WeeniePropertiesFloat.Where(f => f.Type == damageMod).Select(f => new { f.ObjectId, f.Value }).ToDictionary(f => f.ObjectId, f => f.Value);

            return all.ToDictionary(w => w.Key, w => new Weapon(world.Names.GetValueOrDefault(w.Key) ?? "", w.Value, (DamageType)ints.GetValueOrDefault((w.Key, PropertyInt.DamageType)), ints.GetValueOrDefault((w.Key, PropertyInt.Damage)),
                damageMods.GetValueOrDefault(w.Key, 1), (CombatStyle)ints.GetValueOrDefault((w.Key, PropertyInt.DefaultCombatStyle)) is CombatStyle.Bow or CombatStyle.Crossbow, ints.GetValueOrDefault((w.Key, PropertyInt.WeaponSkill)) == (int)Skill.FinesseWeapons));
        }
    }
}
