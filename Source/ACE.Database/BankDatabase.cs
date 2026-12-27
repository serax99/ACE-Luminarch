using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;

namespace ACE.Database
{
    /// <summary>
    /// One change to a balance. Balance is what the account has after it.
    /// </summary>
    public record BankLogEntry(uint AccountId, string Character, string Kind, string Currency, long Change, long Balance, string Detail, DateTime Time = default);

    /// <summary>
    /// Luminarch: bank. The tables are added by Database/Updates/Shard/2026-12-25-03-Luminarch-Bank.sql<para />
    /// Only ACE.Server.Managers.Bank may use this, as it keeps the balances in memory.
    /// </summary>
    public static class BankDatabase
    {
        private class BalanceRow
        {
            public string Currency { get; set; }
            public long Amount { get; set; }
        }

        private class ItemRow
        {
            public uint WeenieClassId { get; set; }
            public string Currency { get; set; }
        }

        private class LogRow
        {
            public string Who { get; set; }
            public string Kind { get; set; }
            public string Currency { get; set; }
            public long Delta { get; set; }
            public long Balance { get; set; }
            public string Detail { get; set; }
            public DateTime Time { get; set; }
        }

        public static (Dictionary<string, long> Balances, bool Locked) GetAccount(uint accountId)
        {
            using var context = new ShardDbContext();

            var balances = context.Database.SqlQuery<BalanceRow>($"SELECT currency AS Currency, amount AS Amount FROM bank_balance WHERE account_id = {accountId}")
                .ToList().ToDictionary(r => r.Currency, r => r.Amount);
            var locks = context.Database.SqlQuery<long>($"SELECT COUNT(*) AS Value FROM bank_lock WHERE account_id = {accountId}").ToList();

            return (balances, locks[0] > 0);
        }

        /// <summary>
        /// Saves the new balances and their log entries, all or none
        /// </summary>
        /// <param name="also">Runs in the same transaction</param>
        public static void Save(IReadOnlyList<BankLogEntry> entries, Action<ShardDbContext> also = null)
        {
            using var context = new ShardDbContext();

            context.Database.CreateExecutionStrategy().Execute(() =>
            {
                using var transaction = context.Database.BeginTransaction();

                foreach (var e in entries)
                {
                    context.Database.ExecuteSql($"INSERT INTO bank_balance (account_id, currency, amount) VALUES ({e.AccountId}, {e.Currency}, {e.Balance}) ON DUPLICATE KEY UPDATE amount = VALUES(amount)");
                    context.Database.ExecuteSql($"INSERT INTO bank_log (account_id, `character`, kind, currency, `change`, balance, detail) VALUES ({e.AccountId}, {e.Character}, {e.Kind}, {e.Currency}, {e.Change}, {e.Balance}, {e.Detail})");
                }

                also?.Invoke(context);

                transaction.Commit();
            });
        }

        /// <summary>
        /// Saves only the balance, without a log entry
        /// </summary>
        public static void SaveBalance(uint accountId, string currency, long amount)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT INTO bank_balance (account_id, currency, amount) VALUES ({accountId}, {currency}, {amount}) ON DUPLICATE KEY UPDATE amount = VALUES(amount)");
        }

        public static void SetLocked(uint accountId, bool locked)
        {
            using var context = new ShardDbContext();

            if (locked)
                context.Database.ExecuteSql($"INSERT IGNORE INTO bank_lock (account_id) VALUES ({accountId})");
            else
                context.Database.ExecuteSql($"DELETE FROM bank_lock WHERE account_id = {accountId}");
        }

        /// <returns>The last changes to the account, newest first</returns>
        public static List<BankLogEntry> GetLog(uint accountId, int count)
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<LogRow>($"SELECT `character` AS Who, kind AS Kind, currency AS Currency, `change` AS Delta, balance AS Balance, detail AS Detail, `time` AS Time FROM bank_log WHERE account_id = {accountId} ORDER BY id DESC LIMIT {count}")
                .ToList().Select(r => new BankLogEntry(accountId, r.Who, r.Kind, r.Currency, r.Delta, r.Balance, r.Detail, r.Time)).ToList();
        }

        public static Dictionary<uint, string> GetItems()
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<ItemRow>($"SELECT weenie_class_id AS WeenieClassId, currency AS Currency FROM bank_item").ToList().ToDictionary(r => r.WeenieClassId, r => r.Currency);
        }

        /// <param name="currency">null takes the item off the list</param>
        public static void SetItem(uint weenieClassId, string currency)
        {
            using var context = new ShardDbContext();

            if (currency != null)
                context.Database.ExecuteSql($"INSERT INTO bank_item (weenie_class_id, currency) VALUES ({weenieClassId}, {currency}) ON DUPLICATE KEY UPDATE currency = VALUES(currency)");
            else
                context.Database.ExecuteSql($"DELETE FROM bank_item WHERE weenie_class_id = {weenieClassId}");
        }
    }
}
