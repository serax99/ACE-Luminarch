# Slayer stones

A slayer stone makes a weapon do more damage to one kind of creature. Players make it from two parts:

| Part | What it decides | Where it comes from |
|---|---|---|
| **Core** | The tier | Rarely from any of [our creatures](CREATURES.md) of that tier, 1 in 400 |
| **Essence** | The kind of creature | From a boss of that kind, for certain, once every 20 hours for each player and boss |

So a dungeon with one tier is enough for each boss: a boss of a high tier gives more essences, and the cores come from everywhere.

There are cores for all ten tiers, and stones for the 21 pairs of tier and kind that have a [boss](#dungeons-and-bosses).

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
| Damage | 1.20 | 1.25 | 1.30 | 1.40 | 1.45 | 1.55 | 1.60 | 1.70 | 1.75 | 1.85 |

The background of a core's or stone's picture is its tier, so a core and a stone of the same tier match: 1 pale teal, 2 brown, 3 green, 4 dark teal, 5 blue, 6 purple, 7 orange, 8 red, 9 black with a star, 10 yellow. Essences have no background.

## Dungeons and bosses

Original dungeons, changed in place, as nothing else used them. The entrances are the original ones.

| Tier | Dungeon | Landblock | Entrance | Enlightenments / Creature augmentations | Creatures | Bosses |
|---|---|---|---|---|---|---|
| 1 | Glimmering Murk Warrens | 0101 | 26.3N 1.9E | none, but level 235 | 210 | Harrgul (Banderling), Blugrik (Mosswart) |
| 2 | Kindled Hills Citadel | 02F0 | 56.6S 66.9E | 5 / 25 | 102 | Tharkul (Lugian) |
| 2 | Kindled Black Spawn Den | 0103 | 60.1S 57.6W | 5 / 25 | 114 | Mugrah (Tusker), Ixelun (Virindi), Skrik (Drudge) |
| 3 | Gleaming Sclavus Cathedral | 02F6 | 33.4S 80.1W | 15 / 75 | 160 | Ssithrak (Sclavus) |
| 4 | Blazing Ridge Citadel | 02F1 | 70.2S 24.2E | 28 / 150 | 102 | Brennoth (Lugian) |
| 5 | Searing Murk Warrens | 0100 | 43.2S 67.0E | 43 / 250 | 210 | Grashak (Banderling), Morglub (Mosswart) |
| 6 | Incandescent Wilderness Citadel | 02F2 | 67.9S 62.6E | 60 / 375 | 102 | Urgrath (Lugian) |
| 6 | Incandescent Black Spawn Den | 0104 | 56.7S 86.0W | 60 / 375 | 114 | Boorgo (Tusker), Thelvaas (Virindi), Gnashtooth (Drudge) |
| 7 | Sunforged Sclavus Cathedral | 02F7 | 17.9S 89.4W | 85 / 600 | 160 | Tchessak (Sclavus) |
| 8 | Starborn Desert Citadel | 6148 | 84.8S 59.7W | 105 / 800 | 102 | Karsoth (Lugian) |
| 9 | Astral Murk Warrens | 0102 | 67.5N 29.3W | 125 / 1,040 | 210 | Brakkur (Banderling), Swarrg (Mosswart) |
| 10 | Resplendent Mountain Citadel | 6147 | 5.4N 71.8W | 145 / 1,325 | 102 | Vorundar (Lugian) |
| 10 | Resplendent Black Spawn Den | 0105 | 13.6N 79.8W | 145 / 1,325 | 114 | Oolgarra (Tusker), Ozirenth (Virindi), Vrekkit (Drudge) |

- A boss comes back after 15 minutes. It gives as many essences as its tier, 5 to 10 coins and 10 times the experience, and 2 quest bonus points the first time.
- From tier 6, whoever gets essences also has a chance of 1 in 10 to find an [Imbuing Crucible](TINKERING.md).
- A [player of the tier](CREATURES.md#which-player-a-tier-is-made-for) lives 30 to 60 seconds against a boss without healing, and needs about a minute to beat it. So one player can do it with healing. A mage needs Imperil and a vulnerability.
- The other creatures are three small steps, as in [CREATURES.md](CREATURES.md#the-ladder). The casters are the hardest. Next to a creature, 3 or 4 usually attack at once, and up to 11 in the fullest rooms.
- Creatures in the Citadels come back after about 1.5 minutes, in the others after 2.5, with a `dungeon_respawn_speed` of 2.

| Weenie | Name | Level | Health |
|---|---|---|---|
| 4502151 | Glimmering Banderling Guard | 300 | 1,600 |
| 4502152 | Glimmering Banderling Raider | 310 | 1,200 |
| 4502159 | Harrgul, Glimmering Captain | 320 | 4,300 |
| 4502161 | Glimmering Mosswart Barker | 300 | 440 |
| 4502162 | Glimmering Mosswart Mudlurk | 310 | 330 |
| 4502163 | Glimmering Mosswart Shaman (casts spells) | 315 | 220 |
| 4502169 | Blugrik, Glimmering Chief | 320 | 900 |
| 4502211 | Kindled Lithos | 325 | 1,100 |
| 4502212 | Kindled Gigas | 335 | 1,200 |
| 4502213 | Kindled Obeloth (casts spells) | 340 | 700 |
| 4502219 | Tharkul, Kindled Warlord | 345 | 6,300 |
| 4502221 | Kindled Tusker Guard | 325 | 1,100 |
| 4502222 | Kindled Tusker Slave | 335 | 940 |
| 4502229 | Mugrah, Kindled Silverback | 345 | 4,000 |
| 4502231 | Kindled Virindi Servant (casts spells) | 340 | 900 |
| 4502239 | Ixelun, Kindled Master (casts spells) | 345 | 4,900 |
| 4502241 | Kindled Drudge Stalker | 325 | 890 |
| 4502242 | Kindled Drudge Ravener | 335 | 780 |
| 4502249 | Skrik, Kindled Ravager | 345 | 4,400 |
| 4502371 | Gleaming Essa Sclavus | 350 | 1,900 |
| 4502372 | Gleaming Sata Sclavus | 365 | 1,600 |
| 4502373 | Gleaming Aste Sclavus (casts spells) | 385 | 690 |
| 4502379 | Ssithrak, Gleaming Hierophant | 395 | 5,400 |
| 4502411 | Blazing Extas | 400 | 3,200 |
| 4502412 | Blazing Amploth | 415 | 2,600 |
| 4502413 | Blazing Laigus (casts spells) | 435 | 1,500 |
| 4502419 | Brennoth, Blazing Warlord | 445 | 12,200 |
| 4502551 | Searing Banderling Guard | 450 | 5,700 |
| 4502552 | Searing Banderling Raider | 465 | 4,100 |
| 4502559 | Grashak, Searing Captain | 495 | 13,000 |
| 4502561 | Searing Mosswart Barker | 450 | 1,600 |
| 4502562 | Searing Mosswart Mudlurk | 465 | 1,100 |
| 4502563 | Searing Mosswart Shaman (casts spells) | 485 | 590 |
| 4502569 | Morglub, Searing Chief | 495 | 2,800 |
| 4502611 | Incandescent Montok | 500 | 4,900 |
| 4502612 | Incandescent Raider | 525 | 3,600 |
| 4502613 | Incandescent Bokrok (casts spells) | 550 | 1,700 |
| 4502619 | Urgrath, Incandescent Warlord | 570 | 9,000 |
| 4502621 | Incandescent Tusker Guard | 500 | 3,600 |
| 4502622 | Incandescent Tusker Slave | 525 | 2,300 |
| 4502629 | Boorgo, Incandescent Silverback | 570 | 8,600 |
| 4502631 | Incandescent Virindi Servant (casts spells) | 550 | 1,400 |
| 4502639 | Thelvaas, Incandescent Master (casts spells) | 570 | 6,300 |
| 4502641 | Incandescent Drudge Stalker | 500 | 2,900 |
| 4502642 | Incandescent Drudge Ravener | 525 | 2,000 |
| 4502649 | Gnashtooth, Incandescent Ravager | 570 | 10,800 |
| 4502771 | Sunforged Essa Sclavus | 575 | 7,700 |
| 4502772 | Sunforged Sata Sclavus | 600 | 5,600 |
| 4502773 | Sunforged Aste Sclavus (casts spells) | 625 | 3,500 |
| 4502779 | Tchessak, Sunforged Hierophant | 645 | 18,000 |
| 4502811 | Starborn Tiatus | 650 | 9,800 |
| 4502812 | Starborn Juggernaut | 675 | 7,300 |
| 4502813 | Starborn Kroktok (casts spells) | 700 | 4,600 |
| 4502819 | Karsoth, Starborn Warlord | 720 | 22,500 |
| 4502951 | Astral Banderling Guard | 725 | 18,000 |
| 4502952 | Astral Banderling Raider | 750 | 15,000 |
| 4502959 | Brakkur, Astral Captain | 795 | 46,800 |
| 4502961 | Astral Mosswart Barker | 725 | 5,500 |
| 4502962 | Astral Mosswart Mudlurk | 750 | 4,400 |
| 4502963 | Astral Mosswart Shaman (casts spells) | 775 | 2,600 |
| 4502969 | Swarrg, Astral Chief | 795 | 8,600 |
| 4503011 | Resplendent Titan | 800 | 16,000 |
| 4503012 | Resplendent Sentinel | 825 | 13,000 |
| 4503013 | Resplendent Tukora (casts spells) | 850 | 7,700 |
| 4503019 | Vorundar, Resplendent Warlord | 870 | 51,300 |
| 4503021 | Resplendent Tusker Guard | 800 | 12,000 |
| 4503022 | Resplendent Tusker Slave | 825 | 9,700 |
| 4503029 | Oolgarra, Resplendent Silverback | 870 | 36,000 |
| 4503031 | Resplendent Virindi Servant (casts spells) | 850 | 7,600 |
| 4503039 | Ozirenth, Resplendent Master (casts spells) | 870 | 28,400 |
| 4503041 | Resplendent Drudge Stalker | 800 | 11,000 |
| 4503042 | Resplendent Drudge Ravener | 825 | 8,700 |
| 4503049 | Vrekkit, Resplendent Ravager | 870 | 26,100 |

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

1. Every creature that drops cores has its tier in `PropertyInt` 45004.
2. A boss also has `PropertyBool` 45004, and a quest `LumBoss<Kind><Tier>`, such as `LumBossLugian02`, in `sql/quests/LumBosses.sql`. Its time is how often a player can have the essences.
3. The stone's `PropertyFloat` 138 is its damage.
4. For the quest bonus and `/qb loc`, add the boss's quest to `Content/quest-points.json`.

`creature-tools/gen.py` and then `creature-tools/slayer.py` made the files, outside this repository. The second one needs a database with ACE's own world only.
