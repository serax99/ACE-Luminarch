using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Entity.Actions;
using ACE.Server.Factories;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: bank. See Luminarch/BANK.md
    // What moves in is taken from the player first, and what moves out is taken from the bank first,
    // so a crash in between can't leave the same thing in both places.
    partial class Player
    {
        private const int MaxWithdrawnStacks = 1000;

        private uint BankAccountId => Character.AccountId;

        /// <summary>
        /// The coins in the packs, and the pyreals in the bank. The client is told this in place of CoinValue,
        /// as it won't ask for a purchase it thinks the player can't pay.
        /// </summary>
        public int SpendableCoins => GetSpendable(coinStackWcid);

        /// <summary>
        /// How many of an item the player can pay a vendor with: those in the packs, and those the bank can stand in for
        /// </summary>
        public int GetSpendable(uint currencyWcid)
        {
            return IsOlthoiPlayer || !PropertyManager.GetBool("bank_pays_vendors").Item ? GetCarried(currencyWcid) : GetPayable(currencyWcid);
        }

        /// <summary>
        /// How many of an item the player has in the packs, and in the bank or what can stand in for them there
        /// </summary>
        private int GetPayable(uint currencyWcid)
        {
            var carried = GetCarried(currencyWcid);

            if (GetBankPrice(currencyWcid) is not var (currency, units) || Bank.IsLocked(BankAccountId))
                return carried;

            var banked = Math.Min((Bank.GetBalance(BankAccountId, currency) ?? 0) / units, int.MaxValue);

            return (int)Math.Min(carried + banked, int.MaxValue);
        }

        private int GetCarried(uint currencyWcid) => currencyWcid == coinStackWcid ? CoinValue ?? 0 : GetNumInventoryItemsOfWCID(currencyWcid);

        /// <returns>What the bank pays in place of one of these items, or null if it can't</returns>
        private static (string Currency, long Units)? GetBankPrice(uint wcid)
        {
            if (wcid == coinStackWcid)
                return (Bank.Pyreals, 1);

            var weenie = DatabaseManager.World.GetCachedWeenie(wcid);

            if (weenie == null)
                return null;

            if (weenie.ClassName.StartsWith("tradenote"))
                return weenie.GetValue() is > 0 and var value ? (Bank.Pyreals, value) : null;

            // one item with several uses is worth several in the bank, so it can't stand in for one
            if (Bank.GetItems().TryGetValue(wcid, out var currency) && (weenie.GetProperty(PropertyInt.MaxStructure) ?? 1) <= 1)
                return (currency, 1);

            return null;
        }

        /// <summary>
        /// Can be called from any thread
        /// </summary>
        public void SendSpendableCoins()
        {
            EnqueueAction(new ActionEventDelegate(() =>
                Session?.Network.EnqueueSend(new GameMessagePrivateUpdatePropertyInt(this, PropertyInt.CoinValue, SpendableCoins))));
        }

        /// <summary>
        /// Takes the part of a price from the bank that the player doesn't carry
        /// </summary>
        public bool PayVendorFromBank(uint price, Vendor vendor)
        {
            var currencyWcid = vendor.AlternateCurrency ?? coinStackWcid;

            if (GetSpendable(currencyWcid) < price || GetBankPrice(currencyWcid) is not var (currency, units))
                return false;

            return Bank.Apply("vendor", Name, new BankChange(BankAccountId, currency, (GetCarried(currencyWcid) - (long)price) * units, vendor.Name)) == BankResult.Ok;
        }

        /// <returns>Why the player can't use the bank now, or null</returns>
        public string GetBankProblem()
        {
            if (IsOlthoiPlayer)
                return "Olthoi have no bank.";
            if (IsBusy || Teleporting || IsLoggingOut || IsDead)
                return "You are too busy to use the bank.";
            if (IsTrading || TradeTransferInProgress)
                return "You can't use the bank while you trade.";
            if (Bank.GetBalance(BankAccountId, Bank.Pyreals) == null)
                return "The bank is closed at the moment.";
            if (Bank.IsLocked(BankAccountId))
                return "Your bank is locked.";

            return null;
        }

        /// <returns>How much was deposited</returns>
        public long DepositCoins(long max = long.MaxValue)
        {
            return DepositItems(Bank.Pyreals, "coins", GetInventoryItemsOfWCID(coinStackWcid), i => i.StackSize ?? 1, max);
        }

        public long DepositTradeNotes()
        {
            return DepositItems(Bank.Pyreals, "trade notes", GetTradeNotes(), i => i.Value ?? 0, long.MaxValue);
        }

        /// <summary>
        /// Sells the peas of scarabs to the bank
        /// </summary>
        public long DepositPeas()
        {
            return DepositItems(Bank.Pyreals, "peas", GetAllPossessions(), i => Bank.GetPeaPrice(i, i.StackSize ?? 1), long.MaxValue);
        }

        /// <summary>
        /// Whether what vendors pay goes into the bank. Players can turn it off for their character
        /// </summary>
        public bool SalesGoToBank => PropertyManager.GetBool("vendors_pay_bank").Item && GetProperty(PropertyBool.SalesInCoins) != true
            && !IsOlthoiPlayer && Bank.GetBalance(BankAccountId, Bank.Pyreals) != null && !Bank.IsLocked(BankAccountId);

        /// <returns>False if the player has to get coins instead</returns>
        private bool DepositSale(Vendor vendor, int amount)
        {
            if (amount <= 0 || Bank.Apply("sale", Name, new BankChange(BankAccountId, Bank.Pyreals, amount, vendor.Name)) != BankResult.Ok)
                return false;

            Session.Network.EnqueueSend(new GameMessageSystemChat($"{amount:N0} {(amount == 1 ? "pyreal" : "pyreals")} went into your bank.", ChatMessageType.Broadcast));
            return true;
        }

        /// <summary>
        /// Deposits all items that belong to a currency of the list
        /// </summary>
        public long DepositBankItems(string currency, long max = long.MaxValue)
        {
            var items = Bank.GetItems().Where(i => i.Value == currency).SelectMany(i => GetInventoryItemsOfWCID(i.Key)).ToList();

            return DepositItems(currency, "", items, i => i.MaxStructure > 0 ? i.Structure ?? 0 : i.StackSize ?? 1, max);
        }

        private long DepositItems(string currency, string detail, List<WorldObject> items, Func<WorldObject, long> getUnits, long max)
        {
            long total = 0;

            foreach (var item in items)
            {
                var units = getUnits(item);
                var left = max - total;

                if (units <= 0 || left <= 0)
                    continue;

                if (units <= left)
                {
                    if (TryConsumeFromInventoryWithNetworking(item))
                        total += units;
                }
                else if (units == item.StackSize && TryConsumeFromInventoryWithNetworking(item, (int)left))
                {
                    // otherwise the smaller stack would only be saved with the player, some minutes later
                    item.SaveBiotaToDatabase();
                    total += left;
                }
            }

            return Credit(currency, total, detail);
        }

        public long DepositLuminance(long max = long.MaxValue)
        {
            var amount = Math.Min(max, AvailableLuminance ?? 0);

            if (amount <= 0)
                return 0;

            ChangeLuminance(-amount);

            return Credit(Bank.Luminance, amount, "");
        }

        private long Credit(string currency, long amount, string detail)
        {
            if (amount <= 0)
                return 0;

            var result = Bank.Apply("deposit", Name, new BankChange(BankAccountId, currency, amount, detail));

            if (result == BankResult.Ok)
                return amount;

            // only if an admin locks the bank at this very moment
            log.LogError("[BANK] {Name} lost {Amount} {Currency} in a deposit: {Result}", Name, amount, currency, result);
            return 0;
        }

        private void ChangeLuminance(long amount)
        {
            AvailableLuminance = (AvailableLuminance ?? 0) + amount;
            Session.Network.EnqueueSend(new GameMessagePrivateUpdatePropertyInt64(this, PropertyInt64.AvailableLuminance, AvailableLuminance ?? 0));
            SaveBiotaToDatabase();
        }

        /// <returns>Why it failed, or null</returns>
        public string WithdrawLuminance(long amount)
        {
            var room = (MaximumLuminance ?? 0) - (AvailableLuminance ?? 0);

            if (MaximumLuminance is null or 0)
                return "This character can't hold luminance yet.";
            if (amount > room)
                return $"This character has room for {room:N0} more luminance.";

            var problem = Debit(Bank.Luminance, amount, "");

            if (problem == null)
                ChangeLuminance(amount);

            return problem;
        }

        public string WithdrawCoins(long amount) => WithdrawItems(Bank.Pyreals, "coins", [(coinStackWcid, amount, 1)]);

        /// <param name="value">What each trade note is worth</param>
        public string WithdrawTradeNotes(long value, long count)
        {
            if (!TradeNotes.TryGetValue(value, out var wcid) || DatabaseManager.World.GetCachedWeenie(wcid)?.GetValue() != value)
                return $"There are trade notes of {string.Join(", ", TradeNotes.Keys.Select(v => v.ToString("N0")))}.";

            return WithdrawItems(Bank.Pyreals, "trade notes", [(wcid, count, value)]);
        }

        private static readonly SortedDictionary<long, uint> TradeNotes = new()
        {
            [100] = 2621, [500] = 2622, [1000] = 2623, [5000] = 2624, [10000] = 2625, [50000] = 2626, [100000] = 2627,
            [150000] = 20628, [200000] = 20629, [250000] = 20630,
        };

        public string WithdrawBankItems(string currency, long amount)
        {
            // an item with uses is only handed out with all of them, as a vendor pays the same for one that is nearly used up
            var items = Bank.GetItems().Where(i => i.Value == currency)
                .Select(i => (Wcid: i.Key, Uses: DatabaseManager.World.GetCachedWeenie(i.Key)?.GetProperty(PropertyInt.MaxStructure) ?? 1))
                .OrderByDescending(i => i.Uses).ThenBy(i => i.Wcid);

            var withdrawn = new List<(uint, long, long)>();
            var left = amount;

            foreach (var (wcid, uses) in items)
            {
                if (left / uses > 0)
                    withdrawn.Add((wcid, left / uses, uses));

                left %= uses;
            }

            if (left > 0)
                return $"The bank has no items that make exactly {amount:N0}.";

            return WithdrawItems(currency, "", withdrawn);
        }

        private string WithdrawItems(string currency, string detail, List<(uint Wcid, long Count, long Units)> items)
        {
            var room = new ItemsToReceive(this);
            long total = 0, stacks = 0;

            foreach (var (wcid, count, units) in items)
            {
                var weenie = DatabaseManager.World.GetCachedWeenie(wcid);

                if (weenie == null)
                    return "The bank doesn't have that item.";

                // a million million notes would not fit in the numbers below
                stacks += count / weenie.GetMaxStackSize();

                if (stacks > MaxWithdrawnStacks)
                    return "You don't have enough room in your packs for that.";

                room.Add(wcid, (int)count);
                total += count * units;
            }

            if (Bank.GetBalance(BankAccountId, currency) < total)
                return $"You don't have {total:N0} {currency} in the bank.";
            if (room.PlayerExceedsAvailableBurden)
                return "You are too encumbered for that.";
            if (room.PlayerExceedsLimits)
                return "You don't have enough room in your packs for that.";

            var problem = Debit(currency, total, detail);

            if (problem != null)
                return problem;

            foreach (var (wcid, count, units) in items)
            {
                for (var left = count; left > 0;)
                {
                    var item = WorldObjectFactory.CreateNewWorldObject(wcid);
                    var size = Math.Min(left, item?.MaxStackSize ?? 1);

                    if (item?.MaxStackSize != null)
                        item.SetStackSize((int)size);

                    if (item == null || !TryCreateInInventoryWithNetworking(item))
                    {
                        // this shouldn't happen, as there was room
                        item?.Destroy();
                        log.LogError("[BANK] {Name} got {Left} of {Count} items {Wcid} back into the bank", Name, left, count, wcid);
                        Bank.Apply("withdraw", Name, new BankChange(BankAccountId, currency, left * units, "returned"));
                        break;
                    }

                    left -= size;
                }
            }

            return null;
        }

        private string Debit(string currency, long amount, string detail)
        {
            return Bank.Apply("withdraw", Name, new BankChange(BankAccountId, currency, -amount, detail)) switch
            {
                BankResult.Ok => null,
                BankResult.TooLittle => $"You don't have {amount:N0} {currency} in the bank.",
                _ => "The bank is closed at the moment.",
            };
        }

        /// <returns>Why it failed, or null</returns>
        public string TransferFromBank(string currency, long amount, IPlayer receiver)
        {
            var receiverId = receiver.Account?.AccountId ?? 0;

            if (!PropertyManager.GetBool("bank_transfers").Item)
                return "Transfers are turned off on this server.";
            if (receiverId == 0 || receiver.IsDeleted || receiver.IsPendingDeletion)
                return $"{receiver.Name} can't receive anything.";
            if (receiverId == BankAccountId)
                return $"{receiver.Name} is on your account, and shares this bank already.";
            if (Bank.GetItems().Any(i => i.Value == currency && (DatabaseManager.World.GetCachedWeenie(i.Key)?.GetProperty(PropertyInt.Attuned) ?? 0) > 0))
                return $"You can't give {currency} to others, as they are attuned.";

            switch (Bank.Apply("transfer", Name, new BankChange(BankAccountId, currency, -amount, $"to {receiver.Name}"), new BankChange(receiverId, currency, amount, $"from {Name}")))
            {
                case BankResult.Ok:
                    (receiver as Player)?.Session?.Network.EnqueueSend(new GameMessageSystemChat($"{Name} has sent {amount:N0} {currency} to your bank.", ChatMessageType.Broadcast));
                    return null;
                case BankResult.TooLittle:
                    return $"You don't have {amount:N0} {currency} in the bank.";
                case BankResult.Unavailable:
                    return "The bank is closed at the moment.";
                default:
                    return $"The bank of {receiver.Name} doesn't accept that.";
            }
        }
    }
}
