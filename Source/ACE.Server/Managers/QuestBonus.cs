using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Database.Models.Shard;
using ACE.Entity.Enum;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: quest bonus. See Luminarch/QUEST-BONUS.md<para />
    /// A quest gives its account one point when a character first receives it, and one more when a character first completes it.
    /// The points add to the experience and luminance that all characters of the account earn.
    /// </summary>
    public static class QuestBonus
    {
        private static readonly ILogger log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The quests of each account that was used since the server started, and if each was completed.
        /// These stay in memory, so that what is still waiting to be saved is never read back too early.
        /// </summary>
        private static readonly ConcurrentDictionary<uint, Dictionary<string, bool>> accounts = new();

        private static readonly object excludedLock = new();
        private static volatile string[] excluded;

        /// <summary>
        /// Called whenever a player receives or completes a quest, however often they did so before
        /// </summary>
        public static void Record(Player player, CharacterPropertiesQuestRegistry quest)
        {
            var accountId = player.Character.AccountId;
            var name = quest.QuestName;
            var completed = quest.NumTimesCompleted != 0;
            var quests = GetQuests(accountId);

            if (quests != null)
            {
                lock (quests)
                {
                    if (quests.TryGetValue(name, out var wasCompleted) && (wasCompleted || !completed))
                        return;

                    quests[name] = completed;
                }
            }

            // This method of ACE runs any action on the thread that saves to the shard, which finishes its work before the server stops
            DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => QuestBonusDatabase.Save(accountId, name, completed));

            var before = player.QuestBonusPoints;
            Refresh(player);
            var gained = player.QuestBonusPoints - before;

            if (gained > 0 && PropertyManager.GetBool("quest_bonus_enabled").Item)
            {
                player.Session?.Network.EnqueueSend(new GameMessageSystemChat(
                    $"Quest bonus +{gained} for {name}. Your account now has {player.QuestBonusPoints:N0}, for {Percent(player.GetQuestBonusModifier())} more experience and luminance.",
                    ChatMessageType.Advancement));
            }
        }

        /// <summary>
        /// Counts the points of the player's account again
        /// </summary>
        public static void Refresh(Player player)
        {
            var quests = GetQuests(player.Character.AccountId);

            if (quests == null)
                return;

            lock (quests)
                player.QuestBonusPoints = CountPoints(quests, excluded);
        }

        public static long CountPoints(IReadOnlyDictionary<string, bool> quests, IReadOnlyCollection<string> excluded)
        {
            return quests.Where(q => !IsExcluded(q.Key, excluded)).Sum(q => q.Value ? 2L : 1L);
        }

        /// <param name="perPoint">What each point adds: 0.005 is half a percent</param>
        /// <param name="max">The most that all points add: 1 is 100%. 0 is no limit</param>
        /// <returns>What to multiply the experience by, never less than 1</returns>
        public static double GetModifier(long points, double perPoint, double max)
        {
            var bonus = Math.Max(0, points * perPoint);

            return 1 + (max > 0 ? Math.Min(bonus, max) : bonus);
        }

        public static string Percent(double modifier) => $"{(modifier - 1) * 100:#,##0.#}%";

        /// <returns>A copy of the quests that count for the player's account, by name, and if each was completed. null if they can't be read</returns>
        public static List<(string Quest, bool Completed)> GetCounted(Player player)
        {
            var quests = GetQuests(player.Character.AccountId);

            if (quests == null)
                return null;

            lock (quests)
                return quests.Where(q => !IsExcluded(q.Key, excluded)).OrderBy(q => q.Key, StringComparer.OrdinalIgnoreCase).Select(q => (q.Key, q.Value)).ToList();
        }

        /// <summary>
        /// The quests that give no bonus. A name that ends with * stands for all quests that start with it.
        /// </summary>
        public static IReadOnlyList<string> GetExcluded()
        {
            lock (excludedLock)
                return excluded ??= Sort(QuestBonusDatabase.GetExcluded());
        }

        public static bool IsExcluded(string quest, IReadOnlyCollection<string> excluded)
        {
            return excluded.Any(e => e.EndsWith('*')
                ? quest.AsSpan().StartsWith(e.AsSpan(0, e.Length - 1), StringComparison.OrdinalIgnoreCase)
                : quest.Equals(e, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Quests that are excluded are still recorded, so including them again gives everybody their points back
        /// </summary>
        /// <returns>false if this was so already</returns>
        public static bool SetExcluded(string quest, bool exclude)
        {
            lock (excludedLock)
            {
                var names = GetExcluded();

                if (names.Contains(quest, StringComparer.OrdinalIgnoreCase) == exclude)
                    return false;

                if (exclude)
                    QuestBonusDatabase.AddExcluded(quest);
                else
                    QuestBonusDatabase.RemoveExcluded(quest);

                excluded = Sort(exclude ? names.Append(quest) : names.Where(n => !n.Equals(quest, StringComparison.OrdinalIgnoreCase)));
            }

            foreach (var player in PlayerManager.GetAllOnline())
                Refresh(player);

            return true;
        }

        private static string[] Sort(IEnumerable<string> names) => names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray();

        /// <returns>null if the database can't be read. The next call tries again</returns>
        private static Dictionary<string, bool> GetQuests(uint accountId)
        {
            if (accounts.TryGetValue(accountId, out var quests))
                return quests;

            try
            {
                GetExcluded();

                quests = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

                foreach (var (quest, completed) in QuestBonusDatabase.GetQuests(accountId))
                    quests[quest] = completed;

                return accounts.GetOrAdd(accountId, quests);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Could not read the quest bonus of account {AccountId}", accountId);
                return null;
            }
        }
    }
}
