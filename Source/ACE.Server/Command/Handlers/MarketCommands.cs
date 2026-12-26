using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.Web;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: market. See Luminarch/MARKET.md
    /// </summary>
    public static class MarketCommands
    {
        private const int MaxLines = 20;

        private const string Usage =
            "[find <words> | look <number> | buy <number> | sell <number or name> <price> | mine | cancel <number>]\n" +
            "Buys and sells items for pyreals. Items come from and go to your vault, and pyreals from and to your bank.\n" +
            "To sell something, store it with /vault put, then use /market sell with its name, or its number in your last /vault find.\n" +
            "Prices can be short: 10k, 1.5m, 2b. A stack is sold as a whole.";

        private static readonly TimeSpan cooldown = TimeSpan.FromSeconds(1);
        private static readonly ConditionalWeakTable<Player, StrongBox<DateTime>> lastUsed = new();

        [CommandHandler("market", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Buys and sells items on the market.", Usage)]
        public static void HandleMarket(Session session, params string[] parameters)
        {
            var player = session.Player;
            var last = lastUsed.GetOrCreateValue(player);

            if (DateTime.UtcNow - last.Value < cooldown)
            {
                Tell(session, "Wait a second before you use the market again.");
                return;
            }

            last.Value = DateTime.UtcNow;

            if (!Market.IsOpen)
            {
                Tell(session, "The market is closed at the moment.");
                return;
            }

            var words = string.Join(' ', parameters.Skip(1)).Trim();
            var listing = uint.TryParse(words.TrimStart('#'), out var id) ? Market.Get(id) : null;

            switch (parameters.FirstOrDefault()?.ToLowerInvariant())
            {
                case null:
                    Tell(session, Market.Find("").Count is var count && count == 0 ? $"Nothing is for sale. Use /market {Usage}" : $"{count:N0} items are for sale. Use /market {Usage}");
                    break;

                case "find" or "list":
                    var found = Market.Find(words);

                    Tell(session, found.Count == 0 ? "Nothing for sale matches that." : $"Found {found.Count:N0} for sale:" + string.Concat(found.Take(MaxLines).Select(Describe))
                        + (found.Count > MaxLines ? $"\nand {found.Count - MaxLines:N0} more. Add words to find fewer." : ""));
                    break;

                case "look" or "buy" when listing == null:
                    Tell(session, "Nothing is for sale with that number. Use /market find to see the numbers.");
                    break;

                case "look":
                    Tell(session, $"{Describe(listing).Trim()}\n{string.Join('\n', listing.Item.Details.Concat(listing.Item.Spells))}");
                    break;

                case "buy":
                    // the price is part of the question, so that it can't change after the answer
                    player.UseVault(_ =>
                    {
                        if (!player.ConfirmationManager.EnqueueSend(new Confirmation_Custom(player.Guid, () => player.UseVault(_ => Run(session, Market.Buy(player.Character.AccountId, player.Name, listing.Id, listing.Price)))),
                            $"Do you want to buy {Market.Describe(listing.Item)} for {listing.Price:N0} pyreals?"))
                            player.SendWeenieError(WeenieError.ConfirmationInProgress);
                    });
                    break;

                case "sell" when parameters.Length > 2 && Bank.TryParseAmount(parameters[^1], out var price):
                    player.UseVault(vault =>
                    {
                        var (items, problem) = VaultCommands.Choose(player, vault, string.Join(' ', parameters[1..^1]));

                        if (items?.Count > 1)
                            problem = "You can only sell one item at a time.";

                        if (problem != null)
                            Tell(session, problem);
                        else
                            Run(session, Market.Sell(player.Character.AccountId, player.Name, items[0], price));
                    });
                    break;

                case "mine":
                    var mine = Market.GetBySeller(player.Character.AccountId);

                    Tell(session, mine.Count == 0 ? "You have nothing for sale." : "You have for sale:" + string.Concat(mine.Select(Describe)));
                    break;

                case "cancel" when id != 0:
                    Run(session, Market.Cancel(player.Character.AccountId, id));
                    break;

                default:
                    Tell(session, $"Use /market {Usage}");
                    break;
            }
        }

        private static string Describe(MarketListing l) => $"\n#{l.Id} {Market.Describe(l.Item)}: {l.Price:N0} pyreals, from {l.Seller}";

        /// <summary>
        /// Tells the result when it is there. It never waits for it, as this is a thread of the world.
        /// </summary>
        private static void Run(Session session, Task<(bool Ok, string Text)> task)
        {
            task.ContinueWith(t => Tell(session, t.IsFaulted ? "That didn't work. Try again later." : t.Result.Text));
        }

        [CommandHandler("weblogin", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Gives you a code to sign in to the website.", "")]
        public static void HandleWebLogin(Session session, params string[] parameters)
        {
            if (!WebSite.IsRunning)
                Tell(session, "This server has no website at the moment.");
            else if (session.Player.IsOlthoiPlayer)
                Tell(session, "Olthoi can't use the website.");
            else
                Tell(session, $"Go to {WebSite.PublicAddress}/sign-in and sign in with the code {WebSite.Logins.CreateCode(new WebUser(session.Player.Character.AccountId, session.Player.Name)).Insert(5, "-")}\nIt works once, for 5 minutes. Never give it to anybody, as they could sell what is in your vault.");
        }

        [CommandHandler("marketadmin", AccessLevel.Admin, CommandHandlerFlag.None, 2, "Manages the market.", "show <character> | remove <number> | signout <character>\nsignout ends all visits of that account to the website.")]
        public static void HandleMarketAdmin(Session session, params string[] parameters)
        {
            var action = parameters[0].ToLowerInvariant();
            var rest = string.Join(' ', parameters.Skip(1));

            if (action == "remove" && uint.TryParse(rest, out var id))
            {
                Run(session, Market.Cancel(null, id));
                return;
            }

            var account = PlayerManager.FindByName(rest)?.Account?.AccountId;

            if (action is not ("show" or "signout"))
                Tell(session, "Unknown action. See /acehelp marketadmin.");
            else if (account == null)
                Tell(session, "There is no character with that name.");
            else if (action == "signout")
            {
                WebSite.Logins.SignOutAccount(account.Value);
                Tell(session, "That account is signed out of the website.");
            }
            else
                Tell(session, $"For sale:{string.Concat(Market.GetBySeller(account.Value).Select(Describe))}\nBefore:"
                    + string.Concat(Database.MarketDatabase.GetHistory(account.Value, 20).Select(r => $"\n#{r.Id} {r.Closed:yyyy-MM-dd HH:mm:ss} {r.Status}: {Market.Describe(System.Text.Json.JsonSerializer.Deserialize<ItemInfo>(r.Item))} (0x{r.ItemGuid:X8}) for {r.Price:N0}, {r.Seller} to {r.Buyer ?? "nobody"}")));
        }

        private static void Tell(Session session, string text)
        {
            if (session == null)
                Console.WriteLine(text);
            else
                session.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));
        }
    }
}
