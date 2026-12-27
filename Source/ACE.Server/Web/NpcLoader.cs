using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.World;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. Reads the NPCs from the world database. See Luminarch/WEBSITE.md
    /// </summary>
    public static class NpcLoader
    {
        public static NpcDirectory Load(WorldPlaces world, ItemCatalog items, QuestPoints list)
        {
            using var context = new WorldDbContext();
            context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

            var (creature, vendor) = ((int)WeenieType.Creature, (int)WeenieType.Vendor);
            var types = context.Weenie.Where(w => w.Type == creature || w.Type == vendor).Select(w => new { w.ClassId, w.Type }).ToDictionary(w => w.ClassId, w => w.Type);

            // helpers that only admins see
            var hidden = (ushort)PropertyBool.Visibility;
            var unseen = context.WeeniePropertiesBool.Where(b => b.Type == hidden && b.Value).Select(b => b.ObjectId).ToHashSet();

            var use = (uint)EmoteCategory.Use;
            var talkers = context.WeeniePropertiesEmote.Where(e => e.Category == use).Select(e => e.ObjectId).ToHashSet();

            var template = (ushort)PropertyString.Template;
            var titles = context.WeeniePropertiesString.Where(s => s.Type == template).Select(s => new { s.ObjectId, s.Value }).ToDictionary(s => s.ObjectId, s => s.Value);

            var merchandise = (ushort)PropertyInt.MerchandiseItemTypes;
            var buys = context.WeeniePropertiesInt.Where(i => i.Type == merchandise).Select(i => new { i.ObjectId, i.Value }).ToDictionary(i => i.ObjectId, i => (ItemType)(uint)i.Value);
            var buyPrice = (ushort)PropertyFloat.BuyPrice;
            var pays = context.WeeniePropertiesFloat.Where(f => f.Type == buyPrice).Select(f => new { f.ObjectId, f.Value }).ToDictionary(f => f.ObjectId, f => f.Value);

            var sold = items.Entries.Keys.SelectMany(i => world.GetSellers(i).Select(s => (Seller: s, Item: i))).ToLookup(s => s.Seller, s => s.Item);

            var give = (uint)EmoteCategory.Give;
            var taken = context.WeeniePropertiesEmote.Where(e => e.Category == give && e.WeenieClassId > 0).Select(e => new { e.ObjectId, Item = e.WeenieClassId.Value }).Distinct().AsEnumerable().ToLookup(e => e.ObjectId, e => e.Item);

            // some only look at an item first, and take it then
            var refuse = (uint)EmoteCategory.Refuse;
            var wanted = context.WeeniePropertiesEmote.Where(e => (e.Category == give || e.Category == refuse) && e.WeenieClassId > 0).Select(e => new { e.ObjectId, Item = e.WeenieClassId.Value }).Distinct().AsEnumerable().ToLookup(e => e.ObjectId, e => e.Item);

            var quests = (list?.Quests ?? []).SelectMany(quest => quest.Steps.Where(s => s.Worth > 0).SelectMany(step => (step.Npcs ?? world.GetTalks(step.Id)).Distinct().Select(npc => (npc, Need: new ItemCatalog.Need(quest.Name, step.Name ?? "")))))
                .ToLookup(n => n.npc, n => n.Need);

            string NameOf(uint? item) => item is { } id ? world.Names.GetValueOrDefault(id)?.Trim() : null;

            NpcDirectory.Role GetRole(uint id)
            {
                NpcDirectory.Shop shop = null;

                if (types[id] == vendor)
                {
                    var with = items.Vendors.GetValueOrDefault(id) ?? new(1, null);
                    var sells = sold[id].Select(i => items.Entries[i]).Select(e => new NpcDirectory.Sale(e.Name, ItemCatalog.GetPrice(e, with.Rate))).Distinct().OrderBy(s => s.Item, StringComparer.OrdinalIgnoreCase).ThenBy(s => s.Price).ToList();

                    shop = new(sells, with.Currency, NpcDirectory.GetKinds(buys.GetValueOrDefault(id)), pays.GetValueOrDefault(id, 1));
                }

                var trades = NpcDirectory.Tidy(taken[id].Select(i => new NpcDirectory.Trade(NameOf(i), null)).Concat(world.GetTrades(id).Select(t => new NpcDirectory.Trade(NameOf(t.Takes), NameOf(t.Gives)))));

                return new(titles.GetValueOrDefault(id)?.Trim() ?? "", shop, trades, ItemCatalog.Tidy(quests[id]));
            }

            // what can be fought has a page of its own
            var all = types.Keys.Where(id => !unseen.Contains(id) && !world.Levels.ContainsKey(id) && !string.IsNullOrWhiteSpace(world.Names.GetValueOrDefault(id)) && world.CanReach(id)).Select(id => (Id: id, Name: world.Names[id].Trim(), Role: GetRole(id)))
                .Where(n => n.Role.Shop != null || n.Role.Trades.Count > 0 || n.Role.Quests.Count > 0 || n.Role.Title != "" && talkers.Contains(n.Id)); // without a title it is a sign or a bell

            return new NpcDirectory(all.ToList(), world.GetHomes, world.GetPlace, id => wanted[id]);
        }
    }
}
