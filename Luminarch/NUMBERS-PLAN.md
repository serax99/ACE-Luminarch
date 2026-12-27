# Plan for the open numbers

Status: **a proposal** from 2026-12-27. Nothing is changed yet.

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

**The prices stay as they are for now:** 100,000 more for each augmentation, and 100 million, 1 billion and 2 billion times the number for enlightenments from 51, 151
and 301. What they should be depends on how much the content gives, so that comes first.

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

One thing to build before luminance goes up: **a rule in place of single changes.** Few of ACE's monsters give any luminance: 39 of the 234 kinds from level 265 to 299. A setting such as "monsters from level 200 on give at least
this much" reaches all of them and survives ACE's updates of the world database.

## Before it is changed

- **The growth of the levels must be settled before real players pass level 275.** It can be made cheaper later, but dearer levels would hold players up.
- **The bonus of present characters drops at once** with the lower quest bonus. That only affects test characters now.
- It is better to begin a little slow. Making things faster later pleases everybody.
