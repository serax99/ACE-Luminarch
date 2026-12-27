# Levels above 275

Players keep gaining levels after 275, the last level of the original game. The idea comes from Infinite Leaftide.

## How it works

- **Each level costs 0.5% more** than the one before it, starting from the cost of level 275. Leaftide uses about 1.42%, which made levels above 750 out of reach with ACE's monsters.
- **One skill credit every 5 levels**: at 280, 285, 290 and so on.
- **Experience after 275 can be spent** like any other.
- **There is no practical end.** The table stops at level 12,355, which needs far more experience than anybody can earn.
- **Unspent experience has no limit either.** The game client can only show 9.2 quintillion. Everything above it is saved in a reserve, which
  refills the client's number whenever the player spends.
- **Characters that are already level 275** start with nothing towards level 276, because ACE stopped counting there.
- **Dying costs no more items than at level 275.** ACE drops one more item every 20 levels, which would never end.
- **Enlightenment** still needs level 275 and returns the character to level 1, from any level.
- **Level limits of NPCs** that were set to 275 or more in ACE's content no longer keep higher players out.

| Level | Experience in total |
|---|---|
| 275 | 191.2 billion |
| 276 | 194.6 billion |
| 300 | 281.7 billion |
| 350 | 500 billion |
| 400 | 781 billion |
| 500 | 1.6 trillion |
| 750 | 6.8 trillion |
| 1,000 | 24.9 trillion |
| 1,500 | 306 trillion |
| 2,000 | 3.7 quadrillion |
| 3,000 | 544 quadrillion |

`/xp` shows players their experience, what they need for the next level, and when they get their next skill credit. The game client only knows
the levels up to 275, and never shows more than about 9.2 quintillion experience.

## Settings

An admin changes them in game, and they are used **after the server restarts**. For example: `@modifylong max_level 500`.

| Setting | Default | Change it with | What it does |
|---|---|---|---|
| `max_level` | 0 | `@modifylong` | The highest level. 0 is no limit, 275 brings back ACE's |
| `level_xp_growth` | 0.005 | `@modifydouble` | How much more each level costs than the one before it. 0.01 is 1%, 0 makes all cost the same |
| `level_skill_credit_interval` | 5 | `@modifylong` | A skill credit at each multiple of this level. 0 gives none |

Choose the cost before real players pass level 275. Nobody ever loses a level or a skill credit:

- **If levels become dearer**, players who are ahead gain no level until their experience catches up.
- **If levels become cheaper**, players move up when they next earn experience.
- **If the interval changes**, players keep the credits they have. ACE's console command `verify-skill-credits fix` would adjust them.

With a growth of 0 the table ends at level 100,000.

## Code

`LevelCap` adds the levels to the table that ACE reads from the game's files (`XpTable`), once at startup, so ACE's own level code finds them.

ACE keeps a character's total experience in `TotalExperience`, a number that ends at about 9.22 quintillion, or level 3,567. `Player.FullExperience`
is the exact total. When it goes past that end, `TotalExperience` stays there, and the exact number is saved as text in `PropertyString` 45000. Always use
`FullExperience` and `LevelCap.GetExperience` in new code. Setting `TotalExperience` lower also works, as ACE does for enlightenment and god mode.

`LevelCap`, `Player_Level`, `LevelCommands` and `LevelCapTests` are ours. The edits to ACE's files are marked `// Luminarch: level cap`.

Unspent experience works alike: `AvailableExperience` stops at 9.2 quintillion, and `Player.ExperienceReserve` is saved in `PropertyString` 45001.

- New code that adds unspent experience calls `AddAvailableExperience`, and code that spends it calls `SpendXP`. Both keep the reserve right.
- One purchase through `SpendXP` can't cost more than 9.2 quintillion. For higher prices, use `SpendFullExperience`.
- Enlightenment wipes the reserve along with the other unspent experience.
- ACE's console command `verify-xp` skips characters with more than 9.2 quintillion experience in total.

After an ACE update, search the new code for `275`, `TotalExperience`,
`AvailableExperience` and `CharacterLevelXPList`.
