# The coin shop

**Kaito Shenzu** (4500010) stands in the Marketplace, between Rafiq al-Nadim and Edric Thornwell, and sells rare goods for Luminarch Coins. Coins in the [bank](BANK.md) count too.
A coin costs 4 MMDs at Rafiq's, which is a million pyreals.

| Goods | Class ids | Coins each |
|---|---|---|
| Foolproof salvage for weapon imbues, 11 kinds | 36619 to 36628, and 4500450 for Onyx | 250 |
| Foolproof salvage for armor imbues: Peridot, Yellow Topaz, Zircon | 36634 to 36636 | 100 |
| Full bags (100) of ordinary salvage of workmanship 10, 47 kinds: for weapons, casters, armor, jewelry, any item, and armatures | 20980 to 21080 | 5 |
| Large packs with room for 102 items, in brown, red, yellow, green, blue, black, purple, gray, white and teal | 4500440 to 4500449 | 10 |
| Infinite Ivory, Infinite Leather | 30092, 30093 | 50 |
| Limitless Lockpick | 30253 | 500 |
| Eternal Mana Charge | 30254 | 1,000 |
| Medicated Health, Stamina and Mana Kit | 30250, 30252, 30251 | 10 |
| Refreshing, Invigorating and Miraculous Elixir | 30107, 30109, 30108 | 10 |

Tools that replace something for good cost the most, and what only makes life easier, or gets used up, costs little. What foolproof salvage does in a crucible is in [TINKERING.md](TINKERING.md).

**The ordinary salvage can fail,** as if a player had collected it. It isn't sold for the 14 kinds that imbue a weapon or armor as foolproof salvage does, nor for materials without a use.

## Changing it

The vendor is `Content/sql/weenies/4500010 Kaito Shenzu.sql`.

- **Prices** are in string 45003 (`ShopPrices`): class ids, or ranges of them, and what each costs, such as `36619-36628=250,30254=100`. An item without a price there costs
  its value, as at any vendor.
- **Salvage** with a price there is sold in full bags of workmanship 10.
- **The goods** are in its create list. Give each a price, or a rare item may be sold for next to nothing.
- Any other vendor can have `ShopPrices` too. The item itself keeps its own value after it was bought.

Restart the server after a change. The website shows the same prices.
