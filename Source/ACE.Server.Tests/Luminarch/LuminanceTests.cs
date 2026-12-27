using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class LuminanceTests
    {
        [TestMethod]
        [DataRow(null, 44478u, 200, 1_100_000, 500, DisplayName = "gives none itself")]
        [DataRow(75, 44478u, 200, 1_100_000, 500, DisplayName = "gives less itself")]
        [DataRow(1000, 44478u, 500, 1_100_000, 1000, DisplayName = "gives more itself")]
        [DataRow(75, 44478u, 199, 1_100_000, 75, DisplayName = "level too low")]
        [DataRow(null, 22116u, 666, 5_000, null, DisplayName = "no real fight")]
        [DataRow(null, 4_499_999u, 200, 100_000, 500, DisplayName = "last number before our own")]
        [DataRow(null, 4_500_000u, 300, 5_000_000, null, DisplayName = "our own without luminance")]
        [DataRow(20, 4_500_000u, 300, 5_000_000, 20, DisplayName = "our own with less")]
        public void OnlyStrongMonstersOfTheOriginalGameGiveAtLeastTheMinimum(int? own, uint classId, int level, int experience, int? expected)
        {
            Assert.AreEqual(expected, Creature.GetLuminanceForKill(own, classId, level, experience, 200, 500));
        }

        [TestMethod]
        [DataRow(0L, 75)]
        [DataRow(-5L, 75)]
        [DataRow(long.MaxValue, int.MaxValue)]
        public void TheMinimumCanBeAnyNumber(long minimum, int expected)
        {
            Assert.AreEqual(expected, Creature.GetLuminanceForKill(75, 44478, 200, 1_100_000, 200, minimum));
        }
    }
}
