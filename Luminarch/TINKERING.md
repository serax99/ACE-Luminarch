# Tinkering

Six changes to tinkering: an item can be tinkered 20 times instead of 10, a bag can imbue a weapon with three effects at once, Onyx gives Nether Rending, Tourmaline changes the element of a weapon, White Quartz lowers the workmanship of an item, and Serpentine makes a weapon heal its wielder.

## 20 tinkers

Everything else works as in the original game. Each tinker is harder than the one before, and ours go on with the same step:

| Tinker | 1 | 5 | 10 | 11 | 15 | 20 |
|---|---|---|---|---|---|---|
| Difficulty | x1 | x2 | x4.5 | x5 | x7 | x9.5 |
| Skill for an even chance, iron of workmanship 10 on a weapon of workmanship 5 | 132 | 264 | 594 | 660 | 924 | 1,254 |
| The same on a weapon of workmanship 8 | 204 | 408 | 918 | 1,020 | 1,428 | 1,938 |
| The same on a weapon of workmanship 10 | 252 | 504 | 1,134 | 1,260 | 1,764 | 2,394 |

About 150 more skill than that gives 99%, and 230 more 99.9%. A Creature augmentation gives a buffed character 2 points, one from the attributes and one from the skill, and each enlightenment 1.
Kaito Shenzu [sells full bags](COIN-SHOP.md) of workmanship 10. A tinker that fails destroys the item, as always.

## The triple imbue

A triple imbue gives a weapon **Critical Strike**, **Crippling Blow** and one kind of **rending**.

1. Get an **Imbuing Crucible**. Players who get essences from one of [our bosses](SLAYER-STONES.md#dungeons-and-bosses) of tier 6 or higher have a chance of 1 in 10 to find one.
2. Have a full bag (100) of Black Opal and one of Fire Opal in the pack, and use the crucible on a full bag of the third salvage. If there are several bags of the opals, it takes foolproof ones first, then those with the best workmanship. The game shows them before asking. To keep a foolproof opal for something else, leave it in the [vault](VAULT.md) or on another character.
3. Use the bag on a weapon in the pack. The game shows the chance and asks first.

| Salvage | Bag | Rending |
|---|---|---|
| Sunstone | 4500431 Armor | Armor. Not for casters |
| Emerald | 4500432 Acid | Acid |
| White Sapphire | 4500433 Bludgeoning | Bludgeoning |
| Aquamarine | 4500434 Cold | Cold |
| Jet | 4500435 Lightning | Lightning |
| Red Garnet | 4500436 Fire | Fire |
| Black Garnet | 4500437 Piercing | Piercing |
| Imperial Topaz | 4500438 Slashing | Slashing |
| Onyx | 4500439 Nether | Nether |

- The chance is that of one normal imbue: up to 33%, or 38% with the augmentation. **If it fails, the weapon and the bag are gone.**
- **Each foolproof salvage in the bag takes away a third of the risk**, so three can't fail. The bag's text says how many it has:

| Foolproof salvages | 0 | 1 | 2 | 3 |
|---|---|---|---|---|
| Chance | 33% | 55% | 77% | 100% |
| With the augmentation | 38% | 58% | 79% | 100% |

- Both kinds of foolproof salvage count: the rare ones (30094 to 30104) and the others (36619 to 36628, and 4500450 for Onyx).
- It counts as one tinker. It uses the better one of Weapon Tinkering and Magic Item Tinkering, and the average workmanship of the three bags.
- The weapon must come from treasure and have no imbue yet. So a weapon with one imbue can't be upgraded.
- The rending must fit the weapon's damage. A weapon without a damage type of its own takes any of them, but only a caster takes the Nether one.
- **Nether casters take any bag, but only the Nether one gives them rending.** The others give only the two critical hit effects, and the game says so before asking.
- Crucibles and bags can be traded.

### Why the critical hits are weaker

At full strength, Critical Strike and Crippling Blow multiply each other, and a weapon with both does about 2.5 times the damage. So on a weapon from a bag, each has only a part of its effect: 50% on melee weapons and bows, and 60% on casters, whose critical hits gain less.

With full skill, a melee weapon or bow then has a critical hit chance of 30% instead of 50%, and a multiplier of 3.5 instead of 6. A caster has 32% and 4.

Damage of a hit, measured at three stages of a character (level 275, 850 and 1,040). 1 is the best normal imbue with the same number of tinkers:

| | With Imperil and a vulnerability on the monster | Without |
|---|---|---|
| Heavy Weapons | 1.26 to 1.31 | 1.85 to 1.99 |
| Two Handed | 1.25 to 1.32 | 1.87 to 2.02 |
| Missile | 1.29 to 1.36 | 2.07 to 2.16 |
| War | 1.22 to 1.31 | 1.58 to 1.83 |
| Void, with the Nether bag | 1.22 to 1.29 | 1.48 to 1.83 |

Ten more tinkers add up to 14% to that, and less for stronger characters.

Weapons of the original game that have several imbues, such as Ulgrim's Sword, keep their full effects.

## Onyx and Nether Rending

Onyx had no use, and Void was the only magic without a rending. A full bag of Onyx now imbues a weapon that does nether damage, or a caster without a damage type of its own, with Nether Rending. Chance, skill and risk are those of the other rending salvages.

- It makes void bolts, streaks and arcs up to 2.5 times as strong, depending on skill, like the other rendings. Curses and other damage over time gain nothing from any rending.
- Only the stronger of rending and [vulnerability](SPELL-DAMAGE.md) counts, as for all other elements. So it helps most on monsters without a vulnerability. On weakened ones Critical Strike is as good or better, as it is for War.
- Onyx from before this change can't be used: an item keeps the data it was made with.
- **Foolproof Onyx** (4500450) is ours, as the original game has none. It can't fail, and counts in the crucible like the others. Kaito Shenzu [sells it](COIN-SHOP.md).

## Tourmaline and the element of a weapon

Tourmaline had no use. A full bag now changes the damage of a weapon in the pack to another kind by chance: slashing, piercing, bludgeoning, cold, fire, acid, lightning or nether, each as likely, and never what it does already.

- It can't fail, needs no skill, and **doesn't count as a tinker**. Only the bag is used up. The game asks first.
- It works on melee weapons, bows, crossbows, atlatls and casters from treasure, also if they have been tinkered. **Not if they are imbued**, as the rending would no longer fit, and not if they have no damage type of their own, such as a Longbow or an Orb.
- The damage and all other numbers of the weapon stay. Name and look become those of the other version. Where the game has none, such as a Blunt Flamberge, the weapon looks like the plain one, and only its icon glows in the element. Nether melee weapons, bows, crossbows and atlatls are black and don't glow. The old color comes back with another element. The particles of elements belong to the models of the game, and no nether model fits into the hand like a weapon, so there is no nether glow.
- A melee weapon that becomes slashing or piercing is the plain version again, which may do both.
- **A caster that becomes nether needs Void Magic instead of War Magic**, with the same skill, and the other way around. The game says so before asking.
- Prismatic arrows take the element of the bow, so they do nether damage with a nether bow.
- Nether weapons are good against nearly everything, but another element is better on most monsters. How much they do is in [SPELL-DAMAGE.md](SPELL-DAMAGE.md).
- Tourmaline from before this change can't be used.

## White Quartz and workmanship

White Quartz had no use. A full bag now lowers the workmanship of a weapon, caster, armor, clothing or jewelry in the pack by 1, which makes every later tinker easier.

- **The workmanship of the salvage must be at least that of the item:** 10 to 9 needs salvage of 10.00, and 5 to 4 needs 5.00 or more. 1 is the lowest.
- **There is a 10% chance that the item is destroyed.** The game shows it and asks first. It needs no skill, and doesn't count as a tinker.
- It only works on items with a workmanship, and also on those that are tinkered or imbued already.
- White Quartz from before this change can't be used.

What it is worth, with iron of workmanship 10:

| Workmanship of the weapon | Skill for an even chance at the 10th tinker | At the 20th | Weapons of workmanship 10 that get there |
|---|---|---|---|
| 10 | 1,134 | 2,394 | All |
| 9 | 1,026 | 2,166 | 90% |
| 8 | 918 | 1,938 | 81% |
| 7 | 810 | 1,710 | 73% |
| 5 | 594 | 1,254 | 59% |
| 1 | 162 | 342 | 39% |

## Serpentine and Leech

Serpentine had no use. A full bag now gives a weapon Leech: some of the damage it does to monsters comes back as health. How much depends on the Healing skill of the wielder:

| Healing | Of the damage | At most, each second | With 400 health |
|---|---|---|---|
| Untrained | 0.5% (casters 1.5%) | 1% of maximum health | 4 |
| Trained | 1% (casters 3%) | 2% | 8 |
| Specialized | 1.5% (casters 4.5%) | 3% | 12 |

- **The limit is what counts.** Without it, dual wield would get ten times as much as Void. Up to 5 seconds of it are saved up, so a slow spell or swing gives as much as many fast ones.
- It is an ordinary tinker with Weapon Tinkering, as hard as Iron. It can fail and destroy the weapon, and counts as one of the 20, but not as an imbue. So it goes together with imbues, the triple imbue and slayer stones. Early tinkers are easier, so it's best done first.
- It works on melee weapons, bows, crossbows, atlatls and casters from treasure, once on each. For dual wield, only hits with a weapon that has it count.
- Spells count for the caster in the hand, and so do curses and other nether damage over time. Bleeding and the surges of aetheria don't.
- Only health that the monster really lost counts, not what goes beyond its death. Nothing comes from other players.
- Changing the Healing skill, or losing it by enlightening, changes the strength at once.
- The chat tells how much it was, at most every 5 seconds.
- Serpentine from before this change can't be used.

## Settings

| Setting | Default | What it does |
|---|---|---|
| `@modifylong max_tinkers` | 20 | How many tinkers an item can have. Lowering it takes nothing away from items that have more |
| `@modifybool element_reroll_nether` | true | If Tourmaline can give nether. Weapons that have it already keep it |
| `@modifydouble polish_destroy_chance` | 0.1 | How often White Quartz destroys the item. 0 is never |
| `@modifydouble leech_share` | 0.01 | How much of the damage Leech gives back with trained Healing. 0 turns it off |
| `@modifydouble leech_health_per_second` | 0.02 | The most it gives in a second with trained Healing, as a share of maximum health |
| `@modifydouble leech_magic` | 3 | How much more of their damage casters give back. The limit stays |
| `@modifydouble leech_untrained` | 0.5 | How strong it is without trained Healing. 1 is the same as trained |
| `@modifydouble leech_specialized` | 1.5 | The same with specialized Healing |
| `@modifydouble crucible_chance` | 0.1 | How often a boss gives a crucible. 0 is never |
| `@modifydouble triple_imbue_weapon_share` | 0.5 | How strong the two critical hit effects are on melee weapons and bows. 1 is full strength |
| `@modifydouble triple_imbue_magic_share` | 0.6 | The same on casters |

The two shares also change weapons that players already have.

To test: `@ci 4500430` gives a crucible, `@ci 4500438` a finished bag, `@ci 21064` Onyx, `@ci 21082` Tourmaline, `@ci 21085` White Quartz, `@ci 21075` Serpentine, and `@ci 36621`, `@ci 36623` and `@ci 36624` foolproof Black Opal, Fire Opal and Imperial Topaz. Onyx, Tourmaline, White Quartz and Serpentine made this way are empty: identify the bag and type `@setproperty PropertyInt.Structure 100` to fill it.

The code is in `Tinkering.cs` and `Player_TripleImbue.cs`. Onyx has the recipe 4500001 and the mutation `3800F001 - Onyx.txt`. Tourmaline is in `WeaponElements.cs` and `Player_WeaponElements.cs`, White Quartz in `Player_Polishing.cs`, and Leech in `Leech.cs` and `Player_Leech.cs`, with the recipe 4500002 and the mutation `3800F002 - Serpentine.txt`. `creature-tools/triple.py`, outside this repository, made the item files, and `elements.py` the list of weapons. Never change the order of the list of kinds, as it sets the numbers of the bags.
