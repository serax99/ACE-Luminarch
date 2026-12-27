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

        public static List<(string Achievement, int Rank, bool Claimed)> GetRanks(uint accountId)
        {
            using var context = new ShardDbContext();

            return context.AchievementRank.AsNoTracking().Where(r => r.AccountId == accountId).ToList().Select(r => (r.Achievement, r.Rank, r.Claimed.HasValue)).ToList();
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

        public static List<(string Milestone, bool Claimed)> GetMilestones(uint accountId)
        {
            using var context = new ShardDbContext();

            return context.Milestone.AsNoTracking().Where(m => m.AccountId == accountId).ToList().Select(m => (m.Id, m.Claimed.HasValue)).ToList();
        }

        public static void AddMilestone(uint accountId, string milestone)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT IGNORE INTO milestone (account_id, milestone) VALUES ({accountId}, {milestone})");
        }

        public static List<PortalMilestone> GetPortals()
        {
            using var context = new ShardDbContext();

            return context.PortalMilestone.AsNoTracking().ToList();
        }

        /// <summary>
        /// Saves the milestone that a portal of the normal world asks for. null removes it.
        /// </summary>
        public static void SetPortal(uint guid, uint weenieClassId, string milestone)
        {
            using var context = new ShardDbContext();

            if (milestone == null)
                context.Database.ExecuteSql($"DELETE FROM portal_milestone WHERE guid = {guid}");
            else
                context.Database.ExecuteSql($"REPLACE INTO portal_milestone (guid, weenie_class_id, milestone) VALUES ({guid}, {weenieClassId}, {milestone})");
        }

        /// <summary>
        /// Notes that the rewards of a milestone, or of a rank of an achievement, were paid, and saves the items among them. This belongs in the transaction that pays the money.
        /// </summary>
        /// <param name="rank">null for a milestone</param>
        public static void SaveClaim(ShardDbContext context, uint accountId, string id, int? rank, IReadOnlyCollection<Biota> items)
        {
            if (rank != null)
                context.Database.ExecuteSql($"INSERT INTO achievement_rank (account_id, achievement, `rank`, claimed) VALUES ({accountId}, {id}, {rank}, UTC_TIMESTAMP()) ON DUPLICATE KEY UPDATE claimed = UTC_TIMESTAMP()");
            else
                context.Database.ExecuteSql($"INSERT INTO milestone (account_id, milestone, claimed) VALUES ({accountId}, {id}, UTC_TIMESTAMP()) ON DUPLICATE KEY UPDATE claimed = UTC_TIMESTAMP()");

            foreach (var item in items)
                ShardDatabase.SetBiotaPopulatedCollections(item);

            context.Biota.AddRange(items);
            context.SaveChanges();
        }
    }
}
