using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: enlightenment. See Luminarch/ENLIGHTENMENT.md
    /// </summary>
    public static class EnlightenmentCommands
    {
        [CommandHandler("enl", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Shows what your next enlightenment needs, and starts it if you have that.")]
        [CommandHandler("enlighten", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Shows what your next enlightenment needs, and starts it if you have that.")]
        public static void HandleEnlighten(Session session, params string[] parameters)
        {
            var player = session.Player;
            var next = player.Enlightenment + 1;
            var stage = EnlightenmentStages.Find(EnlightenmentStages.GetAll(), next);

            if (stage == null)
            {
                Tell(session, "Enlightenment isn't possible at the moment.");
                return;
            }

            var needs = player.GetEnlightenmentNeeds(stage, next);
            var text = player.Enlightenment > 0 ? $"You have been enlightened {player.Enlightenment:N0} times, for {player.GetEnlightenmentModifier() - 1:P0} more experience and luminance.\n" : "";

            Tell(session, $"{text}Your {EnlightenmentStages.Ordinal(next)} enlightenment needs:" + string.Concat(needs.Select(n => $"\n{(n.Met ? "[done]" : "[missing]")} {n.Text}")));

            if (needs.Any(n => !n.Met))
                return;

            var problem = player.GetEnlightenmentProblem();

            if (problem != null)
            {
                Tell(session, problem);
                return;
            }

            var question = $"Do you want your {EnlightenmentStages.Ordinal(next)} enlightenment? You return to level 1, and your skills are reset. The experience spent on skills is lost. You keep unspent experience, attributes, augmentations and auras. You will be taken to your lifestone.";

            if (!player.ConfirmationManager.EnqueueSend(new Confirmation_Custom(player.Guid, () => player.StartEnlightenment(stage, next)), question))
                player.SendWeenieError(WeenieError.ConfirmationInProgress);
        }

        [CommandHandler("enladmin", AccessLevel.Admin, CommandHandlerFlag.None, 1, "Chooses what enlightenments need.",
            "stages\n" +
            "stage <first> luminance <amount> | item <weenie class id> [minus] | item none | quest <name> | quest none | auras on | auras off | society on | society off\n" +
            "remove <first>\n" +
            "A stage is for all enlightenments from the first one on, until the next stage starts. A new stage starts as a copy of the one before it.")]
        public static void HandleEnlightenAdmin(Session session, params string[] parameters)
        {
            Tell(session, parameters[0].ToLowerInvariant() switch
            {
                "stages" => ShowStages(),
                "stage" => ChangeStage(parameters),
                "remove" => RemoveStage(parameters),
                _ => "Unknown action. See /acehelp enladmin.",
            });
        }

        private static string ShowStages() => string.Join('\n', EnlightenmentStages.GetAll().Select(Describe));

        private static string Describe(EnlightenmentStage stage)
        {
            var parts = new List<string>();

            if (stage.Luminance > 0)
                parts.Add($"{stage.Luminance:N0} luminance x the enlightenment");
            if (stage.Item != null)
                parts.Add($"{Player.GetItemName(stage.Item.Value)} ({stage.Item}) x the enlightenment{(stage.ItemMinus > 0 ? $" minus {stage.ItemMinus:N0}" : "")}");
            if (stage.Quest != null)
                parts.Add($"quest {stage.Quest}");
            if (stage.Auras)
                parts.Add("all auras");
            if (stage.Society)
                parts.Add("society Master");

            return $"From {stage.First:N0}: {(parts.Count > 0 ? string.Join(", ", parts) : "only the level")}";
        }

        private static string ChangeStage(string[] parameters)
        {
            var stages = EnlightenmentStages.GetAll();

            if (stages.Count == 0)
                return "The stages can't be read at the moment.";
            if (parameters.Length < 4 || !int.TryParse(parameters[1], out var first) || first < 1)
                return "Use /enladmin stage <first> <what> <value>. See /acehelp enladmin.";

            var stage = (EnlightenmentStages.Find(stages, first) ?? stages[0]) with { First = first };
            var value = parameters[3];
            var none = value.Equals("none", StringComparison.OrdinalIgnoreCase);
            var on = value.Equals("on", StringComparison.OrdinalIgnoreCase);
            var isSwitch = on || value.Equals("off", StringComparison.OrdinalIgnoreCase);
            long amount = 0;
            uint wcid = 0;
            var minus = 0;

            switch (parameters[2].ToLowerInvariant())
            {
                case "luminance" when value == "0" || Bank.TryParseAmount(value, out amount):
                    stage = stage with { Luminance = amount };
                    break;
                case "item" when none:
                    stage = stage with { Item = null, ItemMinus = 0 };
                    break;
                case "item" when uint.TryParse(value, out wcid) && (parameters.Length < 5 || int.TryParse(parameters[4], out minus) && minus >= 0):
                    if (DatabaseManager.World.GetCachedWeenie(wcid) == null)
                        return $"There is no weenie {wcid}.";
                    stage = stage with { Item = wcid, ItemMinus = minus };
                    break;
                case "quest":
                    stage = stage with { Quest = none ? null : value };
                    break;
                case "auras" when isSwitch:
                    stage = stage with { Auras = on };
                    break;
                case "society" when isSwitch:
                    stage = stage with { Society = on };
                    break;
                default:
                    return "That didn't work. See /acehelp enladmin.";
            }

            EnlightenmentStages.Save(stage);

            return Describe(stage);
        }

        private static string RemoveStage(string[] parameters)
        {
            if (parameters.Length != 2 || !int.TryParse(parameters[1], out var first) || EnlightenmentStages.GetAll().All(s => s.First != first))
                return "There is no stage with that number.";
            if (first == 1)
                return "The first stage can't be removed.";

            EnlightenmentStages.Remove(first);

            return ShowStages();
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
