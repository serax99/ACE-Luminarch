using System;
using System.IO;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity;
using ACE.Server.Managers;
using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class TreasureMapTests
    {
        private static System.Collections.Generic.List<TreasureMaps.Site> ReadSites()
        {
            var folder = AppContext.BaseDirectory;

            while (folder != null && !File.Exists(Path.Combine(folder, "Luminarch", "Content", TreasureMaps.FileName)))
                folder = Path.GetDirectoryName(folder);

            Assert.IsNotNull(folder, "The list of places is missing");

            return TreasureMaps.Parse(File.ReadLines(Path.Combine(folder, "Luminarch", "Content", TreasureMaps.FileName)));
        }

        [TestMethod]
        public void EveryLevelHasPlaces()
        {
            var sites = ReadSites();

            for (var level = 1; level <= 1000; level++)
            {
                var count = sites.Count(s => TreasureMaps.IsFor(s, level));
                Assert.IsTrue(count >= 300, $"Level {level} has only {count}");
            }
        }

        [TestMethod]
        public void PlacesAreOutsideAndInTheirCell()
        {
            foreach (var site in ReadSites())
            {
                var cell = site.Cell & 0xFFFF;

                Assert.IsTrue(cell is >= 1 and <= 64, $"{site}");
                Assert.AreEqual(cell, (uint)((int)(site.X / 24) * 8 + (int)(site.Y / 24) + 1), $"{site}");
            }
        }

        [TestMethod]
        public void LowLevelsStayAwayFromDangerAndPortals()
        {
            Assert.IsFalse(TreasureMaps.IsFor(new(1, 0, 0, 60, 0), 20));
            Assert.IsFalse(TreasureMaps.IsFor(new(1, 0, 0, 10, 20), 10));
            Assert.IsTrue(TreasureMaps.IsFor(new(1, 0, 0, 20, 20), 20));
            Assert.IsFalse(TreasureMaps.IsFor(new(1, 0, 0, 20, 0), 800));
        }

        [TestMethod]
        public void ASwapLeadsElsewhere()
        {
            TreasureMaps.Site[] sites = [new(1, 0, 0, 20, 0), new(2, 0, 0, 20, 0)];

            for (var i = 0; i < 50; i++)
                Assert.AreEqual(2u, TreasureMaps.Pick(sites, 20, 1).Cell);

            Assert.IsNull(TreasureMaps.Pick([], 20));
        }

        [TestMethod]
        [DataRow(8, 60u, true)]
        [DataRow(100, 740u, true)]
        [DataRow(100, 25_000u, false)]
        [DataRow(200, 50_000u, false)]
        [DataRow(825, 19_000u, true)]
        [DataRow(0, 10u, false)]
        public void BossesHaveNoMaps(int level, uint health, bool expected) => Assert.AreEqual(expected, TreasureMaps.CanGuard(level, health));

        [TestMethod]
        public void CoinsGrowWithTheLevel()
        {
            for (var level = 2; level <= 1000; level++)
                Assert.IsTrue(TreasureMaps.GetCoins(level) >= TreasureMaps.GetCoins(level - 1));

            Assert.AreEqual(1, TreasureMaps.GetCoins(10));
            Assert.AreEqual(8, TreasureMaps.GetCoins(275));
            Assert.AreEqual(32, TreasureMaps.GetCoins(850));
        }

        [TestMethod]
        [DataRow(1, 3)]
        [DataRow(2, 4)]
        [DataRow(9, 6)]
        public void FellowsBringMoreGuards(int players, int guards) => Assert.AreEqual(guards, TreasureMaps.GetGuards(players));

        [TestMethod]
        [DataRow(0x80800001u, 0f, 50f, 50f, "north")]
        [DataRow(0x80800001u, 50f, 0f, 50f, "east")]
        [DataRow(0x7F800001u, 192f, 0f, 0f, "north")]
        [DataRow(0x7F800001u, 142f, 0f, 50f, "west")]
        public void TheWayIsRight(uint cell, float x, float y, float distance, string direction)
        {
            var way = Player.GetWayTo(new Position(0x80800001, 0, 0, 0, 0, 0, 0, 1), new Position { LandblockId = new LandblockId(cell), Pos = new(x, y, 0) });

            Assert.AreEqual(distance, way.Distance, 0.01);

            if (distance > 0)
                Assert.AreEqual(direction, way.Direction);
        }
    }
}
