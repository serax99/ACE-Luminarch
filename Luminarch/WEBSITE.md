# Website

The website shows the [quest journal](QUEST-BONUS.md), the [achievements](ACHIEVEMENTS.md), the [dungeons of the week](WEEKLY-DUNGEONS.md), a map, the [market](MARKET.md), the [vault](VAULT.md) and the [suit builder](SUIT-BUILDER.md). It has
two parts:

| Part | What it does | Where |
|---|---|---|
| The pages | What players open in their browser. They have no access to the game's database | The project `luminarch-site`, port 3000 |
| The data | A small web server inside the game server. It knows who is signed in, and does what the commands in the game do | This project, port 9080 |

The part in the game server is **off by default**.

## Turning it on

1. `@modifybool web_enabled true`, and restart the server.
2. In the folder `luminarch-site`: `npm install`, `npm run build`, `npm run start`. Its `.env` says where the game server is.
3. Open http://localhost:3000, and sign in with the code from `/weblogin`.

In a container, set the environment variable `LUMINARCH_WEB_ADDRESS` to `http://0.0.0.0:9080` instead, and publish the port. It turns the web
server on and is used in place of `web_enabled` and `web_address`.

The server needs the ASP.NET Core runtime 10. It is part of the .NET SDK, and of the image in our Dockerfile.

| Setting | Default | What it does |
|---|---|---|
| `web_enabled` | false | TRUE gives the website its data |
| `web_address` | `http://127.0.0.1:9080` | Where the server listens for the website. 127.0.0.1 is only this computer, 0.0.0.0 is everybody |
| `web_public_address` | empty | The address `/weblogin` tells players. Empty is `http://localhost:3000` |
| `web_behind_proxy` | false | See below |

All but the last are used after a restart.

## Before players use it over the internet

**Don't open port 9080 or port 3000 to the internet.** Neither has encryption, so others on the way could take over a visit and sell what is in the
player's vault. Put a proxy with HTTPS in front of port 3000. With [Caddy](https://caddyserver.com), this is the whole configuration:

```
luminarch.example.com {
    reverse_proxy 127.0.0.1:3000
}
```

Then set `@modifystring web_public_address https://luminarch.example.com` and `@modifybool web_behind_proxy true`, and restart the server. The
first makes the browser send the sign-in only over HTTPS. The second makes the limit of requests count for each visitor instead of for all
together. Set it only if nobody but the website can reach port 9080, as visitors could make up their address otherwise.

## The map

It shows towns, dungeons, portals and lifestones, and finds them by name. Signed in, players also see where their quests take them: those in
progress, those for the level of their character, or a single one with **Show on the map** in the journal. A step in a dungeon shows at the entrance.

- The places come from the world database, like the steps below. **Our own portals show up after a restart.** A portal that can stand in more than
  100 places, as those of the camps in the wild, isn't on the map. Neither are destroyed portals and the ways out of a dungeon.
- A **dungeon** has something to fight inside. The Town Network, meeting halls and residential halls don't, so they are with the portals. That
  goes by the creatures placed there: a new dungeon without any shows as a portal.
- The picture, with trees and buildings, is a file of 2.7 GB that isn't in Git: `data/map.db` in the website's folder. Its `README.md` says more.
  Without the file, the page says that the picture can't be loaded. It shows the world as in the game's files, without our changes.

## Creatures

A list of everything that can be fought, and a page for each: level, health, what it is weak to, what it does to a player, what it carries, and
where it is. Those with the same name share a page. The server works it out from the world database when it starts, with the same rules as in the
game, so **our own creatures show up after a restart** (`Bestiary.cs`, `BestiaryLoader.cs`).

- Only creatures that are somewhere players can get to are in the list. Those that an NPC or an event brings aren't.
- **What works against it** is the part of the damage that gets through. For weapons it counts the armor of its body, but not armor that it wears.
- **What it does to you** is the most without a critical hit, before the player's armor, protections and resistances. Its own spells to
  strengthen itself aren't counted.
- The chance of a drop follows `trophy_drop_rate`. For random loot, the page only says the tier.
- The quests are some that need it, not always all.

### Players find out what works against them, and where they are

**What works against it** and **Where it is** (the map and the dungeons) stay hidden, and so do the chances of **What it carries**, until enough players have assessed the creature: they examine one in the game, with Assess Creature trained,
and succeed. Each account counts once for each creature. The game tells players how many are still missing. The server doesn't send any of this
before that, so they can't be found in the website. Once shown, they stay. The rest of the page is always there.

The journal and the map still show where the steps of a quest are, also for a creature that has to be defeated for one.

| Setting | What it does | At first |
|---|---|---|
| `/modifydouble creature_reveal_share` | The part of the active accounts that it takes, always at least one. 0.1 is 10%, 0 shows everything | 0.1 |
| `/modifylong creature_reveal_days` | Accounts that have logged in within this many days are active | 30 |

`/creaturestudy <name>` shows how far it is. `/creaturestudy reveal <name>` shows it at once, for creatures that are nearly impossible to assess, and
`/creaturestudy hide <name>` starts over.

## Items

A list of the items that players can get, and a page for each: what the game says about it, who carries, sells or gives it, where it lies, how to make
it, what it is used for, and which quests need it (`ItemCatalog.cs`, `ItemLoader.cs`). As with creatures, **our own items show up after a restart**.

- An item is only in the list if there is a way to get it: a creature that can be fought, a vendor, an NPC, a chest, a place, another item or a recipe.
  **Random loot isn't counted**, so what only comes from it is missing.
- Items with the same name share a page.
- Who carries it is always shown, but the chance only once enough players have assessed the creature (see above). Where the creature is isn't on this page.
- The price is what the vendor asks, before anything else changes it.
- Recipes that only give something back, such as the cooking pot after dyeing, are left out.

## NPCs

A list of everybody that players can talk to or trade with, and a page for each: where they are, what they sell and buy, what they take and give for
it, and the quests they are part of (`NpcDirectory.cs`, `NpcLoader.cs`). **Our own NPCs show up after a restart**.

- Those with the same name share a page, but those that do different things are apart in the list, such as the Royal Guards.
- What can be fought is under Creatures instead. Helpers that only admins see are left out, and so are signs and the like that do nothing.
- **What it takes and gives** comes from the reactions in the world database. An NPC may ask for a quest or a level first, and may give one thing,
  several, or let the player choose. The page doesn't tell these apart.

## Quest points

A page for **admins only** to change the quest points: what each type of step is worth, and the quests with their steps. It shows what a change does to
the total before it is saved. The server asks for the access level of the account with every request (`PointsApi.cs`, `QuestPointsEditor.cs`, `ListEditor.cs`).

- A change goes straight into `quest-points.json`, works at once, and everybody's points are counted again. **In our setup that is the file in the
  Git folder, so commit it afterwards.** Each step has a line of its own there, so Git shows exactly what has changed.
- A list with a mistake is never saved. If the file has changed since the page was opened, for example by hand, the page has to be loaded again first.
- **Undo** takes back the last changes, one by one, until the server restarts.
- What a step looks for can't be changed, as accounts have it recorded that way. Remove the step and add another one instead. Accounts lose the points of
  a removed step, and get them back if the same step is added again.
- A new step is found by the name of an NPC, an item or a flag. For our own content, restart the server first, so that the website knows it.
- After a change, the places of the steps in the journal take about 15 seconds to follow.

## Objects

A page for **admins only** that searches everything in the world database: items, creatures, NPCs, decorations, portals and so on, with their icons
(`ObjectBrowserApi.cs`, `ObjectBrowser.cs`, `IconPainter.cs`).

- It searches the name that players see, or the weenie class id. What has no name is under "No name", with the name the developers gave it.
- Unlike under Items, everything is there, even what nobody can get, and those with the same name are apart.
- **Icons only** shows each icon once. Selecting one shows what has it.
- **Copy** gives `@createinst` for what stands somewhere, and `@ci` for what is carried.
- The icons are drawn from the dat files as the client does: background, icon, color of the effects, overlays.
- It reads the database again when somebody searches and the last time is over a minute ago. That search still shows the old data, the next one the new.

## Editing the achievements

**Edit** on the page Achievements is for **admins only** too: the ranks, the achievements, the milestones, and all rewards. It works like the
quest points page and writes `achievements.json` (`AchievementsApi.cs`, `AchievementEditor.cs`), so **commit that file afterwards**.

- Everything on the page is saved together, and works at once.
- It asks before saving when accounts would lose points or rewards, and says how many portals ask for a milestone that is removed.
- Ranks can only be added or removed at the end, as accounts have them saved by their number.

## Where the steps of a quest are

The journal shows for each step who or what it needs, with coordinates, the nearest town, and the way into a dungeon. The server finds this out
from the world database when it starts, in the background, in about 10 seconds. So nobody has to write it down, and **our own content shows up
after a restart**. It follows:

- who gives a flag, and what has to be defeated, opened or picked up for it
- who carries, gives or sells an item, which chest has it, or what it is made from
- portals into a dungeon, also through other dungeons. If there is none: an NPC, a switch or a gem that brings players there

It shows up to 6 ways to get something with up to 3 places each. It doesn't know what is only in a [variation](VARIATIONS-PLAN.md), what comes from
random loot, or whether an event is on.

### Quests for a level

The journal suggests quests for each character of the account, from what is known about every step that is left:

| What | Where it comes from |
|---|---|
| The level a step needs | The portals on the way in, the level or skill an NPC or a recipe asks for, and the other flags that a portal or an NPC asks for: whatever it takes to get those |
| The danger | What has to be defeated for it, also for the parts of something that is made. In a dungeon also the creatures there: a quarter of them is stronger than this. In the open, outside of towns, the creatures closest to it |
| The highest level | Portals that refuse high levels. 275 and more count as no limit, and nothing is shown while `use_portal_max_level_requirement` is off, which is our default |

The easiest way to do a step counts, and the hardest step that is left decides for the quest. Creatures may be about 10% + 5 levels above the
character. It is an estimate for one player alone: it knows nothing about equipment, traps, groups or how nasty a boss is. "No known danger" means
that nothing was found, not that it is safe. "Level unknown" and "At least level" mean that nothing in the world gives one of the steps, as far as the
server can tell. Such quests aren't suggested.

Islands count as places that only a portal leads to. The server finds them from the terrain in the game's files. The level for a skill is a rough
guess: 220 is about level 48, and 270 about level 68.

## Security

- **Signing in** needs a code from `/weblogin`. It works once, for 5 minutes. The website never asks for a password.
- **A visit** ends after 12 hours, when the player signs out, and when the server restarts. `/marketadmin signout <character>` ends it too.
- **Banned accounts** can't change anything.
- **Without signing in**, everybody can see what is for sale and the names of the sellers' characters.
- **Limits:** 100 requests in 10 seconds for each visitor, and small requests only.
- **Where quest steps are** can be read by everybody at `/api/places`.
- `/api/journal`, `/api/market` and the others only answer what the pages need. They have no rules of their own.

Code: the folder `Web` in `ACE.Server`. The places are in `WorldPlaces.cs` and `WorldPlacesLoader.cs`.
