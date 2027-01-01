using System;
using System.Collections.Generic;

using ACE.Common;
using ACE.Entity.Enum;
using ACE.Entity.Models;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: radiance. See Luminarch/RADIANCE.md
    partial class Player
    {
        private const double MostRadiance = 1e12;

        /// <summary>
        /// Radiance for a kill. A fellowship that shares experience divides it evenly among those who are near
        /// </summary>
        /// <param name="amount">On average. 0.1 is 1 for every tenth kill</param>
        public void EarnRadiance(double amount)
        {
            if (!(amount > 0))
                return;

            var sharers = Fellowship is { ShareXP: true } ? Fellowship.WithinRange(this, true) : new List<Player> { this };

            foreach (var player in sharers)
                player.AddRadiance(GetWhole(amount / sharers.Count, ThreadSafeRandom.Next(0.0f, 1.0f)));
        }

        /// <summary>
        /// The Radiance that comes with a quest's reward. It isn't shared, as everybody gets their own reward
        /// </summary>
        public void GiveQuestRadiance(WorldObject giver, PropertiesEmote set, PropertiesEmoteAction reward)
        {
            AddRadiance(QuestCoins.GetRadiance(giver.WeenieClassId, Level ?? 1, set, reward));
        }

        private void AddRadiance(long amount)
        {
            if (amount <= 0 || IsOlthoiPlayer || Bank.IsLocked(BankAccountId) || Bank.Earn(BankAccountId, Bank.Radiance, amount) != BankResult.Ok)
                return;

            Session?.Network.EnqueueSend(new GameMessageSystemChat($"You've earned {amount:N0} Radiance.", ChatMessageType.Broadcast));
            Achievements.Add(this, Achievements.Radiance, amount);
        }

        /// <summary>
        /// A whole number that is right on average: 2.25 is 2, and 3 every fourth time
        /// </summary>
        /// <param name="roll">0 to 1</param>
        public static long GetWhole(double amount, double roll)
        {
            if (!(amount > 0))
                return 0;

            var sure = Math.Floor(Math.Min(amount, MostRadiance));

            return (long)sure + (roll < amount - sure && amount < MostRadiance ? 1 : 0);
        }
    }
}
