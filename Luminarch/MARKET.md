# Market

Players sell items to each other for pyreals, in the game with `/market` or on the [website](WEBSITE.md). Buyer and seller don't have to be online
at the same time. The idea comes from Dreamweave, but the code is our own.

Items come from the [vault](VAULT.md) of the seller and go to the vault of the buyer. Pyreals go from [bank](BANK.md) to bank.

## Commands for players

| Command | What it does |
|---|---|
| `/market` | How many items are for sale, and the commands |
| `/market find <words>` | Searches names, spells, sets and properties. Every item has a number |
| `/market look <number>` | The properties and spells of an item |
| `/market buy <number>` | Buys it, after a question |
| `/market sell <name> <price>` | Puts an item of your vault up for sale: `/market sell broad sword 10k` |
| `/market sell <number> <price>` | The same, with the number of the item in your last `/vault find` |
| `/market mine` | What you have for sale |
| `/market cancel <number>` | Takes it off the market |
| `/weblogin` | A code to sign in to the website |

- **What is for sale** stays in your vault and takes up its slot, but you can't take it out before you cancel.
- **A stack** is sold as a whole, and the price is for all of it.
- **Attuned items** can't be sold, even if the vault takes them.
- **The seller** gets a message if online. The history is on the website.

## Commands for admins

| Command | What it does |
|---|---|
| `/marketadmin show <character>` | What the account has for sale, and its last 20 sales and purchases |
| `/marketadmin remove <number>` | Takes an item off the market. It stays in the seller's vault |
| `/marketadmin signout <character>` | Ends all visits of the account to the website |

Locking the vault or the bank of an account also stops it from buying and selling.

## Settings

| Setting | Default | What it does |
|---|---|---|
| `market_enabled` | true | FALSE closes the market. What is for sale stays listed |
| `market_max_listings` | 100 | How many items each account can have for sale |
| `market_fee` | 0.05 | The part of the price that nobody gets. 0.05 is 5% |

They apply at once.

## How it works

- A sale is one transaction in the database: both balances, the owner of the item and the listing change together, or nothing does. After a crash,
  the last sales may be undone as a whole, but no money or item is lost or copied.
- `market_listing` has everything that is or was for sale, with a copy of the item's properties. `bank_log` and `vault_log` show each sale too.
- When the server starts, it closes listings whose item isn't in the seller's vault any more.

Not included: orders to buy, bids, prices in anything but pyreals, and selling a part of a stack.

Code: `Market.cs`, `ItemInfo.cs`, `MarketCommands.cs`, `MarketDatabase.cs`.
