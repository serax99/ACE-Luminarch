using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: quest bonus. Changes the list of quests while the server runs, for the website. See Luminarch/QUEST-BONUS.md<para />
    /// A change only gets into the file if the whole list is still right with it.
    /// </summary>
    /// <param name="reload">Called after the file has changed. Returns what is wrong with it, or null</param>
    public class QuestPointsEditor(string file, Func<string> reload) : ListEditor(file, reload)
    {
        public const int MaxPoints = 1000, MaxSteps = 200, MaxLength = 200;

        /// <param name="Version">Changes with every change of the file</param>
        /// <param name="Undo">What an undo takes back, or null</param>
        public record State(string Version, QuestPoints List, string Undo);

        /// <exception cref="InvalidDataException">The file has a mistake</exception>
        /// <exception cref="IOException">There is no file</exception>
        public State Get()
        {
            var (version, text, undo) = Read();

            return new(version, QuestPoints.Parse(text), undo);
        }

        /// <param name="name">The quest as it is called now, or null for a new one</param>
        /// <param name="quest">What it should be, or null to remove it</param>
        /// <returns>What is wrong, or null</returns>
        public string SetQuest(string version, string name, QuestPoints.Quest quest) => Change(version, name == null ? $"new quest {quest?.Name}" : quest == null ? $"{name} removed" : name, (points, quests) =>
        {
            var at = name == null ? quests.Count : quests.FindIndex(q => q.Name == name);

            if (at < 0 || name == null && quest == null)
                return "There is no such quest.";

            if (quest == null)
            {
                quests.RemoveAt(at);
                return null;
            }

            quest.Name = quest.Name?.Trim();
            quest.Steps ??= [];

            if (string.IsNullOrEmpty(quest.Name))
                return "The quest needs a name.";
            if (quests.Where((_, i) => i != at).Any(q => q.Name.Equals(quest.Name, StringComparison.OrdinalIgnoreCase)))
                return $"There is another quest with the name {quest.Name}.";
            if (quest.Steps.Count is 0 or > MaxSteps || quest.Steps.Contains(null))
                return $"A quest needs 1 to {MaxSteps} steps.";
            if (quest.Steps.Any(s => s.Points > MaxPoints))
                return $"A step can't give more than {MaxPoints:N0} points.";

            foreach (var step in quest.Steps)
            {
                step.Name = string.IsNullOrWhiteSpace(step.Name) ? null : step.Name.Trim();

                // these only mean something in a quest that is finished by its steps
                if (!quest.Completion)
                    step.Required = false;
            }

            if (quest.Steps.SelectMany(s => new[] { s.Id, s.Name, s.Choice, s.With }.Concat(s.Also ?? [])).Append(quest.Name).Any(t => t != null && (t.Length > MaxLength || t.Any(char.IsControl))))
                return $"A text is longer than {MaxLength} letters, or has a line break in it.";

            if (at < quests.Count)
                quests[at] = quest;
            else
                quests.Insert(quests.FindIndex(q => string.Compare(q.Name, quest.Name, StringComparison.OrdinalIgnoreCase) > 0) is var before and >= 0 ? before : at, quest);

            return null;
        });

        /// <summary>
        /// What the types of steps are worth. The types themselves stay
        /// </summary>
        public string SetPoints(string version, IReadOnlyDictionary<string, int> values) => Change(version, "points of the types", (points, _) =>
        {
            if (values == null || values.Any(v => !points.ContainsKey(v.Key) || v.Value is < 0 or > MaxPoints))
                return $"A type gives 0 to {MaxPoints:N0} points.";

            foreach (var (type, value) in values)
                points[type] = value;

            return null;
        });

        private string Change(string version, string what, Func<Dictionary<string, int>, List<QuestPoints.Quest>, string> change) => Change(version, text =>
        {
            var list = QuestPoints.Parse(text);
            var (points, quests) = (new Dictionary<string, int>(list.Points), list.Quests.ToList());

            return change(points, quests) is { } problem ? (null, null, problem) : (QuestPoints.Write(points, quests), what, null);
        });

        protected override void Check(string text) => QuestPoints.Parse(text);
    }
}
