using System;
using System.Globalization;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: augmentations. See Luminarch/AUGMENTATIONS.md
    /// </summary>
    public static class AugmentCommands
    {
        private const int MaxAmount = 100;

        private static string Describe(Augment augment) => augment switch
        {
            Augment.Creature => "stronger creature spells on yourself and against enemies",
            Augment.Item => "stronger item spells on your gear and yourself",
            Augment.Life => "stronger life spells on yourself, heals and drains",
            Augment.War => "more damage with war spells",
            Augment.Void => "more damage with void spells",
            Augment.Melee => "more damage with melee weapons",
            Augment.Missile => "more damage with missile weapons",
            Augment.Summon => "stronger summoned creatures",
            Augment.MeleeDefense => "better defense against melee",
            Augment.MissileDefense => "better defense against missiles",
            Augment.MagicDefense => "better defense against magic",
            Augment.Duration => "your spells last longer",
            Augment.Specialize => "more credits for specialized skills",
            _ => "",
        };

        [CommandHandler("aug", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Shows your luminance augmentations, and buys more of them.", "[name] [1 to 100]\nWithout anything after it, /aug shows what you have and what each costs.")]
        [CommandHandler("augs", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Shows your luminance augmentations, and buys more of them.", "[name] [1 to 100]\nWithout anything after it, /augs shows what you have and what each costs.")]
        public static void HandleAug(Session session, params string[] parameters)
        {
            var player = session.Player;
            var luminance = (Int128)(player.AvailableLuminance ?? 0) + player.GetBanked(Bank.Luminance);
            var enabled = PropertyManager.GetBool("aug_command").Item;

            if (parameters.Length == 0)
            {
                var lines = Augments.All.Select(a => $"{a} {player.GetAugments(a):N0}: {Describe(a)}. {(enabled && Augments.GetPrice(Augments.GetTerms(a), player.GetAugments(a), 1) is long next ? $"Next: {next:N0}" : "Can't be raised")}");

                Tell(session, $"You have {luminance:N0} luminance, with you and in the bank. Your augmentations:\n{string.Join('\n', lines)}\nType /aug war 10 to buy 10 War augmentations.");
                return;
            }

            if (!enabled)
            {
                Tell(session, "Buying augmentations is turned off on this server.");
                return;
            }

            var amount = 1;

            if (Augments.Find(parameters[0]) is not Augment augment || parameters.Length > 2 || parameters.Length == 2 && !int.TryParse(parameters[1], out amount) || amount < 1 || amount > MaxAmount)
            {
                Tell(session, $"Type /aug, the name of one from the list, and how many from 1 to {MaxAmount}. For example: /aug war 10");
                return;
            }

            if (Augments.GetPrice(Augments.GetTerms(augment), player.GetAugments(augment), amount) is not long price)
                Tell(session, $"You can't have that many {augment} augmentations.");
            else if (price > luminance)
                Tell(session, $"{amount:N0} {augment} cost {price:N0} luminance. You have {luminance:N0}, with you and in the bank.");
            else if (!player.ConfirmationManager.EnqueueSend(new Confirmation_Custom(player.Guid, () => player.BuyAugments(augment, amount, price)), $"Do you want to buy {amount:N0} {augment} augmentations for {price:N0} luminance?"))
                player.SendWeenieError(WeenieError.ConfirmationInProgress);
        }

        [CommandHandler("augadmin", AccessLevel.Admin, CommandHandlerFlag.None, 1, "Shows and changes what luminance augmentations cost and do.",
            "list\n" +
            "<name or all> cost <luminance> | step <luminance> | max <amount> | effect <multiplier>\n" +
            "The first one costs the cost, and each one after that costs a step more. An effect of 2 makes it twice as strong, and 0 turns it off.")]
        public static void HandleAugAdmin(Session session, params string[] parameters)
        {
            Tell(session, parameters[0].Equals("list", StringComparison.OrdinalIgnoreCase) ? ShowAll() : Change(parameters));
        }

        private static string ShowAll()
        {
            return string.Join('\n', Augments.All.Select(a => Augments.GetTerms(a)).Select(t => t == null ? "Can't be read at the moment." : $"{t.Name}: cost {t.Cost:N0}, step {t.Step:N0}, max {t.Max:N0}, effect {t.Effect.ToString(CultureInfo.InvariantCulture)}"));
        }

        private static string Change(string[] parameters)
        {
            var found = parameters[0].Equals("all", StringComparison.OrdinalIgnoreCase) ? Augments.All : Augments.Find(parameters[0]) is Augment one ? [one] : [];

            if (found.Length == 0 || parameters.Length != 3)
                return "That didn't work. See /acehelp augadmin.";

            var value = parameters[2];

            foreach (var augment in found)
            {
                var terms = Augments.GetTerms(augment);
                long luminance = 0;

                if (terms == null)
                    return "The augmentations can't be read at the moment.";

                switch (parameters[1].ToLowerInvariant())
                {
                    case "cost" when value == "0" || Bank.TryParseAmount(value, out luminance):
                        terms = terms with { Cost = luminance };
                        break;
                    case "step" when value == "0" || Bank.TryParseAmount(value, out luminance):
                        terms = terms with { Step = luminance };
                        break;
                    case "max" when int.TryParse(value, out var max) && max is >= 0 and <= Augments.HighestMax:
                        terms = terms with { Max = max };
                        break;
                    case "effect" when double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var effect) && effect is >= 0 and <= Augments.HighestEffect:
                        terms = terms with { Effect = effect };
                        break;
                    default:
                        return "That didn't work. See /acehelp augadmin.";
                }

                Augments.Save(terms);
            }

            return ShowAll();
        }

        private static void Tell(Session session, string text)
        {
            if (session == null)
                Console.WriteLine(text);
            else
                session.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Broadcast));
        }
    }
}
