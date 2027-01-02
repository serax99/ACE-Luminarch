using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Common;
using ACE.Common.Logging;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Factories;
using ACE.Server.Managers;
using ACE.Server.WorldObjects;

namespace ACE.Server.Entity
{
    /// <summary>
    /// Luminarch: dungeons of the week. One copy of a dungeon, for a player or a fellowship: the monsters, and the boss that comes once half of them have fallen
    /// </summary>
    public class WeeklyRun
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(WeeklyRun));

        private static readonly TimeSpan closing = TimeSpan.FromMinutes(10), longest = TimeSpan.FromHours(3), hints = TimeSpan.FromSeconds(60);

        private const float BossRange = 40;

        public WeeklyDungeonList.Dungeon Dungeon { get; }

        /// <summary>
        /// 1 to 10 in a high dungeon, or 0
        /// </summary>
        public int Tier { get; }

        public VariationRun Run { get; }

        /// <summary>
        /// All who have been here. They can come back, also after they have died
        /// </summary>
        public HashSet<ObjectGuid> Visitors { get; } = [];

        private readonly DateTime started = DateTime.UtcNow;
        private readonly ConcurrentDictionary<ObjectGuid, Creature> monsters = new();

        private bool filled;
        private int total, told;
        private Creature boss;
        private DateTime? won;
        private DateTime nextHint;
        private bool warned;

        public WeeklyRun(WeeklyDungeonList.Dungeon dungeon, int tier, VariationRun run)
        {
            Dungeon = dungeon;
            Tier = tier;
            Run = run;
        }

        public List<Player> GetPlayers() => PlayerManager.GetAllOnline().Where(p => p.Location?.Variation == Run.Variation).ToList();

        /// <summary>
        /// Once a second, on the world thread
        /// </summary>
        public void Tick(DateTime now)
        {
            if (Run.ClosingSince != null)
                return;

            var players = GetPlayers();

            if (!filled)
            {
                if (players.FirstOrDefault(p => !p.Teleporting && p.CurrentLandblock?.Variation == Run.Variation && p.CurrentLandblock.CreateWorldObjectsCompleted) != null)
                    Fill(players);

                return;
            }

            if (won != null)
            {
                Close(players, won.Value + closing - now);
                return;
            }

            if (now - started > longest)
            {
                Tell(players, "The smoke gathers around you. This place won't hold any longer.");
                VariationRuns.Close(Run);
                return;
            }

            if (boss == null)
                CountMonsters(players, now);
            else
                WatchBoss(players, now);
        }

        private void Fill(List<Player> players)
        {
            filled = true;

            foreach (var monster in Dungeon.Monsters)
            {
                var weenies = monster.WeenieClassId != 0 ? [monster.WeenieClassId] : ChooseKinds();

                // some are too big for some places. Then another kind stands there
                if (weenies.Select(w => Spawn(w, monster.Place)).FirstOrDefault(c => c != null) is { } creature)
                    monsters[creature.Guid] = creature;
            }

            total = monsters.Count;

            if (total < Dungeon.Monsters.Count)
                log.LogWarning("Dungeons of the week: only {Count} of {All} monsters found room in {Dungeon}, tier {Tier}", total, Dungeon.Monsters.Count, Dungeon.Name, Tier);

            Tell(players, $"Something here knows that you have come. {WeeklyDungeonList.GetNeeded(total)} of the {total} creatures must fall before it shows itself.");
        }

        /// <returns>All kinds of the tier, in the order in which they are tried. The third casts spells, so there are fewer of it</returns>
        private IEnumerable<uint> ChooseKinds()
        {
            var kinds = WeeklyDungeons.List.Creatures[Tier];
            var roll = ThreadSafeRandom.Next(0, 4);
            var first = kinds[Math.Min(kinds.Count - 1, roll < 2 ? 0 : roll < 4 ? 1 : 2)];

            return kinds.Where(k => k != first).Prepend(first);
        }

        private Creature Spawn(uint weenie, Position place, Action<Creature> prepare = null)
        {
            if (WorldObjectFactory.CreateNewWorldObject(weenie) is not Creature creature)
                return null;

            creature.Location = new Position(place) { Variation = Run.Variation };
            creature.TimeToRot = -1;
            creature.IsNeverSaved = true;
            prepare?.Invoke(creature);

            if (creature.EnterWorld())
                return creature;

            creature.Destroy();
            return null;
        }

        private void CountMonsters(List<Player> players, DateTime now)
        {
            var fallen = monsters.Values.Count(m => m.IsDead || m.IsDestroyed);
            var left = WeeklyDungeonList.GetNeeded(total) - fallen;

            if (left <= 0)
            {
                CallBoss(players, now);
                return;
            }

            if (fallen / 10 > told)
            {
                told = fallen / 10;
                Tell(players, $"{left} more must fall.");
            }
        }

        private void CallBoss(List<Player> players, DateTime now)
        {
            if (players.Count == 0)
                return;

            var strength = Tier > 0 ? Tier : players.Max(p => p.Level ?? 1);

            // something may still stand in its place. Then it takes the nearest one that is free
            boss = WeeklyDungeonList.GetBossPlaces(Dungeon).Select(place => Spawn(Dungeon.GetBoss(strength), place, b =>
            {
                b.Health.StartingValue += (uint)(b.Health.MaxValue * (WeeklyDungeonList.GetBossHealth(players.Count) - 1));
                b.Health.Current = b.Health.MaxValue;
            })).FirstOrDefault(b => b != null);

            if (boss == null)
            {
                log.LogError("Dungeons of the week: the boss of {Dungeon}, tier {Tier}, could not appear", Dungeon.Name, Tier);
                Tell(players, "Something went wrong, and this place has no master. Please tell an admin.");
                VariationRuns.Close(Run);
                return;
            }

            Tell(players, $"It has had enough. {boss.Name} is awake.");
            nextHint = now.AddSeconds(2);
        }

        private void WatchBoss(List<Player> players, DateTime now)
        {
            // it may have left the world without a fight
            if (boss.IsDestroyed && !boss.IsDead)
            {
                boss = null;
                return;
            }

            if (boss.IsDead || now < nextHint || players.Any(p => p.Location.DistanceTo(boss.Location) < BossRange))
                return;

            nextHint = now + hints;

            foreach (var player in players)
                WeeklyDungeons.Tell(player, $"You hear {boss.Name} {DescribeWay(player.Location, boss.Location)}.");
        }

        public static string DescribeWay(Position from, Position to)
        {
            var (distance, direction) = Player.GetWayTo(from, to);
            var height = to.PositionZ - from.PositionZ;
            var level = height > 3 ? "above you" : height < -3 ? "below you" : null;

            if (distance < 10 && level != null)
                return level;

            return $"{(distance > 120 ? "far" : "somewhere")} to the {direction}{(level != null ? $", {level}" : "")}";
        }

        /// <returns>true if that was the boss, and for the first time</returns>
        public bool Killed(Creature creature)
        {
            if (creature != boss || won != null)
                return false;

            won = DateTime.UtcNow;
            return true;
        }

        private void Close(List<Player> players, TimeSpan left)
        {
            if (left <= TimeSpan.Zero)
            {
                VariationRuns.Close(Run);
                return;
            }

            if (!warned && left <= closing - TimeSpan.FromSeconds(3))
            {
                warned = true;
                Tell(players, $"It is quiet again. The smoke will carry you out in {closing.TotalMinutes:0} minutes, or leave through the portal at the entrance.");
            }

            if (left.TotalSeconds is > 59 and <= 60)
                Tell(players, "The smoke rises. One minute left.");
        }

        private static void Tell(List<Player> players, string message)
        {
            foreach (var player in players)
                WeeklyDungeons.Tell(player, message);
        }
    }
}
