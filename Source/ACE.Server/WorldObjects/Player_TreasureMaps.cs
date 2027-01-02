using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Numerics;

using Microsoft.Extensions.Logging;

using ACE.Common;
using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Entity.Actions;
using ACE.Server.Factories;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.Physics.Animation;

namespace ACE.Server.WorldObjects
{
    // Luminarch: treasure maps. See Luminarch/TREASURE-MAPS.md
    partial class Player
    {
        private const float DigRange = 10, FellowRange = 60, GuardDistance = 6;

        private const int GuardSeconds = 600, ChestSeconds = 900;

        /// <summary>
        /// By the guid of the map
        /// </summary>
        private static readonly ConcurrentDictionary<ObjectGuid, TreasureHunt> treasureHunts = new();

        public void TellAboutTreasure(string text) => Session?.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));

        /// <summary>
        /// Shows the way to the treasure, or digs if the player is there
        /// </summary>
        public void UseTreasureMap(WorldObject map)
        {
            if (map.TreasureMapCreature is not { } || map.GetPosition(PositionType.Destination) is not { } site)
            {
                TellAboutTreasure("This map is blank.");
                return;
            }

            if (Location.Indoors || Location.VariationOrNormal != Position.NormalWorld)
            {
                TellAboutTreasure($"The treasure is at {site.GetMapCoordStr()}. Go outside to find your way with the map.");
                return;
            }

            var (distance, direction) = GetWayTo(Location, site);

            if (distance > DigRange)
            {
                var far = distance < 1000 ? $"{distance:N0} meters" : $"{distance / 1000:0.0} kilometers";

                TellAboutTreasure($"The treasure is {far} to the {direction}, at {site.GetMapCoordStr()}.{(distance < 100 ? $" Dig within {DigRange:0} meters of it." : "")}");
                return;
            }

            if (FindProblemWithDigging() is { } problem)
            {
                TellAboutTreasure(problem);
                return;
            }

            var hunt = GetHunt(map, site);

            if (hunt is { Living: > 0 })
            {
                TellAboutTreasure($"{hunt.Living} of the guards {(hunt.Living == 1 ? "is" : "are")} still alive. Defeat them all first.");
                return;
            }

            TellAboutTreasure(hunt is { IsWon: true } ? "You dig up the treasure..." : "You start to dig...");

            Dig(() =>
            {
                // the map can be gone by now, and the player elsewhere
                if (FindObject(map.Guid.Full, SearchLocations.MyInventory) != map || GetWayTo(Location, site).Distance > DigRange * 2)
                    return;

                if (GetHunt(map, site) is { Living: > 0 })
                    return;

                if (GetHunt(map, site) is not { IsWon: true })
                    CallGuards(map, site);
                else
                    DigUpTreasure(map);
            });
        }

        /// <returns>The distance in meters and a word such as northeast</returns>
        public static (float Distance, string Direction) GetWayTo(Position from, Position to)
        {
            var x = ((int)to.LandblockX - (int)from.LandblockX) * 192 + to.PositionX - from.PositionX;
            var y = ((int)to.LandblockY - (int)from.LandblockY) * 192 + to.PositionY - from.PositionY;

            string[] directions = ["north", "northeast", "east", "southeast", "south", "southwest", "west", "northwest"];
            var eighth = (int)Math.Round(Math.Atan2(x, y) / (Math.PI / 4));

            return (MathF.Sqrt(x * x + y * y), directions[(eighth + 8) % 8]);
        }

        private string FindProblemWithDigging()
        {
            if (CombatMode != CombatMode.NonCombat)
                return "Put your weapon away before you dig.";

            if (TreasureMaps.GetDigsLeft(Session.AccountId) > 0)
                return null;

            var wait = DateTime.UtcNow.Date.AddDays(1) - DateTime.UtcNow;

            return $"Your account has dug up enough treasures today. You can dig again in {(int)wait.TotalHours} hours and {wait.Minutes} minutes.";
        }

        private static TreasureHunt GetHunt(WorldObject map, Position site) => treasureHunts.TryGetValue(map.Guid, out var hunt) && hunt.Cell == site.Cell ? hunt : null;

        private void Dig(Action done)
        {
            var seconds = Math.Max(1.0f, MotionTable.GetAnimationLength(MotionTableId, CurrentMotionState.Stance, MotionCommand.Pickup, MotionCommand.Ready));
            var chain = new ActionChain();

            IsBusy = true;

            for (var i = 0; i < 3; i++)
            {
                chain.AddAction(this, () =>
                {
                    if (IsDead || Teleporting)
                        return;

                    EnqueueBroadcastMotion(new Motion(CurrentMotionState.Stance, MotionCommand.Pickup));
                    EnqueueBroadcast(new GameMessageSound(Guid, Sound.HitLeather1, 1.0f));
                });
                chain.AddDelaySeconds(seconds);
            }

            chain.AddAction(this, () =>
            {
                IsBusy = false;

                if (IsDead || Teleporting)
                    return;

                EnqueueBroadcastMotion(new Motion(CurrentMotionState.Stance, MotionCommand.Ready));
                done();
            });
            chain.EnqueueChain();
        }

        private void CallGuards(WorldObject map, Position site)
        {
            var hunt = new TreasureHunt(map.Guid, site.Cell, Guid);
            var count = TreasureMaps.GetGuards(1 + GetFellowsNearby());
            var turn = (float)ThreadSafeRandom.Next(0.0f, MathF.PI * 2);

            for (var i = 0; i < count; i++)
            {
                if (WorldObjectFactory.CreateNewWorldObject((uint)map.TreasureMapCreature.Value) is not Creature guard)
                    continue;

                var angle = turn + MathF.PI * 2 * i / count;
                var place = new Position(site);

                place.SetPosition(site.Pos + new Vector3(MathF.Sin(angle), MathF.Cos(angle), 0) * GuardDistance);
                place.PositionZ = place.GetTerrainZ() + 0.05f;

                guard.Location = place;
                guard.TreasureHunt = hunt;
                guard.Lifespan = GuardSeconds;
                hunt.Add(guard);

                if (!guard.EnterWorld())
                {
                    hunt.Remove(guard);
                    guard.Destroy();
                    continue;
                }

                guard.AttackTarget = this;
                guard.WakeUp(false);
            }

            foreach (var old in treasureHunts.Where(h => h.Value.Living == 0 && PlayerManager.GetOnlinePlayer(h.Value.Player) == null).ToList())
                treasureHunts.TryRemove(old);

            treasureHunts[map.Guid] = hunt;

            TellAboutTreasure(hunt.Living > 0 ? "Something has been waiting for you! Defeat the guards, then use the map again." : "Nobody guards this treasure. Use the map again to dig it up.");
        }

        private int GetFellowsNearby() => Fellowship?.GetFellowshipMembers().Values.Count(f => f != this && !f.IsDead && Location.SquaredDistanceTo(f.Location) < FellowRange * FellowRange) ?? 0;

        private void DigUpTreasure(WorldObject map)
        {
            if (DatabaseManager.World.GetCachedWeenie((uint)map.TreasureMapCreature.Value) is not { } creature || WorldObjectFactory.CreateNewWorldObject(TreasureMaps.ChestClassId) is not Chest chest)
            {
                TellAboutTreasure("There is nothing here.");
                return;
            }

            chest.Location = Location.InFrontOf(1.5, true);
            chest.Location.PositionZ = chest.Location.GetTerrainZ();
            chest.Bury(this, ChestSeconds);

            if (!chest.EnterWorld())
            {
                chest.Destroy();
                TellAboutTreasure("There is no room for the chest here. Take a few steps and use the map again.");
                return;
            }

            if (!TreasureMaps.TryCountDig(Session.AccountId) || !TryConsumeFromInventoryWithNetworking(map, 1))
            {
                chest.Destroy();
                return;
            }

            treasureHunts.TryRemove(map.Guid, out _);

            var level = creature.GetProperty(PropertyInt.Level) ?? 1;

            Fill(chest, level, creature.GetProperty(PropertyDataId.DeathTreasureType));

            var left = TreasureMaps.GetDigsLeft(Session.AccountId);

            EnqueueBroadcast(new GameMessageSound(Guid, Sound.HitPlate1, 1.0f));
            TellAboutTreasure($"You have dug up a chest! Only you can open it, and it stays for {ChestSeconds / 60} minutes. Your account can dig up {(left == 0 ? "no more treasures" : left == 1 ? "1 more treasure" : $"{left} more treasures")} today.");
        }

        private static void Fill(Chest chest, int level, uint? treasureType)
        {
            var coins = (int)Math.Round(TreasureMaps.GetCoins(level) * Math.Max(0, PropertyManager.GetDouble("treasure_map_coins").Item));

            if (coins > 0 && WorldObjectFactory.CreateNewWorldObject(Creature.CoinClassId) is { } stack)
            {
                stack.SetStackSize(Math.Min(coins, stack.MaxStackSize ?? 1));
                chest.TryAddToInventory(stack);
            }

            if (treasureType is not { } type || DatabaseManager.World.GetCachedDeathTreasure(type) is not { } treasure)
                return;

            // as much as three of the creatures have
            for (var i = 0; i < 3; i++)
            {
                foreach (var item in LootGenerationFactory.CreateRandomLootObjects(treasure))
                {
                    if (!chest.TryAddToInventory(item))
                        item.Destroy();
                }
            }
        }

        /// <summary>
        /// Once for each map, for places that are hard to reach
        /// </summary>
        public void SwapTreasureMap()
        {
            var map = RequestedAppraisalTarget is { } target ? FindObject(target, SearchLocations.MyInventory) : null;

            if (map?.WeenieClassId != TreasureMaps.MapClassId || map.TreasureMapCreature is not { } creature || map.GetPosition(PositionType.Destination) is not { } site)
                TellAboutTreasure("Assess the treasure map in your pack first, then type /treasuremap swap.");
            else if (map.GetProperty(PropertyBool.TreasureMapSwapped) == true)
                TellAboutTreasure("This map has been swapped already. Each one can be swapped once.");
            else if (GetHunt(map, site) != null)
                TellAboutTreasure("You have started to dig already.");
            else if (DatabaseManager.World.GetCachedWeenie((uint)creature) is { } weenie && TreasureMaps.Pick(TreasureMaps.Sites, weenie.GetProperty(PropertyInt.Level) ?? 1, site.Cell) is { } other)
            {
                log.LogInformation("[TREASURE] {Player} swapped a map that led to {Site}", Name, site.ToLOCString());

                map.SetProperty(PropertyBool.TreasureMapSwapped, true);
                map.SetTreasureSite(other, weenie.GetProperty(PropertyString.Name));
                map.SaveBiotaToDatabase();

                TellAboutTreasure($"The map leads to {map.GetPosition(PositionType.Destination).GetMapCoordStr()} now.");
            }
        }
    }
}
