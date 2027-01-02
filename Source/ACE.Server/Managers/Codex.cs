using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.Web;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: codex. Each account learns about a species by defeating it, and does a little more damage to it. See Luminarch/CODEX.md<para />
    /// The kills are kept with the counts of the achievements, as "kills:" and the number of the species.
    /// </summary>
    public static class Codex
    {
        /// <param name="Bonus">0.01 is one percent more damage</param>
        public record Rank(string Name, int Kills, double Bonus);

        /// <param name="Rank">The one that was reached, or null</param>
        /// <param name="Next">null after the last one</param>
        public record Entry(CreatureType Species, string Name, long Kills, Rank Rank, Rank Next);

        public static readonly IReadOnlyList<Rank> Ranks =
        [
            new("Novice", 100, 0.001),
            new("Tracker", 1_000, 0.005),
            new("Hunter", 5_000, 0.01),
            new("Slayer", 25_000, 0.015),
            new("Bane", 100_000, 0.02),
            new("Scourge", 500_000, 0.03)
        ];

        private const string Prefix = "kills:";

        private static readonly HashSet<CreatureType> notSpecies = [CreatureType.Invalid, CreatureType.Unknown, CreatureType.Wall, CreatureType.Target, CreatureType.Device, CreatureType.Food, CreatureType.DarkSarcophagus];

        /// <summary>
        /// Everything that can be learned about, by name
        /// </summary>
        public static readonly IReadOnlyDictionary<CreatureType, string> Species = Enum.GetValues<CreatureType>().Where(t => !notSpecies.Contains(t)).ToDictionary(t => t, NameOf);

        private static readonly Dictionary<CreatureType, string> kinds = Species.Keys.ToDictionary(t => t, t => Prefix + (uint)t);

        /// <summary>
        /// What the species is called, as on the website
        /// </summary>
        public static string NameOf(CreatureType type) => Regex.Replace(type.ToString(), "(?<=[a-z])(?=[A-Z])", " ");

        public static string GetKind(CreatureType type) => kinds.GetValueOrDefault(type);

        /// <returns>null before the first one</returns>
        public static Rank GetRank(long kills) => Ranks.LastOrDefault(r => kills >= r.Kills);

        /// <returns>null after the last one</returns>
        public static Rank GetNext(long kills) => Ranks.FirstOrDefault(r => kills < r.Kills);

        /// <summary>
        /// Strong players would only have to sweep through a dungeon for beginners. What is above the floor always counts, as many species have nothing stronger
        /// </summary>
        public static bool IsWorthy(int creatureLevel, int playerLevel, long floor) => creatureLevel >= Math.Min(playerLevel / 2, floor);

        private static double Strength => Math.Max(0, PropertyManager.GetDouble("codex_strength").Item);

        public static double GetBonus(Rank rank) => (rank?.Bonus ?? 0) * Strength;

        public static string Percent(double share) => $"{share * 100:0.##}%";

        public static Entry Get(uint accountId, CreatureType species)
        {
            var kills = GetKind(species) is { } kind ? (long)Achievements.GetCount(accountId, kind) : 0;

            return new(species, Species.GetValueOrDefault(species), kills, GetRank(kills), GetNext(kills));
        }

        /// <summary>
        /// Everything that the account could learn about, by name
        /// </summary>
        public static List<Entry> GetAll(uint accountId) => Species.OrderBy(s => s.Value, StringComparer.Ordinal).Select(s => Get(accountId, s.Key)).ToList();

        /// <summary>
        /// How much more damage a player, or what it has summoned, does to this creature
        /// </summary>
        public static float GetDamageMod(WorldObject attacker, Creature target)
        {
            if (target is null or Player || target.CreatureType is not { } species || GetKind(species) is not { } kind)
                return 1;

            if ((attacker as Player ?? (attacker as Pet)?.P_PetOwner) is not { Character: not null } player)
                return 1;

            return 1 + (float)GetBonus(GetRank((long)Achievements.GetCount(player.Character.AccountId, kind)));
        }

        /// <summary>
        /// Called when a creature dies. It counts for everybody who has hurt it, and for their fellows nearby
        /// </summary>
        public static void Killed(Creature creature)
        {
            if (creature is Player or Pet || creature.CreatureType is not { } species || GetKind(species) is not { } kind)
                return;

            var players = creature.DamageHistory.TotalDamage.Values.Where(d => d.TotalDamage > 0).Select(d => d.TryGetPetOwnerOrAttacker()).OfType<Player>().ToList();

            if (players.Count == 0)
                return;

            var floor = PropertyManager.GetLong("codex_level").Item;

            foreach (var player in players.Concat(players.Where(p => p.Fellowship != null).SelectMany(p => p.Fellowship.WithinRange(p))).Distinct().ToList())
            {
                if (!IsWorthy(creature.Level ?? 0, player.Level ?? 1, floor))
                    continue;

                Achievements.Add(player, kind, 1);

                var entry = Get(player.Character.AccountId, species);

                if (entry.Rank?.Kills == entry.Kills)
                    player.Session?.Network.EnqueueSend(new GameMessageSystemChat($"Codex: you have earned the rank of {entry.Name} {entry.Rank.Name}, and do {Percent(GetBonus(entry.Rank))} more damage to them.{(entry.Next is { } next ? $" The next rank takes {next.Kills:N0}." : "")}", ChatMessageType.Advancement));
            }
        }

        public static string Describe(Entry entry)
        {
            var has = $"{entry.Name}: {entry.Kills:N0} defeated";

            if (entry.Rank != null)
                has += $", {entry.Rank.Name}, {Percent(GetBonus(entry.Rank))} more damage";

            return entry.Next is { } next ? $"{has}. {next.Name} at {next.Kills:N0} gives {Percent(GetBonus(next))}" : $"{has}. That is the highest rank";
        }

        /// <summary>
        /// What gets through its armor and resistance, by the rules of the website
        /// </summary>
        public static List<Bestiary.Damage> GetDamages(Creature creature)
        {
            var parts = creature.Biota.PropertiesBodyPart?.Values.Select(p => (p.BaseArmor, p.HLF + p.MLF + p.LLF + p.HRF + p.MRF + p.LRF + p.HLB + p.MLB + p.LLB + p.HRB + p.MRB + p.LRB)).ToList() ?? [];

            return Bestiary.Types.Select(t => Bestiary.GetDamage(t, parts, creature.GetProperty(BestiaryLoader.Mods[t].Armor) ?? 1, creature.GetProperty(BestiaryLoader.Mods[t].Resist) ?? 1)).ToList();
        }

        /// <summary>
        /// What works against a creature, in words
        /// </summary>
        public static string DescribeDamages(IReadOnlyCollection<Bestiary.Damage> damages)
        {
            var weapons = Compare(damages, d => d.Weapon);
            var spells = Compare(damages, d => d.Spell);

            if (weapons == spells)
                return weapons == null ? "All kinds of damage do about the same." : $"Weapons and spells: {weapons}.";

            return $"Weapons: {weapons ?? "all about the same"}. Spells: {spells ?? "all about the same"}.";
        }

        private static string Compare(IReadOnlyCollection<Bestiary.Damage> damages, Func<Bestiary.Damage, float> through)
        {
            static string Join(IReadOnlyList<string> types)
            {
                var names = types.Select(t => t == nameof(DamageType.Electric) ? "lightning" : t.ToLowerInvariant()).ToList();

                return names.Count == 1 ? names[0] : $"{string.Join(", ", names.SkipLast(1))} and {names[^1]}";
            }

            var best = Bestiary.GetBest(damages, through);
            var worst = Bestiary.GetWorst(damages, through);

            return (best.Count, worst.Count) switch
            {
                (0, 0) => null,
                (_, 0) => $"{Join(best)} best",
                (0, _) => $"{Join(worst)} worst",
                _ => $"{Join(best)} best, {Join(worst)} worst"
            };
        }

        /// <summary>
        /// For programs beside the game, such as plugins. The game doesn't show this text for creatures
        /// </summary>
        /// <returns>null if there is nothing to tell</returns>
        public static string DescribeForPlugins(Player player, Creature creature)
        {
            if (creature is Player or Pet || creature.CreatureType is not { } species || GetKind(species) == null || player?.Character == null)
                return null;

            var entry = Get(player.Character.AccountId, species);
            var text = FormattableString.Invariant($"Codex: {entry.Name}, {entry.Kills} defeated, {GetBonus(entry.Rank) * 100:0.##}% more damage");

            if (!CreatureStudies.Get(creature.Name.Trim()).Revealed)
                return text;

            var damages = GetDamages(creature);

            string List(Func<Bestiary.Damage, float> through) => string.Join(", ", damages.Select(d => FormattableString.Invariant($"{d.Type} {through(d) * 100:0}%")));

            return $"{text}\nWeapons: {List(d => d.Weapon)}\nSpells: {List(d => d.Spell)}";
        }
    }
}
