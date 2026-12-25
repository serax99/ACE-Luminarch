# Enlightenment

Players give up their level for lasting bonuses, as often as they like. The idea and most rules come from Infinite Leaftide.

## For players

`/enl` (or `/enlighten`) shows what the next enlightenment needs, and what of that is missing. With everything there, it asks for confirmation. The
character then has to stay in place for 14 seconds.

| Lost | Kept | Gained with each enlightenment |
|---|---|---|
| The level, back to 1 | Unspent experience | 10% more experience and luminance |
| Skills, and the experience spent on them | Attributes, health, stamina and mana | +1 to all trained skills (ACE's rule) |
| Active spells, and the fellowship | Augmentations, luminance and auras | +2 health (ACE's rule) |
| What the enlightenment costs | Aetheria, society and quests | Damage rating, see below |

- **Level:** the first one needs level 275, and each one after that a level more.
- **Damage rating:** 1 for each of the first 10 enlightenments, then 1 for every 2 up to 20, for every 5 up to 50, and for every 10 after that.
- **Costs** are taken from the character first, and the rest from the bank.
- It isn't possible in dungeons, in combat, with vitae, or while trading. The main pack needs room for everything worn and wielded.
- The character is taken to its lifestone afterwards.

## Stages

What an enlightenment needs besides the level depends on its stage. A stage lasts until the next one starts. At first they are:

| From | Needs |
|---|---|
| 1 | Only the level |
| 11 | All luminance auras |
| 31 | Also the rank of Master in a society |
| 51 | Also 100 million luminance, times the number of the enlightenment |
| 151 | 1 billion luminance instead |
| 301 | 2 billion luminance instead |

**No stage costs an item yet.** Leaftide asks for its own Enlightenment Tokens from the 6th on: 1 for the 6th, 2 for the 7th, and so on. To do the same,
choose an item and type `/enladmin stage 6 item <weenie class id> 5`, and then the same for the stages that already exist after it (11, 31, 51 ...).

Admins change stages in game, and it works at once:

| Command | What it does |
|---|---|
| `/enladmin stages` | Shows all stages |
| `/enladmin stage <first> luminance <amount>` | Luminance, times the number of the enlightenment. 0 for none |
| `/enladmin stage <first> item <weenie class id> [minus]` | As many items as the number of the enlightenment, minus the last number. `item none` for none |
| `/enladmin stage <first> quest <name>` | A quest that must be completed. `quest none` for none |
| `/enladmin stage <first> auras on` | All luminance auras. Or `off` |
| `/enladmin stage <first> society on` | The rank of Master in a society. Or `off` |
| `/enladmin remove <first>` | Removes a stage. The one before it then lasts longer |

A stage that doesn't exist yet is made as a copy of the one before it. For an item to be paid from the bank, the bank has to take it (`/bankadmin item`), and
it can only have a single use. Trade notes work too.

## Settings

These work at once. For example: `@modifydouble enlighten_xp_bonus 0.05`.

| Setting | Default | Change it with | What it does |
|---|---|---|---|
| `enlighten_command` | true | `@modifybool` | Turns `/enl` on or off. Bonuses stay |
| `enlighten_min_level` | 275 | `@modifylong` | The level for the first enlightenment |
| `enlighten_level_step` | 1 | `@modifylong` | How many levels more each one needs |
| `enlighten_xp_bonus` | 0.1 | `@modifydouble` | More experience and luminance for each enlightenment. 0.1 is 10%, 0 is none |
| `enlighten_damage_rating` | true | `@modifybool` | If enlightenments add to the damage rating |

The experience bonus multiplies with the quest bonus. 50 enlightenments make 6 times the experience.

## ACE's own enlightenment

The Font of Enlightenment and Rebirth still works as in ACE: at most 5 times, and it also takes attributes, luminance, auras, aetheria and the society. It
counts the same enlightenments as `/enl`.

## Differences from Leaftide

- There is no Level Retention Stone, which keeps the level, and no fee in place of a quest.
- `/enl` lists everything that is needed at once.

## Code

`EnlightenmentStages`, `EnlightenmentDatabase` with the shard table `enlightenment_stage`, `Player_Enlightenment`, `EnlightenmentCommands` and
`EnlightenmentTests` are ours. The edits to ACE's files are marked `// Luminarch: enlightenment`.
