# Buff bot

An NPC that casts buffs on every player who uses it, for free. The first one is the **Arcane Guardian** (4500000), who looks like the Tower Guardian (35273) at a smaller size and without its sword.

## What it casts

The spells of ACE's admin command `/buff`: attributes, protections, regeneration, skills, weapon auras, and Impenetrability and all banes on worn armor, clothing and shields.
Skills that the character can't use are left out.

| Character level | Spells | They last |
|---|---|---|
| 1 to 34 | Level IV | 30 minutes |
| 35 to 60 | Level V | 30 minutes |
| 61 to 104 | Level VI | 45 minutes |
| 105 and up | Level VII | 60 minutes |

- Augmentations for longer or stronger spells don't count, as the NPC is the caster.
- Using it again renews the spells. A character can do that every 5 seconds.
- Enlightenment returns a character to level 1, and so to level IV spells.

## Where the levels come from

They are the levels at which a mage could cast these spells: one that starts with 100 Focus and 100 Self, trains Creature Enchantment, Item Enchantment and Life Magic, and
spends 75% of all experience on those five, as cheaply as possible.

| Spells | Difficulty | Character level | Focus and Self | Points in each skill |
|---|---|---|---|---|
| IV | 150 | 21 | 155 | 72 |
| **V** | 200 | **35** | 187 | 106 |
| **VI** | 250 | **61** | 219 | 140 |
| **VII** | 300 | **105** | 255 | 172 |

This is where the skill equals the difficulty, before any buffs. A cast then works half of the time, and nearly always once the mage has buffed their own Focus, Self and
magic skills. For an 80% chance without buffs, it would be 44, 76 and 130.

## Settings

An admin changes them in game, and they work at once. For example: `@modifylong buffbot_level_7 130`.

| Setting | Default |
|---|---|
| `buffbot_level_5` | 35 |
| `buffbot_level_6` | 61 |
| `buffbot_level_7` | 105 |

## Placing one

Stand where it should be, facing the way it should face, and type `@createinst 4500000`. That also saves it to a file in `Content/sql/landblocks` (see [CUSTOM-CONTENT.md](CUSTOM-CONTENT.md)).

**Any NPC can be a buff bot:** give its weenie `PropertyBool` 45001 (`BuffBot`). For one with other looks, copy `Content/sql/weenies/4500000 Arcane Guardian.sql` with a new number.

## Code

`Player_BuffBot` and `BuffBotTests` are ours. The edits to ACE's files are marked `// Luminarch: buff bot`.
