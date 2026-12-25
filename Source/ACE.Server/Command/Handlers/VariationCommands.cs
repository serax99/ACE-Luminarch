using System.Linq;

using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: variations. See Luminarch/VARIATIONS-PLAN.md
    /// </summary>
    public static class VariationCommands
    {
        [CommandHandler("televar", AccessLevel.Developer, CommandHandlerFlag.RequiresWorld, 0,
            "Teleports you to the same place in another variation (copy) of the area.",
            "[variation]\n" +
            "0 is the normal world, and 1 and up are its variations. Without a number, tells you which one you are in.\n" +
            "Example: @televar 1")]
        public static void HandleTeleVar(Session session, params string[] parameters)
        {
            var player = session.Player;

            if (parameters.Length == 0)
            {
                VariationEditing.Tell(session, $"You are in {Describe(player.Location.VariationOrNormal)}.");
                return;
            }

            if (!int.TryParse(parameters[0], out var variation) || variation < Position.NormalWorld)
            {
                VariationEditing.Tell(session, "The variation must be a whole number, 0 or higher.");
                return;
            }

            if (variation == player.Location.VariationOrNormal)
            {
                VariationEditing.Tell(session, $"You are already in {Describe(variation)}.");
                return;
            }

            player.Teleport(new Position(player.Location) { Variation = variation });

            VariationEditing.Tell(session, $"Teleporting to {Describe(variation)}.");
        }

        [CommandHandler("variation", AccessLevel.Developer, CommandHandlerFlag.RequiresWorld, 0,
            "Shows and changes the objects of the variation you are in.",
            "[list | empty | reset | portal <variation> | portal off]\n" +
            "Without anything: tells you where you are, and whether this landblock has its own objects.\n" +
            "list: the landblocks that have their own objects in a variation.\n" +
            "empty: removes all objects and random encounters from this landblock, in this variation.\n" +
            "reset: gives this landblock the objects of the normal world again.\n" +
            "portal: makes the last appraised portal lead to a variation. 0 is the normal world, off is the default.\n" +
            "To place and move objects in a variation, use @createinst, @removeinst, @nudge and @rotate there.")]
        public static void HandleVariation(Session session, params string[] parameters)
        {
            switch (parameters.FirstOrDefault()?.ToLower())
            {
                case null:
                    ShowVariation(session);
                    break;
                case "list":
                    ListVariations(session);
                    break;
                case "empty":
                    Replace(session, true);
                    break;
                case "reset":
                    Replace(session, false);
                    break;
                case "portal" when parameters.Length == 2:
                    LinkPortal(session, parameters[1]);
                    break;
                default:
                    VariationEditing.Tell(session, "Use @variation, or @variation list, empty, reset, portal <variation> or portal off.");
                    break;
            }
        }

        private static void ShowVariation(Session session)
        {
            var landblock = session.Player.CurrentLandblock;
            var message = $"You are in {Describe(landblock.Variation)}, in landblock 0x{landblock.Id.Landblock:X4}.";

            if (landblock.Variation != Position.NormalWorld)
            {
                message += landblock.HasOwnInstances ? $" It has its own {landblock.Instances.Count} objects here" : " It has the objects of the normal world";
                message += landblock.SpawnsEncounters ? "." : ", and no random encounters.";
            }

            VariationEditing.Tell(session, message);
        }

        private static void ListVariations(Session session)
        {
            var landblocks = VariationDatabase.GetLandblocks();

            if (landblocks.Count == 0)
                VariationEditing.Tell(session, "No landblock has its own objects in a variation.");

            foreach (var variation in landblocks.GroupBy(l => l.Variation))
                VariationEditing.Tell(session, $"Variation {variation.Key}: {string.Join(", ", variation.Select(l => $"0x{l.Landblock:X4}"))}");
        }

        /// <summary>
        /// Empties the landblock the player is in, or gives it the objects of the normal world again
        /// </summary>
        private static void Replace(Session session, bool empty)
        {
            var landblock = session.Player.CurrentLandblock;

            if (landblock.Variation <= Position.NormalWorld)
            {
                VariationEditing.Tell(session, "This only works in a variation. Go to one with @televar first.");
                return;
            }

            if (!empty && !landblock.HasOwnInstances)
            {
                VariationEditing.Tell(session, "This landblock already has the objects of the normal world.");
                return;
            }

            var question = $"Landblock 0x{landblock.Id.Landblock:X4} in variation {landblock.Variation}: " +
                (empty ? "remove all placed objects and random encounters?" : "discard its own objects, and use those of the normal world again?");

            var confirmation = new Confirmation_Custom(session.Player.Guid, () =>
            {
                // the player may have left before answering
                if (session.Player?.CurrentLandblock != landblock)
                {
                    VariationEditing.Tell(session, "You have left that landblock, so nothing was changed.");
                    return;
                }

                if (empty)
                    VariationDatabase.Save(landblock.Id.Landblock, landblock.Variation, [], false);
                else
                    VariationDatabase.Remove(landblock.Id.Landblock, landblock.Variation);

                DeveloperCommands.HandleReloadLandblocks(session);
            });

            if (!session.Player.ConfirmationManager.EnqueueSend(confirmation, question))
                session.Player.SendWeenieError(WeenieError.ConfirmationInProgress);
        }

        private static void LinkPortal(Session session, string parameter)
        {
            int? variation = null;

            if (!parameter.Equals("off", System.StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(parameter, out var number) || number < Position.NormalWorld)
                {
                    VariationEditing.Tell(session, "The variation must be a whole number, 0 or higher, or off.");
                    return;
                }

                variation = number;
            }

            if (CommandHandlerHelper.GetLastAppraisedObject(session) is not Portal portal || portal is HousePortal || !portal.Guid.IsStatic())
            {
                VariationEditing.Tell(session, "Appraise a placed portal first. Summoned portals, and those of houses, can't lead to a variation.");
                return;
            }

            if (portal.Location.VariationOrNormal < Position.NormalWorld)
            {
                VariationEditing.Tell(session, "This is a private run. Its portals can't be changed.");
                return;
            }

            if (portal.Location.VariationOrNormal == Position.NormalWorld)
                VariationPortals.Set(portal, variation);
            else
            {
                var landblock = VariationEditing.LandblockOf(portal);
                var instances = VariationEditing.GetInstances(portal, landblock);
                var instance = instances.FirstOrDefault(i => i.Guid == portal.Guid.Full);

                if (instance == null)
                {
                    VariationEditing.Tell(session, $"Couldn't find {portal.Name} among the objects placed here.");
                    return;
                }

                instance.PortalVariation = variation;
                VariationEditing.Save(session, landblock, instances);
            }

            portal.SetDestinationVariation(variation);

            VariationEditing.Tell(session, variation == null ? $"{portal.Name} is an ordinary portal again." : $"{portal.Name} now leads to {Describe(variation.Value)}.");
        }

        private static string Describe(int variation)
        {
            return variation == Position.NormalWorld ? "the normal world" : variation < Position.NormalWorld ? $"private run {-variation}" : $"variation {variation}";
        }
    }
}
