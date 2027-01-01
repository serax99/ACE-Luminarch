using ACE.Entity.Enum;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: quest coins. See Luminarch/AUGMENTATIONS.md
    partial class Player
    {
        /// <summary>
        /// Gives the coins that come with a reward. NPCs make sure that there is room for their own reward, but don't know of the coins, so these go into the bank if the packs are full
        /// </summary>
        public void GiveQuestCoins(WorldObject giver, PropertiesEmote set, PropertiesEmoteAction reward)
        {
            var coins = IsOlthoiPlayer ? 0 : QuestCoins.GetCoins(giver.WeenieClassId, set, reward);

            if (coins == 0)
                return;

            var room = new ItemsToReceive(this);
            room.Add(CoinClassId, coins);

            if (room.PlayerExceedsLimits && Bank.GetItems().TryGetValue(CoinClassId, out var currency) && Bank.Apply("quest", Name, new BankChange(BankAccountId, currency, coins, giver.Name)) == BankResult.Ok)
            {
                Session.Network.EnqueueSend(new GameMessageSystemChat($"Your packs are full, so {coins:N0} Luminarch {(coins == 1 ? "Coin" : "Coins")} went into your bank.", ChatMessageType.Broadcast));
                Achievements.Add(this, Achievements.Coins, coins);
            }
            else
                GiveFromEmote(giver, CoinClassId, coins);
        }
    }
}
