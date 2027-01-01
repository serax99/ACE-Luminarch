# Plan for the open numbers

Status: **the three numbers in bold are the defaults** since 2026-12-27. "Now" in the tables below means before that. The luminance prices and the rewards of the Proving Grounds are still open.

## What it is based on

- **Experience:** 2.5 million for a kill, as most of ACE's monsters from level 265 on give.
- **Luminance:** see [below](#luminance). It isn't settled, as our own content and stronger rewards at the end of the original game will give much more than ACE does.
- **1,000 kills an hour,** alone. With half as many, everything takes twice as long. Low levels are slower than this.
- **4,700 quest points,** which is the Pyreal rank and most of the original game, and 10% more experience from equipment.
- Quest rewards, fellowships and stronger monsters of our own aren't counted. They make everything faster.

These are calculations, not measurements. Play tests should correct them.

## The proposal

| Setting | Now | Proposed | Why |
|---|---|---|---|
| `level_xp_growth` | 0.0142346 | **0.005** | Now, nobody could ever get far past level 750 with ACE's monsters |
| `quest_bonus_per_point` | 0.00589 | **0.0025** | Keeps beginners from outgrowing the original quests, and still rewards quests the most |
| `quest_bonus_max` | 0, no limit | 0 | The list of quests is the limit: 21.7 times with every point |
| `attribute_max_rank` | 0, no limit | 0 | The price is limit enough: with 10 enlightenments, 250 points in one attribute take about 5 hours, and 300 about 200 |
| `market_fee` | 0 | **0.05** | Takes some money out of the game again |
| `creature_reveal_share` | 0.1 | 0.1 | Can only be judged with real players |

The rewards of the Proving Grounds aren't a number yet, as there are none. The simplest way is one more kind of achievement, so that they use the same ranks and rewards.

## What it means in hours

### The quest bonus

| Quest points | Experience now | Proposed |
|---|---|---|
| 500 | 3.9 times | 2.2 times |
| 1,000 | 6.9 times | 3.5 times |
| 2,500 | 15.7 times | 7.2 times |
| 4,700 | 28.7 times | 12.8 times |
| 8,297, all | 49.9 times | 21.7 times |

### From level 1, for a character with 50 enlightenments

| Level | Now | Proposed |
|---|---|---|
| 500 | 12 hours | 8 hours |
| 1,000 | 14,400 hours | 118 hours |
| 1,500 | 17 million hours | 1,460 hours |

Without any enlightenment, the proposal takes 46 hours to level 500 and 709 to level 1,000.

The first 50 enlightenments together take 61 hours now, and 133 with the proposal.

## Luminance

**These were the prices:** 100,000 more for each augmentation, and 100 million, 1 billion and 2 billion times the number for enlightenments from 51, 151
and 301. Both have new costs now: [augmentations](#augmentations) and [enlightenments](#enlightenment). What they should be depends on how much the content gives, so that comes first.

This is how many hours of hunting each goal takes, by the luminance of one kill before bonuses. It uses the proposed quest bonus. Quests come on top.

| Goal | With enlightenments | 180, as in ACE | 1,000 | 2,000 | 5,000 | 10,000 | 100,000 |
|---|---|---|---|---|---|---|---|
| 100 of one augmentation | 10 | 100 | 18 | 9 | 4 | 2 | |
| 200 of one | 20 | 264 | 48 | 24 | 10 | 5 | |
| 2,000 of one | 100 | 7,180 | 1,290 | 646 | 258 | 129 | 13 |
| The 51st enlightenment | 50 | 335 | 60 | 30 | 12 | 6 | |
| The 100th | 99 | 362 | 65 | 33 | 13 | 7 | |
| The 151st | 150 | 3,720 | 670 | 335 | 134 | 67 | 7 |
| The 301st | 300 | 7,660 | 1,380 | 690 | 276 | 138 | 14 |

So the present prices can work, if the rewards grow with the content. A first guess:

| Content | Luminance of a kill |
|---|---|
| The end of the original game, level 200 and up | 500 to 1,000 |
| The first areas of our own | 1,000 to 2,000 |
| Areas for 100 to 200 augmentations | 5,000 |
| Areas for 400 and more | 10,000 and up |

The step at the 151st enlightenment is the exception: the price rises tenfold at once, and only monsters of about 100,000 keep up. More stages in between would smooth it.

**Luminance now goes straight into the bank,** so nothing is lost at a character's limit of usually 1.5 million. See [BANK.md](BANK.md).

**Monsters of the original game from level 200 on give at least 500.** Both numbers are settings. See [LUMINANCE.md](LUMINANCE.md).

## Enlightenment

The costs since 2026-12-27 are in [ENLIGHTENMENT.md](ENLIGHTENMENT.md#stages). The prices for enlightenments in the table above are the old ones. The aim is that an
enlightenment costs about as much time as the way back up to the level, which is 2 to 3 hours in the first 50.

| Cost | How it was chosen |
|---|---|
| Coins | 275 for the first 50, 1,050 for the first 100, 9,150 for the first 300. At 1 million pyreals each. **How many pyreals players earn in an hour isn't measured yet**, see [below](#pyreals) |
| Luminance, 10 million more each time | About 1 to 2 hours of hunting: the 100th costs 500 million, with 2,000 for a kill. The 300th costs 2.5 billion, with 10,000 for a kill |
| Radiance, 1,000 more each time | Fits if a kill gives 10 to 50, and **no bonus raises it**. The 200th takes 5,000 kills at 10, the 300th 3,000 at 50 |
| Quest points, 5,000 for the 300th | 60% of all there are |

## Augmentations

The costs since 2026-12-27 are in [AUGMENTATIONS.md](AUGMENTATIONS.md#costs). The table under Luminance uses the old prices.

- **1,000 of a kind** take 125 billion luminance, where the old prices took 50 billion. **2,000** take 595 billion instead of 200, and Radiance on top.
- The first 100 or so are about as dear as before: 0.71 billion instead of 0.5.
- If that turns out too slow, lower `curve` first. It changes the late ones much more than the early ones.

## Pyreals

On Leaftide, the ten richest characters have 298 billion pyreals in the bank on average. Without the richest, with 1.8 trillion, it is 173 billion.

For comparison, 2,000 each of Life, Creature, Item, Melee and one defense take 102,000 coins, and the first 150 enlightenments 22,726. That is about 125 billion pyreals, nearly three quarters
of what those characters have saved. So the prices are in the right range for the very end of the game, if our players earn as much. `/ach pyreals` before and after an hour of hunting shows that.

Monsters also [drop coins](AUGMENTATIONS.md#coins-from-monsters): about 10 in an hour with 1,000 kills at tier 8, worth 10 million pyreals. More than that would make the vendor, and so the use of pyreals, less important.

## Before real players come

- **The growth of the levels must be settled before real players pass level 275.** It can be made cheaper later, but dearer levels would hold players up.
- **The bonus of present characters drops at once** with the lower quest bonus. That only affects test characters now.
- It is better to begin a little slow. Making things faster later pleases everybody.
