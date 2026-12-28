using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;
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
        /// <param name="Indoors">In a building, or in a cave below normal land</param>
        public record struct Spot(ushort Block, float X, float Y, bool Indoors = false);

        /// <summary>
        /// Coordinates as the game shows them, north and east are positive
        /// </summary>
        public record struct Point(float Ns, float Ew);

        public record Marker(string Name, float Ns, float Ew);

        /// <param name="To">What it leads into, or where in the open</param>
        /// <param name="Dungeon">If there is something to fight in there. Halls, shops and the Town Network are only portals</param>
        /// <param name="Needs">The lowest level it lets in, 0 if it doesn't ask</param>
        /// <param name="UpTo">The highest level, or null</param>
        /// <param name="Asks">If it asks for a flag: the quest that gives it, or empty if no quest does</param>
        public record PortalMarker(string Name, float Ns, float Ew, string To, bool Dungeon, int Needs, int? UpTo, string Asks);

        public record WorldMap(IReadOnlyList<Marker> Towns, IReadOnlyList<Marker> Lifestones, IReadOnlyList<PortalMarker> Portals);

        /// <summary>
        /// One way to get at something
        /// </summary>
        /// <param name="How">at: talk to Who, or use it. kill: defeat Who. For an item: found, chest (in Who), drop (Who carries it), sold, given (by Who), made (from Who)</param>
        /// <param name="At">The best places, in words</param>
        /// <param name="More">How many more places there are</param>
        /// <param name="Needs">The level that a portal or an NPC asks for, at the easiest of the places. 0 if none does</param>
        /// <param name="Danger">About the level of the creatures there, at the easiest of the places. 0 if there are none</param>
        /// <param name="UpTo">The highest level that portals let in, where they let in the highest</param>
        /// <param name="Part">Only what something else is made from</param>
        /// <param name="Known">If the levels are known</param>
        /// <param name="Points">Where those places are on the map, for a dungeon its entrance. Null for a place that isn't on the map</param>
        public record Source(string How, string Who, string Item, IReadOnlyList<string> At, int More, int Needs = 0, int Danger = 0, int UpTo = int.MaxValue, bool Part = false, bool Known = true, IReadOnlyList<Point?> Points = null)
        {
            /// <summary>
            /// All areas it is in, not only the best
            /// </summary>
            [JsonIgnore]
            public IReadOnlyCollection<Area> Areas { get; init; } = [];
        }

        /// <param name="Cave">Below normal land, which has the same landblock</param>
        public record struct Area(ushort Block, bool Cave);

        /// <summary>
        /// How strong a character should be. Not known if nobody knows how to get it
        /// </summary>
        public record struct Level(int Needs, int Danger, int UpTo, bool Known)
        {
            public static readonly Level None = new(0, 0, int.MaxValue, true), Unknown = new(0, 0, int.MaxValue, false);

            /// <summary>
            /// The level of a character for it. Creatures may be a bit stronger
            /// </summary>
            public int Character => Math.Max(Needs, (int)Math.Ceiling((Danger - 5) / 1.1));

            /// <summary>
            /// For both
            /// </summary>
            public Level And(Level other) => new(Math.Max(Needs, other.Needs), Math.Max(Danger, other.Danger), Math.Min(UpTo, other.UpTo), Known && other.Known);
        }

        /// <param name="By">The portal, or whatever else brings players there</param>
        /// <param name="From">Where it is, or null for something that players carry</param>
        /// <param name="Flag">The flag that it asks for, if any</param>
        /// <param name="In">The dungeon or island that the way starts in, or null if it doesn't start in one</param>
        /// <param name="Random">It appears somewhere in the wild, and From is only one of many places</param>
        private record Way(string By, bool IsPortal, Spot? From, ushort? In, int Needs, int UpTo, string Flag, bool Random = false);

        private const int MaxPlaces = 3;
        private const int MaxSources = 6;
        private const int MaxParts = 8;
        private const int EnoughPlaces = 100;
        private const int MaxDepth = 4;             // generators of generators
        private const int ManyPlaces = 100;         // what is in more is there by chance. The Town Network has 52 portals
        private const float NearTown = 6;           // on the map, a landblock is 0.8
        private const float InTown = 0.7f;
        private const float Sight = 350;            // meters
        private const int FewCreatures = 3, Nearest = 9;

        private static readonly string[] Order = ["at", "kill", "found", "chest", "given", "drop", "sold", "made"];

        public Dictionary<uint, string> Names { get; } = new();
        public HashSet<uint> Chests { get; } = new();

        /// <summary>
        /// What nobody can pick up, such as portals and doors
        /// </summary>
        public HashSet<uint> Fixed { get; } = new();

        public Func<ushort, bool> IsDungeon { get; init; } = _ => false;

        /// <summary>
        /// If there is a cave below normal land, and not only houses
        /// </summary>
        public Func<ushort, bool> HasCave { get; init; } = _ => false;

        /// <summary>
        /// The dungeons that new characters begin in
        /// </summary>
        public HashSet<ushort> Starts { get; } = new();

        /// <summary>
        /// The island that a landblock is on, or null for the mainland. It takes a portal to get there, as with a dungeon
        /// </summary>
        public Func<ushort, ushort?> IslandOf { get; init; } = _ => null;

        /// <summary>
        /// The quests that flags belong to
        /// </summary>
        public Dictionary<string, string> Quests { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// The flags that portals ask for
        /// </summary>
        public Dictionary<uint, string> PortalFlags { get; } = new();

        /// <summary>
        /// The levels of what can be fought, and the lowest and highest levels that portals let in
        /// </summary>
        public Dictionary<uint, int> Levels { get; } = new();
        public Dictionary<uint, int> PortalLevels { get; } = new();
        public Dictionary<uint, int> PortalMaxLevels { get; } = new();

        public Dictionary<uint, Spot> PortalTargets { get; } = new();
        public HashSet<uint> Lifestones { get; } = new();

        private readonly Dictionary<uint, List<Spot>> placed = new();
        private readonly Dictionary<uint, HashSet<uint>> generators = new();
        private readonly Dictionary<uint, HashSet<uint>> carriers = new(), sellers = new(), givers = new();
        private readonly Dictionary<uint, HashSet<(uint Source, uint Target, int Needs)>> recipes = new();
        private readonly Dictionary<uint, HashSet<(uint? Takes, uint Gives)>> trades = new();
        private readonly Dictionary<string, Dictionary<(uint Id, string How), List<(int Needs, IReadOnlyCollection<string> After)>>> flags = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, HashSet<uint>> handIns = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> talks = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, HashSet<uint>> flagItems = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<(uint Id, ushort To, bool IsPortal)> ways = new();
        private readonly List<(string Name, float X, float Y)> towns = new();
        private readonly Dictionary<uint, List<Spot>> found = new();
        private Dictionary<ushort, Way> entrances;
        private Dictionary<ushort, int> dangers;
        private Dictionary<ushort, List<(float X, float Y, int Level)>> creatures;
        private readonly Dictionary<string, Level?> flagLevels = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<uint, Level?> itemLevels = new();
        private readonly Dictionary<Spot, int> dangersAround = new();
        private readonly Dictionary<Spot, string> texts = new();

        private static TValue Remember<TKey, TValue>(Dictionary<TKey, TValue> known, TKey key, Func<TKey, TValue> find)
        {
            return known.TryGetValue(key, out var value) ? value : known[key] = find(key);
        }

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

        /// <param name="takes">What it wants for it, or null if it gives it to whoever asks</param>
        public void AddTrade(uint npc, uint? takes, uint gives) => Add(trades, npc, (takes, gives));

        /// <param name="needs">About the level for the skill it takes</param>
        public void AddRecipe(uint source, uint target, uint result, int needs = 0) => Add(recipes, result, (source, target, needs));

        /// <summary>
        /// About the level at which somebody who uses a skill gets it this high, with some spells
        /// </summary>
        public static int GetLevelForSkill(int skill) => Math.Max(0, (int)((skill - 100) / 2.5));

        /// <summary>
        /// Talking to it, or defeating it, gives the flag
        /// </summary>
        /// <param name="needs">The level it asks for</param>
        /// <param name="after">The flags it asks for</param>
        public void AddFlag(string flag, uint id, bool byDeath, int needs = 0, IReadOnlyCollection<string> after = null)
        {
            if (!flags.TryGetValue(flag, out var givers))
                flags[flag] = givers = new();

            var key = (id, byDeath ? "kill" : "at");

            if (!givers.TryGetValue(key, out var ways))
                givers[key] = ways = new();

            ways.Add((needs, after ?? []));
        }

        /// <summary>
        /// An NPC gives the flag for this item. Without an item, there is a way to get it for nothing
        /// </summary>
        public void AddHandIn(string flag, uint? item)
        {
            if (item.HasValue)
                Add(handIns, flag, item.Value);
            else
                talks.Add(flag);
        }

        /// <summary>
        /// The items that an NPC gives the flag for. Any of them is enough
        /// </summary>
        public IEnumerable<uint> GetHandIns(string flag) => talks.Contains(flag) ? [] : handIns.GetValueOrDefault(flag) ?? [];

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

        private static Point ToPoint(Spot spot) => ToMap(spot) is var (x, y) ? new(MathF.Round(y, 3), MathF.Round(x, 3)) : default;

        /// <summary>
        /// Where to go on the map: the place, or the entrance of the dungeon it is in. Null if there is none
        /// </summary>
        public Point? GetPoint(Spot spot)
        {
            while (IsDungeon(spot.Block))
            {
                if (!GetEntrances().TryGetValue(spot.Block, out var way) || way.From is not { } from || way.Random)
                    return null;

                spot = from;
            }

            return ToPoint(spot);
        }

        /// <summary>
        /// What the map of the world shows
        /// </summary>
        public WorldMap GetMap()
        {
            IEnumerable<(uint Id, Point At)> Outdoors(IEnumerable<uint> ids) => ids.SelectMany(id => Find(id).Where(s => !IsDungeon(s.Block)).Select(s => (id, ToPoint(s))));

            // where there is something to fight inside
            var fights = Levels.Keys.SelectMany(Find).Where(s => s.Indoors || IsDungeon(s.Block)).Select(s => s.Block).ToHashSet();

            var portals = Outdoors(PortalTargets.Keys.Where(id => NameOf(id) != "" && !IsRandom(id) && !IsExit(id))).Select(p =>
            {
                var to = PortalTargets[p.Id];
                var inside = to.Indoors || IsDungeon(to.Block);
                // the creatures of an arena only come when somebody starts a fight
                var dungeon = inside && !NameOf(p.Id).Contains("Black Market") && (IsDungeon(to.Block) || HasCave(to.Block)) && (fights.Contains(to.Block) || Regex.IsMatch(NameOf(p.Id), "Gauntlet|Arena"));
                var asks = !PortalFlags.TryGetValue(p.Id, out var flag) ? null : Quests.GetValueOrDefault(flag) ?? "";

                return new PortalMarker(NameOf(p.Id), p.At.Ns, p.At.Ew, inside ? DungeonName(NameOf(p.Id)) : DescribeSurface(to), dungeon, PortalLevels.GetValueOrDefault(p.Id), PortalMaxLevels.TryGetValue(p.Id, out var upTo) ? upTo : null, asks);
            });

            return new(towns.Select(t => new Marker(t.Name, MathF.Round(t.Y, 3), MathF.Round(t.X, 3))).Distinct().OrderBy(t => t.Name, StringComparer.Ordinal).ToList(),
                Outdoors(Lifestones).Select(l => new Marker(NameOf(l.Id), l.At.Ns, l.At.Ew)).Distinct().ToList(),
                portals.Distinct().OrderBy(p => p.Name, StringComparer.Ordinal).ToList());
        }

        /// <param name="Count">In how many places it is</param>
        /// <param name="Dungeons">The dungeons it is in, in words, those with the most of it first</param>
        /// <param name="More">How many more dungeons there are</param>
        /// <param name="Outdoors">In words, if it is only in a few places</param>
        /// <param name="Points">On the map, without those in dungeons</param>
        public record Homes(int Count, IReadOnlyList<Home> Dungeons, int More, IReadOnlyList<string> Outdoors, IReadOnlyList<Point> Points);

        public record Home(string At, int Count);

        private const int MaxDungeons = 30, FewPlaces = 4, ManyPoints = 1500;

        public bool IsSomewhere(uint id) => Find(id).Count > 0;

        /// <summary>
        /// Everywhere that creatures are. Null if there is no known way to any of them
        /// </summary>
        public Homes GetHomes(IEnumerable<uint> ids)
        {
            var spots = ids.SelectMany(Find).Distinct().Where(s => !IsDungeon(s.Block) || GetEntrances().ContainsKey(s.Block)).ToList();

            if (spots.Count == 0)
                return null;

            var dungeons = spots.Where(s => IsDungeon(s.Block)).GroupBy(s => s.Block).Select(g => new Home(Remember(texts, g.First(), Describe), g.Count()))
                .GroupBy(h => h.At).Select(g => new Home(g.Key, g.Sum(h => h.Count))).OrderByDescending(h => h.Count).ThenBy(h => h.At, StringComparer.Ordinal).ToList();

            var outdoors = spots.Where(s => !IsDungeon(s.Block)).ToList();

            // a tenth of a coordinate is 24 meters, and a landblock is 0.8
            List<Point> Round(double step) => outdoors.Select(ToPoint).Select(p => new Point(MathF.Round((float)(Math.Round(p.Ns / step) * step), 1), MathF.Round((float)(Math.Round(p.Ew / step) * step), 1))).Distinct().ToList();

            var points = Round(0.1);

            for (var step = 0.8; points.Count > ManyPoints; step *= 1.5)
                points = Round(step);

            return new(spots.Count, dungeons.Take(MaxDungeons).ToList(), Math.Max(0, dungeons.Count - MaxDungeons),
                points.Count > FewPlaces ? [] : outdoors.Select(s => Remember(texts, s, Describe)).Distinct().Take(FewPlaces).ToList(), points);
        }

        /// <summary>
        /// What can only be entered by a portal: the dungeon, or the island. Null for the mainland
        /// </summary>
        private ushort? Inside(ushort block) => IsDungeon(block) ? block : IslandOf(block);

        private string NameOf(uint id) => Names.GetValueOrDefault(id) ?? "";

        /// <summary>
        /// Everywhere it stands or appears, but not inside of a chest
        /// </summary>
        private List<Spot> Find(uint id)
        {
            if (found.TryGetValue(id, out var spots))
                return spots;

            var (all, seen, next) = (new HashSet<Spot>(), new HashSet<uint> { id }, new List<uint> { id });

            for (var depth = 0; depth <= MaxDepth && next.Count > 0; depth++)
            {
                foreach (var at in next)
                    all.UnionWith(placed.GetValueOrDefault(at) ?? []);

                next = next.SelectMany(at => generators.GetValueOrDefault(at) ?? []).Where(g => !Chests.Contains(g) && seen.Add(g)).ToList();
            }

            return found[id] = all.ToList();
        }

        /// <summary>
        /// The way out of a cave below normal land. It has the coordinates of the land above
        /// </summary>
        private bool IsExit(uint id) => PortalTargets.TryGetValue(id, out var to) && !IsDungeon(to.Block) && Regex.IsMatch(NameOf(id), @"\b(Surface|Exit)\b", RegexOptions.IgnoreCase);

        private bool IsRandom(uint id) => Find(id).Count > ManyPlaces;

        /// <summary>
        /// The shortest way into each dungeon, by the number of portals
        /// </summary>
        private Dictionary<ushort, Way> GetEntrances()
        {
            if (entrances != null)
                return entrances;

            var result = new Dictionary<ushort, Way>();
            var into = ways.Where(w => NameOf(w.Id) != "").Select(w => (w.Id, To: Inside(w.To), w.IsPortal)).Where(w => w.To.HasValue).Select(w => (w.Id, To: w.To.Value, w.IsPortal)).ToList();
            var all = into.SelectMany(w => Find(w.Id).Select(s => (w.Id, w.To, w.IsPortal, From: s, In: Inside(s.Block)))).Where(w => w.In != w.To)
                .OrderByDescending(w => w.IsPortal).ThenBy(w => PortalFlags.ContainsKey(w.Id)).ThenByDescending(w => PortalMaxLevels.GetValueOrDefault(w.Id, int.MaxValue)).ThenBy(w => PortalLevels.GetValueOrDefault(w.Id)).ThenBy(w => IsRandom(w.Id)).ThenBy(w => w.From.Block).ThenBy(w => w.Id).ToList();

            foreach (var start in Starts)
                result[start] = new Way("the Training Academy, where new characters start", true, null, null, 0, int.MaxValue, null);

            // many islands have a short way that asks for a level, and a free one through the Town Network
            void Spread(bool onlyFreeCrossings)
            {
                for (var changed = true; changed;)
                {
                    changed = false;
                    var known = result.Keys.ToHashSet();

                    foreach (var way in all.Where(w => !known.Contains(w.To) && !(onlyFreeCrossings && !IsDungeon(w.To) && IsHard(w.Id)) && (w.In is not { } outer || known.Contains(outer))))
                        changed |= result.TryAdd(way.To, new Way(NameOf(way.Id), way.IsPortal, way.From, way.In, PortalLevels.GetValueOrDefault(way.Id), PortalMaxLevels.GetValueOrDefault(way.Id, int.MaxValue), PortalFlags.GetValueOrDefault(way.Id), IsRandom(way.Id)));
                }
            }

            bool IsHard(uint id) => PortalFlags.ContainsKey(id) || PortalLevels.GetValueOrDefault(id) > 1 || IsRandom(id);

            Spread(true);
            Spread(false);

            // gems and the like, for what can't be entered on foot
            foreach (var way in into.Where(w => !w.IsPortal && Find(w.Id).Count == 0 && (carriers.ContainsKey(w.Id) || givers.ContainsKey(w.Id) || sellers.ContainsKey(w.Id) || generators.ContainsKey(w.Id))).OrderBy(w => w.Id))
                result.TryAdd(way.To, new Way(NameOf(way.Id), false, null, null, 0, int.MaxValue, null));

            Spread(false);

            return entrances = result;
        }

        /// <summary>
        /// About how strong the creatures of a landblock are: a quarter of them is stronger
        /// </summary>
        private int GetDanger(ushort block)
        {
            dangers ??= Levels.SelectMany(l => Find(l.Key).Select(s => (s.Block, Level: l.Value))).GroupBy(l => l.Block)
                .ToDictionary(g => g.Key, g => g.Select(l => l.Level).Order().ElementAt(g.Count() * 3 / 4));

            return dangers.GetValueOrDefault(block);
        }

        /// <summary>
        /// About how strong the nearest creatures around a place in the open are. In a town, nobody has to fight
        /// </summary>
        private int GetDangerAround(Spot spot)
        {
            var (x, y) = ToMap(spot);

            if (towns.Any(t => Distance(t.X - x, t.Y - y) < InTown))
                return 0;

            creatures ??= Levels.SelectMany(l => Find(l.Key).Select(s => (s.Block, Creature: (s.X, s.Y, l.Value)))).GroupBy(l => l.Block).ToDictionary(g => g.Key, g => g.Select(l => l.Creature).ToList());

            var near = new List<(float Distance, int Level)>();

            for (var east = -2; east <= 2; east++)
                for (var north = -2; north <= 2; north++)
                {
                    var (blockX, blockY) = ((spot.Block >> 8) + east, (spot.Block & 0xFF) + north);

                    if (blockX is >= 0 and <= 0xFF && blockY is >= 0 and <= 0xFF && creatures.TryGetValue((ushort)(blockX << 8 | blockY), out var here))
                        near.AddRange(here.Select(c => (Distance(c.X + east * 192 - spot.X, c.Y + north * 192 - spot.Y), c.Level)).Where(c => c.Item1 < Sight));
                }

            var levels = near.OrderBy(c => c.Distance).Take(Nearest).Select(c => c.Level).Order().ToList();

            return levels.Count < FewCreatures ? 0 : levels[levels.Count / 2];
        }

        /// <summary>
        /// The middle of the cell, so that not every step is another place
        /// </summary>
        private static Spot ToCell(Spot spot) => new(spot.Block, MathF.Floor(spot.X / 24) * 24 + 12, MathF.Floor(spot.Y / 24) * 24 + 12);

        private static float Distance(float x, float y) => MathF.Sqrt(x * x + y * y);

        /// <summary>
        /// The levels that all portals on the way let in, or that it takes to get the flags they ask for
        /// </summary>
        private (int Needs, int UpTo) GetLimits(ushort block)
        {
            var (needs, upTo) = (0, int.MaxValue);

            for (var at = Inside(block); at is { } inside && GetEntrances().TryGetValue(inside, out var way); at = way.In)
                (needs, upTo) = (Math.Max(needs, Math.Max(way.Needs, way.Flag == null ? 0 : GetFlagLevel(way.Flag).Character)), Math.Min(upTo, way.UpTo));

            return (needs, upTo);
        }

        private static string DungeonName(string portal)
        {
            var name = Regex.Replace(portal, @"^(Portal to |Entrance to |Gateway to )(the )?|( Surface)? Portal$", "", RegexOptions.IgnoreCase).Trim();

            return name == "" ? portal : name;
        }

        public string Describe(Spot spot)
        {
            if (!IsDungeon(spot.Block))
                return DescribeSurface(spot) + (IslandOf(spot.Block) is { } island && GetEntrances().TryGetValue(island, out var over) ? DescribeCrossing(over) : "");

            if (!GetEntrances().TryGetValue(spot.Block, out var way))
                return $"in a dungeon without a known entrance ({spot.Block:X4})";

            var text = way.IsPortal ? $"in {Name(way)}" : $"where {Name(way)} takes you";
            var through = new List<string>();
            var asks = Asks(way);
            var crossing = "";

            while (way.In is { } outer)
            {
                var next = entrances[outer];

                // an island isn't a dungeon to go through
                if (!IsDungeon(outer))
                {
                    crossing = DescribeCrossing(next);
                    break;
                }

                way = next;
                asks = Asks(way) is var also && asks.Contains(also) ? asks : asks + also;
                through.Add(Name(way));
            }

            through.Reverse();

            if (through.Count > 0)
                text += $", through {string.Join(", then ", through)}";

            if (way.Random)
                return $"{text}, {(way.IsPortal ? "its portal" : "which")} appears at random places in the wild{asks}{crossing}";

            return way.From is { } from ? $"{text}, {(way.IsPortal ? "entrance" : "found")} at {DescribeSurface(from)}{asks}{crossing}" : text + asks;
        }

        private static string Name(Way way) => way.IsPortal ? DungeonName(way.By) : way.By;

        /// <summary>
        /// The quest that has to be done before a portal lets anybody in
        /// </summary>
        private string Asks(Way way) => way.Flag == null ? "" : Quests.TryGetValue(way.Flag, out var quest) ? $", opens with {quest}" : ", opens with a flag";

        private string DescribeCrossing(Way way)
        {
            // most islands have towns that anybody can get to
            if (way.Flag == null && way.Needs <= 1)
                return "";

            var text = $", reached through {Name(way)}";

            if (way.From is not { } from)
                return text;

            if (way.Random)
                return $"{text}, which appears at random places in the wild{Asks(way)}";

            return way.In is { } inside && IsDungeon(inside) ? $"{text}{Asks(way)}, {Describe(from)}" : $"{text} at {DescribeSurface(from)}{Asks(way)}{(way.In is { } island && GetEntrances().TryGetValue(island, out var next) ? DescribeCrossing(next) : "")}";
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

            return distance <= NearTown ? $"{text} ({(distance < InTown ? "in" : "near")} {name})" : text;
        }

        private Area GetArea(Spot spot) => new(spot.Block, IsCave(spot.Block, spot.Indoors));

        public bool IsCave(ushort block, bool indoors) => indoors && !IsDungeon(block) && HasCave(block);

        /// <returns>What players call the dungeon, after the portal into it. Null for anything else</returns>
        public string GetDungeonName(ushort block) => IsDungeon(block) && GetEntrances().TryGetValue(block, out var way) && way.IsPortal ? Name(way) : null;

        private Source ToSource(string how, string who, string item, IEnumerable<(Spot Spot, int Level, int Needs)> all)
        {
            // one for each landblock, those with the most of it first, and the surface before dungeons
            var spots = all.Distinct().ToList();
            var places = spots.Select(s => s.Spot).Distinct().GroupBy(s => s.Block).Select(g => (Spot: g.First(), Count: g.Count(), Dungeon: IsDungeon(g.Key), Known: !IsDungeon(g.Key) || GetEntrances().ContainsKey(g.Key))).ToList();

            // such as the older copies of the Training Academy, that nobody gets to
            if (places.Any(p => p.Known))
                places.RemoveAll(p => !p.Known);

            // what nobody can reach only matters if there is nothing else
            if (places.Any(p => p.Known))
                places.RemoveAll(p => !p.Known);

            var texts = places.OrderBy(p => p.Dungeon).ThenByDescending(p => p.Count).ThenBy(p => p.Spot.Block).Select(p => (Text: Remember(this.texts, p.Spot, Describe), p.Spot)).DistinctBy(p => p.Text).ToList();

            var kept = places.Select(p => p.Spot.Block).ToHashSet();
            var reachable = spots.Where(s => kept.Contains(s.Spot.Block)).ToList();

            // some plants are in ten thousands of places. A part of them is enough to find an easy one
            var every = how is "kill" or "drop" ? 1 : reachable.Count / EnoughPlaces + 1;
            var (needs, danger) = reachable.Where((_, i) => i % every == 0)
                .Select(s => (Needs: Math.Max(s.Needs, GetLimits(s.Spot.Block).Needs), Danger: Math.Max(how is "kill" or "drop" ? s.Level : 0, IsDungeon(s.Spot.Block) ? GetDanger(s.Spot.Block) : how is "kill" or "drop" && s.Level > 0 ? 0 : Remember(dangersAround, ToCell(s.Spot), GetDangerAround))))
                .MinBy(l => (Math.Max(l.Needs, l.Danger), l.Needs + l.Danger));

            return new Source(how, who, item, texts.Take(MaxPlaces).Select(t => t.Text).ToList(), Math.Max(0, texts.Count - MaxPlaces), needs, danger, kept.Select(b => GetLimits(b).UpTo).DefaultIfEmpty(int.MaxValue).Max(), Points: texts.Take(MaxPlaces).Select(t => GetPoint(t.Spot)).ToList()) { Areas = reachable.Select(s => GetArea(s.Spot)).ToHashSet() };
        }

        private IEnumerable<(string How, uint Who, uint Item, List<Spot> Spots)> FindItem(uint item)
        {
            yield return ("found", 0, item, Find(item));

            foreach (var chest in (generators.GetValueOrDefault(item) ?? []).Where(Chests.Contains))
                yield return ("chest", chest, item, Find(chest));

            // some bosses carry a generator, which puts the items on the ground when they die
            foreach (var id in (generators.GetValueOrDefault(item) ?? []).Append(item).SelectMany(i => carriers.GetValueOrDefault(i) ?? []).Distinct())
                yield return (Chests.Contains(id) ? "chest" : "drop", id, item, Find(id));

            foreach (var id in givers.GetValueOrDefault(item) ?? [])
                yield return ("given", id, item, Find(id));

            foreach (var id in sellers.GetValueOrDefault(item) ?? [])
                yield return ("sold", id, item, Find(id));
        }

        /// <summary>
        /// Where to get an item, best first
        /// </summary>
        public List<Source> GetItem(IEnumerable<uint> items, int max = MaxSources)
        {
            var ids = items.Distinct().ToList();
            var sources = Combine(ids.SelectMany(FindItem), max: max);

            // only if there is no other way, as most things can be made into others
            if (sources.Count > 0)
                return sources;

            var made = ids.SelectMany(i => (recipes.GetValueOrDefault(i) ?? []).Where(r => r.Source != i && r.Target != i && NameOf(r.Source) != "" && NameOf(r.Target) != "").Select(r => (Item: i, Recipe: r, Level: GetItemLevel(r.Source).And(GetItemLevel(r.Target)))))
                .OrderByDescending(m => m.Level.Known).ThenBy(m => Math.Max(m.Level.Character, m.Recipe.Needs)).ThenBy(m => m.Item).ThenBy(m => m.Recipe.Source).ThenBy(m => m.Recipe.Target)
                .DistinctBy(m => (NameOf(m.Item), NameOf(m.Recipe.Source), NameOf(m.Recipe.Target))).Take(MaxSources / 2).ToList();

            sources = made.Select(m => new Source("made", $"{NameOf(m.Recipe.Source)} and {NameOf(m.Recipe.Target)}", NameOf(m.Item), [], 0, Math.Max(m.Level.Needs, m.Recipe.Needs), m.Level.Danger, m.Level.UpTo, false, m.Level.Known)).ToList();

            // tools are sold everywhere, but the rest has to come from somewhere
            var parts = made.Take(1).SelectMany(m => GetParts(m.Item)).Distinct().Select(p => FindItem(p).ToList()).Where(from => !from.Any(f => f.How == "sold" && f.Spots.Count > 0)).Select(from => Combine(from)).Where(p => p.Count > 0).ToList();

            // with many parts, only the best way to get each of them
            return sources.Concat(parts.SelectMany(p => parts.Count > 2 ? p.OrderBy(s => Math.Max(s.Needs, s.Danger)).Take(1) : p).Take(MaxParts).Select(s => s with { Part = true })).ToList();
        }

        /// <summary>
        /// What has to be found to make something. A bag that is filled bit by bit is made from itself, and what goes in
        /// </summary>
        private List<uint> GetParts(uint item)
        {
            var (parts, seen, next) = (new List<uint>(), new HashSet<uint> { item }, new Stack<uint>([item]));

            while (next.TryPop(out var at))
            {
                if (at != item && FindItem(at).Any(f => f.Spots.Count > 0))
                {
                    parts.Add(at);
                    continue;
                }

                var best = (recipes.GetValueOrDefault(at) ?? []).Where(r => r.Source != at && r.Target != at).OrderByDescending(r => GetItemLevel(r.Source).And(GetItemLevel(r.Target)).Known).ThenBy(r => r.Source).ThenBy(r => r.Target).Take(1);

                foreach (var part in best.SelectMany(r => new[] { r.Target, r.Source }).Where(seen.Add))
                    next.Push(part);
            }

            return parts;
        }

        /// <summary>
        /// The easiest of some ways to get something
        /// </summary>
        public static Level Easiest(IReadOnlyCollection<Source> sources)
        {
            // who hands out a kill task isn't what has to be killed
            var ways = sources.Where(s => s.How == "kill").ToList();

            if (ways.Count == 0)
                ways = sources.Where(s => !s.Part && s.Known).ToList();

            if (ways.Count == 0)
                return Level.Unknown;

            var easiest = ways.MinBy(s => (Math.Max(s.Needs, s.Danger), s.Needs + s.Danger));

            return new Level(easiest.Needs, easiest.Danger, ways.Max(s => s.UpTo), true);
        }

        private Level GetItemLevel(uint item)
        {
            if (itemLevels.TryGetValue(item, out var known))
                return known ?? Level.Unknown;      // it is made from itself

            itemLevels[item] = null;

            return (itemLevels[item] = Easiest(GetItem([item]))).Value;
        }

        /// <summary>
        /// How strong a character should be to get a flag
        /// </summary>
        private Level GetFlagLevel(string flag)
        {
            if (flagLevels.TryGetValue(flag, out var known))
                return known ?? Level.None;         // it asks for itself, such as the way back

            flagLevels[flag] = null;

            var level = Easiest(GetFlag(flag));

            if (GetHandIns(flag).ToList() is { Count: > 0 } items)
                level = level.And(Easiest(GetItem(items)));

            return (flagLevels[flag] = level).Value;
        }

        private List<Source> Combine(IEnumerable<(string How, uint Who, uint Item, List<Spot> Spots)> all, Func<(uint Id, string How), int> needs = null, int max = MaxSources)
        {
            // an NPC that gives an item often carries it as well
            return all.Where(s => s.Spots.Count > 0).OrderBy(s => Array.IndexOf(Order, s.How)).GroupBy(s => (s.Who, s.Item)).SelectMany(g => g.Where(s => s.How == g.First().How)).GroupBy(s => (s.How, Who: NameOf(s.Who), Item: NameOf(s.Item)))
                .OrderBy(g => Array.IndexOf(Order, g.Key.How)).ThenByDescending(g => g.Sum(s => s.Spots.Count)).ThenBy(g => g.Key.Who, StringComparer.Ordinal)
                .Take(max).Select(g => ToSource(g.Key.How, g.Key.Who, g.Key.Item, g.SelectMany(s => s.Spots.Select(p => (p, Levels.GetValueOrDefault(s.Who), needs?.Invoke((s.Who, s.How)) ?? 0))))).ToList();
        }

        /// <summary>
        /// Who gives a flag, and where to get the items that give it
        /// </summary>
        public List<Source> GetFlag(string flag, int max = MaxSources)
        {
            var by = flags.GetValueOrDefault(flag) ?? [];
            // it appears when a creature dies, or it is something that creatures carry, and gives the flag when it is used
            var spawned = by.Keys.Where(k => k.How == "at" && !placed.ContainsKey(k.Id) && generators.TryGetValue(k.Id, out var from) && from.All(Levels.ContainsKey)).ToHashSet();
            var used = by.Keys.Where(k => k.How == "at" && carriers.ContainsKey(k.Id) && !Fixed.Contains(k.Id) && !Chests.Contains(k.Id)).Select(k => k.Id).ToHashSet();
            var sources = Combine(by.Keys.Where(k => !used.Contains(k.Id)).SelectMany(k => spawned.Contains(k) ? generators[k.Id].Select(g => ("kill", g, 0u, Find(g))) : [(k.How, k.Id, 0u, Find(k.Id))]), key => !by.TryGetValue(key, out var asked) ? 0 : asked.Min(w => w.After.Where(f => !f.Equals(flag, StringComparison.OrdinalIgnoreCase)).Select(f => GetFlagLevel(f).Character).Append(w.Needs).Max()), max);
            var items = (flagItems.GetValueOrDefault(flag) ?? []).Concat(used).ToHashSet();

            sources.AddRange(Combine(items.Where(i => Chests.Contains(i) || Fixed.Contains(i)).Select(i => ("at", i, 0u, Find(i))), max: max));
            sources.AddRange(GetItem(items.Where(i => !Chests.Contains(i) && !Fixed.Contains(i)), max));

            return sources.Take(max).ToList();
        }

        public List<Source> GetNpcs(IEnumerable<uint> npcs, int max = MaxSources) => Combine(npcs.Select(n => ("at", n, 0u, Find(n))), max: max);

        /// <summary>
        /// If it stands or appears somewhere that players can get to
        /// </summary>
        public bool CanReach(uint id) => Find(id).Any(s => !IsDungeon(s.Block) || GetEntrances().ContainsKey(s.Block));

        /// <summary>
        /// The ways to get an item that players can get to, as in Source. Who is 0 for an item that lies around
        /// </summary>
        public IEnumerable<(string How, uint Who)> GetHow(uint item) => FindItem(item).Where(f => f.Spots.Any(s => !IsDungeon(s.Block) || GetEntrances().ContainsKey(s.Block))).Select(f => (f.How, f.Who));

        /// <summary>
        /// All ways to get some items, best first, but not how to make them
        /// </summary>
        public List<Source> GetWays(IEnumerable<uint> items, Func<string, uint, bool> isWanted)
        {
            return Combine(items.SelectMany(FindItem).Where(f => isWanted(f.How, f.Who) && f.Spots.Any(s => !IsDungeon(s.Block) || GetEntrances().ContainsKey(s.Block))), max: int.MaxValue);
        }

        /// <summary>
        /// Who gives the flag when somebody talks to them, or gives them something
        /// </summary>
        public IEnumerable<uint> GetTalks(string flag) => (flags.GetValueOrDefault(flag)?.Keys ?? Enumerable.Empty<(uint Id, string How)>()).Where(k => k.How == "at").Select(k => k.Id);

        /// <summary>
        /// All flags that something in the world gives, each with one way to get it
        /// </summary>
        public Dictionary<string, string> GetFlags()
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var (flag, ids) in flagItems)
                result.TryAdd(flag, $"{(ids.All(Chests.Contains) ? "Open" : "Pick up")} {NameOf(ids.First())}");

            foreach (var (flag, by) in flags)
                result.TryAdd(flag, by.Keys.OrderByDescending(k => CanReach(k.Id)).Select(k => $"{(k.How == "kill" ? "Defeat" : "From")} {NameOf(k.Id)}").First());

            return result;
        }

        public IEnumerable<(uint? Takes, uint Gives)> GetTrades(uint npc) => trades.GetValueOrDefault(npc) ?? [];

        public IEnumerable<uint> GetSellers(uint item) => sellers.GetValueOrDefault(item) ?? [];
        public IEnumerable<uint> GetGivers(uint item) => givers.GetValueOrDefault(item) ?? [];
        public IEnumerable<(uint Source, uint Target, uint Result)> GetRecipes() => recipes.SelectMany(r => r.Value.Select(p => (p.Source, p.Target, r.Key)));

        /// <summary>
        /// The best place where somebody stands, in words
        /// </summary>
        public string GetPlace(uint id) => ToSource("at", NameOf(id), "", Find(id).Select(s => (s, 0, 0))).At[0];

        public IEnumerable<uint> GetFlagItems(string flag) => flagItems.GetValueOrDefault(flag) ?? [];
    }
}
