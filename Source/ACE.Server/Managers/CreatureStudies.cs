using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity.Enum;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: website. It only shows what works against a creature, and where it is, once enough players have assessed it. See Luminarch/WEBSITE.md<para />
    /// Each account counts once for each name, however many characters it has.
    /// </summary>
    public static class CreatureStudies
    {
        /// <param name="Count">The accounts that have assessed it</param>
        /// <param name="Needed">How many it takes</param>
        public record Progress(bool Revealed, int Count, int Needed);

        private static readonly ILogger log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly TimeSpan activeAge = TimeSpan.FromMinutes(1);

        private static readonly object sync = new();
        private static readonly Dictionary<string, HashSet<uint>> studies = new(StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> revealed = new(StringComparer.OrdinalIgnoreCase);

        private static int active;
        private static DateTime activeTime;
        private static bool isLoaded;

        private static double Share => PropertyManager.GetDouble("creature_reveal_share").Item;

        /// <summary>
        /// Called once, when the server starts
        /// </summary>
        public static void Initialize()
        {
            try
            {
                lock (sync)
                {
                    foreach (var (creature, accountId) in CreatureStudyDatabase.GetStudies())
                        Add(creature, accountId);

                    revealed.UnionWith(CreatureStudyDatabase.GetRevealed());
                    CountActive();
                    isLoaded = true;
                }
            }
            catch (Exception ex)
            {
                // nothing is revealed by mistake
                log.LogError(ex, "[WEB] Who has assessed which creature could not be read. The website won't show what works against them or where they are");
            }
        }

        private static bool Add(string creature, uint accountId)
        {
            if (!studies.TryGetValue(creature, out var accounts))
                studies[creature] = accounts = new();

            return accounts.Add(accountId);
        }

        private static void CountActive()
        {
            active = CreatureStudyDatabase.CountAccounts(DateTime.UtcNow.AddDays(-Math.Max(1, PropertyManager.GetLong("creature_reveal_days").Item)));
            activeTime = DateTime.UtcNow;
        }

        /// <summary>
        /// Everybody who has played lately. Counted again now and then, without making anybody wait
        /// </summary>
        private static int GetActive()
        {
            if (DateTime.UtcNow - activeTime > activeAge)
            {
                activeTime = DateTime.UtcNow;

                Task.Run(() =>
                {
                    try
                    {
                        CountActive();
                    }
                    catch (Exception ex)
                    {
                        log.LogError(ex, "[WEB] The accounts that have played lately could not be counted");
                    }
                });
            }

            return active;
        }

        /// <param name="share">The part of the active accounts that it takes: 0.1 is 10%</param>
        /// <returns>At least 1, or 0 if the share is 0</returns>
        public static int GetNeeded(double share, int active) => share <= 0 ? 0 : Math.Max(1, (int)Math.Ceiling(Math.Round(Math.Min(share, 1) * active, 6)));

        /// <summary>
        /// Called when a player has successfully appraised something
        /// </summary>
        public static void Appraised(Player player, WorldObject target)
        {
            if (target is not Creature { Attackable: true } creature || creature is Player or Pet || string.IsNullOrWhiteSpace(creature.Name))
                return;

            // many creatures don't resist, so that everybody can appraise them
            if (player.GetCreatureSkill(Skill.AssessCreature).AdvancementClass < SkillAdvancementClass.Trained)
                return;

            // a cloaked admin always succeeds
            if (player.CloakStatus == CloakStatus.On)
                return;

            var name = creature.Name.Trim();
            var accountId = player.Character.AccountId;
            bool wasRevealed;

            lock (sync)
            {
                if (!isLoaded)
                    return;

                wasRevealed = revealed.Contains(name);

                if (!Add(name, accountId))
                    return;
            }

            // as in QuestBonus.Record: on the thread that saves to the shard
            DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => CreatureStudyDatabase.AddStudy(name, accountId));

            var progress = Get(name);

            if (wasRevealed || progress.Needed == 0 || !PropertyManager.GetBool("web_enabled").Item)
                return;

            player.Session?.Network.EnqueueSend(new GameMessageSystemChat(progress.Revealed
                ? $"Enough players have assessed {name} now. The website shows what works against it and where it is."
                : $"You have assessed {name}. Once {progress.Needed - progress.Count:N0} more {(progress.Needed - progress.Count == 1 ? "player has" : "players have")} done so, the website shows what works against it and where it is.",
                ChatMessageType.Broadcast));
        }

        public static Progress Get(string creature)
        {
            var needed = GetNeeded(Share, GetActive());
            bool isNew;
            int count;

            lock (sync)
            {
                count = studies.TryGetValue(creature, out var accounts) ? accounts.Count : 0;

                if (needed == 0 || revealed.Contains(creature))
                    return new(true, count, needed);

                isNew = isLoaded && count >= needed && revealed.Add(creature);
            }

            // it stays that way, also when more people play
            if (isNew)
                DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => CreatureStudyDatabase.Reveal(creature));

            return new(isNew, count, needed);
        }

        /// <summary>
        /// For admins
        /// </summary>
        public static void Reveal(string creature)
        {
            lock (sync)
                revealed.Add(creature);

            DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => CreatureStudyDatabase.Reveal(creature));
        }

        /// <summary>
        /// For admins. Players have to assess it again
        /// </summary>
        public static void Hide(string creature)
        {
            lock (sync)
            {
                revealed.Remove(creature);
                studies.Remove(creature);
            }

            DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => CreatureStudyDatabase.Hide(creature));
        }
    }
}
