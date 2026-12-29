# Custom content

Our own items, NPCs, monsters, quests and placed objects are `.sql` files in `Luminarch/Content`. The server loads all of them into ACE's world database
at every start. So the files are the real copy, and ACE's world can be replaced by a newer release at any time.

Accounts, characters, the bank and our other systems are in other databases, which none of this touches.

## The rules

1. **What isn't in a file will be lost.** After a change in the database, export it to a file and commit the file.
2. **Make something new where you can**, in place of changing something of ACE's. A file replaces the whole item or NPC, including what ACE corrects in it later.
3. **Use our numbers**, so that new content from ACE never gets the same one:

| What | Ours | ACE uses now |
|---|---|---|
| Items, NPCs, monsters, portals (weenies) | 4500000 to 4599999 | up to 90273 |
| Recipes | 4500000 to 4599999 | up to 9238 |
| Placed objects | the last three digits E00 to FFF, for example `0x7A9B4E00` | up to D77 |
| Quests and events | a name that starts with `Lum` | |

Once players have an item, never change its number or reuse it.

## Adding content

Put files in `Content/sql/weenies`, `landblocks`, `quests`, `recipes` and so on. These are the folders of ACE's own commands:

| Command | What it does |
|---|---|
| `@import-sql weenie 4500000` | Loads a file without a restart |
| `@export-sql weenie 4500000` | Writes a file from the database |
| `@createinst 4500000` | Places an object where you stand, and saves it |
| `@removeinst`, `@nudge`, `@rotate` | Change the placed object you last examined or placed, and save that. Selecting it is not enough |

A new object can be walked through until the area is loaded again, as it appears where you stand. `@reload-landblock` does that. `@delete` removes an object only until then,
and `@removeinst` for good.

To make `/marketplace` and `/mp` lead to a place of ours, stand there and type `@setmarketplace`. It can be in a variation. `@setmarketplace off` undoes it.
This is a setting of the server, and not in a file.

Each file must first delete what it adds, because it runs at every start. Exported files do that. To start a new item, export a similar one, and change its number
and class name everywhere in the file.

**The look of an object** comes from a model that is already in the game's dat files. For our own numbers, the tables `weenie_properties_anim_part`, `weenie_properties_palette`
and `weenie_properties_texture_map` can replace parts, colors and textures of that model. `4500003 Market Wall.sql` is an example. ACE itself only does this for creatures.

**Placed objects:** as long as you only place and change our own objects, they are saved alone, in a file such as `A9B4-custom.sql`. If you move, remove or link one of
ACE's objects, all of that landblock is saved in `A9B4.sql`, and from then on ACE's changes there are lost. The game tells you when that happens.

## What is built in variations

`Content/variations` has one file for each landblock with its own objects in a variation. `1/01AC.json` is landblock 01AC in variation 1. `portals.json` has the portals
of the normal world that lead to a variation or ask for a milestone. The server writes these files itself, at every change with `@createinst`, `@removeinst`, `@nudge`,
`@rotate`, `@variation` or `@achadmin portal`. **You only need to commit them.**

At every start the server compares the files with its database:

| What has changed since the last time | What happens |
|---|---|
| The file, by hand or from Git | It is loaded |
| The file is gone | That landblock has the objects of the normal world again |
| The database, because the file could not be written | The file is written |
| Both | The file is loaded. What was in the database is kept next to it, in a file that ends in `.old` |
| The whole `variations` folder is gone | Nothing is lost: all files are written again |

- **A file with a mistake** is not loaded, and the database stays as it was. The log then has a line with `Variations` and the reason. The next change there in the game
  writes the file anew, and keeps the one with the mistake as `.old`.
- **Stop the server before you change a file.** A change in the game replaces the whole file.
- **Names** in a file are only for the reader. An object that others link to has an `id`, and they have it in their `links`.
- **A portal of the normal world** is known by its number. If that number changes, set the portal again with `@variation portal` or `@achadmin portal`.

**Deleting a file** doesn't delete its content from the database. That happens at the next `install`, which can be of the same release.

**Errors:** a file with an error is not loaded at all, and the others still are. The server's log then has a line with `Custom content` and the reason.
`start.sh` of the play-test server shows it too.

## Larger stacks

Our files `273 Pyreal.sql` and `20631 Prismatic Taper.sql` set how many fit in a stack: 65,000 pyreals and 10,000 tapers. A taper weighs 1, not 6. The game can't have more than
65,535 in a stack.

An item keeps the limit it was made with. For these two, the server gives the numbers from the files to everything that players already have, when it is loaded (`StackLimits`).
Another item needs its number there too.

## Updating ACE's world

`update-world.sh` in the play-test folder does this, with `world_update.py` from here:

| Command | What it does |
|---|---|
| `update-world.sh check` | Shows what the latest release would do. Changes nothing, and the server may be running |
| `update-world.sh install` | Does the same checks, then installs it. The server must be stopped |
| `update-world.sh rollback` | Goes back to the world from before the last install |

Add a version, such as `v0.9.296`, for another release than the latest. The checks need a few minutes. An install stops, and changes nothing, if it finds:

- **A file with an error.**
- **A conflict:** ACE changed something that one of our files replaces. Compare both, and put what you want from ACE in our file. Then repeat with `--accept-conflicts`.
- **Something that isn't in a file:** it was only changed in the database. Export it, or repeat with `--discard-unsaved` to lose it.

It also names our content that has a number outside our range.

Install the newest ACE code before the newest ACE world, because the new world may need it.

**Leave `AutoUpdateWorldDatabase` off** in `Config.js`. ACE's own update has none of these checks. `AutoApplyWorldCustomizations` must be on, and works without it here,
whatever the text in `Config.js` says.

## Another server

`world_update.py --mysql <program>` works with any MySQL. The program must run the `mysql` client as root, and pass on its arguments and input. The server looks for the files
in the folder of the setting `content_folder`, which is `Content` next to `ACE.Server.dll`. So copy or link `Luminarch/Content` there.

## Code

`CustomContent`, `CustomContentEditing`, `Program_CustomContent` and `CustomContentTests` are ours. So are `VariationFiles` and `VariationFilesTests`, for the files of variations. The edits to ACE's files are marked `// Luminarch: custom content`.

The update builds the new world in databases of its own: `ace_world_next` is ACE's release, and `ace_world_new` has our files too. It compares them with the live world and with
`ace_world_base`, ACE's release as it was at the last install. A conflict is anything that differs both between the two releases and between ACE's new release and ours.
Then it swaps the databases by renaming all tables in one step. The old ones stay as `ace_world_previous` and `ace_world_base_previous`.
