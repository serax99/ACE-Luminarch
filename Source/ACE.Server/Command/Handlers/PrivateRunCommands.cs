using System;
using System.Linq;

using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: variations. Lets an admin try private runs. See Luminarch/VARIATIONS-PLAN.md
    /// </summary>
    public static class PrivateRunCommands
    {
        private const string Usage = "Use @privaterun start [variation], list, join <number>, leave or close [number].";

        [CommandHandler("privaterun", AccessLevel.Developer, CommandHandlerFlag.RequiresWorld, 0,
            "Makes and closes private runs: temporary copies of an area.",
            "[start [variation] | list | join <number> | leave | close [number]]\n" +
            "start: makes a private copy of the place you are in, and takes you there. Its exit is where you stand now.\n" +
            "It has the objects of the variation you are in, or of the one you give. 0 is the normal world.\n" +
            "list: the runs that are open. join: takes you to one of them.\n" +
            "leave: takes you to the exit. close: sends everybody to the exit and removes the run, by default the one you are in.")]
        public static void HandlePrivateRun(Session session, params string[] parameters)
        {
            var player = session.Player;
            var current = VariationRuns.Get(player.Location.VariationOrNormal);

            int? number = null;

            if (parameters.Length > 1)
            {
                if (parameters.Length > 2 || !int.TryParse(parameters[1], out var parsed) || parsed < 0)
                {
                    VariationEditing.Tell(session, Usage);
                    return;
                }

                number = parsed;
            }

            switch (parameters.FirstOrDefault()?.ToLower())
            {
                case "start":
                    var source = number ?? current?.Source ?? player.Location.VariationOrNormal;
                    var made = VariationRuns.Create(player.Location, player.Location, source);

                    if (made == null)
                        VariationEditing.Tell(session, $"There are {VariationRuns.MaxOpen} private runs already. Close one first.");
                    else
                    {
                        VariationEditing.Tell(session, $"Private run {made.Id} is open, with the objects of {(source == Position.NormalWorld ? "the normal world" : $"variation {source}")}.");
                        VariationRuns.Enter(made, player);
                    }
                    break;

                case "list":
                    List(session);
                    break;

                case "join" when number != null:
                    var run = VariationRuns.Get(-number.Value);

                    if (run == null || !VariationRuns.Enter(run, player))
                        VariationEditing.Tell(session, $"Private run {number} isn't open.");
                    break;

                case "leave" when current != null:
                    player.Teleport(current.Exit);
                    break;

                case "close" when number != null || current != null:
                    var closing = number != null ? VariationRuns.Get(-number.Value) : current;

                    if (closing == null)
                        VariationEditing.Tell(session, $"Private run {number} isn't open.");
                    else
                    {
                        VariationRuns.Close(closing);
                        VariationEditing.Tell(session, $"Private run {closing.Id} is closing.");
                    }
                    break;

                case "leave" or "close":
                    VariationEditing.Tell(session, "You are not in a private run.");
                    break;

                default:
                    VariationEditing.Tell(session, Usage);
                    break;
            }
        }

        private static void List(Session session)
        {
            var runs = VariationRuns.GetAll();

            if (runs.Count == 0)
                VariationEditing.Tell(session, "No private run is open.");

            var players = PlayerManager.GetAllOnline().ToLookup(p => p.Location?.Variation);
            var landblocks = LandblockManager.GetLoadedLandblocks().ToLookup(l => l.Variation);

            foreach (var run in runs)
            {
                var names = string.Join(", ", players[run.Variation].Select(p => p.Name));

                VariationEditing.Tell(session, $"Private run {run.Id} at 0x{run.Entrance.Landblock:X4}{(run.ClosingSince != null ? ", closing" : "")}: {landblocks[run.Variation].Count()} landblocks loaded. " +
                    (names != "" ? $"Players: {names}." : $"Empty for {(DateTime.UtcNow - run.LastUsed).TotalMinutes:N0} minutes."));
            }
        }
    }
}
