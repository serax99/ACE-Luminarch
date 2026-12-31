# Slayer stones

A slayer stone makes a weapon do more damage to one kind of creature. Players make it from two parts:

| Part | What it decides | Where it comes from |
|---|---|---|
| **Core** | The tier | Rarely from any of [our creatures](CREATURES.md) of that tier, 1 in 400 |
| **Essence** | The kind of creature | From a boss of that kind, for certain, once every 20 hours for each player and boss |

So a dungeon with one tier is enough for each boss: a boss of a high tier gives more essences, and the cores come from everywhere.

**So far there is only tier 2, and only for Lugians**: the Kindled Core, the Lugian Essence and the Kindled Lugian Slayer Stone, with the boss in the Kindled Hills Citadel.

## How it works

1. Use a core on essences, or the other way around. A stone of tier N takes 1 core and N essences. A boss of tier N gives N.
2. Use the stone on a melee weapon, a bow, crossbow, atlatl or a caster in the pack. The game asks before both steps.
3. The weapon's text says what it does now.

- A weapon has one slayer. A better stone of the same kind replaces a weaker one. A stone of another kind replaces it too, and the game says what will be lost.
- A weapon that came with a slayer of its own, or got one from the original game, can't take a stone.
- Everybody who has hurt the boss gets essences, also if only their summoned creature did. Without room in the pack they get none, and can try again when the boss is back.
- Cores, essences and stones can be traded.

| Tier | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|---|
| Damage | 1.20 | **1.25** | 1.30 | 1.40 | 1.45 | 1.55 | 1.60 | 1.70 | 1.75 | 1.85 |

Only tier 2 exists. The others are the plan.

## Kindled Hills Citadel

The original Hills Citadel (landblock 02F0), changed in place, as nothing else used it. The entrance is the original one at 56.6S 66.9E. It asks for 5 enlightenments and 25 Creature augmentations.

| Weenie | Name | Number there | Health |
|---|---|---|---|
| 4502211 | Kindled Lithos | 60 | 1,100 |
| 4502212 | Kindled Gigas | 25 | 1,200 |
| 4502213 | Kindled Obeloth (casts spells) | 17 | 700 |
| 4502219 | Tharkul, Kindled Warlord | 1, at the far end | 6,300 |

Tharkul comes back after 15 minutes. He gives 2 essences, 5 coins and 10 times the experience, and 2 quest bonus points the first time. A [player of tier 2](CREATURES.md#which-player-a-tier-is-made-for)
can beat him alone, but needs to heal, and a mage needs Imperil and a vulnerability.

## Setting

`@modifydouble slayer_core_chance 0.0025`: how often our creatures drop a core. 0.0025 is one in 400, 0 is never.

## Adding a tier or a kind

| What | Number |
|---|---|
| Essence | 4500400 + kind |
| Core | 4500410 + tier |
| Stone | 4500500 + 10 x tier + kind |
| Creatures of a dungeon | 4502000 + 100 x tier + 10 x kind + 1 to 8, and 9 for the boss |

Kinds: 1 Lugian, 2 Tusker, 3 Virindi, 4 Drudge, 5 Banderling, 6 Mosswart, 7 Sclavus. The list is in `SlayerStones.cs`. Never change its order.

1. Every creature that drops cores has its tier in `PropertyInt` 45004. Only those of tier 2 have it now.
2. A boss also has `PropertyBool` 45004, and a quest `LumBoss<Kind><Tier>`, such as `LumBossLugian02`, in `sql/quests/LumBosses.sql`. Its time is how often a player can have the essences.
3. The stone's `PropertyFloat` 138 is its damage.
4. For the quest bonus and `/qb loc`, add the boss's quest to `Content/quest-points.json`.

`creature-tools/gen.py` and then `creature-tools/citadel.py` made the files, outside this repository.
