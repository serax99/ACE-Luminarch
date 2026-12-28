using System;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.Web;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: quest bonus. See Luminarch/QUEST-BONUS.md
    /// </summary>
    public static class QuestBonusCommands
    {
        private const int MaxListed = 50;

        [CommandHandler("qb", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0,
            "Shows the quest bonus of your account.",
            "[list [text] | quest <text> | loc]\nlist: shows the quests you started, or only those with the text in their name.\nquest: shows the steps of a quest, and which of them you have.\nloc: shows the steps in the dungeon you are in, or around you.")]
        public static void HandleQb(Session session, params string[] parameters)
        {
            var player = session.Player;
            var quests = QuestBonus.GetCounted(player);

            if (quests == null)
            {
                Tell(session, "Your quest bonus can't be read at the moment.");
                return;
            }

            var action = parameters.FirstOrDefault()?.ToLowerInvariant();
            var text = string.Join(' ', parameters.Skip(1)).Trim();

            if (QuestBonus.List is { } points)
            {
                HandleQb(session, points, action, text);
                return;
            }

            if (action == "list")
            {
                var found = quests.Where(q => q.Quest.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
                var lines = found.Take(MaxListed).Select(q => q.Completed ? q.Quest : $"{q.Quest} (not completed yet)");

                Tell(session, $"Quests found: {found.Count:N0}\n{string.Join('\n', lines)}" + (found.Count > MaxListed ? $"\nOnly the first {MaxListed} are shown. Use /qb list <text> to find others." : ""));
                return;
            }

            QuestBonus.Refresh(player);

            Tell(session, $"Your account has a quest bonus of {player.QuestBonusPoints:N0}: {quests.Count:N0} quests received, and {quests.Count(q => q.Completed):N0} of them completed.");

            Tell(session, PropertyManager.GetBool("quest_bonus_enabled").Item
                ? $"All your characters earn {QuestBonus.Percent(player.GetQuestBonusModifier())} more experience and luminance."
                : "The quest bonus is turned off on this server.");
        }

        private static void HandleQb(Session session, QuestPoints points, string action, string text)
        {
            var player = session.Player;
            var named = points.Quests.Where(q => q.Name != "").ToList();

            if (action == "quest" && text != "")
            {
                var matches = named.Where(q => q.Name.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
                var quest = matches.FirstOrDefault(q => q.Name.Equals(text, StringComparison.OrdinalIgnoreCase)) ?? (matches.Count == 1 ? matches[0] : null);

                if (quest == null)
                {
                    Tell(session, matches.Count == 0 ? $"No quest has {text} in its name." : $"Which one?\n{string.Join('\n', matches.Take(MaxListed).Select(q => q.Name))}");
                    return;
                }

                if (QuestBonus.GetProgress(player, quest) is not { } progress)
                    return;

                var steps = quest.Steps.Where(s => s.Worth > 0).Select(s => $"{(progress.Done.Contains(s) ? "[x]" : "[  ]")} {s.Title}: {s.Worth}");

                if (quest.Completion)
                    steps = steps.Append($"{(progress.Finished ? "[x]" : "[  ]")} Finish the quest: {quest.CompletionWorth}");

                Tell(session, $"{quest.Name}: {progress.Points} of {quest.Worth} points{(progress.Finished ? ", finished" : "")}\n{string.Join('\n', steps)}");
                return;
            }

            if (action is "loc" or "here" or "dungeon")
            {
                ShowHere(session, points);
                return;
            }

            var started = named.Select(q => (Quest: q, Progress: QuestBonus.GetProgress(player, q))).Where(q => q.Progress is { Points: > 0 } or { Finished: true }).ToList();

            if (action == "list")
            {
                var found = started.Where(q => q.Quest.Name.Contains(text, StringComparison.OrdinalIgnoreCase)).OrderBy(q => q.Progress.Value.Finished).ToList();
                var lines = found.Take(MaxListed).Select(q => $"{q.Quest.Name}: {q.Progress.Value.Points} of {q.Quest.Worth}{(q.Progress.Value.Finished ? ", finished" : "")}");

                Tell(session, $"Quests found: {found.Count:N0}\n{string.Join('\n', lines)}" + (found.Count > MaxListed ? $"\nOnly the first {MaxListed} are shown. Use /qb list <text> to find others." : ""));
                return;
            }

            QuestBonus.Refresh(player);

            Tell(session, $"Your account has {player.QuestBonusPoints:N0} of {points.Total:N0} quest points. Of {named.Count:N0} quests, you started {started.Count:N0} and finished {started.Count(q => q.Progress.Value.Finished):N0}.");

            Tell(session, PropertyManager.GetBool("quest_bonus_enabled").Item
                ? $"All your characters earn {QuestBonus.Percent(player.GetQuestBonusModifier())} more experience and luminance."
                : "The quest bonus is turned off on this server.");
        }

        /// <summary>
        /// The steps of all quests in the dungeon that the player is in, or around the player
        /// </summary>
        private static void ShowHere(Session session, QuestPoints points)
        {
            var player = session.Player;
            var loading = WorldPlacesLoader.Start();

            if (!loading.IsCompletedSuccessfully)
            {
                Tell(session, "The server is still finding out where everything is. Try again in a minute.");
                return;
            }

            if (player.CurrentLandblock?.HasOwnInstances == true)
            {
                Tell(session, "This is a changed copy of the place, and only the original is known.");
                return;
            }

            var places = loading.Result.ByPlace;
            var (block, indoors) = ((ushort)(player.Location.Cell >> 16), (player.Location.Cell & 0xFFFF) >= 0x100);
            var isDungeon = places.IsDungeon(block, indoors);
            var where = isDungeon ? $"in {places.GetDungeonName(block) ?? "this dungeon"}" : "around you";

            // the list can have changed since the places were found
            var quests = places.Get(block, indoors).Select(h => (h.Hint, Step: points.Find(h.Id))).Where(h => h.Step is { Worth: > 0 } && h.Step.Quest.Name != "").GroupBy(h => h.Step.Quest)
                .Select(g => (Quest: g.Key, Here: g.ToList(), Progress: QuestBonus.GetProgress(player, g.Key))).Where(q => q.Progress.HasValue)
                .Select(q => (q.Quest, q.Here, Progress: q.Progress.Value, Open: q.Here.Where(h => !q.Progress.Value.Done.Contains(h.Step)).Sum(h => h.Step.Worth))).OrderBy(q => q.Open == 0).ThenBy(q => q.Quest.Name).ToList();

            if (quests.Count == 0)
            {
                Tell(session, $"There are no known quest points {where}.");
                return;
            }

            var lines = quests.SelectMany(q => q.Here.Select(h => $"   {(q.Progress.Done.Contains(h.Step) ? "[x]" : "[  ]")} {h.Step.Title}: {h.Step.Worth}{(h.Hint == "" ? "" : $" ({h.Hint})")}")
                .Prepend($"{q.Quest.Name}: {q.Progress.Points} of {q.Quest.Worth} points{(q.Progress.Finished ? ", finished" : "")}")).ToList();

            Tell(session, $"Quest points {where}: {quests.Sum(q => q.Open):N0} of {quests.Sum(q => q.Here.Sum(h => h.Step.Worth)):N0} left, in {quests.Count:N0} {(quests.Count == 1 ? "quest" : "quests")}\n{string.Join('\n', lines.Take(MaxListed))}"
                + (lines.Count > MaxListed ? $"\nOnly the first {MaxListed} lines are shown. Use /qb quest <name> to see all of a quest." : ""));
        }

        [CommandHandler("questbonus", AccessLevel.Admin, CommandHandlerFlag.None, 1,
            "Manages which quests give a quest bonus.",
            "reload | check | unlisted | excluded | exclude <quest> | include <quest>\nreload: reads the list of points again.\ncheck: compares it with the world.\nunlisted: shows flags that players received and that aren't on it.\nEnd the name with * for all quests that start with it. Excluded quests are still recorded.")]
        public static void HandleQuestBonus(Session session, params string[] parameters)
        {
            var quest = string.Join(' ', parameters.Skip(1)).Trim();
            var action = parameters[0].ToLowerInvariant();

            if (action == "reload")
            {
                var error = QuestBonus.LoadList();
                Tell(session, error != null ? $"The list has a mistake, so the old one is still used. {error}"
                    : QuestBonus.List == null ? $"There is no {QuestPoints.FileName}, so each quest flag gives up to 2 points."
                    : $"Loaded {QuestBonus.List.Steps.Count:N0} steps, worth {QuestBonus.List.Total:N0} points.");
            }
            else if (action == "check" && QuestBonus.List != null)
            {
                var problems = QuestTurnIn.Check(QuestBonus.List);
                Tell(session, problems.Count == 0 ? "The list fits the world." : $"Problems: {problems.Count:N0}\n{string.Join('\n', problems.Take(MaxListed))}");
            }
            else if (action == "unlisted")
                Tell(session, QuestBonus.Unlisted.Any() ? $"Received since the server started, but not on the list:\n{string.Join('\n', QuestBonus.Unlisted.Take(MaxListed))}" : "Nothing was received that isn't on the list.");
            else if (action == "excluded")
            {
                var names = QuestBonus.GetExcluded();
                Tell(session, names.Count == 0 ? "No quests are excluded." : $"Excluded from the quest bonus:\n{string.Join('\n', names)}");
            }
            else if (action is not ("exclude" or "include") || quest.Length is 0 or > 255 || quest == "*")
                Tell(session, "Use /questbonus reload, check, unlisted, excluded, exclude <quest>, or include <quest>.");
            else if (QuestBonus.SetExcluded(quest, action == "exclude"))
                Tell(session, action == "exclude" ? $"{quest} gives no quest bonus now." : $"{quest} is no longer excluded.");
            else
                Tell(session, action == "exclude" ? $"{quest} was excluded already." : $"{quest} isn't on the list. See /questbonus excluded.");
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
