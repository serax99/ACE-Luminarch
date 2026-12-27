using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: achievements. The list in achievements.json. See Luminarch/ACHIEVEMENTS.md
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

            /// <returns>The highest rank for this amount, 0 if there is none yet</returns>
            public int GetRank(decimal amount) => Levels.Count(level => amount >= level);

            public int GetPoints(int rank) => Value * rank;
        }

        private class File
        {
            public List<string> Ranks { get; set; }
            public List<Achievement> Achievements { get; set; }
        }

        public const string FileName = "achievements.json";

        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, // finds spelling mistakes
        };

        /// <summary>
        /// Their names, from the first to the highest
        /// </summary>
        public IReadOnlyList<string> Ranks { get; private init; }

        public IReadOnlyList<Achievement> All { get; private init; }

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
            }

            return new AchievementList { Ranks = file.Ranks, All = file.Achievements };
        }
    }
}
