using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database.Models.World;
using ACE.DatLoader;
using ACE.DatLoader.FileTypes;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. Where the steps of all quests are, from the world database. See Luminarch/WEBSITE.md<para />
    /// It takes some seconds, so it is done once, in the background. New content shows after a restart.
    /// </summary>
    public static class WorldPlacesLoader
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(WorldPlacesLoader));

        private static readonly object sync = new();
        private static QuestPoints loadedFor;
        private static Task<Dictionary<string, Dictionary<string, List<WorldPlaces.Source>>>> loading;

        private static readonly uint[] stamps = [(uint)EmoteType.UpdateQuest, (uint)EmoteType.StampQuest, (uint)EmoteType.IncrementQuest, (uint)EmoteType.UpdateFellowQuest,
            (uint)EmoteType.StampFellowQuest, (uint)EmoteType.SetQuestCompletions, (uint)EmoteType.SetQuestBitsOn];

        private static readonly uint[] casts = [(uint)EmoteType.CastSpell, (uint)EmoteType.CastSpellInstant];

        private static readonly int[] unmovable = [(int)WeenieType.Portal, (int)WeenieType.HousePortal, (int)WeenieType.Door, (int)WeenieType.Switch, (int)WeenieType.PressurePlate, (int)WeenieType.HotSpot,
            (int)WeenieType.Creature, (int)WeenieType.Vendor, (int)WeenieType.LifeStone, (int)WeenieType.AllegianceBindstone];

        /// <returns>For each step of the quest that has any, where it is. Null if there is no such quest</returns>
        public static async Task<Dictionary<string, List<WorldPlaces.Source>>> Get(string quest)
        {
            var places = await Start();

            return places.GetValueOrDefault(quest ?? "");
        }

        /// <summary>
        /// Begins to load, if that hasn't been done for the current list of quests
        /// </summary>
        public static Task<Dictionary<string, Dictionary<string, List<WorldPlaces.Source>>>> Start()
        {
            lock (sync)
            {
                var list = QuestBonus.List;

                if (loading == null || loading.IsFaulted || loadedFor != list)
                {
                    loadedFor = list;
                    loading = Task.Run(() => LoadAll(list));
                }

                return loading;
            }
        }

        private static Dictionary<string, Dictionary<string, List<WorldPlaces.Source>>> LoadAll(QuestPoints list)
        {
            var time = Stopwatch.StartNew();

            try
            {
                var places = GetSteps(list, Load());

                log.LogInformation("[WEB] Found the places of {Steps:N0} quest steps in {Seconds:N1} seconds", places.Values.Sum(q => q.Count), time.Elapsed.TotalSeconds);

                return places;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[WEB] The places of the quest steps couldn't be found");
                throw;
            }
        }

        public static Dictionary<string, Dictionary<string, List<WorldPlaces.Source>>> GetSteps(QuestPoints list, WorldPlaces world)
        {
            var result = new Dictionary<string, Dictionary<string, List<WorldPlaces.Source>>>();

            foreach (var quest in list?.Quests ?? [])
            {
                // where to get these is said at their own steps
                var pickups = quest.Steps.SelectMany(s => world.GetFlagItems(s.Id).Concat(s.Pickup.HasValue ? [s.Pickup.Value] : [])).ToHashSet();
                var steps = new Dictionary<string, List<WorldPlaces.Source>>();

                foreach (var step in quest.Steps)
                {
                    var sources = step.Npcs != null ? world.GetNpcs(step.Npcs) : step.Pickup.HasValue ? world.GetItem([step.Pickup.Value]) : world.GetFlag(step.Id);

                    // what somebody gives and takes back needs no explanation
                    sources.AddRange(world.GetItem(step.GetItems().Where(i => !pickups.Contains(i))).Where(s => s.How != "given" || !sources.Any(t => t.Who == s.Who)).ToList());

                    if (sources.Count > 0)
                        steps[step.Id] = sources;
                }

                result[quest.Name] = steps;
            }

            return result;
        }

        public static bool IsDungeon(ushort block)
        {
            // as in Landblock.IsDungeon
            if (block >> 8 < 0x08 && (block & 0xFF) > 0xF8)
                return false;

            var id = (uint)block << 16;

            if (DatManager.CellDat.ReadFromDat<CellLandblock>(id | 0xFFFF).Height.Any(h => h != 0))
                return false;

            return DatManager.CellDat.ReadFromDat<LandblockInfo>(id | 0xFFFE) is { NumCells: > 0, Buildings.Count: 0 };
        }

        public static WorldPlaces Load()
        {
            var dungeons = new Dictionary<ushort, bool>();

            var world = new WorldPlaces
            {
                IsDungeon = block =>
                {
                    if (!dungeons.TryGetValue(block, out var isDungeon))
                        dungeons[block] = isDungeon = IsDungeon(block);

                    return isDungeon;
                }
            };

            using var context = new WorldDbContext();
            context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

            var chest = (int)WeenieType.Chest;
            var portal = (int)WeenieType.Portal;

            world.Chests.UnionWith(context.Weenie.Where(w => w.Type == chest).Select(w => w.ClassId));
            world.Fixed.UnionWith(context.Weenie.Where(w => unmovable.Contains(w.Type)).Select(w => w.ClassId));
            var portals = context.Weenie.Where(w => w.Type == portal).Select(w => w.ClassId).ToHashSet();

            var strings = new[] { (ushort)PropertyString.Name, (ushort)PropertyString.Quest, (ushort)PropertyString.KillQuest, (ushort)PropertyString.KillQuest2, (ushort)PropertyString.KillQuest3 };

            foreach (var s in context.WeeniePropertiesString.Where(s => strings.Contains(s.Type)).Select(s => new { s.ObjectId, s.Type, s.Value }))
            {
                if (string.IsNullOrEmpty(s.Value))
                    continue;

                switch ((PropertyString)s.Type)
                {
                    case PropertyString.Name: world.Names[s.ObjectId] = s.Value; break;
                    case PropertyString.Quest: world.AddFlagItem(QuestManager.GetQuestName(s.Value), s.ObjectId); break;
                    default: world.AddFlag(QuestManager.GetQuestName(s.Value), s.ObjectId, true); break;
                }
            }

            foreach (var i in context.LandblockInstance.Select(i => new { i.WeenieClassId, i.ObjCellId, i.OriginX, i.OriginY }))
                world.AddSpot(i.WeenieClassId, new((ushort)(i.ObjCellId >> 16), i.OriginX, i.OriginY));

            foreach (var e in context.Encounter.Select(e => new { e.WeenieClassId, e.Landblock, e.CellX, e.CellY }))
                world.AddSpot(e.WeenieClassId, new((ushort)e.Landblock, e.CellX * 24 + 12, e.CellY * 24 + 12));

            foreach (var g in context.WeeniePropertiesGenerator.Select(g => new { g.ObjectId, g.WeenieClassId }))
                world.AddGenerator(g.ObjectId, g.WeenieClassId);

            foreach (var c in context.WeeniePropertiesCreateList.Select(c => new { c.ObjectId, c.WeenieClassId, c.DestinationType }))
            {
                var to = (DestinationType)c.DestinationType;

                if (to.HasFlag(DestinationType.Shop))
                    world.AddSeller(c.ObjectId, c.WeenieClassId);
                else if (to.HasFlag(DestinationType.Treasure) || to.HasFlag(DestinationType.Contain) || to.HasFlag(DestinationType.Wield))
                    world.AddCarrier(c.ObjectId, c.WeenieClassId);
            }

            var give = (uint)EmoteType.Give;
            var types = stamps.Concat(casts).Append((uint)EmoteType.TeleportTarget).Append(give).ToArray();

            var sendings = context.Spell.Where(s => s.PositionObjCellId > 0xFFFF).Select(s => new { s.Id, s.PositionObjCellId }).ToDictionary(s => s.Id, s => (ushort)(s.PositionObjCellId.Value >> 16));

            foreach (var a in context.WeeniePropertiesEmoteAction.Where(a => types.Contains(a.Type)).Select(a => new { a.Type, a.Message, a.WeenieClassId, a.ObjCellId, a.SpellId, a.Emote.ObjectId, a.Emote.Category }))
            {
                if (a.Type == give)
                {
                    if (a.WeenieClassId > 0 && a.Category == (uint)EmoteCategory.Death)
                        world.AddCarrier(a.ObjectId, a.WeenieClassId.Value);
                    else if (a.WeenieClassId > 0)
                        world.AddGiver(a.ObjectId, a.WeenieClassId.Value);
                }
                else if (casts.Contains(a.Type))
                {
                    if (sendings.TryGetValue((uint)(a.SpellId ?? 0), out var to))
                        world.AddWay(a.ObjectId, to, false);
                }
                else if (a.Type == (uint)EmoteType.TeleportTarget)
                {
                    if (a.ObjCellId > 0xFFFF)
                        world.AddWay(a.ObjectId, (ushort)(a.ObjCellId.Value >> 16), false);
                }
                else if (!string.IsNullOrEmpty(a.Message))
                    world.AddFlag(QuestManager.GetQuestName(a.Message), a.ObjectId, a.Category == (uint)EmoteCategory.Death);
            }

            foreach (var r in context.CookBook.Select(c => new { c.SourceWCID, c.TargetWCID, c.Recipe.SuccessWCID }))
                if (r.SuccessWCID != 0)
                    world.AddRecipe(r.SourceWCID, r.TargetWCID, r.SuccessWCID);

            var destination = (ushort)PositionType.Destination;
            var destinations = context.WeeniePropertiesPosition.Where(p => p.PositionType == destination).Select(p => new { p.ObjectId, p.ObjCellId, p.OriginX, p.OriginY }).ToList();

            foreach (var p in destinations.Where(p => portals.Contains(p.ObjectId)))
                world.AddWay(p.ObjectId, (ushort)(p.ObjCellId >> 16), true);

            var targets = destinations.GroupBy(p => p.ObjectId).ToDictionary(g => g.Key, g => g.First());

            // gems, switches and traps with such a spell, and what opens a portal
            var links = new[] { (ushort)PropertyDataId.LinkedPortalOne, (ushort)PropertyDataId.LinkedPortalTwo, (ushort)PropertyDataId.UseCreateItem };
            var spell = (ushort)PropertyDataId.Spell;

            foreach (var d in context.WeeniePropertiesDID.Where(d => d.Type == spell || links.Contains(d.Type)).Select(d => new { d.ObjectId, d.Type, d.Value }))
            {
                if (d.Type == spell)
                {
                    if (sendings.TryGetValue(d.Value, out var to))
                        world.AddWay(d.ObjectId, to, false);
                }
                else if (portals.Contains(d.Value) && targets.TryGetValue(d.Value, out var p))
                    world.AddWay(d.ObjectId, (ushort)(p.ObjCellId >> 16), false);
                else if (d.Type == (ushort)PropertyDataId.UseCreateItem)
                    world.AddGiver(d.ObjectId, d.Value);
            }

            foreach (var town in context.PointsOfInterest.Select(p => new { p.Name, p.WeenieClassId }))
                if (targets.TryGetValue(town.WeenieClassId, out var p) && !IsDungeon((ushort)(p.ObjCellId >> 16)))
                    world.AddTown(town.Name, new((ushort)(p.ObjCellId >> 16), p.OriginX, p.OriginY));

            return world;
        }
    }
}
