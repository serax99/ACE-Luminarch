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
- It isn't possible in dungeons (except at the [font](#the-font-of-enlightenment)), in combat, with vitae, or while trading. The main pack needs room for everything worn and wielded.
- The character is taken to its lifestone afterwards.

## Stages

What an enlightenment needs besides the level depends on its stage. A stage lasts until the next one starts. At first they are:

| From | Needs | For example |
|---|---|---|
| 1 | [Luminarch Coins](AUGMENTATIONS.md) on a curve, see below | The 10th: 2. The 50th: 50. The 100th: 200. The 150th: 450. The 300th: 2,475 |
| 51 | Also 10 million luminance for each one after the 50th | The 51st: 10 million. The 150th: 1 billion |
| 151 | Also 1,000 Radiance for each one after the 150th | The 151st: 1,000. The 300th: 150,000 |

**The coins** for the nth enlightenment are 0.02 x n², and after the 150th also 0.0002 x (n - 150)³. They are rounded, and at least 1. The first 50 take 862 together,
the first 100 6,769, the first 150 22,726 and the first 300 206,553. The curve gets steeper soon after the 145 that the
highest dungeon tier asks for.

The account also needs **quest points**, which aren't spent: 400 from the 25th on, 800 from the 50th, 1,200 from the 75th, 1,600 from the 100th, 2,000 from the
125th, 2,400 from the 150th, 2,800 from the 175th, 3,200 from the 200th, 3,600 from the 225th, 4,000 from the 250th, 4,500 from the 275th and 5,000 from
the 300th.

These are first values, see [the plan for the numbers](NUMBERS-PLAN.md#enlightenment). Auras and the society aren't needed any more, but can be turned on again.

**Radiance** (`radiance`) only exists in the bank, like a currency of its own. Players see it with `/bank` once they have some. [RADIANCE.md](RADIANCE.md)
says which monsters give it. The name is in `Bank.Radiance`, and in the table `bank_balance` for those that have some.

Admins change stages in game, and it works at once:

| Command | What it does |
|---|---|
| `/enladmin stages` | Shows all stages |
| `/enladmin stage <first> luminance <amount> [minus]` | Luminance, times the number of the enlightenment, minus the last number. 0 for none |
| `/enladmin stage <first> radiance <amount> [minus]` | The same with Radiance |
| `/enladmin stage <first> points <amount>` | The quest points that the account needs |
| `/enladmin stage <first> item <weenie class id> [minus] [every]` | As many items as the number of the enlightenment, minus the next number. With an every of 5, one more only every 5 enlightenments. `item none` for none |
| `/enladmin stage <first> curve <square> [cube] [from]` | A curve for the number of items: now `0.02 0.0002 150`. `curve none` goes back to minus and every |
| `/enladmin stage <first> quest <name>` | A quest that must be completed. `quest none` for none |
| `/enladmin stage <first> auras on` | All luminance auras. Or `off` |
| `/enladmin stage <first> society on` | The rank of Master in a society. Or `off` |
| `/enladmin remove <first>` | Removes a stage. The one before it then lasts longer |

A stage that doesn't exist yet is made as a copy of the one before it. **A change also goes to the later stages that had the same**, so `/enladmin stage 51 luminance
20m 50` changes it for all from the 51st on. For an item to be paid from the bank, the bank has to take it (`/bankadmin item`), and
it can only have a single use. Trade notes work too.

## Settings

These work at once. For example: `@modifydouble enlighten_xp_bonus 0.05`.

| Setting | Default | Change it with | What it does |
|---|---|---|---|
| `enlighten_command` | true | `@modifybool` | Turns `/enl` on or off. Bonuses stay, and the font still works |
| `enlighten_min_level` | 275 | `@modifylong` | The level for the first enlightenment |
| `enlighten_level_step` | 1 | `@modifylong` | How many levels more each one needs |
| `enlighten_xp_bonus` | 0.1 | `@modifydouble` | More experience and luminance for each enlightenment. 0.1 is 10%, 0 is none |
| `enlighten_damage_rating` | true | `@modifybool` | If enlightenments add to the damage rating |

The experience bonus multiplies with the quest bonus. 50 enlightenments make 6 times the experience.

## The Font of Enlightenment

ACE's Font of Enlightenment and Rebirth follows the rules on this page. Using it is the same as typing `/enl`, except that it also works in the dungeon
where it stands. ACE's own rules don't apply any more: exactly level 275, at most 5 times, 25 free slots, and the loss of attributes, unspent experience,
luminance, auras, aetheria and the society. ACE's Attribute Reset Certificate isn't given either.

The same goes for anything else in the world that uses ACE's enlightenment. This is in the code, so updates of the world database don't change it.

To allow enlightenment only at the font, turn off `enlighten_command`.

## Differences from Leaftide

- There is no Level Retention Stone, which keeps the level, and no fee in place of a quest.
- `/enl` lists everything that is needed at once.

## Code

`EnlightenmentStages`, `EnlightenmentDatabase` with the shard table `enlightenment_stage`, `Player_Enlightenment`, `EnlightenmentCommands` and
`EnlightenmentTests` are ours. The edits to ACE's files are marked `// Luminarch: enlightenment`.
