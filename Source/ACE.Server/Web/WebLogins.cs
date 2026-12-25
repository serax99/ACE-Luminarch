using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace ACE.Server.Web
{
    /// <summary>
    /// Who is signed in to the website: an account, with the character that asked for the code
    /// </summary>
    public record WebUser(uint AccountId, string Character);

    /// <summary>
    /// Luminarch: website. Players sign in with a code they get in the game, so that they never type their password into a website.<para />
    /// Everything is only in memory. After a restart of the server, players sign in again.
    /// </summary>
    public class WebLogins(Func<DateTime> now)
    {
        public static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(5);
        public static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(12);

        private const int MaxSessionsPerAccount = 5;

        // without letters and digits that look alike
        private const string Letters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        private readonly object sync = new();
        private readonly Dictionary<string, (WebUser User, DateTime Ends)> codes = new();
        private readonly Dictionary<string, (WebUser User, DateTime Ends)> sessions = new();

        /// <returns>A code of 10 characters that works once. An older one of the same account doesn't work any more</returns>
        public string CreateCode(WebUser user)
        {
            var code = RandomNumberGenerator.GetString(Letters, 10);

            lock (sync)
            {
                RemoveWhere(codes, c => c.User.AccountId == user.AccountId || c.Ends <= now());
                codes[code] = (user, now() + CodeLifetime);
            }

            return code;
        }

        /// <returns>The key of a new session, or null if the code is wrong or too old</returns>
        public (string Key, WebUser User)? SignIn(string code)
        {
            code = new string((code ?? "").Where(char.IsAsciiLetterOrDigit).ToArray()).ToUpperInvariant();

            lock (sync)
            {
                if (!codes.Remove(code, out var found) || found.Ends <= now())
                    return null;

                RemoveWhere(sessions, s => s.Ends <= now());

                foreach (var old in sessions.Where(s => s.Value.User.AccountId == found.User.AccountId).OrderByDescending(s => s.Value.Ends).Skip(MaxSessionsPerAccount - 1).ToList())
                    sessions.Remove(old.Key);

                var key = RandomNumberGenerator.GetHexString(64, true);

                sessions[key] = (found.User, now() + SessionLifetime);

                return (key, found.User);
            }
        }

        public WebUser Get(string key)
        {
            lock (sync)
                return key != null && sessions.TryGetValue(key, out var session) && session.Ends > now() ? session.User : null;
        }

        public void SignOut(string key)
        {
            lock (sync)
                sessions.Remove(key ?? "");
        }

        public void SignOutAccount(uint accountId)
        {
            lock (sync)
            {
                RemoveWhere(codes, c => c.User.AccountId == accountId);
                RemoveWhere(sessions, s => s.User.AccountId == accountId);
            }
        }

        private static void RemoveWhere(Dictionary<string, (WebUser User, DateTime Ends)> from, Func<(WebUser User, DateTime Ends), bool> condition)
        {
            foreach (var key in from.Where(e => condition(e.Value)).Select(e => e.Key).ToList())
                from.Remove(key);
        }
    }
}
