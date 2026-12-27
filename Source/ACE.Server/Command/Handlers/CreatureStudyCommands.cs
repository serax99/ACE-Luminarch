using System;

using ACE.Entity.Enum;
using ACE.Server.Managers;
using ACE.Server.Network;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: website. What it shows about creatures. See Luminarch/WEBSITE.md
    /// </summary>
    public static class CreatureStudyCommands
    {
        [CommandHandler("creaturestudy", AccessLevel.Admin, CommandHandlerFlag.None, 1, "Shows how many players have assessed a creature, and if the website shows what works against it and where it is.",
            "<name>\n/creaturestudy reveal <name>: shows it now\n/creaturestudy hide <name>: hides it, and players have to assess it again")]
        public static void Handle(Session session, params string[] parameters)
        {
            var action = parameters[0].ToLowerInvariant();
            var isChange = parameters.Length > 1 && (action is "reveal" or "hide");
            var name = string.Join(' ', isChange ? parameters[1..] : parameters).Trim();

            if (isChange && action == "reveal")
                CreatureStudies.Reveal(name);
            else if (isChange)
                CreatureStudies.Hide(name);

            var progress = CreatureStudies.Get(name);

            CommandHandlerHelper.WriteOutputInfo(session, $"{name}: {progress.Count:N0} of {progress.Needed:N0} players have assessed it. What works against it and where it is are {(progress.Revealed ? "shown" : "hidden")} on the website.");
        }
    }
}
