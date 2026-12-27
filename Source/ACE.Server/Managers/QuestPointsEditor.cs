using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: quest bonus. Changes the list of quests while the server runs, for the website. See Luminarch/QUEST-BONUS.md<para />
    /// A change only gets into the file if the whole list is still right with it.
    /// </summary>
    /// <param name="reload">Called after the file has changed. Returns what is wrong with it, or null</param>
    public class QuestPointsEditor(string file, Func<string> reload)
    {
        public const int MaxPoints = 1000, MaxSteps = 200, MaxLength = 200;
        private const int MaxUndo = 50;

        private readonly object sync = new();
        private readonly List<(string Before, string After, string What)> changes = [];

        /// <param name="Version">Changes with every change of the file</param>
        /// <param name="Undo">What an undo takes back, or null</param>
        public record State(string Version, QuestPoints List, string Undo);

        /// <exception cref="InvalidDataException">The file has a mistake</exception>
        /// <exception cref="IOException">There is no file</exception>
        public State Get()
        {
            lock (sync)
            {
                var text = File.ReadAllText(file);

                return new(GetVersion(text), QuestPoints.Parse(text), changes.LastOrDefault() is { What: not null } last && last.After == text ? last.What : null);
            }
        }

        public static string GetVersion(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)))[..16];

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

        public string Undo(string version)
        {
            lock (sync)
            {
                if (changes.Count == 0)
                    return "There is nothing to undo since the server has started.";

                var last = changes[^1];

                if (Save(version, text => (last.Before, text == last.After ? null : "The file was changed by hand since then, so that can't be undone here.")) is { } error)
                    return error;

                changes.RemoveAt(changes.Count - 1);

                return null;
            }
        }

        private string Change(string version, string what, Func<Dictionary<string, int>, List<QuestPoints.Quest>, string> change)
        {
            lock (sync)
            {
                string before = null, after = null;

                var error = Save(version, text =>
                {
                    var list = QuestPoints.Parse(text);
                    var (points, quests) = (new Dictionary<string, int>(list.Points), list.Quests.ToList());
                    var problem = change(points, quests);

                    before = text;
                    after = problem == null ? QuestPoints.Write(points, quests) : null;

                    return (after, problem);
                });

                if (error != null || before == after)
                    return error;

                changes.Add((before, after, what));

                if (changes.Count > MaxUndo)
                    changes.RemoveAt(0);

                return null;
            }
        }

        private string Save(string version, Func<string, (string Text, string Error)> change)
        {
            try
            {
                var before = File.ReadAllText(file);

                if (GetVersion(before) != version)
                    return "The list has changed in the meantime. Reload the page, then repeat your change.";

                var (text, error) = change(before);

                if (error != null)
                    return error;

                QuestPoints.Parse(text);

                // so that the file is never there by half
                File.WriteAllText($"{file}.tmp", text);
                File.Move($"{file}.tmp", file, true);

                return reload();
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                return ex.Message;
            }
        }
    }
}
