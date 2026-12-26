# Website

A small web server inside the game server. It shows the [market](MARKET.md), and players who sign in can buy, sell, see their vault and use the
[suit builder](SUIT-BUILDER.md).
It is **off by default**.

## Turning it on

1. `@modifybool web_enabled true`
2. Restart the server.
3. Open http://localhost:9080 on the same computer.

In a container, set the environment variable `LUMINARCH_WEB_ADDRESS` to `http://0.0.0.0:9080` instead, and publish the port. It turns the website
on and is used in place of `web_enabled` and `web_address`.

The server needs the ASP.NET Core runtime 10. It is part of the .NET SDK, and of the image in our Dockerfile.

| Setting | Default | What it does |
|---|---|---|
| `web_enabled` | false | TRUE runs the website |
| `web_address` | `http://127.0.0.1:9080` | Where it listens. 127.0.0.1 is only this computer, 0.0.0.0 is everybody |
| `web_public_address` | empty | The address `/weblogin` tells players |
| `web_behind_proxy` | false | See below |

All but the last are used after a restart.

## Before players use it over the internet

**Don't open port 9080 to the internet.** The website itself has no encryption, so others on the way could take over a visit and sell what is in
the player's vault. Put a proxy with HTTPS in front of it. With [Caddy](https://caddyserver.com), this is the whole configuration:

```
market.example.com {
    reverse_proxy 127.0.0.1:9080
}
```

Then set `@modifystring web_public_address https://market.example.com` and `@modifybool web_behind_proxy true`, and restart the server. The first
makes the browser send the sign-in only over HTTPS. The second makes the limit of requests count for each visitor instead of for all together. Set
it only if nobody can reach the website without the proxy, as visitors could make up their address otherwise.

## The new website

The quest journal and the market are on the new website, a project of its own in the folder `luminarch-site`. It passes the requests of its
visitors on to this server and has no access to the database. The suit builder will move there too. Until then the pages here stay, and both can
be used at the same time. `@modifystring web_public_address http://localhost:3000` makes `/weblogin` send players to the new one, after a restart.

### The quest journal

`/api/journal` gives the player who is signed in all quests of the [quest bonus](QUEST-BONUS.md), with what the account has done. It only reads.
The page that shows it is only in the new website.

## Security

- **Signing in** needs a code from `/weblogin`. It works once, for 5 minutes. The website never asks for a password.
- **A visit** ends after 12 hours, when the player signs out, and when the server restarts. `/marketadmin signout <character>` ends it too.
- **Banned accounts** can't change anything.
- **Without signing in**, everybody can see what is for sale and the names of the sellers' characters.
- **Limits:** 100 requests in 10 seconds for each visitor, and small requests only.
- Everything runs on our own server. The pages load nothing from other sites.

Code: the folder `Web` in `ACE.Server`. The pages are in `Web/Site` and are built into the server.
