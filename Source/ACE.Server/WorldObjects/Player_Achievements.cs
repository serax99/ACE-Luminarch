using System;
using System.Linq;

using ACE.Entity.Enum.Properties;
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
        /// Those that the character has got. They count again after an enlightenment, as the ones from quests do
        /// </summary>
        public int MilestoneSkillCredits => GetProperty(PropertyInt.MilestoneSkillCredits) ?? 0;

        /// <summary>
        /// Gives the character what it doesn't have yet. If the list gives less than before, nothing is taken away, as the credits may be spent
        /// </summary>
        /// <param name="total">The skill credits of all milestones that the account has reached</param>
        public void GiveMilestoneSkillCredits(int total)
        {
            var missing = total - MilestoneSkillCredits;

            if (missing <= 0)
                return;

            SetProperty(PropertyInt.MilestoneSkillCredits, total);
            AddSkillCredits(missing);
            SaveBiotaToDatabase();
        }

        /// <summary>
        /// Pays all rewards that wait. What needs the vault comes last, as it may have to be loaded.
        /// </summary>
        /// <param name="tell">Shows a text to the player</param>
        public void ClaimAchievements(Action<string> tell)
        {
            var waiting = Achievements.GetWaiting(Character.AccountId)?.ToLookup(c => c.Reward.HasItems);

            if (waiting == null)
            {
                tell("Your achievements can't be read at the moment.");
                return;
            }

            if (waiting.Count == 0)
            {
                tell("There is nothing to claim. Type /ach to see what comes next.");
                return;
            }

            if (GetBankProblem() is { } problem)
            {
                tell($"You can't claim anything now. {problem}");
                return;
            }

            if (waiting[false].Any())
                tell(Achievements.Describe(waiting[false].Select(c => Achievements.Claim(Character.AccountId, Name, c, null)).ToList()));

            if (waiting[true].Any())
            {
                UseVault(vault => tell(Achievements.Describe(waiting[true].Select(c => Achievements.Claim(Character.AccountId, Name, c, vault)).ToList())),
                    () => tell("The rewards with items still wait for you."));
            }
        }

        /// <summary>
        /// Gives an account what it has earned before there were achievements. It waits until the client can show messages.
        /// </summary>
        private void CheckAchievementsAfterLogin()
        {
            var chain = new ActionChain();
            chain.AddDelaySeconds(5);
            chain.AddAction(this, () =>
            {
                Achievements.CountCharacter(this);
                Achievements.Check(this);
            });
            chain.EnqueueChain();
        }
    }
}
