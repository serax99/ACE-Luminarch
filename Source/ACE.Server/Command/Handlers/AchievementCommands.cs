using System;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Managers;
using ACE.Server.Network;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: achievements. See Luminarch/ACHIEVEMENTS.md
    /// </summary>
    public static class AchievementCommands
    {
        [CommandHandler("ach", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0,
            "Shows the achievements of your account.",
            "[name | milestones | claim]\nname: shows all ranks of an achievement. A part of its name is enough, such as /ach quests.\nmilestones: shows all milestones and their rewards.\nclaim: pays the rewards of the milestones you have reached into your bank and vault.")]
        public static void HandleAch(Session session, params string[] parameters)
        {
            if (!Achievements.IsEnabled)
            {
                Tell(session, "There are no achievements on this server.");
                return;
            }

            Achievements.Check(session.Player);

            if (Achievements.GetProgress(session.Player) is not var (points, all) || Achievements.List is not { } list)
            {
                Tell(session, "Your achievements can't be read at the moment.");
                return;
            }

            var text = string.Join(' ', parameters).Trim();

            if (text.Equals("claim", StringComparison.OrdinalIgnoreCase))
            {
                session.Player.ClaimMilestones(t => Tell(session, t));
                return;
            }

            var milestones = Achievements.GetMilestones(session.Player);

            if (text.Equals("milestones", StringComparison.OrdinalIgnoreCase))
            {
                Tell(session, $"Your account has {points:N0} achievement points.\n{string.Join('\n', milestones.Select(m => $"{(m.Reached ? "[x]" : "[  ]")} Milestone {m.Milestone.Number}, {m.Milestone.Points:N0} points: {Achievements.DescribeRewards(m.Milestone)}{(m.Waiting ? " - type /ach claim" : "")}"))}");
                return;
            }

            if (text != "")
            {
                var found = all.Where(p => p.Achievement.Id.Equals(text, StringComparison.OrdinalIgnoreCase)).ToList();

                if (found.Count == 0)
                    found = all.Where(p => p.Achievement.Name.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();

                Tell(session, found.Count == 0 ? $"No achievement has {text} in its name." : string.Join('\n', found.Select(p => DescribeRanks(list, p))));
                return;
            }

            Tell(session, $"Your account has {points:N0} of {list.Total:N0} achievement points.\n{string.Join('\n', all.Select(p => Describe(list, p)))}");

            if (milestones.FirstOrDefault(m => !m.Reached).Milestone is { } next)
                Tell(session, $"Milestone {next.Number} of {milestones.Count} needs {next.Points - points:N0} more points. It gives {Achievements.DescribeRewards(next)}.");
            else if (milestones.Count > 0)
                Tell(session, "Your account has reached all milestones.");

            if (milestones.Any(m => m.Waiting))
                Tell(session, "Rewards wait for you. Type /ach claim to get them.");
        }

        public static string Describe(AchievementList list, Achievements.Progress progress)
        {
            var (achievement, amount, rank, _) = progress;
            var has = $"{achievement.Name}: {(rank > 0 ? list.GetRankName(rank) : "no rank yet")}, {amount:N0}";

            return rank < list.Ranks.Count
                ? $"{has} of {achievement.Levels[rank]:N0} for {list.GetRankName(rank + 1)} (+{achievement.GetPoints(rank + 1):N0} points)"
                : $"{has}. That is the highest rank.";
        }

        private static string DescribeRanks(AchievementList list, Achievements.Progress progress)
        {
            var (achievement, amount, rank, points) = progress;

            return $"{achievement.Name}: {amount:N0} so far, for {points:N0} points\n"
                + string.Join('\n', list.Ranks.Select((name, i) => $"{(i < rank ? "[x]" : "[  ]")} {name}: {achievement.Levels[i]:N0} (+{achievement.GetPoints(i + 1):N0} points)"));
        }

        [CommandHandler("achadmin", AccessLevel.Admin, CommandHandlerFlag.None, 1,
            "Manages the achievements.",
            "reload\nReads the list of achievements again.")]
        public static void HandleAchAdmin(Session session, params string[] parameters)
        {
            if (!parameters[0].Equals("reload", StringComparison.OrdinalIgnoreCase))
            {
                Tell(session, "Use /achadmin reload");
                return;
            }

            Tell(session, Achievements.LoadList() is { } error
                ? $"The list has a mistake, so the old one is still used. {error}"
                : $"Loaded {Achievements.List.All.Count:N0} achievements with {Achievements.List.Ranks.Count:N0} ranks, worth {Achievements.List.Total:N0} points, for {Achievements.List.Milestones.Count:N0} milestones.");
        }

        private static void Tell(Session session, string text) => CommandHandlerHelper.WriteOutputInfo(session, text, ChatMessageType.Broadcast);
    }
}
