# Creatures

82 creatures for players beyond the original game, in ten tiers. They are files in `Content/sql/weenies`, 4501011 to 4501113: 4501000 + 10 x tier + a number.
Every tier has a Tusker or an Olthoi, with a [dungeon and a quest](#dungeons-and-quests) of its own. The Tuskers, the Olthoi and [the creatures that live with them](#the-creatures-that-live-with-them) are in
the dungeons and [around their portals](#the-land-around-the-portals). The other 27, such as the Banderling, have no place of their own yet, except the Resplendent Virindi. To see one, use `@create 4501011` and kill it or `@delete` it afterwards: what `@create` makes stays in the world, even over a restart.

They are made for two of our rules: [skills above 600](FIGHT-SKILLS.md), and what Item augmentations add to [Heart Seeker and Defender](AUGMENTATIONS.md#how-it-works). Without
them, creatures from tier 3 on hardly ever hit a player.

## The ladder

The first word of the name tells the tier. Within a tier, each creature is a small step harder than the one before it, about a third of the way to the next tier. The third one casts spells.
Tuskers and Olthoi are always as hard as the first creature of their tier.

| Tier | Name | Level | Creatures |
|---|---|---|---|
| 1 | Glimmering | 300 to 315 | **Tusker**, Banderling, Armoredillo, Drudge |
| 2 | Kindled | 325 to 340 | **Olthoi**, Golem, Reedshark, Mosswart |
| 3 | Gleaming | 350 to 385 | **Tusker**, Lugian, Gromnie, Sclavus |
| 4 | Blazing | 400 to 435 | **Olthoi**, Skeleton, Margul, Elemental |
| 5 | Searing | 450 to 485 | **Tusker**, Burun, Virindi |
| 6 | Incandescent | 500 to 550 | **Olthoi**, Golem, Ruschk, Undead |
| 7 | Sunforged | 575 to 625 | **Tusker**, Lugian, Mukkir |
| 8 | Starborn | 650 to 700 | **Olthoi**, Moarsman, Shadow |
| 9 | Astral | 725 to 775 | **Tusker**, Gromnie, Burun, Wisp |
| 10 | Resplendent | 800 to 850 | **Olthoi**, **Tusker**, Skeleton, Banderling, Virindi |

## The creatures that live with them

As around the original dungeons. The second Tusker or Olthoi and the Reaper or Mercenary are a third of a tier harder than the first, and the caster two thirds.

| Tiers | Second Tusker or Olthoi | Others |
|---|---|---|
| 1, 3, 5, 7, 9, 10 | Crimsonback, Goldenback, Rampager, Assailer, Devastator, Annihilator | Chittick, Reaper, Sycophant (casts spells) |
| 2, 4, 6, 8, 10 | Olthoi Worker, Soldier, Noble, Eviscerator, Piercer | Carenzi, Mercenary, Hea Shaman (casts spells) |

Their numbers end in 6, 7, 8 and 9 in this order. For the Olthoi of tier 10 they are 4501110 to 4501113. The Mercenary hits as hard as its sword says: 4500302, 304, 306, 308 and 310, which it never drops.

## Which player a tier is made for

| Tier | Creature augmentations | Item and Life, each | Weapon | Each defense | Enlightenments |
|---|---|---|---|---|---|
| 1 | 0 | 0 | 0 | 0 | 0 |
| 2 | 50 | 25 | 25 | 10 | 10 |
| 3 | 100 | 50 | 50 | 25 | 20 |
| 4 | 200 | 100 | 100 | 50 | 35 |
| 5 | 300 | 125 | 150 | 75 | 50 |
| 6 | 450 | 150 | 200 | 100 | 70 |
| 7 | 650 | 200 | 300 | 150 | 90 |
| 8 | 850 | 250 | 400 | 200 | 110 |
| 9 | 1,100 | 300 | 500 | 250 | 130 |
| 10 | 1,400 | 350 | 600 | 300 | 150 |

Such a player, with good gear and level 8 spells but **without healing and without weakening the creature first**, beats the first creature in about 5 to 15 seconds, usually beats the
second, has an even fight with the third, and loses to the next tier. Three at once are too many without healing.

## Dungeons and quests

Each dungeon is a copy of an original one, in variation 2, with our creatures at the original places and about as many again between them. In tiers 2, 6 and 8, which are
small, it is one and a half times as many. The original dungeon stays as it is.

| Tier | Dungeon | Portal | Copy of | Creatures | Of the second kind | With a trophy |
|---|---|---|---|---|---|---|
| 1 | Glimmering Tusker Burrow | 4500221 | Tusker Burrow (5748) | 84 | 21 | 5 |
| 2 | Kindled Dark Lair | 4500222 | The Dark Lair (0283) | 57 | 17 | 3 |
| 3 | Gleaming Tusker Lodge | 4500223 | Tusker Lodge (5749) | 114 | 28 | 4 |
| 4 | Blazing Crumbling Empyrean Mansion | 4500224 | Crumbling Empyrean Mansion (6679) | 124 | 29 | 3 |
| 5 | Searing Tusker Cave | 4500225 | Tusker Cave (5B46) | 162 | 40 | 4 |
| 6 | Incandescent Ancient Empyrean Grotto | 4500226 | Ancient Empyrean Grotto (027C) | 100 | 30 | 2 |
| 7 | Sunforged Tusker Cavern | 4500227 | Tusker Cavern (5C43) | 126 | 31 | 4 |
| 8 | Starborn Olthoi Nest | 4500228 | An Olthoi Soldier Nest (0282) | 105 | 31 | 3 |
| 9 | Astral Tusker Habitat | 4500229 | Tusker Habitat (5B47) | 114 | 28 | 4 |
| 10 | Resplendent Olthoi Mound | 4500230 | Hive Warrior Mound (586E) | 136 and 14 Resplendent Virindi | 32 | 4 |
| 10 | Resplendent Tusker Barracks | 4500231 | Tusker Barracks (5A48) | 108 | 27 | 5 |

The portals stand in the normal world, see below. Each exit (4500261 to 4500271) leads back to the portal of its dungeon.
To place another portal, stand where it should be and type `@createinst 4500221`, with the number from the table. It leads to our dungeon by itself, so `/variation portal` isn't needed.

**What a portal needs:** enlightenments and Creature augmentations, but no level, except for tier 1. Players see it when they examine the portal.

| Tier | Level | Enlightenments | Creature augmentations |
|---|---|---|---|
| 1 | 235 | 0 | 0 |
| 2 | | 5 | 25 |
| 3 | | 15 | 75 |
| 4 | | 28 | 150 |
| 5 | | 43 | 250 |
| 6 | | 60 | 375 |
| 7 | | 85 | 600 |
| 8 | | 105 | 800 |
| 9 | | 125 | 1,040 |
| 10, both | | 145 | 1,325 |

That is roughly the weakest player who can still win against one creature at a time, with constant healing and other augmentations to match. It is calculated from measured damage, not played.
It is `PropertyInt` 45002 (enlightenments) and 45003 (Creature augmentations) of the portal's weenie, and works for any portal. Portals summoned from it need the same.

**The quest:** a few of the creatures carry a tusk or a pincer, always at the same places, as in the original dungeons. A player can take one of each kind every 20 hours.
Brighteyes, the Tailor in Oolutanga's Refuge takes the tusks, and Behdo Yii in Redspire the pincers. The reward is worth about 25 kills:

| Tier | Experience | Luminance | Coins | Radiance |
|---|---|---|---|---|
| 1 | 75,000,000 | 875,000 | 5 | 125 |
| 2 | 95,000,000 | 2,000,000 | 5 | 250 |
| 3 | 117,500,000 | 6,250,000 | 6 | 375 |
| 4 | 147,500,000 | 7,500,000 | 6 | 500 |
| 5 | 182,500,000 | 13,750,000 | 7 | 750 |
| 6 | 230,000,000 | 25,000,000 | 7 | 1,250 |
| 7 | 275,000,000 | 30,000,000 | 8 | 1,875 |
| 8 | 350,000,000 | 42,500,000 | 8 | 2,500 |
| 9 | 450,000,000 | 55,000,000 | 9 | 3,750 |
| 10 | 550,000,000 | 70,000,000 | 10 | 6,250 |

Each quest also gives 6 quest bonus points, once for each account. Experience and luminance get the usual bonuses on top.

- The creature with the trophy is a weenie of its own, 200 above the other one. **Change both in the same way.**
- The trophies are 4500201 to 4500211, their timers and the turn-ins are in `Content/sql/quests/LumTrophies.sql`, and the dungeons in `Content/variations/2`.
- The Radiance is `PropertyFloat` 45001 of the trophy. The other rewards are in `LumTrophies.sql`.

Thirteen more dungeons, one to three for each tier, have bosses instead of trophies: Lugian Citadels, Black Spawn Dens, Murk Warrens and Sclavus Cathedrals. They and their creatures, 4502151 to 4503049, are in [SLAYER-STONES.md](SLAYER-STONES.md).

## The land around the portals

In the normal world, with our creatures in place of ACE's random spawns. In each area, the lower tier has the outside and the higher one the middle.

| Area | Tiers | Portals | Spawns |
|---|---|---|---|
| Southeast of Aphus Lassel, middle island | 1, 3 | F173 [44 112], F171 [168 144] | 89, 102 |
| The same, south end of the western island | 5, 7 | ED71 [132 88], EF6D [168 72] | 375, 145 |
| The same, east island | 9, 10 (Barracks) | F471 [60 156], F36D [140 188] | 110, 82 |
| Marescent Plateau west of the river, north | 2, 4 | 1AB9 [172 104], 19B8 [160 188] | 28, 29 |
| The same, south | 6, 8, 10 (Mound) | 1AB7 [176 4], 19B5 [152 132], 18B5 [132 188] | 72, 39, 30 |

- **A spawn** is a generator, 4500241 to 4500251, one for each dungeon. It makes a Tusker seven of ten times or an Olthoi eight of ten times, of the first or the second kind, else one of the others that live with them. A new one comes about 10 minutes
  after a kill, as with ACE's.
- **Left empty:** 36 m around our portals, 48 m between areas of different tiers, 100 m around the portal to the Tusker Lacuna, and 72 m along the usual ways to the Tusker Lacuna and to the original
  Olthoi dungeons north of the plateau. Players of a low level can still go there. A sign (4500281, 4500282) on each way warns them.
- **What is gone:** 1,101 of ACE's random spawns, among them most of the Southwest Marae ones with their Tumerok and Olthoi swarms. ACE's placed creatures, such as the Hea camp in 18B5, are still there.
- The files are `sql/encounters/LumTuskerOlthoi.sql`, the generators, exits and signs in `sql/weenies`, and `sql/landblocks` for the portals and signs. `creature-tools/overworld.py` made them, outside this repository.
- `/addenc` and `/removeenc` save ACE's own kind of file, `sql/encounters/F173.sql`. That would replace what our file does in this landblock.

## Numbers

| Weenie | Name | Level | Health | Experience | Luminance | Coins | Radiance |
|---|---|---|---|---|---|---|---|
| 4501011 | Glimmering Banderling | 300 | 1,300 | 3,000,000 | 35,000 | 0.15 | 5 |
| 4501012 | Glimmering Armoredillo | 310 | 950 | 3,200,000 | 46,000 | 0.155 | 6 |
| 4501013 | Glimmering Drudge | 315 | 820 | 3,500,000 | 61,000 | 0.16 | 8 |
| 4501014 | Glimmering Tusker | 300 | 850 | 3,000,000 | 35,000 | 0.15 | 5 |
| 4501016 | Glimmering Crimsonback | 310 | 660 | 3,200,000 | 46,000 | 0.155 | 6 |
| 4501017 | Glimmering Chittick | 300 | 510 | 3,000,000 | 35,000 | 0.15 | 5 |
| 4501018 | Glimmering Reaper | 310 | 940 | 3,200,000 | 46,000 | 0.155 | 6 |
| 4501019 | Glimmering Sycophant | 315 | 440 | 3,500,000 | 61,000 | 0.16 | 8 |
| 4501021 | Kindled Golem | 325 | 910 | 3,800,000 | 80,000 | 0.166 | 10 |
| 4501022 | Kindled Reedshark | 335 | 1,800 | 4,000,000 | 120,000 | 0.171 | 11 |
| 4501023 | Kindled Mosswart | 340 | 730 | 4,400,000 | 170,000 | 0.176 | 13 |
| 4501024 | Kindled Olthoi | 325 | 1,100 | 3,800,000 | 80,000 | 0.166 | 10 |
| 4501026 | Kindled Olthoi Worker | 335 | 1,300 | 4,000,000 | 120,000 | 0.171 | 11 |
| 4501027 | Kindled Carenzi | 325 | 1,300 | 3,800,000 | 80,000 | 0.166 | 10 |
| 4501028 | Kindled Mercenary | 335 | 1,300 | 4,000,000 | 120,000 | 0.171 | 11 |
| 4501029 | Kindled Hea Shaman | 340 | 610 | 4,400,000 | 170,000 | 0.176 | 13 |
| 4501031 | Gleaming Lugian | 350 | 2,000 | 4,700,000 | 250,000 | 0.181 | 15 |
| 4501032 | Gleaming Gromnie | 365 | 1,500 | 5,000,000 | 270,000 | 0.186 | 17 |
| 4501033 | Gleaming Sclavus | 385 | 2,500 | 5,400,000 | 280,000 | 0.191 | 18 |
| 4501034 | Gleaming Tusker | 350 | 1,800 | 4,700,000 | 250,000 | 0.181 | 15 |
| 4501036 | Gleaming Goldenback | 365 | 1,500 | 5,000,000 | 270,000 | 0.186 | 17 |
| 4501037 | Gleaming Chittick | 350 | 1,300 | 4,700,000 | 250,000 | 0.181 | 15 |
| 4501038 | Gleaming Reaper | 365 | 2,500 | 5,000,000 | 270,000 | 0.186 | 17 |
| 4501039 | Gleaming Sycophant | 385 | 670 | 5,400,000 | 280,000 | 0.191 | 18 |
| 4501041 | Blazing Skeleton | 400 | 2,300 | 5,900,000 | 300,000 | 0.197 | 20 |
| 4501042 | Blazing Margul | 415 | 2,800 | 6,300,000 | 370,000 | 0.202 | 23 |
| 4501043 | Blazing Elemental | 435 | 2,200 | 6,800,000 | 450,000 | 0.207 | 26 |
| 4501044 | Blazing Olthoi | 400 | 1,500 | 5,900,000 | 300,000 | 0.197 | 20 |
| 4501046 | Blazing Olthoi Soldier | 415 | 2,600 | 6,300,000 | 370,000 | 0.202 | 23 |
| 4501047 | Blazing Carenzi | 400 | 2,600 | 5,900,000 | 300,000 | 0.197 | 20 |
| 4501048 | Blazing Mercenary | 415 | 2,200 | 6,300,000 | 370,000 | 0.202 | 23 |
| 4501049 | Blazing Hea Shaman | 435 | 980 | 6,800,000 | 450,000 | 0.207 | 26 |
| 4501051 | Searing Tusker | 450 | 3,500 | 7,300,000 | 550,000 | 0.212 | 30 |
| 4501052 | Searing Burun | 465 | 2,600 | 7,900,000 | 670,000 | 0.217 | 36 |
| 4501053 | Searing Virindi | 485 | 5,000 | 8,500,000 | 820,000 | 0.222 | 42 |
| 4501056 | Searing Rampager | 465 | 2,600 | 7,900,000 | 670,000 | 0.217 | 36 |
| 4501057 | Searing Chittick | 450 | 1,900 | 7,300,000 | 550,000 | 0.212 | 30 |
| 4501058 | Searing Reaper | 465 | 4,200 | 7,900,000 | 670,000 | 0.217 | 36 |
| 4501059 | Searing Sycophant | 485 | 1,400 | 8,500,000 | 820,000 | 0.222 | 42 |
| 4501061 | Incandescent Golem | 500 | 1,400 | 9,200,000 | 1,000,000 | 0.228 | 50 |
| 4501062 | Incandescent Ruschk | 525 | 4,600 | 9,900,000 | 1,100,000 | 0.233 | 57 |
| 4501063 | Incandescent Undead | 550 | 3,600 | 11,000,000 | 1,200,000 | 0.238 | 66 |
| 4501064 | Incandescent Olthoi | 500 | 2,600 | 9,200,000 | 1,000,000 | 0.228 | 50 |
| 4501066 | Incandescent Olthoi Noble | 525 | 2,300 | 9,900,000 | 1,100,000 | 0.233 | 57 |
| 4501067 | Incandescent Carenzi | 500 | 4,400 | 9,200,000 | 1,000,000 | 0.228 | 50 |
| 4501068 | Incandescent Mercenary | 525 | 3,100 | 9,900,000 | 1,100,000 | 0.233 | 57 |
| 4501069 | Incandescent Hea Shaman | 550 | 920 | 11,000,000 | 1,200,000 | 0.238 | 66 |
| 4501071 | Sunforged Tusker | 575 | 6,600 | 11,000,000 | 1,200,000 | 0.243 | 75 |
| 4501072 | Sunforged Lugian | 600 | 8,300 | 12,000,000 | 1,400,000 | 0.248 | 83 |
| 4501073 | Sunforged Mukkir | 625 | 6,400 | 13,000,000 | 1,500,000 | 0.253 | 91 |
| 4501076 | Sunforged Assailer | 600 | 5,100 | 12,000,000 | 1,400,000 | 0.248 | 83 |
| 4501077 | Sunforged Chittick | 575 | 4,900 | 11,000,000 | 1,200,000 | 0.243 | 75 |
| 4501078 | Sunforged Reaper | 600 | 11,000 | 12,000,000 | 1,400,000 | 0.248 | 83 |
| 4501079 | Sunforged Sycophant | 625 | 3,600 | 13,000,000 | 1,500,000 | 0.253 | 91 |
| 4501081 | Starborn Olthoi | 650 | 9,800 | 14,000,000 | 1,700,000 | 0.259 | 100 |
| 4501082 | Starborn Moarsman | 675 | 13,000 | 15,000,000 | 1,900,000 | 0.264 | 114 |
| 4501083 | Starborn Shadow | 700 | 11,200 | 17,000,000 | 2,000,000 | 0.269 | 131 |
| 4501086 | Starborn Olthoi Eviscerator | 675 | 5,400 | 15,000,000 | 1,900,000 | 0.264 | 114 |
| 4501087 | Starborn Carenzi | 650 | 8,400 | 14,000,000 | 1,700,000 | 0.259 | 100 |
| 4501088 | Starborn Mercenary | 675 | 6,800 | 15,000,000 | 1,900,000 | 0.264 | 114 |
| 4501089 | Starborn Hea Shaman | 700 | 2,000 | 17,000,000 | 2,000,000 | 0.269 | 131 |
| 4501091 | Astral Gromnie | 725 | 8,100 | 18,000,000 | 2,200,000 | 0.274 | 150 |
| 4501092 | Astral Burun | 750 | 7,800 | 19,000,000 | 2,400,000 | 0.279 | 178 |
| 4501093 | Astral Wisp | 775 | 14,000 | 21,000,000 | 2,600,000 | 0.284 | 211 |
| 4501094 | Astral Tusker | 725 | 12,000 | 18,000,000 | 2,200,000 | 0.274 | 150 |
| 4501096 | Astral Devastator | 750 | 8,700 | 19,000,000 | 2,400,000 | 0.279 | 178 |
| 4501097 | Astral Chittick | 725 | 8,200 | 18,000,000 | 2,200,000 | 0.274 | 150 |
| 4501098 | Astral Reaper | 750 | 19,000 | 19,000,000 | 2,400,000 | 0.279 | 178 |
| 4501099 | Astral Sycophant | 775 | 4,700 | 21,000,000 | 2,600,000 | 0.284 | 211 |
| 4501101 | Resplendent Skeleton | 800 | 13,000 | 22,000,000 | 2,800,000 | 0.29 | 250 |
| 4501102 | Resplendent Banderling | 825 | 28,000 | 24,000,000 | 3,000,000 | 0.295 | 296 |
| 4501103 | Resplendent Virindi | 850 | 20,000 | 26,000,000 | 3,300,000 | 0.3 | 351 |
| 4501104 | Resplendent Olthoi | 800 | 8,000 | 22,000,000 | 2,800,000 | 0.29 | 250 |
| 4501105 | Resplendent Tusker | 800 | 15,000 | 22,000,000 | 2,800,000 | 0.29 | 250 |
| 4501106 | Resplendent Annihilator | 825 | 11,000 | 24,000,000 | 3,000,000 | 0.295 | 296 |
| 4501107 | Resplendent Chittick | 800 | 7,800 | 22,000,000 | 2,800,000 | 0.29 | 250 |
| 4501108 | Resplendent Reaper | 825 | 19,000 | 24,000,000 | 3,000,000 | 0.295 | 296 |
| 4501109 | Resplendent Sycophant | 850 | 6,500 | 26,000,000 | 3,300,000 | 0.3 | 351 |
| 4501110 | Resplendent Olthoi Piercer | 825 | 4,900 | 24,000,000 | 3,000,000 | 0.295 | 296 |
| 4501111 | Resplendent Carenzi | 800 | 11,000 | 22,000,000 | 2,800,000 | 0.29 | 250 |
| 4501112 | Resplendent Mercenary | 825 | 9,300 | 24,000,000 | 3,000,000 | 0.295 | 296 |
| 4501113 | Resplendent Hea Shaman | 850 | 4,500 | 26,000,000 | 3,300,000 | 0.3 | 351 |

- **Coins** are the average for each kill (`PropertyFloat` 45000), and **Radiance** is `PropertyFloat` 45001. Bonuses for experience and luminance come on top.
- **How long it takes:** at 400 kills an hour, which is an estimate, tier 1 drops about 60 coins an hour and tier 10 about 120. Raising Creature, Item, Life, one weapon, the three
  defenses and Duration evenly then takes about 90 hours to 100 of each, 375 to 500 and 660 to 1,000. Quests and Rafiq al-Nadim shorten that.
- They have no augmentations of their own. Their skills, damage and health are simply set to what a player of that tier can handle.
- They notice players from 9 to 12.5 m, half as far as others (`PropertyFloat` 31). Otherwise about twice as many would attack at once in the full dungeons.
- They hit with their claws and spells, except the Mercenaries, who carry swords. All drop loot of tier 8.
- They look like creatures of the original game, in other colors. The Tuskers are as large as the original ones of their dungeon, because larger ones don't fit there.
