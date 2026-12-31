using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: creatures. Portals that need enlightenments and Creature augmentations. See Luminarch/CREATURES.md
    partial class Portal
    {
        /// <summary>
        /// How many enlightenments a player needs for this portal
        /// </summary>
        public int? EnlightenmentRequired
        {
            get => GetProperty(PropertyInt.EnlightenmentRequired);
            set { if (!value.HasValue) RemoveProperty(PropertyInt.EnlightenmentRequired); else SetProperty(PropertyInt.EnlightenmentRequired, value.Value); }
        }

        /// <summary>
        /// How many Creature augmentations a player needs for this portal
        /// </summary>
        public int? CreatureAugmentsRequired
        {
            get => GetProperty(PropertyInt.CreatureAugmentsRequired);
            set { if (!value.HasValue) RemoveProperty(PropertyInt.CreatureAugmentsRequired); else SetProperty(PropertyInt.CreatureAugmentsRequired, value.Value); }
        }

        /// <summary>
        /// What players read about both. null if nothing is needed
        /// </summary>
        public string DescribeProgress() => DescribeProgress(EnlightenmentRequired ?? 0, CreatureAugmentsRequired ?? 0);

        public static string DescribeProgress(int enlightenments, int augments)
        {
            var first = enlightenments == 1 ? "1 enlightenment" : $"{enlightenments:N0} enlightenments";
            var second = augments == 1 ? "1 Creature augmentation" : $"{augments:N0} Creature augmentations";

            return (enlightenments > 0, augments > 0) switch
            {
                (true, true) => $"You need {first} and {second} to use this portal.",
                (true, false) => $"You need {first} to use this portal.",
                (false, true) => $"You need {second} to use this portal.",
                _ => null
            };
        }

        public static bool HasProgress(int enlightenments, long augments, int enlightenmentsRequired, int augmentsRequired) =>
            enlightenments >= enlightenmentsRequired && augments >= augmentsRequired;

        private bool HasProgress(Player player)
        {
            var augments = player.GetAugments(Augment.Creature);

            if (HasProgress(player.Enlightenment, augments, EnlightenmentRequired ?? 0, CreatureAugmentsRequired ?? 0))
                return true;

            player.Session.Network.EnqueueSend(new GameMessageSystemChat(
                $"{DescribeProgress()} You have {player.Enlightenment:N0} and {augments:N0}.", ChatMessageType.Broadcast));

            return false;
        }
    }
}
