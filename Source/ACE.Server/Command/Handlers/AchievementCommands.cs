using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: achievements. See Luminarch/ACHIEVEMENTS.md
    /// </summary>
    public static class AchievementCommands
    {
        [CommandHandler("ach", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0,
            "Shows the achievements of your account.",
            "[name | milestones | claim]\nname: shows all ranks of an achievement and their rewards. A part of its name is enough, such as /ach quests.\nmilestones: shows all milestones and their rewards.\nclaim: pays the rewards of the ranks and milestones you have reached into your bank and vault.")]
        public static void HandleAch(Session session, params string[] parameters)
        {
            if (!Achievements.IsEnabled)
            {
                Tell(session, "There are no achievements on this server.");
                return;
            }

            Achievements.Check(session.Player);

            if (Achievements.GetProgress(session.Player.Character.AccountId) is not var (points, all) || Achievements.List is not { } list)
            {
                Tell(session, "Your achievements can't be read at the moment.");
                return;
            }

            var text = string.Join(' ', parameters).Trim();

            if (text.Equals("claim", StringComparison.OrdinalIgnoreCase))
            {
                session.Player.ClaimAchievements(t => Tell(session, t));
                return;
            }

            var milestones = Achievements.GetMilestones(session.Player.Character.AccountId);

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

                Tell(session, found.Count == 0 ? $"No achievement has {text} in its name." : string.Join('\n', found.Select(p => DescribeRanks(list, p, Achievements.GetWaiting(session.Player.Character.AccountId) ?? []))));
                return;
            }

            Tell(session, $"Your account has {points:N0} of {list.Total:N0} achievement points.\n{string.Join('\n', all.Select(p => Describe(list, p)))}");

            if (milestones.FirstOrDefault(m => !m.Reached).Milestone is { } next)
                Tell(session, $"Milestone {next.Number} of {milestones.Count} needs {next.Points - points:N0} more points. It gives {Achievements.DescribeRewards(next)}.");
            else if (milestones.Count > 0)
                Tell(session, "Your account has reached all milestones.");

            if (Achievements.GetWaiting(session.Player.Character.AccountId) is { Count: > 0 } waiting)
                Tell(session, $"Rewards wait for you: {Achievements.Describe(waiting.Select(c => c.Reward))}. Type /ach claim to get them.");
        }

        public static string Describe(AchievementList list, Achievements.Progress progress)
        {
            var (achievement, amount, rank, _) = progress;
            var has = $"{achievement.Name}: {(rank > 0 ? list.GetRankName(rank) : "no rank yet")}, {amount:N0}";

            return rank < list.Ranks.Count
                ? $"{has} of {achievement.Levels[rank]:N0} for {list.GetRankName(rank + 1)} ({DescribeRank(achievement, rank + 1)})"
                : $"{has}. That is the highest rank.";
        }

        private static string DescribeRanks(AchievementList list, Achievements.Progress progress, IReadOnlyCollection<Achievements.Claimable> waiting)
        {
            var (achievement, amount, rank, points) = progress;

            return $"{achievement.Name}: {amount:N0} so far, for {points:N0} points\n"
                + string.Join('\n', list.Ranks.Select((name, i) => $"{(i < rank ? "[x]" : "[  ]")} {name}: {achievement.Levels[i]:N0} ({DescribeRank(achievement, i + 1)}){(waiting.Any(c => c.Id == achievement.Id && c.Rank == i + 1) ? " - type /ach claim" : "")}"));
        }

        private static string DescribeRank(AchievementList.Achievement achievement, int rank)
        {
            return $"+{achievement.GetPoints(rank):N0} points{(Achievements.Describe([achievement.GetReward(rank)]) is { } rewards ? $", {rewards}" : "")}";
        }

        [CommandHandler("achadmin", AccessLevel.Admin, CommandHandlerFlag.None, 1,
            "Manages the achievements.",
            "reload | portal <milestone> | portal off | portals\n" +
            "reload: reads the list of achievements again.\n" +
            "portal: only accounts that have reached this milestone, such as 4, can use the last appraised portal. off opens it to everybody.\n" +
            "portals: lists the portals that ask for a milestone.")]
        public static void HandleAchAdmin(Session session, params string[] parameters)
        {
            switch (parameters[0].ToLower())
            {
                case "reload" when parameters.Length == 1:
                    break;
                case "portal" when parameters.Length == 2 && session?.Player != null:
                    LockPortal(session, parameters[1]);
                    return;
                case "portals" when parameters.Length == 1:
                    ListPortals(session);
                    return;
                default:
                    Tell(session, "Use /achadmin reload, portal <milestone>, portal off, or portals. The first two for portals only work in game.");
                    return;
            }

            Tell(session, Achievements.LoadList() is { } error
                ? $"The list has a mistake, so the old one is still used. {error}"
                : $"Loaded {Achievements.List.All.Count:N0} achievements with {Achievements.List.Ranks.Count:N0} ranks, worth {Achievements.List.Total:N0} points, for {Achievements.List.Milestones.Count:N0} milestones.");
        }

        private static void LockPortal(Session session, string parameter)
        {
            AchievementList.Milestone milestone = null;

            if (!parameter.Equals("off", StringComparison.OrdinalIgnoreCase))
            {
                milestone = Achievements.List?.Milestones.FirstOrDefault(m => m.Number.ToString() == parameter || m.Id.Equals(parameter, StringComparison.OrdinalIgnoreCase));

                if (milestone == null)
                {
                    Tell(session, $"There is no milestone {parameter}. Use a number from 1 to {Achievements.List?.Milestones.Count ?? 0}, or off.");
                    return;
                }
            }

            if (CommandHandlerHelper.GetLastAppraisedObject(session) is not Portal portal || portal is HousePortal || !portal.Guid.IsStatic())
            {
                Tell(session, "Appraise a placed portal first. Summoned portals, and those of houses, can't ask for a milestone.");
                return;
            }

            if (portal.Location.VariationOrNormal < Position.NormalWorld)
            {
                Tell(session, "This is a private run. Change the portal in the place it was copied from.");
                return;
            }

            if (portal.Location.VariationOrNormal == Position.NormalWorld)
                PortalMilestones.Set(portal, milestone?.Id);
            else if (!VariationEditing.ChangePortal(session, portal, i => i.PortalMilestone = milestone?.Id))
                return;

            portal.SetMilestoneRequired(milestone?.Id ?? portal.Weenie.GetProperty(PropertyString.MilestoneRequired));

            Tell(session, milestone != null ? $"{portal.Name} now asks for milestone {milestone.Number}. It can't be tied to or recalled."
                : portal.MilestoneRequired == null ? $"{portal.Name} is open to everybody again."
                : $"{portal.Name} still asks for {portal.MilestoneRequired}, because every portal of this kind does.");
        }

        private static void ListPortals(Session session)
        {
            var portals = AchievementDatabase.GetPortals().Select(p => (Variation: Position.NormalWorld, p.Guid, p.WeenieClassId, p.Milestone))
                .Concat(VariationDatabase.GetPortalsWithMilestone().Select(p => (p.Variation, p.Guid, p.WeenieClassId, Milestone: p.PortalMilestone))).ToList();

            Tell(session, portals.Count == 0 ? "No portal asks for a milestone." : string.Join('\n', portals.Select(p =>
                $"{(Achievements.List?.Milestones.FirstOrDefault(m => m.Id == p.Milestone) is { } m ? $"Milestone {m.Number}" : $"{p.Milestone}, which is not in the list")}: " +
                $"{DatabaseManager.World.GetCachedWeenie(p.WeenieClassId)?.GetName() ?? $"portal {p.WeenieClassId}"}, landblock 0x{p.Guid >> 12 & 0xFFFF:X4}, {(p.Variation == Position.NormalWorld ? "normal world" : $"variation {p.Variation}")}")));
        }

        private static void Tell(Session session, string text) => CommandHandlerHelper.WriteOutputInfo(session, text, ChatMessageType.Broadcast);
    }
}
