using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;
using ACE.Entity.Enum.Properties;

namespace ACE.Database
{
    public record VaultLogEntry(uint AccountId, string Character, string Kind, uint ItemGuid, uint WeenieClassId, string ItemName, int Amount, DateTime Time = default);

    /// <summary>
    /// Luminarch: vault. The tables are added by Database/Updates/Shard/2026-12-25-07-Luminarch-Vault.sql<para />
    /// Only ACE.Server.Managers.Vaults may use this, as it keeps the vaults in memory.
    /// </summary>
    public static class VaultDatabase
    {
        private class AccountRow
        {
            public int ExtraSlots { get; set; }
            public bool Locked { get; set; }
        }

        private class LogRow
        {
            public string Who { get; set; }
            public string Kind { get; set; }
            public uint ItemGuid { get; set; }
            public uint WeenieClassId { get; set; }
            public string ItemName { get; set; }
            public int Amount { get; set; }
            public DateTime Time { get; set; }
        }

        public static List<Biota> GetItems(uint accountId)
        {
            using var context = new ShardDbContext();

            var ids = context.BiotaPropertiesIID.AsNoTracking()
                .Where(i => i.Type == (ushort)PropertyInstanceId.VaultAccount && i.Value == accountId)
                .Select(i => i.ObjectId).ToList();

            return ids.Select(id => DatabaseManager.Shard.BaseDatabase.GetBiota(id)).Where(b => b != null).ToList();
        }

        public static (int ExtraSlots, bool Locked) GetAccount(uint accountId)
        {
            using var context = new ShardDbContext();

            var row = context.Database.SqlQuery<AccountRow>($"SELECT extra_slots AS ExtraSlots, locked AS Locked FROM vault_account WHERE account_id = {accountId}").ToList().FirstOrDefault();

            return (row?.ExtraSlots ?? 0, row?.Locked ?? false);
        }

        public static void SaveAccount(uint accountId, int extraSlots, bool locked)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT INTO vault_account (account_id, extra_slots, locked) VALUES ({accountId}, {extraSlots}, {locked}) ON DUPLICATE KEY UPDATE extra_slots = VALUES(extra_slots), locked = VALUES(locked)");
        }

        public static void AddLog(IReadOnlyList<VaultLogEntry> entries)
        {
            using var context = new ShardDbContext();

            context.Database.CreateExecutionStrategy().Execute(() =>
            {
                using var transaction = context.Database.BeginTransaction();

                foreach (var e in entries)
                    context.Database.ExecuteSql($"INSERT INTO vault_log (account_id, `character`, kind, item_guid, weenie_class_id, item_name, amount) VALUES ({e.AccountId}, {e.Character}, {e.Kind}, {e.ItemGuid}, {e.WeenieClassId}, {e.ItemName}, {e.Amount})");

                transaction.Commit();
            });
        }

        /// <returns>The last entries of the account, newest first</returns>
        public static List<VaultLogEntry> GetLog(uint accountId, int count)
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<LogRow>($"SELECT `character` AS Who, kind AS Kind, item_guid AS ItemGuid, weenie_class_id AS WeenieClassId, item_name AS ItemName, amount AS Amount, `time` AS Time FROM vault_log WHERE account_id = {accountId} ORDER BY id DESC LIMIT {count}")
                .ToList().Select(r => new VaultLogEntry(accountId, r.Who, r.Kind, r.ItemGuid, r.WeenieClassId, r.ItemName, r.Amount, r.Time)).ToList();
        }
    }
}
