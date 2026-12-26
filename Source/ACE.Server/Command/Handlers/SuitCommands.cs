using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

using ACE.Entity.Enum;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.Web;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: suit builder. See Luminarch/SUIT-BUILDER.md
    /// </summary>
    public static class SuitCommands
    {
        private const string Usage =
            "[list | pull]\n" +
            "/suit list shows the pieces of the suit you have sent from the website, and where each one is.\n" +
            "/suit pull takes its pieces out of your vault.";

        private static readonly TimeSpan cooldown = TimeSpan.FromSeconds(1);
        private static readonly ConditionalWeakTable<Player, StrongBox<DateTime>> lastUsed = new();

        [CommandHandler("suit", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Shows the suit you have built on the website, and takes it out of your vault.", Usage)]
        public static void HandleSuit(Session session, params string[] parameters)
        {
            var player = session.Player;
            var last = lastUsed.GetOrCreateValue(player);

            if (DateTime.UtcNow - last.Value < cooldown)
                return;

            last.Value = DateTime.UtcNow;

            var action = parameters.FirstOrDefault()?.ToLowerInvariant();

            if (action is not ("list" or "pull"))
            {
                Tell(session, $"Use /suit {Usage}");
                return;
            }

            var plan = Suits.GetPlan(player.Character.AccountId);

            if (plan == null)
            {
                Tell(session, WebSite.IsRunning && Suits.IsEnabled ? $"Build a suit on {WebSite.PublicAddress}/suit first, and choose \"Send to the game\" there. /weblogin gives you a code to sign in." : "This server has no suit builder at the moment.");
                return;
            }

            player.UseVault(vault =>
            {
                var text = new StringBuilder();

                if (action == "pull")
                {
                    var stored = plan.Where(p => vault.Items.ContainsKey(p.Guid) && Market.GetByItem(p.Guid) == null).Select(p => (p.Guid, 0)).ToList();

                    text.AppendLine(stored.Count > 0 ? player.WithdrawFromVault(vault, stored).Text : "Your vault has no piece of your suit that you can take.");
                }

                text.Append("Your suit:");

                foreach (var piece in plan)
                {
                    var where = player.GetEquippedItem(piece.Guid) != null ? "you wear it"
                        : player.GetInventoryItem(piece.Guid) != null ? "in your packs"
                        : vault.Items.ContainsKey(piece.Guid) ? Market.GetByItem(piece.Guid) != null ? "in your vault, but for sale" : "in your vault"
                        // it was one of those when the suit was sent
                        : piece.Where.Contains("your vault") || piece.Where.EndsWith(player.Name.TrimStart('+')) ? "not here any more" : piece.Where;

                    text.Append($"\n- {piece.Name}: {where}{(string.IsNullOrEmpty(piece.Note) ? "" : $". {piece.Note}")}");
                }

                Tell(session, text.ToString());
            });
        }

        private static void Tell(Session session, string text) => session.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));
    }
}
