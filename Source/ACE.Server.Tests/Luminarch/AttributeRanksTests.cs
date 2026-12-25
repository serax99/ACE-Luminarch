using System;
using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Command.Handlers;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class AttributeRanksTests
    {
        private const double Growth = 0.077;
        private static readonly List<uint> table = [0, 100, 300, 4_019_438_644];

        [TestMethod]
        public void RanksInTheTableCostWhatTheGameSays()
        {
            Assert.AreEqual((Int128)200, AttributeRanks.GetPrice(table, 1, 100, 1, Growth, 0));
            Assert.AreEqual((Int128)150, AttributeRanks.GetPrice(table, 1, 150, 1, Growth, 0), "experience already put in counts");
        }

        [TestMethod]
        public void RanksAboveTheTableCostMoreEachTime()
        {
            var one = AttributeRanks.GetPrice(table, 3, table[3], 1, Growth, 0).Value;
            Assert.AreEqual(4_019_438_644 * Growth, (double)one, 5);

            Int128 sum = 0;
            for (uint i = 0; i < 10; i++)
                sum += AttributeRanks.GetPrice(table, 1 + i, i < 2 ? table[1 + (int)i] : table[3], 1, Growth, 0).Value;

            Assert.AreEqual(sum, AttributeRanks.GetPrice(table, 1, 100, 10, Growth, 0), "ten at once cost the same as one by one");
        }

        [TestMethod]
        [DataRow(Growth)]
        [DataRow(1e-15)]
        [DataRow(1.0)]
        [DataRow(1e300)]
        [DataRow(double.PositiveInfinity)]
        public void NoRankIsFreeAndPricesEnd(double growth)
        {
            uint rank = 3;

            while (AttributeRanks.GetPrice(table, rank, table[3], 1, growth, 0) is Int128 price)
            {
                Assert.IsTrue(price > 0, $"rank {rank}: {price}");
                rank++;
            }

            Assert.IsTrue(rank <= AttributeRanks.HighestRank);
            Assert.IsNull(AttributeRanks.GetPrice(table, rank, table[3], 10, growth, 0));
        }

        [TestMethod]
        [DataRow(0.0)]
        [DataRow(-1.0)]
        [DataRow(double.NaN)]
        public void WithoutGrowthTheTableIsTheLimit(double growth)
        {
            Assert.IsNotNull(AttributeRanks.GetPrice(table, 2, 300, 1, growth, 0));
            Assert.IsNull(AttributeRanks.GetPrice(table, 3, table[3], 1, growth, 0));
            Assert.IsNull(AttributeRanks.GetPrice(table, 50, table[3], 1, growth, 0));
        }

        [TestMethod]
        public void TheLimitIsKept()
        {
            Assert.IsNotNull(AttributeRanks.GetPrice(table, 3, table[3], 2, Growth, 5));
            Assert.IsNull(AttributeRanks.GetPrice(table, 3, table[3], 3, Growth, 5));
            Assert.IsNotNull(AttributeRanks.GetPrice(table, 2, 300, 1, Growth, 1), "the table is always allowed");
            Assert.IsNull(AttributeRanks.GetPrice(table, 1, 100, 0, Growth, 0));
            Assert.IsNull(AttributeRanks.GetPrice(table, 1, 100, -1, Growth, 0));
        }

        [TestMethod]
        public void TheCheckCommandKeepsRanksAboveTheTable()
        {
            Assert.AreEqual(50, AttributeRanks.GetCorrectRank(3, 50, table));
            Assert.AreEqual(2, AttributeRanks.GetCorrectRank(2, 50, table));
            Assert.AreEqual(3, AttributeRanks.GetCorrectRank(3, 1, table));
        }

        [TestMethod]
        [DataRow("str", "Strength")]
        [DataRow("SELF", "Self")]
        [DataRow("sta", "Stamina")]
        [DataRow("vit", "Health")]
        [DataRow("hea", "Health")]
        [DataRow("st", null)]
        [DataRow("", null)]
        [DataRow("strengthy", null)]
        public void NamesCanBeShort(string text, string name)
        {
            Assert.AreEqual(name, AttributeCommands.FindName(text));
        }
    }
}
