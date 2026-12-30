# Fellowships

ACE allows nine members, as retail did. Luminarch allows more, and adds the `/fship` command. The idea comes from Infinite
Leaftide.

## Settings

An admin changes them in game, and they work at once. For example: `@modifylong fellowship_max_size 20`.

| Setting | Default | Change it with | What it does |
|---|---|---|---|
| `fellowship_max_size` | 29 | `@modifylong` | The most members, from 2 to 100. Lowering it removes nobody |
| `fellowship_max_total_share` | 3.0 | `@modifydouble` | With more than nine sharers, the experience they all get together, as a multiple of what was earned |
| `fellowship_count_in_range` | true | `@modifybool` | Divides experience and luminance among the members in range only. `false` is as in retail |
| `fellowship_own_bonuses` | true | `@modifybool` | Shares before bonuses, and each member's own bonuses then raise their share. `false` is as in ACE: the bonuses of the one who earned it count for everybody |
| `fellowship_share_quests` | false | `@modifybool` | Shares the experience for quests too. `false` gives all of it to whoever turns in the quest |

## How experience is shared

What a monster gives is divided first, without anybody's bonuses. Then each member's share grows by their **own** bonuses: the quest bonus, enlightenments, spells and gear
for experience, and the augmentation of the original game. Luminance works the same way.

So nobody profits from the bonuses of others, and a strong player loses nothing when a weaker member makes the kill. For a kill of 1,000,000 by either of two members,
where one has no bonuses and the other earns 100% more:

| | Without bonuses | With 100% more |
|---|---|---|
| Now | 750,000 | 1,500,000 |
| As in ACE, when the first one kills | 750,000 | 750,000 |
| As in ACE, when the second one kills | 1,500,000 | 1,500,000 |

The server's own multipliers, such as `xp_modifier`, count for everybody as before.

When it is shared evenly, up to nine sharers get what ACE gives them: 75% each for two, down to 30% each for nine. ACE has no number
for more, and would give each of them 100%. Here, each gets the total share divided by the number of sharers, and never more than 30%:

| Sharers | Each gets | All together |
|---|---|---|
| 9 | 30% | 270% |
| 10 | 30% | 300% |
| 12 | 25% | 300% |
| 20 | 15% | 300% |
| 29 | 10.3% | 300% |

- **Members out of range don't count.** In retail they get nothing but still make everybody's share smaller, which would hurt a large
  fellowship that is spread out. A member in another variation or private run is out of range.
- **Mixed levels** share by level, as in ACE. The members in range divide exactly what was earned.
- **Luminance** is divided equally, as in ACE. The total doesn't grow with the number of members.
- **Quests aren't shared.** Whoever turns in a quest gets all of its experience, as if they had no fellowship, and the others get nothing from it. The same is true of its luminance,
  Radiance, coins and items. With `fellowship_share_quests` on, the experience is divided as in ACE: among all members wherever they are, or by the table above with ACE's setting `fellow_quest_bonus`.

## Commands

| Command | What it does |
|---|---|
| `/fship` | Shows your fellowship and the commands |
| `/fship create <name>` | Makes a fellowship |
| `/fship add [player]` | Invites a player, by name or the one last appraised |
| `/fship landblock` | Invites everybody in your landblock who has no fellowship |
| `/fship remove [player]` | Dismisses a member |
| `/fship leave`, `/fship disband` | Leaves the fellowship, or ends it |
| `/fship list` | Shows the fellowships around you |

The usual rules apply: only the leader invites unless the fellowship is open, and players who ignore requests aren't asked. `landblock`
and `list` can be used once every ten seconds. Cloaked admins are never shown or invited.

When the leader is at or above `fellowship_even_share_level`, `/fship landblock` skips lower players, as one of them can end the sharing.

## Code

`FellowshipRules`, `FellowshipCommands`, `Player_Fellowship_Bonuses` and `FellowshipTests` are ours. The edits to ACE's files are marked
`// Luminarch: fellowships`.
