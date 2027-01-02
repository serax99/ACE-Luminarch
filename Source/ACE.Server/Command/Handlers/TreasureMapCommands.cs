using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: treasure maps. See Luminarch/TREASURE-MAPS.md
    /// </summary>
    public static class TreasureMapCommands
    {
        [CommandHandler("treasuremap", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Treasure maps: how many treasures you can still dig up today.",
            "\n/treasuremap swap: the map you assessed last leads to another place, once for each map")]
        public static void Handle(Session session, params string[] parameters)
        {
            var player = session.Player;

            if (parameters.Length > 0 && parameters[0].Equals("swap", System.StringComparison.OrdinalIgnoreCase))
            {
                player.SwapTreasureMap();
                return;
            }

            var left = TreasureMaps.GetDigsLeft(session.AccountId);

            player.TellAboutTreasure($"Your account can dig up {left} more {(left == 1 ? "treasure" : "treasures")} today. Monsters drop the maps. Use one to find the way, and use it again at the spot to dig. If a place is too hard to reach, assess the map and type /treasuremap swap.");
        }

        [CommandHandler("createtreasuremap", AccessLevel.Developer, CommandHandlerFlag.RequiresWorld, 1, "Creates a treasure map in your pack.", "<weenie class id of the creature that had it>")]
        public static void HandleCreate(Session session, params string[] parameters)
        {
            if (!uint.TryParse(parameters[0], out var id) || DatabaseManager.World.GetCachedWeenie(id) is not { WeenieType: WeenieType.Creature } weenie)
            {
                CommandHandlerHelper.WriteOutputInfo(session, "There is no such creature.");
                return;
            }

            var level = weenie.GetProperty(PropertyInt.Level) ?? 1;

            if (Creature.CreateTreasureMap(id, weenie.GetProperty(PropertyString.Name), level) is not { } map)
                CommandHandlerHelper.WriteOutputInfo(session, "There is no place to dig for that level, or the map's weenie is missing.");
            else if (!session.Player.TryCreateInInventoryWithNetworking(map))
                map.Destroy();
        }
    }
}
