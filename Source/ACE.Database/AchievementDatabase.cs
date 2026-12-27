using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;

namespace ACE.Database
{
    /// <summary>
    /// Luminarch: achievements. What each account has earned, and the ranks it has reached.
    /// </summary>
    public static class AchievementDatabase
    {
        public static List<(string Kind, decimal Amount)> GetCounts(uint accountId)
        {
            using var context = new ShardDbContext();

            return context.AchievementCount.AsNoTracking().Where(c => c.AccountId == accountId).ToList().Select(c => (c.Kind, c.Amount)).ToList();
        }

        public static List<(string Achievement, int Rank)> GetRanks(uint accountId)
        {
            using var context = new ShardDbContext();

            return context.AchievementRank.AsNoTracking().Where(r => r.AccountId == accountId).ToList().Select(r => (r.Achievement, r.Rank)).ToList();
        }

        public static void SaveCounts(uint accountId, IReadOnlyCollection<(string Kind, decimal Amount)> counts)
        {
            using var context = new ShardDbContext();

            foreach (var (kind, amount) in counts)
                context.Database.ExecuteSql($"INSERT INTO achievement_count (account_id, kind, amount) VALUES ({accountId}, {kind}, {amount}) ON DUPLICATE KEY UPDATE amount = VALUES(amount)");
        }

        public static void AddRank(uint accountId, string achievement, int rank)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT IGNORE INTO achievement_rank (account_id, achievement, `rank`) VALUES ({accountId}, {achievement}, {rank})");
        }
    }
}
