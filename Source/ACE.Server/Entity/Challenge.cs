using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using ACE.Database;
using ACE.Entity;

namespace ACE.Server.Entity
{
    public enum ChallengeType
    {
        /// <summary>
        /// Deal as much damage as possible in a fixed time
        /// </summary>
        Damage,

        /// <summary>
        /// Survive attackers that can't be killed and get stronger
        /// </summary>
        Defense,

        /// <summary>
        /// Kill wave after wave of monsters
        /// </summary>
        Wave,

        /// <summary>
        /// Reach the goal, or kill the boss, as fast as possible
        /// </summary>
        Speed,
    }

    public record ChallengeSpawn(int Wave, uint WeenieClassId, int Count, Position Position);

    /// <summary>
    /// Luminarch: Proving Grounds. What an admin has set up. See Luminarch/PROVING-GROUNDS.md
    /// </summary>
    public record Challenge(string Name, ChallengeType Type, string Title, bool Enabled, int Season, Position Entrance, int Seconds, double Growth, int MinLevel, uint? PortalGuid, Position PortalExit)
    {
        public List<ChallengeSpawn> Spawns { get; init; } = [];

        public int Waves => Spawns.Select(s => s.Wave).DefaultIfEmpty(0).Max();

        /// <returns>What is missing before players can start it, or null</returns>
        public string GetProblem()
        {
            if (Spawns.Count == 0)
                return "nothing appears in it yet";

            var missing = Enumerable.Range(1, Waves).Where(w => Spawns.All(s => s.Wave != w)).ToList();

            return missing.Count == 0 ? null : $"nothing appears in wave {string.Join(", ", missing)}";
        }

        /// <returns>Whether a is better than b</returns>
        public static bool IsBetter(ChallengeType type, long score, long time, long otherScore, long otherTime)
        {
            if (score != otherScore)
                return type == ChallengeType.Speed ? score < otherScore : score > otherScore;

            return time < otherTime;
        }

        public static IEnumerable<ChallengeScoreRow> Rank(ChallengeType type, IEnumerable<ChallengeScoreRow> scores)
        {
            return scores.OrderBy(s => type == ChallengeType.Speed ? s.Score : -s.Score).ThenBy(s => s.Time).ThenBy(s => s.ReachedAt);
        }

        public static string FormatTime(long hundredths) => $"{hundredths / 6000}:{hundredths / 100 % 60:D2}.{hundredths % 100:D2}";

        public static string Format(ChallengeType type, long score) => type switch
        {
            ChallengeType.Damage => $"{score:N0} damage",
            ChallengeType.Wave when score % 100 == 0 => $"{score / 100:N0} waves",
            ChallengeType.Wave => $"{score / 100:N0} waves and {score % 100}% of the next",
            _ => FormatTime(score),
        };

        public static string ToText(Position p)
        {
            return p == null ? null : FormattableString.Invariant($"{p.Cell:X8} {p.PositionX:R} {p.PositionY:R} {p.PositionZ:R} {p.RotationW:R} {p.RotationX:R} {p.RotationY:R} {p.RotationZ:R} {p.VariationOrNormal}");
        }

        public static Position ToPosition(string text)
        {
            if (text == null)
                return null;

            var parts = text.Split(' ');
            var f = parts.Skip(1).Take(7).Select(p => float.Parse(p, CultureInfo.InvariantCulture)).ToArray();

            return new Position(uint.Parse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture), f[0], f[1], f[2], f[4], f[5], f[6], f[3]) { Variation = int.Parse(parts[8], CultureInfo.InvariantCulture) };
        }

        public ChallengeRow ToRow()
        {
            return new ChallengeRow
            {
                Name = Name, Type = Type.ToString().ToLowerInvariant(), Title = Title, Enabled = Enabled, Season = Season, Entrance = ToText(Entrance), Seconds = Seconds, Growth = Growth,
                MinLevel = MinLevel, PortalGuid = PortalGuid, PortalExit = ToText(PortalExit),
            };
        }

        public static Challenge FromRow(ChallengeRow r, IEnumerable<ChallengeSpawnRow> spawns)
        {
            return new Challenge(r.Name, Enum.Parse<ChallengeType>(r.Type, true), r.Title, r.Enabled, r.Season, ToPosition(r.Entrance), r.Seconds, r.Growth, r.MinLevel, r.PortalGuid, ToPosition(r.PortalExit))
            {
                Spawns = spawns.Select(s => new ChallengeSpawn(s.Wave, s.WeenieClassId, s.Count, ToPosition(s.Position))).ToList(),
            };
        }
    }
}
