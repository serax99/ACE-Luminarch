using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class BuffBotTests
    {
        [TestMethod]
        [DataRow(1, 4)]
        [DataRow(34, 4)]
        [DataRow(35, 5)]
        [DataRow(60, 5)]
        [DataRow(61, 6)]
        [DataRow(104, 6)]
        [DataRow(105, 7)]
        [DataRow(1500, 7)]
        public void TheSpellsFollowTheLevel(int level, int expected)
        {
            Assert.AreEqual(expected, Player.GetBuffLevel(level, 35, 61, 105));
        }

        [TestMethod]
        public void ALevelCanBeSkippedOrGivenToEverybody()
        {
            Assert.AreEqual(7, Player.GetBuffLevel(1, 0, 0, 0));
            Assert.AreEqual(4, Player.GetBuffLevel(300, 999_999, 999_999, 999_999));
            Assert.AreEqual(6, Player.GetBuffLevel(50, 60, 50, 105));
        }
    }
}
