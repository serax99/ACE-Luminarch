using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Entity.Actions;
using ACE.Server.Factories;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

using Level = ACE.Server.Managers.WeeklyDungeonList.Level;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: dungeons of the week. The portals, who may enter, who was paid, and Maelis Thorne. See Luminarch/WEEKLY-DUNGEONS.md<para />
    /// Except for OnKilled, IsKept, HasWon, IsEnabled and GetRequirements, all of this is only for the world thread.
    /// </summary>
    public static class WeeklyDungeons
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(WeeklyDungeons));

        private const float PortalRange = 15, StoneDistance = 4.5f;
        private const int Stones = 6;

        /// <summary>
        /// A portal and the stones around it. They go away with their landblock, and come back with it
        /// </summary>
        private class Site
        {
            public Portal Portal;
            public readonly List<WorldObject> Stones = [];
        }

        private static readonly Dictionary<WeeklyDungeonList.Dungeon, Site> sites = [];
        private static readonly List<WeeklyRun> runs = [];

        private static readonly object sync = new();
        private static readonly HashSet<uint> winners = [];
        private static DateTime monday;

        private static DateTime nextTick;

        /// <summary>
        /// null if it couldn't be read. Then there are no portals, and Maelis has nothing to say
        /// </summary>
        public static WeeklyDungeonList List { get; private set; }

        public static bool IsEnabled => List != null && PropertyManager.GetBool("weekly_dungeons").Item;

        /// <summary>
        /// Called once, when the server starts
        /// </summary>
        public static void Initialize(string contentFolder)
        {
            try
            {
                var list = WeeklyDungeonList.Parse(File.ReadAllText(Path.Combine(CustomContent.GetFullPath(contentFolder), WeeklyDungeonList.FileName)));

                StartWeek(DateTime.UtcNow);
                List = list;

                log.LogInformation("Dungeons of the week: {Count} weeks. Now: {Names}", list.Weeks.Count, string.Join(", ", list.GetWeek(DateTime.UtcNow).Dungeons.Select(d => d.Name)));
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Dungeons of the week: the list or this week's winners could not be read, so there are none");
            }
        }

        private static void StartWeek(DateTime now)
        {
            var start = WeeklyDungeonList.GetMonday(now);

            if (start == monday)
                return;

            var paid = WeeklyDungeonDatabase.GetWinners(start);

            winners.Clear();
            winners.UnionWith(paid);
            monday = start;
        }

        /// <summary>
        /// Was this account paid this week?
        /// </summary>
        public static bool HasWon(uint accountId)
        {
            lock (sync)
                return winners.Contains(accountId);
        }

        /// <returns>false if the account was paid this week already</returns>
        private static bool TryWin(Player player, WeeklyRun run)
        {
            DateTime week;

            lock (sync)
            {
                if (!winners.Add(player.Character.AccountId))
                    return false;

                week = monday;
            }

            DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => WeeklyDungeonDatabase.AddWin(player.Character.AccountId, week, player.Guid.Full, run.Dungeon.Name, run.Tier));

            return true;
        }

        public static void Tick()
        {
            if (List == null || DateTime.UtcNow < nextTick)
                return;

            nextTick = DateTime.UtcNow.AddSeconds(1);

            lock (sync)
            {
                if (WeeklyDungeonList.GetMonday(DateTime.UtcNow) != monday)
                {
                    try
                    {
                        StartWeek(DateTime.UtcNow);
                    }
                    catch (Exception ex)
                    {
                        // it is tried again. Until then, last week's winners count
                        log.LogError(ex, "Dungeons of the week: this week's winners could not be read");
                        nextTick = DateTime.UtcNow.AddMinutes(1);
                    }
                }
            }

            TickPortals();

            for (var i = runs.Count - 1; i >= 0; i--)
            {
                try
                {
                    runs[i].Tick(DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "Dungeons of the week: run {Run} in {Dungeon} failed", runs[i].Run.Id, runs[i].Dungeon.Name);
                    VariationRuns.Close(runs[i].Run);
                }

                if (!VariationRuns.IsOpen(runs[i].Run.Variation))
                    runs.RemoveAt(i);
            }
        }

        private static void TickPortals()
        {
            var now = IsEnabled ? List.GetWeek(DateTime.UtcNow).Dungeons : [];

            foreach (var (dungeon, site) in sites.Where(s => !now.Contains(s.Key)).ToList())
            {
                Remove(site);
                sites.Remove(dungeon);
            }

            foreach (var dungeon in now)
            {
                if (sites.TryGetValue(dungeon, out var site) && site.Portal is { IsDestroyed: false, CurrentLandblock: not null })
                    continue;

                if (!LandblockManager.IsLoaded(dungeon.Portal.LandblockId) || !LandblockManager.GetLandblock(dungeon.Portal.LandblockId, false).CreateWorldObjectsCompleted)
                    continue;

                if (site != null)
                    Remove(site);

                sites[dungeon] = Place(dungeon);
            }
        }

        private static void Remove(Site site)
        {
            foreach (var wo in site.Stones.Append(site.Portal).Where(w => w is { IsDestroyed: false }))
                wo.Destroy();
        }

        private static Site Place(WeeklyDungeonList.Dungeon dungeon)
        {
            var site = new Site();

            if (WorldObjectFactory.CreateNewWorldObject(WeeklyDungeonList.PortalClassId + (uint)dungeon.Level) is not Portal portal)
            {
                log.LogError("Dungeons of the week: the portal {Id} is missing", WeeklyDungeonList.PortalClassId + (uint)dungeon.Level);
                return site;
            }

            portal.IsNeverSaved = true;
            portal.WeeklyDungeon = dungeon;
            portal.Name = $"Forgotten Way to {dungeon.Name}";
            portal.Location = OnGround(dungeon.Portal, default);
            portal.UpdatePortalDestination(OnGround(dungeon.Exit, default));   // ACE refuses a portal without one. Ours never leads there
            portal.AppraisalPortalDestination = null;
            portal.TimeToRot = -1;

            if (portal.EnterWorld())
                site.Portal = portal;
            else
                portal.Destroy();

            // the way to the exit leads between two of them
            var open = MathF.Atan2(dungeon.Exit.PositionY - dungeon.Portal.PositionY, dungeon.Exit.PositionX - dungeon.Portal.PositionX);

            for (var i = 0; i < Stones; i++)
            {
                if (WorldObjectFactory.CreateNewWorldObject(WeeklyDungeonList.StoneClassId + (uint)(i % 2)) is not { } stone)
                    continue;

                var angle = open + (i + 0.5f) * MathF.Tau / Stones;

                stone.IsNeverSaved = true;
                stone.Location = OnGround(dungeon.Portal, new Vector3(MathF.Cos(angle), MathF.Sin(angle), 0) * StoneDistance);
                stone.Location.PositionZ -= 0.2f;   // on a slope, no corner may hang in the air
                stone.Location.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, angle + MathF.PI / 2);
                stone.TimeToRot = -1;

                if (stone.EnterWorld())
                    site.Stones.Add(stone);
                else
                    stone.Destroy();
            }

            return site;
        }

        private static Position OnGround(Position place, Vector3 offset)
        {
            var position = new Position(place);

            position.SetPosition(place.Pos + offset);
            position.PositionZ = position.GetTerrainZ();

            return position;
        }

        /// <summary>
        /// What of the original dungeon is in the copy. No doors, as some of them are locked, and nothing that could be taken, opened or fought
        /// </summary>
        public static bool IsKept(WeenieType type, bool isGenerator) => type is WeenieType.Portal or WeenieType.LightSource || type == WeenieType.Generic && !isGenerator;

        /// <returns>false for all other portals</returns>
        public static bool UsePortal(Player player, Portal portal)
        {
            if (portal.WeeklyDungeon is not { } dungeon)
                return false;

            // portals are used while the landblocks tick, maybe at the same time as others
            WorldManager.EnqueueAction(new ActionEventDelegate(() => Use(player, portal, dungeon)));

            return true;
        }

        private static string GetProblem(Player player, Portal portal)
        {
            if (!IsEnabled || portal.IsDestroyed || portal.CurrentLandblock == null)
                return "The smoke drifts apart. This way has closed.";
            if (player.IsOlthoiPlayer)
                return "The smoke doesn't let you through.";
            if (player.IsTrading || player.TradeTransferInProgress)
                return "You can't go in while you trade.";
            if (player.PKTimerActive)
                return "You have been in a battle with a player too recently.";

            return null;
        }

        private static bool IsAway(Player player, Portal portal) => player.Session == null || player.Teleporting || player.IsLoggingOut || player.IsDead || player.IsInDeathProcess || portal.Location == null
            || !player.Location.InSameVariation(portal.Location) || player.Location.DistanceTo(portal.Location) > PortalRange;

        private static IEnumerable<Player> GetFellows(Player player) => player.Fellowship?.GetFellowshipMembers().Values.Where(f => f != player) ?? [];

        private static void Use(Player player, Portal portal, WeeklyDungeonList.Dungeon dungeon)
        {
            if (IsAway(player, portal))
                return;

            if (GetProblem(player, portal) is { } problem)
            {
                Tell(player, problem);
                return;
            }

            var fellows = GetFellows(player).ToList();

            if (runs.Where(r => r.Dungeon == dungeon && VariationRuns.IsOpen(r.Run.Variation)).FirstOrDefault(r => r.Visitors.Contains(player.Guid) || fellows.Any(f => r.Visitors.Contains(f.Guid) && f.Location?.Variation == r.Run.Variation)) is { } run)
            {
                if (GetMissing(player, dungeon.Level, run.Tier) is { } missing)
                    Tell(player, $"Your fellowship is in there, but you can't follow. {missing}");
                else
                    Enter(player, run);

                return;
            }

            if (GetMissing(player, dungeon.Level, 1) is { } needed && (dungeon.Level != Level.High || GetHighestTier(player) == 0))
            {
                Tell(player, needed);
                return;
            }

            if (dungeon.Level != Level.High)
            {
                Start(player, dungeon, 0);
                return;
            }

            // the weakest of those who stand here decides where the choice begins
            var tier = fellows.Where(f => !IsAway(f, portal)).Select(GetHighestTier).Where(t => t > 0).Append(GetHighestTier(player)).Min();

            Offer(player, portal, dungeon, tier);
        }

        /// <summary>
        /// Asks for a tier, and for an easier one after each no
        /// </summary>
        private static void Offer(Player player, Portal portal, WeeklyDungeonList.Dungeon dungeon, int tier)
        {
            while (tier > 0 && GetMissing(player, Level.High, tier) != null)
                tier--;

            if (tier == 0)
            {
                Tell(player, "You step back from the smoke.");
                return;
            }

            var easier = Enumerable.Range(1, tier - 1).Any(t => GetMissing(player, Level.High, t) == null);
            var question = $"The smoke shows you {dungeon.Name} as it is in tier {tier}, where everything is {GetTierName(tier)}.\n\nYes: enter tier {tier}.\nNo: {(easier ? "look for an easier way." : "stay here.")}";

            player.ConfirmationManager.EnqueueSend(new Confirmation_Choice(player.Guid, yes => WorldManager.EnqueueAction(new ActionEventDelegate(() =>
            {
                if (IsAway(player, portal))
                    return;

                if (!yes)
                    Offer(player, portal, dungeon, tier - 1);
                else if (GetProblem(player, portal) is { } problem)
                    Tell(player, problem);
                else
                    Start(player, dungeon, tier);
            }))), question);
        }

        private static string GetTierName(int tier) => DatabaseManager.World.GetCachedWeenie(List.Creatures[tier][0])?.GetProperty(PropertyString.Name)?.Split(' ')[0] ?? $"of tier {tier}";

        /// <summary>
        /// The same as for the dungeon of ours that has this tier
        /// </summary>
        public static (int Enlightenments, int Augments) GetRequirements(int tier)
        {
            var portal = tier > 1 ? DatabaseManager.World.GetCachedWeenie((uint)(4_500_220 + tier)) : null;

            return (portal?.GetProperty(PropertyInt.EnlightenmentRequired) ?? 0, portal?.GetProperty(PropertyInt.CreatureAugmentsRequired) ?? 0);
        }

        /// <returns>What the player lacks, or null</returns>
        private static string GetMissing(Player player, Level level, int tier)
        {
            var lowest = WeeklyDungeonList.GetLowestLevel(level, tier);

            if (player.Level < lowest)
                return $"You need level {lowest} to go in there.";

            if (level != Level.High)
                return null;

            var (enlightenments, augments) = GetRequirements(tier);

            return Portal.HasProgress(player.Enlightenment, player.GetAugments(Augment.Creature), enlightenments, augments) ? null : $"{Portal.DescribeProgress(enlightenments, augments)} You have {player.Enlightenment:N0} and {player.GetAugments(Augment.Creature):N0}.";
        }

        private static int GetHighestTier(Player player) => Enumerable.Range(1, WeeklyDungeonList.Tiers).LastOrDefault(t => GetMissing(player, Level.High, t) == null);

        private static void Start(Player player, WeeklyDungeonList.Dungeon dungeon, int tier)
        {
            if (VariationRuns.Create(dungeon.Entrance, OnGround(dungeon.Exit, default), deathPenalty: true) is not { } copy)
            {
                Tell(player, "The smoke is too thick. Try again in a few minutes.");
                return;
            }

            var run = new WeeklyRun(dungeon, tier, copy);

            copy.Weekly = run;
            runs.Add(run);
            Enter(player, run);
        }

        private static void Enter(Player player, WeeklyRun run)
        {
            if (!VariationRuns.Enter(run.Run, player))
                return;

            run.Visitors.Add(player.Guid);

            if (HasWon(player.Session.AccountId))
                Tell(player, "Your account has been paid for a forgotten place this week. You can help others, but there is nothing in it for you until Monday.");
        }

        /// <summary>
        /// Called for every creature that dies in a copy. It gives nothing by itself
        /// </summary>
        public static void OnKilled(Creature creature)
        {
            if (creature.Location == null || VariationRuns.Get(creature.Location.VariationOrNormal)?.Weekly is not { } run || !run.Killed(creature))
                return;

            var players = run.GetPlayers().Where(p => !p.IsDead && !p.IsInDeathProcess && !p.IsOlthoiPlayer).ToList();
            var paid = 0;

            foreach (var player in players)
            {
                if (!TryWin(player, run))
                {
                    Tell(player, $"{creature.Name} falls. You have been paid this week, so you get nothing more.");
                    continue;
                }

                paid++;
                Pay(player, creature, run);
            }

            creature.WeeklyLootRolls = WeeklyDungeonList.GetLootRolls(paid);
            creature.WeeklyCoreChances = run.Dungeon.Level == Level.High ? paid : 0;

            log.LogInformation("Dungeons of the week: {Boss} fell in {Dungeon}, tier {Tier}, to {Players} ({Paid} paid)", creature.Name, run.Dungeon.Name, run.Tier, string.Join(", ", players.Select(p => p.Name)), paid);
        }

        private static void Pay(Player player, Creature boss, WeeklyRun run)
        {
            var level = run.Dungeon.Level;

            // the trophy first, as it is the part that could go wrong
            GiveTrophy(player, boss, WeeklyDungeonList.GetTrophy(level, run.Tier));

            if (level == Level.High)
            {
                var (experience, luminance, radiance) = WeeklyDungeonList.GetReward(run.Tier);

                player.GrantXP(experience, XpType.Quest, ShareType.None);
                player.GrantLuminance(luminance, XpType.Quest, ShareType.None);
                player.EarnWeeklyRadiance(radiance);
                return;
            }

            var from = Math.Clamp(player.Level ?? 1, 1, WeeklyDungeonList.GetHighestLevel(level));

            player.GrantXP((long)(player.GetXPBetweenLevels(from, from + 1) * 0.2), XpType.Quest, ShareType.None);
        }

        private static void GiveTrophy(Player player, Creature boss, uint weenieClassId)
        {
            if (WorldObjectFactory.CreateNewWorldObject(weenieClassId) is not { } trophy)
            {
                log.LogError("Dungeons of the week: the trophy {Id} of {Player} is missing", weenieClassId, player.Name);
                return;
            }

            if (player.TryCreateInInventoryWithNetworking(trophy))
            {
                Tell(player, $"{boss.Name} leaves something behind: {trophy.Name}. Maelis Thorne in the Marketplace would pay for it.");
                return;
            }

            // no room
            trophy.Location = new Position(player.Location);
            trophy.TimeToRot = -1;

            if (trophy.EnterWorld())
                Tell(player, $"{boss.Name} leaves something behind, but you have no room for it! Your {trophy.Name} lies at your feet. Take it before you leave.");
            else
                log.LogError("Dungeons of the week: {Player} has no room for the trophy {Id}, and it could not be put on the ground", player.Name, weenieClassId);
        }

        /// <summary>
        /// Maelis gives the letter of the week to whoever talks to her
        /// </summary>
        /// <returns>false for everybody else</returns>
        public static bool Talk(Player player, Creature npc)
        {
            if (npc.WeenieClassId != WeeklyDungeonList.MaelisClassId)
                return false;

            if (!IsEnabled)
            {
                Say("Nothing stirs this week. Enjoy it while it lasts.");
                return true;
            }

            var letter = List.GetWeek(DateTime.UtcNow).Letter;
            var won = HasWon(player.Session.AccountId);

            if (player.GetNumInventoryItemsOfWCID(letter) > 0)
            {
                Say(won ? "You have done enough for one week. Rest. I will have another letter on Monday." : "You have my letter. Look for the standing stones, and go through the smoke between them.");
                return true;
            }

            foreach (var old in List.Weeks.Select(w => w.Letter).Where(l => l != letter && player.GetNumInventoryItemsOfWCID(l) > 0).ToList())
                player.TryConsumeFromInventoryWithNetworking(old, player.GetNumInventoryItemsOfWCID(old));

            if (WorldObjectFactory.CreateNewWorldObject(letter) is not { } item || !player.TryCreateForGive(npc, item))
            {
                Say("I have a letter for you, but your hands are full. Make some room and come back.");
                return true;
            }

            Say(won ? "You have already been where I would send you. Keep the letter, for a friend perhaps." : "Three places woke up this week. I wrote down what I know. Read it somewhere quiet, and go to one of them. One is enough.");

            return true;

            void Say(string text) => player.Session.Network.EnqueueSend(new Network.GameEvent.Events.GameEventTell(npc, text, player, ChatMessageType.Tell));
        }

        public static void Tell(Player player, string message) => player.Session?.Network?.EnqueueSend(new GameMessageSystemChat(message, ChatMessageType.Broadcast));
    }
}
