# Plan for the milestone areas

Status: **paused** since 2026-12-27. Nothing of it is built. All numbers are starting values.

## The wall

The areas are meant for the point where players stop because the next content kills them at once, and only macroing helps.

**That point comes after the original game, not within it.** On Infinite Leaftide, a character of level 600 with 30 enlightenments cleared all original
content. The custom content after it took about 2,000 Creature and 100 Item and Life augmentations to survive the first monsters for more than a second.

Two things make that a wall:

- **Skill checks are all or nothing.** The chance to hit or to evade depends on the difference between two skills. 50 points behind leaves about 18%, 100
  behind about 5%, and several hundred behind practically nothing.
- **There is nothing in between.** At our present prices, 100 Creature augmentations cost 505 million luminance together, and 2,000 about 200 billion.

## The ladder

| Area | Made for | Creature augmentations up to there cost |
|---|---|---|
| 1 | Level 275, most of the original game done, no augmentations and no enlightenment | Nothing |
| 2 | About 50 Creature | 128 million luminance |
| 3 | About 100 Creature, some Item and Life | 505 million |
| 4 | About 200 Creature, more Item and Life | 2 billion |

1. **Small steps.** An area is at most about 100 skill points harder than the one before it.
2. **Each area pays for the next.** Its quests give most of the luminance for the next step, and hunting the rest.
3. **Players see what they need.** The entrance says what the area is made for, and what the character has.
4. **Later areas follow the same rule.** Before one that expects 2,000 there are some at 400, 800 and so on.

Area 1 would open at about milestone 8, which is where somebody stands who has done most of the original game. The milestones of the others follow from that.

For comparison, the original creatures of level 241 to 275 have about 10,000 health, and their strongest attack hits for about 1,300 before armor and
protections. One in ten hits for 3,000 or more.

## A place for area 1

The Sclavus Cathedral in the Direlands, as a [variation](VARIATIONS-PLAN.md):

- **No quest leads there,** so nothing of the original game can break or be skipped.
- **It is large enough:** 161 monsters on five floors, with the way leading from the bottom to the top. So it can get harder from floor to floor.
- **It is in the world twice** with the same rooms, landblocks 02F6 and 02F7, at 17.9S 89.5W and 33.5S 80.2W. The other copy could be another area.

The way in needs a portal of our own, because ties and recalls remember only which kind of portal it was.

## Rules for its quests

- Most points come from bringing things in and from finishing.
- What has to be found always lies in the same places. No quest needs a rare drop.
- Defeats can be repeated once a day for luminance, but give quest points only once.
- The monsters are our own. The website hides what works against them until enough players have assessed them.

## Building it

1. **Variations in files,** so that an area is in Git and can move to another server. What stands in a variation is only in the database now.
2. **The monsters and the portal.** Then it is played, and the numbers change until it feels right.
3. **The NPC, the quests and their points.**
4. **The website,** which only knows the normal world so far.

## Another gap, less important

Within the original game there are few places for level 120 to 129 and 140 to 159: 2 dungeons and 1 with at least 25 monsters, against 167 for level 100 to
119. That is no wall, but a place there would bring variety.

## To decide

| Question | Suggestion |
|---|---|
| How long should one step take in normal play? | One to two weeks of evenings. The luminance rewards follow from that |
| Does area 1 expect enlightenments? | No. They make it easier |
| The prices of the augmentations | Before the areas, as the ladder depends on them |
| A reward that only an area gives? | Later, once the fights feel right |
