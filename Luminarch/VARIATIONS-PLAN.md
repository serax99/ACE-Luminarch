# Variations plan

Status: steps 1 and 2 are done. Based on upstream commit 6c95d966 (2026-12-24).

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
| below 0 | A private run, never reused while the server is up |

Two rules cover the 230 or so places that create a position without knowing about variations:

1. **Moving keeps the current variation.** If a new location doesn't state one, it takes the object's present one. The client
   never sends a variation, so ordinary movement can't change it.
2. **Teleporting goes to the normal world** unless the destination states a variation. Existing portals, recalls and
   lifestones therefore work unchanged.

An object's `Location` always states its variation: `WorldObject` fills it in when a location is loaded or set. Without that,
putting a location back after a temporary change, as `Teleport` does, could pick up the wrong variation.

An object that has no location yet starts in the normal world unless told otherwise. So code that creates an object next to
another one must copy the variation. `GeneratorProfile`, `ActivateLinks` and `Game` don't yet: that is part of step 3.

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
- `AdjustCell` caches cells by dungeon number, so its key must include the variation.
- Landblock groups decide what may run on separate threads. A group must hold only one variation.

Code that compares places by number also needs a variation check. Known places: the distance methods in `Position`,
fellowship range, generators, dungeon broadcasts, missiles and spells that cross landblocks, and `HousePortal`.

Each loaded copy of a landblock takes about 1.3 to 1.4 MB for its cells and scenery, before any monsters or items. That was
measured on a dungeon with 279 rooms and on Holtburg. An outdoor copy also loads its neighbours, so one player outdoors
needs at least nine landblocks, or about 13 MB.

Until step 3, a landblock in a variation loads empty.

## Object IDs

Each object placed in the world has a fixed ID that contains its landblock number. A second copy would reuse the same IDs, and the
server keeps one table of physics objects by ID. So:

- Objects in the normal world keep their fixed IDs.
- Objects in any other variation get a temporary ID when loaded, and links between them are matched up again.
- Placed objects in a variation are not saved. They are created fresh each time the area loads.
- Houses are not loaded in variations.

## Saved data

ACE's world update recreates the world database, so nothing of ours can live there.

| Data | Where |
|---|---|
| Variation of a saved position (characters, corpses) | New nullable column on the shard table `biota_properties_position` |
| Objects placed in a permanent variation | New shard table `variation_landblock_instance` |
| Portals that lead to a variation | New shard table `variation_portal` |

A permanent variation can start from the normal world's objects, from only its own, or from both. That choice is stored per
variation and landblock.

Private runs don't survive a restart. These cases need fixed answers:

- **Logging in to a run that no longer exists:** the player appears at the run's exit point.
- **Dying in a run:** the corpse must not vanish with the run. It moves to the exit point when the run closes.
- **Items dropped in a run:** they are lost when it closes. Players should be told on entry.

## The two physics engines

Upstream added a new physics library, `ACE.Physics`, in #4607. The server does not use it yet and still runs
`ACE.Server/Physics`, but the library's README expects the old code to go. Variations must work in the old engine and be
cheap to move.

The library keeps all its state in a `PhysicsWorld`, and a host can supply its own landblocks through `LandblockSource`. One
`PhysicsWorld` per variation looks like a natural fit, which would remove most of our physics edits. This is from reading the
code and is untested. Until the switch, our edits to the old engine should only pass the variation along.

## Differences from Leaftide

- **Fewer edits to upstream files.** Leaftide's variation code appears in 94 files that upstream also has, partly because other
  features are mixed in. After step 2 we have edited 28, with about 160 lines added. I still expect 35 to 45 in the end.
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
| 3. Travel and contents | Temporary IDs, object loading, admin command `/televar`, clearing the old copy's objects from a player's view | Two players in different copies of a dungeon can't see, hear or hit each other |
| 4. Saving | Shard column, login, corpses | Logging out and dying in a permanent variation work across a restart |
| 5. Permanent variations | The two tables, portals, admin commands to place objects | An admin can build a variation in game and link a portal to it |
| 6. Private runs | Create, enter, close, exit point | Many runs open and close with no landblocks or IDs left behind |
| 7. Everything else | Range checks, broadcasts, fellowships, generators | Every place that compares landblock numbers has been reviewed |

Steps 1 to 3 carry most of the risk. If step 2 needs far more edits than expected, stop and reconsider before going on.

## Testing

- **Unit tests** for the rules, groups and ID handling. These need nothing extra.
- **Physics tests** need the game's `.dat` files.
- **Play tests** from step 3 on need a MySQL server, the `.dat` files and two game clients.
- **Normal world check** at every step: with no variations in use, the server behaves as upstream does.

## Main risks

| Risk | Guard |
|---|---|
| A missed lookup puts someone in the normal copy | Log an error when an object and its landblock disagree on variation |
| Memory use: each copy loads its own cells | About 1.4 MB per landblock (step 2). Limit open private runs |
| Upstream replaces the physics engine midway | Keep physics edits to passing the value along |
| Items duplicated or lost between copies | Keep #4503 intact, and test corpses, drops and trades across copies |
