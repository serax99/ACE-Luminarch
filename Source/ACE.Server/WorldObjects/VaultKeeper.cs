using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Entity.Actions;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    /// <summary>
    /// Luminarch: vault. A vendor that one player has called, whose window shows the vault. See Luminarch/VAULT.md<para />
    /// When a vendor leaves the world, ACE deletes what is in DefaultItemsForSale and UniqueItemsForSale from the database.
    /// So those stay empty, and the window shows copies that are never saved.
    /// </summary>
    public class VaultKeeper : Vendor
    {
        private const float MaxDistance = 15;

        private static readonly TimeSpan idleTime = TimeSpan.FromMinutes(5);

        public readonly Player Owner;

        private readonly Dictionary<ObjectGuid, (WorldObject Copy, uint Item)> shown = new();

        private DateTime lastUsed = DateTime.UtcNow;

        /// <summary>
        /// The search the window is limited to
        /// </summary>
        public string Filter { get; set; } = "";

        private VaultKeeper(Weenie weenie, ObjectGuid guid, Player owner) : base(weenie, guid)
        {
            Owner = owner;
            Name = $"{owner.Name}'s Vault Keeper";

            // no greetings, wares or services of the vendor it looks like
            Biota.PropertiesEmote = null;
            GeneratorProfiles.Clear();
            RemoveProperty(PropertyDataId.AlternateCurrency);

            MerchandiseItemTypes = -1;
            MerchandiseMinValue = 0;
            MerchandiseMaxValue = int.MaxValue;
            DealMagicalItems = true;
            BuyPrice = 0;
            SellPrice = 0;

            Attackable = false;
            Ethereal = true;
            RadarBehavior = ACE.Entity.Enum.RadarBehavior.ShowNever;
            TimeToRot = -1;
        }

        /// <returns>null if it couldn't be placed there</returns>
        public static VaultKeeper Call(Player owner)
        {
            var weenie = DatabaseManager.World.GetCachedWeenie((uint)PropertyManager.GetLong("vault_keeper_weenie").Item);

            if (weenie?.WeenieType != WeenieType.Vendor)
                return null;

            var keeper = new VaultKeeper(weenie, GuidManager.NewDynamicGuid(), owner);

            keeper.Location = owner.Location.InFrontOf(1.5f, true);
            keeper.Location.LandblockId = new LandblockId(keeper.Location.GetCell());

            if (keeper.EnterWorld())
                return keeper;

            // closer, in case there is a wall
            keeper.Location = new Position(owner.Location);

            if (keeper.EnterWorld())
                return keeper;

            keeper.Destroy();
            return null;
        }

        public bool IsUsableBy(Player player) => player == Owner && !IsDestroyed && player.CurrentLandblock != null && IsNear(player);

        private bool IsNear(Player player) => Location.VariationOrNormal == player.Location.VariationOrNormal && Location.DistanceTo(player.Location) <= MaxDistance;

        /// <summary>
        /// Can be called from any thread
        /// </summary>
        public void Dismiss() => EnqueueAction(new ActionEventDelegate(() => Destroy()));

        public override void Heartbeat(double currentUnixTime)
        {
            // always, as it sets the time of the next one. The landblock calls this again and again until that is in the future
            base.Heartbeat(currentUnixTime);

            if (!IsUsableBy(Owner) || DateTime.UtcNow - lastUsed > idleTime)
                Destroy();
        }

        public override void ActOnUse(WorldObject wo)
        {
            if (wo != Owner)
                (wo as Player)?.SendTransientError($"{Name} only serves {Owner.Name}.");
            else if (Owner.IsBusy)
                Owner.SendWeenieError(WeenieError.YoureTooBusy);
            else
                Owner.UseVault(Show);
        }

        /// <summary>
        /// Opens the window, or brings it up to date
        /// </summary>
        public void Show(Vault vault)
        {
            lastUsed = DateTime.UtcNow;

            lock (vault)
            {
                var found = vault.Find(Filter).Where(i => Market.GetByItem(i.Guid.Full) == null);
                var known = shown.Values.ToDictionary(s => s.Item, s => s.Copy);

                shown.Clear();

                foreach (var item in found)
                {
                    // an item in the vault only ever changes by losing a part of its stack
                    var copy = known.TryGetValue(item.Guid.Full, out var old) && old.StackSize == item.StackSize ? old : Vaults.CreateDisplayCopy(item, Guid.Full);

                    shown.Add(copy.Guid, (copy, item.Guid.Full));
                }
            }

            ApproachVendor(Owner);
        }

        /// <returns>The guid of the real item behind one in the window, or null</returns>
        public uint? GetItem(uint copyGuid) => shown.TryGetValue(new ObjectGuid(copyGuid), out var s) ? s.Item : null;

        public override int ItemsForSaleCount => shown.Count;

        public override void forEachItem(Action<WorldObject> action)
        {
            foreach (var (copy, _) in shown.Values)
                action(copy);
        }

        public override bool TryGetItemForSale(ObjectGuid itemGuid, out WorldObject itemForSale)
        {
            var found = shown.TryGetValue(itemGuid, out var s);

            itemForSale = s.Copy;
            return found;
        }
    }
}
