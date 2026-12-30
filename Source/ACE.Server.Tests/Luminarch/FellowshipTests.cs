using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Server.Entity;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class FellowshipTests
    {
        [TestMethod]
        [DataRow(XpType.Quest, ShareType.All, false, ShareType.Allegiance)]
        [DataRow(XpType.Quest, ShareType.All, true, ShareType.All)]
        [DataRow(XpType.Quest, ShareType.None, true, ShareType.None)]
        [DataRow(XpType.Kill, ShareType.All, false, ShareType.All)]
        public void QuestExperienceIsOnlySharedIfTheSettingSaysSo(XpType xpType, ShareType shareType, bool shareQuests, ShareType expected)
        {
            Assert.AreEqual(expected, FellowshipRules.GetShareType(xpType, shareType, shareQuests));
        }

        [TestMethod]
        [DataRow(1, 1.0)]
        [DataRow(2, 0.75)]
        [DataRow(5, 0.5)]
        [DataRow(9, 0.3)]
        public void UpToNineSharersGetWhatAceGivesThem(int sharers, double share)
        {
            Assert.AreEqual(share, Fellowship.GetMemberSharePercent(sharers));
        }

        [TestMethod]
        [DataRow(3.0)]
        [DataRow(5.0)]
        public void MoreSharersNeverGetMoreEachOrMoreThanTheMostTogether(double maxTotal)
        {
            var last = Fellowship.GetMemberSharePercent(9);

            for (var sharers = 10; sharers <= FellowshipRules.SizeLimit; sharers++)
            {
                var share = FellowshipRules.GetLargeSharePercent(sharers, maxTotal);

                Assert.IsLessThanOrEqualTo(last, share);
                Assert.IsLessThanOrEqualTo(maxTotal + 0.0001, share * sharers);
                Assert.IsGreaterThan(2.69, share * sharers, "the group earns less than nine would");
                last = share;
            }
        }

        [TestMethod]
        public void ABadSettingStillGivesEverybodyTogetherWhatWasEarned()
        {
            Assert.AreEqual(1.0, FellowshipRules.GetLargeSharePercent(20, 0) * 20, 0.0001);
        }
    }
}
