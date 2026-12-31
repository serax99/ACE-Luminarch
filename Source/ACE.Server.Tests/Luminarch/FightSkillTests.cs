using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class FightSkillTests
    {
        [TestMethod]
        [DataRow(300u, 400u)]
        [DataRow(650u, 550u)]
        [DataRow(0u, 500u)]
        public void LowSkillsAreAsInTheOriginalGame(uint skill, uint difficulty)
        {
            Assert.AreEqual(SkillCheck.GetSkillChance(skill, difficulty), SkillCheck.GetFightChance(skill, difficulty, 600));
        }

        [TestMethod]
        public void HighSkillsCompareInPercent()
        {
            // 10% more is worth the same with any skill
            Assert.AreEqual(SkillCheck.GetFightChance(1100, 1000, 600), SkillCheck.GetFightChance(11000, 10000, 600), 0.0001);
            Assert.AreEqual(0.5, SkillCheck.GetFightChance(5000, 5000, 600), 0.0001);

            // the original game decides everything at 300 points
            Assert.IsLessThan(0.001, SkillCheck.GetFightChance(5000, 5300, 0));
            Assert.AreEqual(0.26, SkillCheck.GetFightChance(5000, 5300, 600), 0.01);
        }

        [TestMethod]
        public void ZeroIsTheOriginalGame()
        {
            Assert.AreEqual(SkillCheck.GetSkillChance(3000u, 2950u), SkillCheck.GetFightChance(3000, 2950, 0));
        }
    }
}
