# Lessons

The five Professors of Magic are shops. A player opens the shop, picks any levels of spells, and learns them as soon as they pay.

## How it works

- Each professor sells seven lessons, one for each level of spells. Any number of levels can be bought at once, in any order.
- No skill is needed, so a player can buy everything early and grow into it.
- Nothing goes into the pack. A lesson works with a full pack too.
- The price is in pyreals. What the player doesn't carry comes from the [bank](BANK.md).
- The shop leaves out lessons whose spells the player already knows. If a player knows only a part of them, the lesson costs its full price.

| Level | Creature (53382) | Item (53383) | Life (53384) | War (53381) | Void (53385) |
|---|---|---|---|---|---|
| I | 5,000 | 2,000 | 5,000 | 2,000 | 1,000 |
| II | 20,000 | 10,000 | 15,000 | 5,000 | 2,000 |
| III | 75,000 | 50,000 | 75,000 | 40,000 | 10,000 |
| IV | 500,000 | 200,000 | 250,000 | 200,000 | 50,000 |
| V | 750,000 | 400,000 | 500,000 | 400,000 | 100,000 |
| VI | 5,000,000 | 2,000,000 | 3,000,000 | 2,000,000 | 500,000 |
| VII | 10,000,000 | 4,000,000 | 6,000,000 | 4,000,000 | 1,000,000 |
| All | 16,350,000 | 6,662,000 | 9,845,000 | 6,647,000 | 1,663,000 |

These are ACE's prices, which had to be paid in trade notes. ACE also asked for a skill of 1 to 250. The lessons teach the same spells as before.

## Changing or adding lessons

| Lessons | Numbers |
|---|---|
| Creature Magic | 4500011 to 4500017 |
| Item Magic | 4500021 to 4500027 |
| Life Magic | 4500031 to 4500037 |
| War Magic | 4500041 to 4500047 |
| Void Magic | 4500051 to 4500057 |

They are in `Content/sql/weenies`, with one file for each school. The price is int 19, and the spells are in `weenie_properties_spell_book`.

Any weenie with bool 45002 (`Lesson`) and bool 51 (`VendorService`) is a lesson, and any vendor can sell it. The code is in `Managers/Lessons.cs`, and the edits to ACE's files are marked `// Luminarch: lessons`.
