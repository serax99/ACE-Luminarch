using System;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class LeechTests
    {
        private const double Share = 0.01, PerSecond = 8; // 2% of 400 health

        [TestMethod]
        [DataRow(SkillAdvancementClass.Inactive, 0.5)]
        [DataRow(SkillAdvancementClass.Untrained, 0.5)]
        [DataRow(SkillAdvancementClass.Trained, 1.0)]
        [DataRow(SkillAdvancementClass.Specialized, 1.5)]
        public void HealingDecidesHowStrongItIs(SkillAdvancementClass healing, double expected) => Assert.AreEqual(expected, Leech.GetStrength(healing, 0.5, 1.5));

        /// <param name="every">How many seconds lie between two hits</param>
        private static int Fight(double damagePerSecond, double every, double seconds, double perSecond = PerSecond, uint missing = 1000)
        {
            var limit = new LeechLimit();
            var health = 0;

            for (var i = 0; i * every < seconds; i++)
                health += limit.Take(1000 + i * every, damagePerSecond * every, Share, perSecond, missing);

            return health;
        }

        [TestMethod]
        [DataRow(43000, 0.3)]
        [DataRow(12000, 0.5)]
        [DataRow(5500, 2.0)]
        [DataRow(4100, 2.9)]
        [DataRow(4100, 4.5)]
        public void FastAndSlowWeaponsGiveTheSame(double damagePerSecond, double every)
        {
            // what was saved up before the fight comes on top
            Assert.AreEqual(60 * PerSecond + LeechLimit.SavedSeconds * PerSecond, Fight(damagePerSecond, every, 60), PerSecond * LeechLimit.SavedSeconds);
        }

        [TestMethod]
        public void WeakHitsAddUp()
        {
            // 30 damage is worth 0.3 health, so most hits give nothing on their own
            Assert.AreEqual(18, Fight(30, 1, 60), 1);
            Assert.AreEqual(0, Fight(30, 1, 3));
        }

        [TestMethod]
        public void NoHitGivesMoreThanWasSavedUp()
        {
            var limit = new LeechLimit();

            Assert.AreEqual(40, limit.Take(1000, 1_000_000, Share, PerSecond, 1000));
            Assert.AreEqual(0, limit.Take(1000, 1_000_000, Share, PerSecond, 1000));
            Assert.AreEqual(8, limit.Take(1001, 1_000_000, Share, PerSecond, 1000));
            Assert.AreEqual(40, limit.Take(9999, 1_000_000, Share, PerSecond, 1000));
        }

        [TestMethod]
        public void NothingIsUsedUpWithFullHealth()
        {
            var limit = new LeechLimit();

            Assert.AreEqual(0, limit.Take(1000, 1_000_000, Share, PerSecond, 0));
            Assert.AreEqual(5, limit.Take(1000, 1_000_000, Share, PerSecond, 5));
            Assert.AreEqual(35, limit.Take(1000, 1_000_000, Share, PerSecond, 1000));
        }

        [TestMethod]
        public void ItCanBeTurnedOff()
        {
            Assert.AreEqual(0, Fight(12000, 0.5, 60, 0));
            Assert.AreEqual(0, new LeechLimit().Take(1000, 1_000_000, 0, PerSecond, 1000));
            Assert.AreEqual(0, new LeechLimit().Take(1000, 1_000_000, -1, -1, 1000));
        }
    }
}
