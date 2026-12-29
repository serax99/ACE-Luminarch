# Dungeon spawns

Monsters in dungeons come back sooner, and there are more of them in the dungeons of a list. ACE's generators stay as they are, so ACE's updates can't undo it.

| Setting | Default | Change it with | What it does |
|---|---|---|---|
| `dungeon_respawn_speed` | 2 | `@modifydouble` | How much sooner monsters come back in all dungeons. 2 is in half the time, 1 is the original game, 20 is the most. Works from the next kill on |
| `dungeon_extra_monsters` | `002B:2,0064:2,00C8:2` | `@modifystring` | Dungeons with more monsters: the landblock, and how many times as many, up to 5. Without spaces. Works when the dungeon is loaded the next time |

The default list is the three Egg Orchards. `@loc` shows the landblock of a dungeon: the first four digits after `0x`. A dungeon is loaded again some minutes after the
last player has left it, or after a restart.

## Which monsters

- **Only in dungeons.** Landblocks that also have land above, chests, items and NPCs stay as they were.
- **Bosses aren't doubled:** a monster that its generator makes only once stays single. It does come back sooner.
- **The others** appear within about 3 meters of the first one, along each axis. If there is no room, one is left out for the first time and comes with the next round.
- **A few dungeons don't get more monsters:** those where a generator chooses at random which monster stands at which spot.
- **Alternate versions** of a dungeon follow the same settings.

In the Egg Orchard, ACE brings a monster back 4 to 5 minutes after its death. With a speed of 2, it takes 2 to 2.5 minutes.

More monsters also give more experience, luminance, Radiance, coins and loot in an hour.

## Code

`DungeonSpawns` and `DungeonSpawnTests` are ours. The edits to ACE's files are marked `// Luminarch: dungeon spawns`.
