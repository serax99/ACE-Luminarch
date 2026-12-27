using System.Collections.Generic;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Server.Web;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class ItemCatalogTests
    {
        private const ushort Field = 0xA0B4, Lost = 0x0103;
        private const uint Golem = 1, Grocer = 2, Elder = 3, Trader = 4, Hermit = 5, Pot = 10, Heart = 11, Oil = 12, Paste = 13, Box = 14, Ring = 15, Relic = 16, Gem = 17, Dust = 18, Plant = 19, Food = 1000;

        private static ItemCatalog Create()
        {
            var world = new WorldPlaces { IsDungeon = block => block < 0x0200 };

            foreach (var (id, name) in new[] { (Golem, "Golem"), (Grocer, "Grocer"), (Elder, "Elder"), (Trader, "Trader"), (Hermit, "Hermit"), (Pot, "Pot"), (Heart, "Heart"), (Oil, "Oil"), (Paste, "Paste"), (Box, "Box"), (Ring, "Ring"), (Relic, "Relic"), (Gem, "Gem"), (Dust, "Dust"), (Plant, "Plant") })
                world.Names[id] = name;

            foreach (var id in new[] { Golem, Grocer, Elder, Trader })
                world.AddSpot(id, new(Field, id, 0));

            // nobody gets to these
            world.AddSpot(Hermit, new(Lost, 0, 0));
            world.AddSpot(Relic, new(Lost, 0, 0));
            world.AddGiver(Hermit, Gem);

            world.Levels[Golem] = 100;
            world.AddCarrier(Golem, Heart);
            world.AddCarrier(Elder, Dust);      // can't be fought
            world.AddSeller(Grocer, Pot);
            world.AddSeller(Trader, Pot);
            world.AddSeller(Grocer, Oil);
            world.AddGiver(Elder, Box);
            world.AddGiver(Box, Ring);
            world.AddRecipe(Oil, Heart, Paste);
            world.AddRecipe(Oil, Relic, Dust);

            for (var i = 0u; i < 150; i++)
            {
                world.Names[Food + i] = $"Food {i}";
                world.AddSeller(Grocer, Food + i);
                world.AddRecipe(Oil, Food + i, Pot);
                world.AddRecipe(Oil, Food + i, Plant);      // the only way to get one
            }

            var golem = new Bestiary.Stats(100, 500, null, null, [], [], [], [new("Heart", 1, 0.05f)]);
            var creatures = new Bestiary([(Golem, "Golem", "", golem)], world.GetHomes, System.Array.Empty<string>().ToLookup(s => s));
            var vendors = new Dictionary<uint, ItemCatalog.Vendor> { [Grocer] = new(1.5, null), [Trader] = new(1, "Coin") };
            var needs = new[] { (Heart, new ItemCatalog.Need("Quest", "")), (Heart, new ItemCatalog.Need("Quest", "Give it")) }.ToLookup(n => n.Item1, n => n.Item2);

            return new(world, world.Names.Where(n => n.Key >= Pot).Select(n => new ItemCatalog.Entry(n.Key, n.Value, "Other", 10, false)), creatures, vendors, needs, id => new([$"Number {id}"], [], "", ""));
        }

        [TestMethod]
        public void OnlyWhatPlayersCanGetIsThere()
        {
            var all = Create();

            Assert.IsFalse(all.Has("Relic"));
            Assert.IsFalse(all.Has("Gem"));
            Assert.IsFalse(all.Has("Dust"));
            Assert.IsNull(all.Get("Dust"));
            Assert.IsNull(all.Get(null));
        }

        [TestMethod]
        [DataRow("Heart", "drop")]
        [DataRow("Pot", "sold")]
        [DataRow("Paste", "made")]
        [DataRow("Plant", "made")]
        [DataRow("Box", "given")]
        [DataRow("Ring", "used")]
        public void EveryWayToGetItIsFound(string name, string how) => CollectionAssert.AreEqual(new[] { how }, Create().Rows.Single(r => r.Name == name).How.ToArray());

        [TestMethod]
        public void TheCheapestVendorIsFirstAndOtherCurrenciesAreLast()
        {
            var pot = Create().Get("pot");

            CollectionAssert.AreEqual(new[] { ("Grocer", 15L, null), ("Trader", 10L, "Coin") }, pot.Offers.Select(o => (o.Who, o.Price, o.Currency)).ToArray());
            Assert.AreEqual(0, pot.MadeFrom.Count);
        }

        [TestMethod]
        public void RecipesAreOnBothSides()
        {
            var all = Create();

            Assert.AreEqual(new ItemCatalog.Recipe("Oil", "Heart", "Paste"), all.Get("Paste").MadeFrom.Single());
            Assert.AreEqual(new ItemCatalog.Recipe("Oil", "Heart", "Paste"), all.Get("Heart").UsedFor.Single());
            Assert.AreEqual("Box", all.Get("Ring").From.Single());
            Assert.AreEqual("Give it", all.Get("Heart").Quests.Single().Step);
        }

        [TestMethod]
        public void TheChanceIsASecret()
        {
            var heart = Create().Get("Heart");

            Assert.AreEqual(0.05f, ItemCatalog.WithoutSecrets(heart, _ => true).Carriers.Single().Chance);

            var hidden = ItemCatalog.WithoutSecrets(heart, _ => false).Carriers.Single();

            Assert.IsNull(hidden.Chance);
            Assert.IsFalse(hidden.Revealed);
            Assert.AreEqual(100, hidden.MinLevel);
        }

        [TestMethod]
        public void ThePriceIsAsInTheShop()
        {
            Assert.AreEqual(287500, ItemCatalog.GetPrice(new(1, "Note", "", 250000, true), 3));
            Assert.AreEqual(1, ItemCatalog.GetPrice(new(1, "Free", "", 0, false), 1.5));
        }

        [TestMethod]
        [DataRow(WeenieType.Scroll, ItemType.Writable, "Scrolls")]
        [DataRow(WeenieType.Book, ItemType.Writable, "Books and notes")]
        [DataRow(WeenieType.MeleeWeapon, ItemType.MeleeWeapon, "Weapons")]
        [DataRow(WeenieType.CraftTool, ItemType.Misc, "Crafting")]
        [DataRow(WeenieType.Generic, ItemType.Misc, "Other")]
        public void ItHasACategory(WeenieType weenie, ItemType type, string category) => Assert.AreEqual(category, ItemLoader.GetCategory(weenie, type));
    }
}
