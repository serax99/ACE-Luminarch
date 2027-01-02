using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;

namespace ACE.Database
{
    /// <summary>
    /// Luminarch: treasure maps. How many treasures each account has dug up on a day
    /// </summary>
    public static class TreasureMapDatabase
    {
        private class Row
        {
            public uint Account { get; set; }
            public int Digs { get; set; }
        }

        public static List<(uint AccountId, int Digs)> GetDigs(DateTime day)
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<Row>($"SELECT account_id AS Account, digs AS Digs FROM treasure_dig WHERE day = {day}").AsEnumerable().Select(r => (r.Account, r.Digs)).ToList();
        }

        public static void AddDig(uint accountId, DateTime day)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT INTO treasure_dig (account_id, day, digs) VALUES ({accountId}, {day}, 1) ON DUPLICATE KEY UPDATE digs = digs + 1");
        }
    }
}
