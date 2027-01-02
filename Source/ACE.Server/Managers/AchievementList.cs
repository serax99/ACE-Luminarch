using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

using ACE.Entity.Enum;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: achievements. The achievements and milestones in achievements.json. See Luminarch/ACHIEVEMENTS.md
    /// </summary>
    public class AchievementList
    {
        public class Achievement
        {
            /// <summary>
            /// Ranks are saved with this, so it must never change
            /// </summary>
            public string Id { get; set; }

            public string Name { get; set; }

            /// <summary>
            /// One of <see cref="Achievements.Kinds"/>
            /// </summary>
            public string Counts { get; set; }

            /// <summary>
            /// The points of the first rank. The second one gives twice as many, and so on
            /// </summary>
            public int Value { get; set; }

            /// <summary>
            /// What each rank takes
            /// </summary>
            public List<long> Levels { get; set; }

            /// <summary>
            /// What the account can claim for each rank. null if no rank gives anything
            /// </summary>
            public List<Reward> Rewards { get; set; }

            /// <returns>The highest rank for this amount, 0 if there is none yet</returns>
            public int GetRank(decimal amount) => Levels.Count(level => amount >= level);

            public int GetPoints(int rank) => Value * rank;

            public Reward GetReward(int rank) => Rewards?[rank - 1];
        }

        /// <summary>
        /// What can be claimed, once for each account
        /// </summary>
        public class Reward
        {
            /// <summary>
            /// For the bank: how much of each currency
            /// </summary>
            public Dictionary<string, long> Bank { get; set; }

            /// <summary>
            /// For the vault
            /// </summary>
            public List<RewardItem> Items { get; set; }

            [JsonIgnore]
            public bool HasClaim => Bank is { Count: > 0 } || HasItems;

            [JsonIgnore]
            public bool HasItems => Items is { Count: > 0 };
        }

        public class Milestone : Reward
        {
            /// <summary>
            /// Milestones are saved with this, so it must never change
            /// </summary>
            public string Id { get; set; }

            /// <summary>
            /// The achievement points it takes
            /// </summary>
            public int Points { get; set; }

            /// <summary>
            /// A title for all characters, by its name in <see cref="CharacterTitle"/>
            /// </summary>
            public string Title { get; set; }

            /// <summary>
            /// The title as players read it
            /// </summary>
            public string TitleName { get; set; }

            /// <summary>
            /// Damage resistance rating for all characters. That of all milestones adds up
            /// </summary>
            public int DamageResist { get; set; }

            /// <summary>
            /// Skill credits for all characters, once each. They are kept through enlightenment
            /// </summary>
            public int SkillCredits { get; set; }

            /// <summary>
            /// If everybody is told when somebody reaches it
            /// </summary>
            public bool Announce { get; set; }

            /// <summary>
            /// Its place in the list, from 1
            /// </summary>
            [JsonIgnore]
            public int Number { get; internal set; }
        }

        public class RewardItem
        {
            /// <summary>
            /// The weenie class id
            /// </summary>
            public uint Item { get; set; }

            public int Amount { get; set; } = 1;
        }

        private class File
        {
            public List<string> Ranks { get; set; }
            public List<Achievement> Achievements { get; set; }
            public List<Milestone> Milestones { get; set; }
        }

        public const string FileName = "achievements.json";

        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, // finds spelling mistakes
        };

        private static readonly JsonSerializerOptions plain = new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        /// <summary>
        /// Their names, from the first to the highest
        /// </summary>
        public IReadOnlyList<string> Ranks { get; private init; }

        public IReadOnlyList<Achievement> All { get; private init; }

        /// <summary>
        /// From the first to the last
        /// </summary>
        public IReadOnlyList<Milestone> Milestones { get; private init; }

        /// <summary>
        /// The points of all ranks together
        /// </summary>
        public int Total => All.Sum(a => Enumerable.Range(1, Ranks.Count).Sum(a.GetPoints));

        private AchievementList() { }

        public string GetRankName(int rank) => Ranks[rank - 1];

        /// <param name="reached">If the account has this rank of the achievement</param>
        public int Count(Func<string, int, bool> reached) => All.Sum(a => Enumerable.Range(1, Ranks.Count).Where(rank => reached(a.Id, rank)).Sum(a.GetPoints));

        /// <exception cref="InvalidDataException">Something in the list is wrong. The message says what.</exception>
        public static AchievementList Parse(string json)
        {
            File file;

            try
            {
                file = JsonSerializer.Deserialize<File>(json, options);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(ex.Message, ex);
            }

            if (file?.Ranks == null || file.Achievements == null)
                throw new InvalidDataException("The list needs \"ranks\" and \"achievements\".");
            if (file.Ranks.Count == 0 || file.Ranks.Any(string.IsNullOrWhiteSpace))
                throw new InvalidDataException("There must be at least one rank, and each needs a name.");
            if (file.Ranks.Distinct(StringComparer.OrdinalIgnoreCase).Count() != file.Ranks.Count)
                throw new InvalidDataException("Two ranks have the same name.");

            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var achievement in file.Achievements)
            {
                if (string.IsNullOrWhiteSpace(achievement?.Id) || achievement.Id.Length > 60)
                    throw new InvalidDataException("An achievement has no id, or one that is too long.");
                if (!ids.Add(achievement.Id))
                    throw new InvalidDataException($"The achievement {achievement.Id} is in the list twice.");
                if (string.IsNullOrWhiteSpace(achievement.Name))
                    throw new InvalidDataException($"The achievement {achievement.Id} has no name.");
                if (!Achievements.Kinds.Contains(achievement.Counts))
                    throw new InvalidDataException($"The achievement {achievement.Id} counts {achievement.Counts ?? "nothing"}. It can be: {string.Join(", ", Achievements.Kinds)}.");
                if (achievement.Value < 0)
                    throw new InvalidDataException($"The achievement {achievement.Id} has less than 0 points.");
                if (achievement.Levels?.Count != file.Ranks.Count)
                    throw new InvalidDataException($"The achievement {achievement.Id} needs {file.Ranks.Count} levels, one for each rank.");
                if (achievement.Levels[0] < 1 || achievement.Levels.Zip(achievement.Levels.Skip(1)).Any(l => l.First >= l.Second))
                    throw new InvalidDataException($"The levels of the achievement {achievement.Id} must rise, and start at 1 or more.");
                if (achievement.Rewards != null && achievement.Rewards.Count != file.Ranks.Count)
                    throw new InvalidDataException($"The achievement {achievement.Id} needs {file.Ranks.Count} rewards, one for each rank. Use {{}} for a rank that gives nothing.");
                if (achievement.Rewards?.Any(HasMistake) == true)
                    throw new InvalidDataException($"The achievement {achievement.Id} has a reward without a name or a good amount.");
            }

            var list = new AchievementList { Ranks = file.Ranks, All = file.Achievements, Milestones = file.Milestones ?? [] };

            for (var i = 0; i < list.Milestones.Count; i++)
                Check(list, i);

            return list;
        }

        private static bool HasMistake(Reward reward) => reward == null
            || reward.Bank?.Any(b => string.IsNullOrWhiteSpace(b.Key) || b.Value <= 0) == true || reward.Items?.Any(i => i == null || i.Item == 0 || i.Amount is < 1 or > 10_000) == true;

        /// <summary>
        /// The text of the file, with a line for each achievement, reward and milestone, so that changes are easy to see in Git
        /// </summary>
        public static string Write(IEnumerable<string> ranks, IEnumerable<Achievement> achievements, IEnumerable<Milestone> milestones)
        {
            static string Value(object value) => value switch
            {
                Dictionary<string, long> amounts => $"{{{string.Join(", ", amounts.Select(a => $"{Value(a.Key)}: {a.Value}"))}}}",
                IEnumerable<RewardItem> items => $"[{string.Join(", ", items.Select(i => $"{{{Fields(("item", i.Item), ("amount", i.Amount))}}}"))}]",
                IEnumerable<string> names => $"[{string.Join(", ", names.Select(Value))}]",
                IEnumerable<long> numbers => $"[{string.Join(", ", numbers)}]",
                _ => JsonSerializer.Serialize(value, plain),
            };

            static string Fields(params (string Name, object Value)[] fields) => string.Join(", ", fields.Where(f => f.Value is not (null or false or System.Collections.ICollection { Count: 0 })).Select(f => $"{Value(f.Name)}: {Value(f.Value)}"));

            static string Lines(IEnumerable<string> lines) => string.Join(",\n", lines.Select(l => $"    {{{l}}}"));

            static string Rewards(Achievement a) => a.Rewards?.Any(r => r.HasClaim) != true ? ""
                : $", \"rewards\": [\n{string.Join(",\n", a.Rewards.Select(r => $"      {{{Fields(("bank", r.Bank), ("items", r.Items))}}}"))}\n    ]";

            return $"{{\n  \"ranks\": {Value(ranks)},\n  \"achievements\": [\n"
                + Lines(achievements.Select(a => Fields(("id", a.Id), ("name", a.Name), ("counts", a.Counts), ("value", a.Value), ("levels", a.Levels)) + Rewards(a)))
                + "\n  ],\n  \"milestones\": [\n"
                + Lines(milestones.Select(m => Fields(("id", m.Id), ("points", m.Points), ("bank", m.Bank), ("items", m.Items), ("damageResist", m.DamageResist == 0 ? null : m.DamageResist), ("skillCredits", m.SkillCredits == 0 ? null : m.SkillCredits), ("title", m.Title), ("titleName", m.TitleName), ("announce", m.Announce))))
                + "\n  ]\n}\n";
        }

        private static void Check(AchievementList list, int index)
        {
            var milestone = list.Milestones[index];

            if (string.IsNullOrWhiteSpace(milestone?.Id) || milestone.Id.Length > 60)
                throw new InvalidDataException("A milestone has no id, or one that is too long.");
            if (list.Milestones.Take(index).Any(m => m.Id.Equals(milestone.Id, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException($"The milestone {milestone.Id} is in the list twice.");
            if (milestone.Points <= (index == 0 ? 0 : list.Milestones[index - 1].Points))
                throw new InvalidDataException($"The milestone {milestone.Id} must take more points than the one before it.");
            if (milestone.Points > list.Total)
                throw new InvalidDataException($"The milestone {milestone.Id} takes {milestone.Points:N0} points, but all achievements together give only {list.Total:N0}.");
            if (HasMistake(milestone))
                throw new InvalidDataException($"The milestone {milestone.Id} has a reward without a name or a good amount.");
            if (milestone.DamageResist is < 0 or > 100)
                throw new InvalidDataException($"The damage resistance of the milestone {milestone.Id} must be from 0 to 100.");
            if (milestone.SkillCredits is < 0 or > 10)
                throw new InvalidDataException($"The skill credits of the milestone {milestone.Id} must be from 0 to 10.");
            if (milestone.Title != null && (!Enum.TryParse<CharacterTitle>(milestone.Title, out var title) || !Enum.IsDefined(title) || uint.TryParse(milestone.Title, out _)))
                throw new InvalidDataException($"The milestone {milestone.Id} has the title {milestone.Title}, which the game doesn't know.");

            milestone.Number = index + 1;
        }
    }
}
