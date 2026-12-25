#!/usr/bin/env bash
# Builds the solution and runs every test. Uses the local .NET 10 SDK, or Docker when there is none.
# Tests that need the game's .dat files are skipped unless ACE_DAT_FILES names their folder.
# Nine upstream tests need a MySQL server and Config.js. They are left out unless --all is given.
set -euo pipefail

filter='FullyQualifiedName!~AccountTests&FullyQualifiedName!~WeenieSearchTests&Name!=DatabaseManager_Initialize&Name!=WorldManager_Initialize'

if [[ "${1:-}" == "--all" ]]; then
    filter=''
else
    echo "Leaving out the 9 upstream tests that need MySQL (--all runs them)."
fi

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
steps='dotnet build ACE.sln -c Release -nologo -v q -clp:Summary && dotnet test ACE.sln -c Release --no-build --nologo'"${filter:+ --filter '$filter'}"

if command -v dotnet >/dev/null && dotnet --list-sdks | grep -q '^10\.'; then
    cd "$root/Source"
    exec bash -c "$steps"
fi

cache="${XDG_CACHE_HOME:-$HOME/.cache}/luminarch-dotnet"
mkdir -p "$cache"

args=(--rm --user "$(id -u):$(id -g)" -e HOME=/cache -e DOTNET_CLI_TELEMETRY_OPTOUT=1
      -v "$cache:/cache" -v "$root:/src" -w /src/Source)

if [[ -n "${ACE_DAT_FILES:-}" ]]; then
    args+=(-v "$ACE_DAT_FILES:/dats:ro" -e ACE_DAT_FILES=/dats)
fi

exec docker run "${args[@]}" mcr.microsoft.com/dotnet/sdk:10.0-noble bash -c "$steps"
