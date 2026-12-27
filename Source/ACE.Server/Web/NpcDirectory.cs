using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

using ACE.Entity.Enum;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. Everybody that players can talk to or trade with: where they are, what they sell, take and give, and the quests they are part of. See Luminarch/WEBSITE.md
    /// </summary>
    public class NpcDirectory
    {
        /// <param name="Does">sells, trades (takes or gives something), quest. Empty if there is only something to hear</param>
        /// <param name="At">The best place</param>
        /// <param name="More">How many more places there are</param>
        /// <param name="Which">The number of the variant on the page</param>
        public record Row(string Name, string Title, IReadOnlyList<string> Does, string At, int More, int Which);

        public record Sale(string Item, long Price);

        /// <summary>
        /// Gives one for the other. Either can be null: many only take something for a quest, or give something to whoever asks
        /// </summary>
        public record Trade(string Takes, string Gives);

        /// <param name="Currency">Null for pyreals</param>
        /// <param name="Buys">The kinds of items that it buys</param>
        /// <param name="Pays">The part of the value that it pays</param>
        public record Shop(IReadOnlyList<Sale> Sells, string Currency, IReadOnlyList<string> Buys, double Pays);

        public record Role(string Title, Shop Shop, IReadOnlyList<Trade> Trades, IReadOnlyList<ItemCatalog.Need> Quests);

        public record Variant(string At, Role Role, WorldPlaces.Homes Homes)
        {
            /// <summary>
            /// Their weenies. Only for admins
            /// </summary>
            [JsonIgnore]
            public IReadOnlyList<uint> Ids { get; init; } = [];

            /// <summary>
            /// The weenies of the items that all of them take
            /// </summary>
            [JsonIgnore]
            public IReadOnlyList<uint> Takes { get; init; } = [];
        }

        public record Npc(string Name, IReadOnlyList<Variant> Variants);

        public IReadOnlyDictionary<string, Npc> Npcs { get; }
        public IReadOnlyList<Row> Rows { get; }

        private static readonly (ItemType Type, string Name)[] kinds = [(ItemType.MeleeWeapon, "melee weapons"), (ItemType.MissileWeapon, "missile weapons"), (ItemType.Caster, "casters"), (ItemType.Armor, "armor"), (ItemType.Clothing, "clothing"),
            (ItemType.Jewelry, "jewelry"), (ItemType.Gem, "gems"), (ItemType.Food, "food"), (ItemType.SpellComponents, "spell components"), (ItemType.ManaStone, "mana stones"), (ItemType.Writable, "books and scrolls"), (ItemType.Container, "packs"),
            (ItemType.Key, "keys"), (ItemType.TinkeringMaterial, "salvage"), (ItemType.PromissoryNote, "trade notes"), (ItemType.Misc, "other things")];

        /// <param name="all">Those with the same name can be different ones</param>
        /// <param name="place">Where one of them is, in words</param>
        public NpcDirectory(IEnumerable<(uint Id, string Name, Role Role)> all, Func<IEnumerable<uint>, WorldPlaces.Homes> find, Func<uint, string> place, Func<uint, IEnumerable<uint>> takes = null)
        {
            Npcs = all.GroupBy(n => n.Name, StringComparer.OrdinalIgnoreCase).Select(same => new Npc(same.First().Name, same.GroupBy(n => KeyOf(n.Role)).Select(g => (Ids: g.Select(n => n.Id).ToList(), g.First().Role, Homes: find(g.Select(n => n.Id)))).Where(v => v.Homes != null)
                .Select(v => new Variant(place(v.Ids[0]), v.Role, v.Homes) { Ids = v.Ids, Takes = v.Ids.Select(id => takes?.Invoke(id) ?? []).Aggregate((a, b) => a.Intersect(b)).Distinct().ToList() }).OrderByDescending(v => GetDoes(v.Role).Count).ThenBy(v => v.At, StringComparer.Ordinal).ToList())).Where(n => n.Variants.Count > 0).ToDictionary(n => n.Name, StringComparer.OrdinalIgnoreCase);

            Rows = Npcs.Values.OrderBy(n => n.Name, StringComparer.OrdinalIgnoreCase).SelectMany(n => n.Variants.Select((v, i) => new Row(n.Name, v.Role.Title, GetDoes(v.Role), v.At, v.Homes.Count - 1, i))).ToList();
        }

        private static string KeyOf(Role r) => string.Join('|', r.Title, r.Shop?.Currency, r.Shop?.Pays, string.Join(',', r.Shop?.Buys ?? []), string.Join(',', r.Shop?.Sells ?? []), string.Join(',', r.Trades), string.Join(',', r.Quests));

        private static List<string> GetDoes(Role role)
        {
            var does = new List<string>();

            if (role.Shop != null)
                does.Add("sells");
            if (role.Trades.Count > 0)
                does.Add("trades");
            if (role.Quests.Count > 0)
                does.Add("quest");

            return does;
        }

        /// <summary>
        /// What a vendor buys, in words
        /// </summary>
        public static List<string> GetKinds(ItemType types) => kinds.Where(k => (types & k.Type) != 0).Select(k => k.Name).ToList();

        /// <summary>
        /// Something that is given for an item isn't free, and an item that something is given for isn't just taken
        /// </summary>
        public static List<Trade> Tidy(IEnumerable<Trade> trades)
        {
            var all = trades.Where(t => t.Takes != null || t.Gives != null).Distinct().ToList();
            var taken = all.Where(t => t.Gives != null && t.Takes != null).Select(t => t.Takes).ToHashSet();
            var given = all.Where(t => t.Gives != null && t.Takes != null).Select(t => t.Gives).ToHashSet();

            return all.Where(t => t.Gives != null && (t.Takes != null || !given.Contains(t.Gives)) || t.Gives == null && !taken.Contains(t.Takes))
                .OrderBy(t => t.Takes == null).ThenBy(t => t.Takes, StringComparer.Ordinal).ThenBy(t => t.Gives, StringComparer.Ordinal).ToList();
        }
    }
}
