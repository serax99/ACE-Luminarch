using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: quest bonus. See Luminarch/QUEST-BONUS.md
    partial class Player
    {
        /// <summary>
        /// The points of the player's account. NPCs can test this property.
        /// </summary>
        public long QuestBonusPoints
        {
            get => GetProperty(PropertyInt64.QuestBonus) ?? 0;
            set => SetProperty(PropertyInt64.QuestBonus, value);
        }

        /// <returns>What the player's earned experience and luminance are multiplied by</returns>
        public double GetQuestBonusModifier()
        {
            if (!PropertyManager.GetBool("quest_bonus_enabled").Item)
                return 1;

            return QuestBonus.GetModifier(QuestBonusPoints, PropertyManager.GetDouble("quest_bonus_per_point").Item, PropertyManager.GetDouble("quest_bonus_max").Item);
        }
    }
}
