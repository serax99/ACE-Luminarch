using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. Finds out where in the world something is: where it stands, who carries, sells or gives it, and how to get into
    /// the dungeon it is in. It only knows what it is told, <see cref="WorldPlacesLoader"/> tells it what is in the world database.
    /// </summary>
    public class WorldPlaces
    {
        /// <param name="Block">The landblock, such as 0xA9B4</param>
        /// <param name="X">Meters from the west edge of the landblock</param>
        /// <param name="Y">Meters from the south edge</param>
        public record struct Spot(ushort Block, float X, float Y);

        /// <summary>
        /// One way to get at something
        /// </summary>
        /// <param name="How">at: talk to Who, or use it. kill: defeat Who. For an item: found, chest (in Who), drop (Who carries it), sold, given (by Who), made (from Who)</param>
        /// <param name="At">The best places, in words</param>
        /// <param name="More">How many more places there are</param>
        public record Source(string How, string Who, string Item, IReadOnlyList<string> At, int More);

        /// <param name="By">The portal, or whatever else brings players there</param>
        /// <param name="From">Where it is, or null for something that players carry</param>
        /// <param name="In">The dungeon that the way starts in, or null if it doesn't start in one</param>
        private record Way(string By, bool IsPortal, Spot? From, ushort? In);

        private const int MaxPlaces = 3;
        private const int MaxSources = 6;
        private const int MaxDepth = 4;             // generators of generators
        private const float NearTown = 6;           // on the map, a landblock is 0.8

        private static readonly string[] Order = ["at", "kill", "found", "chest", "given", "drop", "sold", "made"];

        public Dictionary<uint, string> Names { get; } = new();
        public HashSet<uint> Chests { get; } = new();

        /// <summary>
        /// What nobody can pick up, such as portals and doors
        /// </summary>
        public HashSet<uint> Fixed { get; } = new();

        public Func<ushort, bool> IsDungeon { get; init; } = _ => false;

        private readonly Dictionary<uint, List<Spot>> placed = new();
        private readonly Dictionary<uint, HashSet<uint>> generators = new();
        private readonly Dictionary<uint, HashSet<uint>> carriers = new(), sellers = new(), givers = new();
        private readonly Dictionary<uint, HashSet<(uint, uint)>> recipes = new();
        private readonly Dictionary<string, HashSet<(uint Id, string How)>> flags = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, HashSet<uint>> flagItems = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<(uint Id, ushort To, bool IsPortal)> ways = new();
        private readonly List<(string Name, float X, float Y)> towns = new();
        private readonly Dictionary<uint, List<Spot>> found = new();
        private Dictionary<ushort, Way> entrances;

        private static void Add<TKey, TValue>(Dictionary<TKey, HashSet<TValue>> to, TKey key, TValue value)
        {
            if (!to.TryGetValue(key, out var set))
                to[key] = set = new();

            set.Add(value);
        }

        /// <summary>
        /// The weenie stands there
        /// </summary>
        public void AddSpot(uint id, Spot spot)
        {
            if (!placed.TryGetValue(id, out var spots))
                placed[id] = spots = new();

            spots.Add(spot);
        }

        public void AddGenerator(uint generator, uint creates) => Add(generators, creates, generator);
        public void AddCarrier(uint creature, uint item) => Add(carriers, item, creature);
        public void AddSeller(uint vendor, uint item) => Add(sellers, item, vendor);
        public void AddGiver(uint npc, uint item) => Add(givers, item, npc);
        public void AddRecipe(uint source, uint target, uint result) => Add(recipes, result, (source, target));

        /// <summary>
        /// Talking to it, or defeating it, gives the flag
        /// </summary>
        public void AddFlag(string flag, uint id, bool byDeath) => Add(flags, flag, (id, byDeath ? "kill" : "at"));

        /// <summary>
        /// Picking up the item, or opening the chest, gives the flag
        /// </summary>
        public void AddFlagItem(string flag, uint id) => Add(flagItems, flag, id);

        /// <summary>
        /// The portal, or an NPC, a gem or something else brings players there
        /// </summary>
        public void AddWay(uint id, ushort to, bool isPortal) => ways.Add((id, to, isPortal));

        public void AddTown(string name, Spot spot)
        {
            var (x, y) = ToMap(spot);
            towns.Add((name, x, y));
        }

        private static (float X, float Y) ToMap(Spot spot) => (((spot.Block >> 8) * 192 + spot.X) / 240 - 102, ((spot.Block & 0xFF) * 192 + spot.Y) / 240 - 102);

        private string NameOf(uint id) => Names.GetValueOrDefault(id) ?? "";

        /// <summary>
        /// Everywhere it stands or appears, but not inside of a chest
        /// </summary>
        private List<Spot> Find(uint id, int depth = 0)
        {
            if (found.TryGetValue(id, out var spots))
                return spots;

            var all = new HashSet<Spot>(placed.GetValueOrDefault(id) ?? []);

            if (depth < MaxDepth)
                foreach (var generator in generators.GetValueOrDefault(id) ?? [])
                    if (generator != id && !Chests.Contains(generator))
                        all.UnionWith(Find(generator, depth + 1));

            spots = all.ToList();

            // deeper down it may have stopped too early
            if (depth == 0)
                found[id] = spots;

            return spots;
        }

        /// <summary>
        /// The shortest way into each dungeon, by the number of portals
        /// </summary>
        private Dictionary<ushort, Way> GetEntrances()
        {
            if (entrances != null)
                return entrances;

            var result = new Dictionary<ushort, Way>();
            var into = ways.Where(w => IsDungeon(w.To) && NameOf(w.Id) != "").ToList();
            var all = into.SelectMany(w => Find(w.Id).Select(s => (w.Id, w.To, w.IsPortal, From: s))).Where(w => w.From.Block != w.To)
                .OrderByDescending(w => w.IsPortal).ThenBy(w => w.From.Block).ThenBy(w => w.Id).ToList();

            void Spread()
            {
                for (var changed = true; changed;)
                {
                    changed = false;
                    var known = result.Keys.ToHashSet();

                    foreach (var way in all.Where(w => !known.Contains(w.To) && (known.Contains(w.From.Block) || !IsDungeon(w.From.Block))))
                        changed |= result.TryAdd(way.To, new Way(NameOf(way.Id), way.IsPortal, way.From, IsDungeon(way.From.Block) ? way.From.Block : null));
                }
            }

            Spread();

            // gems and the like, for what can't be entered on foot
            foreach (var way in into.Where(w => !w.IsPortal && Find(w.Id).Count == 0 && (carriers.ContainsKey(w.Id) || givers.ContainsKey(w.Id) || sellers.ContainsKey(w.Id) || generators.ContainsKey(w.Id))).OrderBy(w => w.Id))
                result.TryAdd(way.To, new Way(NameOf(way.Id), false, null, null));

            Spread();

            return entrances = result;
        }

        private static string DungeonName(string portal)
        {
            var name = Regex.Replace(portal, @"^(Portal to |Entrance to |Gateway to )(the )?|( Surface)? Portal$", "", RegexOptions.IgnoreCase).Trim();

            return name == "" ? portal : name;
        }

        public string Describe(Spot spot)
        {
            if (!IsDungeon(spot.Block))
                return DescribeSurface(spot);

            if (!GetEntrances().TryGetValue(spot.Block, out var way))
                return $"in a dungeon without a known entrance ({spot.Block:X4})";

            static string Name(Way way) => way.IsPortal ? DungeonName(way.By) : way.By;

            var text = way.IsPortal ? $"in {Name(way)}" : $"where {Name(way)} takes you";
            var through = new List<string>();

            while (way.In is { } outer)
            {
                way = entrances[outer];
                through.Add(Name(way));
            }

            through.Reverse();

            if (through.Count > 0)
                text += $", through {string.Join(", then ", through)}";

            return way.From is { } from ? $"{text}, {(way.IsPortal ? "entrance" : "found")} at {DescribeSurface(from)}" : text;
        }

        private string DescribeSurface(Spot spot)
        {
            var (x, y) = ToMap(spot);
            // the client doesn't round, it cuts off
            static string Show(float value, char plus, char minus) => (Math.Floor(Math.Abs(value) * 10) / 10).ToString("0.0", CultureInfo.InvariantCulture) + (value >= 0 ? plus : minus);
            var text = $"{Show(y, 'N', 'S')}, {Show(x, 'E', 'W')}";

            if (towns.Count == 0)
                return text;

            var (name, distance) = towns.Select(t => (t.Name, MathF.Sqrt((t.X - x) * (t.X - x) + (t.Y - y) * (t.Y - y)))).MinBy(t => t.Item2);

            return distance <= NearTown ? $"{text} ({(distance < 0.7f ? "in" : "near")} {name})" : text;
        }

        private Source ToSource(string how, string who, string item, IEnumerable<Spot> spots)
        {
            // one for each landblock, those with the most of it first, and the surface before dungeons
            var places = spots.Distinct().GroupBy(s => s.Block).Select(g => (Spot: g.First(), Count: g.Count(), Dungeon: IsDungeon(g.Key), Known: !IsDungeon(g.Key) || GetEntrances().ContainsKey(g.Key))).ToList();

            // what nobody can reach only matters if there is nothing else
            if (places.Any(p => p.Known))
                places.RemoveAll(p => !p.Known);

            var texts = places.OrderBy(p => p.Dungeon).ThenByDescending(p => p.Count).ThenBy(p => p.Spot.Block).Select(p => Describe(p.Spot)).Distinct().ToList();

            return new Source(how, who, item, texts.Take(MaxPlaces).ToList(), Math.Max(0, texts.Count - MaxPlaces));
        }

        private IEnumerable<(string How, uint Who, uint Item, List<Spot> Spots)> FindItem(uint item)
        {
            yield return ("found", 0, item, Find(item));

            foreach (var chest in (generators.GetValueOrDefault(item) ?? []).Where(Chests.Contains))
                yield return ("chest", chest, item, Find(chest));

            foreach (var id in carriers.GetValueOrDefault(item) ?? [])
                yield return (Chests.Contains(id) ? "chest" : "drop", id, item, Find(id));

            foreach (var id in givers.GetValueOrDefault(item) ?? [])
                yield return ("given", id, item, Find(id));

            foreach (var id in sellers.GetValueOrDefault(item) ?? [])
                yield return ("sold", id, item, Find(id));
        }

        /// <summary>
        /// Where to get an item, best first
        /// </summary>
        public List<Source> GetItem(IEnumerable<uint> items)
        {
            var ids = items.Distinct().ToList();
            var sources = Combine(ids.SelectMany(FindItem));

            // only if there is no other way, as most things can be made into others
            if (sources.Count == 0)
                sources = ids.SelectMany(i => (recipes.GetValueOrDefault(i) ?? []).Where(r => r.Item1 != i && r.Item2 != i && NameOf(r.Item1) != "" && NameOf(r.Item2) != "").Select(r => new Source("made", $"{NameOf(r.Item1)} and {NameOf(r.Item2)}", NameOf(i), [], 0)))
                    .DistinctBy(s => (s.Who, s.Item)).Take(MaxSources).ToList();

            return sources;
        }

        private List<Source> Combine(IEnumerable<(string How, uint Who, uint Item, List<Spot> Spots)> all)
        {
            // an NPC that gives an item often carries it as well
            return all.Where(s => s.Spots.Count > 0).OrderBy(s => Array.IndexOf(Order, s.How)).GroupBy(s => (s.Who, s.Item)).SelectMany(g => g.Where(s => s.How == g.First().How)).GroupBy(s => (s.How, Who: NameOf(s.Who), Item: NameOf(s.Item)))
                .OrderBy(g => Array.IndexOf(Order, g.Key.How)).ThenByDescending(g => g.Sum(s => s.Spots.Count)).ThenBy(g => g.Key.Who, StringComparer.Ordinal)
                .Take(MaxSources).Select(g => ToSource(g.Key.How, g.Key.Who, g.Key.Item, g.SelectMany(s => s.Spots))).ToList();
        }

        /// <summary>
        /// Who gives a flag, and where to get the items that give it
        /// </summary>
        public List<Source> GetFlag(string flag)
        {
            var sources = Combine((flags.GetValueOrDefault(flag) ?? []).Select(s => (s.How, s.Id, 0u, Find(s.Id))));
            var items = flagItems.GetValueOrDefault(flag) ?? [];

            sources.AddRange(Combine(items.Where(i => Chests.Contains(i) || Fixed.Contains(i)).Select(i => ("at", i, 0u, Find(i)))));
            sources.AddRange(GetItem(items.Where(i => !Chests.Contains(i) && !Fixed.Contains(i))));

            return sources.Take(MaxSources).ToList();
        }

        public List<Source> GetNpcs(IEnumerable<uint> npcs) => Combine(npcs.Select(n => ("at", n, 0u, Find(n))));

        public IEnumerable<uint> GetFlagItems(string flag) => flagItems.GetValueOrDefault(flag) ?? [];
    }
}
