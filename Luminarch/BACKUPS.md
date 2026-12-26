# Backups

A backup holds everything the players have: accounts, characters, items, houses, allegiances, the bank, vaults, the market, rankings, and
the things placed inside of variations. The script is `database-backup.sh`. It runs next to the database, and nobody has to log off for it.

## What isn't in it

| | Where it is |
|---|---|
| ACE's world | It comes from ACE's release and can be installed again |
| Our own content | `Luminarch/Content`, in Git. What was changed in the game and never exported to a file is **not** in any backup |
| Passwords and settings of the server (`db.env`, `config/Config.js`) | Only on the server. Keep a copy in a safe place |

A backup contains the names of all accounts and their encrypted passwords. Never put one in Git or anywhere public.

## Commands

They are in the folder of the play-test server, `~/ACE-Luminarch-Server`.

| Command | What it does |
|---|---|
| `backup.sh` | Lists the backups |
| `backup.sh make before-event` | Makes one now. The name is optional. One with a name is never deleted automatically |
| `backup.sh check` | Loads the last one next to the real data, counts what is in it, and removes it again. Add a file name for another one |
| `backup.sh restore <file>` | Goes back to a backup |

## When they are made

- Every 6 hours while the server runs. The container `ace-luminarch-backup` does that; `docker logs ace-luminarch-backup` shows how it went.
- Each time `stop.sh` or `update.sh` stops the server, right after it has saved.
- Before each restore, with the name `before-restore`.

A backup made while the server runs can miss the last few minutes, as the server saves characters every few minutes.

All of the last 2 days are kept, then one per day for 30 days, then one per month for a year. Backups with a name stay until you delete the file.

## A second place

The backups are in `~/ACE-Luminarch-Server/backups`, on the same disk as the server. That helps against mistakes, but not when the disk breaks.
For a copy in another folder, write it in the file `~/ACE-Luminarch-Server/.env`:

```
LUMINARCH_BACKUP_COPY=/mnt/d/luminarch-backups
```

Make the folder first, then run `start.sh`. Best is another disk, or a folder that is synchronized to another computer.

## Going back

1. `backup.sh` to find the right one.
2. `backup.sh restore <file>`. It asks first, stops the server, backs up the present, and tests the backup before it replaces anything.
3. `start.sh`.

It goes back for **all** players. There is no way to bring back a single character.

The server remembers outside of the database which update scripts it has applied. The backup includes that list, so an older backup gets the
tables that were added since when the server starts. Don't load a backup by hand without that list. A backup from newer code than
the server's may not work.

## On a new computer

Set up the server and start it once. Stop it, copy the backup into its folder `backups`, and restore it. Install the same version of the world and of our
content as before, or items that are missing there will be missing in the game too.
