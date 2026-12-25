# Vault

Each account has one vault for items, which all its characters share. The idea comes from Dreamweave's `/mule`, but the code is our own and much smaller.

## Commands for players

| Command | What it does |
|---|---|
| `/vault` | Calls the keeper of your vault and opens its window. Sell to it what you want to store, buy back what you want to have. It costs nothing |
| `/vault open <words>` | The same, but the window shows only some items |
| `/vault find [words]` | Lists items in the chat, with numbers |
| `/vault get 1 3` | Takes the first and the third item of that list |
| `/vault get <name>` | Takes the item with that name, if there is only one |
| `/vault put` | Stores the item you last examined |
| `/vault put <name>` | Stores everything in your packs with exactly that name |
| `/vault log` | The last 20 changes |

- **Words** can be part of the name, a spell or the armor set, in any order: `/vault find legendary strength sleeves`.
- **Only you** can use your keeper, but others see it. It leaves when you go more than 15 meters away or don't use it for 5 minutes.
- **The window** doesn't change when you use the other commands. Type `/vault` again to bring it up to date.
- **Stacks** count as one item. In the window you can take a part of a stack. `/vault get` takes all of it.
- **Not accepted:** attuned items, packs that aren't empty, items that only last for some time, and what you are wearing.
- **Not possible** during a trade, soon after a fight with another player, in the Proving Grounds, and for Olthoi.
- Vaults can't be shared with other accounts.

## Commands for admins

| Command | What it does |
|---|---|
| `/vaultadmin show <character> [: words]` | What is in the vault. The character can be offline |
| `/vaultadmin log <character>` | The last 20 changes, with the number of each item |
| `/vaultadmin lock <character>`, `unlock` | Closes and opens the vault of that account |
| `/vaultadmin slots <extra> <character>` | Adds slots for that account, on top of `vault_slots` |

## Settings

| Setting | Default | What it does |
|---|---|---|
| `vault_enabled` | true | FALSE closes all vaults. Nothing is lost |
| `vault_slots` | 500 | Room in each vault. With less, nothing is lost, but nothing more can be stored |
| `vault_takes_attuned` | false | TRUE also takes attuned items, so they can go to other characters of the account |
| `vault_keeper_weenie` | 718 | The vendor the keeper looks like |

Change them with `@modifybool` and `@modifylong`. They apply at once.

## How it works

- An item in the vault keeps its row in `biota`. The property `VaultAccount` (45000) says whose vault it is in, and it has no container. Both
  change in one save, so a crash can't copy or lose an item.
- Splitting a stack in the window is the exception, as everywhere in ACE. If the server crashes at that moment, the part taken out can be lost.
- The window shows copies that are never saved, because ACE deletes the wares of a vendor when the vendor leaves the world.
- `vault_account` holds locks and extra slots, `vault_log` every change.
- **ACE's cleanup** (`PurgeOrphanedBiotas` in Config.js, off by default) deletes items that are nowhere. We changed it to keep what is in a vault.
  **Never run the cleanup of an unchanged ACE on this database**, as it would delete everything in the vaults.

Code: `Vault.cs`, `Vaults.cs`, `Player_Vault.cs`, `VaultKeeper.cs`, `VaultCommands.cs`, `VaultDatabase.cs`.
