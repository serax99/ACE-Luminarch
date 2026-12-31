using System;
using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class SlayerStoneTests
    {
        /// <summary>
        /// Players own these items, so their numbers must stay the same
        /// </summary>
        [TestMethod]
        [DataRow(CreatureType.Lugian, 4500401u, 4500521u)]
        [DataRow(CreatureType.Tusker, 4500402u, 4500522u)]
        [DataRow(CreatureType.Virindi, 4500403u, 4500523u)]
        [DataRow(CreatureType.Drudge, 4500404u, 4500524u)]
        [DataRow(CreatureType.Banderling, 4500405u, 4500525u)]
        [DataRow(CreatureType.Mosswart, 4500406u, 4500526u)]
        [DataRow(CreatureType.Sclavus, 4500407u, 4500527u)]
        public void NumbersStayTheSame(CreatureType kind, uint essence, uint stoneOfTier2)
        {
            Assert.AreEqual(essence, SlayerStones.GetEssence(kind));
            Assert.AreEqual(stoneOfTier2, SlayerStones.GetStone(2, kind));
            Assert.AreEqual(4500412u, SlayerStones.GetCore(2));
        }

        [TestMethod]
        public void EveryItemIsOnlyOneThing()
        {
            HashSet<uint> all = [];

            foreach (var kind in SlayerStones.Kinds)
            {
                Assert.IsTrue(all.Add(SlayerStones.GetEssence(kind)));
                Assert.AreEqual(kind, SlayerStones.FromEssence(SlayerStones.GetEssence(kind)));
            }

            for (var tier = 1; tier <= SlayerStones.HighestTier; tier++)
            {
                Assert.IsTrue(all.Add(SlayerStones.GetCore(tier)));
                Assert.AreEqual(tier, SlayerStones.FromCore(SlayerStones.GetCore(tier)));

                foreach (var kind in SlayerStones.Kinds)
                {
                    Assert.IsTrue(all.Add(SlayerStones.GetStone(tier, kind)));
                    Assert.AreEqual((tier, kind), SlayerStones.FromStone(SlayerStones.GetStone(tier, kind)));
                }
            }

            for (var id = 4500390u; id < 4500630; id++)
            {
                var roles = (SlayerStones.FromEssence(id) != null ? 1 : 0) + (SlayerStones.FromCore(id) != null ? 1 : 0) + (SlayerStones.FromStone(id) != null ? 1 : 0);
                Assert.AreEqual(all.Contains(id) ? 1 : 0, roles, id.ToString());
            }
        }

        [TestMethod]
        [DataRow(null, null, StoneUse.New)]
        [DataRow(CreatureType.Lugian, 1, StoneUse.Upgrade)]
        [DataRow(CreatureType.Lugian, 2, StoneUse.NotBetter)]
        [DataRow(CreatureType.Lugian, 3, StoneUse.NotBetter)]
        [DataRow(CreatureType.Tusker, 1, StoneUse.ReplacesOther)]
        [DataRow(CreatureType.Tusker, 9, StoneUse.ReplacesOther)]
        [DataRow(CreatureType.Lugian, null, StoneUse.HasItsOwn)]
        [DataRow(CreatureType.Undead, null, StoneUse.HasItsOwn)]
        public void WeaponsTakeOnlyWhatHelpsThem(CreatureType? slayer, int? stoneTier, StoneUse expected)
        {
            Assert.AreEqual(expected, SlayerStones.CheckWeapon(slayer, stoneTier, 2, CreatureType.Lugian));
        }

        [TestMethod]
        public void HigherTiersGiveAndTakeMore()
        {
            for (var tier = 2; tier <= SlayerStones.HighestTier; tier++)
                Assert.IsTrue(SlayerStones.GetEssences(tier) > SlayerStones.GetEssences(tier - 1));

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SlayerStones.GetCore(0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SlayerStones.GetCore(11));
            Assert.AreEqual("LumBossLugian02", SlayerStones.GetBossQuest(2, CreatureType.Lugian));
            Assert.AreEqual("LumBossSclavus10", SlayerStones.GetBossQuest(10, CreatureType.Sclavus));
        }
    }
}
