# Augmentations

Players raise 13 augmentations with gems and luminance. The idea comes from Infinite Leaftide. They come on top of ACE's own augmentations and
luminance auras, which stay as they are.

## How it works

1. **Rafiq al-Nadim** (4500008) sells Luminarch Coins for **4 MMDs** each, which is a million pyreals. What a player doesn't carry in notes comes from the bank.
2. **Edric Thornwell** (4500009) sells the gems. Those for one level cost **2 to 25 coins**, see [Costs](#costs). Coins in the bank count too.
   Kaito Shenzu sells [rare goods](COIN-SHOP.md) for coins.
3. Using a gem opens a window with the cost and the question if the player wants to pay it. If something is missing, the window says how much. The luminance comes from the bank.

| Command | What it does |
|---|---|
| `/aug` or `/augs` | Shows what the character has, what each one does and what the next one costs |

Gems have to be in the packs, not in the bank. Each augmentation has four gems, which differ by the background of the icon:

| Gem | Levels at once | Background | Price |
|---|---|---|---|
| Without a number | 1 | Dark | See [Costs](#costs) |
| +10 | 10 | Copper | 10 times |
| +50 | 50 | Silver | 50 times |
| +100 | 100 | Gold | 100 times |

A large gem saves clicks, not coins or luminance: it costs the same as raising the levels one by one. It only works if all its levels fit below the maximum.

| Color | Augmentation |
|---|---|
| Blue, pinkish purple, green | Creature, Item, Life |
| Red, black | War, Void |
| Orange, gold, teal | Melee, Missile, Summon |
| Gray, white, light blue | MeleeDefense, MissileDefense, MagicDefense |
| Green and purple, many colors | Duration, Specialize |

| Name | What each one does |
|---|---|
| Creature | +1 to the attributes and skills that creature spells raise, or lower for enemies |
| Item | On gear: +1 armor from Impenetrability, and +1% from banes. On oneself: +0.5 damage from Blood Drinker, +0.5% from Spirit Drinker, 1 speed from Swift Killer, +1% from Hermetic Link, and more from Heart Seeker and Defender, see below |
| Life | +1 armor, better protection, faster regeneration, +1 to heals, harms and drains. For enemies: -1 armor and +1% vulnerability, and less after 100 |
| War, Void | +1 damage for each hit of a spell, before anything multiplies it. Void also adds 0.01 to each tick of damage over time |
| Melee, Missile | +1 damage for each hit, before anything multiplies it |
| Summon | Summoned creatures get +1 to all attributes and +1 damage when they are summoned |
| MeleeDefense, MissileDefense, MagicDefense | +1 to the defense against such attacks |
| Duration | Spells last 5% longer |
| Specialize | 1 more credit for specialized skills, above the 70 of the original game |

- **Spells on other players** aren't stronger, and neither are spells that gear casts.
- **Heart Seeker and Defender** gain 1.5% times the square root of the Item augmentations: 100 add 15%, 400 add 30%, and 1,600 add 60%. So each one adds a little less than the
  one before it, but it never ends. `@modifydouble aug_aura_rate 0.02` changes the 1.5% to 2%. Spells that are already active change when they are cast again.
- **Weakening enemies** with Imperil and vulnerabilities gains less and less after 100 Life augmentations: 1,000 count as 330, and 2,000 as 400. Otherwise
  Imperil would take armor so far below zero that nothing could survive a hit. One's own armor, heals and drains aren't limited.
- **Banes** hardly gain anything, as ACE caps the protection of a piece of armor against an element at 2, and good banes reach that alone.
- **Protection** comes ever closer to 25 points more, but never makes anybody immune.
- **After buying Creature, Item or Life**, players cast their spells again to get the better ones.
- **They are kept through enlightenment**, both with `/enl` and at ACE's own font.
- **They also work against other players.**

## Costs

Each augmentation takes three things:

- **One gem** of its kind, or a part of a larger one.
- **Luminance** from the bank, on a curve: 50,000 for the first, 15.8 million for the 100th, 281 million for the 1,000th and 669 million for the 2,000th.
- **Radiance** from the bank after the 1,000th: 5 for the 1,001st, and 5 more each time.

What a gem for one level costs depends on how much it helps:

| Gem | Coins |
|---|---|
| Life | 15 |
| Creature, Item | 12 |
| War, Void, Melee, Missile, Summon | 8 |
| MeleeDefense, MissileDefense, MagicDefense | 4 |
| Duration | 2 |
| Specialize | 25 |

All together, from the first one on:

| Of a kind | Luminance | Radiance |
|---|---|---|
| 10 | 4.4 million | |
| 100 | 711 million | |
| 500 | 26.3 billion | |
| 1,000 | 125 billion | |
| 2,000 | 595 billion | 2,502,500 |
| 4,000 | 2.8 trillion | 22,507,500 |

**Specialize** starts at 1 million luminance. All 266 take 6,650 coins and 128 billion luminance.

The luminance of the nth one is `cost` x n ^ `curve`, rounded to three digits.

A character can have 4,000 of each, and 266 of Specialize. Admins change the terms in game with `/augadmin`, and it works at once. `all` in place of a name
changes all of them:

| Command | What it does |
|---|---|
| `/augadmin list` | Shows the terms of all augmentations |
| `/augadmin war cost 50k` | The luminance of the first one. 0 for none |
| `/augadmin war curve 1.25` | How fast the luminance rises: 1 is evenly, and higher is steeper. At most 3 |
| `/augadmin war gems 0` | 0 is always one gem. With 100, each one takes a gem more after every 100. A +10 gem counts as 10 |
| `/augadmin war radiance 5 1000` | How much more Radiance each one takes, and after which one that begins. 0 for none |
| `/augadmin war max 1000` | The most a character can have. Those who have more keep them |
| `/augadmin war effect 0.5` | Multiplies what they do. 2 is twice as strong, 0 turns them off |

- `@modifybool aug_command false` stops all raising. What players have keeps working.
- `@modifybool aug_gems false` takes the gems out of the price. Luminance and Radiance stay, and players raise with a command instead: `/aug war 10` for 10 levels, at most 100 at once.

## The coin and the gems

| | Numbers | File in `Content/sql/weenies` |
|---|---|---|
| Luminarch Coin | 4500100 | `4500100 Luminarch Coin.sql` |
| Gems, in the order of the enum `Augment` | 4500101 to 4500113, +10: 4500131 to 4500143, +50: 4500151 to 4500163, +100: 4500171 to 4500183 | `4500101 Augmentation Gems.sql` |

- The value (int 19) is the price: MMDs for the coin, coins for a gem. Change `StackUnitValue` (int 15) along with it.
- Both can be traded and stay with a character that dies. No vendor buys them back.
- The bank keeps coins under the name `coins`.
- The coin can also be a reward for achievements, like any other item. A vendor takes it with did 57 (`AlternateCurrency`) = 4500100.

## Coins from monsters

Monsters can drop a coin on their corpse. The chance depends on the tier of their loot, which `@showtier` shows for the monster you examined last:

| Tier | Setting | Chance | Coins in 1,000 kills |
|---|---|---|---|
| 1 | `coin_drop_tier_1` | 0.00001 | 0.01 |
| 2 | `coin_drop_tier_2` | 0.00002 | 0.02 |
| 3 | `coin_drop_tier_3` | 0.00005 | 0.05 |
| 4 | `coin_drop_tier_4` | 0.0001 | 0.1 |
| 5 | `coin_drop_tier_5` | 0.0005 | 0.5 |
| 6 | `coin_drop_tier_6` | 0.001 | 1 |
| 7 | `coin_drop_tier_7` | 0.005 | 5 |
| 8 | `coin_drop_tier_8` | 0.01 | 10 |
| 9 | `coin_drop_tier_9` | 0.05 | 50 |

- **Changing them:** for example `@modifydouble coin_drop_tier_8 0.02`. It works at once, and 0 turns a tier off.
- **A chance of its own:** give a monster `PropertyFloat` 45000 (`CoinDropChance`), and its tier doesn't matter. Above 1, it drops several: 2.5 is two coins, and a third
  half of the time. 0 is none.
- **Monsters without random loot** have no tier, and drop none without a chance of their own.
- **One for each kill,** not for each player. No bonus raises the chance.
- **Tier 9 is only a number so far.** ACE has no loot for it, so monsters of our own need either loot tables for it or the chance above.

## Coins from quests

When an NPC gives one of these, **1 coin** comes with it:

- A'nekshay Token
- Legendary Key, Aged Legendary Key and Durable Legendary Key
- Ancient Mhoire Coin
- Celestial Hand, Eldrytch Web and Radiant Blood Trade Token

That covers about 200 rewards which players can earn every 20 hours or less often, and some others. No quest had to be changed, so ACE's updates can't undo it, and new quests of ours with
such a reward give coins as well.

| Setting | Default | What it does |
|---|---|---|
| `coin_quest_reward` | 1 | How many coins. 0 is none |
| `coin_quest_items` | the items above | Their weenie class ids. Ranges work too, but no spaces: `5,10-12` |
| `coin_quest_not_from` | `38231-38233,38547-38573,80102` | NPCs who never give any |

- **One reward for each turn-in,** even if the NPC gives several of the items at once.
- **Left out** are the society armorsmiths, who give tokens back for armor that players can buy again, the officers who trade ribbons, and the Statue of Death, which pays for
  killed players.
- **With full packs,** the coins go into the bank.
- **Chests and monsters** that hold these items give no coins with them.

An admin changes the settings in game, and they work at once: `@modifylong coin_quest_reward 2`, or `@modifystring coin_quest_not_from 38231-38233,80102`. The last one replaces the whole list.

ACE doesn't limit damage or defense, so many augmentations make characters much stronger than its content expects.

## Differences from Leaftide

- **One gem each,** and the price of the gem depends on its kind.
- **The luminance rises on a smooth curve.** Leaftide multiplies its costs by 4 to 24 at high numbers.
- **Critical hits** get the same +1 as other hits, without a further bonus.
- **Summoned creatures** use only the Summon augmentations, not the other ones of their owner.

## Code

`Augments` has the costs and what they do to enchantments, `AugmentDatabase` the shard table `augment`, `Player_Augments` and `Creature_Augments` the
effects, and `AugmentCommands` the commands. `Creature_Coins` has the drops,
and `QuestCoins` and `Player_QuestCoins` the coins from quests. They, `AugmentTests`, `CoinDropTests` and `QuestCoinTests` are ours. The edits to ACE's files are marked `// Luminarch: augmentations`.

The numbers are kept in `PropertyInt64` 45001 to 45013, in the order of the enum `Augment`. New ones go at the end of both.

The strength of an enchantment is set when it is cast. ACE only extends a spell that is cast again, so `EnchantmentManager.Add` also updates its strength. Of two
spells with equal power, ACE now uses the stronger one, so that a spell from gear doesn't replace an augmented one. The game client may show the other one.
