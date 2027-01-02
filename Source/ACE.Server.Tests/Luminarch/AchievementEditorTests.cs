using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Managers;
using ACE.Server.Web;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class AchievementEditorTests
    {
        private const string List = """
            { "ranks": ["Lead", "Iron"], "achievements": [
              {"id": "a", "name": "Finish quests", "counts": "quests", "value": 10, "levels": [10, 40]}
            ], "milestones": [
              {"id": "m1", "points": 10, "bank": {"pyreals": 500}, "damageResist": 1},
              {"id": "m2", "points": 20, "items": [{"item": 273, "amount": 10}], "title": "BeaconofHope", "titleName": "Beacon of Hope", "announce": true}
            ] }
            """;

        private string file;
        private int reloads;
        private AchievementEditor editor;

        [TestInitialize]
        public void Start()
        {
            file = Path.GetTempFileName();
            File.WriteAllText(file, List);
            editor = new(file, () => { reloads++; return null; }, list =>
            {
                if (list.All.SelectMany(a => a.Rewards ?? []).Concat(list.Milestones).Any(m => m.Bank?.ContainsKey("gold") == true))
                    throw new InvalidDataException("no gold");
            });
        }

        [TestCleanup]
        public void End() => File.Delete(file);

        private string Change(Action<List<string>, List<AchievementList.Achievement>, List<AchievementList.Milestone>> change)
        {
            var (version, list, _) = editor.Get();
            var (ranks, achievements, milestones) = (list.Ranks.ToList(), list.All.ToList(), list.Milestones.ToList());
            change(ranks, achievements, milestones);

            return editor.Set(version, ranks, achievements, milestones);
        }

        [TestMethod]
        public void SavingWithoutAChangeKeepsTheFile()
        {
            Assert.IsNull(Change((_, _, _) => { }));
            Assert.AreEqual(List, File.ReadAllText(file));
            Assert.IsNull(editor.Get().Undo);
        }

        [TestMethod]
        public void AChangeIsSavedAndCanBeUndone()
        {
            Assert.IsNull(Change((ranks, achievements, milestones) => { ranks.Add("Copper"); achievements[0].Levels.Add(90); milestones[0].Points = 12; milestones[0].SkillCredits = 2; }));

            var (version, list, undo) = editor.Get();
            Assert.AreEqual("ranks and achievements and milestones", undo);
            Assert.AreEqual("Copper", list.Ranks[2]);
            Assert.AreEqual(12, list.Milestones[0].Points);
            Assert.AreEqual(2, list.Milestones[0].SkillCredits);
            Assert.AreEqual(500, list.Milestones[0].Bank["pyreals"]);
            Assert.AreEqual((273u, 10, "BeaconofHope", "Beacon of Hope", true, 0), (list.Milestones[1].Items[0].Item, list.Milestones[1].Items[0].Amount, list.Milestones[1].Title, list.Milestones[1].TitleName, list.Milestones[1].Announce, list.Milestones[1].DamageResist));

            Assert.IsNull(editor.Undo(version));
            Assert.AreEqual(List, File.ReadAllText(file));
            Assert.AreEqual(2, reloads);
        }

        [TestMethod]
        public void MilestonesAreSortedAndNewOnesGetTheirOwnId()
        {
            Assert.IsNull(Change((_, _, milestones) => { milestones.Add(new() { Points = 15 }); milestones.Add(new() { Points = 5 }); }));

            var saved = editor.Get().List.Milestones;
            Assert.AreEqual("5 10 15 20", string.Join(' ', saved.Select(m => m.Points)));
            Assert.AreEqual("m1 m2", string.Join(' ', saved.Select(m => m.Id).Where(id => !id.StartsWith("milestone-2"))));
            Assert.HasCount(4, saved.Select(m => m.Id).Distinct().ToList());
        }

        [TestMethod]
        public void RanksGetRewardsAndLoseThem()
        {
            Assert.IsNull(Change((_, achievements, _) => achievements[0].Rewards = [new(), new() { Bank = new() { ["pyreals"] = 5 }, Items = [new() { Item = 273, Amount = 2 }] }]));

            var reward = editor.Get().List.All[0].GetReward(2);
            Assert.AreEqual((5L, 273u, 2), (reward.Bank["pyreals"], reward.Items[0].Item, reward.Items[0].Amount));

            // none at all is the same as before
            Assert.IsNull(Change((_, achievements, _) => achievements[0].Rewards = [new(), new()]));
            Assert.IsNull(editor.Get().List.All[0].Rewards);
        }

        [TestMethod]
        public void AMistakeChangesNothing()
        {
            foreach (var (error, change) in new (string, Action<List<string>, List<AchievementList.Achievement>, List<AchievementList.Milestone>>)[]
            {
                ("needs 3 levels", (r, _, _) => r.Add("Copper")),
                ("must rise", (_, a, _) => a[0].Levels[1] = 10),
                ("more points than the one before", (_, _, m) => m[0].Points = 20),
                ("give only 30", (_, _, m) => m[1].Points = 31),
                ("no gold", (_, _, m) => m[0].Bank["gold"] = 1),
                ("isn't in the list any more", (_, _, m) => m[0].Id = "made up"),
                ("larger than", (_, a, _) => a[0].Levels[1] = long.MaxValue),
                ("larger than", (_, _, m) => m[0].Bank["pyreals"] = long.MaxValue),
                ("doesn't know", (_, _, m) => m[0].Title = "Nobody"),
                ("line break", (_, a, _) => a[0].Name = "a\nb"),
                ("missing", (_, a, _) => a[0].Rewards = [new(), null]),
                ("2 rewards", (_, a, _) => a[0].Rewards = [new() { Bank = new() { ["pyreals"] = 1 } }]),
                ("no gold", (_, a, _) => a[0].Rewards = [new() { Bank = new() { ["gold"] = 1 } }, new()]),
                ("larger than", (_, a, _) => a[0].Rewards = [new() { Bank = new() { ["pyreals"] = long.MaxValue } }, new()]),
                ("more than 1,000", (_, a, _) => a[0].Value = 1001),
                ("missing", (_, a, _) => a.Add(null)),
            })
            {
                StringAssert.Contains(Change(change) ?? "saved", error);
                Assert.AreEqual(List, File.ReadAllText(file));
            }

            StringAssert.Contains(editor.Set("old", [], [], []), "in the meantime");
            Assert.AreEqual(0, reloads);
        }

        [TestMethod]
        public void TitlesAreFoundByTheirWords()
        {
            Assert.AreEqual("BeaconofHope", AchievementsApi.FindTitles("beacon hope").Single().Id);
            Assert.AreEqual("Life Mage", AchievementsApi.FindTitles("life mage").First().Name);
            Assert.IsEmpty(AchievementsApi.FindTitles(" "));
        }
    }
}
