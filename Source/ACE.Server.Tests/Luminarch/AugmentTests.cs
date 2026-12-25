using System;
using System.Linq;
using System.Threading;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class AugmentTests
    {
        private const EnchantmentTypeFlags FloatAdd = EnchantmentTypeFlags.Float | EnchantmentTypeFlags.Additive;
        private const EnchantmentTypeFlags FloatMultiply = EnchantmentTypeFlags.Float | EnchantmentTypeFlags.Multiplicative;
        private const EnchantmentTypeFlags IntAdd = EnchantmentTypeFlags.Int | EnchantmentTypeFlags.Additive;
        private const EnchantmentTypeFlags SkillAdd = EnchantmentTypeFlags.Skill | EnchantmentTypeFlags.Additive;
        private const EnchantmentTypeFlags Armor = EnchantmentTypeFlags.BodyArmorValue | EnchantmentTypeFlags.Additive;

        private static readonly AugmentTerms terms = new("War", 100, 10, 50, 1);

        [TestMethod]
        public void EachOneCostsAStepMore()
        {
            Assert.AreEqual(100L, Augments.GetPrice(terms, 0, 1));
            Assert.AreEqual(150L, Augments.GetPrice(terms, 5, 1));
            Assert.AreEqual(Enumerable.Range(5, 10).Sum(n => Augments.GetPrice(terms, n, 1)), Augments.GetPrice(terms, 5, 10));
        }

        [TestMethod]
        public void ThereIsAnEnd()
        {
            Assert.IsNotNull(Augments.GetPrice(terms, 49, 1));
            Assert.IsNull(Augments.GetPrice(terms, 49, 2));
            Assert.IsNull(Augments.GetPrice(terms, 100, 1));
            Assert.IsNull(Augments.GetPrice(terms, 0, 0));
            Assert.IsNull(Augments.GetPrice(terms, 0, -5));
            Assert.IsNull(Augments.GetPrice(null, 0, 1));
            Assert.IsNull(Augments.GetPrice(terms with { Step = long.MaxValue }, 5, 10), "more than a long");
        }

        [TestMethod]
        public void EveryOneHasItsProperty()
        {
            foreach (var augment in Augments.All)
                Assert.AreEqual("Aug" + augment, Augments.GetProperty(augment).ToString());
        }

        [TestMethod]
        [DataRow("war", Augment.War)]
        [DataRow("MELEE", Augment.Melee)]
        [DataRow("meleed", Augment.MeleeDefense)]
        [DataRow("mag", Augment.MagicDefense)]
        [DataRow("spec", Augment.Specialize)]
        [DataRow("mis", null)]
        [DataRow("wa", null)]
        [DataRow("", null)]
        [DataRow("3", null)]
        public void NamesCanBeShort(string text, Augment? found)
        {
            Assert.AreEqual(found, Augments.Find(text));
        }

        [TestMethod]
        [DataRow(MagicSchool.CreatureEnchantment, SkillAdd, 6u, true, true, 40f, 50f)]
        [DataRow(MagicSchool.CreatureEnchantment, SkillAdd, 6u, true, false, 40f, 40f)]
        [DataRow(MagicSchool.CreatureEnchantment, SkillAdd, 6u, false, false, -40f, -50f)]
        [DataRow(MagicSchool.CreatureEnchantment, EnchantmentTypeFlags.Skill | EnchantmentTypeFlags.Multiplicative, 6u, true, true, 1.5f, 1.5f)]
        [DataRow(MagicSchool.ItemEnchantment, IntAdd, (uint)PropertyInt.ArmorLevel, true, false, 220f, 230f)]
        [DataRow(MagicSchool.ItemEnchantment, IntAdd, (uint)PropertyInt.ArmorLevel, false, false, -220f, -230f)]
        [DataRow(MagicSchool.ItemEnchantment, IntAdd, (uint)PropertyInt.WeaponAuraDamage, true, true, 20f, 25f)]
        [DataRow(MagicSchool.ItemEnchantment, IntAdd, (uint)PropertyInt.WeaponAuraDamage, true, false, 20f, 20f)]
        [DataRow(MagicSchool.ItemEnchantment, IntAdd, (uint)PropertyInt.WeaponAuraSpeed, true, true, -80f, -90f)]
        [DataRow(MagicSchool.ItemEnchantment, FloatAdd, (uint)PropertyFloat.WeaponAuraOffense, true, true, 0.2f, 0.3f)]
        [DataRow(MagicSchool.ItemEnchantment, FloatAdd, (uint)PropertyFloat.WeaponAuraElemental, true, true, 0.08f, 0.13f)]
        [DataRow(MagicSchool.ItemEnchantment, FloatAdd, (uint)PropertyFloat.ArmorModVsAcid, true, false, 2f, 2.1f)]
        [DataRow(MagicSchool.ItemEnchantment, FloatAdd, (uint)PropertyFloat.ArmorModVsNether, true, false, 2f, 2.1f)]
        [DataRow(MagicSchool.ItemEnchantment, FloatAdd, (uint)PropertyFloat.ArmorModVsAcid, false, false, -2f, -2f)]
        [DataRow(MagicSchool.LifeMagic, Armor, 0u, true, true, 250f, 260f)]
        [DataRow(MagicSchool.LifeMagic, Armor, 0u, false, false, -225f, -235f)]
        [DataRow(MagicSchool.LifeMagic, FloatMultiply, (uint)PropertyFloat.ResistFire, false, false, 3.1f, 3.2f)]
        [DataRow(MagicSchool.LifeMagic, FloatMultiply, (uint)PropertyFloat.HealthRate, true, true, 2.5f, 3.5f)]
        [DataRow(MagicSchool.LifeMagic, FloatMultiply, (uint)PropertyFloat.HealthRate, false, false, 0.4f, 0.4f)]
        [DataRow(MagicSchool.WarMagic, FloatAdd, 1u, false, false, 5f, 5f)]
        public void EnchantmentsGetStronger(MagicSchool school, EnchantmentTypeFlags type, uint key, bool beneficial, bool self, float value, float expected)
        {
            Assert.AreEqual(expected, Augments.GetStrength(school, type, key, beneficial, self, value, 10), 0.0001);
            Assert.AreEqual(value, Augments.GetStrength(school, type, key, beneficial, self, value, 0));
        }

        [TestMethod]
        [DataRow(IntAdd, 20f, 30f)]
        [DataRow(IntAdd, -20f, -30f)]
        [DataRow(FloatMultiply, 0.32f, 0.2f)]
        [DataRow(FloatMultiply, 2.8f, 3f)]
        public void TheStrongerOfTwoEqualSpellsCounts(EnchantmentTypeFlags type, float weak, float strong)
        {
            PropertiesEnchantmentRegistry Spell(int id, uint power, float value, double start) => new() { SpellId = id, SpellCategory = SpellCategory.StrengthRaising, PowerLevel = power, StatModType = type, StatModKey = 1, StatModValue = value, StartTime = start };

            PropertiesEnchantmentRegistry Top(params PropertiesEnchantmentRegistry[] spells) => spells.ToList().GetEnchantmentsTopLayerByStatModType(type, 1, new ReaderWriterLockSlim(), []).Single();

            // an item casts with a start time of 0, and the time of a player's spell runs down from there
            Assert.AreEqual(1, Top(Spell(1, 300, strong, -60), Spell(2, 300, weak, 0)).SpellId);
            Assert.AreEqual(2, Top(Spell(1, 300, weak, -60), Spell(2, 300, weak, 0)).SpellId, "as in ACE if both are the same");
            Assert.AreEqual(2, Top(Spell(1, 300, strong, 0), Spell(2, 350, weak, -60)).SpellId, "the more powerful spell still wins");
        }

        [TestMethod]
        public void ProtectionIsNeverComplete()
        {
            float Protect(float value, double points) => Augments.GetStrength(MagicSchool.LifeMagic, FloatMultiply, (uint)PropertyFloat.ResistFire, true, true, value, points);

            Assert.IsTrue(Protect(0.32f, 10) is < 0.32f and > 0.3f);
            Assert.AreEqual(0.07f, Protect(0.32f, 1e7), 0.0001);
            Assert.AreEqual(0.05f, Protect(0.1f, 1e7), 0.0001);
            Assert.AreEqual(0.02f, Protect(0.02f, 1e7), 0.0001, "never worse than without");
        }

        [TestMethod]
        public void AurasGainLessAndLess()
        {
            Assert.AreEqual(1, Augments.GetAuraBonus(100), 0.0001);
            Assert.AreEqual(1.375, Augments.GetAuraBonus(150), 0.0001);

            for (var n = 0; n < 2000; n++)
            {
                var gain = Augments.GetAuraBonus(n + 1) - Augments.GetAuraBonus(n);
                Assert.IsTrue(gain is > 0.00099 and < 0.01001, $"{n}: {gain}");
                Assert.IsTrue(gain >= Augments.GetAuraBonus(n + 2) - Augments.GetAuraBonus(n + 1) - 1e-9, $"{n}");
            }
        }
    }
}
