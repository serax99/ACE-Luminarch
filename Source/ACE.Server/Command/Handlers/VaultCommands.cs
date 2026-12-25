using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

using ACE.Database;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: vault. See Luminarch/VAULT.md
    /// </summary>
    public static class VaultCommands
    {
        private const int MaxLines = 30;

        private const string Usage =
            "[open [words] | find [words] | get <numbers or name> | put [name] | log]\n" +
            "Your vault stores items for all characters of your account.\n" +
            "/vault calls its keeper. Sell to it what you want to store, and buy back what you want to have. It costs nothing.\n" +
            "/vault open <words> calls it too, but shows only some items. The words can be in the name, the spells or the set.\n" +
            "/vault find <words> lists items with a number, and /vault get 1 3 takes the first and the third of that list.\n" +
            "/vault put stores the item you last examined, and /vault put <name> everything in your packs with that name.";

        private static readonly TimeSpan cooldown = TimeSpan.FromSeconds(1);

        private class State
        {
            public DateTime LastUsed;
            public List<uint> Listed = [];
        }

        private static readonly ConditionalWeakTable<Player, State> states = new();

        [CommandHandler("vault", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Stores items for all characters of your account.", Usage)]
        public static void HandleVault(Session session, params string[] parameters)
        {
            var player = session.Player;
            var state = states.GetOrCreateValue(player);

            if (DateTime.UtcNow - state.LastUsed < cooldown)
            {
                Tell(session, "Wait a second before you use the vault again.");
                return;
            }

            state.LastUsed = DateTime.UtcNow;

            var words = string.Join(' ', parameters.Skip(1)).Trim();

            switch (parameters.FirstOrDefault()?.ToLowerInvariant())
            {
                case null or "open":
                    player.UseVault(vault => player.CallVaultKeeper(vault, words));
                    break;

                case "find" or "list":
                    player.UseVault(vault =>
                    {
                        var found = vault.Find(words);

                        state.Listed = found.Take(MaxLines).Select(i => i.Guid.Full).ToList();
                        Tell(session, List(vault, found) + (found.Count > 0 ? "\nType /vault get and the numbers of those you want." : ""));
                    });
                    break;

                case "get" when words != "":
                    player.UseVault(vault =>
                    {
                        var (items, problem) = Choose(player, vault, words);

                        Tell(session, problem ?? player.WithdrawFromVault(vault, items.Select(i => (i, 0)).ToList()).Text);
                    });
                    break;

                case "put":
                    player.UseVault(vault =>
                    {
                        var items = words != "" ? player.Inventory.Values.Concat(player.Inventory.Values.OfType<Container>().SelectMany(c => c.Inventory.Values)).Where(i => HasName(i, words)).ToList()
                            : player.RequestedAppraisalTarget is uint target && player.GetInventoryItem(target) is WorldObject last ? [last] : [];

                        Tell(session, items.Count > 0 ? player.DepositInVault(vault, items).Text
                            : words == "" ? "Examine an item in your packs first, or type its name after /vault put." : $"You have nothing in your packs with the name \"{words}\".");
                    });
                    break;

                case "log":
                    player.UseVault(vault => Tell(session, ShowLog(vault.AccountId, "The last changes to your vault:")));
                    break;

                default:
                    Tell(session, $"Use /vault {Usage}");
                    break;
            }
        }

        private static bool HasName(WorldObject item, string name)
        {
            return name.Equals(item.Name, StringComparison.OrdinalIgnoreCase) || name.Equals(item.NameWithMaterial, StringComparison.OrdinalIgnoreCase) || name.Equals(item.GetPluralName(), StringComparison.OrdinalIgnoreCase);
        }

        /// <param name="words">Numbers of the last list, or the name of an item</param>
        public static (List<uint> Items, string Problem) Choose(Player player, Vault vault, string words)
        {
            var listed = states.GetOrCreateValue(player).Listed;
            var numbers = words.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries).Select(w => int.TryParse(w, out var n) ? n : (int?)null).ToList();

            if (numbers.All(n => n != null))
            {
                if (numbers.Any(n => n < 1 || n > listed.Count))
                    return (null, listed.Count == 0 ? "Use /vault find first, to get a list with numbers." : $"Your last list has the numbers 1 to {listed.Count}.");

                return (numbers.Distinct().Select(n => listed[n.Value - 1]).ToList(), null);
            }

            var named = vault.Items.Values.Where(i => HasName(i, words)).ToList();

            return named.Count switch
            {
                0 => (null, $"Your vault has nothing with the name \"{words}\". Use /vault find to search for a part of it."),
                1 => ([named[0].Guid.Full], null),
                _ => (null, $"Your vault has {named.Count:N0} of those. Use /vault find {words} to choose one."),
            };
        }

        private static string List(Vault vault, List<WorldObject> found)
        {
            if (found.Count == 0)
                return vault.Items.Count == 0 ? "The vault is empty." : "Nothing in the vault matches that.";

            return $"Found {found.Count:N0} of {vault.Items.Count:N0} items in the vault, which has room for {vault.Slots:N0}:"
                + string.Concat(found.Take(MaxLines).Select((item, i) => $"\n{i + 1}. {Player.DescribeForVault(item)}{(Market.GetByItem(item.Guid.Full) is MarketListing l ? $" (for sale for {l.Price:N0})" : "")}"))
                + (found.Count > MaxLines ? $"\nand {found.Count - MaxLines:N0} more. Add words to find fewer." : "");
        }

        private static string ShowLog(uint accountId, string title)
        {
            return title + string.Concat(VaultDatabase.GetLog(accountId, 20).Select(e => $"\n{e.Time:yyyy-MM-dd HH:mm:ss} {e.Character}: {e.Kind} {e.Amount:N0} {e.ItemName} (0x{e.ItemGuid:X8})"));
        }

        [CommandHandler("vaultadmin", AccessLevel.Admin, CommandHandlerFlag.None, 2, "Looks into vaults and manages them.",
            "show <character> [: words] | log <character> | lock <character> | unlock <character> | slots <extra slots> <character>\n" +
            "The extra slots are added to the setting vault_slots, for this account only.")]
        public static void HandleVaultAdmin(Session session, params string[] parameters)
        {
            var action = parameters[0].ToLowerInvariant();
            var extra = 0;

            if (action is not ("show" or "log" or "lock" or "unlock" or "slots") || action == "slots" && !int.TryParse(parameters[1], out extra))
            {
                Tell(session, "Unknown action. See /acehelp vaultadmin.");
                return;
            }

            var rest = string.Join(' ', parameters.Skip(action == "slots" ? 2 : 1)).Split(':', 2);
            var player = PlayerManager.FindByName(rest[0].Trim());

            if (player?.Account == null)
            {
                Tell(session, "There is no character with that name.");
                return;
            }

            var id = player.Account.AccountId;

            Vaults.Get(id).ContinueWith(task =>
            {
                if (task.IsFaulted)
                {
                    Tell(session, "Couldn't load that vault. The server's log says why.");
                    return;
                }

                var vault = task.Result;

                lock (vault)
                {
                    if (action is "lock" or "unlock" or "slots")
                    {
                        var locked = action == "slots" ? vault.Locked : action == "lock";
                        var slots = action == "slots" ? extra : vault.ExtraSlots;

                        VaultDatabase.SaveAccount(id, slots, locked);
                        (vault.Locked, vault.ExtraSlots) = (locked, slots);
                    }

                    var state = $"The vault of {player.Name} is {(vault.Locked ? "locked" : "open")} and has {vault.Items.Count:N0} items and room for {vault.Slots:N0}.";

                    Tell(session, action switch
                    {
                        "show" => $"{state}\n{List(vault, vault.Find(rest.ElementAtOrDefault(1)))}",
                        "log" => ShowLog(id, $"The last changes to the vault of {player.Name}:"),
                        _ => state,
                    });
                }
            });
        }

        private static void Tell(Session session, string text)
        {
            if (text == "")
                return;

            if (session == null)
                Console.WriteLine(text);
            else
                session.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));
        }
    }
}
