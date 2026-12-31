# Skills above 600

In the original game, the chance to hit, evade and resist depends on how many points two skills are apart: 100 points decide almost everything. That is right for skills of
300 to 600. With thousands, 100 points are nothing, and a monster either always hits a player or never.

**Up to an average of 600 of the two skills, nothing changes.** Above it, what counts is by how many percent they differ. The chance to hit somebody whose defense is higher:

| Attack and defense | Original game | Now |
|---|---|---|
| 500 and 550 | 18% | 18% |
| 1,000 and 1,100 | 5% | 15% |
| 3,000 and 3,300 | 0% | 15% |
| 10,000 and 11,000 | 0% | 15% |

It counts for melee, missiles, and resisting spells, for players and monsters alike, and between players. Healing, lockpicking, crafting and the chance to cast a spell are as before.

| Setting | Default | What it does |
|---|---|---|
| `fight_skill_percent_from` | 600 | `@modifylong`. The average skill it starts at. 0 is the original game. It works at once |

`SkillCheck.GetFightChance` is ours, and `DamageEvent` and `WorldObject_Magic` use it. The edits are marked `// Luminarch: fight skills`.
