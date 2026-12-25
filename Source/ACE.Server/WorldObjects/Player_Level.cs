using System;

using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    /// <summary>
    /// Luminarch: level cap. See Luminarch/LEVELS.md
    /// </summary>
    partial class Player
    {
        /// <summary>
        /// The most that AvailableExperience holds. ACE and the game client can't count much further. The rest is kept in ExperienceReserve.
        /// </summary>
        public const long MaxAvailableExperience = 9_200_000_000_000_000_000;

        private bool toldAboutReserve;

        /// <summary>
        /// All experience the character ever earned. TotalExperience, which ACE and the game client use, stops at long.MaxValue.
        /// From there on, the exact number is kept as text. That text means nothing while TotalExperience is lower,
        /// such as after enlightenment or in god mode.
        /// </summary>
        public Int128 FullExperience
        {
            get
            {
                var total = TotalExperience ?? 0;

                return total == long.MaxValue && Int128.TryParse(GetProperty(PropertyString.FullExperience), out var full) ? full : total;
            }
            set
            {
                TotalExperience = (long)Int128.Min(value, long.MaxValue);

                if (value >= long.MaxValue)
                    SetProperty(PropertyString.FullExperience, value.ToString());
            }
        }

        /// <summary>
        /// Adds earned experience, up to what the highest level needs
        /// </summary>
        private void AddExperience(long amount)
        {
            var total = FullExperience;

            amount = ToLong(Int128.Clamp(LevelCap.GetExperience((int)GetMaxLevel()) - total, 0, amount));

            FullExperience = total + amount;

            AddAvailableExperience(amount);
        }

        /// <summary>
        /// All experience the character can spend: AvailableExperience and the reserve
        /// </summary>
        public Int128 FullAvailableExperience => (AvailableExperience ?? 0) + ExperienceReserve;

        /// <summary>
        /// Unspent experience that doesn't fit in AvailableExperience, saved as text
        /// </summary>
        public Int128 ExperienceReserve
        {
            get => Int128.TryParse(GetProperty(PropertyString.ExperienceReserve), out var reserve) ? reserve : 0;
            set
            {
                if (value > 0)
                    SetProperty(PropertyString.ExperienceReserve, value.ToString());
                else
                    RemoveProperty(PropertyString.ExperienceReserve);
            }
        }

        /// <summary>
        /// Adds experience to spend. What doesn't fit goes to the reserve. With an amount of 0, this only refills from the reserve,
        /// which has to be done after each time AvailableExperience was lowered.
        /// </summary>
        public void AddAvailableExperience(long amount)
        {
            // /ungod restores the AvailableExperience from before /god, so the reserve has to stay the same
            if (IsInGodMode)
            {
                AvailableExperience = ToLong(Int128.Min((Int128)(AvailableExperience ?? 0) + amount, MaxAvailableExperience));
                return;
            }

            var reserve = ExperienceReserve;
            var full = (AvailableExperience ?? 0) + reserve + amount;

            AvailableExperience = ToLong(Int128.Min(full, MaxAvailableExperience));

            if (full - AvailableExperience.Value == reserve)
                return;

            ExperienceReserve = full - AvailableExperience.Value;

            if (amount > 0 && !toldAboutReserve)
            {
                toldAboutReserve = true;
                Session?.Network.EnqueueSend(new GameMessageSystemChat("Your unassigned experience is full. What you earn now is saved in a reserve, which refills it when you spend. Type /xp to see all of it.", ChatMessageType.Advancement));
            }
        }

        public bool IsInGodMode => GodState?.StartsWith('1') == true;

        /// <summary>
        /// Spends any amount, also from the reserve. SpendXP stops at MaxAvailableExperience.
        /// </summary>
        public bool SpendFullExperience(Int128 amount)
        {
            var left = FullAvailableExperience - amount;

            if (amount < 0 || left < 0 || IsInGodMode)
                return false;

            AvailableExperience = ToLong(Int128.Min(left, MaxAvailableExperience));
            ExperienceReserve = left - AvailableExperience.Value;

            Session.Network.EnqueueSend(new GameMessagePrivateUpdatePropertyInt64(this, PropertyInt64.AvailableExperience, AvailableExperience.Value));

            return true;
        }

        /// <summary>
        /// Returns the experience needed to go from one level to another, or long.MaxValue if it is more than that
        /// </summary>
        private static long GetExperienceBetween(int levelA, int levelB)
        {
            return ToLong(LevelCap.GetExperience(levelB) - LevelCap.GetExperience(levelA));
        }

        /// <summary>
        /// Returns how far the character's experience is above what a level needs, or below it if negative. Stops at long.MaxValue either way
        /// </summary>
        public long GetExperienceAbove(int level)
        {
            return ToLong(FullExperience - LevelCap.GetExperience(level));
        }

        /// <summary>
        /// Never returns long.MinValue, because that has no positive counterpart
        /// </summary>
        public static long ToLong(Int128 value)
        {
            return (long)Int128.Clamp(value, -long.MaxValue, long.MaxValue);
        }
    }
}
