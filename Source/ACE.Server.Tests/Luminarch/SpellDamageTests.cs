using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class SpellDamageTests
    {
        [TestMethod]
        public void SpellsGainFromImperilWhatWeaponsDo()
        {
            // 450 armor, and 70 with Imperil
            var weapons = SkillFormula.CalcArmorMod(70) / SkillFormula.CalcArmorMod(450);

            Assert.AreEqual(weapons, Creature.GetImperilSpellMod(70, -380, 1), 0.001f);
            Assert.AreEqual(1 + (weapons - 1) / 2, Creature.GetImperilSpellMod(70, -380, 0.5), 0.001f);
        }

        [TestMethod]
        public void ArmorBelowZeroStillCounts()
        {
            Assert.AreEqual(SkillFormula.CalcArmorMod(-100) / SkillFormula.CalcArmorMod(100), Creature.GetImperilSpellMod(-100, -200, 1), 0.001f);
        }

        [TestMethod]
        public void NothingChangesWithoutImperilOrWithoutAShare()
        {
            Assert.AreEqual(1, Creature.GetImperilSpellMod(450, 0, 1));
            Assert.AreEqual(1, Creature.GetImperilSpellMod(650, 200, 1));
            Assert.AreEqual(1, Creature.GetImperilSpellMod(70, -380, 0));
            Assert.AreEqual(1, Creature.GetImperilSpellMod(70, -380, -1));
        }

        [TestMethod]
        public void OnlyTheShareOfAVulnerabilityCounts()
        {
            Assert.AreEqual(4, Creature.GetShare(5, 0.75));
            Assert.AreEqual(1, Creature.GetShare(1, 0.75));
            Assert.AreEqual(1, Creature.GetShare(0.5f, 0.75));
        }

        [TestMethod]
        public void VoidCursesFollowTheNormalFormula()
        {
            // 99 below zero is just under twice the damage. With ACE's default it was 100 times
            Assert.AreEqual(1.99f, Creature.GetNegativeRatingMod(-99), 0.001f);
            Assert.AreEqual(100f, Creature.GetNegativeRatingMod(-99, true), 0.1f);
        }
    }
}
