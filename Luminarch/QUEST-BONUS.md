# Quest bonus

Doing many different quests makes all characters of an account earn more experience and luminance. The idea comes from Infinite Leaftide.

## How it works

- A quest gives **1 point** when a character of the account first receives it, and **1 more** when one first completes it. Most quests in
  ACE are recorded once, as completed, and give both points at once.
- Doing a quest again gives nothing, on the same character or another one. Points are never lost, not even when the quest is erased.
- Each point adds **0.5%** to the experience and luminance from kills and quests. 200 points double them.
- The bonus is applied before a fellowship shares what was earned, so members profit from each other's bonus.
- Quests that existing characters did before this was added count too.

ACE counts a quest as completed from its first count on. For a kill task, that is the first kill.

## Settings

An admin changes them in game, and they work at once. For example: `@modifydouble quest_bonus_max 2`.

| Setting | Default | Change it with | What it does |
|---|---|---|---|
| `quest_bonus_enabled` | true | `@modifybool` | Turns the bonus on or off. Quests are recorded either way |
| `quest_bonus_per_point` | 0.005 | `@modifydouble` | What each point adds. 0.005 is 0.5% |
| `quest_bonus_max` | 0 | `@modifydouble` | The most that all points add. 1 is 100%, 0 is no limit |

ACE's world database has about 4,200 quest records, and many are only timers or notes such as "has spoken to this NPC". Each counts like any
other quest unless it is excluded. All of them together would be about 8,400 points, or 42 times more experience, so a limit is worth considering.

## Commands

| Command | Who | What it does |
|---|---|---|
| `/qb` | Players | Shows the account's points and bonus |
| `/qb list [text]` | Players | Shows the quests that count, or those with the text in their name |
| `/questbonus exclude <quest>` | Admins | The quest gives no points. End the name with `*` for all quests that start with it |
| `/questbonus include <quest>` | Admins | Takes a name off that list. Everybody gets their points back |
| `/questbonus excluded` | Admins | Shows the list |

## In content

- **Portals:** give the portal's weenie `PropertyInt` 45000 (`QuestBonusRequired`) with the points a player needs. Portals summoned from it
  need them too.
- **NPCs:** use ACE's emote `InqInt64Stat` (114) with stat 45000 (`QuestBonus`) and `min_64` and `max_64`.

## Code

The quests are in the shard tables `quest_bonus` and `quest_bonus_excluded`. `QuestBonus`, `QuestBonusDatabase`, `QuestBonusContent`,
`QuestBonusCommands`, `Player_QuestBonus`, `Portal_QuestBonus` and `QuestBonusTests` are ours. The edits to ACE's files are marked
`// Luminarch: quest bonus`.

After an ACE update, check that everything in `QuestManager` that raises a quest's count still calls `QuestBonus.Record`.
