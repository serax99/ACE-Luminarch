using System;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.DatLoader.FileTypes;
using ACE.Server.Managers;
using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class LevelCapTests
    {
        private const ulong Level274 = 187_835_858_847;
        private const ulong Level275 = 191_226_310_247;
        private const int RetailCount = 276;
        private const double Growth = 0.0142346;

        /// <summary>
        /// A table that ends like the one in the game's files
        /// </summary>
        private static XpTable CreateTable()
        {
            var table = new XpTable();
            table.CharacterLevelXPList.AddRange(Enumerable.Range(0, 274).Select(i => (ulong)i));
            table.CharacterLevelXPList.AddRange([Level274, Level275]);
            table.CharacterLevelSkillCreditList.AddRange(new uint[276]);
            return table;
        }

        [TestMethod]
        public void EachLevelCostsMoreThanTheOneBefore()
        {
            var levels = LevelCap.Extend(CreateTable(), 0, Growth, 5);

            Assert.AreEqual((Int128)Level275, levels[275]);

            for (var level = 276; level < levels.Count; level++)
                Assert.AreEqual(1 + Growth, (double)(levels[level] - levels[level - 1]) / (double)(levels[level - 1] - levels[level - 2]), 0.000001, $"level {level}");
        }

        [TestMethod]
        public void LevelsGoOnWhereALongEnds()
        {
            var table = CreateTable();
            var levels = LevelCap.Extend(table, 0, Growth, 5);

            Assert.IsTrue(levels[1510] < long.MaxValue && levels[1511] > long.MaxValue);
            Assert.IsGreaterThan(4000, levels.Count);
            Assert.AreEqual((ulong)levels[1510], table.CharacterLevelXPList[1510]);
            Assert.AreEqual((ulong)long.MaxValue, table.CharacterLevelXPList[1511]);
        }

        [TestMethod]
        [DataRow(0L, Growth)]
        [DataRow(0L, 0.5)]
        [DataRow(0L, 1e300)]
        [DataRow(0L, double.PositiveInfinity)]
        [DataRow(0L, 0.0)]
        [DataRow(0L, -1.0)]
        [DataRow(0L, double.NaN)]
        [DataRow(long.MaxValue, Growth)]
        [DataRow(-5L, Growth)]
        public void TheTablesStayInOrderAndTheSameLength(long maxLevel, double growth)
        {
            var table = CreateTable();
            var levels = LevelCap.Extend(table, maxLevel, growth, 5);

            Assert.IsTrue(levels.Count is > RetailCount - 1 and <= LevelCap.HighestLevel + 1);
            Assert.HasCount(levels.Count, table.CharacterLevelXPList);
            Assert.HasCount(levels.Count, table.CharacterLevelSkillCreditList);
            CollectionAssert.AreEqual(table.CharacterLevelXPList.Order().ToList(), table.CharacterLevelXPList);
            CollectionAssert.AreEqual(levels.Distinct().Order().ToList(), levels);
        }

        [TestMethod]
        public void AVeryLargeDistanceCanBeMadePositive()
        {
            Assert.AreEqual(long.MaxValue, -Player.ToLong(Int128.MinValue));
            Assert.AreEqual(long.MaxValue, Player.ToLong(Int128.MaxValue));
            Assert.AreEqual(-5L, Player.ToLong(-5));
        }

        [TestMethod]
        [DataRow(275L, 275)]
        [DataRow(100L, 275)]
        [DataRow(276L, 276)]
        [DataRow(500L, 500)]
        public void TheHighestLevelCanBeSetButNotBelow275(long maxLevel, int highest)
        {
            var table = CreateTable();
            LevelCap.Extend(table, maxLevel, Growth, 5);

            Assert.AreEqual(highest, table.CharacterLevelXPList.Count - 1);
        }

        [TestMethod]
        [DataRow(5L, 5L)]
        [DataRow(25L, 1L)]
        [DataRow(0L, 0L)]
        [DataRow(-1L, 0L)]
        public void SkillCreditsComeAtMultiplesOfTheInterval(long interval, long creditsUpTo300)
        {
            var table = CreateTable();
            LevelCap.Extend(table, 300, Growth, interval);

            Assert.AreEqual(creditsUpTo300, table.CharacterLevelSkillCreditList.Sum(c => c));
        }

        [TestMethod]
        public void ExtendingAgainStartsFromTheRetailLevels()
        {
            var table = CreateTable();
            LevelCap.Extend(table, 300, Growth, 5);
            LevelCap.Extend(table, 400, Growth, 5);

            Assert.AreEqual(400, table.CharacterLevelXPList.Count - 1);
        }

        [TestMethod]
        [DataRow(126, 126)]
        [DataRow(275, int.MaxValue)]
        [DataRow(999, int.MaxValue)]
        [DataRow(9999, int.MaxValue)]
        public void LimitsOfNpcsOnlyCountBelow275(int max, int expected)
        {
            Assert.AreEqual(expected, LevelCap.GetHighestAllowed(max));
        }
    }
}
