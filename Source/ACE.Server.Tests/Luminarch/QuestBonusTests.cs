using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class QuestBonusTests
    {
        private static readonly Dictionary<string, bool> quests = new() { ["Started"] = false, ["Done"] = true, ["ColoArena1"] = true, ["ColoArena2"] = false };

        [TestMethod]
        [DataRow(6)]
        [DataRow(4, "done")]
        [DataRow(3, "coloarena*")]
        [DataRow(6, "ColoArena")]
        [DataRow(6, "Do")]
        [DataRow(0, "Started", "D*", "ColoArena*")]
        public void AQuestGivesOnePointWhenReceivedAndOneWhenCompletedUnlessExcluded(int points, params string[] excluded)
        {
            Assert.AreEqual(points, QuestBonus.CountPoints(quests, excluded));
        }

        [TestMethod]
        [DataRow(0L, 0.005, 0.0, 1.0)]
        [DataRow(200L, 0.005, 0.0, 2.0)]
        [DataRow(8000L, 0.005, 0.0, 41.0)]
        [DataRow(8000L, 0.005, 1.5, 2.5)]
        [DataRow(100L, 0.005, 1.5, 1.5)]
        [DataRow(200L, -0.005, 0.0, 1.0)]
        public void PointsAddUpToTheLimitAndNeverTakeExperienceAway(long points, double perPoint, double max, double modifier)
        {
            Assert.AreEqual(modifier, QuestBonus.GetModifier(points, perPoint, max), 0.0001);
        }

        [TestMethod]
        public void ThePointsOfAPlayerAreNotSavedWithTheCharacter()
        {
            Assert.Contains(PropertyInt64.QuestBonus, EphemeralProperties.PropertiesInt64);
        }
    }
}
