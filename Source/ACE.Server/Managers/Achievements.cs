using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Database.Adapter;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Factories;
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

            /// <summary>
            /// Those that were reached, and if their rewards were paid
            /// </summary>
            public readonly Dictionary<string, bool> Milestones = new();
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
                log.LogInformation("Achievements: {Count:N0} with {Ranks:N0} ranks, worth {Points:N0} points, for {Milestones:N0} milestones.", List.All.Count, List.Ranks.Count, List.Total, List.Milestones.Count);
        }

        /// <summary>
        /// Reads the list again. If something in it is wrong, the one that was loaded before stays.
        /// </summary>
        /// <returns>What is wrong with it, or null</returns>
        public static string LoadList()
        {
            try
            {
                var list = AchievementList.Parse(File.ReadAllText(listFile));
                CheckRewards(list);
                List = list;
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                return ex.Message;
            }

            foreach (var player in PlayerManager.GetAllOnline())
                Check(player);

            return null;
        }

        private static void CheckRewards(AchievementList list)
        {
            var currencies = Bank.GetCurrencies();

            foreach (var milestone in list.Milestones)
            {
                if (milestone.Bank?.Keys.FirstOrDefault(c => !currencies.Contains(c)) is { } unknown)
                    throw new InvalidDataException($"The milestone {milestone.Id} pays {unknown}, which the bank doesn't know. It can be: {string.Join(", ", currencies)}.");
                if (milestone.Items?.FirstOrDefault(i => DatabaseManager.World.GetCachedWeenie(i.Item) == null) is { } missing)
                    throw new InvalidDataException($"The milestone {milestone.Id} gives the item {missing.Item}, which isn't in the world database.");
            }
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

            var changed = kind == null;

            foreach (var achievement in list.All.Where(a => kind == null || a.Counts == kind))
            {
                var rank = achievement.GetRank(GetAmount(player.Character.AccountId, account, achievement.Counts));
                List<int> reached;
                int points;

                lock (account)
                {
                    reached = Enumerable.Range(1, rank).Where(r => account.Ranks.Add((achievement.Id, r))).ToList();

                    if (reached.Count == 0)
                        continue;

                    points = list.Count((id, r) => account.Ranks.Contains((id, r)));
                }

                changed = true;

                foreach (var r in reached)
                    DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => AchievementDatabase.AddRank(player.Character.AccountId, achievement.Id, r));

                player.Session?.Network.EnqueueSend(new GameMessageSystemChat(
                    $"Achievement: {achievement.Name}, {list.GetRankName(reached[^1])}. You gain {reached.Sum(achievement.GetPoints):N0} achievement points, and your account now has {points:N0}. Type /ach to see what comes next.",
                    ChatMessageType.Advancement));
            }

            if (changed)
                CheckMilestones(player, list, account);
        }

        /// <summary>
        /// Gives the account the milestones that it has the points for, and the player what they give to every character
        /// </summary>
        private static void CheckMilestones(Player player, AchievementList list, Account account)
        {
            List<AchievementList.Milestone> reached, all;

            lock (account)
            {
                var points = list.Count((id, rank) => account.Ranks.Contains((id, rank)));

                reached = list.Milestones.Where(m => points >= m.Points && account.Milestones.TryAdd(m.Id, false)).ToList();
                all = list.Milestones.Where(m => account.Milestones.ContainsKey(m.Id)).ToList();
            }

            player.MilestoneDamageResist = all.Sum(m => m.DamageResist);

            foreach (var milestone in reached)
            {
                DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => AchievementDatabase.AddMilestone(player.Character.AccountId, milestone.Id));

                player.Session?.Network.EnqueueSend(new GameMessageSystemChat(
                    $"You have reached milestone {milestone.Number}! It gives {DescribeRewards(milestone)}.{(milestone.HasClaim ? " Type /ach claim to get what is for your bank and vault." : "")}", ChatMessageType.Advancement));
            }

            foreach (var milestone in all.Where(m => m.Title != null))
                player.AddTitle(Enum.Parse<CharacterTitle>(milestone.Title));

            if (reached.LastOrDefault(m => m.Announce) is { } announced)
                PlayerManager.BroadcastToAll(new GameMessageSystemChat($"{player.Name} has reached milestone {announced.Number} of {list.Milestones.Count}!", ChatMessageType.WorldBroadcast));
        }

        public static string DescribeRewards(AchievementList.Milestone milestone)
        {
            var rewards = (milestone.Bank ?? []).Select(b => $"{b.Value:N0} {b.Key}")
                .Concat((milestone.Items ?? []).Select(i => $"{(i.Amount > 1 ? $"{i.Amount:N0} " : "")}{DatabaseManager.World.GetCachedWeenie(i.Item)?.GetName() ?? $"item {i.Item}"}"))
                .ToList();

            if (milestone.Title != null)
                rewards.Add($"the title {milestone.TitleName ?? milestone.Title}");
            if (milestone.DamageResist > 0)
                rewards.Add($"{milestone.DamageResist:N0} damage resistance");

            return rewards.Count == 0 ? "nothing yet" : string.Join(", ", rewards);
        }

        /// <returns>All milestones, if the account has reached them, and if their rewards wait to be claimed. null if they can't be read</returns>
        public static List<(AchievementList.Milestone Milestone, bool Reached, bool Waiting)> GetMilestones(uint accountId)
        {
            if (List is not { } list || GetAccount(accountId) is not { } account)
                return null;

            lock (account)
            {
                return list.Milestones.Select(m =>
                {
                    var reached = account.Milestones.TryGetValue(m.Id, out var claimed);

                    return (m, reached, reached && !claimed && m.HasClaim);
                }).ToList();
            }
        }

        /// <summary>
        /// Has the account reached this milestone? It still counts if it takes more points now, or is no longer in the list.
        /// </summary>
        public static bool HasReached(Player player, string milestone)
        {
            if (GetAccount(player.Character.AccountId) is not { } account)
                return false;

            lock (account)
            {
                if (account.Milestones.ContainsKey(milestone))
                    return true;
            }

            Check(player);  // the points may be enough by now

            lock (account)
                return account.Milestones.ContainsKey(milestone);
        }

        /// <summary>
        /// Pays all rewards that wait, for somebody who may not be in the game
        /// </summary>
        /// <param name="character">For the log of the bank and the vault</param>
        public static async Task<(bool Ok, string Text)> ClaimAll(uint accountId, string character)
        {
            if (!IsEnabled)
                return (false, "There are no achievements on this server.");
            if (GetMilestones(accountId) is not { } milestones)
                return (false, "Your achievements can't be read at the moment.");

            var waiting = milestones.Where(m => m.Waiting).Select(m => m.Milestone).ToLookup(m => m.Items is { Count: > 0 });

            if (waiting.Count == 0)
                return (false, "There is nothing to claim.");
            if (Bank.GetBalance(accountId, Bank.Pyreals) == null)
                return (false, "The bank is closed at the moment.");
            if (Bank.IsLocked(accountId))
                return (false, "Your bank is locked.");

            var paid = waiting[false].Select(m => Claim(accountId, character, m, null)).ToList();

            if (waiting[true].Any())
            {
                try
                {
                    var vault = await Vaults.Get(accountId).ConfigureAwait(false);

                    lock (vault)
                        paid.AddRange(vault.Locked
                            ? [(false, "The rewards with items still wait for you: your vault is locked.")]
                            : waiting[true].Select(m => Claim(accountId, character, m, vault)).ToList());
                }
                catch (Exception ex)
                {
                    // the others are paid, so the player must learn about those
                    log.LogError(ex, "Could not open the vault of account {AccountId} for its milestones", accountId);
                    paid.Add((false, "The rewards with items still wait for you: the vault is closed at the moment."));
                }
            }

            return (paid.Any(p => p.Ok), string.Join(' ', paid.Select(p => p.Text)));
        }

        /// <summary>
        /// Pays the rewards of a milestone into the bank and the vault. The money, the items and the note that they were paid are saved in one transaction.
        /// </summary>
        /// <param name="vault">Locked by the caller. Only needed if there are items</param>
        /// <returns>If they were paid, and what to tell the player</returns>
        public static (bool Ok, string Text) Claim(uint accountId, string character, AchievementList.Milestone milestone, Vault vault)
        {
            if (GetAccount(accountId) is not { } account)
                return (false, "Your achievements can't be read at the moment.");

            lock (account)
            {
                if (!account.Milestones.TryGetValue(milestone.Id, out var claimed) || claimed)
                    return (false, $"There is nothing to claim for milestone {milestone.Number}.");

                account.Milestones[milestone.Id] = true;
            }

            var items = new List<WorldObject>();
            string problem;

            try
            {
                problem = Pay(accountId, character, milestone, vault, items);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Could not pay the milestone {Milestone} to account {AccountId}", milestone.Id, accountId);
                problem = "something went wrong. Please tell an admin";
            }

            if (problem == null)
                return (true, $"Milestone {milestone.Number}: {string.Join(" and ", new[] { milestone.Bank is { Count: > 0 } ? $"{string.Join(", ", milestone.Bank.Select(b => $"{b.Value:N0} {b.Key}"))} are in your bank" : null, items.Count > 0 ? $"{string.Join(", ", items.Select(i => Player.DescribeForVault(i)))} in your vault" : null }.Where(t => t != null))}.");

            foreach (var item in items)
                item.Destroy();

            lock (account)
                account.Milestones[milestone.Id] = false;

            return (false, $"The rewards of milestone {milestone.Number} still wait for you: {problem}.");
        }

        /// <returns>Why nothing was paid, or null</returns>
        private static string Pay(uint accountId, string character, AchievementList.Milestone milestone, Vault vault, List<WorldObject> items)
        {
            foreach (var reward in milestone.Items ?? [])
            {
                for (var left = reward.Amount; left > 0;)
                {
                    var item = WorldObjectFactory.CreateNewWorldObject(reward.Item);

                    if (item == null)
                        return "one of the items doesn't exist. Please tell an admin";

                    items.Add(item);

                    var size = item is Stackable ? Math.Min(left, item.MaxStackSize ?? 1) : 1;

                    if (item is Stackable)
                        item.SetStackSize(size);

                    left -= size;
                    item.SetProperty(PropertyInstanceId.VaultAccount, accountId);

                    if (vault.Items.Count + items.Count > vault.Slots)
                        return "your vault is full";
                }
            }

            var biotas = items.Select(i => BiotaConverter.ConvertFromEntityBiota(i.Biota)).ToList();
            var changes = (milestone.Bank ?? []).Select(b => new BankChange(accountId, b.Key, b.Value, milestone.Id)).ToArray();

            switch (Bank.Apply("milestone", character, context => AchievementDatabase.SaveClaim(context, accountId, milestone.Id, biotas), changes))
            {
                case BankResult.Ok:
                    break;
                case BankResult.Locked:
                    return "your bank is locked";
                case BankResult.TooMuch:
                    return "your bank has no room for so much";
                default:
                    return "the bank is closed at the moment";
            }

            foreach (var item in items)
                vault.Items.Add(item.Guid.Full, item);

            Vaults.AddLog(items.Select(i => new VaultLogEntry(accountId, character, "milestone", i.Guid.Full, i.WeenieClassId, i.NameWithMaterial, i.StackSize ?? 1)).ToList());

            return null;
        }

        private static decimal GetAmount(uint accountId, Account account, string kind)
        {
            switch (kind)
            {
                case Quests:
                    return QuestBonus.CountFinished(accountId);
                case QuestPoints:
                    return QuestBonus.GetPoints(accountId) ?? 0;
                default:
                    lock (account)
                        return account.Counts.GetValueOrDefault(kind);
            }
        }

        /// <returns>How far the account is. null if it can't be read, or if there is no list</returns>
        public static (int Points, List<Progress> Achievements)? GetProgress(uint accountId)
        {
            if (List is not { } list || GetAccount(accountId) is not { } account)
                return null;

            var amounts = list.All.Select(a => GetAmount(accountId, account, a.Counts)).ToList();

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

                foreach (var (milestone, claimed) in AchievementDatabase.GetMilestones(accountId))
                    account.Milestones[milestone] = claimed;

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
