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

        private static WorldPlaces World(System.Func<ushort, ushort?> islandOf = null)
        {
            var world = new WorldPlaces { IsDungeon = block => block < 0x0200, IslandOf = islandOf ?? (_ => null) };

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
        public void OnTheMapADungeonIsItsEntrance()
        {
            var world = World();
            world.AddSpot(5, new(Deep, 1, 1));
            world.AddSpot(4, new(Lost, 1, 1));

            Assert.AreEqual(new WorldPlaces.Point(42, 26), world.GetPoint(new(Deep, 1, 1)), "through the sewer");
            Assert.AreEqual(new WorldPlaces.Point(42, 26), world.GetPoint(new(Field, 0, 0)));
            Assert.IsNull(world.GetPoint(new(Lost, 1, 1)));

            world.AddFlag("Rats", 5, true);
            world.AddFlagItem("Lost", 4);
            var list = QuestPoints.Parse("""{ "points": { "kill": 1, "pickup": 1 }, "quests": [ { "name": "Pest", "steps": [ { "id": "Rats", "type": "kill" }, { "id": "Lost", "type": "pickup" } ] } ] }""");
            var steps = WorldPlacesLoader.GetFirstPoints(WorldPlacesLoader.GetSteps(list, world));

            Assert.AreEqual(new WorldPlaces.Point(42, 26), steps["Pest"].Single(s => s.Key == "Rats").Value);
            Assert.AreEqual(1, steps["Pest"].Count, "nobody knows the way to the other one");
        }

        [TestMethod]
        public void APortalInTheWildHasNoPlace()
        {
            var world = World();
            world.PortalTargets[2] = new(Sewer, 0, 0);

            for (var i = 1; i <= 100; i++)
                world.AddSpot(2, new(Field, i, 0));

            Assert.AreEqual("in Sewer, its portal appears at random places in the wild", world.Describe(new(Sewer, 1, 1)));
            Assert.IsNull(world.GetPoint(new(Sewer, 1, 1)));
            Assert.AreEqual(0, world.GetMap().Portals.Count);
        }

        [TestMethod]
        public void TheMapShowsWhatIsOutdoors()
        {
            var world = World();
            world.Lifestones.Add(8);
            world.Levels[5] = 10;
            world.AddSpot(5, new(Sewer, 1, 1));
            world.AddSpot(8, new(Town, 84, 101));
            world.AddSpot(8, new(Sewer, 1, 1));
            world.PortalTargets[2] = new(Sewer, 0, 0);
            world.PortalTargets[3] = new(Deep, 0, 0);       // it is in the sewer
            world.PortalTargets[7] = new(Town, 84, 101);
            world.AddSpot(7, new(Field, 0, 0));
            world.PortalLevels[2] = 20;
            world.PortalFlags[2] = "Key";
            world.Quests["key"] = "Lost Key";

            var map = world.GetMap();

            Assert.AreEqual("Holtburg", map.Towns.Single().Name);
            Assert.AreEqual(1, map.Lifestones.Count);
            Assert.AreEqual(2, map.Portals.Count);
            Assert.AreEqual(new WorldPlaces.PortalMarker("Sewer Portal", 42, 26, "Sewer", true, 20, null, "Lost Key"), map.Portals.Single(p => p.Dungeon));
            Assert.AreEqual("42.4N, 33.5E (in Holtburg)", map.Portals.Single(p => !p.Dungeon).To);
        }

        [TestMethod]
        public void WithoutAFightItIsNoDungeon()
        {
            var world = World();
            world.PortalTargets[2] = new(Sewer, 0, 0);
            world.Levels[5] = 10;
            world.AddSpot(5, new(Field, 1, 1));

            var hall = world.GetMap().Portals.Single();
            Assert.IsFalse(hall.Dungeon);
            Assert.AreEqual("Sewer", hall.To);

            // the way out of a cave
            world.Names[2] = "Surface Portal";
            world.PortalTargets[2] = new(Town, 0, 0);
            Assert.AreEqual(0, world.GetMap().Portals.Count);
        }

        [TestMethod]
        public void NewCharactersStartInTheAcademy()
        {
            var world = World();
            world.Starts.Add(Lost);
            Assert.AreEqual("in the Training Academy, where new characters start", world.Describe(new(Lost, 1, 1)));
            Assert.IsNull(world.GetPoint(new(Lost, 1, 1)));
        }

        [TestMethod]
        public void TheFreeWayToAnIslandCounts()
        {
            const ushort island = 0xA0F0;
            var world = World(block => block == island ? island : null);
            world.AddSpot(7, new(Field, 0, 0));
            world.AddWay(7, island, true);
            world.PortalLevels[7] = 25;
            Assert.IsTrue(world.Describe(new(island, 0, 0)).Contains("reached through Guide"));

            var free = World(block => block == island ? island : null);
            free.AddSpot(7, new(Field, 0, 0));
            free.AddWay(7, island, true);
            free.PortalLevels[7] = 25;
            free.AddSpot(8, new(Sewer, 1, 1));
            free.AddWay(8, island, true);
            Assert.IsFalse(free.Describe(new(island, 0, 0)).Contains("reached through"));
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
        public void LevelsComeFromPortalsAndCreatures()
        {
            var world = World();
            world.PortalLevels[2] = 20;
            world.Levels[5] = 30;
            world.Levels[9] = 90;
            world.AddSpot(5, new(Deep, 1, 1));
            world.AddSpot(5, new(Deep, 1, 2));
            world.AddSpot(5, new(Deep, 1, 3));
            world.AddSpot(9, new(Deep, 1, 4));
            world.AddSpot(9, new(Town, 1, 1));

            // the portal into the sewer counts for what is behind it
            world.AddSpot(4, new(Deep, 1, 1));
            var key = world.GetItem([4]).Single();
            Assert.AreEqual((20, 90), (key.Needs, key.Danger));

            // the easiest place counts, and nobody has to fight in a town
            world.AddFlag("Rat", 5, true);
            world.AddFlag("Blade", 9, true);
            world.AddFlag("Bob", 1, false, 50);
            Assert.AreEqual(90, world.GetFlag("Blade").Single().Danger);
            Assert.AreEqual(0, world.GetFlag("Blade").Single().Needs);
            Assert.AreEqual((50, 0), (world.GetFlag("Bob").Single().Needs, world.GetFlag("Bob").Single().Danger));
        }

        [TestMethod]
        public void AKillTaskIsAsHardAsWhatHasToBeKilled()
        {
            var list = QuestPoints.Parse("""{ "points": { "kill-task": 1 }, "quests": [ { "name": "Task", "steps": [ { "id": "Rats", "type": "kill-task" } ] } ] }""");
            var world = World();
            world.Levels[5] = 30;
            world.AddSpot(5, new(Field, 1, 1));
            world.AddFlag("Rats", 1, false);
            world.AddFlag("Rats", 5, true);

            Assert.AreEqual(30, WorldPlacesLoader.GetSteps(list, world)["Task"]["Rats"].Danger);
        }

        [TestMethod]
        public void PortalsMayRefuseHighLevels()
        {
            var world = World();
            world.PortalMaxLevels[2] = 40;
            world.AddSpot(5, new(Deep, 1, 1));
            world.AddFlag("Rat", 5, true);
            Assert.AreEqual(40, world.GetFlag("Rat").Single().UpTo);

            // unless it is somewhere else as well
            world = World();
            world.PortalMaxLevels[2] = 40;
            world.AddSpot(5, new(Deep, 1, 1));
            world.AddSpot(5, new(Field, 1, 1));
            world.AddFlag("Rat", 5, true);
            Assert.AreEqual(int.MaxValue, world.GetFlag("Rat").Single().UpTo);
        }

        [TestMethod]
        public void WhatAnNpcWantsForAFlagCountsToo()
        {
            var list = QuestPoints.Parse("""{ "points": { "completion": 5 }, "quests": [ { "name": "Pincer", "steps": [ { "id": "Done", "type": "completion" } ] } ] }""");
            var world = World();
            world.Levels[5] = 30;
            world.AddSpot(5, new(Field, 1, 1));
            world.AddCarrier(5, 4);
            world.AddFlag("Done", 1, false);
            world.AddHandIn("Done", 4);

            var step = WorldPlacesLoader.GetSteps(list, world)["Pincer"]["Done"];
            Assert.AreEqual(30, step.Danger);
            CollectionAssert.AreEqual(new[] { "at", "drop" }, step.Sources.Select(s => s.How).ToArray());

            // it can be had for nothing as well
            world.AddHandIn("Done", null);
            Assert.AreEqual(0, WorldPlacesLoader.GetSteps(list, world)["Pincer"]["Done"].Danger);
        }

        [TestMethod]
        public void SomeThingsAreMade()
        {
            var world = World();
            world.AddRecipe(8, 9, 4);

            Assert.AreEqual("Handle and Blade", world.GetItem([4]).Single().Who);
            Assert.IsFalse(world.GetItem([4]).Single().Known, "nobody has the parts");
        }

        [TestMethod]
        public void WhatIsMadeIsAsHardAsItsParts()
        {
            var world = World();
            world.Levels[5] = 60;
            world.AddSpot(5, new(Field, 1, 1));
            world.AddSeller(1, 8);
            world.AddCarrier(5, 9);
            world.AddRecipe(8, 9, 4, 48);

            var sources = world.GetItem([4]);
            CollectionAssert.AreEqual(new[] { "made", "drop" }, sources.Select(s => s.How).ToArray(), "everybody can buy the handle");
            Assert.AreEqual((48, 60, true), (sources[0].Needs, sources[0].Danger, sources[0].Known));
            Assert.IsTrue(sources[1].Part);
            Assert.AreEqual(48, WorldPlaces.Easiest(sources).Needs, "the part alone isn't enough");
        }

        [TestMethod]
        public void ABagThatIsFilledBitByBitShowsAllThatGoesIn()
        {
            var world = World();

            foreach (var (id, level) in new (uint, int)[] { (20, 10), (21, 30), (22, 100) })
            {
                world.Names[id] = $"Hide {id}";
                world.Names[id + 10] = $"Creature {id}";
                world.Names[id + 20] = "Bag";
                world.Levels[id + 10] = level;
                world.AddSpot(id + 10, new(Field, 1, 1));
                world.AddCarrier(id + 10, id);
                world.AddRecipe(id + 20, id, id == 22 ? 50u : id + 21);
            }

            world.Names[50] = "Bag";
            world.AddGiver(1, 40);

            var sources = world.GetItem([50]);
            Assert.AreEqual(100, WorldPlaces.Easiest(sources).Danger, "the hardest of them counts");
            CollectionAssert.AreEqual(new[] { "Bag", "Hide 20", "Hide 21", "Hide 22" }, sources.Where(s => s.Part).Select(s => s.Item).ToArray());
        }

        [TestMethod]
        public void ThingsMadeFromEachOtherAreUnknown()
        {
            var world = World();
            world.AddSeller(1, 8);
            world.AddRecipe(8, 9, 4);
            world.AddRecipe(8, 4, 9);

            Assert.IsFalse(WorldPlaces.Easiest(world.GetItem([4])).Known);
        }

        [TestMethod]
        public void CreaturesAroundCountExceptInTowns()
        {
            var world = World();
            world.Levels[5] = 150;
            world.AddFlag("Wild", 7, false);
            world.AddFlag("Bob", 1, false);
            world.AddSpot(7, new(Field, 190, 50));

            for (var i = 0; i < 3; i++)
            {
                world.AddSpot(5, new(Field + 0x100, 10 + i, 50));       // across the border of the landblock
                world.AddSpot(5, new(Town, 84, 101 + i));
            }

            Assert.AreEqual(150, world.GetFlag("Wild").Single().Danger);

            // nor is something without a level easier than its guards
            world.AddFlag("Stockpile", 7, true);
            Assert.AreEqual(150, world.GetFlag("Stockpile").Single().Danger);
            Assert.AreEqual(0, world.GetFlag("Bob").Single().Danger);
        }

        [TestMethod]
        public void AnIslandNeedsTheFlagOfItsPortal()
        {
            const ushort island = 0xC8E9;

            var world = World(b => b == island ? island : null);
            world.Names[12] = "Portal to Dark Isle";
            world.Levels[5] = 135;
            world.AddSpot(5, new(Sewer, 1, 1));
            world.AddFlag("Flagged", 5, true);
            world.Quests["Flagged"] = "Isle Flagging";
            world.AddSpot(12, new(Field, 0, 0));
            world.AddWay(12, island, true);
            world.PortalFlags[12] = "Flagged";
            world.AddSpot(7, new(island, 0, 0));
            world.AddFlag("There", 7, false);

            var source = world.GetFlag("There").Single();
            Assert.AreEqual(119, source.Needs);
            StringAssert.EndsWith(source.At.Single(), ", reached through Dark Isle at 42.0N, 26.0E, opens with Isle Flagging");
        }

        [TestMethod]
        public void AFlagMayAskForAnother()
        {
            var world = World();
            world.Levels[5] = 60;
            world.AddSpot(5, new(Field, 1, 1));
            world.AddFlag("First", 5, true);
            world.AddFlag("Second", 1, false, 10, ["First", "Second"]);
            Assert.AreEqual(50, world.GetFlag("Second").Single().Needs);

            // not if there is another way
            world.AddFlag("Second", 1, false, 10);
            Assert.AreEqual(10, world.GetFlag("Second").Single().Needs);
        }

        [TestMethod]
        public void WhatACreatureLeavesBehindIsAsHardAsTheCreature()
        {
            var world = World();
            world.Levels[5] = 60;
            world.AddSpot(5, new(Field, 1, 1));
            world.AddGenerator(5, 8);
            world.AddFlag("Liver", 8, false);

            var source = world.GetFlag("Liver").Single();
            Assert.AreEqual(("kill", "Rat", 60), (source.How, source.Who, source.Danger));
        }

        [TestMethod]
        public void ABossMayCarryWhatPutsTheItemOnTheGround()
        {
            var world = World();
            world.Levels[5] = 160;
            world.AddSpot(5, new(Sewer, 1, 1));
            world.AddCarrier(5, 10);
            world.AddGenerator(10, 4);
            world.AddFlagItem("Fragment", 4);

            var source = world.GetFlag("Fragment").Single();
            Assert.AreEqual(("drop", "Rat", 160), (source.How, source.Who, source.Danger));
        }

        [TestMethod]
        public void AStepThatNobodyGivesIsUnknown()
        {
            var list = QuestPoints.Parse("""{ "points": { "turn-in": 2 }, "quests": [ { "name": "Raid", "steps": [ { "id": "y", "type": "turn-in", "npcs": [1], "item": 4 } ] } ] }""");

            Assert.IsFalse(WorldPlacesLoader.GetSteps(list, World())["Raid"]["y"].Known, "Bob is there, but nobody has the key");
        }

        [TestMethod]
        public void IslandsAreWhatWaterCutsOff()
        {
            // two landblocks of 2 x 2 cells on each side. The one in the northeast touches nothing
            var land = new bool[4, 4];
            foreach (var (x, y) in new[] { (0, 0), (0, 1), (1, 0), (1, 1), (0, 2), (3, 3) })
                land[x, y] = true;

            var islands = WorldIslands.Find(land, 2);

            Assert.AreEqual((ushort)0x0101, islands.Single().Key);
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

            Assert.HasCount(1, steps["With"]["x"].Sources);
            CollectionAssert.AreEqual(new[] { "at", "found" }, steps["Without"]["y"].Sources.Select(s => s.How).ToArray());
        }
    }
}
