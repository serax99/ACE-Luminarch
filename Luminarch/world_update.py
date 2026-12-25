#!/usr/bin/env python3
"""Installs a release of ACE's world database together with our own content. See CUSTOM-CONTENT.md

  check    [release]   show what an update would do, and change nothing in the world
  install  [release]   do the same checks, then replace the world
  rollback             go back to the world from before the last install

A release is a version (v0.9.296), a .sql file, or nothing for the latest one.
"""
import argparse, json, os, re, subprocess, sys, tempfile, urllib.request, zipfile
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

REPO = 'https://api.github.com/repos/ACEmulator/ACE-World-16PY-Patches/releases/'
LIVE = 'ace_world'
BASE = 'ace_world_base'            # ACE's release as it was when the live world was made, without our content
PREVIOUS = 'ace_world_previous'    # the live world before the last install
BASE_PREVIOUS = 'ace_world_base_previous'
NEXT = 'ace_world_next'            # the new release, without our content
NEW = 'ace_world_new'              # the new release with our content

WEENIES = range(4_500_000, 4_600_000)
FIRST_PLACED = 0xE00               # the same as in CustomContent.cs

# table: (kind, column with the number or name of the entry). All other tables are compared row by row.
OWNERS = {
    'weenie': ('weenie', 't.class_Id'), 'cook_book': ('recipe', 't.recipe_Id'), 'recipe': ('recipe', 't.id'),
    'recipe_mod': ('recipe', 't.recipe_Id'), 'quest': ('quest', 't.name'), 'event': ('event', 't.name'),
    'spell': ('spell', 't.id'), 'points_of_interest': ('point of interest', 't.name'), 'house_portal': ('house portal', 't.house_Id'),
    'landblock_instance': ('placed object', 't.guid'), 'landblock_instance_link': ('placed object', 't.parent_GUID'),
    'encounter': ('encounters of landblock', 't.landblock'),
}
IGNORED_COLUMNS = {'last_Modified', 'recipe_Mod_Id', 'emote_Id'}   # numbers that differ after every import
MAX_SHOWN = 40


class Stop(Exception):
    pass


class Database:
    def __init__(self, command):
        self.command = command

    def run(self, sql, *args, stdin=None):
        """Runs sql, or the open file stdin, and returns the rows"""
        done = subprocess.run([self.command, '-N', '--batch', '--default-character-set=utf8mb4', *args],
                              input=None if stdin else sql.encode(), stdin=stdin, capture_output=True)
        if done.returncode:
            raise Stop('MySQL: ' + done.stderr.decode(errors='replace').strip())
        return [line.split('\t') for line in done.stdout.decode(errors='replace').splitlines()]

    def exists(self, name):
        return bool(self.run(f"select 1 from information_schema.schemata where schema_name = '{name}'"))

    def version(self, name):
        if not self.exists(name) or not self.run(f"select 1 from information_schema.tables where table_schema = '{name}' and table_name = 'version'"):
            return None
        rows = self.run(f'select patch_Version from `{name}`.version order by id desc limit 1')
        return rows[0][0] if rows else None

    def tables(self, name):
        rows = self.run(f"select table_name, column_name from information_schema.columns where table_schema = '{name}' order by table_name, ordinal_position")
        tables = {}
        for table, column in rows:
            tables.setdefault(table, []).append(column)
        return tables

    def drop(self, *names):
        for name in names:
            assert name != LIVE
            self.run(f'drop database if exists `{name}`')


# ---- releases

def find_release(wanted, folders):
    """Returns the .sql file of a release, and downloads it if needed"""
    if wanted and wanted.endswith('.sql'):
        if not Path(wanted).is_file():
            raise Stop(f'There is no file {wanted}')
        return Path(wanted)

    if wanted and not re.fullmatch(r'v[0-9.]+', wanted):
        raise Stop(f'"{wanted}" is not a version such as v0.9.296, or a .sql file')

    release = None
    if not wanted:
        release = fetch(REPO + 'latest')
        wanted = release['tag_name']
        if not re.fullmatch(r'v[0-9.]+', wanted):
            raise Stop(f'The latest release has an unexpected name: {wanted}')

    name = f'ACE-World-Database-{wanted}.sql'
    for folder in folders:
        if (Path(folder) / name).is_file():
            return Path(folder) / name

    release = release or fetch(REPO + 'tags/' + wanted)
    urls = [a['browser_download_url'] for a in release['assets'] if a['name'] == name + '.zip']
    if not urls:
        raise Stop(f'Release {wanted} has no file {name}.zip')

    print(f'Downloading ACE\'s world {wanted} ...', flush=True)
    folder = Path(folders[0])
    folder.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(dir=folder) as temp:
        zipped, plain = Path(temp) / 'world.zip', Path(temp) / 'world.sql'
        with urllib.request.urlopen(urls[0], timeout=60) as source, open(zipped, 'wb') as target:
            while part := source.read(1 << 20):
                target.write(part)
        with zipfile.ZipFile(zipped) as z:
            with z.open(next(n for n in z.namelist() if n.endswith('.sql'))) as source, open(plain, 'wb') as target:
                while part := source.read(1 << 20):
                    target.write(part)
        plain.rename(folder / name)
    return folder / name


def fetch(url):
    try:
        with urllib.request.urlopen(urllib.request.Request(url, headers={'User-Agent': 'world-update'}), timeout=30) as r:
            return json.load(r)
    except OSError as e:
        raise Stop(f'Could not get {url}: {e}')


def import_release(db, file, name):
    """ACE's file drops and creates ace_world itself, so its name is changed on the way"""
    db.drop(name)
    head = re.compile(rb'^(/\*!40000 DROP DATABASE|DROP DATABASE|CREATE DATABASE|USE )')
    mysql = subprocess.Popen([db.command], stdin=subprocess.PIPE, stdout=subprocess.DEVNULL, stderr=subprocess.PIPE)
    tail = b''
    try:
        with open(file, 'rb') as source:
            for line in source:
                if head.match(line):
                    if b'`ace_world`' not in line:
                        raise Stop(f'{file} has a line that was not expected: {line[:100]}')
                    line = line.replace(b'`ace_world`', b'`' + name.encode() + b'`')
                mysql.stdin.write(line)
                tail = line if line.strip() else tail
    except BrokenPipeError:
        pass
    except Stop:
        mysql.kill()
        raise
    try:
        error = mysql.communicate()[1].decode(errors='replace').strip()
    except BrokenPipeError:
        error = 'the connection was lost'
    if mysql.returncode or not tail.startswith(b'-- Dump completed'):
        raise Stop(f'{file} could not be imported completely. {error}')


# ---- our files

def content_files(folder):
    return sorted((p for p in Path(folder).rglob('*.sql')), key=str)


def load_content(db, files, name):
    """Loads our files as the server does, and returns [(file, error)] for those that fail"""
    failed, todo = [], list(files)
    while todo:
        parts = []
        for number, file in enumerate(todo):
            text = file.read_text(encoding='utf-8-sig').replace('\r\n', '\n').split('/* Lifestoned Changelog:')[0]
            text = re.sub(r'\bace_world\b', name, text).strip()
            parts.append(f"select 'file {number}';\nstart transaction;\n{text}\n;\ncommit;\n" if text else '')
        done = subprocess.run([db.command, '-N', '--batch', '--unbuffered', '--default-character-set=utf8mb4', name],
                              input='\n'.join(parts).encode(), capture_output=True)
        if not done.returncode:
            break
        # it stops at the first error, which also undoes that file
        started = re.findall(r'^file (\d+)$', done.stdout.decode(errors='replace'), re.M)
        error = done.stderr.decode(errors='replace').strip()
        if not started:
            raise Stop('MySQL: ' + error)
        failed.append((todo[int(started[-1])], error))
        todo = todo[int(started[-1]) + 1:]
    return failed


# ---- comparing

def fingerprints(db, name, columns):
    """{(kind, key): {table: fingerprint of its rows}}"""
    sql = []
    for table, cols in columns.items():
        kind, key, join, extra = 'row of ' + table, None, '', ''
        if table in OWNERS:
            kind, key = OWNERS[table]
        elif table == 'weenie_properties_emote_action':
            kind, key, join = 'weenie', 'e.object_Id', f'join `{name}`.weenie_properties_emote e on e.id = t.emote_Id'
            extra = ', e.category, e.probability, coalesce(e.quest, 0)'
        elif table.startswith('weenie_properties_'):
            kind, key = 'weenie', 't.object_Id'
        elif table.startswith('recipe_mods_'):
            kind, key, join = 'recipe', 'm.recipe_Id', f'join `{name}`.recipe_mod m on m.id = t.recipe_Mod_Id'
        elif table.startswith('recipe_requirements_'):
            kind, key = 'recipe', 't.recipe_Id'

        used = [c for c in cols if c not in IGNORED_COLUMNS and (c != 'id' or table in ('spell', 'recipe'))]
        text = "concat_ws('|', " + ', '.join(f"coalesce(t.`{c}`, '~')" for c in used) + extra + ')'
        if key is None:
            key = f'md5({text})'
        sql.append(f"select '{table}', '{kind}', {key}, count(*), bit_xor(cast(conv(left(md5({text}), 16), 16, 10) as unsigned)) from `{name}`.`{table}` t {join} group by 3;")

    result = {}
    for table, kind, key, count, crc in db.run('\n'.join(sql)):
        result.setdefault((kind, key), {})[table] = (count, crc)
    return result


def differences(a, b):
    return {k for k in a.keys() | b.keys() if a.get(k) != b.get(k)}


def find_conflicts(base, following, new):
    """What ACE has changed, but our files put something else in its place"""
    return differences(base, following) & differences(following, new)


def find_unsaved(live, base, following, new):
    """What was changed in the live world, but is in none of our files. An update removes that."""
    return (differences(live, base) & differences(live, new)) - differences(following, new)


def find_misnumbered(following, new):
    """New content with a number that ACE may use one day"""
    def wrong(kind, key):
        if kind in ('weenie', 'recipe'):
            return int(key) not in WEENIES
        return kind == 'placed object' and int(key) & 0xFFF < FIRST_PLACED
    return {k for k in new.keys() - following.keys() if wrong(*k)}


def describe(db, entries, databases):
    names = {}
    ids = ','.join(k for kind, k in entries if kind == 'weenie') or '0'
    guids = ','.join(k for kind, k in entries if kind == 'placed object') or '0'
    for name in databases:
        for key, text in db.run(f'select object_Id, value from `{name}`.weenie_properties_string where type = 1 and object_Id in ({ids})'):
            names.setdefault(('weenie', key), text)
        for key, text in db.run(f'select i.guid, concat(s.value, " (", i.weenie_Class_Id, ")") from `{name}`.landblock_instance i left join `{name}`.weenie_properties_string s on s.object_Id = i.weenie_Class_Id and s.type = 1 where i.guid in ({guids})'):
            names.setdefault(('placed object', key), text)

    for number, (kind, key) in enumerate(sorted(entries, key=lambda e: (e[0], len(e[1]), e[1]))):
        if number == MAX_SHOWN:
            print(f'    ... and {len(entries) - MAX_SHOWN} more')
            break
        shown = f'0x{int(key):08X}' if kind == 'placed object' else f'0x{int(key):04X}' if kind == 'encounters of landblock' else key
        print(f'    {kind} {shown}  {names.get((kind, key), "")}'.rstrip())


# ---- commands

def prepare(db, args):
    """Builds the new world next to the live one, and compares them. Returns whether there are (conflicts, unsaved changes)"""
    file = find_release(args.release, args.releases)
    current = db.version(LIVE)
    if not current:
        raise Stop(f'There is no world database {LIVE}. Start the server once first.')

    jobs = {NEXT: file, NEW: file}
    if db.version(BASE) != current:
        jobs[BASE] = find_release(current, args.releases)

    print(f'Building the new world from {file.name}. This can take a few minutes.', flush=True)
    with ThreadPoolExecutor() as pool:
        list(pool.map(lambda job: import_release(db, job[1], job[0]), jobs.items()))

    if db.version(BASE) != current:
        raise Stop(f'The release file of {current} contains {db.version(BASE)}')

    files = content_files(args.content)
    failed = load_content(db, files, NEW)
    if failed:
        print('\nThese files have errors, so they can\'t be loaded:')
        for name, error in failed:
            print(f'    {name.relative_to(args.content)}: {error}')
        raise Stop('Correct them first.')

    names = [LIVE, BASE, NEXT, NEW]
    with ThreadPoolExecutor() as pool:
        schemas = list(pool.map(db.tables, names))
        columns = {t: [c for c in cols if all(c in s[t] for s in schemas)]
                   for t, cols in schemas[0].items() if t != 'version' and all(t in s for s in schemas)}
        live, base, following, new = pool.map(lambda n: fingerprints(db, n, columns), names)

    extra = schemas[0].keys() - schemas[3].keys()
    conflicts, unsaved, misnumbered = find_conflicts(base, following, new), find_unsaved(live, base, following, new), find_misnumbered(following, new)

    print(f'\nWorld now: {current}. New world: {db.version(NEXT)}.')
    print(f'ACE changed {len(differences(base, following)):,} entries.')
    print(f'Our {len(files)} files change {len(differences(following, new)):,} entries.')
    if misnumbered:
        print(f'\nNote: {len(misnumbered)} of our own entries have a number that ACE may use one day:')
        describe(db, misnumbered, [NEW])
    if conflicts:
        print(f'\nCONFLICTS: ACE changed these {len(conflicts)} entries, but our files undo that:')
        describe(db, conflicts, [NEW, NEXT, BASE])
    if unsaved:
        print(f'\nNOT IN A FILE: these {len(unsaved)} entries were changed in the database only, and an update removes that:')
        describe(db, unsaved, [LIVE, BASE])
    if extra:
        print(f'\nNOT ACE\'S: these tables are not in the new world: {", ".join(sorted(extra))}')
    if not (conflicts or unsaved or extra):
        print('\nNo conflicts, and nothing would be lost.')
    return bool(conflicts), bool(unsaved or extra)


def move(db, *steps):
    """Moves all tables from one database to another, for all steps in one go: either everything happens or nothing"""
    tables = {name: set(db.tables(name)) for step in steps for name in step}
    renames = []
    for source, target in steps:
        if tables[target] or not tables[source]:
            raise Stop(f'Nothing was changed: {target} is not empty, or {source} is.')
        renames += [f'`{source}`.`{t}` to `{target}`.`{t}`' for t in sorted(tables[source])]
        tables[target], tables[source] = tables[source], set()
    for name in tables:
        db.run(f'create database if not exists `{name}` default character set utf8')
    db.run('rename table ' + ', '.join(renames))


def refuse_while_in_use(db):
    if db.run(f"select 1 from information_schema.processlist where db = '{LIVE}' limit 1"):
        raise Stop('The world database is in use. Stop the server first.')


def install(db, args):
    refuse_while_in_use(db)
    conflicts, unsaved = prepare(db, args)

    if conflicts and not args.accept_conflicts:
        raise Stop('\nNothing was changed. Take over what you want from ACE in our files, then use --accept-conflicts to keep our files as they are.')
    if unsaved and not args.discard_unsaved:
        raise Stop('\nNothing was changed. Export what you want to keep to a file, then use --discard-unsaved to lose the rest.')

    refuse_while_in_use(db)
    db.drop(PREVIOUS, BASE_PREVIOUS)
    move(db, (LIVE, PREVIOUS), (NEW, LIVE), (BASE, BASE_PREVIOUS), (NEXT, BASE))
    print(f'\nInstalled {db.version(LIVE)}. The old world is kept until the next install: rollback brings it back.')


def rollback(db, args):
    refuse_while_in_use(db)
    if not (db.version(PREVIOUS) and db.version(BASE_PREVIOUS)):
        raise Stop('There is no previous world to go back to.')
    db.drop(NEXT, NEW)
    # the two worlds change places, so a second rollback undoes the first
    move(db, (LIVE, NEW), (PREVIOUS, LIVE), (NEW, PREVIOUS), (BASE, NEXT), (BASE_PREVIOUS, BASE), (NEXT, BASE_PREVIOUS))
    db.drop(NEXT, NEW)
    print(f'The world is {db.version(LIVE)} again.')


def main():
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument('command', choices=['check', 'install', 'rollback'])
    p.add_argument('release', nargs='?')
    p.add_argument('--mysql', required=True, help='a program that runs the mysql client as root, with the arguments and input it gets')
    p.add_argument('--content', default=str(Path(__file__).resolve().parent / 'Content'), help='the folder with our files')
    p.add_argument('--releases', action='append', help='a folder with ACE\'s releases. The first one gets the downloads.')
    p.add_argument('--accept-conflicts', action='store_true')
    p.add_argument('--discard-unsaved', action='store_true')
    args = p.parse_args()
    args.releases = args.releases or [str(Path.home() / '.cache' / 'ace-world-releases')]
    db = Database(args.mysql)

    try:
        if args.command == 'rollback':
            rollback(db, args)
        else:
            try:
                (install if args.command == 'install' else prepare)(db, args)
            finally:
                db.drop(NEXT, NEW)
    except Stop as e:
        sys.exit(str(e))


if __name__ == '__main__':
    main()
