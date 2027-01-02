using System;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Managers;
using ACE.Server.Network;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: codex. See Luminarch/CODEX.md
    /// </summary>
    public static class CodexCommands
    {
        private const int Shown = 15;

        [CommandHandler("codex", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0,
            "Shows which species your account has defeated, and how much more damage you do to them.",
            "[name | all | chat]\nname: shows the species with this in their name, such as /codex drudge.\nall: shows every species you have met.\nchat: turns the text in the chat when you assess a creature off and on.")]
        public static void Handle(Session session, params string[] parameters)
        {
            var text = string.Join(' ', parameters).Trim();

            if (text.Equals("chat", StringComparison.OrdinalIgnoreCase))
            {
                session.Player.CodexQuiet = !session.Player.CodexQuiet;
                Tell(session, session.Player.CodexQuiet ? "You no longer read about creatures in the chat when you assess them." : "You read about creatures in the chat when you assess them.");
                return;
            }

            var all = Codex.GetAll(session.Player.Character.AccountId);
            var isAll = text.Equals("all", StringComparison.OrdinalIgnoreCase);

            if (text != "" && !isAll)
            {
                var found = all.Where(e => e.Name.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();

                Tell(session, found.Count == 0 ? $"No species has {text} in its name." : string.Join('\n', found.Select(e => Codex.Describe(e) + ".")));
                return;
            }

            var met = all.Where(e => e.Kills > 0).OrderByDescending(e => e.Kills).ToList();

            if (met.Count == 0)
            {
                Tell(session, $"Your codex is empty. Defeat {Codex.Ranks[0].Kills:N0} creatures of a species to do {Codex.Percent(Codex.GetBonus(Codex.Ranks[0]))} more damage to it.");
                return;
            }

            Tell(session, $"Your account has met {met.Count} of {all.Count} species, and has a rank with {met.Count(e => e.Rank != null)}.\n{string.Join('\n', met.Take(isAll ? int.MaxValue : Shown).Select(e => Codex.Describe(e) + "."))}");

            if (!isAll && met.Count > Shown)
                Tell(session, $"Type /codex all for the other {met.Count - Shown}, or /codex and a name.");
        }

        private static void Tell(Session session, string text) => CommandHandlerHelper.WriteOutputInfo(session, text);
    }
}
