using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Managers;
using ACE.Server.Web;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class WorldPlacesTests
    {
        private const ushort Town = 0xA9B4, Field = 0xA0B4, Sewer = 0x0101, Deep = 0x0102, Lost = 0x0103;

        private static WorldPlaces World()
        {
            var world = new WorldPlaces { IsDungeon = block => block < 0x0200 };

            foreach (var (id, name) in new (uint, string)[] { (1, "Bob"), (2, "Sewer Portal"), (3, "Portal to the Depths"), (4, "Key"), (5, "Rat"), (6, "Chest"), (7, "Guide"), (8, "Handle"), (9, "Blade"), (10, "Rat Camp"), (11, "Bob") })
                world.Names[id] = name;

            world.Chests.Add(6);
            world.AddTown("Holtburg", new(Town, 84, 101));
            world.AddSpot(1, new(Town, 84, 101));
            world.AddSpot(2, new(Field, 0, 0));
            world.AddSpot(3, new(Sewer, 5, 5));
            world.AddWay(2, Sewer, true);
            world.AddWay(3, Deep, true);
            world.AddWay(3, Sewer, true);

            return world;
        }

        [TestMethod]
        public void AnNpcIsInTheTown()
        {
            var world = World();
            world.AddFlag("Talked", 1, false);

            var source = world.GetFlag("talked").Single();

            Assert.AreEqual("at", source.How);
            Assert.AreEqual("Bob", source.Who);
            Assert.AreEqual("42.4N, 33.5E (in Holtburg)", source.At.Single());
        }

        [TestMethod]
        public void ADungeonSaysHowToGetIn()
        {
            var world = World();

            Assert.AreEqual("in Sewer, entrance at 42.0N, 26.0E", world.Describe(new(Sewer, 1, 1)));
            Assert.AreEqual("in Depths, through Sewer, entrance at 42.0N, 26.0E", world.Describe(new(Deep, 1, 1)));
            Assert.AreEqual("in a dungeon without a known entrance (0103)", world.Describe(new(Lost, 1, 1)));
        }

        [TestMethod]
        public void AnNpcMayBeTheOnlyWayIn()
        {
            var world = World();
            world.AddSpot(7, new(Town, 84, 101));
            world.AddWay(7, Lost, false);

            Assert.AreEqual("where Guide takes you, found at 42.4N, 33.5E (in Holtburg)", world.Describe(new(Lost, 1, 1)));
        }

        [TestMethod]
        public void AGemMayBeTheOnlyWayIn()
        {
            var world = World();
            world.AddWay(8, Lost, false);
            Assert.AreEqual("in a dungeon without a known entrance (0103)", world.Describe(new(Lost, 1, 1)), "nobody has it");

            world = World();
            world.AddWay(8, Lost, false);
            world.AddGiver(1, 8);
            Assert.AreEqual("where Handle takes you", world.Describe(new(Lost, 1, 1)));
        }

        [TestMethod]
        public void NobodyPicksUpAPortal()
        {
            var world = World();
            world.Fixed.Add(2);
            world.AddFlagItem("Entered", 2);

            Assert.AreEqual("at", world.GetFlag("Entered").Single().How);
        }

        [TestMethod]
        public void AnItemIsFoundWithEverybodyWhoHasIt()
        {
            var world = World();
            world.AddFlagItem("GotKey", 4);
            world.AddSpot(4, new(Deep, 1, 1));
            world.AddSpot(4, new(Lost, 1, 1));      // doesn't matter, as there is another one
            world.AddCarrier(5, 4);
            world.AddGenerator(10, 5);
            world.AddSpot(10, new(Field, 0, 0));
            world.AddGenerator(6, 4);
            world.AddSpot(6, new(Sewer, 1, 1));
            world.AddSeller(1, 4);
            world.AddCarrier(9, 4);                 // is nowhere

            var sources = world.GetFlag("GotKey");

            CollectionAssert.AreEqual(new[] { "found", "chest", "drop", "sold" }, sources.Select(s => s.How).ToArray());
            CollectionAssert.AreEqual(new[] { "", "Chest", "Rat", "Bob" }, sources.Select(s => s.Who).ToArray());
            Assert.IsTrue(sources.All(s => s.Item == "Key" && s.At.Count == 1 && s.More == 0));
        }

        [TestMethod]
        public void SomeThingsAreMade()
        {
            var world = World();
            world.AddRecipe(8, 9, 4);

            Assert.AreEqual("Handle and Blade", world.GetItem([4]).Single().Who);
        }

        [TestMethod]
        public void TheSameNameIsOneSource()
        {
            var world = World();
            for (ushort i = 0; i < 5; i++)
                world.AddSpot(11, new((ushort)(Field + i), 0, 0));

            var source = world.GetNpcs([1, 11]).Single();

            Assert.HasCount(3, source.At);
            Assert.AreEqual(3, source.More);
        }

        [TestMethod]
        public void AHandInOnlyExplainsItemsThatHaveNoStep()
        {
            var list = QuestPoints.Parse("""
                { "points": { "pickup": 1, "turn-in": 2 }, "quests": [
                  { "name": "With", "steps": [ { "id": "GotKey", "type": "pickup" }, { "id": "x", "type": "turn-in", "npcs": [1], "item": 4 } ] },
                  { "name": "Without", "steps": [ { "id": "y", "type": "turn-in", "npcs": [11], "item": 4 } ] } ] }
                """);
            var world = World();
            world.AddFlagItem("GotKey", 4);
            world.AddSpot(4, new(Field, 0, 0));
            world.AddSpot(11, new(Field, 0, 0));

            var steps = WorldPlacesLoader.GetSteps(list, world);

            Assert.HasCount(1, steps["With"]["x"]);
            CollectionAssert.AreEqual(new[] { "at", "found" }, steps["Without"]["y"].Select(s => s.How).ToArray());
        }
    }
}
