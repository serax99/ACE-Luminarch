using System;

using ACE.DatLoader;
using ACE.Entity.Enum;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: level cap. See Luminarch/LEVELS.md
    /// </summary>
    public static class LevelCommands
    {
        [CommandHandler("xp", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "Shows the experience you need for your next level.")]
        public static void HandleXp(Session session, params string[] parameters)
        {
            var player = session.Player;
            var level = player.Level ?? 1;
            var total = player.FullExperience;
            var message = $"You are level {level:N0}, with {total:N0} experience in total and {player.FullAvailableExperience:N0} to spend.";

            if (player.IsMaxLevel)
                message += "\nThis is the highest level.";
            else
            {
                var start = LevelCap.GetExperience(level);
                var end = LevelCap.GetExperience(level + 1);
                var progress = Math.Clamp((double)(total - start) / (double)(end - start), 0, 1);

                message += $"\nYou need {Int128.Max(0, end - total):N0} more for level {level + 1:N0}. You have {progress:P1} of it.";

                var credits = DatManager.PortalDat.XpTable.CharacterLevelSkillCreditList;
                var next = credits.FindIndex(level + 1, c => c > 0);

                if (next > 0)
                    message += $"\nYour next skill credit is at level {next:N0}.";
            }

            session.Network.EnqueueSend(new GameMessageSystemChat(message, ChatMessageType.Broadcast));
        }
    }
}
