# Luminance

Luminance pays for [augmentations](AUGMENTATIONS.md), later [enlightenments](ENLIGHTENMENT.md) and the auras of the original game. All of it goes straight into the
[bank](BANK.md).

## Monsters of the original game

In ACE's world, few strong monsters give luminance, and most of those give 50 to 200. So every monster of the original game **from level 200 on gives at least 500**,
before bonuses.

- **Only the original game's monsters.** Our own, with weenie class ids from 4500000 on, give exactly what their file says.
- **Monsters that give more themselves** keep their amount.
- **Creatures that are no real fight** are left out: those that give less than 100,000 experience.
- **Bonuses and fellowships** work as always. Several players who fight the same monster share it by the damage they did.
- **Quests** aren't changed.
- **Players** must have unlocked luminance as in the original game before they earn any.

It works while the server runs and changes nothing in the world database, so ACE's updates can't undo it.

| Setting | Default | What it does |
|---|---|---|
| `retail_luminance_min` | 500 | The least luminance they give. 0 turns the rule off |
| `retail_luminance_level` | 200 | The level it starts at |

An admin changes them in game, and they work at once. For example: `@modifylong retail_luminance_min 1000`.

## Our own monsters

Give the monster's weenie `PropertyInt` 332 (`LuminanceAward`). [NUMBERS-PLAN.md](NUMBERS-PLAN.md#luminance) suggests amounts.

## Code

`Creature_Luminance` and `LuminanceTests` are ours. The edits to ACE's files are marked `// Luminarch: luminance`.
