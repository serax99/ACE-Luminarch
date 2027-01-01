using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class WeaponElementsTests
    {
        private const uint Flamberge = 30576, Flaming = 30577, Frost = 30578, Acid = 30579, Lightning = 30580;

        private static DamageType GetDamage(uint weapon) => weapon switch
        {
            Flamberge => DamageType.Slash | DamageType.Pierce,
            Flaming => DamageType.Fire,
            Frost => DamageType.Cold,
            Acid => DamageType.Acid,
            Lightning => DamageType.Electric,
            _ => DamageType.Undef
        };

        [TestMethod]
        public void EveryWeaponIsInOneFamily()
        {
            var weapons = WeaponElements.Families.SelectMany(f => f.Weapons).ToList();

            Assert.AreEqual(weapons.Count, weapons.Distinct().Count());
            Assert.IsTrue(WeaponElements.Families.All(f => f.Weapons.Count is 5 or 7 or 8 && WeaponElements.Elements.All(e => !f.Name.StartsWith(e.Word + " "))));
            Assert.AreEqual("Flamberge", WeaponElements.FindFamily(Acid).Name);
            Assert.AreSame(WeaponElements.FindFamily(29262), WeaponElements.FindFamily(43381), "sceptres of fire and nether");
            Assert.IsNull(WeaponElements.FindFamily(306), "a longbow has no element");
        }

        [TestMethod]
        [DataRow(DamageType.Fire, true, 7)]
        [DataRow(DamageType.Fire, false, 6)]
        [DataRow(DamageType.Slash | DamageType.Pierce, true, 6)]
        [DataRow(DamageType.Nether, true, 7)]
        [DataRow(DamageType.Nether, false, 7)]
        public void AWeaponAlwaysChanges(DamageType current, bool nether, int expected)
        {
            var choices = WeaponElements.GetChoices(current, nether);

            Assert.AreEqual(expected, choices.Count);
            Assert.AreEqual(expected, choices.Distinct().Count());
            Assert.IsTrue(choices.All(c => (c & current) == 0));
            Assert.AreEqual(nether && current != DamageType.Nether, choices.Contains(DamageType.Nether));
        }

        [TestMethod]
        [DataRow(DamageType.Pierce, Flamberge)]
        [DataRow(DamageType.Electric, Lightning)]
        [DataRow(DamageType.Bludgeon, null)]
        [DataRow(DamageType.Nether, null)]
        public void TheVersionOfTheGameIsUsedIfThereIsOne(DamageType element, uint? expected)
            => Assert.AreEqual(expected, WeaponElements.FindVersion(WeaponElements.FindFamily(Flaming), element, GetDamage));

        [TestMethod]
        public void OtherVersionsGetAName()
        {
            Assert.AreEqual("Nether Flamberge", WeaponElements.GetName(WeaponElements.FindFamily(Flaming), DamageType.Nether));
            Assert.AreEqual("Blunt Flamberge", WeaponElements.GetName(WeaponElements.FindFamily(Flaming), DamageType.Bludgeon));
            Assert.AreEqual("Nether Compound Bow", WeaponElements.GetName(WeaponElements.FindFamily(31798), DamageType.Nether));
        }

        [TestMethod]
        [DataRow(Skill.WarMagic, DamageType.Nether, Skill.VoidMagic)]
        [DataRow(Skill.VoidMagic, DamageType.Fire, Skill.WarMagic)]
        [DataRow(Skill.WarMagic, DamageType.Cold, Skill.WarMagic)]
        [DataRow(Skill.LifeMagic, DamageType.Nether, Skill.LifeMagic)]
        public void CastersNeedTheSkillOfTheirMagic(Skill current, DamageType element, Skill expected)
            => Assert.AreEqual(expected, WeaponElements.GetCasterSkill(current, element));
    }
}
