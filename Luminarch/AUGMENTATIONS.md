# Luminance augmentations

Players buy 13 augmentations with luminance, as many as they like. The idea comes from Infinite Leaftide. They come on top of ACE's own augmentations and
luminance auras, which stay as they are.

## How it works

| Command | What it does |
|---|---|
| `/aug` or `/augs` | Shows what the character has, what each one does and what the next one costs |
| `/aug war 10` | Buys 10 War augmentations, after asking. Up to 100 at once |

The cost is paid from the luminance the character carries first, then from the bank. The first three letters of a name are enough if no other name starts
with them.

| Name | What each one does |
|---|---|
| Creature | +1 to the attributes and skills that creature spells raise, or lower for enemies |
| Item | On gear: +1 armor from Impenetrability, and +1% from banes. On oneself: +0.5 damage from Blood Drinker, +0.5% from Spirit Drinker, 1 speed from Swift Killer, +1% from Hermetic Link, and up to +1% from Heart Seeker and Defender |
| Life | +1 armor, better protection, faster regeneration, +1 to heals, harms and drains. For enemies: -1 armor and +1% vulnerability |
| War, Void | +1 damage for each hit of a spell, before anything multiplies it. Void also adds 0.01 to each tick of damage over time |
| Melee, Missile | +1 damage for each hit, before anything multiplies it |
| Summon | Summoned creatures get +1 to all attributes and +1 damage when they are summoned |
| MeleeDefense, MissileDefense, MagicDefense | +1 to the defense against such attacks |
| Duration | Spells last 5% longer |
| Specialize | 1 more credit for specialized skills, above the 70 of the original game |

- **Spells on other players** aren't stronger, and neither are spells that gear casts.
- **Heart Seeker and Defender** gain less after 100 augmentations, down to 0.1% each.
- **Protection** comes ever closer to 25 points more, but never makes anybody immune.
- **After buying Creature, Item or Life**, players cast their spells again to get the better ones.
- **They are kept through enlightenment**, both with `/enl` and at ACE's own font.
- **They also work against other players.**

## Costs

The first one costs 100,000 luminance, and each one after that 100,000 more. Specialize starts at 1 million and rises by 1 million. Together, 10 of a kind cost
5.5 million, 100 cost 505 million and 1,000 cost 50 billion. A character can buy 4,000 of each, and 266 of Specialize. These costs are our own,
because Leaftide's code doesn't contain its prices.

Admins change them in game with `/augadmin`, and it works at once. `all` in place of a name changes all of them:

| Command | What it does |
|---|---|
| `/augadmin list` | Shows the terms of all augmentations |
| `/augadmin war cost 50k` | The cost of the first one |
| `/augadmin war step 20k` | How much more each one costs than the one before it |
| `/augadmin war max 1000` | The most a character can buy. Those who have more keep them |
| `/augadmin war effect 0.5` | Multiplies what they do. 2 is twice as strong, 0 turns them off |

`@modifybool aug_command false` stops the sale. What players have keeps working.

ACE doesn't limit damage or defense, so many augmentations make characters much stronger than its content expects.

## Differences from Leaftide

- **They are bought with a command** in place of gems from an NPC. Gems would be custom items, which are possible with [custom content](CUSTOM-CONTENT.md).
- **Costs rise evenly.** Leaftide multiplies them by 4 to 24 at high numbers.
- **Critical hits** get the same +1 as other hits, without a further bonus.
- **Summoned creatures** use only the Summon augmentations, not the other ones of their owner.

## Code

`Augments` has the costs and what they do to enchantments, `AugmentDatabase` the shard table `augment`, `Player_Augments` and `Creature_Augments` the
effects, and `AugmentCommands` the commands. They and `AugmentTests` are ours. The edits to ACE's files are marked `// Luminarch: augmentations`.

The numbers are kept in `PropertyInt64` 45001 to 45013, in the order of the enum `Augment`. New ones go at the end of both.

The strength of an enchantment is set when it is cast. ACE only extends a spell that is cast again, so `EnchantmentManager.Add` also updates its strength. Of two
spells with equal power, ACE now uses the stronger one, so that a spell from gear doesn't replace an augmented one. The game client may show the other one.
