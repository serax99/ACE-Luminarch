# Ring spells

A ring sends out nine or more projectiles, and between them are gaps. From 3 meters on, about half of the monsters were never hit.

**Now a player's war and void rings hit every monster within 6 meters once,** if the player can see it. The damage of a hit, resisting, critical hits,
augmentations, Imperil and vulnerabilities are as before. The hit comes with the cast, and the projectiles are only there to be seen.

As in the original game:

- **Monsters' rings,** and rings against other players, hit with their projectiles.
- **Life magic,** such as Curse of Raven Fury, does too.
- **Walls** stop a ring. Other monsters in the way don't.

## Settings

| Setting | Default | What it does |
|---|---|---|
| `ring_area` | true | `@modifybool`. False is the original game |
| `ring_area_radius` | 6 | `@modifydouble`. Meters from the player to the edge of a monster. The projectiles still fly about 5 meters |

They work at once, without a restart.

## Measured

Tectonic Rifts II on six monsters around the player, hits per monster and cast:

| Distance | Original game | Now |
|---|---|---|
| 1.5 m | 1.1 | 1 |
| 3 m | 0.6 | 1 |
| 5 m | 0.4 | 1 |

A monster right next to the player could be hit twice, so rings do slightly less there. In 64 places around walls, the new rings hit where projectiles did and nowhere else.

## Where it is

`Player_Rings.cs`, one place each in `SpellProjectile.cs` and `WorldObject_Magic.cs`, and the settings in `PropertyManager.cs`.
