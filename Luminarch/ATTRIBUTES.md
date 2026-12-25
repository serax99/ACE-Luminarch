# Attributes above the limit

Players can keep raising their attributes, health, stamina and mana after the limit of the original game. The idea comes from Infinite Leaftide.

## How it works

The character window stops after 190 points for an attribute and 196 for health, stamina or mana. `/attr` goes on from there:

| Command | What it does |
|---|---|
| `/attr` | Shows what 1 and 10 more points cost for everything |
| `/attr str` | Raises Strength by 1 |
| `/attr str 10` | Raises Strength by 10, the most at once |

The names are `str`, `end`, `coo`, `qui`, `foc`, `sel`, `hea` (or `vit`), `sta` and `man`. `/attr` also works below the limit, at the usual prices.
It buys at once, without asking first.

- **Each point makes the total price 7.7% higher**, or 7.5% for health, stamina and mana. That is Leaftide's formula.
- **There is no practical end.** Leaftide stops at about 490 points, because it can't count higher prices.
- **Enlightenment with `/enl` keeps these points.** ACE's own Font of Enlightenment takes them, like all others.
- **It doesn't work in god mode**, because leaving god mode would undo it.

| Points in an attribute | Experience for the next one |
|---|---|
| 190 | 309.5 million |
| 200 | 650 million |
| 250 | 26.5 billion |
| 300 | 1.08 trillion |
| 400 | 1.8 quadrillion |
| 500 | 3 quintillion |

ACE uses attributes for skills, damage, health and running speed, and doesn't limit any of them. Characters with many points become much stronger
than its content expects.

## Settings

These work at once. For example: `@modifylong attribute_max_rank 300`.

| Setting | Default | Change it with | What it does |
|---|---|---|---|
| `attr_command` | true | `@modifybool` | Turns `/attr` on or off. Points stay |
| `attribute_max_rank` | 0 | `@modifylong` | The most points in each. 0 is no limit. The original 190 and 196 are always allowed |
| `attribute_xp_growth` | 0.077 | `@modifydouble` | How much each attribute point raises the total price. 0 allows none above the limit |
| `vital_xp_growth` | 0.075 | `@modifydouble` | The same for health, stamina and mana |

Players keep the points they have, whatever is changed.

## Code

`AttributeRanks` has the prices, `Player_AttributeRanks` buys the points, and `AttributeCommands` has `/attr`. They and `AttributeRanksTests` are ours.
The edits to ACE's files are marked `// Luminarch: attributes`.

ACE's own number for the experience spent (`ExperienceSpent`) stays at its limit, and only `Ranks` goes on. That keeps ACE's code working. So nothing
records what the points above the limit cost, and a feature that gives experience back would have to calculate it with `AttributeRanks`.

`Player.SpendFullExperience` pays any price, also from the reserve described in [LEVELS.md](LEVELS.md).

ACE's console commands `verify-attributes` and `verify-vitals` accept points above the limit. `verify-xp` skips characters that have any, and those that were
enlightened, because their experience doesn't add up in the way it expects.
