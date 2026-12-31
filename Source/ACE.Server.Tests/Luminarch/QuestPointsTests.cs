using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Entity.Models;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class QuestPointsTests
    {
        private const string Types = "\"points\": { \"pickup\": 1, \"turn-in\": 2, \"completion\": 5, \"timer\": 0 }";

        private static QuestPoints Parse(string quests) => QuestPoints.Parse($"{{ {Types}, \"quests\": [ {quests} ] }}");

        private static long Count(QuestPoints list, params string[] has) => list.Count(id => has.Contains(id, StringComparer.OrdinalIgnoreCase), _ => false);

        private static QuestPoints Ours([CallerFilePath] string path = "")
        {
            return QuestPoints.Parse(File.ReadAllText(Path.Combine(Path.GetDirectoryName(path), "../../../Luminarch/Content", QuestPoints.FileName)));
        }

        [TestMethod]
        public void StepsPayOnceAndThoseOfOneActionPayTogether()
        {
            var list = Parse("""{ "name": "Q", "steps": [ { "id": "A", "type": "pickup" }, { "id": "Done", "type": "completion" }, { "id": "Wait", "type": "timer" }, { "id": "Access", "type": "turn-in", "with": "Done" }, { "id": "Own", "type": "timer", "points": 3 } ] }""");

            Assert.AreEqual(0, Count(list));
            Assert.AreEqual(1, Count(list, "a", "Unknown"));
            Assert.AreEqual(5, Count(list, "Done", "Access", "Wait"));
            Assert.AreEqual(3, Count(list, "Own"));
            Assert.AreEqual(9, list.Total);
            Assert.AreEqual(5, list.Count(_ => true, id => id is "A" or "Own"));
        }

        [TestMethod]
        [DataRow(1, "A")]
        [DataRow(3, "A", "Left")]
        [DataRow(4, "Left", "Right")]
        [DataRow(8, "A", "B", "C")]
        [DataRow(8, "A", "B", "Left")]
        [DataRow(10, "A", "B", "Left", "Right")]
        public void AQuestWithoutAFlagIsFinishedWithAllRequiredStepsAndOneOfEachChoice(int points, params string[] has)
        {
            var list = Parse("""{ "name": "Q", "completion": true, "steps": [ { "id": "A", "type": "pickup", "required": true }, { "id": "B", "type": "timer", "required": true }, { "id": "Left", "type": "turn-in", "required": true, "choice": "side" }, { "id": "Right", "type": "turn-in", "required": true, "choice": "side" }, { "id": "C", "type": "turn-in", "required": true, "choice": "side" }, { "id": "Extra", "type": "pickup" } ] }""");

            Assert.AreEqual(points, Count(list, has));
        }

        [TestMethod]
        [DataRow("""{ "name": "Q", "steps": [ { "id": "A", "type": "pickup" }, { "id": "a", "type": "pickup" } ] }""", "twice")]
        [DataRow("""{ "name": "Q", "steps": [ { "id": "A", "type": "pikup" } ] }""", "pikup")]
        [DataRow("""{ "name": "Q", "steps": [ { "id": "A", "type": "pickup", "requird": true } ] }""", "requird")]
        [DataRow("""{ "name": "Q", "steps": [ { "id": "A", "type": "pickup", "with": "B" } ] }""", "with B")]
        [DataRow("""{ "name": "Q", "steps": [ { "id": "A", "type": "turn-in", "item": 5 } ] }""", "npcs")]
        [DataRow("""{ "name": "Q", "steps": [ { "id": "A", "type": "turn-in", "npcs": [ 1 ], "item": 5 }, { "id": "B", "type": "turn-in", "npcs": [ 2, 1 ], "item": 5 } ] }""", "same turn-in")]
        [DataRow("""{ "name": "Q", "completion": true, "steps": [ { "id": "A", "type": "pickup" } ] }""", "no required")]
        [DataRow("""{ "name": "Q", "completion": true, "steps": [ { "id": "A", "type": "completion", "required": true } ] }""", "twice")]
        [DataRow("""{ "name": "Q" """, "")]
        public void AMistakeInTheListIsNamed(string quest, string message)
        {
            Assert.Contains(message, Assert.ThrowsExactly<InvalidDataException>(() => Parse(quest)).Message);
        }

        /// <summary>
        /// ACE gives a flag called "completed" for one of the things these want back, whatever is still missing
        /// </summary>
        [TestMethod]
        [DataRow("Worcer's Missing Heirlooms", "HoltburgRedoubtCompleted_1111", 8)]
        [DataRow("Alfrin's Stolen Supplies", "DrudgeHideoutCompleted_1111", 4)]
        [DataRow("Lou Ka's Stolen Items", "BraidMansionRuinCompleted_1111", 8)]
        [DataRow("Lubziklan al-Luq's Stolen Goods", "SeaTempleCatacombsCompleted_1111", 7)]
        [DataRow("Nen Ai's Pet Drudge", "PetDrudgeCompleted_1111", 2)]
        public void StarterQuestsNeedEverythingHandedIn(string name, string flag, int handIns)
        {
            var quest = Ours().Quests.Single(q => q.Name == name);

            Assert.AreEqual(handIns, quest.Steps.Count(s => s.Required && s.Type == "turn-in"));
            Assert.IsTrue(quest.IsFinished(_ => true));
            Assert.IsFalse(quest.IsFinished(id => id == flag));

            foreach (var missing in quest.Steps.Where(s => s.Type == "turn-in"))
                Assert.IsFalse(quest.IsFinished(id => id != missing.Id), missing.Name);
        }

        [TestMethod]
        [DataRow("Alfrin's Stolen Supplies", 18)]
        [DataRow("Eastham Sewer Quest", 7)]
        [DataRow("Shade Iron", 7)]
        [DataRow("Training Academy Quest", 30)]
        [DataRow("Atamarr Tasks", 27)]
        [DataRow("Slave Master Quest", 16)]
        [DataRow("Clutch of Kings (Broodu)", 10)]
        [DataRow("Small Tasks", 54)]
        [DataRow("Boss Trophies", 49)]
        [DataRow("Message Shards", 12)]
        [DataRow("Treasure Chests", 83)]
        [DataRow("Betting and Games", 0)]
        [DataRow("Timers and Counters", 0)]
        [DataRow("Invoking Stones", 77)]
        [DataRow("Assassin's Roost", 20)]
        [DataRow("Ancient Crest Quest", 7)]
        [DataRow("Lost Messenger", 11)]
        [DataRow("Lesser Olthoi Armor", 32)]
        [DataRow("Greater Olthoi Armor", 32)]
        [DataRow("Harvester Pincer Quest", 7)]
        [DataRow("Armored Tusker Tusk Quest", 6)]
        [DataRow("Crafting Forges (Low)", 7)]
        [DataRow("Baron's Amulet of Life Giving Quest", 7)]
        [DataRow("Adept Test", 9)]
        [DataRow("Aug Gem: Sir Bellas", 8)]
        [DataRow("Undead Mechanic Quest", 25)]
        [DataRow("Sword of Bellenesse", 10)]
        [DataRow("Lady Aerfalle Quest (Low)", 10)]
        public void OurListHasTheQuestsAsAgreed(string quest, int points)
        {
            Assert.AreEqual(points, Ours().Quests.Single(q => q.Name == quest).Worth);
        }

        [TestMethod]
        [DataRow(2, "GinSword", "heartofmadness")]
        [DataRow(2, "DevastatedWatcherTokenGiven", "DevastatedWatcherFlagged")]
        [DataRow(4, "DevastatedWatcherTokenGiven", "RuinedWatcherTokenGiven")]
        [DataRow(5, "ShadeIronWait", "ShadeIronComplete")]
        [DataRow(14, "GaveOlthoiScoutNote1", "GaveOlthoiScoutNote2", "GaveOlthoiScoutNote3", "GaveOlthoiScoutNote4", "GaveOlthoiScoutNote5", "GaveOlthoiScoutNote6", "GaveOlthoiScoutNote7")]
        [DataRow(0, "PickedUpBroodMatronTail")]
        [DataRow(6, "LumAtamarrIron", "LumAtamarrCopper", "LumAtamarrBronze", "AtamarrDone")]
        [DataRow(13, "LumAtamarrIron", "LumAtamarrCopper", "LumAtamarrBronze", "LumAtamarrSilver")]
        [DataRow(5, "NeftetFreeHatsheputWait")]
        [DataRow(5, "LumCoralGolemsKilled")]
        [DataRow(0, "CraftingForgeCompleted0710", "ForgeEssenceGiven1204", "FacesMukkirComplete1005", "OswaldLogicWrong")]
        [DataRow(0, "ChampionBullgaraBet", "CarenziRaceWins", "HarbingerRaiseAxe", "GaerlanSword", "RiddleWind", "OlthoiTokenKey")]
        [DataRow(5, "LostMessengerQuest_Wait")]
        [DataRow(5, "pickup:40582")]
        [DataRow(6, "pickup:32937")]
        [DataRow(2, "LifestoneFound1111", "ToTheBarkeep")]
        [DataRow(4, "InvokingStoneArwic30", "InvokingStoneAyan30", "InvokingStoneTurnIn")]
        [DataRow(0, "ApplicationGiven", "RecruitSent", "WaspWingGiven", "OilGiven")]
        public void OurListPaysTheseFlagsAsAgreed(int points, params string[] flags)
        {
            Assert.AreEqual(points, Count(Ours(), flags));
        }

        [TestMethod]
        public void TheTrainingAcademyIsFinishedWithItsLastStepOnly()
        {
            var quest = Ours().Quests.Single(q => q.Name == "Training Academy Quest");

            Assert.IsTrue(quest.IsFinished(_ => true));

            foreach (var step in quest.Steps.Where(s => s.Worth > 0))
                Assert.IsFalse(quest.IsFinished(id => id != step.Id), step.Id);

            Assert.AreEqual(4, Count(Ours(), "SentryTaskComplete", "PathwardenComplete"));
        }

        [TestMethod]
        public void EveryQuestOfOurListCanBeFinished()
        {
            var open = Ours().Quests.Where(q => !q.Completion && q.Steps.All(s => s.Type != QuestPoints.CompletionType)).Select(q => q.Name);

            CollectionAssert.AreEqual(new[] { "Astral Murk Warrens", "Betting and Games", "Blazing Ridge Citadel", "Boss Trophies", "Fishing", "Gleaming Sclavus Cathedral", "Glimmering Murk Warrens", "Incandescent Black Spawn Den", "Incandescent Wilderness Citadel", "Kindled Black Spawn Den", "Kindled Hills Citadel", "Message Shards", "Olthoi Invasion", "Resplendent Black Spawn Den", "Resplendent Mountain Citadel", "Searing Murk Warrens", "Small Tasks", "Society Keeps and Stores", "Starborn Desert Citadel", "Sunforged Sclavus Cathedral", "Temple of Enlightenment", "Timers and Counters", "Treasure Chests" }, open.ToArray());
        }

        [TestMethod]
        public void OurListKnowsTurnInsByNpcAndItem()
        {
            var list = Ours();

            Assert.AreEqual("GaveOlthoiScoutNote1", list.FindTurnIn(24248, 24252).Id);
            Assert.AreEqual("Alfrin's Stolen Supplies", list.Steps.First(s => s.Item == 30488).Quest.Name);
            Assert.IsNull(list.FindTurnIn(5772, 30488), "a town crier");

            var powder = list.Steps.Single(s => s.Item == 42644);
            Assert.AreSame(powder, list.FindTurnIn(powder.Npcs[0], 43133), "both kinds of powder are one step");
            Assert.AreEqual("Eastham Sewer Quest", list.FindPickup(1313).Quest.Name);
            Assert.AreEqual("Training Academy Quest", list.FindPickup(12709).Quest.Name);
        }

        private static PropertiesEmote Set(EmoteCategory category, string quest, uint? item, params (EmoteType Type, string Message)[] emotes)
        {
            return new PropertiesEmote { Category = category, Quest = quest, WeenieClassId = item, PropertiesEmoteAction = emotes.Select(e => new PropertiesEmoteAction { Type = (uint)e.Type, Message = e.Message }).ToList() };
        }

        [TestMethod]
        public void TheFlagsOfATurnInAreFoundThroughTheTestsOfTheNpc()
        {
            var sets = new List<PropertiesEmote>
            {
                Set(EmoteCategory.Give, null, 5, (EmoteType.InqQuest, "Wait@x")),
                Set(EmoteCategory.QuestFailure, "wait@x", null, (EmoteType.StampQuest, "Done@y"), (EmoteType.InqQuest, "Wait@x")),
                Set(EmoteCategory.Give, null, 6, (EmoteType.StampQuest, "Other")),
                Set(EmoteCategory.Use, "Wait@x", null, (EmoteType.StampQuest, "Used")),
            };

            CollectionAssert.AreEquivalent(new[] { "Done" }, QuestTurnIn.GetFlags(sets, 5).ToArray());
        }

        [TestMethod]
        public void AnItemThatAnNpcLooksAtCountsOnceItIsTakenAndRewarded()
        {
            static PropertiesEmoteAction Emote(EmoteType type, long? amount = null, uint? item = null) => new() { Type = (uint)type, Amount64 = amount, WeenieClassId = item };

            var step = Ours().FindTurnIn(24248, 24252);
            var item = step.Item.Value;

            var shown = new QuestTurnIn(null, step, item, false);
            Assert.IsFalse(shown.IsDone(Emote(EmoteType.Tell)));
            Assert.IsFalse(shown.IsDone(Emote(EmoteType.TakeItems, null, item + 1)), "another item");
            Assert.IsFalse(shown.IsDone(Emote(EmoteType.AwardXP, 100)), "not taken yet");
            Assert.IsTrue(shown.IsDone(Emote(EmoteType.TakeItems, null, item)));

            Assert.IsTrue(new QuestTurnIn(null, step, item, true).IsDone(Emote(EmoteType.AwardXP, 100)));
        }

        [TestMethod]
        public void TakingExperienceOrGivingTheItemBackIsNoReward()
        {
            static PropertiesEmoteAction Emote(EmoteType type, long? amount = null, uint? item = null) => new() { Type = (uint)type, Amount64 = amount, WeenieClassId = item };

            Assert.IsTrue(QuestTurnIn.IsReward(Emote(EmoteType.AwardXP, 100), 5));
            Assert.IsFalse(QuestTurnIn.IsReward(Emote(EmoteType.AwardXP, -100), 5));
            Assert.IsTrue(QuestTurnIn.IsReward(Emote(EmoteType.Give, null, 6), 5));
            Assert.IsFalse(QuestTurnIn.IsReward(Emote(EmoteType.Give, null, 5), 5));
            Assert.IsFalse(QuestTurnIn.IsReward(Emote(EmoteType.Tell), 5));
        }
    }
}
