using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Common;
using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity;
using ACE.Server.Entity;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: treasure maps. Where they can lead, which creatures have them, and how many each account has dug up. See Luminarch/TREASURE-MAPS.md
    /// </summary>
    public static class TreasureMaps
    {
        public const uint MapClassId = 4_500_460, ChestClassId = 4_500_461;

        public const string FileName = "dig-sites.txt";

        /// <param name="Danger">The usual level of the monsters around, or 0 without any</param>
        /// <param name="PortalLevel">The level a player needs for the portals on the way there</param>
        public record Site(uint Cell, float X, float Y, int Danger, int PortalLevel)
        {
            public Position GetPosition()
            {
                var position = new Position(Cell, X, Y, 0, 0, 0, 0, 1);
                position.PositionZ = position.GetTerrainZ();

                return position;
            }
        }

        private static readonly ILogger log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly object sync = new();
        private static readonly Dictionary<uint, int> digs = new();
        private static DateTime digsDay;

        public static IReadOnlyList<Site> Sites { get; private set; } = [];

        /// <summary>
        /// Called once, when the server starts
        /// </summary>
        public static void Initialize(string contentFolder)
        {
            try
            {
                Sites = Parse(File.ReadLines(Path.Combine(CustomContent.GetFullPath(contentFolder), FileName)));

                lock (sync)
                {
                    digsDay = DateTime.UtcNow.Date;

                    foreach (var (accountId, count) in TreasureMapDatabase.GetDigs(digsDay))
                        digs[accountId] = count;
                }

                log.LogInformation("Treasure maps: {Count} places to dig", Sites.Count);
            }
            catch (Exception ex)
            {
                Sites = [];
                log.LogError(ex, "Treasure maps: the places to dig or today's digs could not be read, so monsters drop no maps");
            }
        }

        /// <summary>
        /// Each line has the cell, x, y, the danger and the portal level. Lines with # are comments
        /// </summary>
        public static List<Site> Parse(IEnumerable<string> lines)
        {
            var sites = new List<Site>();

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
                    continue;

                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 5)
                    throw new FormatException($"This isn't a place to dig: {line}");

                sites.Add(new(uint.Parse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture), float.Parse(parts[1], CultureInfo.InvariantCulture),
                    float.Parse(parts[2], CultureInfo.InvariantCulture), int.Parse(parts[3], CultureInfo.InvariantCulture), int.Parse(parts[4], CultureInfo.InvariantCulture)));
            }

            return sites;
        }

        /// <summary>
        /// The original world has hardly any wild monsters above level 130, so maps of high levels lead to its most dangerous parts
        /// </summary>
        public static bool IsFor(Site site, int level) =>
            site.PortalLevel <= level && site.Danger <= Math.Max(25, level * 1.1) && site.Danger >= Math.Min(level * 0.4, 50);

        /// <returns>A random place for a map of this level, or null if there are none at all</returns>
        public static Site Pick(IReadOnlyList<Site> sites, int level, uint? notThisCell = null)
        {
            var fitting = sites.Where(s => IsFor(s, level) && s.Cell != notThisCell).ToList();

            return fitting.Count > 0 ? fitting[ThreadSafeRandom.Next(0, fitting.Count - 1)] : null;
        }

        /// <summary>
        /// Three or more of the creature guard the treasure, so those with the health of a boss have no maps
        /// </summary>
        public static bool CanGuard(int level, uint maxHealth) => level > 0 && maxHealth <= 200 + level * level / 8;

        public static int GetCoins(int level) => level switch
        {
            < 50 => 1,
            < 100 => 2,
            < 150 => 3,
            < 200 => 4,
            < 250 => 6,
            < 300 => 8,
            _ => Math.Min(40, 10 + (level - 300) / 25),
        };

        /// <param name="players">The one who digs, and fellows nearby</param>
        public static int GetGuards(int players) => Math.Clamp(2 + players, 3, 6);

        /// <summary>
        /// How many more treasures this account can dig up today. The day ends at midnight UTC
        /// </summary>
        public static int GetDigsLeft(uint accountId)
        {
            lock (sync)
            {
                StartNewDay();

                return (int)Math.Max(0, PropertyManager.GetLong("treasure_map_daily").Item - digs.GetValueOrDefault(accountId));
            }
        }

        /// <returns>false if the account has dug up enough today</returns>
        public static bool TryCountDig(uint accountId)
        {
            DateTime day;

            lock (sync)
            {
                if (GetDigsLeft(accountId) == 0)
                    return false;

                digs[accountId] = digs.GetValueOrDefault(accountId) + 1;
                day = digsDay;
            }

            DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => TreasureMapDatabase.AddDig(accountId, day));

            return true;
        }

        private static void StartNewDay()
        {
            if (digsDay == DateTime.UtcNow.Date)
                return;

            digsDay = DateTime.UtcNow.Date;
            digs.Clear();
        }
    }
}
