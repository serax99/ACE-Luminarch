using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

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
    public record MarketListing(uint Id, uint SellerAccountId, string Seller, uint ItemGuid, long Price, DateTime Created, ItemInfo Item)
    {
        /// <summary>
        /// Whether it is in the database. Before that, there may also be older changes to the item that wait to be saved.
        /// </summary>
        public volatile bool Saved;
    }

    /// <summary>
    /// Luminarch: market. See Luminarch/MARKET.md<para />
    /// What is for sale stays in the vault of its seller, but can't be taken out. A listing only starts and ends while the vault of its seller is locked.
    /// The website calls this from its own threads, and players from those of the world.
    /// </summary>
    public static class Market
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(Market));

        public const long MaxPrice = 1_000_000_000_000_000;

        private static readonly ConcurrentDictionary<uint, MarketListing> listings = new();
        private static readonly ConcurrentDictionary<uint, MarketListing> byItem = new();

        private static int lastId;

        public static bool IsOpen => PropertyManager.GetBool("market_enabled").Item && PropertyManager.GetBool("vault_enabled").Item;

        public static void Initialize()
        {
            var (rows, invalid, last) = MarketDatabase.Load();

            foreach (var row in rows)
                Add(new MarketListing(row.Id, row.SellerAccountId, row.Seller, row.ItemGuid, row.Price, DateTime.SpecifyKind(row.Created, DateTimeKind.Utc), JsonSerializer.Deserialize<ItemInfo>(row.Item)) { Saved = true });

            lastId = (int)last;

            if (invalid > 0)
                log.LogWarning("[MARKET] {Count} listings were closed, as their items aren't in the vaults of their sellers", invalid);
        }

        private static void Add(MarketListing listing)
        {
            listings[listing.Id] = listing;
            byItem[listing.ItemGuid] = listing;
        }

        private static void Remove(MarketListing listing)
        {
            listings.TryRemove(listing.Id, out _);
            byItem.TryRemove(listing.ItemGuid, out _);
        }

        public static MarketListing Get(uint id) => listings.GetValueOrDefault(id);

        /// <returns>The listing of an item, or null if it isn't for sale</returns>
        public static MarketListing GetByItem(uint itemGuid) => byItem.GetValueOrDefault(itemGuid);

        public static List<MarketListing> GetBySeller(uint accountId) => listings.Values.Where(l => l.SellerAccountId == accountId).OrderByDescending(l => l.Id).ToList();

        /// <param name="category">null for all</param>
        /// <param name="order">new, price or price-desc</param>
        public static List<MarketListing> Find(string words, string category = null, string order = "new", long maxPrice = long.MaxValue)
        {
            var found = listings.Values.Where(l => (string.IsNullOrEmpty(category) || l.Item.Category == category) && l.Price <= maxPrice && Vault.Matches(words, l.Item.Search));

            return (order switch
            {
                "price" => found.OrderBy(l => l.Price).ThenByDescending(l => l.Id),
                "price-desc" => found.OrderByDescending(l => l.Price).ThenByDescending(l => l.Id),
                _ => found.OrderByDescending(l => l.Id),
            }).ToList();
        }

        /// <returns>What to tell the player</returns>
        public static async Task<(bool Ok, string Text)> Sell(uint accountId, string character, uint itemGuid, long price)
        {
            if (!IsOpen)
                return (false, "The market is closed at the moment.");
            if (price < 1 || price > MaxPrice)
                return (false, $"The price can be from 1 to {MaxPrice:N0} pyreals.");

            var vault = await Vaults.Get(accountId).ConfigureAwait(false);

            lock (vault)
            {
                if (vault.Locked || Bank.IsLocked(accountId))
                    return (false, "Your vault or your bank is locked.");
                if (!vault.Items.TryGetValue(itemGuid, out var item))
                    return (false, "That isn't in your vault any more.");
                if (GetByItem(itemGuid) != null)
                    return (false, "That is for sale already.");
                if (item.IsAttunedOrContainsAttuned)
                    return (false, "You can't sell attuned items.");
                if (GetBySeller(accountId).Count >= PropertyManager.GetLong("market_max_listings").Item)
                    return (false, $"You can't have more than {PropertyManager.GetLong("market_max_listings").Item:N0} items for sale.");

                var info = ItemInfo.From(item);
                var listing = new MarketListing((uint)Interlocked.Increment(ref lastId), accountId, character, itemGuid, price, DateTime.UtcNow, info);

                Add(listing);

                Save($"add listing {listing.Id}", () =>
                {
                    MarketDatabase.Add(new MarketRow { Id = listing.Id, Status = "active", Created = listing.Created, SellerAccountId = accountId, Seller = character, ItemGuid = itemGuid, Price = price, Item = JsonSerializer.Serialize(info) });
                    listing.Saved = true;
                });

                return (true, $"{Describe(info)} is for sale now for {price:N0} pyreals, as number {listing.Id}.");
            }
        }

        /// <param name="accountId">Only this seller may do it. null is an admin</param>
        public static async Task<(bool Ok, string Text)> Cancel(uint? accountId, uint id)
        {
            var listing = Get(id);

            if (listing == null || accountId != null && listing.SellerAccountId != accountId)
                return (false, $"Nothing{(accountId != null ? " of yours" : "")} is for sale with the number {id}.");

            var vault = await Vaults.Get(listing.SellerAccountId).ConfigureAwait(false);

            lock (vault)
            {
                if (Get(id) != listing)
                    return (false, "That was sold or taken off the market just now.");

                Remove(listing);
                Save($"cancel listing {id}", () => MarketDatabase.Cancel(id));
            }

            return (true, $"{Describe(listing.Item)} isn't for sale any more. It is in the vault of {listing.Seller}'s account.");
        }

        /// <param name="price">What the buyer was shown</param>
        public static async Task<(bool Ok, string Text)> Buy(uint accountId, string character, uint id, long price)
        {
            if (!IsOpen)
                return (false, "The market is closed at the moment.");

            var listing = Get(id);

            if (listing == null)
                return (false, "That isn't for sale any more.");
            if (listing.SellerAccountId == accountId)
                return (false, "That is yours already.");
            if (listing.Price != price)
                return (false, "The price has changed.");

            var from = await Vaults.Get(listing.SellerAccountId).ConfigureAwait(false);
            var to = await Vaults.Get(accountId).ConfigureAwait(false);

            // always in the same order, so that two players who buy from each other can't wait for each other
            lock (from.AccountId < to.AccountId ? from : to)
            lock (from.AccountId < to.AccountId ? to : from)
            {
                if (Get(id) != listing)
                    return (false, "That isn't for sale any more.");
                if (!listing.Saved || from.Locked || !from.Items.TryGetValue(listing.ItemGuid, out var item))
                    return (false, "That can't be bought at the moment. Try again later.");
                if (to.Locked)
                    return (false, "Your vault is locked.");
                if (to.Items.Count >= to.Slots)
                    return (false, "Your vault is full.");

                var fee = GetFee(price, PropertyManager.GetDouble("market_fee").Item);
                var changes = new List<BankChange> { new(accountId, Bank.Pyreals, -price, $"market {id}") };

                if (price > fee)
                    changes.Add(new(from.AccountId, Bank.Pyreals, price - fee, $"market {id}"));

                var result = Bank.Apply("market", character, context => MarketDatabase.Sell(context, id, item.Guid.Full, from.AccountId, accountId, character, fee), changes.ToArray());

                if (result != BankResult.Ok)
                    return (false, result switch
                    {
                        BankResult.TooLittle => $"You have only {Bank.GetBalance(accountId, Bank.Pyreals) ?? 0:N0} pyreals in the bank.",
                        BankResult.Locked => "Your bank or the bank of the seller is locked.",
                        BankResult.TooMuch => "The bank of the seller is full.",
                        _ => "The bank is closed at the moment.",
                    });

                // nothing else saves an item that is for sale, so the database can't know this before the money has moved
                item.SetProperty(PropertyInstanceId.VaultAccount, accountId);
                from.Items.Remove(item.Guid.Full);
                to.Items.Add(item.Guid.Full, item);
                Remove(listing);

                VaultLogEntry Entry(uint account, string who, string kind) => new(account, who, kind, item.Guid.Full, item.WeenieClassId, item.NameWithMaterial, item.StackSize ?? 1);
                Vaults.AddLog([Entry(from.AccountId, listing.Seller, "sold"), Entry(accountId, character, "bought")]);

                foreach (var seller in PlayerManager.GetAllOnline().Where(p => p.Character.AccountId == from.AccountId))
                    seller.Session?.Network.EnqueueSend(new GameMessageSystemChat($"Your {Describe(listing.Item)} was sold on the market. {price - fee:N0} pyreals are in your bank.", ChatMessageType.Broadcast));

                return (true, $"You have bought {Describe(listing.Item)} for {price:N0} pyreals. It is in your vault.");
            }
        }

        /// <summary>
        /// The part of the price that the seller doesn't get
        /// </summary>
        public static long GetFee(long price, double rate)
        {
            return double.IsNaN(rate) ? 0 : (long)((decimal)Math.Clamp(rate, 0, 1) * price);
        }

        public static string Describe(ItemInfo item) => item.Amount > 1 ? $"{item.Amount:N0} {item.Name}" : item.Name;

        /// <summary>
        /// Runs on ACE's thread for the shard, after everything that was to be saved before
        /// </summary>
        private static void Save(string what, Action action)
        {
            DatabaseManager.Shard.GetCurrentQueueWaitTime(_ =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "[MARKET] Couldn't {What}", what);
                }
            });
        }
    }
}
