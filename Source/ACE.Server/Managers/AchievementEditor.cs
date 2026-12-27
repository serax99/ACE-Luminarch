using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: achievements. Changes the achievements and milestones while the server runs, for the website. See Luminarch/ACHIEVEMENTS.md
    /// </summary>
    /// <param name="checkRewards">Throws an InvalidDataException if a reward doesn't exist</param>
    public class AchievementEditor(string file, Func<string> reload, Action<AchievementList> checkRewards) : ListEditor(file, reload)
    {
        public const int MaxValue = 1000, MaxRanks = 20, MaxEntries = 100, MaxRewards = 20, MaxLength = 60;

        /// <summary>
        /// The website can't read larger numbers exactly
        /// </summary>
        public const long MaxAmount = 9_000_000_000_000_000;

        /// <param name="Version">Changes with every change of the file</param>
        /// <param name="Undo">What an undo takes back, or null</param>
        public record State(string Version, AchievementList List, string Undo);

        /// <exception cref="InvalidDataException">The file has a mistake</exception>
        /// <exception cref="IOException">There is no file</exception>
        public State Get()
        {
            var (version, text, undo) = Read();

            return new(version, AchievementList.Parse(text), undo);
        }

        protected override void Check(string text) => checkRewards(AchievementList.Parse(text));

        /// <summary>
        /// Replaces the whole list. New achievements and milestones come without an id and get one that was never used before,
        /// as accounts keep what they have reached by its id.
        /// </summary>
        /// <returns>What is wrong, or null</returns>
        public string Set(string version, List<string> ranks, List<AchievementList.Achievement> achievements, List<AchievementList.Milestone> milestones) => Change(version, text =>
        {
            var before = AchievementList.Parse(text);

            if (GetProblem(before, ranks, achievements, milestones) is { } problem)
                return (null, null, problem);

            var number = 0;
            string NewId(string kind) => $"{kind}-{DateTime.UtcNow:yyyyMMddHHmmss}-{++number}";

            foreach (var achievement in achievements)
            {
                achievement.Id ??= NewId("achievement");
                achievement.Name = achievement.Name?.Trim();
                achievement.Rewards = achievement.Rewards?.Any(r => r is not { HasClaim: false }) == true ? achievement.Rewards : null;
            }

            foreach (var milestone in milestones)
            {
                milestone.Id ??= NewId("milestone");
                milestone.Title = string.IsNullOrWhiteSpace(milestone.Title) ? null : milestone.Title;
                milestone.TitleName = milestone.Title == null || string.IsNullOrWhiteSpace(milestone.TitleName) ? null : milestone.TitleName.Trim();
            }

            ranks = ranks.Select(r => r?.Trim()).ToList();
            milestones = milestones.OrderBy(m => m.Points).ToList();

            string Part(IEnumerable<string> r, IEnumerable<AchievementList.Achievement> a, IEnumerable<AchievementList.Milestone> m) => AchievementList.Write(r, a, m);

            var what = new[]
            {
                before.Ranks.SequenceEqual(ranks) ? null : "ranks",
                Part([], before.All, []) == Part([], achievements, []) ? null : "achievements",
                Part([], [], before.Milestones) == Part([], [], milestones) ? null : "milestones",
            }.Where(w => w != null);

            // a file written by hand looks different, but that alone is no change
            return what.Any() ? (AchievementList.Write(ranks, achievements, milestones), string.Join(" and ", what), null) : (text, null, null);
        });

        private static string GetProblem(AchievementList before, List<string> ranks, List<AchievementList.Achievement> achievements, List<AchievementList.Milestone> milestones)
        {
            if (ranks == null || achievements == null || milestones == null || achievements.Contains(null) || milestones.Contains(null) || achievements.Any(a => a.Rewards?.Contains(null) == true))
                return "Something is missing in what was sent.";
            var rewards = achievements.SelectMany(a => a.Rewards ?? []).Concat(milestones).ToList();

            if (ranks.Count > MaxRanks)
                return $"There can be {MaxRanks} ranks at most.";
            if (achievements.Count > MaxEntries || milestones.Count > MaxEntries)
                return $"There can be {MaxEntries} achievements and {MaxEntries} milestones at most.";
            if (achievements.Any(a => a.Id != null && before.All.All(b => b.Id != a.Id)) || milestones.Any(m => m.Id != null && before.Milestones.All(b => b.Id != m.Id)))
                return "One of them isn't in the list any more. Reload the page.";
            if (achievements.Any(a => a.Value > MaxValue))
                return $"An achievement can't be worth more than {MaxValue:N0} points.";
            if (achievements.SelectMany(a => a.Levels ?? []).Concat(rewards.SelectMany(r => r.Bank?.Values ?? Enumerable.Empty<long>())).Any(n => n > MaxAmount))
                return $"A number is larger than {MaxAmount:N0}. That can only be written into the file by hand.";
            if (rewards.Any(r => r.Bank?.Count > MaxRewards || r.Items?.Count > MaxRewards))
                return $"A rank or milestone can give {MaxRewards} currencies and {MaxRewards} items at most.";
            if (ranks.Concat(achievements.Select(a => a.Name)).Concat(milestones.Select(m => m.TitleName)).Any(t => t != null && (t.Length > MaxLength || t.Any(char.IsControl))))
                return $"A name is longer than {MaxLength} letters, or has a line break in it.";

            return null;
        }
    }
}
