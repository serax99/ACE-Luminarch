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
              {"id": "b", "name": "Kill creatures", "counts": "kills", "value": 3, "levels": [100, 1000, 5000], "rewards": [{"bank": {"luminance": 7}}, {}, {"items": [{"item": 273, "amount": 20}]}]}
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
        public void OurFileStaysTheSameWhenTheWebsiteWritesIt()
        {
            var text = Ours(AchievementList.FileName);
            var list = AchievementList.Parse(text);

            Assert.AreEqual(text.ReplaceLineEndings("\n"), AchievementList.Write(list.Ranks, list.All, list.Milestones));
        }

        [TestMethod]
        public void RanksHaveTheirOwnRewards()
        {
            var list = AchievementList.Parse(Example);

            Assert.IsNull(list.All[0].GetReward(1));
            Assert.AreEqual(7, list.All[1].GetReward(1).Bank["luminance"]);
            Assert.IsFalse(list.All[1].GetReward(2).HasClaim);
            Assert.IsTrue(list.All[1].GetReward(3).HasItems);
            Assert.IsNull(Achievements.Describe([list.All[0].GetReward(1), list.All[1].GetReward(2)]));

            var again = AchievementList.Parse(AchievementList.Write(list.Ranks, list.All, list.Milestones));
            Assert.AreEqual((273u, 20), (again.All[1].GetReward(3).Items[0].Item, again.All[1].GetReward(3).Items[0].Amount));
            Assert.IsNull(again.All[0].Rewards);
        }

        [TestMethod]
        public void ClaimedRewardsAreAddedUp()
        {
            static Achievements.ClaimResult Result(string name, long pyreals, string problem = null, long notes = 0) =>
                new(new("a", 1, name, new() { Bank = new() { ["pyreals"] = pyreals } }), problem, notes > 0 ? [("Trade Note", notes)] : []);

            Assert.AreEqual("One and Two: 1,500 pyreals in your bank and 30 Trade Note in your vault.", Achievements.Describe([Result("One", 1000, null, 10), Result("Two", 500, null, 20)]));
            Assert.AreEqual("One, Two and Three: 3 pyreals in your bank.", Achievements.Describe([Result("One", 1), Result("Two", 1), Result("Three", 1)]));
            Assert.AreEqual("4 ranks and milestones: 4 pyreals in your bank. The rewards of Five and Six still wait for you: your vault is full.",
                Achievements.Describe([.. Enumerable.Range(1, 4).Select(i => Result($"{i}", 1)), Result("Five", 1, "your vault is full"), Result("Six", 1, "your vault is full")]));
        }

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
        [DataRow("{}, ", "", "3 rewards")]
        [DataRow("{}", "null", "good amount")]
        [DataRow("\"luminance\": 7", "\"luminance\": 0", "good amount")]
        [DataRow("\"amount\": 20", "\"amount\": 0", "good amount")]
        [DataRow("\"pyreals\": 500", "\"pyreals\": -500", "good amount")]
        [DataRow("\"amount\": 10", "\"amount\": 0", "good amount")]
        [DataRow("\"BeaconofHope\"", "\"Beacon\"", "doesn't know")]
        [DataRow("\"BeaconofHope\"", "\"573\"", "doesn't know")]
        [DataRow("\"damageResist\": 1", "\"damageResist\": 101", "0 to 100")]
        [DataRow("\"damageResist\": 1", "\"skillCredits\": 11", "0 to 10")]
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
            Assert.AreEqual(1484, list.Total);
            Assert.HasCount(20, list.Milestones);
            Assert.AreEqual(10, list.Milestones.Sum(m => m.DamageResist));
            CollectionAssert.AreEqual(new[] { 3, 7, 11, 15, 19 }, list.Milestones.Where(m => m.SkillCredits == 1).Select(m => m.Number).ToArray());
            Assert.AreEqual(5, list.Milestones.Sum(m => m.SkillCredits));
            Assert.IsTrue(list.Milestones.All(m => m.Title == null == (m.TitleName == null)));
            Assert.IsTrue(list.All.All(a => Enumerable.Range(1, list.Ranks.Count).All(rank => a.GetReward(rank).HasClaim)));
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
