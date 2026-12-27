using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class QuestPointsEditorTests
    {
        private const string List = """
            { "points": { "pickup": 1, "turn-in": 2, "completion": 5 }, "quests": [
              { "name": "Apple", "steps": [ { "id": "a1", "type": "pickup" }, { "id": "a2", "type": "completion" } ] },
              { "name": "Cherry", "completion": true, "steps": [ { "id": "c1", "type": "pickup", "required": true } ] }
            ] }
            """;

        private string file;
        private int reloads;
        private QuestPointsEditor editor;

        [TestInitialize]
        public void Start()
        {
            file = Path.GetTempFileName();
            File.WriteAllText(file, List);
            editor = new(file, () => { reloads++; return null; });
        }

        [TestCleanup]
        public void End() => File.Delete(file);

        private static QuestPoints.Quest Quest(string name, params string[] ids) => new() { Name = name, Steps = ids.Select(id => new QuestPoints.Step { Id = id, Type = "pickup" }).ToList() };

        private string Set(string name, QuestPoints.Quest quest) => editor.SetQuest(editor.Get().Version, name, quest);

        private string[] Names => editor.Get().List.Quests.Select(q => q.Name).ToArray();

        [TestMethod]
        public void OurListIsWrittenAsItIs()
        {
            var text = File.ReadAllText(Path.Combine(Path.GetDirectoryName(ThisFile()), "../../../Luminarch/Content", QuestPoints.FileName)).Replace("\r\n", "\n");
            var list = QuestPoints.Parse(text);

            Assert.AreEqual(text, QuestPoints.Write(list.Points, list.Quests));
        }

        private static string ThisFile([CallerFilePath] string path = null) => path;

        [TestMethod]
        public void EveryFieldIsKept()
        {
            var quest = new QuestPoints.Quest { Name = "Say \"hi\" \\ 'é'", Completion = true, Steps = [
                new() { Id = "x", Name = "Give it", Type = "turn-in", Points = 0, Required = true, Choice = "one", Npcs = [1, 2], Item = 3, SameItems = [4], Also = ["a1"] },
                new() { Id = "y", Type = "pickup", Pickup = 7 }, new() { Id = "z", Type = "pickup", With = "x" }] };

            Assert.IsNull(Set(null, quest));

            var read = editor.Get().List.Quests.Single(q => q.Name == quest.Name);
            var step = read.Steps[0];

            Assert.IsTrue(read.Completion && step.Required);
            Assert.AreEqual((0, "one", 3u, 7u, "x"), (step.Points.Value, step.Choice, step.Item.Value, read.Steps[1].Pickup.Value, read.Steps[2].With));
            CollectionAssert.AreEqual(new uint[] { 1, 2 }, step.Npcs);
            CollectionAssert.AreEqual(new uint[] { 4 }, step.SameItems);
            CollectionAssert.AreEqual(new[] { "a1" }, step.Also);
        }

        [TestMethod]
        public void QuestsCanBeAddedRenamedAndRemoved()
        {
            Assert.IsNull(Set(null, Quest("Banana", "b1")));
            CollectionAssert.AreEqual(new[] { "Apple", "Banana", "Cherry" }, Names);

            Assert.IsNull(Set("Banana", Quest("Berry", "b1", "b2")));
            CollectionAssert.AreEqual(new[] { "Apple", "Berry", "Cherry" }, Names);

            Assert.IsNull(Set("Berry", null));
            CollectionAssert.AreEqual(new[] { "Apple", "Cherry" }, Names);
            Assert.AreEqual(3, reloads);
        }

        [TestMethod]
        public void AMistakeChangesNothing()
        {
            var tooMuch = Quest("New", "n1");
            tooMuch.Steps[0].Points = 5000;

            foreach (var (name, quest) in new[] { (null, Quest("Apple", "n1")), (null, Quest("New", "a1")), (null, Quest("New")), (null, Quest(" ", "n1")), (null, Quest("New", "n\n1")), (null, tooMuch), ("Nothing", Quest("New", "n1")), ("Nothing", null), (null, null), ("Cherry", new QuestPoints.Quest { Name = "Cherry", Completion = true, Steps = Quest("", "c1").Steps }) })
                Assert.IsNotNull(Set(name, quest), $"{name} {quest?.Name}");

            Assert.AreEqual(List, File.ReadAllText(file));
            Assert.AreEqual(0, reloads);
        }

        [TestMethod]
        public void AnOlderVersionIsRefused()
        {
            var old = editor.Get().Version;

            Assert.IsNull(Set("Apple", Quest("Apple", "a1")));
            Assert.IsNotNull(editor.SetQuest(old, "Apple", null));
            Assert.AreEqual(2, Names.Length);
        }

        [TestMethod]
        public void TheTypesCanBeWorthSomethingElse()
        {
            Assert.IsNull(editor.SetPoints(editor.Get().Version, new Dictionary<string, int> { ["completion"] = 9 }));
            Assert.AreEqual(1 + 9 + 1 + 9, editor.Get().List.Total);

            foreach (var (type, value) in new[] { ("nothing", 1), ("pickup", -1), ("pickup", 1001) })
                Assert.IsNotNull(editor.SetPoints(editor.Get().Version, new Dictionary<string, int> { [type] = value }));
        }

        [TestMethod]
        public void ChangesCanBeUndoneUntilTheFileIsEditedByHand()
        {
            Assert.IsNull(editor.Get().Undo);
            Assert.IsNotNull(editor.Undo(editor.Get().Version));

            Assert.IsNull(Set("Apple", null));
            Assert.IsNull(Set("Cherry", Quest("Cherry", "c1", "c2")));
            Assert.AreEqual("Cherry", editor.Get().Undo);

            Assert.IsNull(editor.Undo(editor.Get().Version));
            Assert.AreEqual("Apple removed", editor.Get().Undo);
            Assert.IsNull(editor.Undo(editor.Get().Version));
            Assert.AreEqual(List, File.ReadAllText(file));

            Assert.IsNull(Set("Apple", null));
            File.AppendAllText(file, " ");
            Assert.IsNull(editor.Get().Undo);
            Assert.IsNotNull(editor.Undo(editor.Get().Version));
        }
    }
}
