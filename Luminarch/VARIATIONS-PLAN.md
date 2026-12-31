# Variations plan

Status: all seven steps are done. Steps 1 to 6 have been played with the game client; step 7 only with simulated players. Based on upstream commit 6c95d966 (2026-12-24).

## Goal

The same dungeon or outdoor area can exist more than once. Each copy has its own monsters, objects and players, and
nobody sees or affects anything in another copy. There are two uses:

- **Permanent variations**, such as a harder version of an existing dungeon.
- **Private runs**, made for one player or group and removed afterwards. Proving Grounds needs these.

The idea comes from Infinite Leaftide. The code will be new, for the reasons under "Differences from Leaftide".

## The number

`Position` gains `int? Variation`.

| Value | Meaning |
|---|---|
| `null` | Not stated |
| `0` | The normal world |
| 1 and up | A permanent variation |
| below 0 | A private run. Never used again, also after a restart |

Two rules cover the 230 or so places that create a position without knowing about variations:

1. **Moving keeps the current variation.** If a new location doesn't state one, it takes the object's present one. The client
   never sends a variation, so ordinary movement can't change it.
2. **Teleporting goes to the normal world** unless the destination states a variation. Existing portals, recalls and
   lifestones therefore work unchanged. Portals, scripts and sending spells that lead to another place in the same landblock are the
   exception: they stay in the variation (`StayInVariation`), or the next room of a dungeon would be in another copy.

An object's `Location` always states its variation: `WorldObject` fills it in when a location is loaded or set. Without that,
putting a location back after a temporary change, as `Teleport` does, could pick up the wrong variation.

An object that has no location yet starts in the normal world unless told otherwise. So code that creates an object next to
another one must copy the variation. If it doesn't, `Landblock.CheckVariation` logs an error that starts with `[VARIATION]` when
the object is added directly to a landblock. The old chess code in `Game`, used only when `chess_enabled` is off, still puts
its pieces in the normal world.

The game client knows nothing about variations. To it, every copy is the same place.

## How copies stay apart

Upstream finds landblocks and cells by number, then works with the objects it found. If each copy has its own landblock and
cell objects, collision and visibility are separated without further checks. The work is in making each lookup
ask for the right copy.

- `LandblockManager` keeps its landblocks in a `LandblockTable`: an array for the normal world, as before, and a dictionary for
  the other variations.
- `LScape.get_landblock`, `get_landcell` and the other lookups by number take a variation. Physics code passes on the one held
  by the cell, position or cell array it is working with. The argument is required on purpose: a lookup that an ACE update adds
  without it won't compile, so it can't quietly use the normal world.
- `LandblockManager.GetLandblock` and `IsLoaded` without a variation mean the normal world. Houses use them. The compiler
  can't catch a mistake there, so check new uses after an update.
- ACE waits a second after a teleport before it sends the objects around the player. `Player.TrackObject` skips those of a variation
  the player has left by then.
- `AdjustCell` caches cells by dungeon number, so its key must include the variation.
- Landblock groups decide what may run on separate threads. A group must hold only one variation.

### Code that compares places by number

Such code also needs a variation check. Step 7 went through all of it. After an ACE update, check new code of these kinds:

| Kind | How it is handled |
|---|---|
| Distances, in `ACE.Entity.Position` and in the physics `Position` | `float.MaxValue` between variations. Fellowship range, chat, trade, use range, chess, pets, vendors and what monsters chase all rely on this |
| Offsets and directions (`GetOffset`, `ToGlobal`, `GetBlockDist`) | No check. Only use them for objects known to be in one variation |
| Broadcasts, signals, fog, adjacent landblocks | They start from a landblock object, whose neighbours are of its own variation |
| Generators, links, corpses, missiles, summoned portals | The new object takes the variation of what made it |
| A walk to a position (`Creature.MoveTo`) | Always within the creature's variation |
| Teleports by scripts and sending spells | `StayInVariation` |
| Checks on being on a house's property, and the house rules for fighting | Never apply in a variation, as houses are only in the normal world. The barrier around a house's rooms does (see "Object IDs") |
| `HousePortal`, `/addenc`, `Game` (old chess) | Only for the normal world |

A script that sets a player's lifestone (`SetSanctuaryPosition`) sets it in the normal world.

Each loaded copy of a landblock takes about 1.3 to 1.4 MB for its cells and scenery, before any monsters or items. That was
measured on a dungeon with 279 rooms and on Holtburg. An outdoor copy also loads its neighbours, so one player outdoors
needs at least nine landblocks, or about 13 MB.

## Object IDs

Each object placed in the world has a fixed ID that contains its landblock number. A second copy would reuse the same IDs, and the
server keeps one table of physics objects by ID. So:

- Objects in the normal world keep their fixed IDs.
- Objects in any other variation get a temporary ID when loaded, and links between them are matched up again
  (`VariationInstances`, `VariationGuids`).
- Temporary IDs run from 7FF00000 to 7FFFFFFF. That is in the range of placed objects, so ACE's own rules for those apply: they
  can't be picked up and don't rot. No landblock uses these IDs, and neither does any of the 365,196 objects in world database
  v0.9.296. There are about a million. One is used again only after all the others, and never while an object has it.
- Placed objects in a variation are not saved. They are created fresh each time the area loads.
- Houses, and everything linked to them, are not loaded in variations. Rooms that only a house's owner may enter follow the
  normal world's house.

## Building a permanent variation

A landblock of a variation is in one of two states:

- **It follows the normal world.** It has the normal world's objects, including any change made there later. This is the start.
- **It has its own objects.** The first change to a placed object copies the landblock's whole list to the shard database. From then on
  only that list counts, so anything can be added, moved or removed, and changes in the normal world no longer show up here.

This replaces the choice between three sources that was planned: there is only one kind of list to edit, links included.

ACE's own commands do the editing. `/createinst`, `/removeinst`, `/nudge` and `/rotate` work on the variation the admin is in.
`/variation` adds the rest:

| Command | What it does |
|---|---|
| `/variation` | Tells where you are, and whether this landblock has its own objects |
| `/variation list` | Lists the landblocks that have their own objects |
| `/variation empty` | Removes all placed objects and random encounters from this landblock |
| `/variation reset` | Makes this landblock follow the normal world again |
| `/variation portal <number>` | Makes the last appraised portal lead to a variation. `0` is the normal world, `off` the default |

Limits:

- `/addenc` and `/removeenc` are refused in a variation. Random encounters are all those of the normal world, or none.
- Houses and their parts can't be placed in a variation.
- Each change is also written to a file in `Content/variations`, for Git. See [CUSTOM-CONTENT.md](CUSTOM-CONTENT.md).

### Where portals lead

1. To the variation chosen with `/variation portal`, if there is one.
2. Otherwise, to the one of its weenie, `PropertyInt` 45001 (`PortalVariation`). So a new kind of portal leads there wherever it is placed.
3. Otherwise, a portal in a variation that leads to its own landblock stays in that variation. An example is one between two floors.
4. All others lead to the normal world.

A portal with a chosen variation can't be recalled or tied to. ACE saves only which kind of portal it was, so a recall would lead to
the normal world.

## Private runs

A run is a temporary copy of an area. Code that needs one, such as Proving Grounds, uses `VariationRuns`:

| Call | What it does |
|---|---|
| `Create(entrance, exit, source, deathPenalty)` | Makes a run. `source` is the permanent variation whose objects it has, or 0 for the normal world. Returns null if 100 are open |
| `Enter(run, player)` | Takes a player in. The caller decides who may enter |
| `Close(run)` | Sends the players to the exit, and removes the run once they have left |

Admins can try runs with `/privaterun start`, `list`, `join`, `leave` and `close`.

- **A run stays as its players left it.** Its landblocks don't unload while it is open, so killed monsters return only as their
  generators make new ones.
- **A run closes by itself** after five minutes with nobody in it.
- **Dying costs nothing** unless the run was made with `deathPenalty`: no corpse, no lost items or pyreals, and no vitae. The player
  still goes to their lifestone and loses their enchantments, as after any death.
- **With `deathPenalty`** the usual rules apply, and corpses that hold items move to the exit when the run closes.
- **Items dropped** in a run are lost when it closes. Players are told so on entry.
- **Players who log out in a run** return to it if it is still open, and appear at its exit otherwise.
- **Lifestones and bindstones** in a run can't be bound to.
- **Portals** follow the rules above. In a run of variation 1, a portal to variation 1 stays in the run. All others, but those within
  one landblock, lead out of it.
- **A teleport to a run that has closed**, such as `/home 1` to a place saved there, leads to the player's lifestone.
- **Objects can't be placed** in a run. Build a permanent variation, and use it as the source.

Each open run has a row in `variation_run` with its exit. When the server starts, it uses those rows to move the corpses and players of
runs that were still open, and to remove what else was in them. MySQL 8 never hands out a number twice, but older versions can after a restart.

A corpse waits until the landblock at the exit has loaded its saved objects (`Landblock.DynamicsLoaded`). Otherwise that could load the
corpse from the database too, and there would be two.

## Saved data

ACE's world update recreates the world database, so nothing of ours can live there.

| Data | Where |
|---|---|
| Variation of a saved position (characters, corpses, dropped items) | Column `variation` on the shard table `biota_properties_position` (done in step 3) |
| Landblocks with their own objects in a variation | Shard table `variation_landblock` |
| Those objects, and the links between them | Shard tables `variation_landblock_instance` and `variation_landblock_instance_link` |
| Portals of the normal world that lead to a variation | Shard table `variation_portal` |
| Private runs that are open, and their exits | Shard table `variation_run` |
| What was the same in the files of `Content/variations` and in these tables | Shard table `variation_file` |

The server adds the column itself at startup, from `Database/Updates/Shard`. It came earlier than planned: without it, an item
dropped in a variation would also have appeared in the normal world, as a duplicate.

Every saved position keeps its variation, not only an object's location. So a player who used a lifestone in a variation comes back
to that lifestone, in that variation, after dying anywhere. A player bound to a lifestone in the normal world comes back there, and
the corpse stays in the variation where the player died.

## The two physics engines

Upstream added a new physics library, `ACE.Physics`, in #4607. The server does not use it yet and still runs
`ACE.Server/Physics`, but the library's README expects the old code to go. Variations must work in the old engine and be
cheap to move.

The library keeps all its state in a `PhysicsWorld`, and a host can supply its own landblocks through `LandblockSource`. One
`PhysicsWorld` per variation looks like a natural fit, which would remove most of our physics edits. This is from reading the
code and is untested. Until the switch, our edits to the old engine should only pass the variation along.

## Differences from Leaftide

- **Fewer edits to upstream files.** Leaftide's variation code appears in 94 files that upstream also has, partly because other
  features are mixed in. We have edited 47, with about 246 lines added, plus 4 of its test files. The first estimate was 35 to 45.
- **"Not stated" and "normal world" are different.** Leaftide treats them the same, so a forgotten variation can silently
  send something to the normal world.
- **World database untouched.** Leaftide adds columns to two world tables, which an ACE world update would remove.
- **Current engine.** Leaftide branched in 2023, and upstream has since reworked landblock loading and physics.

## Steps

Each step ends with a working server and can be merged alone.

| Step | Work | Done when |
|---|---|---|
| 1. Position (done) | Add the value, the two rules, copying and equality | Unit tests pass. Nothing changes in game |
| 2. Landblocks and physics (done) | Separate landblocks per variation, lookups, groups, unloading | Tests show two copies loaded, with objects that don't see or hit each other |
| 3. Travel and contents (done) | Temporary IDs, object loading, admin command `/televar`, clearing the old copy's objects from a player's view | Two players in different copies of a dungeon can't see, hear or hit each other |
| 4. Saving (done) | Login, corpses and lifestones | Logging out and dying in a permanent variation work across a restart |
| 5. Permanent variations (done) | The two tables, portals, admin commands to place objects | An admin can build a variation in game and link a portal to it |
| 6. Private runs (done) | Create, enter, close, exit point | Many runs open and close with no landblocks or IDs left behind |
| 7. Everything else (done) | Range checks, broadcasts, fellowships, generators | Every place that compares landblock numbers has been reviewed |

Steps 1 to 3 carry most of the risk. If step 2 needs far more edits than expected, stop and reconsider before going on.

## Testing

- **Unit tests** for the rules, groups and ID handling. These need nothing extra.
- **Physics tests** need the game's `.dat` files.
- **Database tests** (`VariationDatabaseTests`) load real areas. They need the `.dat` files and `LUMINARCH_TEST_CONFIG`, the path of
  a `Config.js` for a database that is only for tests: they save things in it.
- **Play tests** from step 3 on need a MySQL server, the `.dat` files and two game clients.
- **Normal world check** at every step: with no variations in use, the server behaves as upstream does.

## Main risks

| Risk | Guard |
|---|---|
| A missed lookup puts someone in the normal copy | `Landblock.CheckVariation` logs an error (step 3) |
| Memory use: each copy loads its own cells | About 1.4 MB per landblock (step 2). At most 100 private runs can be open |
| Upstream replaces the physics engine midway | Keep physics edits to passing the value along |
| Items duplicated or lost between copies | Keep #4503 intact, and test corpses, drops and trades across copies |
