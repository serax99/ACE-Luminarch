using System;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Web;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class MarketTests
    {
        [TestMethod]
        [DataRow(1000, 0.05, 50)]
        [DataRow(19, 0.05, 0)]
        [DataRow(Market.MaxPrice, 0.1, Market.MaxPrice / 10)]
        [DataRow(100, 0.0, 0)]
        [DataRow(100, 7.0, 100)]
        [DataRow(100, -1.0, 0)]
        [DataRow(100, double.NaN, 0)]
        public void GetFee_IsAPartOfThePrice(long price, double rate, long expected)
        {
            Assert.AreEqual(expected, Market.GetFee(price, rate));
        }

        [TestMethod]
        public void GetCategory_IsAlwaysInTheList()
        {
            foreach (var type in Enum.GetValues<ItemType>())
                CollectionAssert.Contains(ItemInfo.Categories, ItemInfo.GetCategory(type));
        }

        [TestMethod]
        public void Spaced_SplitsWords()
        {
            Assert.AreEqual("Critical Strike", ItemInfo.Spaced(ImbuedEffectType.CriticalStrike));
        }

        private DateTime now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private static readonly WebUser user = new(7, "A Player");

        [TestMethod]
        public void SignIn_WorksOnce()
        {
            var logins = new WebLogins(() => now);
            var code = logins.CreateCode(user);

            Assert.IsNull(logins.SignIn("ABCDEFGHJK"));
            Assert.IsNull(logins.SignIn(null));

            var key = logins.SignIn($" {code.ToLowerInvariant().Insert(5, "-")} ").Value.Key;

            Assert.AreEqual(user, logins.Get(key));
            Assert.IsNull(logins.SignIn(code));
            Assert.IsNull(logins.Get(code));
            Assert.IsNull(logins.Get(null));

            logins.SignOut(key);
            Assert.IsNull(logins.Get(key));
        }

        [TestMethod]
        public void CodesAndSessions_End()
        {
            var logins = new WebLogins(() => now);
            var first = logins.CreateCode(user);
            var second = logins.CreateCode(user);

            Assert.IsNull(logins.SignIn(first), "a new code replaces the old one");

            now += WebLogins.CodeLifetime;
            Assert.IsNull(logins.SignIn(second));

            var key = logins.SignIn(logins.CreateCode(user)).Value.Key;

            now += WebLogins.SessionLifetime - TimeSpan.FromSeconds(1);
            Assert.IsNotNull(logins.Get(key));
            now += TimeSpan.FromSeconds(1);
            Assert.IsNull(logins.Get(key));
        }

        [TestMethod]
        public void SignIn_EndsTheOldestOfTooManySessions()
        {
            var logins = new WebLogins(() => now);
            var other = logins.SignIn(logins.CreateCode(new WebUser(8, "Other"))).Value.Key;

            var keys = Enumerable.Range(0, 6).Select(_ => { now += TimeSpan.FromMinutes(1); return logins.SignIn(logins.CreateCode(user)).Value.Key; }).ToList();

            Assert.IsNull(logins.Get(keys[0]));
            Assert.IsTrue(keys.Skip(1).All(k => logins.Get(k) != null));

            logins.SignOutAccount(user.AccountId);

            Assert.IsTrue(keys.All(k => logins.Get(k) == null));
            Assert.IsNotNull(logins.Get(other));
        }
    }
}
