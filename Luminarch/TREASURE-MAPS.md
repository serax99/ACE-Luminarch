# Treasure maps

Monsters drop maps that lead to a buried chest somewhere outdoors. They send players to places they would never visit otherwise. The idea comes from Conquest, the code and the places are ours.

## How it works

1. **A monster drops a map**, one in 200 kills. The map has the level of the monster, and can be traded.
2. **Use the map** to see how far it is and in which direction. Its text has the coordinates.
3. **Use it again within 10 meters of the spot** to dig. Three guards of the kind that had the map appear, and one more for each fellow within 60 meters, up to six.
4. **Defeat the guards**, then use the map again. A chest comes up that only this player can open. It stays for 15 minutes.

- **Two chests a day** for each account. The day ends at midnight UTC.
- **A bad spot:** assess the map and type `/treasuremap swap`. Each map can be swapped once.
- **The guards** give experience but leave no corpse. They go away after 10 minutes, and all come back if the player digs again. The map isn't lost by dying.
- **After a restart,** the guards have to be defeated again, and what was still in a chest is gone.
- **No maps** come from bosses (creatures with much more health than usual for their level), from creatures that can't move, and in the trials.

## What is in the chest

Loot like that of three of the monsters, and coins:

| Level of the map | Coins |
|---|---|
| 1 to 49 | 1 |
| 50 to 99 | 2 |
| 100 to 149 | 3 |
| 150 to 199 | 4 |
| 200 to 249 | 6 |
| 250 to 299 | 8 |
| 300 | 10, and 1 more for each 25 levels. 30 at level 800 |

## Where the maps lead

[dig-sites.txt](Content/dig-sites.txt) has 6,470 places. A tool found them in the game's files, and each one is:

- **reachable on foot** from Holtburg, Shoushi, Yaraq or Sanamar, or with portals that need no quest. Hidden islands and the start of the Olthoi players are left out
- **dry and nearly flat**, without water or a steep slope next to it
- **free**: 5 meters from trees and rocks, 60 from anything placed there, 90 from buildings, and not in a block with houses or on a road

A map leads to a place whose monsters fit its level. The original world has few wild monsters above level 130, so maps of high levels lead to its more dangerous parts. Maps below level 20 never need a portal with a level requirement.

If new buildings or landblocks come, take the line of a bad place out of the file. Each line has the cell, x, y, the usual level of the monsters around, and the level the portals on the way need. The server reads it when it starts.

## For admins

| Command | What it does | Default |
|---|---|---|
| `/modifydouble treasure_map_chance` | How often monsters drop a map. 0 is never | 0.005 |
| `/modifylong treasure_map_daily` | Chests a day for each account | 2 |
| `/modifydouble treasure_map_coins` | Multiplies the coins | 1 |
| `/createtreasuremap <class id>` | Puts a map of that creature in your pack | |

Swapped maps are in the server's log with `[TREASURE]` and the place, which shows places that players don't like.

## Code

`TreasureMaps` has the places and rules, `Player_TreasureMaps` the digging, `Creature_TreasureMaps` the drops and guards, and `TreasureMapDatabase` the chests of the day (table `treasure_dig`). The map is 4500460 and the chest 4500461. They and `TreasureMapTests` are ours. The edits to ACE's files are marked `// Luminarch: treasure maps`.
