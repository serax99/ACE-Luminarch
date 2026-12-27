# Achievements

Accounts reach ranks for finishing quests, collecting quest points, earning experience, luminance and pyreals, and killing creatures. Each rank gives
achievement points. Those will lead to milestones with rewards: see [MILESTONES-PLAN.md](MILESTONES-PLAN.md). So far the points give nothing.

## For players

| Command | What it does |
|---|---|
| `/ach` | Shows the points of the account, and for each achievement the rank, the count and what the next rank takes |
| `/ach quests` | Shows all ranks of one achievement. A part of its name is enough |

- **Everything counts for the account,** over all its characters.
- **There are seven ranks:** Lead, Iron, Copper, Silver, Gold, Pyreal and Platinum, like the scarabs.
- **Higher ranks give more:** the achievement's value times the number of the rank.
- **Ranks are never lost,** not even when quest points are taken away or a rank takes more later.

## What counts

| Achievement | Counts | Doesn't count |
|---|---|---|
| Finish quests | Quests whose ending is done | Groups that aren't quests, and quests that an admin has excluded |
| Collect quest points | The points of the [quest bonus](QUEST-BONUS.md) | |
| Earn experience | All that is earned, also from a fellowship, with all bonuses | What followers in an allegiance pass up, and what an admin gives |
| Earn luminance | What characters receive | What is lost because they can't carry more, and what an admin gives |
| Kill creatures | For whoever did the most damage. Summoned creatures kill for their owner | Proving Grounds, players |
| Earn pyreals | Only new money, see below | |

New money is:

- coins and trade notes from monsters, chests and the ground where the world has put them
- coins and trade notes from NPCs, unless the player gave that NPC money within the last minute, as when betting
- loot sold to a vendor, each piece once. Loot is what has a workmanship, except salvage

So the same money can't go around in circles: the bank, trades, the market, dropped coins and things bought from vendors don't count.

**Accounts from before the achievements** start with the present experience and all kills of their characters, and with their quests. ACE never counted
what they earned in luminance and pyreals, so those start at 0. Levels that were given up for enlightenment before are lost for this too.

## Changing them

[achievements.json](Content/achievements.json) has the names of the ranks and the achievements. Edit it, then use `/achadmin reload` in game. If the file has a
mistake, the message names it and the old list stays in use. If the server starts with a mistake in it, everything is still counted, but nobody reaches a rank until it
is corrected.

| Field | Meaning |
|---|---|
| `id` | What ranks are saved with. **Never change it later**: accounts would lose the ranks |
| `name` | What players read |
| `counts` | `quests`, `quest-points`, `experience`, `luminance`, `pyreals` or `kills` |
| `value` | The points for the first rank. The second one gives twice as many, and so on |
| `levels` | What each rank takes. As many numbers as there are ranks |

- **If a rank takes less,** players get it when they next earn something, log in or use `/ach`.
- **New ranks go at the end.** Ranks are saved by their number, so one in the middle would change what players have.

`@modifybool achievements_enabled false` turns achievements off. Everything is still counted, and players get what they missed when they are turned on again.

## Code

`Achievements` counts and gives ranks, `AchievementList` is the file, and `AchievementDatabase` uses the shard tables `achievement_count` and `achievement_rank`. They,
`Player_Achievements`, `AchievementCommands` and `AchievementTests` are ours. The edits to ACE's files are marked `// Luminarch: achievements`.

Counts are saved about once a minute while they rise, and when a player logs out. A crash loses at most the last minute.

`PropertyBool` 45000 marks loot that has counted, so that it doesn't count again when somebody buys it back. After an ACE update, check that new ways to take
items from a corpse or a chest call `Achievements.PickedUp`.
