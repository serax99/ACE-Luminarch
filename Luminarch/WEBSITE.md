# Website

The website shows the [quest journal](QUEST-BONUS.md), the [market](MARKET.md), the [vault](VAULT.md) and the [suit builder](SUIT-BUILDER.md). It has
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

## Where the steps of a quest are

The journal shows for each step who or what it needs, with coordinates, the nearest town, and the way into a dungeon. The server finds this out
from the world database when it starts, in the background, in about 6 seconds. So nobody has to write it down, and **our own content shows up
after a restart**. It follows:

- who gives a flag, and what has to be defeated, opened or picked up for it
- who carries, gives or sells an item, which chest has it, or what it is made from
- portals into a dungeon, also through other dungeons. If there is none: an NPC, a switch or a gem that brings players there

It shows up to 6 ways to get something with up to 3 places each. It doesn't know what is only in a [variation](VARIATIONS-PLAN.md), what comes from
random loot, or whether an event is on.

## Security

- **Signing in** needs a code from `/weblogin`. It works once, for 5 minutes. The website never asks for a password.
- **A visit** ends after 12 hours, when the player signs out, and when the server restarts. `/marketadmin signout <character>` ends it too.
- **Banned accounts** can't change anything.
- **Without signing in**, everybody can see what is for sale and the names of the sellers' characters.
- **Limits:** 100 requests in 10 seconds for each visitor, and small requests only.
- **Where quest steps are** can be read by everybody at `/api/places`.
- `/api/journal`, `/api/market` and the others only answer what the pages need. They have no rules of their own.

Code: the folder `Web` in `ACE.Server`. The places are in `WorldPlaces.cs` and `WorldPlacesLoader.cs`.
