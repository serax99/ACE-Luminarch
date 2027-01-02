# Dungeons of the week

Three forgotten dungeons wake up each Monday at midnight UTC: an easy, a middle and a hard one. They send players to places they would never visit otherwise. One visit is enough, and nobody gains anything by staying.

## How it works

1. **Talk to Maelis Thorne** in the Marketplace. She gives a letter that tells of the three places, with their coordinates.
2. **Look for the smoke between the standing stones** near the entrance of the original dungeon. The way in is a turning column of smoke, grey for the easy dungeon, red for the middle and orange for the hard one.
3. **Defeat half of the creatures.** Then the boss appears. If no player is within 40 meters, a message tells the direction once a minute.
4. **Defeat the boss.** Experience, luminance and Radiance come at once. Everyone who is paid gets an echo in their pack, and the loot is on the body.
5. **Bring the echo to Maelis.** She gives Luminarch Coins for it, and it counts for the achievement "Return trophies to Maelis".

- **A private copy** opens for each player or fellowship. Fellows can follow through the same portal, also later, and come back after they have died. Each needs the level or progress that the dungeon asks for.
- **Once a week for each account,** whichever dungeon it was. Who was paid already can help others, but gets nothing.
- **Only the boss gives something.** The other creatures give no experience, loot or coins, don't count for the codex or achievements, and don't come back.
- **Ten minutes after the boss** the copy closes, and everybody is brought out. A copy nobody finishes closes after three hours.
- **Dying** is as everywhere else. The corpse is brought to the entrance when the copy closes.
- **The echo** can't be traded and isn't lost by dying. It doesn't expire. If the pack is full, it lies at the player's feet.

## Who can go, and what it pays

| | Who | Experience | Luminance | Radiance | Coins |
|---|---|---|---|---|---|
| Easy | from level 15 | 20% of a level, as for level 79 at most | | | 10 |
| Middle | from level 80 | 20% of a level, as for level 274 at most | | | 25 |
| Hard, tier 1 | from level 275 | 300 million | 3.5 million | 500 | 60 |
| Hard, tier 2 | see below | 380 million | 8 million | 1,000 | 67 |
| Hard, tier 3 | see below | 470 million | 25 million | 1,500 | 73 |
| Hard, tier 4 | see below | 590 million | 30 million | 2,000 | 80 |
| Hard, tier 5 | see below | 730 million | 55 million | 3,000 | 87 |
| Hard, tier 6 | see below | 920 million | 100 million | 5,000 | 93 |
| Hard, tier 7 | see below | 1.1 billion | 120 million | 7,500 | 100 |
| Hard, tier 8 | see below | 1.4 billion | 170 million | 10,000 | 107 |
| Hard, tier 9 | see below | 1.8 billion | 220 million | 15,000 | 113 |
| Hard, tier 10 | see below | 2.2 billion | 280 million | 25,000 | 120 |

In the hard dungeon, the portal offers the highest tier that the player can enter. Answering no offers an easier one. In a fellowship it begins with the weakest fellow who stands there. Tiers 2 to 10 need the same Enlightenments or Creature augmentations as the [portals of our tiers](CREATURES.md), and pay four times what a tusk or pincer of the tier does.

The body has loot like that of five of the creatures there, and of three more for each further player who is paid, 20 at most. In the hard dungeon, each of them adds a 5% chance of a slayer core of the tier.

## Week 1

| | Dungeon | Where | Creatures | Boss |
|---|---|---|---|---|
| Easy | Dungeon Mei | 36.9S 70.3E | 53 | Shun-Wei, the Name-Caller: level 25, or 50 if somebody is level 35 or more |
| Middle | Rampage Bluff | 1.3S 84.9E | 57 | Groth, King of the Bluff: level 115, or 185 if somebody is level 140 or more |
| Hard | Tainted Grotto | 17.8S 50.6E | 80 | Tavik's shadow, in ten tiers |

There is only this one week so far, so it comes again each Monday.

**How strong the bosses are:** each further player gives them 60% more health. Measured with simulated players who wear the best gear of their level, have all spells on them and don't weaken the boss first:

- **Tavik** kills a player who doesn't heal in 35 to 65 seconds, and takes 1.5 to 2.5 minutes to beat.
- **Groth** takes one to two minutes. Such a player evades nearly all of his blows. One with ordinary gear doesn't.
- **Shun-Wei** was not measured. His health and spells are those of an original Lich and High Acolyte, with more health.

## For admins

| Command | What it does | Default |
|---|---|---|
| `/modifybool weekly_dungeons false` | No portals, and Maelis has no letter. Open copies go on | true |

The log has a line with `Dungeons of the week` for each boss that falls, with the players and how many were paid. The table `weekly_dungeon_win` has who was paid in which week.

**To add a week:** [weekly-dungeons.json](Content/weekly-dungeons.json) has the weeks in order, and begins again after the last. Each has a letter and three dungeons with the places of the portal, the exit, the entrance, the boss and the creatures. `creature-tools/weekly.py` makes it from the original dungeons, with the letter, bosses, portals and echoes.

## Code

`WeeklyDungeonList` has the list and the rules, `WeeklyDungeons` the portals, entry, payment and Maelis, `WeeklyRun` one copy with its creatures and boss, `Creature_WeeklyDungeons` the loot, and `WeeklyDungeonDatabase` the winners. The copies are the private runs of [VARIATIONS-PLAN.md](VARIATIONS-PLAN.md). These and `WeeklyDungeonTests` are ours. The edits to ACE's files are marked `// Luminarch: dungeons of the week`.

| Weenies | What |
|---|---|
| 4500462 to 4500464 | The portals |
| 4500465 and 4500466 | The standing stones |
| 4500470 | Maelis Thorne |
| 4500471 to 4500482 | The echoes |
| 4500483 | The letter of week 1 |
| 4504001 to 4504004 | Shun-Wei and Groth |
| 4504011 to 4504020 | Tavik |
