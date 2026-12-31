using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Entity.Models;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class QuestCoinTests
    {
        private static PropertiesEmoteAction Give(uint id) => new() { Type = (uint)EmoteType.Give, WeenieClassId = id };

        private static bool[] Rewarded(uint npc, params PropertiesEmoteAction[] actions)
        {
            var set = new PropertiesEmote();

            foreach (var action in actions)
                set.PropertiesEmoteAction.Add(action);

            return actions.Select(a => QuestCoins.IsRewarded(npc, set, a, QuestCoins.Parse(QuestCoins.DefaultItems), QuestCoins.Parse(QuestCoins.DefaultNotFrom))).ToArray();
        }

        [TestMethod]
        public void OnlyTheFirstOfTheItemsCounts()
        {
            CollectionAssert.AreEqual(new[] { false, true, false }, Rewarded(53271, Give(273), Give(48746), Give(44240)));
            CollectionAssert.AreEqual(new[] { true, false }, Rewarded(53271, Give(48746), Give(48746)));
            CollectionAssert.AreEqual(new[] { false, true }, Rewarded(53271, new() { Type = (uint)EmoteType.TakeItems, WeenieClassId = 48746 }, Give(48746)));
        }

        [TestMethod]
        public void ATrophyGivesItsRadianceOnce()
        {
            var set = new PropertiesEmote();
            PropertiesEmoteAction take = new() { Type = (uint)EmoteType.TakeItems, WeenieClassId = 4500202 }, first = Give(4500100), second = Give(4500100);

            set.PropertiesEmoteAction.Add(take);
            set.PropertiesEmoteAction.Add(first);
            set.PropertiesEmoteAction.Add(second);

            Assert.IsFalse(QuestCoins.IsFirstGift(set, take));
            Assert.IsTrue(QuestCoins.IsFirstGift(set, first));
            Assert.IsFalse(QuestCoins.IsFirstGift(set, second));
        }

        [TestMethod]
        [DataRow(38231u)]
        [DataRow(38547u)]
        [DataRow(38573u)]
        [DataRow(80102u)]
        public void TradesGiveNone(uint npc) => Assert.IsFalse(Rewarded(npc, Give(38234))[0]);

        [TestMethod]
        [DataRow(42977u, true)]
        [DataRow(87237u, true)]
        [DataRow(87248u, true)]
        [DataRow(38319u, false)]
        [DataRow(44104u, false)]
        public void LowLevelRewardsGiveNoRadiance(uint npc, bool expected) => Assert.AreEqual(expected, QuestCoins.Contains(QuestCoins.Parse(QuestCoins.DefaultNoRadianceFrom), npc));

        [TestMethod]
        [DataRow("5,10-12", "5-5 10-12")]
        [DataRow(" 5 , x, 3-1, -4, 1-2-3, 7-,8", "5-5 8-8")]
        [DataRow("", "")]
        [DataRow(null, "")]
        public void MistakesInAListAreLeftOut(string text, string expected)
        {
            Assert.AreEqual(expected, string.Join(' ', QuestCoins.Parse(text).Select(r => $"{r.From}-{r.To}")));
        }
    }
}
