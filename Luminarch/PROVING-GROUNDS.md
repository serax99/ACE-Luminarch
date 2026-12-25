# Proving Grounds

Challenges for one player, each in a private copy of a place, with a ranking for every season. The idea comes from Dreamweave. There are no challenges until an admin makes them.

| Type | What the player does | Score |
|---|---|---|
| `damage` | Hits a target that doesn't fight back, for a fixed time | The damage. That of summoned creatures counts too |
| `defense` | Survives attackers that can't be killed and keep getting stronger | The time |
| `wave` | Kills wave after wave, each within a time limit | The waves, and the percentage of the next one. Between equal scores, the faster one wins |
| `speed` | Reaches a goal, kills a boss, or both | The time. Lower is better |

## For players

| Command | What it does |
|---|---|
| `/pg` | Shows the challenges, the best scores and your own |
| `/pg start golem` | Starts one. The first letters are enough. A portal can start one too |
| `/pg leave` | Leaves it |
| `/pg top golem` | The ranking. `/pg top golem 1` is that of season 1 |

- **Dying costs nothing:** no corpse, no vitae, and good enchantments stay. The player returns to where they started, or to the exit of the portal.
- **Monsters give nothing:** no experience, luminance, loot or progress for kill tasks. Chests are left out.
- **Leaving, logging out and dying** end a challenge. The time or waves until then count for `defense` and `wave`. For the others there is no score.
- **Defense ends** when nothing has attacked for 30 seconds. The time until the last attack counts. So a place that monsters can't reach doesn't help.
- **Starting isn't possible** while a monster attacks, during a trade, in a private run, or shortly after a fight with another player.

## Making a challenge

Stand where players should arrive, and go on from there. This makes a damage challenge:

```
/pgadmin add golem damage
/pgadmin golem title Hit the Golem
/pgadmin golem spawn 44031
/pgadmin golem on
```

`spawn` puts the monster where you stand, so walk to the right place first. For a wave challenge, add how many and in which wave: `/pgadmin arena spawn 7 5 2` puts 5 drudges in wave 2.

| Command | What it does |
|---|---|
| `/pgadmin list`, `/pgadmin golem` | Shows all challenges, or everything about one |
| `/pgadmin golem seconds 90` | `damage`, `speed`: the time. `wave`: the time for each wave. `defense`: the time between two increases |
| `/pgadmin golem growth 20` | `defense`: how much stronger attackers get each time, in percent of what they had. It adds up like interest |
| `/pgadmin golem level 100` | The lowest level that may take part |
| `/pgadmin golem entrance` | Moves the entrance to where you stand |
| `/pgadmin golem clear`, `clear 2` | Removes what appears, or only wave 2 |
| `/pgadmin golem portal`, `portal off` | The portal you last examined starts the challenge. Players return to where you stand, so step back 4 meters first |
| `/pgadmin golem season` | Starts a new season with an empty ranking. The old ones can still be seen |
| `/pgadmin golem erase <character>` | Removes a score of this season |
| `/pgadmin golem off` | Closes it. The scores stay |
| `/pgadmin golem remove golem` | Removes it with all its scores |

Good to know:

- **The place is a copy** with all that is there in the normal world, monsters too. For an empty arena, use a [variation](VARIATIONS-PLAN.md), clear it with `@variation empty`, and make the challenge there.
- **Items on the ground** are copied as well, and players can keep them. Choose a place without any, or remove them in a variation.
- **The goal of a speed challenge** can be a monster or an object, such as a signpost (457). With both, the monster must be dead before the object counts. Objects count from 2.5 meters.
- **Portals keep their own rules,** such as a lowest level.
- **Portals in a challenge** lead out of it, unless they stay within the same dungeon.
- **Scores don't count** for characters who can't be hurt, such as admins in god mode. Those of other admins do.
- **Changes** don't affect challenges that are being played.
- At most 100 private runs can be open at the same time, challenges included.

| Setting | What it does |
|---|---|
| `@modifybool challenge_command false` | Players can only start challenges at portals |
| `@modifybool challenge_broadcast false` | New records are no longer announced to everybody |

## Differences from Dreamweave

- **Everything is set up in game,** in place of new portals, monsters and waves in the world database.
- **There are no rewards yet.** Dreamweave has an NPC that pays for reaching certain scores.
- **Seasons** exist for all types, not only for speed. An admin starts them by hand.
- **Rare gems and enchantments** from outside can be used.

## Code

`Challenge` is what an admin set up, `ChallengeRun` one attempt, and `Challenges` has the list, the scores and the open runs. `ChallengeDatabase` uses the shard tables
`challenge`, `challenge_spawn` and `challenge_score`. They, `ChallengeCommands` and `ChallengeTests` are ours. The edits to ACE's files are marked `// Luminarch: Proving Grounds`.

A `ChallengeRun` looks at its player and monsters at every tick, so ACE's code for combat isn't changed. The target of a damage challenge has a billion health. At each tick, what it lost is
counted and then healed.
