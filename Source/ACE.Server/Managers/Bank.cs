using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Database.Models.Shard;
using ACE.Server.WorldObjects;
using ACE.Entity.Enum;

namespace ACE.Server.Managers
{
    public enum BankResult
    {
        Ok,
        Unavailable,
        Locked,
        TooLittle,
        TooMuch,
    }

    /// <summary>
    /// One change to a balance, for <see cref="Bank.Apply"/>
    /// </summary>
    public record struct BankChange(uint AccountId, string Currency, long Amount, string Detail = "");

    /// <summary>
    /// Luminarch: bank. See Luminarch/BANK.md<para />
    /// All characters of an account share its balances. Everything that changes a balance must go through <see cref="Apply"/>.
    /// The balances in memory are the true ones. They are saved in the order they changed, on ACE's thread for the shard,
    /// which also saves the coins and items that move in or out.
    /// </summary>
    public static class Bank
    {
        private static readonly ILogger log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public const string Pyreals = "pyreals";
        public const string Luminance = "luminance";

        /// <summary>
        /// What comes above luminance. It only exists in the bank, and the client doesn't know it
        /// </summary>
        public const string Radiance = "radiance";

        private class Account
        {
            public Dictionary<string, long> Balances;
            public bool Locked;

            /// <summary>
            /// What <see cref="Earn"/> has added, and is waiting to be saved
            /// </summary>
            public readonly Dictionary<string, Unsaved> Unsaved = new();
        }

        private class Unsaved
        {
            public long Balance;
        }

        private static readonly object sync = new();
        private static readonly Dictionary<uint, Account> accounts = new();
        private static Dictionary<uint, string> items;

        /// <summary>
        /// Makes all of the changes, or none of them
        /// </summary>
        /// <param name="kind">deposit, withdraw, transfer, vendor, enlightenment, augment, market, milestone, achievement, quest, npc or admin. Only an admin's change goes through when the bank is locked</param>
        /// <param name="character">Who does it, for the log</param>
        public static BankResult Apply(string kind, string character, params BankChange[] changes) => Apply(kind, character, null, changes);

        /// <param name="also">Is saved together with the changes, or neither is. It runs later on ACE's thread for the shard</param>
        public static BankResult Apply(string kind, string character, Action<ShardDbContext> also, params BankChange[] changes)
        {
            lock (sync)
            {
                var entries = new List<BankLogEntry>();

                foreach (var change in changes)
                {
                    var account = GetAccount(change.AccountId);

                    if (account == null)
                        return BankResult.Unavailable;

                    if (account.Locked && kind != "admin")
                        return BankResult.Locked;

                    var last = entries.FindLast(e => e.AccountId == change.AccountId && e.Currency == change.Currency);
                    var balance = last?.Balance ?? account.Balances.GetValueOrDefault(change.Currency);

                    if (change.Amount < 0 && balance + change.Amount < 0)
                        return BankResult.TooLittle;

                    if (change.Amount > long.MaxValue - balance)
                        return BankResult.TooMuch;

                    entries.Add(new BankLogEntry(change.AccountId, character, kind, change.Currency, change.Amount, balance + change.Amount, change.Detail));
                }

                foreach (var entry in entries)
                {
                    accounts[entry.AccountId].Balances[entry.Currency] = entry.Balance;
                    accounts[entry.AccountId].Unsaved.Remove(entry.Currency); // what is earned from now on is saved after this
                }

                // This method of ACE runs any action on the thread that saves to the shard, which finishes its work before the server stops.
                // It is within the lock, so that an older balance is never saved after a newer one.
                DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => BankDatabase.Save(entries, also));
            }

            foreach (var player in PlayerManager.GetAllOnline().Where(p => changes.Any(c => c.AccountId == p.Character.AccountId && c.Currency == Pyreals)))
                player.SendSpendableCoins();

            return BankResult.Ok;
        }

        /// <summary>
        /// Adds what a player earns many times a minute. It isn't in the log, and if the database is busy, several are saved as one.
        /// </summary>
        public static BankResult Earn(uint accountId, string currency, long amount)
        {
            lock (sync)
            {
                var account = GetAccount(accountId);

                if (account == null)
                    return BankResult.Unavailable;
                if (account.Locked)
                    return BankResult.Locked;

                var balance = account.Balances.GetValueOrDefault(currency);

                if (amount < 0)
                    return BankResult.TooLittle;
                if (amount > long.MaxValue - balance)
                    return BankResult.TooMuch;

                account.Balances[currency] = balance + amount;

                if (account.Unsaved.TryGetValue(currency, out var waiting))
                {
                    waiting.Balance = balance + amount;
                    return BankResult.Ok;
                }

                var unsaved = account.Unsaved[currency] = new Unsaved { Balance = balance + amount };

                DatabaseManager.Shard.GetCurrentQueueWaitTime(_ =>
                {
                    long latest;

                    lock (sync)
                    {
                        latest = unsaved.Balance;

                        if (account.Unsaved.GetValueOrDefault(currency) == unsaved)
                            account.Unsaved.Remove(currency);
                    }

                    BankDatabase.SaveBalance(accountId, currency, latest);
                });
            }

            return BankResult.Ok;
        }

        /// <returns>null if the bank can't be read at the moment</returns>
        public static long? GetBalance(uint accountId, string currency)
        {
            lock (sync)
                return GetAccount(accountId)?.Balances.GetValueOrDefault(currency);
        }

        public static bool IsLocked(uint accountId)
        {
            lock (sync)
                return GetAccount(accountId)?.Locked ?? false;
        }

        public static void SetLocked(uint accountId, bool locked)
        {
            lock (sync)
            {
                BankDatabase.SetLocked(accountId, locked);

                // if it isn't in memory yet, it is read with the lock later
                if (accounts.TryGetValue(accountId, out var account))
                    account.Locked = locked;
            }

            foreach (var player in PlayerManager.GetAllOnline().Where(p => p.Character.AccountId == accountId))
                player.SendSpendableCoins();
        }

        /// <summary>
        /// The items that can be kept in the bank besides coins and trade notes, and the currency each belongs to
        /// </summary>
        public static IReadOnlyDictionary<uint, string> GetItems()
        {
            lock (sync)
            {
                try
                {
                    return items ??= BankDatabase.GetItems();
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "Could not read the items of the bank");
                    return new Dictionary<uint, string>();
                }
            }
        }

        /// <param name="currency">null takes the item off the list. What is in the bank stays there</param>
        public static void SetItem(uint weenieClassId, string currency)
        {
            lock (sync)
            {
                BankDatabase.SetItem(weenieClassId, currency);
                items = BankDatabase.GetItems();
            }
        }

        public static List<string> GetCurrencies() => GetItems().Values.Distinct().Order().Prepend(Radiance).Prepend(Luminance).Prepend(Pyreals).ToList();

        /// <summary>
        /// What the bank pays for some of a stack of peas. 0 if it doesn't buy the item
        /// </summary>
        public static long GetPeaPrice(WorldObject item, int amount)
        {
            // other items could be worn, or lose something when they become a number
            if (item.ItemType != ItemType.SpellComponents || !QuestCoins.Contains(QuestCoins.Parse(PropertyManager.GetString("bank_peas").Item), item.WeenieClassId))
                return 0;

            return GetPeaPrice((item.StackUnitValue ?? 0) * (long)amount, PropertyManager.GetDouble("bank_pea_rate").Item);
        }

        /// <summary>
        /// What a stack of peas is worth, rounded as in Vendor.GetBuyCost
        /// </summary>
        /// <param name="rate">1 is the full value</param>
        public static long GetPeaPrice(long value, double rate) => value > 0 && rate > 0 ? (long)Math.Floor(value * Math.Min(rate, 10) + 0.1) : 0;

        /// <summary>
        /// Finds a currency by its name, or by the start of it if no other starts the same.
        /// p, l and k are short for pyreals, luminance and legendarykeys, as on Infinite Leaftide.
        /// </summary>
        public static string FindCurrency(string text, IReadOnlyCollection<string> currencies)
        {
            text = text.ToLowerInvariant() switch { "p" => Pyreals, "l" => Luminance, "k" => "legendarykeys", var other => other };

            if (text.Length == 0)
                return null;

            if (currencies.Contains(text))
                return text;

            var found = currencies.Where(c => c.StartsWith(text)).ToList();

            return found.Count == 1 ? found[0] : null;
        }

        /// <summary>
        /// Reads a whole number above 0. It can be short, as in 10k, 1.5m, 2b or 3t.
        /// </summary>
        public static bool TryParseAmount(string text, out long amount)
        {
            amount = 0;
            text = text.Trim().ToLowerInvariant();

            var unit = text.Length == 0 ? 1m : text[^1] switch { 'k' => 1e3m, 'm' => 1e6m, 'b' => 1e9m, 't' => 1e12m, _ => 1m };

            if (unit != 1)
                text = text[..^1];

            // numbers this large would not fit, and this keeps the multiplication below within its limits
            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var number) || number > long.MaxValue / unit)
                return false;

            number *= unit;

            if (number < 1 || number != decimal.Truncate(number))
                return false;

            amount = (long)number;
            return true;
        }

        /// <returns>null if the database can't be read. The next call tries again</returns>
        private static Account GetAccount(uint accountId)
        {
            if (accounts.TryGetValue(accountId, out var account))
                return account;

            try
            {
                var (balances, locked) = BankDatabase.GetAccount(accountId);

                return accounts[accountId] = new Account { Balances = balances, Locked = locked };
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Could not read the bank of account {AccountId}", accountId);
                return null;
            }
        }
    }
}
