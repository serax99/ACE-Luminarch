using System;
using System.Collections.Generic;

using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;

namespace ACE.Server.WorldObjects
{
    // Luminarch: coin shop. See Luminarch/COIN-SHOP.md
    partial class Vendor
    {
        private Dictionary<uint, int> shopPrices;

        /// <summary>
        /// What this vendor asks for an item that has a price of its own here, or null if its value counts
        /// </summary>
        private int? GetShopPrice(WorldObject item)
        {
            shopPrices ??= ParseShopPrices(GetProperty(PropertyString.ShopPrices));

            return shopPrices.TryGetValue(item.WeenieClassId, out var price) ? (int)Math.Min(int.MaxValue, (long)price * (item.StackSize ?? 1)) : null;
        }

        /// <summary>
        /// Salvage with a price of its own is sold in full bags of workmanship 10. In the world's data a bag is empty
        /// </summary>
        private void FillSalvage(WorldObject item)
        {
            if (item.ItemType != ItemType.TinkeringMaterial || item.MaterialType == null || item.Structure > 0 || GetShopPrice(item) == null)
                return;

            item.Structure = item.MaxStructure;
            item.NumItemsInMaterial = 10;
            item.ItemWorkmanship = 100;
        }

        /// <summary>
        /// Reads "36619-36628=250,30254=100": class ids, or ranges of them, and what each costs. Parts that can't be read are left out
        /// </summary>
        public static Dictionary<uint, int> ParseShopPrices(string text)
        {
            var prices = new Dictionary<uint, int>();

            foreach (var part in (text ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var sides = part.Split('=');
                var range = sides[0].Split('-');

                if (sides.Length != 2 || range.Length > 2 || !int.TryParse(sides[1], out var price) || price < 1 || !uint.TryParse(range[0], out var first) || !uint.TryParse(range[^1], out var last) || last < first || last - first > 1000)
                    continue;

                for (var id = first; id <= last; id++)
                    prices[id] = price;
            }

            return prices;
        }
    }
}
