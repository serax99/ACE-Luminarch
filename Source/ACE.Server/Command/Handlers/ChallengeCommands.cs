using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: Proving Grounds. See Luminarch/PROVING-GROUNDS.md
    /// </summary>
    public static class ChallengeCommands
    {
        private const int Shown = 20;
        private const int MaxCount = 30;
        private const int MaxWaves = 200;
        private const int MaxSpawns = 100;

        [CommandHandler("pg", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0, "The Proving Grounds: challenges for one player, with rankings.",
            "[start <name> | leave | top <name> [season]]\nWithout anything after it, /pg shows the challenges and your best scores.")]
        public static void HandlePg(Session session, params string[] parameters)
        {
            var player = session.Player;
            var challenge = parameters.Length > 1 ? Challenges.Find(parameters[1], true) : null;

            switch (parameters.FirstOrDefault()?.ToLowerInvariant())
            {
                case null:
                    List(session);
                    break;

                case "start" when challenge != null && parameters.Length == 2:
                    if (PropertyManager.GetBool("challenge_command").Item)
                        Challenges.Start(player, challenge, player.Location);
                    else
                        Tell(session, "On this server, challenges are started at their portals.");
                    break;

                case "leave":
                    if (Challenges.IsIn(player) && VariationRuns.Get(player.Location.VariationOrNormal) is VariationRun run && !player.Teleporting && !player.IsInDeathProcess)
                        player.Teleport(run.Exit);
                    else
                        Tell(session, "You are not in a challenge.");
                    break;

                case "top" when challenge != null && parameters.Length <= 3:
                    var season = challenge.Season;

                    if (parameters.Length == 3 && (!int.TryParse(parameters[2], out season) || season < 1 || season > challenge.Season))
                        Tell(session, $"The seasons of {challenge.Title} are 1 to {challenge.Season:N0}.");
                    else
                        ShowRanking(session, challenge, season);
                    break;

                case "start" or "top":
                    Tell(session, "Which challenge? Type /pg to see their names.");
                    break;

                default:
                    Tell(session, "Type /pg, /pg start <name>, /pg leave or /pg top <name>.");
                    break;
            }
        }

        private static void List(Session session)
        {
            var enabled = Challenges.GetAll().Where(c => c.Enabled).ToList();

            if (enabled.Count == 0)
            {
                Tell(session, "The Proving Grounds are closed at the moment.");
                return;
            }

            var lines = enabled.Select(c =>
            {
                var ranking = Challenges.GetRanking(c, c.Season);
                var own = ranking.FindIndex(s => s.CharacterId == session.Player.Guid.Full);

                return $"{c.Name}: {c.Title} ({c.Type.ToString().ToLowerInvariant()}){(c.MinLevel > 1 ? $", from level {c.MinLevel:N0}" : "")}. " +
                    (ranking.Count == 0 ? "No scores yet." : $"Best: {Challenge.Format(c.Type, ranking[0].Score)} by {ranking[0].CharacterName}. ") +
                    (own >= 0 ? $"You: {Challenge.Format(c.Type, ranking[own].Score)}, number {own + 1:N0}." : "");
            });

            Tell(session, $"The Proving Grounds. Nothing is lost by dying there, but monsters give no experience or loot.\n{string.Join('\n', lines)}\nType /pg start <name> to begin, or /pg top <name> for the ranking.");
        }

        private static void ShowRanking(Session session, Challenge challenge, int season)
        {
            var ranking = Challenges.GetRanking(challenge, season);
            var lines = ranking.Take(Shown).Select((s, i) => Line(s, i)).ToList();
            var own = ranking.FindIndex(s => s.CharacterId == session.Player.Guid.Full);

            if (own >= Shown)
                lines.Add(Line(ranking[own], own));

            Tell(session, $"{challenge.Title}, season {season:N0}:\n{(lines.Count == 0 ? "No scores yet." : string.Join('\n', lines))}");

            string Line(ChallengeScoreRow s, int i) => $"{i + 1:N0}. {s.CharacterName} (level {s.Level:N0}): {Challenge.Format(challenge.Type, s.Score)}{(challenge.Type == ChallengeType.Wave ? $" in {Challenge.FormatTime(s.Time)}" : "")}";
        }

        private const string AdminUsage = "Use /pgadmin:\n" +
            "list | <name>: shows what is set up\n" +
            "add <name> <damage|defense|wave|speed>: makes a challenge. Players arrive where you stand\n" +
            "<name> spawn <wcid> [count] [wave]: something appears where you stand\n" +
            "<name> clear [wave]: removes what appears\n" +
            "<name> title <text> | seconds <number> | growth <percent> | level <number> | entrance\n" +
            "<name> portal | portal off: the portal you last examined starts it. Players return to where you stand now\n" +
            "<name> on | off\n" +
            "<name> season: starts a new season with an empty ranking\n" +
            "<name> erase <character>: removes a score of this season\n" +
            "<name> remove <name>: removes the challenge with all its scores";

        [CommandHandler("pgadmin", AccessLevel.Developer, CommandHandlerFlag.RequiresWorld, 0, "Sets up the challenges of the Proving Grounds.", "[list | add | <name> ...]\nType /pgadmin alone to see all commands.")]
        public static void HandlePgAdmin(Session session, params string[] parameters)
        {
            var player = session.Player;

            if (parameters.Length == 0)
            {
                Tell(session, AdminUsage);
                return;
            }

            if (parameters.Length == 1 && parameters[0].Equals("list", StringComparison.OrdinalIgnoreCase))
            {
                var all = Challenges.GetAll();
                Tell(session, all.Count == 0 ? "There are no challenges yet." : string.Join('\n', all.Select(c => $"{c.Name}: {c.Title} ({c.Type.ToString().ToLowerInvariant()}), {(c.Enabled ? "on" : "off")}")));
                return;
            }

            if (parameters[0].Equals("add", StringComparison.OrdinalIgnoreCase))
            {
                if (parameters.Length != 3 || !Regex.IsMatch(parameters[1], "^[A-Za-z][A-Za-z0-9-]{1,31}$") || parameters[1].ToLowerInvariant() is "add" or "list"
                    || !Enum.TryParse<ChallengeType>(parameters[2], true, out var type) || !Enum.IsDefined(type) || char.IsDigit(parameters[2][0]))
                    Tell(session, "Type /pgadmin add <name> <damage|defense|wave|speed>. The name is one word, with letters, digits and hyphens.");
                else if (Challenges.GetAll().Any(c => c.Name.Equals(parameters[1], StringComparison.OrdinalIgnoreCase)))
                    Tell(session, $"There is a challenge {parameters[1]} already.");
                else if (CanUsePlace(session))
                {
                    var seconds = type switch { ChallengeType.Damage => 60, ChallengeType.Defense => 15, ChallengeType.Wave => 300, _ => 1800 };
                    var made = new Challenge(parameters[1].ToLowerInvariant(), type, parameters[1], false, 1, new Position(player.Location), seconds, type == ChallengeType.Defense ? 0.1 : 0, 1, null, null);

                    Challenges.Save(made);
                    Show(session, made);
                }
                return;
            }

            // in full, so that nobody changes the wrong one
            var challenge = Challenges.GetAll().FirstOrDefault(c => c.Name.Equals(parameters[0], StringComparison.OrdinalIgnoreCase));

            if (challenge == null)
            {
                Tell(session, $"There is no challenge {parameters[0]}. Type /pgadmin list, or /pgadmin for all commands.");
                return;
            }

            if (parameters.Length == 1)
            {
                Show(session, challenge);
                return;
            }

            var value = string.Join(' ', parameters.Skip(2));
            var isNumber = int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number);
            Challenge changed = null;

            switch (parameters[1].ToLowerInvariant())
            {
                case "spawn":
                    Spawn(session, challenge, parameters);
                    return;

                case "clear" when value == "" || isNumber:
                    Show(session, Challenges.RemoveSpawns(challenge, value == "" ? null : number));
                    return;

                case "title" when value.Length is > 0 and <= 100:
                    changed = challenge with { Title = value };
                    break;

                case "seconds" when isNumber && number is >= 5 and <= 86400:
                    changed = challenge with { Seconds = number };
                    break;

                case "growth" when challenge.Type == ChallengeType.Defense && isNumber && number is >= 1 and <= 1000:
                    changed = challenge with { Growth = number / 100.0 };
                    break;

                case "level" when isNumber && number >= 1:
                    changed = challenge with { MinLevel = number };
                    break;

                case "entrance" when value == "":
                    if (!CanUsePlace(session))
                        return;

                    changed = challenge with { Entrance = new Position(player.Location) };
                    break;

                case "portal" when value == "off":
                    changed = challenge with { PortalGuid = null, PortalExit = null };
                    break;

                case "portal" when value == "":
                    changed = LinkPortal(session, challenge);

                    if (changed == null)
                        return;
                    break;

                case "on" when value == "":
                    if (challenge.GetProblem() is string problem)
                    {
                        Tell(session, $"{challenge.Name} isn't ready: {problem}.");
                        return;
                    }

                    changed = challenge with { Enabled = true };
                    break;

                case "off" when value == "":
                    changed = challenge with { Enabled = false };
                    break;

                case "season" when value == "":
                    changed = challenge with { Season = challenge.Season + 1 };
                    break;

                case "erase" when value != "":
                    var score = Challenges.GetRanking(challenge, challenge.Season).FirstOrDefault(s => s.CharacterName.TrimStart('+').Equals(value.TrimStart('+'), StringComparison.OrdinalIgnoreCase));

                    if (score != null)
                        Challenges.RemoveScore(score);

                    Tell(session, score != null ? $"The score of {score.CharacterName} is removed." : $"{value} has no score in this season.");
                    return;

                case "remove" when value.Equals(challenge.Name, StringComparison.OrdinalIgnoreCase):
                    Challenges.Remove(challenge);
                    Tell(session, $"{challenge.Name} is removed, with all its scores.");
                    return;

                case "remove":
                    Tell(session, $"This also removes all scores of all seasons. If you are sure, type /pgadmin {challenge.Name} remove {challenge.Name}");
                    return;
            }

            if (changed == null)
            {
                Tell(session, "That didn't work. Type /pgadmin for all commands.");
                return;
            }

            Challenges.Save(changed);
            Show(session, changed);
        }

        private static bool CanUsePlace(Session session)
        {
            if (session.Player.Location.VariationOrNormal >= Position.NormalWorld)
                return true;

            Tell(session, "This is a private run, which will be gone. Do this in the normal world or in a variation.");
            return false;
        }

        private static void Spawn(Session session, Challenge challenge, string[] parameters)
        {
            var count = 1;
            var wave = 1;

            if (parameters.Length is < 3 or > 5 || !uint.TryParse(parameters[2], out var wcid) || parameters.Length > 3 && !int.TryParse(parameters[3], out count) || parameters.Length > 4 && !int.TryParse(parameters[4], out wave)
                || count is < 1 or > MaxCount || wave is < 1 or > MaxWaves || wave > 1 && challenge.Type != ChallengeType.Wave)
            {
                Tell(session, $"Type /pgadmin {challenge.Name} spawn <wcid> [1 to {MaxCount}]{(challenge.Type == ChallengeType.Wave ? $" [wave, 1 to {MaxWaves}]" : "")}");
                return;
            }

            var weenie = DatabaseManager.World.GetCachedWeenie(wcid);
            var isCreature = weenie?.WeenieType is WeenieType.Creature or WeenieType.Cow or WeenieType.Vendor;

            if (weenie == null)
                Tell(session, $"There is nothing with the number {wcid}.");
            else if (!isCreature && challenge.Type != ChallengeType.Speed)
                Tell(session, $"{Player.GetItemName(wcid)} isn't a monster. Only a speed challenge can have something else as its goal.");
            else if (weenie.WeenieType is WeenieType.Chest or WeenieType.Portal)
                Tell(session, "A chest or a portal can't be the goal.");
            else if (challenge.Spawns.Where(s => s.Wave == wave).Sum(s => s.Count) + count > MaxSpawns)
                Tell(session, $"No more than {MaxSpawns} can appear at once.");
            else if (session.Player.Location.VariationOrNormal != challenge.Entrance.VariationOrNormal)
                Tell(session, "Do this in the same variation as the entrance.");
            else
                Show(session, Challenges.AddSpawn(challenge, new ChallengeSpawn(wave, wcid, count, new Position(session.Player.Location))));
        }

        private static Challenge LinkPortal(Session session, Challenge challenge)
        {
            if (!CanUsePlace(session))
                return null;

            if (CommandHandlerHelper.GetLastAppraisedObject(session) is not Portal portal || portal is HousePortal || !portal.Guid.IsStatic() || VariationGuids.IsTemporary(portal.Guid))
            {
                Tell(session, "Examine a portal first that is placed in the normal world.");
                return null;
            }

            if (Challenges.GetAll().FirstOrDefault(c => c.PortalGuid == portal.Guid.Full && c.Name != challenge.Name) is Challenge other)
            {
                Tell(session, $"This portal leads to {other.Name} already.");
                return null;
            }

            // otherwise they would step into it again at once
            if (session.Player.Location.InSameVariation(portal.Location) && session.Player.Location.DistanceTo(portal.Location) < 4)
            {
                Tell(session, "Players will return to where you stand. Step back a little from the portal first.");
                return null;
            }

            return challenge with { PortalGuid = portal.Guid.Full, PortalExit = new Position(session.Player.Location) };
        }

        private static void Show(Session session, Challenge c)
        {
            var spawns = c.Spawns.OrderBy(s => s.Wave).Select(s => $"\n{(c.Type == ChallengeType.Wave ? $"Wave {s.Wave}: " : "Appears: ")}{s.Count} x {Player.GetItemName(s.WeenieClassId)} ({s.WeenieClassId})");
            var seconds = c.Type switch { ChallengeType.Defense => "seconds between increases", ChallengeType.Wave => "seconds for each wave", _ => "seconds" };

            Tell(session, $"{c.Name}: {c.Title} ({c.Type.ToString().ToLowerInvariant()}), {(c.Enabled ? "on" : "off")}, season {c.Season:N0}, {c.Seconds:N0} {seconds}" +
                $"{(c.Type == ChallengeType.Defense ? $" of {c.Growth:P0}" : "")}, from level {c.MinLevel:N0}, {(c.PortalGuid is uint guid ? $"portal 0x{guid:X8}" : "no portal")}" +
                $"{string.Concat(spawns)}{(c.GetProblem() is string problem ? $"\nNot ready: {problem}." : "")}");
        }

        private static void Tell(Session session, string message) => VariationEditing.Tell(session, message);
    }
}
