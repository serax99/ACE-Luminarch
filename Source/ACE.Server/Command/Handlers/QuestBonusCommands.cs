using System;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;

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
            "[list [text]]\nlist: shows the quests that gave it, or only those with the text in their name.")]
        public static void HandleQb(Session session, params string[] parameters)
        {
            var player = session.Player;
            var quests = QuestBonus.GetCounted(player);

            if (quests == null)
            {
                Tell(session, "Your quest bonus can't be read at the moment.");
                return;
            }

            if (parameters.FirstOrDefault()?.ToLowerInvariant() == "list")
            {
                var text = string.Join(' ', parameters.Skip(1));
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

        [CommandHandler("questbonus", AccessLevel.Admin, CommandHandlerFlag.None, 1,
            "Chooses which quests give no quest bonus.",
            "excluded | exclude <quest> | include <quest>\nEnd the name with * for all quests that start with it. Excluded quests are still recorded.")]
        public static void HandleQuestBonus(Session session, params string[] parameters)
        {
            var quest = string.Join(' ', parameters.Skip(1)).Trim();
            var action = parameters[0].ToLowerInvariant();

            if (action == "excluded")
            {
                var names = QuestBonus.GetExcluded();
                Tell(session, names.Count == 0 ? "No quests are excluded." : $"Excluded from the quest bonus:\n{string.Join('\n', names)}");
            }
            else if (action is not ("exclude" or "include") || quest.Length is 0 or > 255 || quest == "*")
                Tell(session, "Use /questbonus excluded, /questbonus exclude <quest>, or /questbonus include <quest>.");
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
