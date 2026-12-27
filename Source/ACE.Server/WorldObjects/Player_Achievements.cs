using System;
using System.Linq;

using ACE.Server.Entity.Actions;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: achievements. See Luminarch/ACHIEVEMENTS.md
    partial class Player
    {
        /// <summary>
        /// The NPC that last got money from the player, and when
        /// </summary>
        public (uint Npc, DateTime Time) LastPaid { get; set; }

        /// <summary>
        /// The damage resistance of all milestones that the account has reached
        /// </summary>
        public int MilestoneDamageResist { private get; set; }

        public int GetMilestoneDamageResist() => MilestoneDamageResist != 0 && Achievements.IsEnabled ? MilestoneDamageResist : 0;

        /// <summary>
        /// Pays all rewards that wait. What needs the vault comes last, as it may have to be loaded.
        /// </summary>
        /// <param name="tell">Shows a text to the player</param>
        public void ClaimMilestones(Action<string> tell)
        {
            var waiting = Achievements.GetMilestones(Character.AccountId)?.Where(m => m.Waiting).Select(m => m.Milestone).ToLookup(m => m.Items is { Count: > 0 });

            if (waiting == null)
            {
                tell("Your achievements can't be read at the moment.");
                return;
            }

            if (waiting.Count == 0)
            {
                tell("There is nothing to claim. Type /ach to see how far the next milestone is.");
                return;
            }

            if (GetBankProblem() is { } problem)
            {
                tell($"You can't claim anything now. {problem}");
                return;
            }

            foreach (var milestone in waiting[false])
                tell(Achievements.Claim(Character.AccountId, Name, milestone, null).Text);

            if (waiting[true].Any())
            {
                UseVault(vault =>
                {
                    foreach (var milestone in waiting[true])
                        tell(Achievements.Claim(Character.AccountId, Name, milestone, vault).Text);
                }, () => tell("The rewards with items still wait for you."));
            }
        }

        /// <summary>
        /// Gives an account what it has earned before there were achievements. It waits until the client can show messages.
        /// </summary>
        private void CheckAchievementsAfterLogin()
        {
            var chain = new ActionChain();
            chain.AddDelaySeconds(5);
            chain.AddAction(this, () => Achievements.Check(this));
            chain.EnqueueChain();
        }
    }
}
