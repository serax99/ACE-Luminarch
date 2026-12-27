using System.Linq;

using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: achievements. See Luminarch/ACHIEVEMENTS.md
    partial class Portal
    {
        /// <summary>
        /// The id of the milestone that an account needs for this portal
        /// </summary>
        public string MilestoneRequired
        {
            get => GetProperty(PropertyString.MilestoneRequired);
            set { if (string.IsNullOrEmpty(value)) RemoveProperty(PropertyString.MilestoneRequired); else SetProperty(PropertyString.MilestoneRequired, value); }
        }

        /// <summary>
        /// Recalls and ties only save which kind of portal it was, and wouldn't know about the milestone. So this portal can't be recalled or tied to.
        /// </summary>
        public void SetMilestoneRequired(string milestone)
        {
            MilestoneRequired = milestone;
            UpdateRestrictions();
        }

        /// <summary>
        /// What players read about the milestone. null if none is needed
        /// </summary>
        public string DescribeMilestone()
        {
            if (MilestoneRequired is not { } id)
                return null;

            return Achievements.List?.Milestones.FirstOrDefault(m => m.Id == id) is { } milestone
                ? $"Your account needs milestone {milestone.Number} to use this portal."
                : "This portal is closed at the moment.";
        }

        private bool HasMilestone(Player player)
        {
            if (MilestoneRequired is not { } id || Achievements.HasReached(player, id))
                return true;

            player.Session.Network.EnqueueSend(new GameMessageSystemChat($"{DescribeMilestone()} Type /ach milestones to see how far you are.", ChatMessageType.Broadcast));

            return false;
        }
    }
}
