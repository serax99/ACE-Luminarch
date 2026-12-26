# Suit builder

Finds the best armor, clothing and jewelry a character can wear, on the [website](WEBSITE.md) under **Suit builder**. It chooses among what all
characters of the account have on them, their [vault](VAULT.md) and, if the player likes, the [market](MARKET.md). The idea comes from
Mag-SuitBuilder and Dreamweave, but the code is our own.

## For players

1. Sign in with the code from `/weblogin`, and open **Suit builder**.
2. Choose the character, the sets with the number of pieces, and the spells you want.
3. Press **Find suits**. You get up to five suits, the best one first, and see where each piece is.
4. **Keep** or **Avoid** a piece, and search again. The browser remembers this.
5. Buy missing pieces right there, then press **Send to the game**.

| Command | What it does |
|---|---|
| `/suit` | Shows these commands |
| `/suit list` | Shows the pieces of the suit you have sent, and where each one is now |
| `/suit pull` | Takes its pieces out of your vault |

- **Only what this character can wear** checks everything while the character is online. If it is offline, only level and heritage are checked.
- **Armor may be reduced with tailoring tools** also uses a part of larger pieces. The list says which tool that takes.
- **Attuned items** of other characters are left out.
- **Pieces that are for sale** stay in the vault, and those another character has stay there. `/suit list` shows both.
- A suit you have sent is forgotten when the server restarts.

## For admins

`@modifybool suit_builder_enabled false` closes it. It never changes, moves or reserves an item: buying and `/suit pull` follow the rules of the
market and the vault.

## What is best

Set pieces come first, then the sum of the rest. **After the sets, prefer** decides what counts most:

| Prefer | Each spell: minor, major, epic, legendary | 100 armor level on one part of the body | Each point of a rating |
|---|---|---|---|
| Spells | 40, 100, 200, 350 | 10 | 10 |
| Armor level | 12, 30, 60, 105 | 100 | 10 |
| Ratings | 12, 30, 60, 105 | 10 | 120 |

The same spell only counts once, at its highest level. Between two that are nearly equal, it prefers the one you don't have to buy.

## How it works

- **The search runs in the browser** of the player (`lib/suit/search.ts` in `luminarch-site`), so it costs the server nothing. The server only sends the list of items.
- It usually finds the best suit that is possible, and says so. With tailoring or very many items, it says that a slightly better one may exist.
  With thousands of items it takes about 20 seconds.
- Two pieces clash if they cover the same part of the body, as when the game itself puts them on.
- `SUIT_CASES=700 npx vitest run lib/suit` in `luminarch-site` compares the search with trying every combination. Run it after changing the search.
- The old page here has the same search in `suitsearch.js`, with `node Luminarch/suit-search-test.js` as its test.

Not included: weapons, shields and aetheria, the bonus of cloak sets, limits on the total price, and items put up for sale before the suit builder
was installed.

Code: `Suits.cs`, `Gear.cs`, `SuitCommands.cs`, and in `luminarch-site` the folders `lib/suit` and `components/suit`.
