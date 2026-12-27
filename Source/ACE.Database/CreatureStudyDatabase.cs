using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Auth;
using ACE.Database.Models.Shard;

namespace ACE.Database
{
    /// <summary>
    /// Luminarch: website. Who has assessed which creature, and those that enough players have assessed.
    /// </summary>
    public static class CreatureStudyDatabase
    {
        private class Study
        {
            public string Creature { get; set; }
            public uint Account { get; set; }
        }

        public static List<(string Creature, uint AccountId)> GetStudies()
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<Study>($"SELECT creature AS Creature, account_id AS Account FROM creature_study").AsEnumerable().Select(s => (s.Creature, s.Account)).ToList();
        }

        public static List<string> GetRevealed()
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<string>($"SELECT creature FROM creature_reveal").ToList();
        }

        public static void AddStudy(string creature, uint accountId)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT IGNORE INTO creature_study (creature, account_id) VALUES ({creature}, {accountId})");
        }

        public static void Reveal(string creature)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT IGNORE INTO creature_reveal (creature) VALUES ({creature})");
        }

        /// <summary>
        /// Forgets who has assessed it too
        /// </summary>
        public static void Hide(string creature)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"DELETE FROM creature_reveal WHERE creature = {creature}");
            context.Database.ExecuteSql($"DELETE FROM creature_study WHERE creature = {creature}");
        }

        /// <returns>How many accounts have logged in since then</returns>
        public static int CountAccounts(DateTime since)
        {
            using var context = new AuthDbContext();

            return context.Account.Count(a => a.LastLoginTime >= since);
        }
    }
}
