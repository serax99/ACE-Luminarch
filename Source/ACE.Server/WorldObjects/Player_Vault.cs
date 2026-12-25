using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Entity.Actions;
using ACE.Server.Factories;
using ACE.Server.Managers;
using ACE.Server.Network.GameEvent.Events;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: vault. See Luminarch/VAULT.md
    // The items of the vault are the same rows of `biota` as before, with the property VaultAccount and without a container.
    // Both change in one save, so an item can't be in the vault and in a pack, or in neither, whatever happens in between.
    partial class Player
    {
        private VaultKeeper vaultKeeper;

        /// <returns>Why the player can't use the vault now, or null</returns>
        private string GetVaultProblem()
        {
            if (!PropertyManager.GetBool("vault_enabled").Item)
                return "The vault is closed on this server.";
            if (IsOlthoiPlayer)
                return "Olthoi have no vault.";
            if (IsBusy || Teleporting || IsLoggingOut || IsDead)
                return "You are too busy to use the vault.";
            if (IsTrading || TradeTransferInProgress)
                return "You can't use the vault while you trade.";
            if (PKTimerActive)
                return "You can't use the vault so soon after a fight with another player.";
            if (InTrial)
                return "You can't use the vault in the Proving Grounds.";

            return null;
        }

        /// <summary>
        /// Runs the action when the vault is loaded, if the player may use it
        /// </summary>
        /// <param name="refused">Runs instead if the player may not</param>
        public void UseVault(Action<Vault> action, Action refused = null)
        {
            if (GetVaultProblem() is string problem)
            {
                refused?.Invoke();
                TellVault(problem);
                return;
            }

            Vaults.Get(Character.AccountId).ContinueWith(task => EnqueueAction(new ActionEventDelegate(() =>
            {
                if (Session == null || CurrentLandblock == null)
                    return;

                var problem = task.IsFaulted ? "The vault is closed at the moment." : GetVaultProblem();

                if (problem == null)
                {
                    lock (task.Result)
                    {
                        if (!task.Result.Locked)
                        {
                            action(task.Result);
                            return;
                        }
                    }

                    problem = "Your vault is locked.";
                }

                refused?.Invoke();
                TellVault(problem);
            })));
        }

        private void TellVault(string text)
        {
            if (text != "")
                Session?.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));
        }

        /// <param name="filter">What the window is limited to, or empty for everything</param>
        public void CallVaultKeeper(Vault vault, string filter)
        {
            if (vaultKeeper?.IsUsableBy(this) != true)
            {
                vaultKeeper?.Dismiss();
                vaultKeeper = VaultKeeper.Call(this);

                if (vaultKeeper == null)
                {
                    TellVault("There is no room for the keeper of your vault here. You can still use /vault find, get and put.");
                    return;
                }
            }

            vaultKeeper.Filter = filter;

            var shown = filter == "" ? "" : $" The window shows the {vault.Find(filter).Count:N0} with \"{filter}\".";
            TellVault($"Your vault has {vault.Items.Count:N0} items and room for {vault.Slots:N0}.{shown}");

            // the client has to know the keeper before it can open the window
            var chain = new ActionChain();
            chain.AddDelaySeconds(1);
            chain.AddAction(this, () => ShowVaultKeeper(vault));
            chain.EnqueueChain();
        }

        /// <summary>
        /// Brings the window up to date, if there is a keeper
        /// </summary>
        private void ShowVaultKeeper(Vault vault)
        {
            if (vaultKeeper?.IsUsableBy(this) == true)
                vaultKeeper.Show(vault);
        }

        /// <returns>What to tell the player, and how many of the items were stored</returns>
        public (string Text, int Moved) DepositInVault(Vault vault, IReadOnlyList<WorldObject> items, VaultKeeper keeper = null)
        {
            var stored = new List<VaultLogEntry>();
            var problems = new List<string>();

            foreach (var item in items)
            {
                var problem = vault.Items.Count >= vault.Slots ? "the vault is full" : Vault.GetProblem(item);

                if (problem == null)
                {
                    // removing it saves it, with this
                    item.SetProperty(PropertyInstanceId.VaultAccount, vault.AccountId);

                    if (TryRemoveFromInventoryWithNetworking(item.Guid, out _, keeper != null ? RemoveFromInventoryAction.SellItem : RemoveFromInventoryAction.GiveItem))
                    {
                        if (keeper != null)
                            Session.Network.EnqueueSend(new GameEventItemServerSaysContainId(Session, item, keeper));

                        vault.Items.Add(item.Guid.Full, item);
                        stored.Add(LogVault(vault, "deposit", item));
                        continue;
                    }

                    item.RemoveProperty(PropertyInstanceId.VaultAccount);
                    problem = "you don't have it in your packs";
                }

                problems.Add($"You can't store {DescribeForVault(item)}: {problem}.");
            }

            Vaults.AddLog(stored);

            if (stored.Count > 0)
                problems.Insert(0, $"You have stored {Summarize(stored)}. Your vault has {vault.Items.Count:N0} items and room for {vault.Slots:N0}.");

            return (string.Join('\n', problems.Take(10)), stored.Count);
        }

        /// <param name="items">The guids of the items, and how many of the stack. 0 is all</param>
        /// <returns>What to tell the player, and how many of the items were taken</returns>
        public (string Text, int Moved) WithdrawFromVault(Vault vault, IReadOnlyList<(uint Guid, int Amount)> items)
        {
            var taken = new List<VaultLogEntry>();
            var problem = "";

            foreach (var (guid, amount) in items)
            {
                if (!vault.Items.TryGetValue(guid, out var item))
                {
                    problem = "That isn't in your vault any more.";
                    continue;
                }

                if (Market.GetByItem(guid) is MarketListing listing)
                {
                    problem = $"{DescribeForVault(item)} is for sale on the market. Use /market cancel {listing.Id} first.";
                    continue;
                }

                var isPart = amount > 0 && amount < (item.StackSize ?? 1);
                var burden = isPart ? (item.StackUnitEncumbrance ?? 0) * amount : item.EncumbranceVal ?? 0;

                if (!CanAddToInventory(item.UseBackpackSlot ? 1 : 0, item.UseBackpackSlot ? 0 : 1, burden))
                {
                    problem = $"You have no room for {DescribeForVault(item)}, or can't carry that much.";
                    break;
                }

                if (!CheckUniques(item)) // tells the player
                    continue;

                if (isPart)
                    item = SplitVaultStack(item, amount);

                item.RemoveProperty(PropertyInstanceId.VaultAccount);

                // this saves it, with the pack it is in now
                if (!TryCreateInInventoryWithNetworking(item))
                {
                    log.LogError("[VAULT] {Name} couldn't take {Item} (0x{Guid}) after it was checked", Name, item.Name, item.Guid);

                    item.SetProperty(PropertyInstanceId.VaultAccount, vault.AccountId);
                    item.SaveBiotaToDatabase();
                    vault.Items.TryAdd(item.Guid.Full, item);
                    problem = $"You couldn't take {DescribeForVault(item)}.";
                    break;
                }

                vault.Items.Remove(item.Guid.Full);
                taken.Add(LogVault(vault, "withdraw", item));
            }

            Vaults.AddLog(taken);

            if (taken.Count > 0)
                problem = $"You have taken {Summarize(taken)} from your vault.\n{problem}";

            return (problem.Trim(), taken.Count);
        }

        /// <summary>
        /// As when a player splits a stack in a pack. The rest is saved first, so there are never too many.
        /// </summary>
        private static WorldObject SplitVaultStack(WorldObject stack, int amount)
        {
            var part = WorldObjectFactory.CreateNewWorldObject(stack.WeenieClassId);

            part.SetStackSize(amount);
            stack.SetStackSize(stack.StackSize - amount);
            stack.SaveBiotaToDatabase();

            return part;
        }

        private VaultLogEntry LogVault(Vault vault, string kind, WorldObject item)
        {
            return new VaultLogEntry(vault.AccountId, Name, kind, item.Guid.Full, item.WeenieClassId, item.NameWithMaterial, item.StackSize ?? 1);
        }

        private static string Summarize(List<VaultLogEntry> entries)
        {
            return entries.Count > 5 ? $"{entries.Count:N0} items" : string.Join(", ", entries.Select(e => e.Amount > 1 ? $"{e.Amount:N0} {e.ItemName}" : e.ItemName));
        }

        public static string DescribeForVault(WorldObject item)
        {
            return item.StackSize > 1 ? $"{item.StackSize:N0} {item.NameWithMaterial}" : item.NameWithMaterial;
        }

        /// <summary>
        /// The player has "sold" items to the keeper
        /// </summary>
        private void SellToVaultKeeper(VaultKeeper keeper, List<ItemProfile> profiles)
        {
            UseVaultKeeper(keeper, vault =>
            {
                var items = profiles.Select(p => p.ObjectGuid).Distinct().Select(g => GetInventoryItem(g)).ToList();

                return items.Contains(null) || items.Count == 0 ? ("You can only store what is in your packs.", 0) : DepositInVault(vault, items, keeper);
            });
        }

        /// <summary>
        /// The player has "bought" items from the keeper
        /// </summary>
        private void BuyFromVaultKeeper(VaultKeeper keeper, List<ItemProfile> profiles)
        {
            UseVaultKeeper(keeper, vault =>
            {
                var items = profiles.Where(p => p.IsValidAmount).DistinctBy(p => p.ObjectGuid).Select(p => (keeper.GetItem(p.ObjectGuid) ?? 0, p.Amount)).ToList();

                return items.Count == 0 ? ("That isn't a valid amount.", 0) : WithdrawFromVault(vault, items);
            });
        }

        private void UseVaultKeeper(VaultKeeper keeper, Func<Vault, (string Text, int Moved)> action)
        {
            SendUseDoneEvent();

            // otherwise the client keeps waiting for the items
            void Fail() => Session.Network.EnqueueSend(new GameEventInventoryServerSaveFailed(Session, Guid.Full));

            if (!keeper.IsUsableBy(this))
            {
                Fail();
                TellVault("That isn't the keeper of your vault, or it is too far away.");
                return;
            }

            UseVault(vault =>
            {
                var (text, moved) = action(vault);

                if (moved == 0)
                    Fail();
                else
                    Session.Network.EnqueueSend(new GameMessageSound(Guid, Sound.PickUpItem));

                TellVault(text);

                ShowVaultKeeper(vault);
            }, Fail);
        }
    }
}
