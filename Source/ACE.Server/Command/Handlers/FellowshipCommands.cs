using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: fellowships. See Luminarch/FELLOWSHIPS.md
    /// </summary>
    public static class FellowshipCommands
    {
        private const int MaxNameLength = 40;

        private static readonly TimeSpan cooldown = TimeSpan.FromSeconds(10);
        private static readonly ConcurrentDictionary<(uint Player, string Command), DateTime> lastUsed = new();

        [CommandHandler("fship", AccessLevel.Player, CommandHandlerFlag.RequiresWorld, 0,
            "Manages your fellowship.",
            "[create <name> | add [player] | landblock | remove [player] | leave | disband | list]\n" +
            "Without a player's name, add and remove use the player you last appraised.\n" +
            "landblock: invites everybody in your landblock. list: shows the fellowships around you.")]
        public static void HandleFship(Session session, params string[] parameters)
        {
            var player = session.Player;
            var name = string.Join(' ', parameters.Skip(1)).Trim();

            switch (parameters.FirstOrDefault()?.ToLowerInvariant())
            {
                case "create":
                    Create(player, name);
                    break;

                case "add":
                    if (CanInvite(player) && FindPlayer(player, name) is Player invited)
                        Add(player, invited);
                    break;

                case "landblock":
                    if (CanInvite(player) && !IsTooSoon(player, "landblock"))
                        AddLandblock(player);
                    break;

                case "remove":
                    if (IsLeader(player) && FindPlayer(player, name) is Player dismissed)
                    {
                        if (dismissed.Fellowship != player.Fellowship)
                            Tell(player, $"{dismissed.Name} is not in your fellowship.");
                        else
                            player.FellowshipDismissPlayer(dismissed.Guid.Full);
                    }
                    break;

                case "leave":
                    if (HasFellowship(player))
                    {
                        player.FellowshipQuit(false);
                        Tell(player, "You have left your fellowship.");
                    }
                    break;

                case "disband":
                    if (IsLeader(player))
                        player.FellowshipQuit(true);
                    break;

                case "list":
                    if (!IsTooSoon(player, "list"))
                        List(player);
                    break;

                default:
                    Status(player);
                    break;
            }
        }

        private static void Create(Player player, string name)
        {
            if (player.Fellowship != null)
                Tell(player, "You are already in a fellowship.");
            else if (name.Length == 0 || name.Length > MaxNameLength)
                Tell(player, $"Use /fship create <name>, with a name of up to {MaxNameLength} characters.");
            else
            {
                player.FellowshipCreate(name, player.GetCharacterOption(CharacterOption.ShareFellowshipExpAndLuminance));

                if (player.Fellowship != null)
                    Tell(player, $"You have created the fellowship {name}.");
            }
        }

        private static void Add(Player player, Player invited)
        {
            if (invited == player)
                Tell(player, "You are already in your fellowship.");
            else if (invited.SquelchManager.Squelches.Contains(player, ChatMessageType.Tell))
                Tell(player, $"{invited.Name} is not accepting fellowship requests.");
            else
                player.FellowshipRecruit(invited);
        }

        private static void AddLandblock(Player player)
        {
            // each variation has landblocks of its own, so this is only the copy the player is in
            var others = PlayerManager.GetAllOnline()
                .Where(p => p != player && p.CurrentLandblock != null && p.CurrentLandblock == player.CurrentLandblock && !IsCloaked(p)).ToList();

            var evenShareLevel = PropertyManager.GetLong("fellowship_even_share_level").Item;
            var fellowship = player.Fellowship;
            int invited = 0, tooLow = 0;

            foreach (var other in others)
            {
                if (fellowship.FellowshipMembers.Count >= Fellowship.MaxFellows)
                    break;

                if (other.Fellowship != null || other.IsOlthoiPlayer || other.GetCharacterOption(CharacterOption.IgnoreFellowshipRequests)
                    || other.SquelchManager.Squelches.Contains(player, ChatMessageType.Tell))
                    continue;

                // one member below this level can end the sharing for all
                if ((player.Level ?? 1) >= evenShareLevel && (other.Level ?? 1) < evenShareLevel)
                {
                    tooLow++;
                    continue;
                }

                player.FellowshipRecruit(other);
                invited++;
            }

            Tell(player, $"{Count(invited, "player")} in your landblock invited." + (tooLow > 0 ? $" {Count(tooLow, "player")} below level {evenShareLevel} skipped." : ""));
        }

        private static void List(Player player)
        {
            var nearby = PlayerManager.GetAllOnline()
                .Where(p => p.Fellowship != null && !IsCloaked(p) && p.CurrentLandblock != null
                    && (p.CurrentLandblock == player.CurrentLandblock || p.Location.Distance2D(player.Location) <= Fellowship.MaxDistance && p.Location.Indoors == player.Location.Indoors && !p.Location.Indoors))
                .GroupBy(p => p.Fellowship).ToList();

            if (nearby.Count == 0)
            {
                Tell(player, "There are no fellowships around you.");
                return;
            }

            Tell(player, "Fellowships around you:");

            foreach (var fellowship in nearby)
            {
                var size = fellowship.Key.FellowshipMembers.Count;
                var leader = PlayerManager.GetOnlinePlayer(fellowship.Key.FellowshipLeaderGuid);

                Tell(player, $"  {fellowship.Key.FellowshipName}, led by {(leader == null || IsCloaked(leader) ? "somebody" : leader.Name)}: {size} of {Fellowship.MaxFellows}"
                    + (size >= Fellowship.MaxFellows ? ", full" : fellowship.Key.IsLocked ? ", locked" : fellowship.Key.Open ? ", open" : "")
                    + (leader != null && !fellowship.Contains(leader) && !IsCloaked(leader) ? ", leader elsewhere" : ""));
            }
        }

        private static void Status(Player player)
        {
            if (player.Fellowship != null)
                Tell(player, $"You are in the fellowship {player.Fellowship.FellowshipName}, with {player.Fellowship.FellowshipMembers.Count} of at most {Fellowship.MaxFellows} members.");

            Tell(player, "Use /fship create <name>, add [player], landblock, remove [player], leave, disband or list.");
        }

        private static bool HasFellowship(Player player)
        {
            if (player.Fellowship != null)
                return true;

            Tell(player, "You are not in a fellowship.");
            return false;
        }

        private static bool IsLeader(Player player)
        {
            if (!HasFellowship(player))
                return false;

            if (player.Fellowship.FellowshipLeaderGuid == player.Guid.Full)
                return true;

            Tell(player, "Only the leader of your fellowship can do that.");
            return false;
        }

        private static bool CanInvite(Player player)
        {
            return HasFellowship(player) && (player.Fellowship.Open || IsLeader(player));
        }

        /// <summary>
        /// The online player with this name, or without a name the one who was last appraised
        /// </summary>
        private static Player FindPlayer(Player player, string name)
        {
            var found = name.Length > 0 ? PlayerManager.GetOnlinePlayer(name.TrimStart('+'))
                : player.CurrentAppraisalTarget != null ? PlayerManager.GetOnlinePlayer(player.CurrentAppraisalTarget.Value) : null;

            // don't give away who is hiding, except to their own fellows
            if (found != null && (!IsCloaked(found) || found == player || found.Fellowship != null && found.Fellowship == player.Fellowship))
                return found;

            Tell(player, name.Length > 0 ? $"{name} is not online." : "Give a name, or appraise a player first.");
            return null;
        }

        private static bool IsCloaked(Player player) => player.CloakStatus == CloakStatus.On;

        private static bool IsTooSoon(Player player, string command)
        {
            var now = DateTime.UtcNow;
            var key = (player.Guid.Full, command);

            if (lastUsed.TryGetValue(key, out var last) && now - last < cooldown)
            {
                Tell(player, $"Wait {Math.Ceiling((cooldown - (now - last)).TotalSeconds)} seconds before you use this again.");
                return true;
            }

            lastUsed[key] = now;
            return false;
        }

        private static string Count(int number, string what) => $"{number} {what}{(number == 1 ? "" : "s")}";

        private static void Tell(Player player, string message) => VariationEditing.Tell(player.Session, message);
    }
}
