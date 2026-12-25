using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Factories;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: vault. Loads the vaults, and keeps those that are in use in memory.<para />
    /// The database is behind by what waits to be saved, so a vault is only dropped long after its last use.
    /// </summary>
    public static class Vaults
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(Vaults));

        private static readonly TimeSpan keepTime = TimeSpan.FromMinutes(30);

        private class Entry
        {
            public Task<Vault> Vault;
            public DateTime LastUsed;
        }

        private static readonly Dictionary<uint, Entry> entries = new();

        /// <summary>
        /// Loads the vault in the background if needed. The task fails if the database does.
        /// </summary>
        public static Task<Vault> Get(uint accountId)
        {
            lock (entries)
            {
                var now = DateTime.UtcNow;

                foreach (var old in entries.Where(e => e.Key != accountId && e.Value.Vault.IsCompleted && now - e.Value.LastUsed > keepTime).ToList())
                    entries.Remove(old.Key);

                if (!entries.TryGetValue(accountId, out var entry) || entry.Vault.IsFaulted)
                    entries[accountId] = entry = new Entry { Vault = Task.Run(() => Load(accountId)) };

                entry.LastUsed = now;

                return entry.Vault;
            }
        }

        private static Vault Load(uint accountId)
        {
            try
            {
                var (extraSlots, locked) = VaultDatabase.GetAccount(accountId);
                var items = new List<WorldObject>();

                foreach (var biota in VaultDatabase.GetItems(accountId))
                {
                    var item = WorldObjectFactory.CreateWorldObject(biota);

                    // both are always saved together, so this would be a mistake in the code, or somebody has changed the database
                    if (item.ContainerId != null || item.WielderId != null)
                        log.LogError("[VAULT] {Name} (0x{Guid}) is in the vault of account {AccountId} and also somewhere else. It is left out of the vault", item.Name, item.Guid, accountId);
                    else
                    {
                        // it can be older in the cache of ACE than in the database, if the market has moved it
                        item.SetProperty(PropertyInstanceId.VaultAccount, accountId);
                        items.Add(item);
                    }
                }

                return new Vault(accountId, items, extraSlots, locked);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[VAULT] Couldn't load the vault of account {AccountId}", accountId);
                throw;
            }
        }

        /// <summary>
        /// Writes the log in the background. A lost entry isn't worth stopping the player for.
        /// </summary>
        public static void AddLog(IReadOnlyList<VaultLogEntry> added)
        {
            if (added.Count == 0)
                return;

            Task.Run(() =>
            {
                try
                {
                    VaultDatabase.AddLog(added);
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "[VAULT] Couldn't write to the log: {Entries}", string.Join("; ", added));
                }
            });
        }

        /// <summary>
        /// A copy of an item to look at, which is never saved. It has a guid of its own.
        /// </summary>
        public static WorldObject CreateDisplayCopy(WorldObject item, uint containerGuid)
        {
            var biota = Database.Adapter.BiotaConverter.ConvertToEntityBiota(Database.Adapter.BiotaConverter.ConvertFromEntityBiota(item.Biota));

            biota.Id = VariationGuids.Next().Full;

            var copy = WorldObjectFactory.CreateWorldObject(biota);

            copy.RemoveProperty(PropertyInstanceId.VaultAccount);
            copy.ContainerId = containerGuid;
            copy.CalculateObjDesc();

            return copy;
        }
    }
}
