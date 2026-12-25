using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;
using ACE.Entity.Enum.Properties;

namespace ACE.Database
{
    public class MarketRow
    {
        public uint Id { get; set; }
        public string Status { get; set; }
        public DateTime Created { get; set; }
        public DateTime? Closed { get; set; }
        public uint SellerAccountId { get; set; }
        public string Seller { get; set; }
        public uint ItemGuid { get; set; }
        public long Price { get; set; }
        public long Fee { get; set; }
        public uint? BuyerAccountId { get; set; }
        public string Buyer { get; set; }
        public string Item { get; set; }
    }

    /// <summary>
    /// Luminarch: market. The table is added by Database/Updates/Shard/2026-12-25-08-Luminarch-Market.sql<para />
    /// Only ACE.Server.Managers.Market may use this, as it keeps the active listings in memory.
    /// </summary>
    public static class MarketDatabase
    {
        private const string Columns = "id AS Id, status AS Status, created AS Created, closed AS Closed, seller_account_id AS SellerAccountId, seller AS Seller, item_guid AS ItemGuid, price AS Price, fee AS Fee, buyer_account_id AS BuyerAccountId, buyer AS Buyer, item AS Item";

        /// <summary>
        /// Closes the listings whose item isn't in the vault of the seller any more, and returns the others
        /// </summary>
        public static (List<MarketRow> Active, int Invalid, uint LastId) Load()
        {
            using var context = new ShardDbContext();

            var type = (ushort)PropertyInstanceId.VaultAccount;
            var invalid = context.Database.ExecuteSql($"UPDATE market_listing m LEFT JOIN biota_properties_i_i_d i ON i.object_Id = m.item_guid AND i.type = {type} AND i.value = m.seller_account_id SET m.status = 'invalid', m.closed = UTC_TIMESTAMP() WHERE m.status = 'active' AND i.object_Id IS NULL");
            var active = context.Database.SqlQueryRaw<MarketRow>("SELECT " + Columns + " FROM market_listing WHERE status = 'active'").ToList();
            var last = context.Database.SqlQuery<uint>($"SELECT CAST(COALESCE(MAX(id), 0) AS UNSIGNED) AS Value FROM market_listing").ToList();

            return (active, invalid, last[0]);
        }

        public static void Add(MarketRow r)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT INTO market_listing (id, status, created, seller_account_id, seller, item_guid, price, item) VALUES ({r.Id}, {r.Status}, {r.Created}, {r.SellerAccountId}, {r.Seller}, {r.ItemGuid}, {r.Price}, {r.Item})");
        }

        public static void Cancel(uint id)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"UPDATE market_listing SET status = 'cancelled', closed = UTC_TIMESTAMP() WHERE id = {id}");
        }

        /// <summary>
        /// Moves the item to the vault of the buyer and closes the listing, as a part of the transaction that moves the money
        /// </summary>
        public static void Sell(ShardDbContext context, uint id, uint itemGuid, uint sellerAccountId, uint buyerAccountId, string buyer, long fee)
        {
            var type = (ushort)PropertyInstanceId.VaultAccount;

            var moved = context.Database.ExecuteSql($"UPDATE biota_properties_i_i_d SET value = {buyerAccountId} WHERE object_Id = {itemGuid} AND type = {type} AND value = {sellerAccountId}");
            var closed = context.Database.ExecuteSql($"UPDATE market_listing SET status = 'sold', closed = UTC_TIMESTAMP(), buyer_account_id = {buyerAccountId}, buyer = {buyer}, fee = {fee} WHERE id = {id} AND status = 'active'");

            if (moved != 1 || closed != 1)
                throw new InvalidOperationException($"Listing {id} isn't in the database as expected (item {moved}, listing {closed})");
        }

        /// <returns>The last sales and purchases of an account, newest first</returns>
        public static List<MarketRow> GetHistory(uint accountId, int count)
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQueryRaw<MarketRow>("SELECT " + Columns + " FROM market_listing WHERE status <> 'active' AND (seller_account_id = {0} OR buyer_account_id = {0}) ORDER BY closed DESC, id DESC LIMIT {1}", accountId, count).ToList();
        }
    }
}
