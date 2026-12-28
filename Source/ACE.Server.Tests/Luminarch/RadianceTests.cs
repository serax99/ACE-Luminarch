using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class RadianceTests
    {
        [TestMethod]
        [DataRow(null, 7u, 150, 100_000, 0.1)]
        [DataRow(null, 7u, 185, 800_000, 0.1)]
        [DataRow(null, 7u, 149, 800_000, 0.0)]
        [DataRow(null, 7u, 186, 800_000, 0.0)]
        [DataRow(null, 7u, 160, 99_999, 0.0, DisplayName = "no real fight")]
        [DataRow(null, 4_500_000u, 160, 800_000, 0.0, DisplayName = "our own without any")]
        [DataRow(25.5, 4_500_000u, 300, 0, 25.5, DisplayName = "our own")]
        [DataRow(0.0, 7u, 160, 800_000, 0.0, DisplayName = "says itself that it gives none")]
        [DataRow(-3.0, 7u, 160, 800_000, 0.0)]
        public void SomeMonstersGiveRadiance(double? own, uint classId, int level, int experience, double expected)
        {
            Assert.AreEqual(expected, Creature.GetRadianceForKill(own, classId, level, experience, 0.1, 150, 185));
        }

        [TestMethod]
        public void WithoutAHighestLevelAllStrongOnesDo()
        {
            Assert.AreEqual(0.1, Creature.GetRadianceForKill(null, 7, 900, 800_000, 0.1, 150, 0));
        }

        [TestMethod]
        [DataRow(0, 0, 0)]
        [DataRow(double.NaN, 0, 0)]
        [DataRow(0.1, 0.09, 1)]
        [DataRow(0.1, 0.11, 0)]
        [DataRow(2.25, 0.2, 3)]
        [DataRow(2.25, 0.3, 2)]
        [DataRow(double.PositiveInfinity, 0, 1_000_000_000_000)]
        public void PartsAreRightOnAverage(double amount, double roll, long expected)
        {
            Assert.AreEqual(expected, Player.GetWhole(amount, roll));
        }
    }
}
