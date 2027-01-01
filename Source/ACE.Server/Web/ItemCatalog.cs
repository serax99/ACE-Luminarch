using System;
using System.Collections.Generic;
using System.Linq;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. The items that players can get, how they get them, and what they are for. See Luminarch/WEBSITE.md
    /// </summary>
    public class ItemCatalog
    {
        /// <param name="How">The ways to get it: drop, sold, found, chest, given (by somebody), used (it comes out of something), made</param>
        /// <param name="Quest">If a quest needs it</param>
        public record Row(string Name, string Category, IReadOnlyList<string> How, bool Quest);

        /// <param name="Use">What the game says about using it</param>
        public record Variant(IReadOnlyList<string> Details, IReadOnlyList<string> Spells, string Text, string Use);

        /// <param name="Chance">The best of all with this name, or null if it isn't known</param>
        /// <param name="Revealed">If players have found out enough about the creature to see the chance</param>
        public record Carrier(string Name, int MinLevel, int MaxLevel, float? Chance, bool Given, bool Revealed = true);

        /// <param name="Currency">Null for pyreals</param>
        public record Offer(string Who, string At, long Price, string Currency);

        public record Recipe(string Source, string Target, string Result);

        /// <param name="Step">Empty if it has no name</param>
        public record Need(string Quest, string Step);

        /// <param name="MoreX">How many more there are than are in the list</param>
        public record Item(string Name, string Category, IReadOnlyList<Variant> Variants, IReadOnlyList<Carrier> Carriers, IReadOnlyList<Offer> Offers, int MoreOffers, IReadOnlyList<WorldPlaces.Source> Places, int MorePlaces,
            IReadOnlyList<string> From, IReadOnlyList<Recipe> MadeFrom, int MoreMadeFrom, IReadOnlyList<Recipe> UsedFor, int MoreUsedFor, IReadOnlyList<Need> Quests);

        /// <summary>
        /// What is known of an item before it is looked at. Several can have the same name
        /// </summary>
        public record Entry(uint Id, string Name, string Category, long Value, bool IsNote);

        /// <param name="Rate">What the vendor makes of the value</param>
        /// <param name="Currency">Null for pyreals</param>
        public record Vendor(double Rate, string Currency, IReadOnlyDictionary<uint, int> Prices = null);

        private const int MaxOffers = 12, MaxPlaces = 12, MaxRecipes = 20, MaxVariants = 20;
        private const int ManyTargets = 140;
        private const double NoteRate = 1.15;

        public IReadOnlyList<Row> Rows { get; }
        public IReadOnlyDictionary<uint, Entry> Entries => entries;
        public IReadOnlyDictionary<uint, Vendor> Vendors { get; }

        private readonly WorldPlaces world;
        private readonly Dictionary<uint, Entry> entries;
        private readonly Dictionary<uint, HashSet<string>> ways = new();
        private readonly Dictionary<string, List<Entry>> byName;
        private readonly ILookup<string, Carrier> carriers;
        private readonly ILookup<uint, Need> needs;
        private readonly ILookup<uint, (uint Source, uint Target, uint Result)> madeFrom, usedFor;
        private readonly Func<uint, Variant> look;
        private readonly Dictionary<string, Item> items = new(StringComparer.OrdinalIgnoreCase);

        /// <param name="look">Reads the details of an item. Only done for those that somebody looks at</param>
        public ItemCatalog(WorldPlaces world, IEnumerable<Entry> all, Bestiary creatures, IReadOnlyDictionary<uint, Vendor> vendors, ILookup<uint, Need> needs, Func<uint, Variant> look)
        {
            (this.world, Vendors, this.needs, this.look) = (world, vendors, needs, look);

            entries = all.ToDictionary(e => e.Id);
            carriers = GetCarriers(creatures?.Creatures.Values ?? []);

            foreach (var id in entries.Keys)
            {
                var how = world.GetHow(id).Where(w => !(w.How == "given" && entries.ContainsKey(w.Who))).Select(w => w.How).ToHashSet();

                // who can't be defeated keeps it
                if (!carriers.Contains(entries[id].Name))
                    how.Remove("drop");

                if (how.Count > 0)
                    ways[id] = how;
            }

            var recipes = world.GetRecipes().Where(r => entries.ContainsKey(r.Result) && r.Source != r.Result && r.Target != r.Result).ToList();

            // such as the cooking pot that comes back after dyeing something. If it is the only way, it is a real one
            var leftOver = recipes.GroupBy(r => r.Result).Where(g => ways.ContainsKey(g.Key) && g.Select(r => r.Target).Distinct().Count() > ManyTargets).Select(g => g.Key).ToHashSet();
            recipes.RemoveAll(r => leftOver.Contains(r.Result));

            var boxes = entries.Keys.SelectMany(id => world.GetGivers(id).Where(entries.ContainsKey).Select(from => (from, id))).ToList();

            // what is made can be made into more
            for (var changed = true; changed;)
            {
                changed = false;

                foreach (var (from, id) in boxes)
                    changed |= ways.ContainsKey(from) && AddWay(id, "used");

                foreach (var r in recipes)
                    changed |= IsThere(r.Source) && IsThere(r.Target) && AddWay(r.Result, "made");
            }

            recipes.RemoveAll(r => !IsThere(r.Source) || !IsThere(r.Target));
            madeFrom = recipes.ToLookup(r => r.Result);
            usedFor = recipes.SelectMany(r => new[] { r.Source, r.Target }.Distinct().Select(part => (part, r))).ToLookup(r => r.part, r => r.r);

            byName = ways.Keys.Select(id => entries[id]).OrderBy(e => e.Id).GroupBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);
            Rows = byName.Values.Select(g => new Row(g[0].Name, g[0].Category, g.SelectMany(e => ways[e.Id]).Distinct().Order(StringComparer.Ordinal).ToList(), g.Any(e => needs.Contains(e.Id)))).OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private bool AddWay(uint id, string how)
        {
            if (!ways.TryGetValue(id, out var known))
                ways[id] = known = new();

            return known.Add(how);
        }

        /// <summary>
        /// Players can get it, or it stands somewhere, such as an anvil
        /// </summary>
        private bool IsThere(uint id) => ways.ContainsKey(id) || !entries.ContainsKey(id) && world.Names.ContainsKey(id) && world.CanReach(id);

        private static ILookup<string, Carrier> GetCarriers(IEnumerable<Bestiary.Creature> creatures)
        {
            return creatures.SelectMany(c => c.Variants.SelectMany(v => v.Stats.Drops.Select(d => (d.Name, v.Stats.Level, Drop: d))).GroupBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
                .Select(g => (g.Key, Carrier: new Carrier(c.Name, g.Min(d => d.Level), g.Max(d => d.Level), g.Max(d => d.Drop.Chance), g.Any(d => d.Drop.Given)))))
                .ToLookup(c => c.Key, c => c.Carrier, StringComparer.OrdinalIgnoreCase);
        }

        public bool Has(string name) => byName.ContainsKey(name);

        /// <summary>
        /// Null if there is none. Everybody can look at the same time, but WorldPlaces can't
        /// </summary>
        public Item Get(string name)
        {
            if (!byName.TryGetValue(name ?? "", out var same))
                return null;

            lock (items)
                return items.TryGetValue(same[0].Name, out var item) ? item : items[same[0].Name] = Build(same);
        }

        private Item Build(List<Entry> same)
        {
            var offers = same.SelectMany(e => world.GetSellers(e.Id).Where(world.CanReach).Select(s => (Id: s, Vendor: Vendors.GetValueOrDefault(s) ?? new Vendor(1, null), Entry: e)))
                .Select(s => (s.Id, Name: world.Names.GetValueOrDefault(s.Id) ?? "", Price: GetPrice(s.Entry, s.Vendor), s.Vendor.Currency)).Where(s => s.Name != "")
                .OrderBy(s => s.Currency != null).ThenBy(s => s.Price).ThenBy(s => s.Name, StringComparer.Ordinal).DistinctBy(s => (s.Name, s.Currency)).ToList();

            var places = world.GetWays(same.Select(e => e.Id), (how, who) => how is not "sold" and not "drop" && !(how == "given" && entries.ContainsKey(who)));
            var made = Name(same.SelectMany(e => madeFrom[e.Id]));
            var used = Name(same.SelectMany(e => usedFor[e.Id]));

            var variants = same.Select(e => look(e.Id)).Where(v => v != null).DistinctBy(v => string.Join('\n', v.Details.Concat(v.Spells).Append(v.Text).Append(v.Use))).Take(MaxVariants).ToList();

            return new(same[0].Name, same[0].Category, variants, carriers[same[0].Name].ToList(),
                offers.Take(MaxOffers).Select(o => new Offer(o.Name, world.GetPlace(o.Id), o.Price, o.Currency)).ToList(), Math.Max(0, offers.Count - MaxOffers),
                places.Take(MaxPlaces).ToList(), Math.Max(0, places.Count - MaxPlaces),
                same.SelectMany(e => world.GetGivers(e.Id)).Where(g => entries.ContainsKey(g) && ways.ContainsKey(g)).Select(g => entries[g].Name).Distinct().Order(StringComparer.Ordinal).ToList(),
                made.Take(MaxRecipes).ToList(), Math.Max(0, made.Count - MaxRecipes), used.Take(MaxRecipes).ToList(), Math.Max(0, used.Count - MaxRecipes),
                Tidy(same.SelectMany(e => needs[e.Id])));
        }

        /// <summary>
        /// By quest. Steps without a name only count if the quest has no others
        /// </summary>
        public static List<Need> Tidy(IEnumerable<Need> needs) => needs.Distinct().GroupBy(n => n.Quest).SelectMany(q => q.Any(n => n.Step != "") ? q.Where(n => n.Step != "") : q).OrderBy(n => n.Quest, StringComparer.Ordinal).ToList();

        private List<Recipe> Name(IEnumerable<(uint Source, uint Target, uint Result)> recipes)
        {
            string NameOf(uint id) => entries.TryGetValue(id, out var entry) ? entry.Name : world.Names.GetValueOrDefault(id) ?? "";

            return recipes.Select(r => new Recipe(NameOf(r.Source), NameOf(r.Target), NameOf(r.Result))).Where(r => r.Source != "" && r.Target != "").Distinct().OrderBy(r => r.Result, StringComparer.Ordinal).ThenBy(r => r.Target, StringComparer.Ordinal).ThenBy(r => r.Source, StringComparer.Ordinal).ToList();
        }

        /// <summary>
        /// As Vendor.GetSellCost
        /// </summary>
        public static long GetPrice(Entry item, Vendor vendor) => vendor.Prices?.TryGetValue(item.Id, out var price) == true ? price : GetPrice(item, vendor.Rate);

        public static long GetPrice(Entry item, double rate) => Math.Max(1, (long)Math.Ceiling((float)(item.IsNote ? NoteRate : rate) * item.Value - 0.1));

        /// <summary>
        /// Without the chances of creatures that players don't know enough about. The order doesn't tell them either
        /// </summary>
        public static Item WithoutSecrets(Item item, Func<string, bool> isRevealed) => item with
        {
            Carriers = item.Carriers.Select(c => isRevealed(c.Name) ? c : c with { Chance = null, Revealed = false }).OrderByDescending(c => c.Given).ThenByDescending(c => c.Chance ?? 0).ThenBy(c => c.MinLevel).ThenBy(c => c.Name, StringComparer.Ordinal).ToList()
        };
    }
}
