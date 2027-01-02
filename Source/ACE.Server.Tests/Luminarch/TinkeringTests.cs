using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class TinkeringTests
    {
        private const ImbuedEffectType Crits = ImbuedEffectType.CriticalStrike | ImbuedEffectType.CripplingBlow;

        [TestMethod]
        public void TheFirstTenTinkersAreAsHardAsBefore()
        {
            for (var i = 0; i < 10; i++)
                Assert.AreEqual(RecipeManager.TinkeringDifficulty[i], Tinkering.GetDifficultyMod(i));

            Assert.AreEqual(10, RecipeManager.TinkeringDifficulty.Count);
        }

        [TestMethod]
        [DataRow(10, 5.0f)]
        [DataRow(14, 7.0f)]
        [DataRow(19, 9.5f)]
        [DataRow(29, 14.5f)]
        public void EachOneAfterThatIsHarder(int tinkered, float expected) => Assert.AreEqual(expected, Tinkering.GetDifficultyMod(tinkered), 0.0001f);

        [TestMethod]
        public void OnlyTheLimitOfTenIsReplaced()
        {
            const int tinkered = (int)PropertyInt.NumTimesTinkered;

            Assert.AreEqual(20, Tinkering.GetLimit(tinkered, (int)CompareType.GreaterThanEqual, 10, 20));
            Assert.AreEqual(0, Tinkering.GetLimit(tinkered, (int)CompareType.NotEqual, 0, 20), "hilts need a weapon without any tinkers");
            Assert.AreEqual(1, Tinkering.GetLimit((int)PropertyInt.ImbuedEffect, (int)CompareType.GreaterThanEqual, 1, 20));
            Assert.AreEqual(10, Tinkering.GetLimit((int)PropertyInt.ItemWorkmanship, (int)CompareType.GreaterThanEqual, 10, 20));
        }

        /// <summary>
        /// Players own these bags, so their numbers must stay the same
        /// </summary>
        [TestMethod]
        [DataRow(MaterialType.Sunstone, 4500431u)]
        [DataRow(MaterialType.Emerald, 4500432u)]
        [DataRow(MaterialType.WhiteSapphire, 4500433u)]
        [DataRow(MaterialType.Aquamarine, 4500434u)]
        [DataRow(MaterialType.Jet, 4500435u)]
        [DataRow(MaterialType.RedGarnet, 4500436u)]
        [DataRow(MaterialType.BlackGarnet, 4500437u)]
        [DataRow(MaterialType.ImperialTopaz, 4500438u)]
        [DataRow(MaterialType.Onyx, 4500439u)]
        public void NumbersStayTheSame(MaterialType salvage, uint bag)
        {
            var kind = Tinkering.FindKind(salvage);

            Assert.IsNotNull(kind);
            Assert.AreEqual(bag, Tinkering.GetBag(kind.Value));
            Assert.AreEqual(kind, Tinkering.FromBag(bag));
        }

        [TestMethod]
        [DataRow(10f, 10, true)]
        [DataRow(9.99f, 10, false)]
        [DataRow(10f, 2, true)]
        [DataRow(10f, 1, false)]
        public void PolishingNeedsSalvageAsGoodAsTheItem(float salvage, int item, bool possible) => Assert.AreEqual(possible, Tinkering.CanPolish(salvage, item));

        [TestMethod]
        public void OtherItemsAreNotBags()
        {
            Assert.IsNull(Tinkering.FromBag(Tinkering.Crucible));
            Assert.IsNull(Tinkering.FromBag(4500440));
            Assert.IsNull(Tinkering.FindKind(MaterialType.BlackOpal));
            Assert.IsNull(Tinkering.FindKind(null));
            Assert.IsNull(Tinkering.GetSalvage(21078));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Tinkering.GetBag(9));
        }

        [TestMethod]
        public void TheRendingMustFitTheWeapon()
        {
            var slash = Tinkering.FindKind(MaterialType.ImperialTopaz).Value;
            var pierce = Tinkering.FindKind(MaterialType.BlackGarnet).Value;
            var fire = Tinkering.FindKind(MaterialType.RedGarnet).Value;
            var armor = Tinkering.FindKind(MaterialType.Sunstone).Value;

            Assert.AreEqual(Crits | ImbuedEffectType.SlashRending, Tinkering.GetEffects(slash, false, DamageType.Slash));
            Assert.AreEqual(Crits | ImbuedEffectType.PierceRending, Tinkering.GetEffects(pierce, false, DamageType.Slash | DamageType.Pierce));
            Assert.IsNull(Tinkering.GetEffects(fire, false, DamageType.Slash));
            Assert.AreEqual(Crits | ImbuedEffectType.FireRending, Tinkering.GetEffects(fire, false, DamageType.Undef), "a bow without an element");
            Assert.AreEqual(Crits | ImbuedEffectType.ArmorRending, Tinkering.GetEffects(armor, false, DamageType.Fire));
            Assert.IsNull(Tinkering.GetEffects(armor, true, DamageType.Fire));
        }

        [TestMethod]
        public void NetherCastersTakeEveryBag()
        {
            for (var kind = 0; kind < Tinkering.Kinds.Count; kind++)
            {
                var rending = Tinkering.Kinds[kind].Salvage == MaterialType.Onyx ? ImbuedEffectType.NetherRending : 0;

                Assert.AreEqual(Crits | rending, Tinkering.GetEffects(kind, true, DamageType.Nether));
            }
        }

        [TestMethod]
        [DataRow(true, DamageType.Nether, true)]
        [DataRow(true, DamageType.Undef, true)]
        [DataRow(true, DamageType.Fire, false)]
        [DataRow(false, DamageType.Nether, true)]
        [DataRow(false, DamageType.Undef, false)]
        [DataRow(false, DamageType.Slash, false)]
        public void NetherRendingNeedsNether(bool isCaster, DamageType damage, bool expected)
        {
            Assert.AreEqual(expected, Tinkering.TakesNetherRending(isCaster, damage));

            var bag = Tinkering.FindKind(MaterialType.Onyx).Value;

            Assert.AreEqual(expected ? Crits | ImbuedEffectType.NetherRending : null, Tinkering.GetEffects(bag, isCaster, damage));
        }

        /// <summary>
        /// Rending is multiplied in before this, so what is left is how much more the vulnerability gives
        /// </summary>
        [TestMethod]
        [DataRow(2.5f, 1.0f, 2.5f)]
        [DataRow(2.5f, 2.0f, 2.5f)]
        [DataRow(2.0f, 2.5f, 2.5f)]
        [DataRow(1.0f, 2.5f, 2.5f)]
        [DataRow(1.0f, 1.0f, 1.0f)]
        public void OnlyTheStrongerOfRendingAndVulnerabilityCounts(float vulnerability, float rending, float expected)
            => Assert.AreEqual(expected, rending * Creature.GetStronger(vulnerability, rending), 0.0001f);

        [TestMethod]
        public void EffectsAreSoftened()
        {
            Assert.AreEqual(0.3f, Tinkering.Soften(0.1f, 0.5f, 0.5), 0.0001f);
            Assert.AreEqual(3.5f, Tinkering.Soften(1, 6, 0.5), 0.0001f);
            Assert.AreEqual(0.5f, Tinkering.Soften(0.1f, 0.5f, 1), 0.0001f);
            Assert.AreEqual(0.5f, Tinkering.Soften(0.1f, 0.5f, 7), 0.0001f);
            Assert.AreEqual(0.1f, Tinkering.Soften(0.1f, 0.5f, -1), 0.0001f);
        }

        [TestMethod]
        [DataRow(1 / 3.0, 0, 1 / 3.0)]
        [DataRow(1 / 3.0, 1, 5 / 9.0)]
        [DataRow(1 / 3.0, 2, 7 / 9.0)]
        [DataRow(0.0, 1, 1 / 3.0)]
        [DataRow(0.38, 3, 1.0)]
        [DataRow(0.0, 3, 1.0)]
        public void EachFoolproofPartTakesAThirdOfTheRisk(double chance, int foolproof, double expected)
        {
            Assert.AreEqual(expected, Tinkering.AddFoolproof(chance, foolproof), 0.0001);

            if (foolproof == 3)
                Assert.IsTrue(Tinkering.AddFoolproof(chance, foolproof) >= 1, "nothing may be left to luck");
        }

        [TestMethod]
        public void EverySalvageHasFoolproofOnes()
        {
            uint[] all = [30094, 30095, 30096, 30097, 30098, 30099, 30100, 30102, 30103, 30104, 36619, 36620, 36621, 36622, 36623, 36624, 36625, 36626, 36627, 36628, Tinkering.FoolproofOnyx];

            Assert.IsTrue(all.All(Tinkering.IsFoolproof));
            Assert.AreEqual(11, all.Select(Tinkering.GetSalvage).Where(m => m != null).Distinct().Count());
            Assert.IsFalse(Tinkering.IsFoolproof(21040));
            Assert.IsFalse(Tinkering.IsFoolproof(Tinkering.Onyx));
            Assert.IsNull(Tinkering.GetSalvage(30101), "peridot is for armor");
        }

        [TestMethod]
        public void ChancesAreThoseOfOneImbue()
        {
            Assert.AreEqual(1 / 3.0, Player.GetImbueChance(1000, 10, 8, 0, 0), 0.0001);
            Assert.AreEqual(1 / 3.0 + 0.05, Player.GetImbueChance(1000, 10, 8, 0, 1), 0.0001);
            Assert.AreEqual(0.5 / 3.0, Player.GetImbueChance(340, 10, 8, 0, 0), 0.0001, "the skill is the same as the difficulty");
            Assert.IsTrue(Player.GetImbueChance(600, 10, 8, 9, 0) < 0.001);
            Assert.IsTrue(Player.GetImbueChance(400, 7, 8, 0, 0) < Player.GetImbueChance(400, 8, 8, 0, 0));
        }
    }
}
