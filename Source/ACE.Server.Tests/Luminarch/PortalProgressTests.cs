using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class PortalProgressTests
    {
        [DataTestMethod]
        [DataRow(5, 25L, true)]
        [DataRow(4, 25L, false)]
        [DataRow(5, 24L, false)]
        [DataRow(150, 1400L, true)]
        [DataRow(0, 0L, false)]
        public void Player_NeedsBoth(int enlightenments, long augments, bool expected) =>
            Assert.AreEqual(expected, Portal.HasProgress(enlightenments, augments, 5, 25));

        [TestMethod]
        public void Portal_WithoutRequirement_IsOpen() => Assert.IsTrue(Portal.HasProgress(0, 0, 0, 0));

        [DataTestMethod]
        [DataRow(0, 0, null)]
        [DataRow(5, 25, "You need 5 enlightenments and 25 Creature augmentations to use this portal.")]
        [DataRow(1, 0, "You need 1 enlightenment to use this portal.")]
        [DataRow(0, 1, "You need 1 Creature augmentation to use this portal.")]
        public void Text_NamesWhatIsNeeded(int enlightenments, int augments, string expected) =>
            Assert.AreEqual(expected, Portal.DescribeProgress(enlightenments, augments));
    }
}
