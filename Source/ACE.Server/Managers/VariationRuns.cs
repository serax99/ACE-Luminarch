using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: variations. Private runs: temporary copies of an area, for one player or group.<para />
    /// Create makes one, Enter brings a player in, and Close ends it. A run that has been empty for a while closes by itself.
    /// While a run is open none of its landblocks unload, so it stays as its players left it.<para />
    /// Except for Get and IsOpen, all of this is only for the world thread.
    /// </summary>
    public static class VariationRuns
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(VariationRuns));

        /// <summary>
        /// Each run has its own landblocks in memory, at 1.4 MB or more each
        /// </summary>
        public const int MaxOpen = 100;

        /// <summary>
        /// How long a run stays open with nobody in it. Players who log out in it can return for this long.
        /// </summary>
        public static readonly TimeSpan EmptyTime = TimeSpan.FromMinutes(5);

        private static readonly TimeSpan tickInterval = TimeSpan.FromSeconds(1);

        /// <summary>
        /// How long the corpses wait for the landblock at the exit to load. After that they are only saved, and appear when it loads again.
        /// </summary>
        private static readonly TimeSpan exitLoadTime = TimeSpan.FromMinutes(1);

        private static readonly ConcurrentDictionary<int, VariationRun> runs = new();

        private static DateTime nextTick;

        /// <summary>
        /// The run that is this variation, or null if there is none. One that is closing still counts.
        /// </summary>
        public static VariationRun Get(int variation)
        {
            return runs.TryGetValue(variation, out var run) ? run : null;
        }

        public static bool IsOpen(int variation)
        {
            return runs.TryGetValue(variation, out var run) && run.ClosingSince == null;
        }

        public static List<VariationRun> GetAll()
        {
            return runs.Values.OrderBy(r => r.Id).ToList();
        }

        /// <summary>
        /// Makes a new run. Nobody is in it yet: use Enter for that.
        /// </summary>
        /// <param name="exit">Where its players go when it closes. If that is in another run, the exit of that run is used.</param>
        /// <param name="source">The permanent variation whose objects it has, or 0 for those of the normal world</param>
        /// <param name="deathPenalty">Do players who die in it leave a corpse and get vitae?</param>
        /// <returns>null if there are too many runs already</returns>
        public static VariationRun Create(Position entrance, Position exit, int source = Position.NormalWorld, bool deathPenalty = false)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(source);

            if (runs.Count >= MaxOpen)
            {
                log.LogWarning("[VARIATION] No private run could be made, as there are {Count} already", runs.Count);
                return null;
            }

            exit = new Position(exit) { Variation = exit.VariationOrNormal };

            if (exit.Variation < Position.NormalWorld)
                exit = Get(exit.Variation.Value)?.Exit ?? throw new ArgumentException("The exit is in a private run that has closed", nameof(exit));

            var run = new VariationRun(VariationRunDatabase.Add(exit), source, entrance, exit, deathPenalty);
            runs[run.Variation] = run;

            log.LogInformation("[VARIATION] Private run {Id} opened at {Entrance}", run.Id, run.Entrance.ToLOCString());

            return run;
        }

        /// <returns>false if the run is closed, or closing</returns>
        public static bool Enter(VariationRun run, Player player)
        {
            if (!IsOpen(run.Variation))
                return false;

            run.LastUsed = DateTime.UtcNow;

            Tell(player, "You are entering a private run. Anything you drop here is lost when it closes. " +
                (run.DeathPenalty ? "If you die here, your corpse is moved to the exit then." : "If you die here, you leave no corpse, keep your items and get no vitae."));
            WorldManager.ThreadSafeTeleport(player, run.Entrance);

            return true;
        }

        /// <summary>
        /// Begins to close a run. Its players are sent to the exit, and once all have left, everything in it is removed.
        /// </summary>
        public static void Close(VariationRun run)
        {
            run.ClosingSince ??= DateTime.UtcNow;
        }

        public static void Tick()
        {
            if (runs.IsEmpty || DateTime.UtcNow < nextTick)
                return;

            nextTick = DateTime.UtcNow + tickInterval;

            var players = PlayerManager.GetAllOnline().Where(p => p.Location?.Variation < Position.NormalWorld).ToLookup(p => p.Location.Variation.Value);

            foreach (var run in runs.Values)
            {
                if (players.Contains(run.Variation))
                    run.LastUsed = DateTime.UtcNow;
                else if (run.LastUsed + EmptyTime < DateTime.UtcNow)
                    Close(run);

                if (run.ClosingSince == null)
                    continue;

                if (!players.Contains(run.Variation))
                {
                    TryFinish(run);
                    continue;
                }

                // The others are leaving already, or arriving. They get their turn if they are still here then.
                foreach (var player in players[run.Variation].Where(p => !p.Teleporting && !p.IsInDeathProcess && !p.IsLoggingOut))
                {
                    Tell(player, "This private run has closed.");
                    player.Teleport(run.Exit);
                }
            }
        }

        /// <summary>
        /// The last part of closing, when no player is left
        /// </summary>
        private static void TryFinish(VariationRun run)
        {
            var landblocks = LandblockManager.GetLoadedLandblocks().Where(l => l.Variation == run.Variation).ToList();
            var corpses = landblocks.SelectMany(l => l.GetPlayerCorpses()).ToList();
            var exitLoaded = true;

            if (corpses.Count > 0)
            {
                // While it is loading its corpses from the database, it could find these there too, and have them twice
                exitLoaded = LandblockManager.GetLandblock(run.Exit.LandblockId, run.Exit.VariationOrNormal, true).DynamicsLoaded;

                if (!exitLoaded && run.ClosingSince + exitLoadTime > DateTime.UtcNow)
                    return;
            }

            runs.TryRemove(run.Variation, out _);

            var biotas = MoveOfflinePlayers(run.Variation, run.Exit);

            foreach (var corpse in corpses)
            {
                corpse.CurrentLandblock.RemoveWorldObject(corpse.Guid);
                corpse.MoveToExit(run.Exit);

                biotas.Add((corpse.Biota, corpse.BiotaDatabaseLock));
            }

            foreach (var landblock in landblocks)
            {
                landblock.DestroyContents();
                LandblockManager.AddToDestructionQueue(landblock);
            }

            if (exitLoaded)
            {
                foreach (var corpse in corpses)
                    LandblockManager.AddObject(corpse);
            }

            // Only once those are saved, so that Recover does it if the server stops before that
            DatabaseManager.Shard.SaveBiotasInParallel(biotas, saved =>
            {
                if (saved)
                    VariationRunDatabase.Remove(run.Id);
            });

            log.LogInformation("[VARIATION] Private run {Id} closed: {Landblocks} landblocks, {Corpses} corpses moved to {Exit}", run.Id, landblocks.Count, corpses.Count, run.Exit.ToLOCString());
        }

        /// <summary>
        /// Players who logged out in a run will log in at its exit
        /// </summary>
        private static Collection<(Biota biota, ReaderWriterLockSlim rwLock)> MoveOfflinePlayers(int variation, Position exit)
        {
            var biotas = new Collection<(Biota biota, ReaderWriterLockSlim rwLock)>();

            foreach (var player in PlayerManager.GetAllOffline())
            {
                if (player.Biota.GetPosition(PositionType.Location, player.BiotaDatabaseLock)?.Variation != variation)
                    continue;

                player.Biota.SetPosition(PositionType.Location, exit, player.BiotaDatabaseLock);
                player.SaveBiotaToDatabase(false);
                biotas.Add((player.Biota, player.BiotaDatabaseLock));
            }

            return biotas;
        }

        /// <summary>
        /// Runs don't survive a restart. This clears up those that were open when the server stopped, before any landblock is loaded.
        /// </summary>
        public static void Recover()
        {
            try
            {
                foreach (var (id, exit) in VariationRunDatabase.GetAll())
                {
                    var (corpses, items) = VariationRunDatabase.Clear(-id, exit);
                    var players = MoveOfflinePlayers(-id, exit);

                    DatabaseManager.Shard.SaveBiotasInParallel(players, saved =>
                    {
                        if (saved)
                            VariationRunDatabase.Remove(id);
                    });

                    log.LogInformation("[VARIATION] Private run {Id} was open when the server stopped: {Players} players and {Corpses} corpses moved to its exit, {Items} items removed", id, players.Count, corpses, items);
                }
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[VARIATION] Private runs that were open when the server stopped could not be cleared up");
            }
        }

        /// <summary>
        /// Where a teleport really leads. A saved place, such as one for @home, can be in a run that has closed:
        /// then the player goes to their lifestone.
        /// </summary>
        public static Position GetDestination(Player player, Position position)
        {
            if (!HasClosed(position))
                return position;

            Tell(player, "That private run has closed.");

            return player.Sanctuary != null && !HasClosed(player.Sanctuary) ? player.Sanctuary : new Position(position) { Variation = Position.NormalWorld };
        }

        /// <summary>
        /// Players in a closed run have been moved to its exit by now. If that failed, they log in at their lifestone.
        /// </summary>
        public static void CheckLogin(Biota biota)
        {
            if (biota.PropertiesPosition == null || !biota.PropertiesPosition.TryGetValue(PositionType.Location, out var location))
                return;

            if (!(location.Variation < Position.NormalWorld) || Get(location.Variation.Value) != null)
                return;

            log.LogError("[VARIATION] 0x{Id:X8} logged in to private run {Run}, which has closed", biota.Id, -location.Variation);

            if (biota.PropertiesPosition.TryGetValue(PositionType.Sanctuary, out var lifestone) && !(lifestone.Variation < Position.NormalWorld))
                biota.PropertiesPosition[PositionType.Location] = lifestone.Clone();
            else
                location.Variation = Position.NormalWorld;
        }

        private static bool HasClosed(Position position)
        {
            return position.Variation < Position.NormalWorld && Get(position.Variation.Value) == null;
        }

        /// <summary>
        /// A lifestone in a run would be gone when it closes, so nobody can bind to one
        /// </summary>
        /// <returns>true if the player is in a run. They have been told why this doesn't work.</returns>
        public static bool RefuseBinding(Player player)
        {
            if (player.Location.VariationOrNormal >= Position.NormalWorld)
                return false;

            Tell(player, "You can't bind to this, as it is in a private run.");
            return true;
        }

        private static void Tell(Player player, string message)
        {
            player.Session.Network.EnqueueSend(new GameMessageSystemChat(message, ChatMessageType.Broadcast));
        }
    }
}
