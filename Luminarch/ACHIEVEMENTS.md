# Achievements

Accounts reach ranks for finishing quests, collecting quest points, earning experience, luminance and pyreals, and killing creatures. Each rank gives
achievement points, and those lead to milestones with rewards. What is still planned is in [MILESTONES-PLAN.md](MILESTONES-PLAN.md).

## For players

| Command | What it does |
|---|---|
| `/ach` | Shows the points of the account, and for each achievement the rank, the count and what the next rank takes |
| `/ach quests` | Shows all ranks of one achievement. A part of its name is enough |
| `/ach milestones` | Shows all milestones, what they take and what they give |
| `/ach claim` | Pays the rewards of the milestones that were reached into the bank and the vault |

The page **Achievements** on the [website](WEBSITE.md) shows the same, and has a button to claim. It also works while nobody of the account is in the game.

- **Everything counts for the account,** over all its characters.
- **There are seven ranks:** Lead, Iron, Copper, Silver, Gold, Pyreal and Platinum, like the scarabs.
- **Higher ranks give more:** the achievement's value times the number of the rank.
- **Ranks are never lost,** not even when quest points are taken away or a rank takes more later.

## Milestones

| # | Points | To claim, once for each account | For all characters of the account |
|---|---|---|---|
| 1 | 20 | 50,000 pyreals | |
| 2 | 50 | 100,000 pyreals | The title Jack O' All Trades |
| 3 | 90 | 250,000 pyreals | |
| 4 | 140 | 500,000 pyreals | |
| 5 | 200 | 1 million pyreals | The title Brought to Light |
| 6 | 260 | 2 million pyreals | |
| 7 | 330 | 500,000 luminance | The title Auberean's Sentinel |
| 8 | 410 | 1 million luminance | |
| 9 | 500 | 2 million luminance | The title Beacon of Hope |
| 10 | 600 | 5 million luminance | |

- **Each milestone also gives 1 damage resistance** to all characters of the account. With all 10, they take about 9% less damage. It works against other players too.
- **Rewards wait** until they are claimed, also when the bank is locked or the vault is full.
- **From milestone 5 on, everybody is told** when somebody reaches one.
- **Milestones are never lost.**
- Claimed rewards don't count for the achievements.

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

[achievements.json](Content/achievements.json) has the names of the ranks, the achievements and the milestones. Edit it, then use `/achadmin reload` in game. If the file has a
mistake, the message names it and the old list stays in use. If the server starts with a mistake in it, everything is still counted, but nobody reaches a rank until it
is corrected.

| Field | Meaning |
|---|---|
| `id` | What ranks are saved with. **Never change it later**: accounts would lose the ranks |
| `name` | What players read |
| `counts` | `quests`, `quest-points`, `experience`, `luminance`, `pyreals` or `kills` |
| `value` | The points for the first rank. The second one gives twice as many, and so on |
| `levels` | What each rank takes. As many numbers as there are ranks |

Each milestone has these fields. All but the first two can be left out:

| Field | Meaning |
|---|---|
| `id` | What milestones are saved with. **Never change it later**: accounts would get the rewards again |
| `points` | The achievement points it takes. They must rise from one milestone to the next |
| `bank` | What can be claimed into the bank, such as `{"pyreals": 50000}`. Every currency of the bank works |
| `items` | What can be claimed into the vault: `[{"item": 20630, "amount": 300}]`, with the class ID of the item |
| `title` | A name from ACE's `CharacterTitle`. The game client can't show titles of our own |
| `titleName` | The title as `/ach` shows it |
| `damageResist` | Damage resistance rating for all characters |
| `announce` | `true` tells everybody when somebody reaches it |

- **Changed rewards** are for those who haven't claimed that milestone yet. Titles and damage resistance change for everybody, but titles that characters already have stay.
- **If a rank takes less,** players get it when they next earn something, log in or use `/ach`. Until then, the website tells them that something waits for them in the game.
- **New ranks go at the end.** Ranks are saved by their number, so one in the middle would change what players have.

`@modifybool achievements_enabled false` turns achievements off. Everything is still counted, and players get what they missed when they are turned on again.

## Portals that ask for a milestone

An admin can lock a placed portal, so that only accounts that have reached a milestone can use it:

| Command | What it does |
|---|---|
| `/achadmin portal 4` | The last appraised portal asks for milestone 4 |
| `/achadmin portal off` | It is open to everybody again |
| `/achadmin portals` | Lists the locked portals |

- **Players read what they need** when they examine the portal, and when it refuses them.
- **It asks for the milestone, not for points.** As milestones are never lost, nobody is locked out later. `QuestBonusRequired` does the opposite: it checks the present quest points.
- **A locked portal can't be tied to or recalled,** as those only save which kind of portal it was. A tie or recall made before the lock still works. So does
  one to another portal of the same kind that isn't locked: give an area portals of its own.
- **In a variation,** the lock belongs to the portal there, and that landblock gets its own list of objects. Variations and private runs that still follow
  the normal world have its locks too, from when they next load.
- **Only the portal is locked.** Check that nothing else leads into the area.
- **Admins are asked too.** `/portal_bypass` turns that off for them, and the same command turns it on again. It is saved with the character.
- **If a milestone is taken out of the list,** its portals are closed to accounts that never reached it. Lock them with another one, or open them.

A portal of our own can ask for a milestone from the start: give it `PropertyString` 45002 with the id, such as `milestone-4`. Then its summoned copies ask too.

## Code

`Achievements` counts and gives ranks, `AchievementList` is the file, and `AchievementDatabase` uses the shard tables `achievement_count`, `achievement_rank`, `milestone` and `portal_milestone`. They,
`Player_Achievements`, `PortalMilestones`, `Portal_Milestone`, `AchievementCommands` and `AchievementTests` are ours. The edits to ACE's files are marked `// Luminarch: achievements`.

Counts are saved about once a minute while they rise, and when a player logs out. A crash loses at most the last minute.

The money, the items and the note that a milestone was claimed are saved in one transaction (`Bank.Apply` with `AchievementDatabase.SaveClaim`), so a crash can't pay twice or lose something.
The website claims with `Achievements.ClaimAll`, and the game with `Player.ClaimMilestones`. Both use `Claim`, which pays only once if they run at the same time.

`PropertyBool` 45000 marks loot that has counted, so that it doesn't count again when somebody buys it back. After an ACE update, check that new ways to take
items from a corpse or a chest call `Achievements.PickedUp`.
