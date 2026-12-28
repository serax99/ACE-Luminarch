using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Managers;
using ACE.Server.Web;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class QuestPlacesTests
    {
        private const ushort Town = 0xA9B4, NextToTown = 0xA8B3, FarAway = 0xA0B4, Mine = 0x0101;

        private const string List = """
            { "points": { "start": 1, "turn-in": 2, "pickup": 1, "nothing": 0 }, "quests": [
              { "name": "The Key", "steps": [
                { "id": "Talked", "name": "Talk to Bob", "type": "start" },
                { "id": "turnin:key", "name": "Give Bob the Key", "type": "turn-in", "npcs": [1], "item": 4 },
                { "id": "pickup:9", "name": "Pick up the Blade", "type": "pickup", "pickup": 9 },
                { "id": "Free", "name": "Worth nothing", "type": "nothing" } ] },
              { "name": "Rats", "steps": [ { "id": "RatKilled", "name": "Defeat the Rat", "type": "start" } ] } ] }
            """;

        private static QuestPlaces Places(int keys = 1)
        {
            var world = new WorldPlaces { IsDungeon = block => block < 0x0200, HasCave = block => block == Town };

            foreach (var (id, name) in new (uint, string)[] { (1, "Bob"), (2, "Mine Portal"), (4, "Key"), (5, "Rat"), (6, "Chest"), (9, "Blade") })
                world.Names[id] = name;

            world.Chests.Add(6);
            world.AddSpot(1, new(Town, 84, 101));
            world.AddSpot(2, new(Town, 0, 0));
            world.AddWay(2, Mine, true);
            world.AddSpot(6, new(Mine, 1, 1, true));
            world.AddGenerator(6, 4);
            world.AddSpot(9, new(Town, 5, 5, true));
            world.AddSpot(5, new(Mine, 9, 9, true));
            world.AddFlag("Talked", 1, false);
            world.AddFlag("Free", 5, true);
            world.AddFlag("RatKilled", 5, true);

            for (var n = 1; n < keys; n++)
                world.AddSpot(6, new((ushort)(0x0101 + n), 1, 1, true));

            for (var n = 1; n < keys; n++)
                world.Starts.Add((ushort)(0x0101 + n));

            return QuestPlaces.From(QuestPoints.Parse(List), world);
        }

        private static string Show(QuestPlaces places, ushort block, bool indoors) => string.Join("; ", places.Get(block, indoors).Select(s => $"{s.Id} {s.Hint}".Trim()));

        [TestMethod]
        public void ADungeonHasWhatIsInIt()
        {
            Assert.AreEqual("turnin:key Key is here, in Chest; RatKilled", Show(Places(), Mine, true));
            Assert.AreEqual("Mine", Places().GetDungeonName(Mine));
        }

        [TestMethod]
        public void OutsideItIsWhatIsNear()
        {
            Assert.AreEqual("Talked; turnin:key", Show(Places(), Town, false));
            Assert.AreEqual("Talked; turnin:key", Show(Places(), NextToTown, false));
            Assert.AreEqual("", Show(Places(), FarAway, false));
        }

        [TestMethod]
        public void ACaveIsAPlaceOfItsOwn()
        {
            Assert.AreEqual("pickup:9", Show(Places(), Town, true));
        }

        [TestMethod]
        public void WhatIsEverywhereBelongsNowhere()
        {
            Assert.AreEqual("turnin:key Key is here, in Chest; RatKilled", Show(Places(QuestPlaces.MostAreas), Mine, true));
            Assert.AreEqual("RatKilled", Show(Places(QuestPlaces.MostAreas + 1), Mine, true));
        }

        [TestMethod]
        [DataRow((ushort)0x0000)]
        [DataRow((ushort)0xFFFF)]
        public void TheEdgeOfTheWorldIsNoProblem(ushort block)
        {
            Assert.AreEqual("", Show(Places(), block, false));
        }
    }
}
