using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;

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
                Tell(session, $"You are in {Describe(player.Location.VariationOrNormal)}.");
                return;
            }

            if (!int.TryParse(parameters[0], out var variation) || variation < Position.NormalWorld)
            {
                Tell(session, "The variation must be a whole number, 0 or higher.");
                return;
            }

            if (variation == player.Location.VariationOrNormal)
            {
                Tell(session, $"You are already in {Describe(variation)}.");
                return;
            }

            player.Teleport(new Position(player.Location) { Variation = variation });

            Tell(session, $"Teleporting to {Describe(variation)}.");
        }

        private static string Describe(int variation)
        {
            return variation == Position.NormalWorld ? "the normal world" : $"variation {variation}";
        }

        private static void Tell(Session session, string message)
        {
            session.Network.EnqueueSend(new GameMessageSystemChat(message, ChatMessageType.Broadcast));
        }
    }
}
