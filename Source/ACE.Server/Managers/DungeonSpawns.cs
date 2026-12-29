using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: dungeon spawns. Monsters in dungeons come back sooner, and there are more of them in the dungeons of a list. See Luminarch/DUNGEON-SPAWNS.md
    /// </summary>
    public static class DungeonSpawns
    {
        public const string DefaultDungeons = "002B:2,0064:2,00C8:2";

        public const int MostTimes = 5;

        /// <summary>
        /// How far from the spot of the first monster the others appear at most, in meters along each axis
        /// </summary>
        public const float Radius = 3;

        private static Tuple<string, Dictionary<ushort, int>> known;

        /// <summary>
        /// By how much the time until something comes back is divided
        /// </summary>
        /// <param name="wcid">What comes back, or null for the time between two looks at the whole generator</param>
        public static double GetSpeed(WorldObject generator, uint? wcid = null)
        {
            var speed = GetSpeed(PropertyManager.GetDouble("dungeon_respawn_speed", 1).Item);

            if (speed == 1 || !IsInDungeon(generator))
                return 1;

            return (wcid is uint only ? IsMonster(only) : generator.GeneratorProfiles.Any(p => IsMonster(p))) ? speed : 1;
        }

        public static double GetSpeed(double setting) => double.IsFinite(setting) && setting > 0 ? Math.Clamp(setting, 0.1, 20) : 1;

        /// <summary>
        /// Called once for each generator, before it makes anything
        /// </summary>
        public static void AddMonsters(WorldObject generator)
        {
            if (!IsInDungeon(generator) || !GetDungeons().TryGetValue(generator.Location.LandblockId.Landblock, out var times))
                return;

            var profiles = generator.GeneratorProfiles;

            // an admin can start a generator again
            if (profiles.Any(p => p.IsExtra || p.Times > 1))
                return;

            var monsters = profiles.Where(p => !p.IsPlaceholder && IsCreature(p)).ToList();
            var hasRandom = false;

            foreach (var profile in monsters)
            {
                var isRandom = profile.Biota.Probability != -1;
                var isScattered = profile.RegenLocationType == RegenLocationType.Scatter;

                // whoever is there only once is likely a boss
                var isSingle = monsters.Count(p => p.WeenieClassId == profile.WeenieClassId) == 1 && profile.MaxCreate == 1;

                if (isSingle || profile.MaxCreate == 0)
                    continue;

                if (isScattered)
                {
                    if (!isRandom)
                    {
                        generator.InitCreate += profile.InitCreate > 0 ? profile.InitCreate * (times - 1) : 0;
                        generator.MaxCreate += profile.MaxCreate > 0 ? profile.MaxCreate * (times - 1) : 0;
                    }

                    profile.Times = times;
                    hasRandom |= isRandom;
                }
                else if (profile.RegenLocationType == RegenLocationType.Specific && !isRandom && profile.MaxCreate > 0)
                {
                    for (var i = 1; i < times; i++)
                    {
                        profiles.Add(new GeneratorProfile(generator, profile.Biota, profile.Id) { IsExtra = true });

                        generator.InitCreate += Math.Max(profile.InitCreate, 0);
                        generator.MaxCreate += profile.MaxCreate;
                    }
                }
            }

            // each roll picks one of the profiles, so the generator itself has to make more
            if (hasRandom && generator.MaxCreate > 1)
            {
                generator.InitCreate *= times;
                generator.MaxCreate *= times;
            }
        }

        private static bool IsInDungeon(WorldObject generator)
        {
            // creatures that call others, and chests, aren't what fills a dungeon
            return generator is not (Creature or Container) && generator.IsGenerator && generator.Location != null && generator.CurrentLandblock?.IsDungeon == true;
        }

        private static bool IsMonster(GeneratorProfile profile) => !profile.IsPlaceholder && !profile.RegenLocationType.HasFlag(RegenLocationType.Treasure) && IsMonster(profile.WeenieClassId);

        private static bool IsCreature(GeneratorProfile profile) => !profile.RegenLocationType.HasFlag(RegenLocationType.Treasure) && IsCreature(DatabaseManager.World.GetCachedWeenie(profile.WeenieClassId));

        /// <summary>
        /// A monster, or a generator that makes some
        /// </summary>
        private static bool IsMonster(uint wcid)
        {
            var weenie = DatabaseManager.World.GetCachedWeenie(wcid);

            return IsCreature(weenie) || weenie?.WeenieType == WeenieType.Generic && weenie.PropertiesGenerator?.Any(g =>
                !((RegenLocationType)g.WhereCreate).HasFlag(RegenLocationType.Treasure) && IsCreature(DatabaseManager.World.GetCachedWeenie(g.WeenieClassId))) == true;
        }

        public static bool IsCreature(Weenie weenie) => weenie?.WeenieType == WeenieType.Creature && weenie.GetProperty(PropertyBool.Attackable) != false;

        private static Dictionary<ushort, int> GetDungeons()
        {
            var text = PropertyManager.GetString("dungeon_extra_monsters").Item;
            var current = known;

            if (current == null || current.Item1 != text)
                known = current = Tuple.Create(text, Parse(text));

            return current.Item2;
        }

        /// <summary>
        /// Reads landblocks and how many times the monsters, such as 002B:2,01AC:3. What isn't one is left out
        /// </summary>
        public static Dictionary<ushort, int> Parse(string text)
        {
            var dungeons = new Dictionary<ushort, int>();

            foreach (var part in (text ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var halves = part.Split(':');
                var id = halves[0].StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? halves[0][2..] : halves[0];

                if (halves.Length == 2 && id.Length == 4 && ushort.TryParse(id, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var landblock)
                    && int.TryParse(halves[1], NumberStyles.None, CultureInfo.InvariantCulture, out var times) && times > 1)
                    dungeons[landblock] = Math.Min(times, MostTimes);
            }

            return dungeons;
        }
    }
}
