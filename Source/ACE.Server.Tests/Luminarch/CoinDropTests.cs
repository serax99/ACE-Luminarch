using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class CoinDropTests
    {
        [TestMethod]
        [DataRow(0, 0, 0)]
        [DataRow(-1, 0, 0)]
        [DataRow(double.NaN, 0, 0)]
        [DataRow(0.01, 0.0099, 1)]
        [DataRow(0.01, 0.01, 0)]
        [DataRow(1, 0.9999, 1)]
        [DataRow(1, 0, 1)]
        [DataRow(2.5, 0.49, 3)]
        [DataRow(2.5, 0.51, 2)]
        [DataRow(1e30, 0, 1000)]
        [DataRow(double.PositiveInfinity, 0, 1000)]
        public void TheChanceDecidesHowManyCoinsDrop(double chance, double roll, int expected)
        {
            Assert.AreEqual(expected, Creature.GetCoinCount(chance, roll));
        }
    }
}
