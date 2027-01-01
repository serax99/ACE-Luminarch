# Spell damage

War and Void Magic fell far behind weapons at high levels. A weapon does several times more damage to a monster with Imperil on it, and spells
gained nothing from that. Void also had no vulnerability at all.

- **Imperil** makes players' war and void spells stronger against monsters, as much as it does weapons.
- **Vulnerabilities** work for void spells too: 75% of the strongest one on the monster counts, whatever its element.
  If the caster has [Nether Rending](TINKERING.md#onyx-and-nether-rending), only the stronger of the two counts.
- **Void curses** raise the damage everybody does to a monster, by the normal formula of ratings. ACE copies a flaw of the original game, where this
  rises without end. With our augmentations a monster took up to 100 times the damage.

Damage over time, spells that come from an item, and spells against players or by monsters are as before.

## Settings

| Setting | Default | What it does |
|---|---|---|
| `spell_imperil_share` | 1 | `@modifydouble`. How much of what Imperil does for weapons counts for war and void spells. 0 is the original game |
| `void_vulnerability_share` | 0.75 | `@modifydouble`. How much of the strongest vulnerability counts for void spells. 0 is the original game |
| `allow_negative_rating_curve` | false | `@modifybool`. ACE's own setting. True brings back the flaw with void curses |

They work at once, without a restart.

## Where it is

`Creature_SpellWeakness.cs`, one place in `SpellProjectile.cs`, the settings in `PropertyManager.cs`, and the shard script `2026-12-28-20`, which turns
`allow_negative_rating_curve` off in a database that has ACE's default saved.
