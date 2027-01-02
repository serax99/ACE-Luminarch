# Codex

Each account learns about a species by defeating it. All its characters then do a little more damage to that species. Enlightening takes nothing away.

| Rank | Defeated | More damage |
|---|---|---|
| Novice | 100 | 0.1% |
| Tracker | 1,000 | 0.5% |
| Hunter | 5,000 | 1% |
| Slayer | 25,000 | 1.5% |
| Bane | 100,000 | 2% |
| Scourge | 500,000 | 3% |

- A species is what slayer weapons go by, such as Drudge or Olthoi. All creatures of it count, old and new.
- **A kill counts for everybody who has hurt the creature, and for their fellows nearby**, once for each account. Summoned creatures kill for their owner.
- **Weak creatures only count for weak players.** Those of level 100 and above count for everybody, as many species have nothing stronger. Below that, a player can be at most twice the level of the creature. So somebody who has just enlightened can fill in the small ones.
- The bonus works on weapons, spells, damage over time and summoned creatures, and comes on top of slayer weapons. It doesn't work on players.
- Kills from before this change aren't known for each species, so everybody starts at 0. The Proving Grounds don't count.

## Commands

| Command | What it does |
|---|---|
| `/codex` | The 15 species the account has defeated most |
| `/codex all` | All it has met |
| `/codex drudge` | The species with this in their name |
| `/codex chat` | Turns the text when assessing a creature off and on, for this character |

The website shows the same on its page **Codex**.

## Assessing a creature

Whoever assesses a creature successfully reads in the chat how far its species is, and **which damage works best and worst against it**. The second part comes only once enough players have assessed that creature, as on the [website](WEBSITE.md#players-find-out-what-works-against-them-and-where-they-are). Each creature is told at most every 10 minutes, as some plugins assess everything that is selected.

What works is the part of the damage that gets through the armor of its body and its resistances. Armor that it wears and spells on it aren't counted.

### For plugins

The same is in the description of the creature (string property 16, `LongDesc`) that comes with a successful assessment. The game doesn't show it for creatures:

```
Codex: Drudge, 1320 defeated, 0.5% more damage
Weapons: Slash 62%, Pierce 62%, Bludgeon 71%, Fire 90%, Cold 62%, Acid 62%, Electric 62%, Nether 62%
Spells: Slash 100%, ...
```

The last two lines are missing until enough players have assessed the creature. A creature that has a description of its own keeps it, with an empty line before ours.

## Settings

| Setting | Default | What it does |
|---|---|---|
| `@modifydouble codex_strength` | 1 | How strong the bonus is. 2 is twice as much, 0 turns it off, and kills still count |
| `@modifylong codex_level` | 100 | From this level on, creatures count for everybody |

The kills are in the table `achievement_count`, as `kills:` and the number of the species. They are saved once a minute and when a player leaves. The code is in `Codex.cs` and `Player_Codex.cs`.
