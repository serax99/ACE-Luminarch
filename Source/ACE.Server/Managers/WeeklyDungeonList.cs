using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

using ACE.Entity;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: dungeons of the week. What is in weekly-dungeons.json, and the rules that need no world. See Luminarch/WEEKLY-DUNGEONS.md
    /// </summary>
    public class WeeklyDungeonList
    {
        public const string FileName = "weekly-dungeons.json";

        public const int Tiers = 10;

        public enum Level { Low, Middle, High }

        public class Dungeon
        {
            public Level Level { get; set; }
            public string Name { get; set; }

            /// <summary>
            /// Outdoors. The height is that of the ground
            /// </summary>
            public Position Portal { get; set; }

            /// <summary>
            /// Where players and their corpses come out. Outdoors too
            /// </summary>
            public Position Exit { get; set; }

            public Position Entrance { get; set; }
            public Position Boss { get; set; }

            /// <summary>
            /// The boss for the strongest player in the copy, by the level it starts at. In a high dungeon, by tier
            /// </summary>
            public SortedDictionary<int, uint> Bosses { get; set; }

            /// <summary>
            /// In a high dungeon only the places, as the tier decides what stands there
            /// </summary>
            public List<Monster> Monsters { get; set; }

            /// <param name="strength">The highest level of the players, or the tier</param>
            public uint GetBoss(int strength) => Bosses.Where(b => b.Key <= strength).Select(b => b.Value).DefaultIfEmpty(Bosses.Values.First()).Last();
        }

        /// <param name="WeenieClassId">0 in a high dungeon</param>
        public record Monster(uint WeenieClassId, Position Place);

        public class Week
        {
            /// <summary>
            /// The class id of Maelis's letter
            /// </summary>
            public uint Letter { get; set; }
            public List<Dungeon> Dungeons { get; set; }
        }

        /// <summary>
        /// The creatures of each tier
        /// </summary>
        public Dictionary<int, List<uint>> Creatures { get; private set; }

        public List<Week> Weeks { get; private set; }

        private class Json
        {
            public string About { get; set; }
            public Dictionary<int, List<uint>> Tiers { get; set; }
            public List<Week> Weeks { get; set; }
        }

        private class PositionConverter : JsonConverter<Position>
        {
            public override Position Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) => ParsePlace(reader.GetString());
            public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) => throw new NotSupportedException();
        }

        private class MonsterConverter : JsonConverter<Monster>
        {
            public override Monster Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
            {
                var text = reader.GetString();

                if (text.StartsWith("0x", StringComparison.Ordinal))
                    return new Monster(0, ParsePlace(text));

                var space = text.IndexOf(' ');

                return space > 0 && uint.TryParse(text[..space], out var weenie) ? new Monster(weenie, ParsePlace(text[(space + 1)..])) : throw new JsonException($"\"{text}\" is not a monster");
            }

            public override void Write(Utf8JsonWriter writer, Monster value, JsonSerializerOptions options) => throw new NotSupportedException();
        }

        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            Converters = { new PositionConverter(), new MonsterConverter(), new JsonStringEnumConverter() },
        };

        /// <param name="text">The cell, x y z and the rotation w x y z</param>
        public static Position ParsePlace(string text)
        {
            var parts = text.Split(' ');

            if (parts.Length != 8 || !parts[0].StartsWith("0x", StringComparison.Ordinal) || !uint.TryParse(parts[0].AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var cell))
                throw new JsonException($"\"{text}\" is not a place");

            var n = new float[7];

            for (var i = 0; i < n.Length; i++)
            {
                if (!float.TryParse(parts[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out n[i]))
                    throw new JsonException($"\"{text}\" is not a place");
            }

            return new Position(cell, n[0], n[1], n[2], n[4], n[5], n[6], n[3]);
        }

        /// <exception cref="InvalidDataException">Something in it is wrong</exception>
        public static WeeklyDungeonList Parse(string json)
        {
            Json data;

            try
            {
                data = JsonSerializer.Deserialize<Json>(json, options);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"{FileName}: {ex.Message}", ex);
            }

            if (data?.Weeks is not { Count: > 0 } || data.Tiers == null || Enumerable.Range(1, Tiers).Any(t => !data.Tiers.TryGetValue(t, out var creatures) || creatures.Count == 0))
                throw new InvalidDataException($"{FileName} needs at least one week, and creatures for the tiers 1 to {Tiers}");

            foreach (var dungeon in data.Weeks.SelectMany(w => w.Dungeons ?? throw new InvalidDataException($"{FileName}: a week has no dungeons")))
            {
                if (dungeon.Name == null || dungeon.Portal == null || dungeon.Exit == null || dungeon.Entrance == null || dungeon.Boss == null || dungeon.Bosses is not { Count: > 0 } || dungeon.Monsters is not { Count: > 0 })
                    throw new InvalidDataException($"{FileName}: something is missing for {dungeon.Name ?? "a dungeon"}");
                if (dungeon.Portal.Indoors || dungeon.Exit.Indoors)
                    throw new InvalidDataException($"{FileName}: the portal of {dungeon.Name} isn't outdoors");
                if (dungeon.Monsters.Any(m => m.WeenieClassId == 0 != (dungeon.Level == Level.High)))
                    throw new InvalidDataException($"{FileName}: the monsters of {dungeon.Name} don't fit its level");
                if (dungeon.Level == Level.High && Enumerable.Range(1, Tiers).Any(t => !dungeon.Bosses.ContainsKey(t)))
                    throw new InvalidDataException($"{FileName}: {dungeon.Name} needs a boss for each tier");
            }

            return new WeeklyDungeonList { Creatures = data.Tiers, Weeks = data.Weeks };
        }

        private static readonly DateTime firstMonday = new(2026, 12, 28, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// The Monday on which this week began, at midnight UTC
        /// </summary>
        public static DateTime GetMonday(DateTime now) => now.Date.AddDays(-(((int)now.DayOfWeek + 6) % 7));

        /// <summary>
        /// The weeks of the list follow each other, and start over after the last one
        /// </summary>
        public Week GetWeek(DateTime now)
        {
            var number = (int)((GetMonday(now) - firstMonday).TotalDays / 7) % Weeks.Count;

            return Weeks[number < 0 ? number + Weeks.Count : number];
        }

        /// <summary>
        /// The level a player needs, if the tier doesn't ask for something else
        /// </summary>
        public static int GetLowestLevel(Level level, int tier) => level switch
        {
            Level.Low => 15,
            Level.Middle => 80,
            _ => tier == 1 ? 275 : 0,
        };

        /// <summary>
        /// Above this level, the experience doesn't grow any more
        /// </summary>
        public static int GetHighestLevel(Level level) => level == Level.Low ? 79 : 274;

        private static readonly double[] experience = [75, 95, 117.5, 147.5, 182.5, 230, 275, 350, 450, 550], luminance = [0.875, 2, 6.25, 7.5, 13.75, 25, 30, 42.5, 55, 70];
        private static readonly int[] radiance = [125, 250, 375, 500, 750, 1250, 1875, 2500, 3750, 6250];

        /// <summary>
        /// Four times what the tusk or pincer of the tier is worth
        /// </summary>
        public static (long Experience, long Luminance, long Radiance) GetReward(int tier) => ((long)(experience[tier - 1] * 4_000_000), (long)(luminance[tier - 1] * 4_000_000), radiance[tier - 1] * 4L);

        /// <summary>
        /// How many monsters must fall before the boss appears
        /// </summary>
        public static int GetNeeded(int monsters) => (monsters + 1) / 2;

        /// <summary>
        /// Each further player makes the boss this much tougher
        /// </summary>
        public static double GetBossHealth(int players) => 1 + 0.6 * (Math.Max(1, players) - 1);

        /// <summary>
        /// Where the boss can appear: its own place, and then those of the monsters, the nearest first
        /// </summary>
        public static IEnumerable<Position> GetBossPlaces(Dungeon dungeon) => dungeon.Monsters.Select(m => m.Place).OrderBy(p => p.DistanceTo(dungeon.Boss)).Prepend(dungeon.Boss);

        /// <summary>
        /// As much as this many of the monsters would have. All who are paid share one corpse
        /// </summary>
        public static int GetLootRolls(int paid) => paid <= 0 ? 0 : Math.Min(20, 5 + 3 * (paid - 1));

        public const uint PortalClassId = 4_500_462, StoneClassId = 4_500_465, MaelisClassId = 4_500_470, TrophyClassId = 4_500_471;

        /// <summary>
        /// The trophy of a low dungeon, a middle one, and the ten tiers
        /// </summary>
        public static uint GetTrophy(Level level, int tier) => TrophyClassId + (uint)(level == Level.High ? 1 + tier : (int)level);

        /// <summary>
        /// A portal, or one of the stones around it
        /// </summary>
        public static bool IsPartOfPortal(uint weenieClassId) => weenieClassId is >= PortalClassId and <= StoneClassId + 1;

        public static bool IsTrophy(uint weenieClassId) => weenieClassId is >= TrophyClassId and <= TrophyClassId + 1 + Tiers;
    }
}
