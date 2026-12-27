using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class CreatureStudyTests
    {
        [TestMethod]
        [DataRow(0.1, 100, 10)]
        [DataRow(0.1, 101, 11)]
        [DataRow(0.1, 30, 3)]
        [DataRow(0.1, 4, 1)]
        [DataRow(0.1, 0, 1)]
        [DataRow(1.0, 7, 7)]
        [DataRow(5.0, 7, 7)]
        [DataRow(0.0, 100, 0)]
        [DataRow(-1.0, 100, 0)]
        public void ItTakesAPartOfThosePlaying(double share, int active, int needed) => Assert.AreEqual(needed, CreatureStudies.GetNeeded(share, active));
    }
}
