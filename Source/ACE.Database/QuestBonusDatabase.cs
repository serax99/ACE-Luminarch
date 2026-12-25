using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;

namespace ACE.Database
{
    /// <summary>
    /// Luminarch: quest bonus. The quests each account has received and completed, and those that don't count.
    /// </summary>
    public static class QuestBonusDatabase
    {
        /// <returns>The quests of the account, and if each was completed</returns>
        public static List<(string Quest, bool Completed)> GetQuests(uint accountId)
        {
            using var context = new ShardDbContext();

            return context.QuestBonus.AsNoTracking().Where(q => q.AccountId == accountId).ToList().Select(q => (q.Quest, q.Completed)).ToList();
        }

        /// <summary>
        /// Adds a quest, or marks it as completed. A completed quest stays completed.
        /// </summary>
        public static void Save(uint accountId, string quest, bool completed)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql(
                $"INSERT INTO quest_bonus (account_id, quest, completed) VALUES ({accountId}, {quest}, {completed}) ON DUPLICATE KEY UPDATE completed = completed OR VALUES(completed)");
        }

        public static List<string> GetExcluded()
        {
            using var context = new ShardDbContext();

            return context.QuestBonusExcluded.AsNoTracking().Select(q => q.Quest).ToList();
        }

        public static void AddExcluded(string quest)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT IGNORE INTO quest_bonus_excluded (quest) VALUES ({quest})");
        }

        public static void RemoveExcluded(string quest)
        {
            using var context = new ShardDbContext();

            context.QuestBonusExcluded.Where(q => q.Quest == quest).ExecuteDelete();
        }
    }
}
