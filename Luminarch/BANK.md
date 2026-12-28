# Bank

Each account has one bank, which all its characters share. The commands come from Infinite Leaftide, the shared account from Dreamweave.

## Commands for players

`/b` is short for `/bank`. Amounts can be short: `10k`, `1.5m`, `2b`.

| Command | Short | What it does |
|---|---|---|
| `/bank` | `/b` | Shows what is in the bank |
| `/bank deposit` | `/b d` | Puts in all coins, trade notes, scarab peas, luminance and bank items |
| `/bank deposit pyreals [amount]` | `/b d p` | Coins only. The same for `luminance` (`l`), `legendarykeys` (`k`) and others |
| `/bank deposit notes` | `/b d n` | Trade notes only. They become pyreals |
| `/bank deposit peas` | `/b d peas` | Scarab peas only. They become pyreals too |
| `/bank sales off` | `/b s off` | This character gets coins from vendors. With `on`, it goes into the bank |
| `/bank withdraw pyreals <amount>` | `/b w p` | Takes out coins, and the same for the others |
| `/bank withdraw notes <value> [count]` | `/b w n` | Takes out trade notes: `/b w n 250k 4` |
| `/bank transfer <currency> <amount> <character>` | `/b t` | Sends it to the bank of another player, who can be offline |

- **Vendors** take the pyreals you have no coins for from the bank. The client shows coins and bank together.
- **Vendors that charge in trade notes**, such as MMDs, take the notes you carry first, then the value of each missing note from the bank. A vendor
  that charges in another item the bank takes does the same, unless the item has several uses.
- **What vendors pay** goes straight into the bank, so it needs no room in the packs. Players who want coins turn it off with `/b s off`, for each character.
  They also get coins while their bank is locked.
- **Scarab peas** (Lead, Iron, Copper, Silver, Gold and Pyreal) are sold to the bank by `/b d`, for their full value. That is what the shaman in our marketplace pays.
  Most vendors pay 90%. None sells them below their value, so buying them for the bank gains nothing. Peas can't be taken out again, so players who want to split them should do that first.
  For the achievement, peas count when they are looted, not here.
- **Death** only takes carried coins, never what is in the bank.
- **Luminance goes straight into the bank,** without a limit, and is paid from there: by `/aug`, `/enl` and the NPCs of the original game. Characters stay at 0.
  - A character must still unlock luminance as in the original game before it earns any.
  - What a character still carries from before moves into the bank a few seconds after login.
  - The client only shows what a character carries, so `/bank` is the place to look.
  - It can be taken out by a character that can hold it, up to its limit, but moves back at the next login.
  - While the bank is locked, characters carry what they earn, up to their limit.
- **Notes** are worth their face value both ways. Vendors sell them for 15% more, so the bank is cheaper.
- The bank can't be used during a trade.

## Commands for admins

| Command | What it does |
|---|---|
| `/bankadmin show <character>` | Shows the bank of the character's account |
| `/bankadmin log <character>` | Shows its last 20 changes |
| `/bankadmin lock <character>`, `unlock` | Closes the bank of that account: nothing goes in or out |
| `/bankadmin give <currency> <amount> <character>`, `take` | Changes a balance |
| `/bankadmin items` | Shows which items the bank takes |
| `/bankadmin item <weenie class id> <currency>` | Lets the bank take an item. A new name makes a new currency |
| `/bankadmin item <weenie class id> none` | Takes it off the list. What is in the bank stays there |

| Setting | Default | What it does |
|---|---|---|
| `bank_pays_vendors` | true | Vendors take what is missing from the bank |
| `bank_transfers` | true | Players can send to each other |
| `vendors_pay_bank` | true | What vendors pay goes into the bank. With false, always coins |
| `luminance_to_bank` | true | All luminance goes straight into the bank. With false, characters carry it up to their limit, as in the original game |

| `bank_pea_rate` | 1 | What the bank pays for peas. 1 is their full value. Don't go above, or players can buy them from vendors and sell them to the bank |
| `bank_peas` | `8326-8331` | Which peas `/b d` sells: weenie class ids and ranges, without spaces. Only spell components work |

Change them with `@modifybool`, `@modifydouble` and `@modifystring`.

## Items

At first the bank takes the aged legendary key (48746) and the durable one (51954), which open the same chests. An item with uses counts once for
each use left, and is only handed out with all its uses. So 13 keys come out as one durable key and three aged ones.

- Only give two items the same currency if they are worth the same, because one can be put in and the other taken out.
- The bank only keeps a number. An item that players can change, such as armor, would lose its changes.
- Attuned items can be banked, which shares them with the account's other characters, but not sent to other players.

## Code

`Bank` holds the balances in memory and is the only thing that changes them. The market will use `Bank.Apply` too. It makes several changes at once or none, and
writes each to the table `bank_log`. Luminance from kills is the exception: it uses `Bank.Earn`, which isn't logged, as it would fill the log. The other tables are `bank_balance`, `bank_lock` and `bank_item`, all in the shard database. **Don't change
`bank_balance` by hand while the server runs**, as it would be overwritten. `bank_log` is never emptied, so delete old rows if it gets too big.

`Bank`, `BankDatabase`, `BankCommands`, `Player_Bank`, `Player_LuminanceBank` and `BankTests` are ours. The edits to ACE's files are marked `// Luminarch: bank`. One of
them makes `Vendor` refuse a purchase above 2,147,483,647: ACE adds up prices in a number that starts again from 0 above 4.29 billion, so a huge
purchase of trade notes could cost almost nothing.
