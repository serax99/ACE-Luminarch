using System;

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
