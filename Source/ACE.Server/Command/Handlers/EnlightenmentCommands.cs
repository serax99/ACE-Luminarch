using System;
using System.Collections.Generic;
using System.Globalization;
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
            if (PropertyManager.GetBool("enlighten_command").Item)
                session.Player.AskForEnlightenment(false);
            else
                Tell(session, "Enlightenment with this command is turned off on this server.");
        }

        [CommandHandler("enladmin", AccessLevel.Admin, CommandHandlerFlag.None, 1, "Chooses what enlightenments need.",
            "stages\n" +
            "stage <first> luminance <amount> [minus] | radiance <amount> [minus] | item <weenie class id> [minus] [every] | item none | curve <square> [cube] [from] | curve none | points <quest points> | quest <name> | quest none | auras on | auras off | society on | society off\n" +
            "remove <first>\n" +
            "A stage is for all enlightenments from the first one on, until the next stage starts. A new stage starts as a copy of the one before it.\n" +
            "Amounts are times the number of the enlightenment, minus the next number. With an every of 5, an item costs one more only every 5 enlightenments.\n" +
            "With a curve of 0.02 0.0002 150, the nth enlightenment takes 0.02 x n x n items, and after the 150th also 0.0002 x (n - 150) to the power of 3. At least 1.\n" +
            "A change also goes to the later stages that had the same.")]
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

            void Add(string what, int minus) => parts.Add($"{what} x {(minus > 0 ? $"(enlightenment - {minus:N0})" : "enlightenment")}");

            if (stage.Item != null && stage.HasItemCurve)
                parts.Add($"{Player.GetItemName(stage.Item.Value)} ({stage.Item}) on a curve of {stage.ItemSquare.ToString(CultureInfo.InvariantCulture)} {stage.ItemCube.ToString(CultureInfo.InvariantCulture)} {stage.ItemCubeFrom} ({stage.GetItemCount(stage.First):N0} for the {EnlightenmentStages.Ordinal(stage.First)})");
            else if (stage.Item != null)
                Add($"{Player.GetItemName(stage.Item.Value)} ({stage.Item}){(stage.ItemEvery > 1 ? $" for every {stage.ItemEvery:N0}" : "")}", stage.ItemMinus);
            if (stage.Luminance > 0)
                Add($"{stage.Luminance:N0} luminance", stage.LuminanceMinus);
            if (stage.Radiance > 0)
                Add($"{stage.Radiance:N0} {Bank.Radiance}", stage.RadianceMinus);
            if (stage.QuestPoints > 0)
                parts.Add($"{stage.QuestPoints:N0} quest points");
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

            var value = parameters[3];
            var none = value.Equals("none", StringComparison.OrdinalIgnoreCase);
            var on = value.Equals("on", StringComparison.OrdinalIgnoreCase);
            var isSwitch = on || value.Equals("off", StringComparison.OrdinalIgnoreCase);
            var minus = 0;
            var hasMinus = parameters.Length < 5 || int.TryParse(parameters[4], out minus) && minus >= 0;
            var every = 1;
            var hasEvery = parameters.Length < 6 || int.TryParse(parameters[5], out every) && every >= 1;
            List<EnlightenmentStage> changed;
            long amount = 0;

            switch (parameters[2].ToLowerInvariant())
            {
                case "luminance" when hasMinus && (value == "0" || Bank.TryParseAmount(value, out amount)):
                    changed = EnlightenmentStages.Change(stages, first, s => (s.Luminance, s.LuminanceMinus), s => s with { Luminance = amount, LuminanceMinus = minus });
                    break;
                case "radiance" when hasMinus && (value == "0" || Bank.TryParseAmount(value, out amount)):
                    changed = EnlightenmentStages.Change(stages, first, s => (s.Radiance, s.RadianceMinus), s => s with { Radiance = amount, RadianceMinus = minus });
                    break;
                case "points" when value == "0" || Bank.TryParseAmount(value, out amount):
                    changed = EnlightenmentStages.Change(stages, first, s => s.QuestPoints, s => s with { QuestPoints = amount });
                    break;
                case "item" when none:
                    changed = EnlightenmentStages.Change(stages, first, GetItemTerms, s => s with { Item = null, ItemMinus = 0, ItemEvery = 1, ItemSquare = 0, ItemCube = 0, ItemCubeFrom = 0 });
                    break;
                case "item" when hasMinus && hasEvery && uint.TryParse(value, out var wcid):
                    if (DatabaseManager.World.GetCachedWeenie(wcid) == null)
                        return $"There is no weenie {wcid}.";
                    changed = EnlightenmentStages.Change(stages, first, GetItemTerms, s => s with { Item = wcid, ItemMinus = minus, ItemEvery = every, ItemSquare = 0, ItemCube = 0, ItemCubeFrom = 0 });
                    break;
                case "curve" when none:
                    changed = EnlightenmentStages.Change(stages, first, GetItemTerms, s => s with { ItemSquare = 0, ItemCube = 0, ItemCubeFrom = 0 });
                    break;
                case "curve" when TryParseCurve(parameters, out var square, out var cube, out var from):
                    if (EnlightenmentStages.Find(stages, first)?.Item == null)
                        return "Choose the item first, with /enladmin stage <first> item <weenie class id>.";
                    changed = EnlightenmentStages.Change(stages, first, GetItemTerms, s => s with { ItemSquare = square, ItemCube = cube, ItemCubeFrom = from });
                    break;
                case "quest":
                    changed = EnlightenmentStages.Change(stages, first, s => s.Quest, s => s with { Quest = none ? null : value });
                    break;
                case "auras" when isSwitch:
                    changed = EnlightenmentStages.Change(stages, first, s => s.Auras, s => s with { Auras = on });
                    break;
                case "society" when isSwitch:
                    changed = EnlightenmentStages.Change(stages, first, s => s.Society, s => s with { Society = on });
                    break;
                default:
                    return "That didn't work. See /acehelp enladmin.";
            }

            foreach (var stage in changed)
                EnlightenmentStages.Save(stage);

            return Describe(changed[0]) + (changed.Count > 1 ? $"\nThe same change was made to the stages that start with {string.Join(", ", changed.Skip(1).Select(s => s.First))}." : "");
        }

        /// <summary>
        /// All that decides which item an enlightenment costs, and how many
        /// </summary>
        private static (uint?, int, int, double, double, int) GetItemTerms(EnlightenmentStage s) => (s.Item, s.ItemMinus, s.ItemEvery, s.ItemSquare, s.ItemCube, s.ItemCubeFrom);

        private static bool TryParseCurve(string[] parameters, out double square, out double cube, out int from)
        {
            cube = 0;
            from = 0;

            return IsFactor(parameters[3], out square) && (parameters.Length < 5 || IsFactor(parameters[4], out cube)) && (parameters.Length < 6 || int.TryParse(parameters[5], out from) && from >= 0) && square + cube > 0;

            static bool IsFactor(string text, out double factor) => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out factor) && factor is >= 0 and <= 1000;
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
