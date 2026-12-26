#!/usr/bin/env bash
# Backs up accounts, characters and everything else that isn't in ACE's world database. See BACKUPS.md
#
#   make [name]     makes a backup. One with a name is never deleted automatically
#   loop            makes one every BACKUP_HOURS hours, until it is stopped
#   check <file>    loads a backup into scratch databases to prove that it works, and removes them again
#   restore <file>  replaces the databases with a backup. The game server must be stopped
#
# Runs in the container of the mysql image, as it needs mysql, mysqldump and gzip. Settings, with their defaults:
#   MYSQL_ROOT_PASSWORD, BACKUP_DB_HOST (db), BACKUP_HOURS (6), BACKUP_DATABASES (ace_auth ace_shard)
#   BACKUP_DIR (/backups), BACKUP_COPY_DIR (/copy, a second folder if it is another one)
#   BACKUP_UPDATES_DIR (/updates, DatabaseSetupScripts/Updates of the server)
set -euo pipefail
umask 077

dir=${BACKUP_DIR:-/backups} copy=${BACKUP_COPY_DIR:-/copy} updates=${BACKUP_UPDATES_DIR:-/updates}
read -ra databases <<<"${BACKUP_DATABASES:-ace_auth ace_shard}"
scratch=backup_check_
export MYSQL_PWD=${MYSQL_ROOT_PASSWORD:?}
connection=(-h "${BACKUP_DB_HOST:-db}" -uroot --default-character-set=utf8mb4)
sql() { mysql "${connection[@]}" "$@"; }
fail() { echo "$*" >&2; exit 1; }

# The server keeps in files which update scripts it has applied. They belong to the state of the databases, so they are kept in the
# first lines of the backup
write_updates() {
    local type
    for type in Authentication Shard; do
        [ ! -f "$updates/$type/applied_updates.txt" ] || sed "s|^|-- applied $type |" "$updates/$type/applied_updates.txt"
    done
    echo "-- end of applied updates"
}

is_complete() { gzip -t "$1" 2>/dev/null && zcat "$1" | tail -n 1 | grep -q '^-- Dump completed'; }

# Keeps all of the last 2 days, the last one of each day for 30 days, and the last one of each month for a year
prune() {
    local file name age kept=" " now
    now=$(date +%s)
    for file in $(find "$1" -maxdepth 1 -type f -name '????-??-??T??????Z.sql.gz' -printf '%f\n' | sort -r); do
        name=${file%%T*}
        age=$(((now - $(date -d "$name" +%s)) / 86400))
        if [ $age -gt 2 ] && { [ $age -gt 30 ] || [[ $kept == *" $name "* ]]; } && { [ $age -gt 365 ] || [[ $kept == *" ${name%-*} "* ]]; }; then
            rm -f "${1:?}/${file:?}"
        fi
        kept+="$name ${name%-*} "
    done
}

make() {
    local label=${1:-} file
    [[ $label =~ ^[A-Za-z0-9_-]{0,40}$ ]] || fail "A name can only have letters, digits, - and _, and up to 40 of them."
    file=$(date -u +%Y-%m-%dT%H%M%SZ)${label:+-$label}.sql.gz
    find "$dir" -maxdepth 1 -name '*.sql.gz.tmp' -mmin +120 -delete

    # one transaction for all databases, so they fit together, and the game goes on meanwhile
    if ! { write_updates; mysqldump "${connection[@]}" --single-transaction --quick --routines --events --hex-blob --no-tablespaces \
            --set-gtid-purged=OFF --add-drop-database --databases "${databases[@]}"; } | gzip > "$dir/$file.tmp" || ! is_complete "$dir/$file.tmp"; then
        rm -f "${dir:?}/${file:?}.tmp"
        fail "The backup has failed. Nothing was saved."
    fi
    mv "$dir/$file.tmp" "$dir/$file"
    prune "$dir"

    if [ -d "$copy" ] && ! [ "$dir" -ef "$copy" ]; then
        { cp "$dir/$file" "$copy/$file.tmp" && [ "$(sha256sum <"$dir/$file")" = "$(sha256sum <"$copy/$file.tmp")" ] && mv "$copy/$file.tmp" "$copy/$file" && prune "$copy"; } \
            || { rm -f "${copy:?}/${file:?}.tmp"; echo "WARNING: the backup is made, but couldn't be copied to the second folder." >&2; }
    fi
    echo "Backup made: $file ($(du -h "$dir/$file" | cut -f1))"
}

drop_scratch() { local d; for d in "${databases[@]}"; do sql -e "drop database if exists \`$scratch$d\`"; done; }

check() {
    local file="$dir/$1" tables found counts
    is_complete "$file" || fail "$1 is damaged or incomplete."
    trap drop_scratch EXIT
    drop_scratch
    # only these lines name a database, as line breaks inside of data are escaped
    zcat "$file" | sed -E "/^(USE |CREATE DATABASE |\/\*!40000 DROP DATABASE )/ s/\`([^\`]+)\`/\`$scratch\1\`/" | sql
    tables=$(zcat "$file" | grep -c '^CREATE TABLE ')
    found=$(sql -N -e "select count(*) from information_schema.tables where table_type = 'BASE TABLE' and table_schema like '${scratch//_/\\_}%'")
    [ "$tables" = "$found" ] || fail "$1 has $tables tables, but only $found could be loaded."
    counts=$(sql -N -e "select concat((select count(*) from \`${scratch}${databases[0]}\`.account), ' accounts, ', (select count(*) from \`${scratch}${databases[1]}\`.\`character\` where is_Deleted = 0), ' characters and ', (select count(*) from \`${scratch}${databases[1]}\`.biota), ' items and other objects')")
    drop_scratch
    trap - EXIT
    echo "$1 works. It has $counts."
}

restore() {
    local file="$dir/$1" type list
    check "$1"
    zcat "$file" | sql || fail "The databases are incomplete now. Restore again, this or another backup, before you start the server."
    for type in Authentication Shard; do
        list=$(zcat "$file" | sed -n "1,/^-- end of applied updates/ s/^-- applied $type //p")
        if [ -n "$list" ]; then echo "$list" > "$updates/$type/applied_updates.txt"; else rm -f "${updates:?}/${type:?}/applied_updates.txt"; fi
    done
    echo "Restored: $1"
}

loop() {
    local last now
    while true; do
        now=$(date +%s)
        last=$(find "$dir" -maxdepth 1 -type f -name '*.sql.gz' -printf '%T@\n' | sort -n | tail -n 1)
        last=${last%.*}
        if [ $((now - ${last:-0})) -ge $((${BACKUP_HOURS:-6} * 3600)) ]; then
            # in a process of its own, as a failure must not end the loop
            "$BASH" "$0" make || echo "Trying again in 5 minutes." >&2
        fi
        sleep 300
    done
}

case ${1:-} in
    make) make "${2:-}" ;;
    loop) loop ;;
    check | restore)
        [[ ${2:-} =~ ^[A-Za-z0-9_-]+\.sql\.gz$ ]] && [ -f "$dir/$2" ] || fail "There is no backup with the name ${2:-}."
        "$1" "$2" ;;
    *) sed -n '2,7s/^# \{0,1\}//p' "$0"; exit 1 ;;
esac
