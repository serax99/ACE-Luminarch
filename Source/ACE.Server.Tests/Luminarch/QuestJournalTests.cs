using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Managers;
using ACE.Server.Web;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class QuestJournalTests
    {
        private const string List = """
            { "points": { "pickup": 1, "turn-in": 2, "completion": 5, "timer": 0 }, "quests": [
              { "name": "Flagged", "steps": [ { "id": "A", "type": "pickup" }, { "id": "B", "type": "completion" }, { "id": "C", "type": "turn-in", "with": "B" } ] },
              { "name": "By steps", "completion": true, "steps": [ { "id": "D", "type": "pickup", "required": true }, { "id": "E", "type": "turn-in", "required": true } ] },
              { "name": "Group", "steps": [ { "id": "F", "name": "Do it", "type": "turn-in" } ] } ] }
            """;

        private static QuestJournal Journal(string[] done, params string[] excluded)
        {
            return QuestJournal.From(QuestPoints.Parse(List), new HashSet<string>(done, StringComparer.OrdinalIgnoreCase).Contains, excluded.Contains);
        }

        [TestMethod]
        public void ANewAccountHasNothing()
        {
            var journal = Journal([]);

            Assert.AreEqual(0, journal.Points);
            Assert.AreEqual(16, journal.Total);
            CollectionAssert.AreEqual(new[] { true, true, false }, journal.Quests.Select(q => q.Ending).ToArray());
            Assert.IsFalse(journal.Quests.Any(q => q.Finished || q.Points != 0 || q.Steps.Any(s => s.Done)));
        }

        [TestMethod]
        public void StepsAndQuestsShowWhatIsDone()
        {
            var journal = Journal(["b", "D"]);

            Assert.AreEqual(6, journal.Points);
            Assert.IsTrue(journal.Quests[0].Finished);
            CollectionAssert.AreEqual(new[] { false, true, false }, journal.Quests[0].Steps.Select(s => s.Done).ToArray());
            Assert.IsFalse(journal.Quests[1].Finished);

            Assert.IsTrue(Journal(["D", "E"]).Quests[1].Finished);
            Assert.AreEqual(8, Journal(["D", "E"]).Points);
        }

        [TestMethod]
        public void AnExcludedStepIsWorthNothing()
        {
            var journal = Journal(["F"], "F");

            Assert.AreEqual(0, journal.Points);
            Assert.AreEqual(0, journal.Quests[2].Steps[0].Worth);
            Assert.IsTrue(journal.Quests[2].Steps[0].Done);
        }
    }
}
