using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Factories;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Entity
{
    /// <summary>
    /// Luminarch: Proving Grounds. One player in one challenge. It looks at the player and the monsters at every tick of the world,
    /// so it needs nothing from ACE's code for combat.
    /// </summary>
    public class ChallengeRun
    {
        private enum State { Arriving, Preparing, Running, Pausing, Finished }

        private static readonly ILogger log = LogManager.GetLogger(typeof(ChallengeRun));

        private const double ArrivalSeconds = 90;
        private const double PrepareSeconds = 10;
        private const double PauseSeconds = 5;
        private const double ExitSeconds = 4;

        /// <summary>
        /// Attackers that haven't attacked for this long can't reach the player. That would make the defense challenge endless.
        /// </summary>
        private const double IdleSeconds = 30;

        private const float GoalDistance = 2.5f;

        /// <summary>
        /// The target of the damage challenge is healed at every tick, so this only has to be more than one tick of damage
        /// </summary>
        private const uint TargetHealth = 1_000_000_000;

        private static readonly Skill[] attackSkills =
        [
            Skill.HeavyWeapons, Skill.LightWeapons, Skill.FinesseWeapons, Skill.TwoHandedCombat, Skill.MissileWeapons, Skill.UnarmedCombat, Skill.Sword, Skill.Axe, Skill.Mace, Skill.Spear,
            Skill.Staff, Skill.Dagger, Skill.Bow, Skill.Crossbow, Skill.ThrownWeapon, Skill.WarMagic, Skill.LifeMagic, Skill.CreatureEnchantment, Skill.VoidMagic,
        ];

        public Challenge Challenge { get; }
        public Player Player { get; }
        public VariationRun Run { get; }
        public bool IsOver { get; private set; }

        private State state = State.Arriving;
        private double stateSince;
        private double started;
        private double waveStarted;
        private double lastCleared;
        private int lastCount;
        private bool ranked = true;

        private int wave;
        private long damage;
        private int increases;
        private double lastAttack;
        private readonly List<WorldObject> spawned = [];
        private readonly Dictionary<(Creature, Skill), uint> normalSkills = [];
        private readonly Dictionary<Creature, int> normalRatings = [];

        public ChallengeRun(Challenge challenge, Player player, VariationRun run, double now)
        {
            Challenge = challenge;
            Player = player;
            Run = run;
            stateSince = now;
        }

        /// <param name="now">In seconds, from a clock that never jumps</param>
        public void Tick(double now)
        {
            if (state == State.Finished)
            {
                if (now - stateSince < ExitSeconds && IsHere())
                    return;

                IsOver = true;
                VariationRuns.Close(Run);
                return;
            }

            if (state == State.Arriving)
            {
                if (IsHere() && !Player.Teleporting && Player.CurrentLandblock?.CreateWorldObjectsCompleted == true)
                    Arrive(now);
                else if (now - stateSince > ArrivalSeconds || !IsOnline())
                    Finish(now, null, "The challenge didn't start, as you didn't arrive.");

                return;
            }

            if (!IsHere())
            {
                Finish(now, GetScoreSoFar(now), "You have left the challenge.");
                return;
            }

            if (Player.IsDead || Player.IsInDeathProcess)
            {
                Finish(now, GetScoreSoFar(now), "You have fallen.");
                return;
            }

            if (now - lastCleared >= 1)
            {
                lastCleared = now;
                RemoveChests();
            }

            // for admins
            if (Player.Invincible || Player.IsInGodMode)
                ranked = false;

            switch (state)
            {
                case State.Preparing:
                    CountDown(stateSince + PrepareSeconds - now, "Prepare yourself: {0}");

                    if (now - stateSince >= PrepareSeconds)
                        Begin(now);
                    break;

                case State.Pausing:
                    if (now - stateSince >= PauseSeconds)
                        StartWave(now);
                    break;

                case State.Running:
                    switch (Challenge.Type)
                    {
                        case ChallengeType.Damage: TickDamage(now); break;
                        case ChallengeType.Defense: TickDefense(now); break;
                        case ChallengeType.Wave: TickWave(now); break;
                        case ChallengeType.Speed: TickSpeed(now); break;
                    }
                    break;
            }
        }

        private bool IsOnline() => PlayerManager.GetOnlinePlayer(Player.Guid) == Player && !Player.IsLoggingOut;

        private bool IsHere() => IsOnline() && Player.Location.VariationOrNormal == Run.Variation;

        /// <summary>
        /// The chests that are placed here are left out from the start. This is for those that a generator makes.
        /// </summary>
        private void RemoveChests()
        {
            foreach (var landblock in LandblockManager.GetLoadedLandblocks().Where(l => l.Variation == Run.Variation && l.CreateWorldObjectsCompleted))
            {
                foreach (var chest in landblock.GetAllWorldObjectsForDiagnostics().OfType<Chest>())
                    chest.Destroy();
            }
        }

        private void SetState(State to, double now)
        {
            state = to;
            stateSince = now;
            lastCount = int.MaxValue;
        }

        private void Arrive(double now)
        {
            Tell(Challenge.Type switch
            {
                ChallengeType.Damage => $"{Challenge.Title}: deal as much damage as you can in {Challenge.Seconds:N0} seconds. The target appears in {PrepareSeconds:N0} seconds.",
                ChallengeType.Defense => $"{Challenge.Title}: survive as long as you can. Your enemies can't be killed, and get stronger every {Challenge.Seconds:N0} seconds. They appear in {PrepareSeconds:N0} seconds.",
                ChallengeType.Wave => $"{Challenge.Title}: defeat {Challenge.Waves:N0} waves, each within {Challenge.Seconds:N0} seconds. The first appears in {PrepareSeconds:N0} seconds.",
                _ => $"{Challenge.Title}: reach the goal as fast as you can. You have {Challenge.Seconds:N0} seconds. Go!",
            });

            if (Challenge.Type == ChallengeType.Speed)
                Begin(now);
            else
                SetState(State.Preparing, now);
        }

        private void Begin(double now)
        {
            started = lastAttack = now;
            StartWave(now);
        }

        private void StartWave(double now)
        {
            wave++;
            waveStarted = now;
            spawned.Clear();

            foreach (var spawn in Challenge.Spawns.Where(s => s.Wave == wave))
            {
                for (var i = 0; i < spawn.Count; i++)
                {
                    if (Spawn(spawn, i) is WorldObject wo)
                        spawned.Add(wo);
                }
            }

            // a wave without all its monsters would be an easier one
            if (spawned.Count < Challenge.Spawns.Where(s => s.Wave == wave).Sum(s => s.Count))
            {
                log.LogError("[CHALLENGE] {Challenge}: not everything could appear in wave {Wave}", Challenge.Name, wave);
                wave--;
                Finish(now, Challenge.Type == ChallengeType.Wave ? GetScoreSoFar(now) : null, "Something went wrong with this challenge, so it ends here. Please tell an admin.");
                return;
            }

            SetState(State.Running, now);

            if (Challenge.Type == ChallengeType.Wave)
                Tell($"Wave {wave:N0} of {Challenge.Waves:N0}: {spawned.Count:N0} {(spawned.Count == 1 ? "enemy" : "enemies")}!");
            else if (Challenge.Type != ChallengeType.Speed)
                Tell("Begin!");
        }

        private WorldObject Spawn(ChallengeSpawn spawn, int number)
        {
            // the first at the place itself, the others in a circle around it. Where a wall is in the way, also at the place itself.
            foreach (var distance in number == 0 ? new[] { 0f } : [2f, 0f])
            {
                var wo = WorldObjectFactory.CreateNewWorldObject(spawn.WeenieClassId);

                if (wo == null)
                    return null;

                var angle = number * Math.PI * 2 / Math.Max(1, spawn.Count - 1);

                wo.Location = new Position(spawn.Position) { Variation = Run.Variation };
                wo.Location.PositionX += distance * (float)Math.Cos(angle);
                wo.Location.PositionY += distance * (float)Math.Sin(angle);
                wo.TimeToRot = -1;

                wo.Stuck = true; // a goal can't be picked up

                var creature = wo as Creature;

                if (creature != null && Challenge.Type == ChallengeType.Damage)
                {
                    creature.Tolerance = Tolerance.NoAttack;
                    creature.Health.StartingValue = TargetHealth;
                    creature.Health.Current = creature.Health.MaxValue;
                }
                else if (creature != null && Challenge.Type == ChallengeType.Defense)
                    creature.Invincible = true;

                if (!wo.EnterWorld())
                {
                    wo.Destroy();
                    continue;
                }

                if (creature != null && Challenge.Type is ChallengeType.Defense or ChallengeType.Wave)
                    Attack(creature);

                return wo;
            }

            return null;
        }

        private void Attack(Creature creature)
        {
            if (creature.IsAwake && creature.AttackTarget != null)
                return;

            creature.AttackTarget = Player;
            creature.WakeUp(false);
        }

        private void TickDamage(double now)
        {
            CountDamage();
            CountDown(started + Challenge.Seconds - now, "Seconds left: {0}");

            if (now - started >= Challenge.Seconds)
                Finish(now, damage, "Time!");
        }

        private void CountDamage()
        {
            foreach (var target in spawned.OfType<Creature>())
            {
                damage += target.Health.Missing;
                target.Health.Current = target.Health.MaxValue;
            }
        }

        private void TickDefense(double now)
        {
            foreach (var attacker in spawned.OfType<Creature>())
            {
                Attack(attacker);

                // PrevAttackTime is on another clock
                if (attacker.PrevAttackTime > 0 && Timers.RunningTime - attacker.PrevAttackTime < now - lastAttack)
                    lastAttack = now - Math.Max(0, Timers.RunningTime - attacker.PrevAttackTime);
            }

            if (now - lastAttack >= IdleSeconds)
            {
                Finish(now, GetScoreSoFar(now), $"Nothing has attacked you for {IdleSeconds:N0} seconds, so the challenge ends. Your time counts until the last attack.");
                return;
            }

            if (now - started < (increases + 1.0) * Challenge.Seconds)
                return;

            increases++;
            Strengthen(Math.Pow(1 + Challenge.Growth, increases));
            Tell($"{increases * Challenge.Seconds:N0} seconds! Your enemies get stronger.");
        }

        /// <param name="factor">Compared with what they had at the start</param>
        private void Strengthen(double factor)
        {
            foreach (var attacker in spawned.OfType<Creature>())
            {
                foreach (var type in attackSkills)
                {
                    var skill = attacker.GetCreatureSkill(type, false);

                    if (skill == null)
                        continue;

                    if (!normalSkills.TryGetValue((attacker, type), out var normal))
                        normalSkills[(attacker, type)] = normal = skill.InitLevel;

                    skill.InitLevel = (uint)Math.Min(1_000_000, normal * factor);
                }

                if (!normalRatings.TryGetValue(attacker, out var rating))
                    normalRatings[attacker] = rating = attacker.DamageRating ?? 0;

                attacker.DamageRating = (int)Math.Min(1_000_000, (100 + rating) * factor - 100);
            }
        }

        private void TickWave(double now)
        {
            var monsters = spawned.OfType<Creature>().ToList();

            if (monsters.All(m => m.IsDead || m.IsDestroyed))
            {
                if (wave == Challenge.Waves)
                {
                    Finish(now, wave * 100, "You have defeated every wave!");
                    return;
                }

                Tell($"Wave {wave:N0} is defeated. The next one appears in {PauseSeconds:N0} seconds.");
                SetState(State.Pausing, now);
                return;
            }

            foreach (var monster in monsters.Where(m => !m.IsDead && !m.IsDestroyed))
                Attack(monster);

            CountDown(waveStarted + Challenge.Seconds - now, "Seconds left for this wave: {0}");

            if (now - waveStarted >= Challenge.Seconds)
                Finish(now, GetScoreSoFar(now), "Time is up!");
        }

        private void TickSpeed(double now)
        {
            var bosses = spawned.OfType<Creature>().ToList();
            var goals = spawned.Where(w => w is not Creature).ToList();

            if (bosses.All(b => b.IsDead || b.IsDestroyed) && (goals.Count == 0 || goals.Any(g => g.Location != null && g.Location.DistanceTo(Player.Location) <= GoalDistance)))
            {
                Finish(now, Hundredths(now - started), "You have reached the goal!");
                return;
            }

            CountDown(started + Challenge.Seconds - now, "Seconds left: {0}");

            if (now - started >= Challenge.Seconds)
                Finish(now, null, "Time is up!");
        }

        /// <returns>What counts when the challenge ends early, or null if nothing does</returns>
        private long? GetScoreSoFar(double now)
        {
            if (state is State.Arriving or State.Preparing)
                return null;

            switch (Challenge.Type)
            {
                case ChallengeType.Defense:
                    // with a death, that last attack is the one that counts
                    return Hundredths((now - lastAttack >= IdleSeconds ? lastAttack : now) - started);

                case ChallengeType.Wave when state == State.Pausing || spawned.Count == 0:
                    return wave * 100;

                case ChallengeType.Wave:
                    var monsters = spawned.OfType<Creature>().ToList();
                    var all = monsters.Sum(m => (double)m.Health.MaxValue);
                    var left = monsters.Where(m => !m.IsDead && !m.IsDestroyed).Sum(m => (double)m.Health.Current);

                    return (wave - 1) * 100 + (all > 0 ? Math.Clamp((long)((1 - left / all) * 100), 0, 99) : 0);

                default:
                    return null;
            }
        }

        private static long Hundredths(double seconds) => Math.Max(0, (long)(seconds * 100));

        private void Finish(double now, long? score, string message)
        {
            SetState(State.Finished, now);

            foreach (var creature in spawned.OfType<Creature>().Where(c => !c.IsDead && !c.IsDestroyed))
                creature.Destroy();

            // nothing cleared, nothing hit
            if (score is null or 0)
            {
                Tell($"{message} There is no score.");
                return;
            }

            Tell($"{message} Your score: {Challenge.Format(Challenge.Type, score.Value)}.");

            if (ranked)
                Challenges.Record(Challenge, Player, score.Value, Hundredths(now - started));
            else
                Tell("It doesn't count, as you can't be hurt.");
        }

        private void CountDown(double left, string text)
        {
            var seconds = (int)Math.Ceiling(left);

            if (seconds >= lastCount || seconds is not (60 or 30 or 10 or 5 or 3 or 2 or 1))
                return;

            lastCount = seconds;
            Tell(string.Format(text, seconds));
        }

        private void Tell(string message)
        {
            Player.Session?.Network?.EnqueueSend(new GameMessageSystemChat(message, ChatMessageType.Broadcast));
        }
    }
}
