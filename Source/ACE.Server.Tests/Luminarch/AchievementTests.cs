using System;
using System.IO;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Command.Handlers;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class AchievementTests
    {
        private const string Example = """
            { "ranks": ["Lead", "Iron", "Copper"], "achievements": [
              {"id": "a", "name": "Finish quests", "counts": "quests", "value": 10, "levels": [10, 40, 100]},
              {"id": "b", "name": "Kill creatures", "counts": "kills", "value": 3, "levels": [100, 1000, 5000]}
            ], "milestones": [
              {"id": "m1", "points": 20, "bank": {"pyreals": 500}, "damageResist": 1},
              {"id": "m2", "points": 78, "items": [{"item": 273, "amount": 10}], "title": "BeaconofHope", "titleName": "Beacon of Hope"},
            ] }
            """;

        private static string Ours(string name)
        {
            var folder = new DirectoryInfo(AppContext.BaseDirectory);

            while (folder != null && !Directory.Exists(Path.Combine(folder.FullName, "Luminarch", "Content")))
                folder = folder.Parent;

            return File.ReadAllText(Path.Combine(folder.FullName, "Luminarch", "Content", name));
        }

        [TestMethod]
        [DataRow(0L, 0)]
        [DataRow(9L, 0)]
        [DataRow(10L, 1)]
        [DataRow(99L, 2)]
        [DataRow(100L, 3)]
        [DataRow(long.MaxValue, 3)]
        public void ARankIsReachedWithItsLevel(long amount, int rank) => Assert.AreEqual(rank, AchievementList.Parse(Example).All[0].GetRank(amount));

        [TestMethod]
        public void HigherRanksGiveMorePoints()
        {
            var list = AchievementList.Parse(Example);

            Assert.AreEqual(78, list.Total);
            Assert.AreEqual(10 + 20 + 3, list.Count((id, rank) => id == "a" ? rank <= 2 : rank == 1));
        }

        [TestMethod]
        [DataRow("\"counts\": \"kills\"", "\"counts\": \"deaths\"", "deaths")]
        [DataRow("\"id\": \"b\"", "\"id\": \"A\"", "twice")]
        [DataRow("[100, 1000, 5000]", "[100, 1000]", "3 levels")]
        [DataRow("[100, 1000, 5000]", "[100, 5000, 5000]", "must rise")]
        [DataRow("[100, 1000, 5000]", "[0, 1000, 5000]", "must rise")]
        [DataRow("\"value\": 3", "\"value\": -3", "less than 0")]
        [DataRow("\"value\": 3", "\"valeu\": 3", "valeu")]
        [DataRow("\"Iron\"", "\"lead\"", "same name")]
        [DataRow("\"m2\"", "\"M1\"", "twice")]
        [DataRow("\"points\": 78", "\"points\": 20", "more points")]
        [DataRow("\"points\": 78", "\"points\": 79", "only 78")]
        [DataRow("\"pyreals\": 500", "\"pyreals\": -500", "good amount")]
        [DataRow("\"amount\": 10", "\"amount\": 0", "good amount")]
        [DataRow("\"BeaconofHope\"", "\"Beacon\"", "doesn't know")]
        [DataRow("\"BeaconofHope\"", "\"573\"", "doesn't know")]
        [DataRow("\"damageResist\": 1", "\"damageResist\": 101", "0 to 100")]
        public void AMistakeIsNamed(string from, string to, string message)
        {
            Assert.Contains(message, Assert.ThrowsExactly<InvalidDataException>(() => AchievementList.Parse(Example.Replace(from, to))).Message);
        }

        [TestMethod]
        public void OurListIsRightAndCanBeReached()
        {
            var list = AchievementList.Parse(Ours("achievements.json"));
            var points = QuestPoints.Parse(Ours("quest-points.json"));

            CollectionAssert.AreEqual(new[] { "Lead", "Iron", "Copper", "Silver", "Gold", "Pyreal", "Platinum" }, list.Ranks.ToArray());
            Assert.AreEqual(756, list.Total);
            Assert.HasCount(10, list.Milestones);
            Assert.AreEqual(10, list.Milestones.Sum(m => m.DamageResist));
            Assert.IsTrue(list.Milestones.All(m => m.HasClaim && m.Items == null && m.Title == null == (m.TitleName == null)));
            CollectionAssert.AreEquivalent(Achievements.Kinds.ToArray(), list.All.Select(a => a.Counts).ToArray());

            Assert.IsLessThan(points.CountFinished(_ => true, _ => false), list.All.Single(a => a.Counts == Achievements.Quests).Levels[^1]);
            Assert.IsLessThan(points.Total, list.All.Single(a => a.Counts == Achievements.QuestPoints).Levels[^1]);
        }

        [TestMethod]
        public void OnlyFinishedQuestsThatGivePointsCount()
        {
            var list = QuestPoints.Parse("""
                { "points": { "pickup": 1, "completion": 5 }, "quests": [
                  { "name": "With a flag", "steps": [ {"id": "p1", "type": "pickup"}, {"id": "c1", "type": "completion"} ] },
                  { "name": "Without one", "completion": true, "steps": [ {"id": "p2", "type": "pickup", "required": true} ] },
                  { "name": "A group", "steps": [ {"id": "p3", "type": "pickup"} ] },
                  { "name": "", "steps": [ {"id": "c4", "type": "completion"} ] }
                ] }
                """);

            Assert.AreEqual(2, list.CountFinished(_ => true, _ => false));
            Assert.AreEqual(1, list.CountFinished(id => id != "c1", _ => false));
            Assert.AreEqual(0, list.CountFinished(_ => false, _ => false));
            Assert.AreEqual(1, list.CountFinished(_ => true, id => id is "p1" or "c1"));
        }

        [TestMethod]
        [DataRow(0, 5, "Finish quests: no rank yet, 5 of 10 for Lead (+10 points)")]
        [DataRow(2, 41, "Finish quests: Iron, 41 of 100 for Copper (+30 points)")]
        [DataRow(3, 500, "Finish quests: Copper, 500. That is the highest rank.")]
        public void PlayersReadWhatComesNext(int rank, int amount, string text)
        {
            var list = AchievementList.Parse(Example);

            Assert.AreEqual(text, AchievementCommands.Describe(list, new Achievements.Progress(list.All[0], amount, rank, 0)));
        }
    }
}
