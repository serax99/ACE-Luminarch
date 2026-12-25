using System;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: attributes. See Luminarch/ATTRIBUTES.md
    /// </summary>
    public static class AttributeCommands
    {
        private const int MaxAmount = 10;

        private sealed record Stat(string Name, Func<Player, uint> Base, Func<Player, int, Int128?> Price, Func<Player, int, bool> Buy, params string[] Aliases);

        private static readonly Stat[] stats =
        [
            Create(PropertyAttribute.Strength),
            Create(PropertyAttribute.Endurance),
            Create(PropertyAttribute.Coordination),
            Create(PropertyAttribute.Quickness),
            Create(PropertyAttribute.Focus),
            Create(PropertyAttribute.Self),
            Create("Health", PropertyAttribute2nd.MaxHealth, "vit", "vitality"),
            Create("Stamina", PropertyAttribute2nd.MaxStamina),
            Create("Mana", PropertyAttribute2nd.MaxMana),
        ];

        private static Stat Create(PropertyAttribute a) => new(a.ToString(), p => p.GetAttributeBase(a), (p, n) => p.GetAttributePrice(a, n), (p, n) => p.BuyAttributeRanks(a, n));

        private static Stat Create(string name, PropertyAttribute2nd v, params string[] aliases) => new(name, p => p.GetVitalBase(v), (p, n) => p.GetVitalPrice(v, n), (p, n) => p.BuyVitalRanks(v, n), aliases);

        /// <summary>
        /// Finds a name by its first three letters or more
        /// </summary>
        public static string FindName(string text) => Find(text)?.Name;

        private static Stat Find(string text)
        {
            return stats.FirstOrDefault(s => text.Length >= 3 && s.Name.StartsWith(text, StringComparison.OrdinalIgnoreCase) || s.Aliases.Contains(text, StringComparer.OrdinalIgnoreCase));
        }

        [CommandHandler("attr", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Raises your attributes, health, stamina and mana, also above what the character window allows.",
            "[str | end | coo | qui | foc | sel | hea | sta | man] [1 to 10]\nWithout anything after it, /attr shows what each of them costs.")]
        public static void HandleAttr(Session session, params string[] parameters)
        {
            var player = session.Player;

            if (!PropertyManager.GetBool("attr_command").Item)
            {
                Tell(session, "Raising attributes with this command is turned off on this server.");
                return;
            }

            if (parameters.Length == 0)
            {
                var lines = stats.Select(s => $"{s.Name} {s.Base(player):N0}: {(s.Price(player, 1) is Int128 one ? $"{one:N0} for 1{(s.Price(player, MaxAmount) is Int128 ten ? $", {ten:N0} for {MaxAmount}" : "")}" : "can't be raised further")}");

                Tell(session, $"You have {player.FullAvailableExperience:N0} experience to spend. This is what more points cost:\n{string.Join("\n", lines)}\nType /attr str 5 to raise Strength by 5.");
                return;
            }

            var amount = 1;

            if (Find(parameters[0]) is not Stat stat || parameters.Length > 2 || parameters.Length == 2 && !int.TryParse(parameters[1], out amount) || amount < 1 || amount > MaxAmount)
            {
                Tell(session, $"Type /attr, one of str, end, coo, qui, foc, sel, hea, sta or man, and how many points from 1 to {MaxAmount}. For example: /attr str 5");
                return;
            }

            if (player.IsInGodMode)
                Tell(session, "You can't do that in god mode, because it would be undone when you leave it.");
            else if (stat.Price(player, amount) is not Int128 price)
                Tell(session, $"{stat.Name} can't be raised that far.");
            else if (price > player.FullAvailableExperience)
                Tell(session, $"Raising {stat.Name} by {amount} costs {price:N0} experience. You have {player.FullAvailableExperience:N0}.");
            else if (stat.Buy(player, amount))
                session.Network.EnqueueSend(new GameMessageSystemChat($"Your base {stat.Name} is now {stat.Base(player):N0}! You spent {price:N0} experience.", ChatMessageType.Advancement));
        }

        private static void Tell(Session session, string text) => session.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));
    }
}
