using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Database.Models.World;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Factories;
using ACE.Server.Managers;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. Reads the items from the world database. See Luminarch/WEBSITE.md
    /// </summary>
    public static class ItemLoader
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(ItemLoader));

        // what nobody carries around
        private static readonly int[] others = new[] { WeenieType.Undef, WeenieType.Creature, WeenieType.Vendor, WeenieType.Cow, WeenieType.Pet, WeenieType.CombatPet, WeenieType.Portal, WeenieType.HousePortal, WeenieType.House, WeenieType.SlumLord,
            WeenieType.Storage, WeenieType.Hook, WeenieType.Hooker, WeenieType.Door, WeenieType.Chest, WeenieType.Corpse, WeenieType.LifeStone, WeenieType.Switch, WeenieType.PressurePlate, WeenieType.HotSpot, WeenieType.ProjectileSpell,
            WeenieType.AllegianceBindstone, WeenieType.Admin, WeenieType.Sentinel }.Select(t => (int)t).ToArray();

        public static ItemCatalog Load(WorldPlaces world, Bestiary creatures, QuestPoints list)
        {
            using var context = new WorldDbContext();
            context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

            var stuck = (ushort)PropertyBool.Stuck;
            var types = context.Weenie.Where(w => !others.Contains(w.Type)).Select(w => new { w.ClassId, w.Type }).ToDictionary(w => w.ClassId, w => (WeenieType)w.Type);
            var ids = types.Keys.ToHashSet();
            ids.ExceptWith(context.WeeniePropertiesBool.Where(b => b.Type == stuck && b.Value).Select(b => b.ObjectId));

            var intTypes = new[] { (ushort)PropertyInt.ItemType, (ushort)PropertyInt.Value };
            var ints = context.WeeniePropertiesInt.Where(i => intTypes.Contains(i.Type)).Select(i => new { i.ObjectId, i.Type, i.Value }).AsEnumerable().Where(i => ids.Contains(i.ObjectId)).ToDictionary(i => (i.ObjectId, (PropertyInt)i.Type), i => i.Value);

            var all = ids.Where(id => !string.IsNullOrWhiteSpace(world.Names.GetValueOrDefault(id))).Select(id =>
            {
                var type = (ItemType)ints.GetValueOrDefault((id, PropertyInt.ItemType));

                return new ItemCatalog.Entry(id, world.Names[id].Trim(), GetCategory(types[id], type), ints.GetValueOrDefault((id, PropertyInt.Value)), type == ItemType.PromissoryNote);
            });

            var vendor = (int)WeenieType.Vendor;
            var sellPrice = (ushort)PropertyFloat.SellPrice;
            var currency = (ushort)PropertyDataId.AlternateCurrency;
            var rates = context.WeeniePropertiesFloat.Where(f => f.Type == sellPrice).Select(f => new { f.ObjectId, f.Value }).ToDictionary(f => f.ObjectId, f => f.Value);
            var currencies = context.WeeniePropertiesDID.Where(d => d.Type == currency).Select(d => new { d.ObjectId, d.Value }).ToDictionary(d => d.ObjectId, d => d.Value);
            var shopPrices = (ushort)PropertyString.ShopPrices;
            var prices = context.WeeniePropertiesString.Where(s => s.Type == shopPrices).Select(s => new { s.ObjectId, s.Value }).ToDictionary(s => s.ObjectId, s => WorldObjects.Vendor.ParseShopPrices(s.Value));
            var vendors = context.Weenie.Where(w => w.Type == vendor).Select(w => w.ClassId).AsEnumerable()
                .ToDictionary(id => id, id => new ItemCatalog.Vendor(rates.GetValueOrDefault(id, 1), currencies.TryGetValue(id, out var with) ? world.Names.GetValueOrDefault(with) ?? "another currency" : null, prices.GetValueOrDefault(id)));

            return new ItemCatalog(world, all.ToList(), creatures, vendors, GetNeeds(world, list), Look);
        }

        /// <summary>
        /// More of them than in the market, as there is a lot more here
        /// </summary>
        public static string GetCategory(WeenieType weenie, ItemType type)
        {
            const ItemType crafting = ItemType.CraftCookingBase | ItemType.CraftAlchemyBase | ItemType.CraftAlchemyIntermediate | ItemType.CraftFletchingBase | ItemType.CraftFletchingIntermediate;

            return weenie switch
            {
                WeenieType.Scroll => "Scrolls",
                WeenieType.Key or WeenieType.Lockpick => "Keys",
                WeenieType.PetDevice => "Summoning",
                WeenieType.Food => "Food and potions",
                WeenieType.Healer => "Healing kits",
                WeenieType.CraftTool => "Crafting",
                _ when (type & ItemType.Food) != 0 => "Food and potions",
                _ when (type & crafting) != 0 => "Crafting",
                _ when type == ItemType.PromissoryNote => "Other",
                _ when type == ItemType.Writable => "Books and notes",
                _ when type == ItemType.Gem => "Gems and tokens",
                _ => ItemInfo.GetCategory(type)
            };
        }

        private static ILookup<uint, ItemCatalog.Need> GetNeeds(WorldPlaces world, QuestPoints list)
        {
            return (list?.Quests ?? []).SelectMany(quest => quest.Steps.Where(s => s.Worth > 0).SelectMany(step => world.GetFlagItems(step.Id).Concat(step.Pickup.HasValue ? [step.Pickup.Value] : []).Concat(step.Npcs != null ? step.GetItems() : world.GetHandIns(step.Id)).Distinct()
                .Select(item => (item, Need: new ItemCatalog.Need(quest.Name, step.Name ?? ""))))).ToLookup(n => n.item, n => n.Need);
        }

        /// <summary>
        /// Creates the item only to read it. It never gets into the world, so it needs no number of its own
        /// </summary>
        private static ItemCatalog.Variant Look(uint id)
        {
            try
            {
                var item = WorldObjectFactory.CreateWorldObject(DatabaseManager.World.GetCachedWeenie(id), ObjectGuid.Invalid);

                if (item == null)
                    return null;

                var info = ItemInfo.From(item);

                return new(info.Details, info.Spells, info.Text != "" ? info.Text : item.GetProperty(PropertyString.ShortDesc) ?? "", item.GetProperty(PropertyString.Use) ?? "");
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[WEB] The item {Id} couldn't be read", id);
                return null;
            }
        }
    }
}
