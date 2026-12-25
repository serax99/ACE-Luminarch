using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: Proving Grounds. The challenges, their scores, and the runs that are open. Only for the world thread.
    /// </summary>
    public static class Challenges
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(Challenges));

        private static readonly Lazy<Dictionary<string, Challenge>> all = new(() =>
        {
            var spawns = ChallengeDatabase.GetSpawns().ToLookup(s => s.Challenge, StringComparer.OrdinalIgnoreCase);

            return ChallengeDatabase.GetChallenges().Select(r => Challenge.FromRow(r, spawns[r.Name])).ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
        });

        private static readonly Lazy<Dictionary<(string Challenge, int Season, uint Character), ChallengeScoreRow>> scores = new(() =>
            ChallengeDatabase.GetScores().ToDictionary(s => (s.Challenge, s.Season, s.CharacterId)));

        private static readonly List<ChallengeRun> runs = [];

        public static List<Challenge> GetAll() => all.Value.Values.OrderBy(c => c.Name).ToList();

        /// <summary>
        /// Finds a challenge by its name, or by the first letters if no other begins with those
        /// </summary>
        public static Challenge Find(string name, bool onlyEnabled)
        {
            if (all.Value.TryGetValue(name, out var exact) && (exact.Enabled || !onlyEnabled))
                return exact;

            var found = all.Value.Values.Where(c => (c.Enabled || !onlyEnabled) && c.Name.StartsWith(name, StringComparison.OrdinalIgnoreCase)).Take(2).ToList();

            return found.Count == 1 ? found[0] : null;
        }

        public static void Save(Challenge challenge)
        {
            ChallengeDatabase.Save(challenge.ToRow());
            all.Value[challenge.Name] = challenge;
        }

        public static Challenge AddSpawn(Challenge challenge, ChallengeSpawn spawn)
        {
            ChallengeDatabase.AddSpawn(new ChallengeSpawnRow { Challenge = challenge.Name, Wave = spawn.Wave, WeenieClassId = spawn.WeenieClassId, Count = spawn.Count, Position = Challenge.ToText(spawn.Position) });

            return all.Value[challenge.Name] = challenge with { Spawns = [.. challenge.Spawns, spawn] };
        }

        public static Challenge RemoveSpawns(Challenge challenge, int? wave)
        {
            ChallengeDatabase.RemoveSpawns(challenge.Name, wave);

            return all.Value[challenge.Name] = challenge with { Spawns = challenge.Spawns.Where(s => wave != null && s.Wave != wave).ToList() };
        }

        public static void Remove(Challenge challenge)
        {
            ChallengeDatabase.Remove(challenge.Name);
            all.Value.Remove(challenge.Name);

            foreach (var key in scores.Value.Keys.Where(k => k.Challenge == challenge.Name).ToList())
                scores.Value.Remove(key);
        }

        public static List<ChallengeScoreRow> GetRanking(Challenge challenge, int season)
        {
            return Challenge.Rank(challenge.Type, scores.Value.Values.Where(s => s.Challenge == challenge.Name && s.Season == season)).ToList();
        }

        public static void RemoveScore(ChallengeScoreRow score)
        {
            ChallengeDatabase.RemoveScore(score.Challenge, score.Season, score.CharacterId);
            scores.Value.Remove((score.Challenge, score.Season, score.CharacterId));
        }

        public static bool IsIn(Player player) => runs.Any(r => r.Player == player);

        /// <returns>What keeps the player from starting a challenge now, or null</returns>
        public static string GetProblem(Player player, Challenge challenge)
        {
            if (challenge.GetProblem() is string problem)
                return $"{challenge.Title} isn't ready: {problem}.";
            if (player.Level < challenge.MinLevel)
                return $"You need level {challenge.MinLevel:N0} for {challenge.Title}.";
            if (player.IsOlthoiPlayer)
                return "Olthoi can't take part in challenges.";
            if (IsIn(player) || player.Location.VariationOrNormal < Position.NormalWorld)
                return "You can't start a challenge in a private run.";
            if (player.TooBusyToRecall || player.Teleporting || player.IsLoggingOut || player.IsDead || player.IsInDeathProcess || player.IsJumping)
                return "You are too busy to start a challenge.";
            if (player.IsTrading || player.TradeTransferInProgress)
                return "You can't start a challenge while you trade.";
            if (player.PKTimerActive)
                return "You have been in a battle with a player too recently.";
            if (player.GetKnownObjects().Any(o => o is Creature and not Player && o is Creature { IsAwake: true, IsDead: false } c && c.AttackTarget == player))
                return "You can't start a challenge while something attacks you.";

            return null;
        }

        /// <param name="exit">Where the player returns to</param>
        public static bool Start(Player player, Challenge challenge, Position exit)
        {
            var problem = GetProblem(player, challenge);

            if (problem != null)
            {
                Tell(player, problem);
                return false;
            }

            var run = VariationRuns.Create(challenge.Entrance, exit, challenge.Entrance.VariationOrNormal);

            if (run == null)
            {
                Tell(player, "All arenas are in use. Try again in a few minutes.");
                return false;
            }

            run.IsTrial = true;
            runs.Add(new ChallengeRun(challenge, player, run, Now));
            VariationRuns.Enter(run, player);

            return true;
        }

        /// <summary>
        /// A portal that an admin has linked to a challenge starts it
        /// </summary>
        /// <returns>false for all other portals</returns>
        public static bool UsePortal(Player player, Portal portal)
        {
            // most portals are used long before anybody asks for a challenge, but the table is small
            var challenge = all.Value.Values.FirstOrDefault(c => c.PortalGuid == portal.Guid.Full);

            if (challenge == null)
                return false;

            if (challenge.Enabled)
                Start(player, challenge, challenge.PortalExit);
            else
                Tell(player, $"{challenge.Title} is closed at the moment.");

            return true;
        }

        private static double Now => Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;

        public static void Tick()
        {
            for (var i = runs.Count - 1; i >= 0; i--)
            {
                try
                {
                    runs[i].Tick(Now);
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "[CHALLENGE] {Challenge} of {Player} failed", runs[i].Challenge.Name, runs[i].Player.Name);
                    VariationRuns.Close(runs[i].Run);
                    runs.RemoveAt(i);
                    continue;
                }

                if (runs[i].IsOver)
                    runs.RemoveAt(i);
            }
        }

        /// <summary>
        /// Keeps a score if it is the best one of the character in this season
        /// </summary>
        public static void Record(Challenge challenge, Player player, long score, long time)
        {
            // it can have been removed in the meantime
            if (!all.Value.ContainsKey(challenge.Name))
                return;

            var key = (challenge.Name, challenge.Season, player.Guid.Full);
            var record = GetRanking(challenge, challenge.Season).FirstOrDefault();

            if (scores.Value.TryGetValue(key, out var own) && !Challenge.IsBetter(challenge.Type, score, time, own.Score, own.Time))
            {
                Tell(player, $"Your best is still {Challenge.Format(challenge.Type, own.Score)}.");
                return;
            }

            var row = new ChallengeScoreRow { Challenge = challenge.Name, Season = challenge.Season, CharacterId = player.Guid.Full, CharacterName = player.Name, Level = player.Level ?? 1, Score = score, Time = time, ReachedAt = DateTime.UtcNow };

            ChallengeDatabase.SaveScore(row);
            scores.Value[key] = row;

            var place = GetRanking(challenge, challenge.Season).IndexOf(row) + 1;
            Tell(player, $"That is your best! You are number {place:N0} in {challenge.Title}.");

            if ((record == null || Challenge.IsBetter(challenge.Type, score, time, record.Score, record.Time)) && PropertyManager.GetBool("challenge_broadcast").Item)
                PlayerManager.BroadcastToAll(new GameMessageSystemChat($"{player.Name} has set a new record in {challenge.Title}: {Challenge.Format(challenge.Type, score)}!", ChatMessageType.WorldBroadcast));
        }

        private static void Tell(Player player, string message)
        {
            player.Session?.Network?.EnqueueSend(new GameMessageSystemChat(message, ChatMessageType.Broadcast));
        }
    }
}
