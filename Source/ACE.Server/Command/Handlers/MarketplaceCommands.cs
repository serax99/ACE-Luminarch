using System;

using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: marketplace
    /// </summary>
    public static class MarketplaceCommands
    {
        [CommandHandler("setmarketplace", AccessLevel.Admin, CommandHandlerFlag.RequiresWorld, 0,
            "Makes /marketplace and /mp lead to where you stand, facing the way you do, in the variation you are in.",
            "[off]\noff: /marketplace leads to ACE's marketplace again.")]
        public static void HandleSetMarketplace(Session session, params string[] parameters)
        {
            void Tell(string text) => CommandHandlerHelper.WriteOutputInfo(session, text, ChatMessageType.Broadcast);

            if (parameters.Length > 0 && !parameters[0].Equals("off", StringComparison.OrdinalIgnoreCase))
            {
                Tell("Stand where players should arrive and type @setmarketplace, or @setmarketplace off for ACE's marketplace.");
                return;
            }

            if (parameters.Length > 0)
            {
                PropertyManager.ModifyString(Player.MarketplaceSetting, "");
                Tell("/marketplace leads to ACE's marketplace again.");
                return;
            }

            var location = session.Player.Location;

            if (location.VariationOrNormal < Position.NormalWorld)
            {
                Tell("This is a private run, which will be gone. Go to a permanent place first.");
                return;
            }

            PropertyManager.ModifyString(Player.MarketplaceSetting, Player.FormatMarketplace(location));
            Tell($"/marketplace now leads here: {location.ToLOCString()}{(location.VariationOrNormal == Position.NormalWorld ? "" : $", in variation {location.VariationOrNormal}")}.");
        }
    }
}
