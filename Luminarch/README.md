# Luminarch

Luminarch is a custom server built on [ACEmulator](https://github.com/ACEmulator/ACE). This folder holds
its own documents and scripts. Everything outside it follows upstream unless listed here.

- [VARIATIONS-PLAN.md](VARIATIONS-PLAN.md): the design for alternate versions of dungeons and areas
- [FELLOWSHIPS.md](FELLOWSHIPS.md): larger fellowships and `/fship`
- [QUEST-BONUS.md](QUEST-BONUS.md): more experience for doing many different quests
- [ACHIEVEMENTS.md](ACHIEVEMENTS.md): ranks from Lead to Platinum for quests, experience, kills and money, and milestones with rewards, with `/ach`
- [BANK.md](BANK.md): one bank for all characters of an account
- [BUFF-BOT.md](BUFF-BOT.md): an NPC that casts buffs for the character's level
- [LESSONS.md](LESSONS.md): the Professors of Magic sell whole levels of spells
- [LUMINANCE.md](LUMINANCE.md): what monsters of the original game give
- [RADIANCE.md](RADIANCE.md): which monsters give Radiance, the currency above luminance
- [LEVELS.md](LEVELS.md): levels above 275
- [ENLIGHTENMENT.md](ENLIGHTENMENT.md): giving up the level for lasting bonuses with `/enl`
- [ATTRIBUTES.md](ATTRIBUTES.md): attributes, health, stamina and mana above their limit with `/attr`
- [AUGMENTATIONS.md](AUGMENTATIONS.md): 13 augmentations raised with gems, the coin that buys them, and `/aug`
- [COIN-SHOP.md](COIN-SHOP.md): the vendor who sells rare goods for Luminarch Coins
- [DUNGEON-SPAWNS.md](DUNGEON-SPAWNS.md): how soon monsters come back in dungeons, and dungeons with more of them
- [SPELL-DAMAGE.md](SPELL-DAMAGE.md): what Imperil and vulnerabilities do for war and void spells
- [FIGHT-SKILLS.md](FIGHT-SKILLS.md): hitting, evading and resisting with skills above 600
- [RING-SPELLS.md](RING-SPELLS.md): players' ring spells hit every monster around them
- [CREATURES.md](CREATURES.md): our own creatures, their tiers and rewards
- [SLAYER-STONES.md](SLAYER-STONES.md): stones that make a weapon stronger against one kind of creature, and the 13 dungeons with their bosses
- [CODEX.md](CODEX.md): each account does more damage to the species it has defeated often, and learns what works against creatures, with `/codex`
- [TREASURE-MAPS.md](TREASURE-MAPS.md): monsters drop maps that lead to guarded chests, with `/treasuremap`
- [WEEKLY-DUNGEONS.md](WEEKLY-DUNGEONS.md): three private dungeons each week, with a boss, and Maelis Thorne who pays for what it leaves
- [TINKERING.md](TINKERING.md): up to 20 tinkers on an item, bags that imbue a weapon with three effects, and uses for salvage that had none
- [MILESTONE-GEAR.md](MILESTONE-GEAR.md): robes and gloves for the milestones, and how they compare with loot
- [PROVING-GROUNDS.md](PROVING-GROUNDS.md): challenges for one player, with rankings, with `/pg`
- [VAULT.md](VAULT.md): item storage for all characters of an account, with `/vault`
- [MARKET.md](MARKET.md): players sell items to each other, with `/market`
- [WEBSITE.md](WEBSITE.md): how the game server and the website work together, and how to put it on the internet safely
- [SUIT-BUILDER.md](SUIT-BUILDER.md): finds the best armor, clothing and jewelry on the website, with `/suit`
- [CUSTOM-CONTENT.md](CUSTOM-CONTENT.md): our own items, monsters, quests and placed objects, and updating ACE's world
- [BACKUPS.md](BACKUPS.md): backups of accounts and characters, and going back to one

## Branches

| Name | Purpose |
|---|---|
| `luminarch` | Our work |
| `master` | An exact copy of upstream's `master`. Never commit to it |
| `upstream` | The remote for ACEmulator/ACE. Pushing to it is disabled |

## Taking an upstream update

Do this about once a month. Start with no uncommitted changes.

```bash
git fetch upstream
git switch master && git merge --ff-only upstream/master
git switch luminarch && git merge master
./Luminarch/build-and-test.sh
```

Before merging, read what changed in the files we edit:

```bash
git diff --stat luminarch...master
```

## Rules that keep updates small

1. **Use a mod when one can do the job.** See `Source/ACE.Server/Mods`.
2. **Otherwise put the feature in new files** and add one-line calls to upstream's files. Never reformat or
   reorder upstream's code.
3. **Mark each edit to an upstream file** with `// Luminarch: <feature>`, so `git grep "Luminarch:"` lists them all.
4. **Port code from the forks by reading it, not by copying whole files over ours.** Upstream fixes are missing from the
   forks, including #4503 (item duplication and trade loss).

## Property numbers

Custom properties use **45000 to 45999** in every property enum. Neither upstream nor the Dreamweave, Leaftide and
Conquest forks use that range. A number is stored in the database, so once released it is never changed or reused.

Put our entries in one block at the top of the enum, straight after the first entry. Upstream adds at the bottom, so
the two don't conflict. `PropertyNumberTests` fails if two names ever share a number.

## Database changes

- **Shard and authentication:** add a script to `Database/Updates/Shard` or `Database/Updates/Authentication`, named
  `YYYY-MM-DD-00-Luminarch-<What>.sql`. The server applies it once.
- **World: only content, in files.** An update replaces the whole world database. Our items, monsters, quests and placed
  objects are files in `Luminarch/Content`, which the server loads at every start: see [CUSTOM-CONTENT.md](CUSTOM-CONTENT.md).
  Never add or alter tables there. Data of our own systems belongs in the shard database.

## Building and testing

`./Luminarch/build-and-test.sh` builds everything and runs the tests, with the .NET 10 SDK or with Docker. Nine upstream
tests need a MySQL server and are left out by default. About 180 more are skipped without the game's `.dat` files,
including most physics tests. To run those:

```bash
ACE_DAT_FILES=/path/to/dats ./Luminarch/build-and-test.sh
```
