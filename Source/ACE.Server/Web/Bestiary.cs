using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.WorldObjects;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. What can be fought: how strong it is, what it is weak to, what it carries and where it is. See Luminarch/WEBSITE.md
    /// </summary>
    public class Bestiary
    {
        /// <param name="Weapon">The part of the damage that gets through its armor and resistance. 1 is all of it, 0 none</param>
        /// <param name="Spell">The same for spells, which armor doesn't stop</param>
        public record Damage(string Type, float Weapon, float Spell);

        /// <param name="How">hit, missile or spell</param>
        /// <param name="Name">The spell or the weapon, or empty for claws and the like</param>
        /// <param name="Max">The most damage without a critical hit, before the armor and resistance of the player</param>
        public record Attack(string How, string Name, string Type, int Max);

        /// <param name="Chance">From 0 to 1, or null if that isn't known</param>
        /// <param name="Given">It goes into the pack of whoever defeats it</param>
        public record Drop(string Name, int Count, float? Chance, bool Given = false);

        /// <param name="Tier">Of the random loot, or null if it has none</param>
        /// <param name="Experience">Null if it goes by the level</param>
        /// <param name="Spells">What it casts that does no damage by itself</param>
        public record Stats(int Level, int Health, int? Experience, int? Tier, IReadOnlyList<Damage> Damages, IReadOnlyList<Attack> Attacks, IReadOnlyList<string> Spells, IReadOnlyList<Drop> Drops);

        public record Variant(Stats Stats, WorldPlaces.Homes Homes);

        /// <param name="Variants">Those with the same name, the lowest level first</param>
        /// <param name="Quests">Some of the quests that it has to be defeated for</param>
        public record Creature(string Name, string Kind, IReadOnlyList<Variant> Variants, IReadOnlyList<string> Quests);

        /// <summary>
        /// For the list of all creatures
        /// </summary>
        /// <param name="Weapon">The damage types that do the most with a weapon. Empty if it makes little difference</param>
        public record Row(string Name, string Kind, int MinLevel, int MaxLevel, int MinHealth, int MaxHealth, IReadOnlyList<string> Weapon, IReadOnlyList<string> Spell);

        public static readonly DamageType[] Types = [DamageType.Slash, DamageType.Pierce, DamageType.Bludgeon, DamageType.Fire, DamageType.Cold, DamageType.Acid, DamageType.Electric, DamageType.Nether];

        private const float AsGood = 0.95f;             // of the best
        private const float Better = 1.1f;              // than the middle

        public IReadOnlyDictionary<string, Creature> Creatures { get; }
        public IReadOnlyList<Row> Rows { get; }

        /// <param name="all">Each creature with its places, whether or not others have the same name</param>
        public Bestiary(IEnumerable<(uint Id, string Name, string Kind, Stats Stats)> all, Func<IEnumerable<uint>, WorldPlaces.Homes> find, ILookup<string, string> quests)
        {
            var creatures = new Dictionary<string, Creature>(StringComparer.OrdinalIgnoreCase);

            foreach (var group in all.GroupBy(c => c.Name, StringComparer.OrdinalIgnoreCase))
            {
                // many only differ in what isn't shown here
                var variants = group.GroupBy(c => KeyOf(c.Stats)).Select(g => new Variant(g.First().Stats, find(g.Select(c => c.Id)))).Where(v => v.Homes != null)
                    .OrderBy(v => v.Stats.Level).ThenBy(v => v.Stats.Health).ThenByDescending(v => v.Homes.Count).ToList();

                if (variants.Count > 0)
                    creatures[group.Key] = new(group.Key, group.First().Kind, variants, quests[group.Key].Distinct().Order(StringComparer.Ordinal).ToList());
            }

            Creatures = creatures;
            Rows = creatures.Values.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).Select(c =>
            {
                var usual = c.Variants.MaxBy(v => v.Homes.Count).Stats;

                return new Row(c.Name, c.Kind, c.Variants.Min(v => v.Stats.Level), c.Variants.Max(v => v.Stats.Level), c.Variants.Min(v => v.Stats.Health), c.Variants.Max(v => v.Stats.Health),
                    GetBest(usual.Damages, d => d.Weapon), GetBest(usual.Damages, d => d.Spell));
            }).ToList();
        }

        /// <summary>
        /// Without what players have to find out: what works against it, where it is, and how often it drops what it carries. In how many places it is stays, to tell those with the same name apart
        /// </summary>
        public static Creature WithoutSecrets(Creature creature) => creature with
        {
            Variants = creature.Variants.Select(v => new Variant(v.Stats with
            {
                Damages = [],
                // by name, as the order would tell what is rare
                Drops = v.Stats.Drops.Select(d => d with { Chance = null }).OrderBy(d => d.Name, StringComparer.Ordinal).ThenBy(d => d.Count).ToList()
            }, new(v.Homes.Count, [], 0, [], []))).ToList()
        };

        private static string KeyOf(Stats s) => string.Join('|', s.Level, s.Health, s.Experience, s.Tier, string.Join(',', s.Damages), string.Join(',', s.Attacks), string.Join(',', s.Spells), string.Join(',', s.Drops));

        /// <summary>
        /// The types that do clearly more than others. Nether is left out, as only void magic has it
        /// </summary>
        public static IReadOnlyList<string> GetBest(IEnumerable<Damage> damages, Func<Damage, float> through)
        {
            var all = damages.Where(d => d.Type != nameof(DamageType.Nether)).OrderByDescending(through).ToList();

            if (all.Count == 0 || through(all[0]) <= 0 || through(all[0]) < through(all[all.Count / 2]) * Better)
                return [];

            return all.Where(d => through(d) >= through(all[0]) * AsGood).Select(d => d.Type).ToList();
        }

        /// <summary>
        /// The types that do clearly less than others, without nether
        /// </summary>
        public static IReadOnlyList<string> GetWorst(IEnumerable<Damage> damages, Func<Damage, float> through)
        {
            var all = damages.Where(d => d.Type != nameof(DamageType.Nether)).OrderBy(through).ToList();

            if (all.Count == 0 || through(all[all.Count / 2]) <= 0 || through(all[0]) * Better > through(all[all.Count / 2]))
                return [];

            return all.Where(d => through(d) * AsGood <= through(all[0])).Select(d => d.Type).ToList();
        }

        /// <param name="parts">The armor of each part of its body, and how often that is hit</param>
        /// <param name="armorMod">How well the armor works against the type</param>
        /// <param name="resist">The part that its resistance lets through</param>
        public static Damage GetDamage(DamageType type, IReadOnlyCollection<(int Armor, float Weight)> parts, double armorMod, double resist)
        {
            resist = Math.Max(0, resist);

            var weight = parts.Sum(p => p.Weight);
            var armor = parts.Count == 0 ? 1 : weight > 0 ? parts.Sum(p => SkillFormula.CalcArmorMod((float)(p.Armor * armorMod)) * p.Weight) / weight : parts.Average(p => SkillFormula.CalcArmorMod((float)(p.Armor * armorMod)));

            return new(type.ToString(), MathF.Round((float)(armor * resist), 3), MathF.Round((float)resist, 3));
        }

        /// <summary>
        /// The names of the types, as some weapons have two
        /// </summary>
        public static string NameOf(DamageType type) => string.Join('/', Types.Where(t => type.HasFlag(t)));

        /// <summary>
        /// The items that a creature carries. As Creature.CreateListSelect: of those with a chance, one is picked from each set of them with 100% in all
        /// </summary>
        /// <param name="list">Name is null for nothing</param>
        public static IEnumerable<Drop> GetDrops(IEnumerable<(string Name, int Count, float Chance, bool Random)> list, double rate = 1)
        {
            var missed = new Dictionary<(string, int), double>();
            var set = new Dictionary<(string, int), double>();
            var total = 0f;

            void EndSet()
            {
                foreach (var (item, chance) in set)
                    missed[item] = missed.GetValueOrDefault(item, 1) * (1 - Math.Min(1, chance * rate));

                set.Clear();
                total = 0;
            }

            foreach (var item in list)
            {
                var key = (item.Name, Math.Max(1, item.Count));

                if (!item.Random)
                {
                    if (item.Name != null)
                        missed[key] = 0;

                    continue;
                }

                if (total >= 1)
                    EndSet();

                total += item.Chance;

                if (item.Name != null)
                    set[key] = set.GetValueOrDefault(key) + item.Chance;
            }

            EndSet();

            return missed.Select(m => new Drop(m.Key.Item1, m.Key.Item2, MathF.Round((float)(1 - m.Value), 5)));
        }
    }
}
