using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;

namespace ACE.Database
{
    /// <summary>
    /// Luminarch: dungeons of the week. Which accounts were paid in which week
    /// </summary>
    public static class WeeklyDungeonDatabase
    {
        private class Row
        {
            public uint Account { get; set; }
        }

        /// <param name="week">The Monday it began on</param>
        public static List<uint> GetWinners(DateTime week)
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<Row>($"SELECT account_id AS Account FROM weekly_dungeon_win WHERE week = {week}").AsEnumerable().Select(r => r.Account).ToList();
        }

        public static void AddWin(uint accountId, DateTime week, uint characterId, string dungeon, int tier)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT IGNORE INTO weekly_dungeon_win (account_id, week, character_id, dungeon, tier, won_at) VALUES ({accountId}, {week}, {characterId}, {dungeon}, {tier}, {DateTime.UtcNow})");
        }
    }
}
