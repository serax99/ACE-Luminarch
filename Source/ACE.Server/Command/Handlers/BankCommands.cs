using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: bank. See Luminarch/BANK.md
    /// </summary>
    public static class BankCommands
    {
        private const string Usage =
            "[deposit [currency | notes | peas] [amount] | sales <on | off> | withdraw <currency> <amount> | withdraw notes <value> [count] | transfer <currency> <amount> <character>]\n" +
            "Without anything, it shows what your account has in the bank. All your characters share it.\n" +
            "deposit alone puts in all coins, trade notes, scarab peas, luminance and other items the bank takes.\n" +
            "sales sets whether what vendors pay this character goes into the bank.\n" +
            "Amounts can be short: 10k, 1.5m, 2b. Short for the rest: /b d, /b w p 10k, /b t p 1m Name.";

        private static readonly TimeSpan cooldown = TimeSpan.FromSeconds(1);
        private static readonly ConditionalWeakTable<Player, StrongBox<DateTime>> lastUsed = new();

        [CommandHandler("b", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Short for /bank.", Usage)]
        public static void HandleB(Session session, params string[] parameters) => HandleBank(session, parameters);

        [CommandHandler("bank", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Shows and uses the bank of your account.", Usage)]
        public static void HandleBank(Session session, params string[] parameters)
        {
            var player = session.Player;
            var problem = player.GetBankProblem();

            if (problem == null && parameters.Length > 0)
            {
                var last = lastUsed.GetOrCreateValue(player);

                if (DateTime.UtcNow - last.Value < cooldown)
                    problem = "Wait a second before you use the bank again.";
                else
                    last.Value = DateTime.UtcNow;
            }

            if (problem != null)
            {
                Tell(session, problem);
                return;
            }

            var action = parameters.FirstOrDefault()?.ToLowerInvariant();
            var rest = parameters.Skip(1).ToArray();

            Tell(session, action switch
            {
                null or "balance" => ShowBalances(player.Character.AccountId, "Your account has in the bank:"),
                "deposit" or "d" => Deposit(player, rest),
                "withdraw" or "w" => Withdraw(player, rest),
                "transfer" or "t" => Transfer(player, rest),
                "sales" or "s" => SetSales(player, rest),
                _ => $"Use /bank {Usage}",
            });
        }

        private static string ShowBalances(uint accountId, string title)
        {
            return title + string.Concat(Bank.GetCurrencies().Where(c => c != Bank.Radiance || Bank.GetBalance(accountId, c) > 0).Select(c => $"\n{Bank.GetBalance(accountId, c) ?? 0:N0} {c}"));
        }

        private static bool IsNotes(string text) => text.ToLowerInvariant() is "notes" or "n";

        private static bool IsPeas(string text) => text.ToLowerInvariant() is "peas" or "pea";

        private static string SetSales(Player player, string[] parameters)
        {
            if (!PropertyManager.GetBool("vendors_pay_bank").Item)
                return "Vendors only pay in coins on this server.";

            switch (parameters.FirstOrDefault()?.ToLowerInvariant())
            {
                case "on":
                    player.RemoveProperty(PropertyBool.SalesInCoins);
                    break;
                case "off":
                    player.SetProperty(PropertyBool.SalesInCoins, true);
                    break;
                case null:
                    break;
                default:
                    return "Use /bank sales on, or /bank sales off.";
            }

            return player.GetProperty(PropertyBool.SalesInCoins) == true
                ? "Vendors pay this character in coins. With /bank sales on, it goes into the bank."
                : "What vendors pay this character goes into the bank. With /bank sales off, you get coins.";
        }

        private static string Deposit(Player player, string[] parameters)
        {
            var done = new List<string>();

            void Add(long amount, string what)
            {
                if (amount > 0)
                    done.Add($"{amount:N0} {what}");
            }

            if (parameters.Length == 0 || parameters[0].ToLowerInvariant() is "all" or "a")
            {
                Add(player.DepositCoins(), "pyreals in coins");
                Add(player.DepositTradeNotes(), "pyreals in trade notes");
                Add(player.DepositPeas(), "pyreals for peas");
                Add(player.DepositLuminance(), Bank.Luminance);

                foreach (var other in Bank.GetItems().Values.Distinct().Order())
                    Add(player.DepositBankItems(other), other);
            }
            else if (IsNotes(parameters[0]))
                Add(player.DepositTradeNotes(), "pyreals in trade notes");
            else if (IsPeas(parameters[0]))
                Add(player.DepositPeas(), "pyreals for peas");
            else
            {
                var currencies = Bank.GetCurrencies();
                var currency = Bank.FindCurrency(parameters[0], currencies);
                var max = long.MaxValue;

                if (currency == null)
                    return UnknownCurrency(currencies);

                if (parameters.Length > 1 && !Bank.TryParseAmount(parameters[1], out max))
                    return "That isn't a valid amount. Use for example 5000, 10k or 1.5m.";

                Add(currency switch
                {
                    Bank.Pyreals => player.DepositCoins(max),
                    Bank.Luminance => player.DepositLuminance(max),
                    _ => player.DepositBankItems(currency, max),
                }, currency);
            }

            return done.Count == 0 ? "You have nothing to deposit." : $"You have deposited {string.Join(", ", done)}.";
        }

        private static string Withdraw(Player player, string[] parameters)
        {
            if (parameters.Length > 1 && IsNotes(parameters[0]))
            {
                long count = 1;

                if (!Bank.TryParseAmount(parameters[1], out var value) || parameters.Length > 2 && !Bank.TryParseAmount(parameters[2], out count))
                    return "Use /bank withdraw notes <value> [count], for example /bank withdraw notes 250k 4.";

                return player.WithdrawTradeNotes(value, count) ?? $"You have withdrawn {count:N0} trade {(count == 1 ? "note" : "notes")} of {value:N0}.";
            }

            if (parameters.Length < 2 || !Bank.TryParseAmount(parameters[1], out var amount))
                return "Use /bank withdraw <currency> <amount>, for example /bank withdraw pyreals 10k.";

            var currencies = Bank.GetCurrencies();
            var currency = Bank.FindCurrency(parameters[0], currencies);

            if (currency == null)
                return UnknownCurrency(currencies);

            var problem = currency switch
            {
                Bank.Pyreals => player.WithdrawCoins(amount),
                Bank.Luminance => player.WithdrawLuminance(amount),
                _ => player.WithdrawBankItems(currency, amount),
            };

            return problem ?? $"You have withdrawn {amount:N0} {currency}.";
        }

        private static string Transfer(Player player, string[] parameters)
        {
            if (parameters.Length < 3 || !Bank.TryParseAmount(parameters[1], out var amount))
                return "Use /bank transfer <currency> <amount> <character>, for example /bank transfer pyreals 1m Asheron.";

            var currencies = Bank.GetCurrencies();
            var currency = Bank.FindCurrency(parameters[0], currencies);

            if (currency == null)
                return UnknownCurrency(currencies);

            var name = string.Join(' ', parameters.Skip(2));
            var receiver = PlayerManager.FindByName(name);

            if (receiver == null)
                return $"There is no character named {name}.";

            return player.TransferFromBank(currency, amount, receiver) ?? $"You have sent {amount:N0} {currency} to {receiver.Name}.";
        }

        private static string UnknownCurrency(List<string> currencies) => $"The bank keeps {string.Join(", ", currencies)}.";

        [CommandHandler("bankadmin", AccessLevel.Admin, CommandHandlerFlag.None, 1, "Manages the bank.",
            "show <character> | log <character> | lock <character> | unlock <character>\n" +
            "give <currency> <amount> <character> | take <currency> <amount> <character>\n" +
            "items | item <weenie class id> <currency> | item <weenie class id> none")]
        public static void HandleBankAdmin(Session session, params string[] parameters)
        {
            Tell(session, parameters[0].ToLowerInvariant() switch
            {
                "show" => ForAccount(parameters.Skip(1), (id, name) => ShowBalances(id, $"The account of {name} has in the bank{(Bank.IsLocked(id) ? " (locked)" : "")}:")),
                "log" => ForAccount(parameters.Skip(1), ShowLog),
                "lock" => ForAccount(parameters.Skip(1), (id, name) => SetLocked(id, name, true)),
                "unlock" => ForAccount(parameters.Skip(1), (id, name) => SetLocked(id, name, false)),
                "give" => Change(session, parameters, 1),
                "take" => Change(session, parameters, -1),
                "items" => "The bank takes coins, trade notes, luminance, and these items:" + string.Concat(Bank.GetItems().Select(i => $"\n{i.Key} {DatabaseManager.World.GetCachedWeenie(i.Key)?.GetName()}: {i.Value}")),
                "item" => SetItem(parameters),
                _ => "Unknown action. See /acehelp bankadmin.",
            });
        }

        private static string ForAccount(IEnumerable<string> name, Func<uint, string, string> action)
        {
            var player = PlayerManager.FindByName(string.Join(' ', name));

            return player?.Account == null ? "There is no character with that name." : action(player.Account.AccountId, player.Name);
        }

        private static string ShowLog(uint accountId, string name)
        {
            return $"The last changes to the bank of {name}:" + string.Concat(BankDatabase.GetLog(accountId, 20)
                .Select(e => $"\n{e.Time:yyyy-MM-dd HH:mm:ss} {e.Character}: {e.Kind} {e.Change:+#,0;-#,0} {e.Currency} {e.Detail} = {e.Balance:N0}"));
        }

        private static string SetLocked(uint accountId, string name, bool locked)
        {
            Bank.SetLocked(accountId, locked);

            return $"The bank of {name} is {(locked ? "locked" : "open")} now.";
        }

        private static string Change(Session session, string[] parameters, int sign)
        {
            var currencies = Bank.GetCurrencies();
            var currency = parameters.Length > 3 ? Bank.FindCurrency(parameters[1], currencies) : null;

            if (currency == null || !Bank.TryParseAmount(parameters[2], out var amount))
                return $"Use /bankadmin {parameters[0]} <currency> <amount> <character>. {UnknownCurrency(currencies)}";

            return ForAccount(parameters.Skip(3), (id, name) =>
            {
                var result = Bank.Apply("admin", session?.Player?.Name ?? "Console", new BankChange(id, currency, sign * amount));

                return result == BankResult.Ok ? ShowBalances(id, $"Done. The account of {name} has in the bank:") : $"That didn't work: {result}.";
            });
        }

        private static string SetItem(string[] parameters)
        {
            if (parameters.Length != 3 || !uint.TryParse(parameters[1], out var wcid))
                return "Use /bankadmin item <weenie class id> <currency>, or none in place of the currency.";

            var currency = parameters[2].ToLowerInvariant();

            if (currency == "none")
            {
                Bank.SetItem(wcid, null);
                return $"The bank doesn't take {wcid} any more. What it has stays there, but can't be withdrawn until an item of that currency is on the list.";
            }

            var weenie = DatabaseManager.World.GetCachedWeenie(wcid);

            if (weenie == null)
                return $"There is no weenie {wcid}.";
            if (weenie.WeenieType is WeenieType.Coin or WeenieType.Container || weenie.GetProperty(PropertyInt.ItemType) == (int)ItemType.PromissoryNote)
                return "The bank can't take that as an item.";
            if (currency.Length > 30 || !currency.All(char.IsAsciiLetter) || currency is Bank.Pyreals or Bank.Luminance or Bank.Radiance or "notes" or "all")
                return "The currency needs a name of its own, of up to 30 letters.";

            Bank.SetItem(wcid, currency);

            var uses = weenie.GetProperty(PropertyInt.MaxStructure) ?? 1;
            return $"The bank takes {weenie.GetName()} as {currency} now, {uses:N0} for each.";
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
