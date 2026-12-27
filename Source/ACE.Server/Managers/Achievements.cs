using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: achievements. See Luminarch/ACHIEVEMENTS.md<para />
    /// Counts what all characters of an account earn. <see cref="AchievementList"/> says how much each rank takes, and how many points it gives.
    /// </summary>
    public static class Achievements
    {
        public const string Quests = "quests";
        public const string QuestPoints = "quest-points";
        public const string Experience = "experience";
        public const string Luminance = "luminance";
        public const string Pyreals = "pyreals";
        public const string Kills = "kills";

        /// <summary>
        /// All that an achievement can count. The first two come from the quest bonus, the others are saved
        /// </summary>
        public static readonly IReadOnlyList<string> Kinds = [Quests, QuestPoints, Experience, Luminance, Pyreals, Kills];

        /// <summary>
        /// Far more than anybody can earn, and what the database can hold
        /// </summary>
        public const decimal Most = 9_999_999_999_999_999_999_999_999_999m;

        private class Account
        {
            public readonly Dictionary<string, decimal> Counts = new();
            public readonly HashSet<(string Achievement, int Rank)> Ranks = new();
            public readonly HashSet<string> Unsaved = new();
            public DateTime Saved = DateTime.UtcNow;
        }

        /// <param name="Rank">The highest one that was reached, 0 if none was</param>
        /// <param name="Points">For all ranks that were reached</param>
        public record Progress(AchievementList.Achievement Achievement, decimal Amount, int Rank, int Points);

        private static readonly ILogger log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly TimeSpan saveInterval = TimeSpan.FromMinutes(1);

        /// <summary>
        /// Every account that was used since the server started. They stay in memory, so that what is still waiting to be saved is never read back too early.
        /// </summary>
        private static readonly ConcurrentDictionary<uint, Account> accounts = new();

        private static string listFile;

        /// <summary>
        /// null if there is no list, or a mistake in it
        /// </summary>
        public static AchievementList List { get; private set; }

        public static bool IsEnabled => PropertyManager.GetBool("achievements_enabled").Item;

        /// <summary>
        /// Called once, when the server starts
        /// </summary>
        public static void Initialize(string contentFolder)
        {
            listFile = Path.Combine(CustomContent.GetFullPath(contentFolder), AchievementList.FileName);

            if (LoadList() is { } error)
                log.LogError("Achievements: nobody can reach any until the list is corrected and loaded with /achadmin reload. {Error}", error);
            else
                log.LogInformation("Achievements: {Count:N0} with {Ranks:N0} ranks, worth {Points:N0} points.", List.All.Count, List.Ranks.Count, List.Total);
        }

        /// <summary>
        /// Reads the list again. If something in it is wrong, the one that was loaded before stays.
        /// </summary>
        /// <returns>What is wrong with it, or null</returns>
        public static string LoadList()
        {
            try
            {
                List = AchievementList.Parse(File.ReadAllText(listFile));
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                return ex.Message;
            }

            foreach (var player in PlayerManager.GetAllOnline())
                Check(player);

            return null;
        }

        /// <summary>
        /// Adds to what the player's account has earned
        /// </summary>
        public static void Add(Player player, string kind, decimal amount)
        {
            if (amount <= 0 || GetAccount(player.Character.AccountId) is not { } account)
                return;

            lock (account)
            {
                account.Counts[kind] = Math.Min(Most, account.Counts.GetValueOrDefault(kind) + Math.Min(Most, amount));
                account.Unsaved.Add(kind);

                if (DateTime.UtcNow - account.Saved >= saveInterval)
                    Save(player.Character.AccountId, account);
            }

            Check(player, kind);
        }

        /// <summary>
        /// Called when a player logs out, which all do before the server stops
        /// </summary>
        public static void Save(Player player)
        {
            if (!accounts.TryGetValue(player.Character.AccountId, out var account))
                return;

            lock (account)
                Save(player.Character.AccountId, account);
        }

        private static void Save(uint accountId, Account account)
        {
            account.Saved = DateTime.UtcNow;

            if (account.Unsaved.Count == 0)
                return;

            var counts = account.Unsaved.Select(kind => (kind, account.Counts[kind])).ToList();
            account.Unsaved.Clear();

            // as in QuestBonus.Record: on the thread that saves to the shard. It is within the lock, so that an older count is never saved after a newer one
            DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => AchievementDatabase.SaveCounts(accountId, counts));
        }

        /// <summary>
        /// Gives the player's account the ranks that it has earned
        /// </summary>
        /// <param name="kind">Only the achievements that count this. null for all</param>
        public static void Check(Player player, string kind = null)
        {
            if (List is not { } list || !IsEnabled || GetAccount(player.Character.AccountId) is not { } account)
                return;

            foreach (var achievement in list.All.Where(a => kind == null || a.Counts == kind))
            {
                var rank = achievement.GetRank(GetAmount(player, account, achievement.Counts));
                List<int> reached;
                int points;

                lock (account)
                {
                    reached = Enumerable.Range(1, rank).Where(r => account.Ranks.Add((achievement.Id, r))).ToList();

                    if (reached.Count == 0)
                        continue;

                    points = list.Count((id, r) => account.Ranks.Contains((id, r)));
                }

                foreach (var r in reached)
                    DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => AchievementDatabase.AddRank(player.Character.AccountId, achievement.Id, r));

                player.Session?.Network.EnqueueSend(new GameMessageSystemChat(
                    $"Achievement: {achievement.Name}, {list.GetRankName(reached[^1])}. You gain {reached.Sum(achievement.GetPoints):N0} achievement points, and your account now has {points:N0}. Type /ach to see what comes next.",
                    ChatMessageType.Advancement));
            }
        }

        private static decimal GetAmount(Player player, Account account, string kind)
        {
            switch (kind)
            {
                case Quests:
                    return QuestBonus.CountFinished(player);
                case QuestPoints:
                    return player.QuestBonusPoints;
                default:
                    lock (account)
                        return account.Counts.GetValueOrDefault(kind);
            }
        }

        /// <returns>How far the player's account is. null if it can't be read, or if there is no list</returns>
        public static (int Points, List<Progress> Achievements)? GetProgress(Player player)
        {
            if (List is not { } list || GetAccount(player.Character.AccountId) is not { } account)
                return null;

            var amounts = list.All.Select(a => GetAmount(player, account, a.Counts)).ToList();

            lock (account)
            {
                var all = list.All.Zip(amounts, (achievement, amount) =>
                {
                    var ranks = Enumerable.Range(1, list.Ranks.Count).Where(r => account.Ranks.Contains((achievement.Id, r))).ToList();

                    return new Progress(achievement, amount, ranks.LastOrDefault(), ranks.Sum(achievement.GetPoints));
                }).ToList();

                return (all.Sum(p => p.Points), all);
            }
        }

        /// <returns>null if the database can't be read. The next call tries again</returns>
        private static Account GetAccount(uint accountId)
        {
            if (accounts.TryGetValue(accountId, out var account))
                return account;

            try
            {
                account = new Account();

                foreach (var (kind, amount) in AchievementDatabase.GetCounts(accountId))
                    account.Counts[kind] = amount;

                account.Ranks.UnionWith(AchievementDatabase.GetRanks(accountId));

                return accounts.GetOrAdd(accountId, account);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Could not read the achievements of account {AccountId}", accountId);
                return null;
            }
        }

        /// <summary>
        /// Called when a creature dies
        /// </summary>
        /// <param name="killer">Whoever did the most damage. A summoned creature kills for its owner</param>
        public static void Killed(Creature creature, DamageHistoryInfo killer)
        {
            if (creature is not (Player or Pet) && killer?.TryGetPetOwnerOrAttacker() is Player player)
                Add(player, Kills, 1);
        }

        /// <summary>
        /// What coins and trade notes are worth. 0 for everything else
        /// </summary>
        public static long GetMoney(WorldObject item, int amount)
        {
            return item.WeenieType == WeenieType.Coin || item.ItemType == ItemType.PromissoryNote ? (long)(item.StackUnitValue ?? 0) * amount : 0;
        }

        /// <summary>
        /// Called when a player takes something from where the world has put it: a monster, a chest or the ground
        /// </summary>
        public static void PickedUp(Player player, WorldObject item, int amount) => Add(player, Pyreals, GetMoney(item, amount));

        /// <summary>
        /// Called when a player has sold an item to a vendor. Only loot counts, and each piece once: a vendor sells it on, and somebody could bring it back.
        /// </summary>
        public static void Sold(Player player, WorldObject item, int price)
        {
            if (!IsLoot(item))
                return;

            item.SetProperty(PropertyBool.SoldForAchievement, true);
            Add(player, Pyreals, price);
        }

        /// <summary>
        /// Loot has a workmanship, and what vendors make themselves has none. Salvage has one too, but can be made of things that were bought.
        /// </summary>
        public static bool IsLoot(WorldObject item)
        {
            return item.ItemWorkmanship != null && item.ItemType != ItemType.TinkeringMaterial && item.GetProperty(PropertyBool.SoldForAchievement) != true;
        }

        /// <summary>
        /// Called when an NPC gets something from a player, before it answers
        /// </summary>
        public static void Gave(Player player, WorldObject npc, WorldObject item)
        {
            if (GetMoney(item, 1) > 0)
                player.LastPaid = (npc.Guid.Full, DateTime.UtcNow);
        }

        /// <summary>
        /// Called when an NPC has given something to a player. Money for money, as when betting or changing notes, doesn't count.
        /// </summary>
        public static void Received(Player player, WorldObject npc, WorldObject item)
        {
            if (npc is not Player && !(player.LastPaid.Npc == npc.Guid.Full && DateTime.UtcNow - player.LastPaid.Time < TimeSpan.FromMinutes(1)))
                Add(player, Pyreals, GetMoney(item, item.StackSize ?? 1));
        }
    }
}
