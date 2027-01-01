# The coin shop

**Kaito Shenzu** (4500010) stands in the Marketplace, between Rafiq al-Nadim and Edric Thornwell, and sells rare goods for Luminarch Coins. Coins in the [bank](BANK.md) count too.
A coin costs 4 MMDs at Rafiq's, which is a million pyreals.

| Goods | Class ids | Coins each |
|---|---|---|
| Foolproof salvage for weapon imbues, 10 kinds | 36619 to 36628 | 250 |
| Foolproof salvage for armor imbues: Peridot, Yellow Topaz, Zircon | 36634 to 36636 | 100 |
| Large packs with room for 102 items, in brown, red, yellow, green, blue, black, purple, gray, white and teal | 4500440 to 4500449 | 50 |
| Infinite Ivory, Infinite Leather, Limitless Lockpick | 30092, 30093, 30253 | 50 |
| Eternal Mana Charge | 30254 | 100 |
| Medicated Health, Stamina and Mana Kit | 30250, 30252, 30251 | 100 |
| Refreshing, Invigorating and Miraculous Elixir | 30107, 30109, 30108 | 100 |

**These are starting prices.** What foolproof salvage does in a crucible is in [TINKERING.md](TINKERING.md).

## Changing it

The vendor is `Content/sql/weenies/4500010 Kaito Shenzu.sql`.

- **Prices** are in string 45003 (`ShopPrices`): class ids, or ranges of them, and what each costs, such as `36619-36628=250,30254=100`. An item without a price there costs
  its value, as at any vendor.
- **The goods** are in its create list. Give each a price, or a rare item may be sold for next to nothing.
- Any other vendor can have `ShopPrices` too. The item itself keeps its own value after it was bought.

Restart the server after a change. The website shows the same prices.
