using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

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
    /// An account gets points for each step of a quest that one of its characters does for the first time. <see cref="QuestPoints"/> is the list of them.
    /// Without a list, each quest flag gives one point when a character first receives it, and one more when a character first completes it.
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
        /// The quests, their steps and what those are worth. null if there is no list
        /// </summary>
        public static QuestPoints List { get; private set; }

        private static string listFile;

        /// <summary>
        /// Changes the list for the website
        /// </summary>
        public static QuestPointsEditor Editor { get; private set; }

        /// <summary>
        /// Flags that players received since the server started and that aren't on the list
        /// </summary>
        private static readonly ConcurrentDictionary<string, byte> unlisted = new(StringComparer.OrdinalIgnoreCase);

        public static IEnumerable<string> Unlisted => unlisted.Keys.Order(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Called once, when the server starts
        /// </summary>
        public static void Initialize(string contentFolder)
        {
            listFile = Path.Combine(CustomContent.GetFullPath(contentFolder), QuestPoints.FileName);
            Editor = new(listFile, LoadList);

            if (LoadList() is { } error)
            {
                log.LogError("Quest bonus: nobody has a bonus until the list is corrected and loaded with /questbonus reload. {Error}", error);
                List = QuestPoints.Parse("""{ "points": {}, "quests": [] }""");
            }
            else if (List == null)
                log.LogWarning("Quest bonus: there is no {File}, so each quest flag gives up to 2 points.", listFile);
            else
            {
                log.LogInformation("Quest bonus: {Quests:N0} quests with {Steps:N0} steps, worth {Points:N0} points.", List.Quests.Count(q => q.Name != ""), List.Steps.Count, List.Total);
                Task.Run(LogProblems);
            }
        }

        private static void LogProblems()
        {
            try
            {
                foreach (var problem in QuestTurnIn.Check(List))
                    log.LogWarning("Quest bonus: {Problem}", problem);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Quest bonus: the list could not be compared with the world");
            }
        }

        /// <summary>
        /// Reads the list again. If something in it is wrong, the one that was loaded before stays.
        /// </summary>
        /// <returns>What is wrong with it, or null</returns>
        public static string LoadList()
        {
            try
            {
                List = File.Exists(listFile) ? QuestPoints.Parse(File.ReadAllText(listFile)) : null;
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                return ex.Message;
            }

            foreach (var player in PlayerManager.GetAllOnline())
            {
                Refresh(player);
                Achievements.Check(player);
            }

            return null;
        }

        /// <summary>
        /// Called whenever a player receives or completes a quest, however often they did so before
        /// </summary>
        public static void Record(Player player, CharacterPropertiesQuestRegistry quest)
        {
            if (List != null && List.Find(quest.QuestName) == null && unlisted.TryAdd(quest.QuestName, 0))
                log.LogInformation("Quest bonus: {Quest} isn't on the list, so it gives no points.", quest.QuestName);

            Record(player, quest.QuestName, quest.NumTimesCompleted != 0);
        }

        /// <summary>
        /// Called when a player does a step that ACE has no flag for
        /// </summary>
        public static void Record(Player player, QuestPoints.Step step) => Record(player, step.Id, true);

        /// <summary>
        /// If an item is where the world has put it, and not in the hands or on the corpse of a player, nor dropped by one
        /// </summary>
        public static bool IsFromItsPlace(WorldObject item, Container owner)
        {
            return owner is Corpse ? !(owner.Level > 0) : item.GeneratorId != null;
        }

        /// <summary>
        /// Called when a player has picked up an item from its place
        /// </summary>
        public static void PickedUp(Player player, WorldObject item)
        {
            if (List?.FindPickup(item.WeenieClassId) is { } step)
                Record(player, step);

            Achievements.PickedUp(player, item, item.StackSize ?? 1);

            // ACE leaves this on items from the fixed contents of a chest. With it, the item would count again for whomever it is dropped for.
            item.GeneratorId = null;
        }

        private static void Record(Player player, string name, bool completed)
        {
            var accountId = player.Character.AccountId;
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
                    $"Quest bonus +{gained} for {Describe(player, name)}. Your account now has {player.QuestBonusPoints:N0}, for {Percent(player.GetQuestBonusModifier())} more experience and luminance.",
                    ChatMessageType.Advancement));
            }

            Achievements.Check(player, Achievements.QuestPoints);
            Achievements.Check(player, Achievements.Quests);
        }

        /// <summary>
        /// Counts the points of the player's account again
        /// </summary>
        public static void Refresh(Player player)
        {
            if (GetPoints(player.Character.AccountId) is { } points)
                player.QuestBonusPoints = points;
        }

        /// <returns>The points of an account, also if nobody of it is in the game. null if they can't be read</returns>
        public static long? GetPoints(uint accountId)
        {
            var quests = GetQuests(accountId);

            if (quests == null)
                return null;

            lock (quests)
                return List?.Count(quests.ContainsKey, q => IsExcluded(q, excluded)) ?? CountPoints(quests, excluded);
        }

        /// <summary>
        /// The step as players read it, with how far the account is with the quest
        /// </summary>
        private static string Describe(Player player, string name)
        {
            if (List?.Find(name) is not { } step)
                return name;

            return step.Quest.Name != "" && GetProgress(player, step.Quest) is { } progress
                ? $"{step.Title} ({step.Quest.Name}: {progress.Points} of {step.Quest.Worth}{(progress.Finished ? ", finished" : "")})"
                : step.Title;
        }

        /// <returns>What the player's account has of a quest. null if it can't be read</returns>
        public static (int Points, bool Finished, HashSet<QuestPoints.Step> Done)? GetProgress(Player player, QuestPoints.Quest quest)
        {
            var quests = GetQuests(player.Character.AccountId);

            if (quests == null)
                return null;

            lock (quests)
                return (quest.Count(quests.ContainsKey, q => IsExcluded(q, excluded)), quest.IsFinished(quests.ContainsKey), quest.Steps.Where(s => quests.ContainsKey(s.Id)).ToHashSet());
        }

        /// <returns>The quests that the account has finished. Those that give no points don't count, and neither do groups of steps that aren't a quest</returns>
        public static int CountFinished(uint accountId)
        {
            if (List is not { } list || GetQuests(accountId) is not { } quests)
                return 0;

            lock (quests)
                return list.CountFinished(quests.ContainsKey, q => IsExcluded(q, excluded));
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

        /// <returns>A copy of the names of all quests and steps that the account has, whether they count or not. null if they can't be read</returns>
        public static HashSet<string> GetRecorded(uint accountId)
        {
            var quests = GetQuests(accountId);

            if (quests == null)
                return null;

            lock (quests)
                return new HashSet<string>(quests.Keys, StringComparer.OrdinalIgnoreCase);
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
