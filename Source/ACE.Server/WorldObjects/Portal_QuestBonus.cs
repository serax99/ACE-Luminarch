using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: quest bonus. See Luminarch/QUEST-BONUS.md
    partial class Portal
    {
        /// <summary>
        /// The quest bonus points a player needs for this portal
        /// </summary>
        public int? QuestBonusRequired
        {
            get => GetProperty(PropertyInt.QuestBonusRequired);
            set { if (!value.HasValue) RemoveProperty(PropertyInt.QuestBonusRequired); else SetProperty(PropertyInt.QuestBonusRequired, value.Value); }
        }

        private bool HasQuestBonus(Player player)
        {
            if (player.QuestBonusPoints >= (QuestBonusRequired ?? 0))
                return true;

            player.Session.Network.EnqueueSend(new GameMessageSystemChat(
                $"You need a quest bonus of {QuestBonusRequired:N0} to use that portal. Yours is {player.QuestBonusPoints:N0}.", ChatMessageType.Broadcast));

            return false;
        }
    }
}
