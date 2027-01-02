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
        public const string Coins = "coins";
        public const string Radiance = "radiance";
        public const string WeeklyTrophies = "weekly-trophies";
        public const string Enlightenments = "enlightenments";
        public const string CreatureAugments = "creature-augs";
        public const string ItemAugments = "item-augs";
        public const string LifeAugments = "life-augs";
        public const string MeleeAugments = "melee-augs";
        public const string MissileAugments = "missile-augs";
        public const string MagicAugments = "magic-augs";

        /// <summary>
        /// What a character has. Of an account, the one with the most counts, so that several characters don't add up
        /// </summary>
        private static readonly Dictionary<string, Func<Player, long>> characterCounts = new()
        {
            [Enlightenments] = p => p.Enlightenment,
            [CreatureAugments] = p => p.GetAugments(Augment.Creature),
            [ItemAugments] = p => p.GetAugments(Augment.Item),
            [LifeAugments] = p => p.GetAugments(Augment.Life),
            [MeleeAugments] = p => p.GetAugments(Augment.Melee),
            [MissileAugments] = p => p.GetAugments(Augment.Missile),
            [MagicAugments] = p => Math.Max(p.GetAugments(Augment.War), p.GetAugments(Augment.Void)),
        };

        /// <summary>
        /// All that an achievement can count. The first two come from the quest bonus, the others are saved
        /// </summary>
        public static readonly IReadOnlyList<string> Kinds = [Quests, QuestPoints, Experience, Luminance, Pyreals, Kills, Coins, Radiance, WeeklyTrophies, .. characterCounts.Keys];

        /// <summary>
        /// Far more than anybody can earn, and what the database can hold
        /// </summary>
        public const decimal Most = 9_999_999_999_999_999_999_999_999_999m;

        private class Account
        {
            public readonly Dictionary<string, decimal> Counts = new();

            /// <summary>
            /// Those that were reached, and if their rewards were paid
            /// </summary>
            public readonly Dictionary<(string Achievement, int Rank), bool> Ranks = new();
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

        /// <summary>
        /// Rewards that an account can claim
        /// </summary>
        /// <param name="Rank">null for a milestone</param>
        /// <param name="Name">For players, such as "Finish quests (Iron)"</param>
        public record Claimable(string Id, int? Rank, string Name, AchievementList.Reward Reward);

        /// <param name="Problem">Why it wasn't paid, or null</param>
        /// <param name="Items">What is in the vault now</param>
        public record ClaimResult(Claimable Claimed, string Problem, List<(string Name, long Amount)> Items = null);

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

        /// <summary>
        /// Changes the list for the website
        /// </summary>
        public static AchievementEditor Editor { get; private set; }

        public static bool IsEnabled => PropertyManager.GetBool("achievements_enabled").Item;

        /// <summary>
        /// Called once, when the server starts
        /// </summary>
        public static void Initialize(string contentFolder)
        {
            listFile = Path.Combine(CustomContent.GetFullPath(contentFolder), AchievementList.FileName);
            Editor = new(listFile, LoadList, CheckRewards);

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

        /// <exception cref="InvalidDataException">A reward doesn't exist</exception>
        private static void CheckRewards(AchievementList list)
        {
            var currencies = Bank.GetCurrencies();

            var rewards = list.All.SelectMany(a => (a.Rewards ?? []).Select(r => ($"achievement {a.Id}", Reward: r))).Concat(list.Milestones.Select(m => ($"milestone {m.Id}", (AchievementList.Reward)m)));

            foreach (var (name, reward) in rewards)
            {
                if (reward.Bank?.Keys.FirstOrDefault(c => !currencies.Contains(c)) is { } unknown)
                    throw new InvalidDataException($"The {name} pays {unknown}, which the bank doesn't know. It can be: {string.Join(", ", currencies)}.");
                if (reward.Items?.FirstOrDefault(i => DatabaseManager.World.GetCachedWeenie(i.Item) == null) is { } missing)
                    throw new InvalidDataException($"The {name} gives the item {missing.Item}, which isn't in the world database.");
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

        /// <returns>What the account has of this, or 0 if that can't be read</returns>
        public static decimal GetCount(uint accountId, string kind)
        {
            if (GetAccount(accountId) is not { } account)
                return 0;

            lock (account)
                return account.Counts.GetValueOrDefault(kind);
        }

        /// <summary>
        /// Notes what the character has, if no other one of the account has had more. Called when that rises, and when it logs in
        /// </summary>
        /// <param name="kind">null for all</param>
        public static void CountCharacter(Player player, string kind = null)
        {
            if (GetAccount(player.Character.AccountId) is not { } account)
                return;

            var higher = new List<string>();

            lock (account)
            {
                foreach (var (name, count) in characterCounts.Where(c => kind == null || c.Key == kind))
                {
                    var amount = count(player);

                    if (amount <= account.Counts.GetValueOrDefault(name))
                        continue;

                    account.Counts[name] = amount;
                    account.Unsaved.Add(name);
                    higher.Add(name);
                }

                if (higher.Count > 0)
                    Save(player.Character.AccountId, account);
            }

            foreach (var name in higher)
                Check(player, name);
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
                    reached = Enumerable.Range(1, rank).Where(r => account.Ranks.TryAdd((achievement.Id, r), false)).ToList();

                    if (reached.Count == 0)
                        continue;

                    points = list.Count((id, r) => account.Ranks.ContainsKey((id, r)));
                }

                changed = true;

                foreach (var r in reached)
                    DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => AchievementDatabase.AddRank(player.Character.AccountId, achievement.Id, r));

                player.Session?.Network.EnqueueSend(new GameMessageSystemChat(
                    $"Achievement: {achievement.Name}, {list.GetRankName(reached[^1])}. You gain {reached.Sum(achievement.GetPoints):N0} achievement points, and your account now has {points:N0}. {(Describe(reached.Select(achievement.GetReward)) is { } rewards ? $"Type /ach claim to get {rewards}." : "Type /ach to see what comes next.")}",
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
                var points = list.Count((id, rank) => account.Ranks.ContainsKey((id, rank)));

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

            player.GiveMilestoneSkillCredits(all.Sum(m => m.SkillCredits));

            foreach (var milestone in all.Where(m => m.Title != null))
                player.AddTitle(Enum.Parse<CharacterTitle>(milestone.Title));

            if (reached.LastOrDefault(m => m.Announce) is { } announced)
                PlayerManager.BroadcastToAll(new GameMessageSystemChat($"{player.Name} has reached milestone {announced.Number} of {list.Milestones.Count}!", ChatMessageType.WorldBroadcast));
        }

        /// <returns>What can be claimed for all of them together. null if that is nothing</returns>
        public static string Describe(IEnumerable<AchievementList.Reward> rewards)
        {
            var all = rewards.Where(r => r != null).ToList();
            var parts = Sum(all.SelectMany(r => r.Bank ?? []).Select(b => (b.Key, b.Value))).Select(b => $"{b.Amount:N0} {b.Name}")
                .Concat(Sum(all.SelectMany(r => r.Items ?? []).Select(i => (DatabaseManager.World.GetCachedWeenie(i.Item)?.GetName() ?? $"item {i.Item}", (long)i.Amount))).Select(DescribeItem))
                .ToList();

            return parts.Count == 0 ? null : string.Join(", ", parts);
        }

        private static IEnumerable<(string Name, long Amount)> Sum(IEnumerable<(string Name, long Amount)> amounts) => amounts.GroupBy(a => a.Name).Select(g => (g.Key, g.Sum(a => a.Amount)));

        private static string DescribeItem((string Name, long Amount) item) => item.Amount > 1 ? $"{item.Amount:N0} {item.Name}" : item.Name;

        /// <summary>
        /// What to tell the player after claiming, in one or two sentences
        /// </summary>
        public static string Describe(IReadOnlyCollection<ClaimResult> results)
        {
            var text = new List<string>();
            var paid = results.Where(r => r.Problem == null).ToList();
            var bank = Sum(paid.SelectMany(p => p.Claimed.Reward.Bank ?? []).Select(b => (b.Key, b.Value))).Select(b => $"{b.Amount:N0} {b.Name}").ToList();
            var items = Sum(paid.SelectMany(p => p.Items ?? [])).Select(DescribeItem).ToList();

            string Names(IReadOnlyCollection<ClaimResult> of) => of.Count > 3 ? $"{of.Count:N0} ranks and milestones" : string.Join(", ", of.SkipLast(1).Select(r => r.Claimed.Name)) + (of.Count > 1 ? " and " : "") + of.Last().Claimed.Name;

            if (paid.Count > 0)
                text.Add($"{Names(paid)}: {string.Join(" and ", new[] { bank.Count > 0 ? $"{string.Join(", ", bank)} in your bank" : null, items.Count > 0 ? $"{string.Join(", ", items)} in your vault" : null }.Where(t => t != null))}.");

            text.AddRange(results.Where(r => r.Problem != null).GroupBy(r => r.Problem).Select(g => $"The rewards of {Names(g.ToList())} still wait for you: {g.Key}."));

            return string.Join(' ', text);
        }

        public static string DescribeRewards(AchievementList.Milestone milestone)
        {
            var rewards = new List<string>();

            if (Describe([milestone]) is { } claim)
                rewards.Add(claim);
            if (milestone.Title != null)
                rewards.Add($"the title {milestone.TitleName ?? milestone.Title}");
            if (milestone.DamageResist > 0)
                rewards.Add($"{milestone.DamageResist:N0} damage resistance");
            if (milestone.SkillCredits > 0)
                rewards.Add($"{milestone.SkillCredits:N0} skill {(milestone.SkillCredits == 1 ? "credit" : "credits")} for each character");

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

        /// <returns>The rewards of all ranks and milestones that wait. null if they can't be read</returns>
        public static List<Claimable> GetWaiting(uint accountId)
        {
            if (List is not { } list || GetAccount(accountId) is not { } account)
                return null;

            lock (account)
            {
                return list.All.SelectMany(a => Enumerable.Range(1, list.Ranks.Count)
                        .Where(r => a.GetReward(r) is { HasClaim: true } && account.Ranks.TryGetValue((a.Id, r), out var claimed) && !claimed)
                        .Select(r => new Claimable(a.Id, r, $"{a.Name} ({list.GetRankName(r)})", a.GetReward(r))))
                    .Concat(list.Milestones.Where(m => m.HasClaim && account.Milestones.TryGetValue(m.Id, out var claimed) && !claimed)
                        .Select(m => new Claimable(m.Id, null, $"Milestone {m.Number}", m)))
                    .ToList();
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
            if (GetWaiting(accountId)?.ToLookup(c => c.Reward.HasItems) is not { } waiting)
                return (false, "Your achievements can't be read at the moment.");

            if (waiting.Count == 0)
                return (false, "There is nothing to claim.");
            if (Bank.GetBalance(accountId, Bank.Pyreals) == null)
                return (false, "The bank is closed at the moment.");
            if (Bank.IsLocked(accountId))
                return (false, "Your bank is locked.");

            var results = waiting[false].Select(c => Claim(accountId, character, c, null)).ToList();

            if (waiting[true].Any())
            {
                try
                {
                    var vault = await Vaults.Get(accountId).ConfigureAwait(false);

                    lock (vault)
                        results.AddRange(waiting[true].Select(c => vault.Locked ? new ClaimResult(c, "your vault is locked") : Claim(accountId, character, c, vault)).ToList());
                }
                catch (Exception ex)
                {
                    // the others are paid, so the player must learn about those
                    log.LogError(ex, "Could not open the vault of account {AccountId} for its rewards", accountId);
                    results.AddRange(waiting[true].Where(c => results.All(r => r.Claimed != c)).Select(c => new ClaimResult(c, "the vault is closed at the moment")).ToList());
                }
            }

            return (results.Any(r => r.Problem == null), Describe(results));
        }

        /// <summary>
        /// Pays the rewards of a rank or milestone into the bank and the vault. The money, the items and the note that they were paid are saved in one transaction.
        /// </summary>
        /// <param name="vault">Locked by the caller. Only needed if there are items</param>
        public static ClaimResult Claim(uint accountId, string character, Claimable claim, Vault vault)
        {
            if (GetAccount(accountId) is not { } account)
                return new(claim, "your achievements can't be read at the moment");

            // so that it is paid only once if the website and the game do this at the same time
            bool Mark(bool claimed)
            {
                lock (account)
                {
                    return claim.Rank is { } rank ? Set(account.Ranks, (claim.Id, rank)) : Set(account.Milestones, claim.Id);
                }

                bool Set<T>(Dictionary<T, bool> all, T key)
                {
                    if (!all.TryGetValue(key, out var before) || before == claimed)
                        return false;

                    all[key] = claimed;
                    return true;
                }
            }

            if (!Mark(true))
                return new(claim, "they were claimed already");

            var items = new List<WorldObject>();
            string problem;

            try
            {
                problem = Pay(accountId, character, claim, vault, items);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Could not pay {Name} to account {AccountId}", claim.Name, accountId);
                problem = "something went wrong. Please tell an admin";
            }

            if (problem == null)
                return new(claim, null, items.Select(i => (i.NameWithMaterial, (long)(i.StackSize ?? 1))).ToList());

            foreach (var item in items)
                item.Destroy();

            Mark(false);

            return new(claim, problem);
        }

        /// <returns>Why nothing was paid, or null</returns>
        private static string Pay(uint accountId, string character, Claimable claim, Vault vault, List<WorldObject> items)
        {
            var kind = claim.Rank != null ? "achievement" : "milestone";

            foreach (var reward in claim.Reward.Items ?? [])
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
            var changes = (claim.Reward.Bank ?? []).Select(b => new BankChange(accountId, b.Key, b.Value, claim.Rank != null ? $"{claim.Id} {claim.Rank}" : claim.Id)).ToArray();

            switch (Bank.Apply(kind, character, context => AchievementDatabase.SaveClaim(context, accountId, claim.Id, claim.Rank, biotas), changes))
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

            Vaults.AddLog(items.Select(i => new VaultLogEntry(accountId, character, kind, i.Guid.Full, i.WeenieClassId, i.NameWithMaterial, i.StackSize ?? 1)).ToList());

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
                    var ranks = Enumerable.Range(1, list.Ranks.Count).Where(r => account.Ranks.ContainsKey((achievement.Id, r))).ToList();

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

                foreach (var (achievement, rank, claimed) in AchievementDatabase.GetRanks(accountId))
                    account.Ranks[(achievement, rank)] = claimed;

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
        /// What money and peas from the world are worth. Peas count here and not when they are sold, as vendors sell them too
        /// </summary>
        public static long GetLooted(WorldObject item, int amount) => GetMoney(item, amount) is > 0 and var money ? money : Bank.GetPeaPrice(item, amount);

        /// <summary>
        /// Called when a player takes something from where the world has put it: a monster, a chest or the ground
        /// </summary>
        public static void PickedUp(Player player, WorldObject item, int amount)
        {
            Add(player, Pyreals, GetLooted(item, amount));

            if (item.WeenieClassId == Creature.CoinClassId)
                Add(player, Coins, amount);
        }

        /// <summary>
        /// If picking this up counts
        /// </summary>
        public static bool Counts(WorldObject item) => GetLooted(item, 1) > 0 || item.WeenieClassId == Creature.CoinClassId;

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

            if (npc.WeenieClassId == WeeklyDungeonList.MaelisClassId && WeeklyDungeonList.IsTrophy(item.WeenieClassId))
                Add(player, WeeklyTrophies, 1);
        }

        /// <summary>
        /// Called when an NPC has given something to a player. Money for money, as when betting or changing notes, doesn't count.
        /// </summary>
        public static void Received(Player player, WorldObject npc, WorldObject item)
        {
            if (npc is not Player && item.WeenieClassId == Creature.CoinClassId)
                Add(player, Coins, item.StackSize ?? 1);

            if (npc is not Player && !(player.LastPaid.Npc == npc.Guid.Full && DateTime.UtcNow - player.LastPaid.Time < TimeSpan.FromMinutes(1)))
                Add(player, Pyreals, GetMoney(item, item.StackSize ?? 1));
        }
    }
}
