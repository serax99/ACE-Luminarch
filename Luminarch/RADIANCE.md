# Radiance

Radiance pays for [enlightenments](ENLIGHTENMENT.md) from the 151st on, and for [augmentations](AUGMENTATIONS.md) after 1,000 of a kind. It only exists in the
[bank](BANK.md), and `/bank` shows it to those who have some.

## Monsters of the original game

Monsters **from level 150 on** give 1 Radiance for about every tenth kill.

- **Creatures that are no real fight** are left out: those that give less than 100,000 experience.
- **Stronger monsters** give the same, so that our own content is where more of it comes from.

| Setting | Default | What it does |
|---|---|---|
| `retail_radiance` | 0.1 | How much they give on average. 0.1 is 1 for every tenth kill, 2.5 is 2 or 3, and 0 is none |
| `retail_radiance_min_level` | 150 | The lowest level |
| `retail_radiance_max_level` | 0 | The highest level. 0 is no limit |

An admin changes them in game, and they work at once: `@modifydouble retail_radiance 0.2` and `@modifylong retail_radiance_min_level 200`.

## Our own monsters

Give the monster's weenie `PropertyFloat` 45001 (`RadianceAward`), for example 10. Without it, monsters with a weenie class id from 4500000 on give none. It also works for
monsters of the original game, and then counts instead of the settings.

## Rules

- **Nothing raises it:** no quest bonus, enlightenment or equipment.
- **Several players** who fight the same monster share it by the damage they did.
- **A fellowship** that shares experience divides it evenly among the members who are near.
- **Parts of 1** become a chance, so it is right on average.
- **Nobody has to unlock it,** unlike luminance.

Quests don't give any yet. An admin can give some with `/bankadmin give radiance 1000 <character>`.

## Code

`Creature_Radiance`, `Player_Radiance` and `RadianceTests` are ours. The edits to ACE's files are marked `// Luminarch: radiance`.
