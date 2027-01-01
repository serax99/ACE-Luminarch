using System;
using System.Globalization;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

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

        [CommandHandler("aug", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Shows your augmentations, and what the next ones cost.", "\nIf the server takes no gems for them: [name] [1 to 100] raises one.")]
        [CommandHandler("augs", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Shows your augmentations, and what the next ones cost.", "\nIf the server takes no gems for them: [name] [1 to 100] raises one.")]
        public static void HandleAug(Session session, params string[] parameters)
        {
            var player = session.Player;
            var luminance = (Int128)(player.AvailableLuminance ?? 0) + player.GetBanked(Bank.Luminance);
            var enabled = PropertyManager.GetBool("aug_command").Item;

            if (parameters.Length == 0)
            {
                var gems = PropertyManager.GetBool("aug_gems").Item;
                var radiance = player.GetBanked(Bank.Radiance);
                var lines = Augments.All.Select(a => $"{a} {player.GetAugments(a):N0}: {Describe(a)}. {(enabled && player.GetAugmentPrice(a, 1) is { } next ? $"Next: {Player.Describe(next)}" : "Can't be raised")}{(gems ? DescribeCarried(player, a) : "")}");

                Tell(session, $"You have {luminance:N0} luminance{(radiance > 0 ? $" and {radiance:N0} Radiance" : "")}. Your augmentations:\n{string.Join('\n', lines)}\n{(gems ? "Use a gem to raise one. There are gems for 1, 10, 50 and 100 levels." : "To raise them, type for example /aug war 10.")}");
                return;
            }

            if (!enabled)
            {
                Tell(session, "Raising augmentations is turned off on this server.");
                return;
            }

            if (PropertyManager.GetBool("aug_gems").Item)
            {
                Tell(session, "Use a gem to raise an augmentation. It shows what that costs, and asks first. Type /aug to see all of yours.");
                return;
            }

            var amount = 1;

            if (Augments.Find(parameters[0]) is not Augment augment || parameters.Length > 2 || parameters.Length == 2 && !int.TryParse(parameters[1], out amount) || amount < 1 || amount > MaxAmount)
            {
                Tell(session, $"Type /aug, the name of one from the list, and how many from 1 to {MaxAmount}. For example: /aug war 10");
                return;
            }

            player.AskToRaiseAugment(augment, amount);
        }

        private static string DescribeCarried(Player player, Augment augment)
        {
            var carried = Augments.GemSizes.Select(s => (s.Levels, Count: player.GetNumInventoryItemsOfWCID(Augments.GetGem(augment, s.Levels)))).Where(c => c.Count > 0).Select(c => c.Levels == 1 ? $"{c.Count:N0}" : $"{c.Count:N0} of +{c.Levels}").ToList();

            return carried.Count > 0 ? $". Gems you carry: {string.Join(", ", carried)}" : "";
        }

        [CommandHandler("augadmin", AccessLevel.Admin, CommandHandlerFlag.None, 1, "Shows and changes what augmentations cost and do.",
            "list\n" +
            "<name or all> cost <luminance> | curve <power> | gems <number> | radiance <amount> [after] | max <amount> | effect <multiplier>\n" +
            "The cost is the luminance for the first one. A curve of 1 makes the 100th cost 100 times that, and 1.25 makes it 316 times.\n" +
            "With gems 10, the first 10 take one gem each, the next 10 take two, and so on. With gems 0, it is always one.\n" +
            "With radiance 5 1000, the 1,001st also takes 5 Radiance, the 1,002nd 10, and so on. An effect of 2 makes it twice as strong, and 0 turns it off.")]
        public static void HandleAugAdmin(Session session, params string[] parameters)
        {
            Tell(session, parameters[0].Equals("list", StringComparison.OrdinalIgnoreCase) ? ShowAll() : Change(parameters));
        }

        private static string ShowAll()
        {
            return string.Join('\n', Augments.All.Select(a => Augments.GetTerms(a)).Select(t => t == null ? "Can't be read at the moment." : $"{t.Name}: cost {t.Cost:N0}, curve {t.Curve.ToString(CultureInfo.InvariantCulture)}, gems {t.GemStep:N0}, radiance {t.Radiance:N0} after {t.RadianceFrom:N0}, max {t.Max:N0}, effect {t.Effect.ToString(CultureInfo.InvariantCulture)}"));
        }

        private static string Change(string[] parameters)
        {
            var found = parameters[0].Equals("all", StringComparison.OrdinalIgnoreCase) ? Augments.All : Augments.Find(parameters[0]) is Augment one ? [one] : [];

            if (found.Length == 0 || parameters.Length != 3 && !(parameters.Length == 4 && parameters[1].Equals("radiance", StringComparison.OrdinalIgnoreCase)))
                return "That didn't work. See /acehelp augadmin.";

            var value = parameters[2];

            foreach (var augment in found)
            {
                var terms = Augments.GetTerms(augment);
                long luminance = 0;
                var from = 0;

                if (terms == null)
                    return "The augmentations can't be read at the moment.";

                switch (parameters[1].ToLowerInvariant())
                {
                    case "cost" when value == "0" || Bank.TryParseAmount(value, out luminance):
                        terms = terms with { Cost = luminance };
                        break;
                    case "curve" when double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var curve) && curve is >= 0 and <= Augments.HighestCurve:
                        terms = terms with { Curve = curve };
                        break;
                    case "radiance" when (value == "0" || Bank.TryParseAmount(value, out luminance)) && (parameters.Length == 3 || int.TryParse(parameters[3], out from) && from >= 0):
                        terms = terms with { Radiance = luminance, RadianceFrom = parameters.Length == 3 ? terms.RadianceFrom : from };
                        break;
                    case "gems" when int.TryParse(value, out var gems) && gems >= 0:
                        terms = terms with { GemStep = gems };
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
