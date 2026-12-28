using System;

using ACE.Common;
using ACE.Entity.Enum.Properties;
using ACE.Server.Factories;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: coin drops. See Luminarch/AUGMENTATIONS.md
    partial class Creature
    {
        protected const uint CoinClassId = 4_500_100;

        /// <summary>
        /// The tiers with a setting of their own. ACE's loot ends at 8, and 9 is for content of our own
        /// </summary>
        public const int HighestCoinTier = 9;

        /// <summary>
        /// Has the last word on how many coins this creature drops, whatever its tier. 0 is none
        /// </summary>
        private double? CoinDropChance => GetProperty(PropertyFloat.CoinDropChance);

        /// <returns>The coins this creature drops this time, or null for none</returns>
        private WorldObject CreateCoins()
        {
            var tier = DeathTreasure?.Tier ?? 0;
            var chance = CoinDropChance ?? (tier is >= 1 and <= HighestCoinTier ? PropertyManager.GetDouble($"coin_drop_tier_{tier}").Item : 0);
            var count = GetCoinCount(chance, ThreadSafeRandom.Next(0.0f, 1.0f));

            if (count == 0 || WorldObjectFactory.CreateNewWorldObject(CoinClassId) is not { } coins)
                return null;

            coins.SetStackSize(Math.Min(count, coins.MaxStackSize ?? 1));

            return coins;
        }

        /// <param name="chance">0.01 is one in a hundred, and 2.5 is two coins with an even chance of a third</param>
        /// <param name="roll">0 to 1</param>
        public static int GetCoinCount(double chance, double roll)
        {
            if (!(chance > 0))
                return 0;

            var certain = Math.Floor(Math.Min(chance, 1000));

            return (int)certain + (roll < chance - certain && chance < 1000 ? 1 : 0);
        }
    }
}
