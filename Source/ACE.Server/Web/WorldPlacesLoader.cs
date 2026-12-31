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
        /// <param name="Needs">The level that somebody asks for on the way</param>
        /// <param name="Danger">About the level of the creatures</param>
        /// <param name="UpTo">The highest level that can still get there</param>
        /// <param name="Known">If all of that is known</param>
        public record StepPlace(List<WorldPlaces.Source> Sources, int Needs, int Danger, int UpTo, bool Known = true);

        /// <param name="Steps">For each quest, its steps</param>
        /// <param name="Creatures">Null if they couldn't be read</param>
        /// <param name="Items">The same</param>
        /// <param name="Npcs">The same</param>
        /// <param name="Flags">All flags that the world gives, and a way to get each</param>
        /// <param name="ByPlace">The steps in each dungeon and landblock</param>
        public record Places(Dictionary<string, Dictionary<string, StepPlace>> Steps, WorldPlaces.WorldMap Map, Bestiary Creatures, ItemCatalog Items, NpcDirectory Npcs, IReadOnlyDictionary<string, string> Flags, QuestPlaces ByPlace);

        private static readonly ILogger log = LogManager.GetLogger(typeof(WorldPlacesLoader));

        private const int MostRoomsOfHouses = 50;

        private static readonly object sync = new();
        private static QuestPoints loadedFor;
        private static Task<Places> loading, next;

        private static readonly uint[] stamps = [(uint)EmoteType.UpdateQuest, (uint)EmoteType.StampQuest, (uint)EmoteType.IncrementQuest, (uint)EmoteType.UpdateFellowQuest,
            (uint)EmoteType.StampFellowQuest, (uint)EmoteType.SetQuestCompletions, (uint)EmoteType.SetQuestBitsOn];

        private static readonly uint[] casts = [(uint)EmoteType.CastSpell, (uint)EmoteType.CastSpellInstant];

        private static readonly int[] unmovable = [(int)WeenieType.Portal, (int)WeenieType.HousePortal, (int)WeenieType.Door, (int)WeenieType.Switch, (int)WeenieType.PressurePlate, (int)WeenieType.HotSpot,
            (int)WeenieType.Creature, (int)WeenieType.Vendor, (int)WeenieType.LifeStone, (int)WeenieType.AllegianceBindstone];

        /// <returns>For each step of the quest that has any, where it is. Null if there is no such quest</returns>
        public static async Task<Dictionary<string, List<WorldPlaces.Source>>> Get(string quest)
        {
            var places = await Start();

            return places.Steps.GetValueOrDefault(quest ?? "")?.ToDictionary(s => s.Key, s => s.Value.Sources);
        }

        /// <returns>For each quest and step, the first place to go on the map. Steps without one are left out</returns>
        public static async Task<(WorldPlaces.WorldMap Map, Dictionary<string, Dictionary<string, WorldPlaces.Point>> Steps)> GetMap()
        {
            var places = await Start();

            return (places.Map, GetFirstPoints(places.Steps));
        }

        public static Dictionary<string, Dictionary<string, WorldPlaces.Point>> GetFirstPoints(Dictionary<string, Dictionary<string, StepPlace>> quests)
        {
            return quests.Select(q => (Quest: q.Key, Steps: q.Value.Select(s => (Step: s.Key, Point: s.Value.Sources.SelectMany(p => p.Points ?? []).FirstOrDefault(p => p.HasValue)))
                .Where(s => s.Point.HasValue).ToDictionary(s => s.Step, s => s.Point.Value))).Where(q => q.Steps.Count > 0).ToDictionary(q => q.Quest, q => q.Steps);
        }

        /// <returns>For the steps of all quests, how strong a character should be. Null while that isn't known yet</returns>
        public static Func<string, string, StepPlace> GetLevels()
        {
            var task = Start();

            if (!task.IsCompletedSuccessfully)
                return null;

            return (quest, step) => task.Result.Steps.TryGetValue(quest, out var steps) && steps.TryGetValue(step, out var place) ? place : null;
        }

        /// <summary>
        /// Begins to load, if that hasn't been done for the current list of quests. After a change of the list, the old one is used until the new one is there
        /// </summary>
        public static Task<Places> Start()
        {
            lock (sync)
            {
                var list = QuestBonus.List;

                if (loading == null || loading.IsFaulted)
                {
                    loadedFor = list;
                    loading = Task.Run(() => LoadAll(list));
                }
                else if (loadedFor != list && loading.IsCompleted && next == null)
                {
                    next = Task.Run(() => LoadAll(list));
                    next.ContinueWith(done =>
                    {
                        lock (sync)
                        {
                            (loadedFor, next) = (list, null);

                            if (done.IsCompletedSuccessfully)
                                loading = done;
                        }
                    }, TaskScheduler.Default);
                }

                return loading;
            }
        }

        private static Places LoadAll(QuestPoints list)
        {
            var time = Stopwatch.StartNew();

            try
            {
                var world = Load();
                var steps = GetSteps(list, world);
                var creatures = LoadCreatures(world, steps);
                var items = LoadItems(world, creatures, list);
                var places = new Places(steps, world.GetMap(), creatures, items, items == null ? null : LoadNpcs(world, items, list), world.GetFlags(), QuestPlaces.From(list, world));

                log.LogInformation("[WEB] Found the places of {Steps:N0} quest steps in {Seconds:N1} seconds", places.Steps.Values.Sum(q => q.Count), time.Elapsed.TotalSeconds);

                return places;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[WEB] The places of the quest steps couldn't be found");
                throw;
            }
        }

        /// <summary>
        /// The journal and the map work without them
        /// </summary>
        private static Bestiary LoadCreatures(WorldPlaces world, Dictionary<string, Dictionary<string, StepPlace>> steps)
        {
            try
            {
                var quests = steps.SelectMany(q => q.Value.Values.SelectMany(s => s.Sources).Where(s => s.How is "kill" or "drop").Select(s => (s.Who, Quest: q.Key))).Distinct().ToLookup(q => q.Who, q => q.Quest, StringComparer.OrdinalIgnoreCase);
                var creatures = BestiaryLoader.Load(world, quests);

                log.LogInformation("[WEB] Found {Count:N0} kinds of creatures", creatures.Rows.Count);

                return creatures;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[WEB] The creatures couldn't be read");
                return null;
            }
        }

        private static ItemCatalog LoadItems(WorldPlaces world, Bestiary creatures, QuestPoints list)
        {
            try
            {
                var items = ItemLoader.Load(world, creatures, list);

                log.LogInformation("[WEB] Found {Count:N0} kinds of items", items.Rows.Count);

                return items;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[WEB] The items couldn't be read");
                return null;
            }
        }

        private static NpcDirectory LoadNpcs(WorldPlaces world, ItemCatalog items, QuestPoints list)
        {
            try
            {
                var npcs = NpcLoader.Load(world, items, list);

                log.LogInformation("[WEB] Found {Count:N0} NPCs", npcs.Rows.Count);

                return npcs;
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[WEB] The NPCs couldn't be read");
                return null;
            }
        }

        public static Dictionary<string, Dictionary<string, StepPlace>> GetSteps(QuestPoints list, WorldPlaces world)
        {
            var result = new Dictionary<string, Dictionary<string, StepPlace>>();

            foreach (var quest in list?.Quests ?? [])
                foreach (var step in quest.Steps)
                    world.Quests.TryAdd(step.Id, quest.Name);

            foreach (var quest in list?.Quests ?? [])
            {
                // where to get these is said at their own steps
                var pickups = quest.Steps.SelectMany(s => world.GetFlagItems(s.Id).Concat(s.Pickup.HasValue ? [s.Pickup.Value] : [])).ToHashSet();
                var steps = new Dictionary<string, StepPlace>();

                foreach (var step in quest.Steps)
                {
                    var sources = step.Npcs != null ? world.GetNpcs(step.Npcs) : step.Pickup.HasValue ? world.GetItem([step.Pickup.Value]) : world.GetFlag(step.Id);

                    // what somebody gives and takes back needs no explanation
                    var wanted = (step.Npcs != null ? step.GetItems() : world.GetHandIns(step.Id)).ToList();
                    var all = world.GetItem(wanted.Where(i => !pickups.Contains(i)));
                    var items = all.Where(s => s.How != "given" || !sources.Any(t => t.Who == s.Who)).ToList();

                    // a hand-in takes both
                    var level = WorldPlaces.Easiest(sources);

                    if (wanted.Count > 0 && !wanted.Any(pickups.Contains))
                        level = level.And(WorldPlaces.Easiest(all));

                    if (sources.Count + items.Count > 0)
                        steps[step.Id] = new([.. sources, .. items], level.Needs, level.Danger, level.UpTo, level.Known);
                }

                result[quest.Name] = steps;
            }

            return result;
        }

        public static bool IsDungeon(ushort block)
        {
            // Landblock.IsDungeon misses those with some land above, which nobody can walk to, and those in the northwest corner
            return GetInfo(block) is { NumCells: > 0, Buildings.Count: 0 };
        }

        private static LandblockInfo GetInfo(ushort block) => DatManager.CellDat.ReadFromDat<LandblockInfo>((uint)block << 16 | 0xFFFE);

        /// <summary>
        /// The level and the flags a character needs until an NPC gets to each set of emotes, and the items that it begins with, or null for no item. NPCs ask one question after another, and each answer is a set of its own
        /// </summary>
        private static (Func<uint, int> Needs, Func<uint, IReadOnlyCollection<string>> After, Func<uint, HashSet<uint?>> HandIns) GetEmoteWays(WorldDbContext context)
        {
            var answers = new[] { EmoteCategory.QuestSuccess, EmoteCategory.QuestFailure, EmoteCategory.TestSuccess, EmoteCategory.TestFailure, EmoteCategory.EventSuccess, EmoteCategory.EventFailure, EmoteCategory.TestNoQuality,
                EmoteCategory.QuestNoFellow, EmoteCategory.TestNoFellow, EmoteCategory.GotoSet, EmoteCategory.NumFellowsSuccess, EmoteCategory.NumFellowsFailure, EmoteCategory.NumCharacterTitlesSuccess, EmoteCategory.NumCharacterTitlesFailure }
                .Select(c => (uint)c).ToArray();

            var sets = context.WeeniePropertiesEmote.Where(e => answers.Contains(e.Category) && e.Quest != null).Select(e => new { e.Id, e.ObjectId, e.Category, e.Quest }).ToDictionary(e => e.Id);
            var owners = sets.Values.Select(e => e.ObjectId).ToHashSet();

            // these have a flag or an event as the message, but they don't ask for it
            var setters = new[] { EmoteType.StampQuest, EmoteType.EraseQuest, EmoteType.DecrementQuest, EmoteType.IncrementQuest, EmoteType.SetQuestCompletions, EmoteType.StartEvent, EmoteType.StopEvent }.Select(t => (uint)t).ToArray();

            // what may lead to an answer has its name as the message
            var questions = context.WeeniePropertiesEmoteAction.Where(a => a.Message != null && a.Message != "" && !setters.Contains(a.Type)).Select(a => new { a.EmoteId, a.Type, a.Message, a.Stat, a.Min, a.Emote.ObjectId }).AsEnumerable()
                .Where(a => owners.Contains(a.ObjectId)).ToLookup(a => (a.ObjectId, a.Message.ToLowerInvariant()));

            var ways = sets.Values.ToDictionary(set => set.Id, set => questions[(set.ObjectId, set.Quest.ToLowerInvariant())].Where(q => q.EmoteId != set.Id)
                .Select(q => (From: q.EmoteId, Needs: q.Type == (uint)EmoteType.InqIntStat && q.Stat == (int)PropertyInt.Level && set.Category == (uint)EmoteCategory.TestSuccess ? q.Min ?? 0
                    : q.Type is (uint)EmoteType.InqSkillStat or (uint)EmoteType.InqRawSkillStat && set.Category == (uint)EmoteCategory.TestSuccess ? WorldPlaces.GetLevelForSkill(q.Min ?? 0) : 0,
                    Flag: q.Type == (uint)EmoteType.InqQuest && set.Category == (uint)EmoteCategory.QuestSuccess ? QuestManager.GetQuestName(q.Message) : null)).ToList());

            // the easiest way to each answer. It only gets easier, until nothing changes any more
            var levels = ways.ToDictionary(w => w.Key, w => w.Value.Count == 0 ? 0 : int.MaxValue);

            for (var changed = true; changed;)
            {
                changed = false;

                foreach (var (id, from) in ways)
                {
                    if (from.Count == 0)
                        continue;

                    var level = from.Min(w => Math.Max(w.Needs, levels.GetValueOrDefault(w.From)));

                    if (level < levels[id])
                    {
                        levels[id] = level;
                        changed = true;
                    }
                }
            }

            // the flags that every way to an answer asks for. Null while nothing leads there yet. They only get fewer
            var flags = ways.ToDictionary(w => w.Key, w => w.Value.Count == 0 ? new HashSet<string>(StringComparer.OrdinalIgnoreCase) : null);

            for (var changed = true; changed;)
            {
                changed = false;

                foreach (var (id, from) in ways)
                {
                    HashSet<string> common = null;

                    foreach (var way in from)
                    {
                        var before = flags.TryGetValue(way.From, out var known) ? known : [];

                        if (before == null)
                            continue;

                        var here = new HashSet<string>(before, StringComparer.OrdinalIgnoreCase);

                        if (way.Flag != null)
                            here.Add(way.Flag);

                        if (common == null)
                            common = here;
                        else
                            common.IntersectWith(here);
                    }

                    if (common != null && (flags[id] == null || common.Count < flags[id].Count))
                    {
                        flags[id] = common;
                        changed = true;
                    }
                }
            }

            var give = new[] { (uint)EmoteCategory.Give, (uint)EmoteCategory.Refuse };
            var gives = context.WeeniePropertiesEmote.Where(e => give.Contains(e.Category) && e.WeenieClassId != null).Select(e => new { e.Id, e.WeenieClassId }).ToDictionary(e => e.Id, e => e.WeenieClassId);

            HashSet<uint?> GetHandIns(uint id)
            {
                var (items, seen, next) = (new HashSet<uint?>(), new HashSet<uint> { id }, new Stack<uint>([id]));

                while (next.TryPop(out var at))
                {
                    if (!ways.TryGetValue(at, out var from))
                        items.Add(gives.GetValueOrDefault(at));
                    else
                        foreach (var way in from.Where(w => seen.Add(w.From)))
                            next.Push(way.From);
                }

                return items;
            }

            return (id => levels.GetValueOrDefault(id) is var level and not int.MaxValue ? level : 0, id => flags.GetValueOrDefault(id) ?? [], GetHandIns);
        }

        private static WorldPlaces.Spot ToSpot(uint cell, float x, float y) => new((ushort)(cell >> 16), x, y, (cell & 0xFFFF) >= 0x100);

        public static WorldPlaces Load()
        {
            var dungeons = new Dictionary<ushort, bool>();
            var islands = WorldIslands.Load();

            using var context = new WorldDbContext();
            context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

            // the copies of the Training Academy have something indoors, but no rooms in older files of the game
            var furnished = context.LandblockInstance.Where(i => (i.ObjCellId & 0xFFFF) >= 0x100).Select(i => i.ObjCellId >> 16).Distinct().AsEnumerable().Select(b => (ushort)b).ToHashSet();

            var world = new WorldPlaces
            {
                IsDungeon = block =>
                {
                    if (!dungeons.TryGetValue(block, out var isDungeon))
                        dungeons[block] = isDungeon = IsDungeon(block) || furnished.Contains(block) && GetInfo(block).NumCells == 0;

                    return isDungeon;
                },
                HasCave = block => GetInfo(block).NumCells > MostRoomsOfHouses,
                IslandOf = islands.GetValueOrDefault
            };

            foreach (var start in DatManager.PortalDat.CharGen.StarterAreas.SelectMany(a => a.Locations).Select(l => (ushort)(l.ObjCellID >> 16)).Where(world.IsDungeon))
                world.Starts.Add(start);

            var chest = (int)WeenieType.Chest;
            var portal = (int)WeenieType.Portal;

            world.Chests.UnionWith(context.Weenie.Where(w => w.Type == chest).Select(w => w.ClassId));

            // wheelbarrows, bookshelves and corpses that something appears in. Without a generator, it is a pack for players
            var container = (int)WeenieType.Container;
            world.Chests.UnionWith(context.Weenie.Where(w => w.Type == container && w.WeeniePropertiesGenerator.Any()).Select(w => w.ClassId));
            world.Fixed.UnionWith(context.Weenie.Where(w => unmovable.Contains(w.Type)).Select(w => w.ClassId));
            var portals = context.Weenie.Where(w => w.Type == portal).Select(w => w.ClassId).ToHashSet();

            var lifestone = (int)WeenieType.LifeStone;
            world.Lifestones.UnionWith(context.Weenie.Where(w => w.Type == lifestone).Select(w => w.ClassId));

            var strings = new[] { (ushort)PropertyString.Name, (ushort)PropertyString.Quest, (ushort)PropertyString.KillQuest, (ushort)PropertyString.KillQuest2, (ushort)PropertyString.KillQuest3, (ushort)PropertyString.QuestRestriction };

            foreach (var s in context.WeeniePropertiesString.Where(s => strings.Contains(s.Type)).Select(s => new { s.ObjectId, s.Type, s.Value }))
            {
                if (string.IsNullOrEmpty(s.Value))
                    continue;

                switch ((PropertyString)s.Type)
                {
                    case PropertyString.Name: world.Names[s.ObjectId] = s.Value; break;
                    case PropertyString.Quest: world.AddFlagItem(QuestManager.GetQuestName(s.Value), s.ObjectId); break;
                    case PropertyString.QuestRestriction:
                        if (portals.Contains(s.ObjectId))
                            world.PortalFlags[s.ObjectId] = QuestManager.GetQuestName(s.Value);
                        break;
                    default: world.AddFlag(QuestManager.GetQuestName(s.Value), s.ObjectId, true); break;
                }
            }

            var ints = new[] { (ushort)PropertyInt.Level, (ushort)PropertyInt.MinLevel, (ushort)PropertyInt.MaxLevel };
            var hasMaxLevel = PropertyManager.GetBool("use_portal_max_level_requirement").Item;
            var attackable = (ushort)PropertyBool.Attackable;
            var peaceful = context.WeeniePropertiesBool.Where(b => b.Type == attackable && !b.Value).Select(b => b.ObjectId).ToHashSet();
            var creature = (int)WeenieType.Creature;
            var creatures = context.Weenie.Where(w => w.Type == creature).Select(w => w.ClassId).ToHashSet();

            foreach (var i in context.WeeniePropertiesInt.Where(i => ints.Contains(i.Type)).Select(i => new { i.ObjectId, i.Type, i.Value }))
            {
                if (i.Type == (ushort)PropertyInt.MinLevel)
                {
                    if (portals.Contains(i.ObjectId))
                        world.PortalLevels[i.ObjectId] = i.Value;
                }
                else if (i.Type == (ushort)PropertyInt.MaxLevel)
                {
                    if (hasMaxLevel && i.Value > 0 && portals.Contains(i.ObjectId))
                        world.PortalMaxLevels[i.ObjectId] = LevelCap.GetHighestAllowed(i.Value);
                }
                else if (creatures.Contains(i.ObjectId) && !peaceful.Contains(i.ObjectId))
                    world.Levels[i.ObjectId] = i.Value;
            }

            // the quests of our bosses are given by SlayerStones, not by their own data
            var bosses = context.WeeniePropertiesBool.Where(b => b.Type == (ushort)PropertyBool.GivesEssences && b.Value).Select(b => b.ObjectId).ToHashSet();
            var kinds = context.WeeniePropertiesInt.Where(i => bosses.Contains(i.ObjectId) && i.Type == (ushort)PropertyInt.CreatureType).ToDictionary(i => i.ObjectId, i => (CreatureType)i.Value);

            foreach (var tier in context.WeeniePropertiesInt.Where(i => bosses.Contains(i.ObjectId) && i.Type == (ushort)PropertyInt.CreatureTier))
            {
                if (kinds.TryGetValue(tier.ObjectId, out var kind) && SlayerStones.Kinds.Contains(kind) && tier.Value is >= 1 and <= SlayerStones.HighestTier)
                    world.AddFlag(SlayerStones.GetBossQuest(tier.Value, kind), tier.ObjectId, true);
            }

            foreach (var i in context.LandblockInstance.Select(i => new { i.WeenieClassId, i.ObjCellId, i.OriginX, i.OriginY }))
                world.AddSpot(i.WeenieClassId, ToSpot(i.ObjCellId, i.OriginX, i.OriginY));

            foreach (var e in context.Encounter.Select(e => new { e.WeenieClassId, e.Landblock, e.CellX, e.CellY }))
                world.AddSpot(e.WeenieClassId, new((ushort)e.Landblock, e.CellX * 24 + 12, e.CellY * 24 + 12));

            var generated = context.WeeniePropertiesGenerator.Select(g => new { g.ObjectId, g.WeenieClassId }).ToList();
            var generators = generated.Select(g => g.ObjectId).ToHashSet();

            foreach (var g in generated)
            {
                // creatures drop what they generate when they die, unless it generates something itself
                if (creatures.Contains(g.ObjectId) && !creatures.Contains(g.WeenieClassId) && !generators.Contains(g.WeenieClassId))
                    world.AddCarrier(g.ObjectId, g.WeenieClassId);
                else
                    world.AddGenerator(g.ObjectId, g.WeenieClassId);
            }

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

            var (needs, after, handIns) = GetEmoteWays(context);

            foreach (var a in context.WeeniePropertiesEmoteAction.Where(a => types.Contains(a.Type)).Select(a => new { a.Type, a.Message, a.WeenieClassId, a.ObjCellId, a.SpellId, a.EmoteId, a.Emote.ObjectId, a.Emote.Category }))
            {
                if (a.Type == give)
                {
                    // many only give back what they don't want
                    if (a.WeenieClassId > 0 && handIns(a.EmoteId).Contains(a.WeenieClassId))
                        continue;

                    if (a.WeenieClassId > 0 && a.Category == (uint)EmoteCategory.Death)
                        world.AddCarrier(a.ObjectId, a.WeenieClassId.Value);
                    else if (a.WeenieClassId > 0)
                    {
                        world.AddGiver(a.ObjectId, a.WeenieClassId.Value);

                        foreach (var item in handIns(a.EmoteId))
                            world.AddTrade(a.ObjectId, item, a.WeenieClassId.Value);
                    }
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
                {
                    var flag = QuestManager.GetQuestName(a.Message);

                    world.AddFlag(flag, a.ObjectId, a.Category == (uint)EmoteCategory.Death, needs(a.EmoteId), after(a.EmoteId));

                    foreach (var item in handIns(a.EmoteId))
                        world.AddHandIn(flag, item.HasValue && world.Names.GetValueOrDefault(item.Value)?.StartsWith("Trade Note") == true ? null : item); // everybody can buy those
                }
            }

            foreach (var r in context.CookBook.Select(c => new { c.SourceWCID, c.TargetWCID, c.Recipe.SuccessWCID, c.Recipe.Difficulty, c.Recipe.Skill }))
                if (r.SuccessWCID != 0)
                    world.AddRecipe(r.SourceWCID, r.TargetWCID, r.SuccessWCID, r.Skill == 0 ? 0 : WorldPlaces.GetLevelForSkill((int)r.Difficulty));

            var destination = (ushort)PositionType.Destination;
            var destinations = context.WeeniePropertiesPosition.Where(p => p.PositionType == destination).Select(p => new { p.ObjectId, p.ObjCellId, p.OriginX, p.OriginY }).ToList();

            // such as the destroyed portals: they can't be used, and players walk through them
            var useable = (ushort)PropertyInt.ItemUseable;
            var physics = (ushort)PropertyInt.PhysicsState;
            var closed = context.WeeniePropertiesInt.Where(i => i.Type == useable && i.Value == (int)Usable.No).Select(i => i.ObjectId).ToHashSet();
            closed.IntersectWith(context.WeeniePropertiesInt.Where(i => i.Type == physics && (i.Value & (int)PhysicsState.IgnoreCollisions) != 0).Select(i => i.ObjectId));

            foreach (var p in destinations.Where(p => portals.Contains(p.ObjectId) && !closed.Contains(p.ObjectId)))
            {
                world.AddWay(p.ObjectId, (ushort)(p.ObjCellId >> 16), true);
                world.PortalTargets[p.ObjectId] = ToSpot(p.ObjCellId, p.OriginX, p.OriginY);
            }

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
                {
                    world.AddWay(d.ObjectId, (ushort)(p.ObjCellId >> 16), false);
                    world.AddGenerator(d.ObjectId, d.Value);
                }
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
