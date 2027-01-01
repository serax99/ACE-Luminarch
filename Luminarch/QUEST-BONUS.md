# Quest bonus

Doing many different quests makes all characters of an account earn more experience and luminance. The idea comes from Infinite Leaftide.

## How it works

[quest-points.json](Content/quest-points.json) lists the quests, their steps and what those are worth. When a character does a step for the first
time, the whole account gets its points.

| Type of step | Points |
|---|---|
| `pickup`, `chest`, `start`, `area` | 1 |
| `kill-task`: accepting it | 1 |
| `boss`, `turn-in` | 2 |
| `completion` | 5 |
| `timer`: repeat timers and failures | 0 |

- **Once per account.** Doing a step again gives nothing, on the same character or another one. Points are never lost, not even when ACE
  erases the quest.
- **Highest only.** When one action always gives several flags, only the one worth most pays.
- **Turn-ins** that ACE has no flag for count when that NPC takes that item and rewards it. Giving the item to anyone else gives nothing.
- **Pickups** that ACE has no flag for count only from the item's own place, a chest or a monster. An item from another player, or one that
  was dropped, gives nothing.
- **Quests without a flag for finishing them** pay the 5 points when all their required steps are done.
- **One quest pays the 5 points once.** Errands and puzzles inside it pay 2. Separate tasks that share a name, such as the Monthly Game Hunter's, still pay 5 each.
- **Some groups are not quests.** "Small Tasks", "Boss Trophies", "Message Shards", "Treasure Chests", "Olthoi Invasion", "Fishing", "Society Keeps and Stores" and "Temple of Enlightenment" hold flags that belong to no quest, such as Monroe's stipend. They pay their own points and have nothing to finish.
- **"Betting and Games" and "Timers and Counters"** pay nothing: bets, tolls, resets, weekly trades and counters.
- **Every quest can be finished.** If ACE has no flag for it, the ending is handing in the trophy, taking the prize from its chest, or doing all the required steps. For a few society tests and kill tasks, `Content/sql/quests/LumQuestEndings.sql` adds a flag.
- **An NPC that only looks at an item** and then takes it (such as Behdo Yii with the olthoi pincers) counts as a hand-in too.
- **Atamarr** gives each character his four tasks once, in a random order, and then any of them. The 5 points come when all four are done (`Content/sql/quests/LumAtamarrTasks.sql`).
- **Captain K'rank** marks his seven errands when somebody takes them, not when they are done. So taking the first one gives the point for the start, and each errand that is brought back gives 2. The 5 points come when all seven are done. He gives each errand once, in random order, before any comes back (`Content/sql/quests/LumKrankErrands.sql`).
- **Quests that characters did before** count too, as far as ACE has flags for them. Turn-ins and pickups without a flag count from now on.
- Each point adds **0.25%** to the experience and luminance from kills and quests. All 8,297 points together make it about 22 times as much.
- In a [fellowship](FELLOWSHIPS.md#how-experience-is-shared), each member's bonus raises only their own share.

Without the file, every quest flag gives 1 point when first received and 1 more when first completed.

## Changing the list

The easiest way is the page **Quest points** on the website, which only admins see (see [WEBSITE.md](WEBSITE.md)). It changes the same file.

By hand: edit the file, then use `/questbonus reload` in game. Everybody's points are counted again. If the file has a mistake, the message names it and
the old list stays in use. If the server starts with a mistake in it, nobody has a bonus until it is corrected; no progress is lost.

```json
{ "name": "Eastham Sewer Quest", "steps": [
  { "id": "EasthamSewerSwordPickup1110", "name": "Pick up Slimy Broad Sword", "type": "pickup" },
  { "id": "pickup:1313", "name": "Pick up the Metal Round Shield", "type": "pickup", "pickup": 1313 },
  { "id": "turnin:43417:Samuel, Former Guardian", "name": "Give Slimy Broad Sword to Samuel, Former Guardian", "type": "completion", "npcs": [25896], "item": 43417 }
] }
```

| Field | Meaning |
|---|---|
| `id` | The name of ACE's quest flag. For a step without one, any name that isn't used yet. **Never change it later**: accounts would lose the step |
| `name` | What players read. Without it, they see the `id` |
| `type` | One of the types above |
| `points` | A value of its own, instead of the type's |
| `npcs`, `item` | A turn-in without a flag: the class IDs of the NPCs and the item |
| `pickup` | A pickup without a flag: the class ID of the item |
| `with` | The `id` of a step that the same action gives. That one pays, this one doesn't |
| `sameItems` | More items that count as the same hand-in, so that it pays once for all of them |
| `also` | Flags with points of their own that the same hand-in may give, because they belong to another quest. Without this, the server warns |
| `required` | Needed to finish the quest. Only used when the quest has `"completion": true` |
| `choice` | Of the required steps with the same `choice`, one is enough |

A quest gets `"completion": true` if ACE has no flag for finishing it.

ACE shares one flag, and so one 20-hour timer, between the four difficulties of each Olthoi armor part.
[LumOlthoiParts.sql](Content/sql/quests/LumOlthoiParts.sql) gives each of the 36 parts its own.

### The order of the steps

The steps of a quest are in the order in which they are done in the game, so the journal can mark those that were passed over as **(missed)**. Admins change the order on the
website: **Order of the steps** in the journal, or **Change the order** in a quest. Drag the steps or use the arrows, then save. **Suggest an order** puts each
turn-in behind the pickup of its item. In the file, it is the order of the `steps`. Groups such as Treasure Chests have no order.

## Settings

An admin changes them in game, and they work at once. For example: `@modifydouble quest_bonus_max 2`.

| Setting | Default | Change it with | What it does |
|---|---|---|---|
| `quest_bonus_enabled` | true | `@modifybool` | Turns the bonus on or off. Quests are recorded either way |
| `quest_bonus_per_point` | 0.0025 | `@modifydouble` | What each point adds. 0.0025 is 0.25% |
| `quest_bonus_max` | 0 | `@modifydouble` | The most that all points add. 1 is 100%, 0 is no limit |

A server that already has its own value for a setting keeps it when the default changes.

## Commands

| Command | Who | What it does |
|---|---|---|
| `/qb` | Players | Shows the account's points and bonus |
| `/qb list [text]` | Players | Shows the quests the account started, and how far it is, or those with the text in their name |
| `/qb quest <text>` | Players | Shows the steps of a quest, and which of them are done |
| `/qb loc`, `/qb here` or `/qb dungeon` | Players | Shows the steps of all quests in the dungeon the player is in, see [below](#what-is-in-a-dungeon) |
| `/questbonus reload` | Admins | Reads the list again |
| `/questbonus check` | Admins | Compares the list with the world, for example after an ACE update |
| `/questbonus unlisted` | Admins | Shows flags that players received since the server started and that aren't on the list |
| `/questbonus exclude <quest>` | Admins | The quest gives no points. End the name with `*` for all quests that start with it |
| `/questbonus include <quest>` | Admins | Takes a name off that list. Everybody gets their points back |
| `/questbonus excluded` | Admins | Shows the list |

## In content

- **Portals:** give the portal's weenie `PropertyInt` 45000 (`QuestBonusRequired`) with the points a player needs. Portals summoned from it
  need them too.
- **NPCs:** use ACE's emote `InqInt64Stat` (114) with stat 45000 (`QuestBonus`) and `min_64` and `max_64`.

## What is in a dungeon

`/qb loc` lists the steps that can be done where the player is, by quest, with those that are already done marked. In the open, it covers the landblock and those next to it.

- **Items for somebody elsewhere** count too, with a hint such as "Stone of Rez'arel is here".
- **Items in more than 20 places** are left out, such as hides that all beasts of a kind carry. So are those from shops.
- **Variations** show the same as the original dungeon. In one with content of its own, the command says that it doesn't know the place.
- **After the server starts,** it takes about half a minute until the places are known. Changes to the list of quests also take that long.

The places are found in the same way as for the [website](WEBSITE.md), so new content of ours in the normal world shows as well. `QuestPlaces` has the code.

## Code

The steps that accounts did are in the shard tables `quest_bonus` and `quest_bonus_excluded`. `QuestBonus`, `QuestPoints`, `QuestTurnIn`, `QuestBonusDatabase`, `QuestBonusContent`,
`QuestBonusCommands`, `Player_QuestBonus`, `Portal_QuestBonus`, `QuestBonusTests` and `QuestPointsTests` are ours. The edits to ACE's files are marked
`// Luminarch: quest bonus`.

After an ACE update, check that everything in `QuestManager` that raises a quest's count still calls `QuestBonus.Record`. Also check that `Player_Inventory` still
calls `QuestTurnIn.Start` before the NPC answers and `QuestBonus.PickedUp` after a pickup. Then use `/questbonus check`: it names turn-ins that
ACE now gives a flag for.
