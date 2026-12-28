using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class LevelLimitTests
    {
        [TestMethod]
        [DataRow(29094u, "Level_1-20", true, DisplayName = "Portal Guardian of the Thrungus Hovels")]
        [DataRow(30785u, "APPROPRIATE_LEVEL", true)]
        [DataRow(30792u, "APPROPRIATE_LEVEL", false)]
        [DataRow(30462u, "midcheck", true, DisplayName = "Kerrak, who is too weak for him is still asked")]
        [DataRow(30462u, "LowCheck", false)]
        [DataRow(3930u, "Level_1-19", false, DisplayName = "Olthoi Hunter, who has a reward for each level")]
        public void OnlyThoseThatRefusePlayersChange(uint npc, string question, bool expected)
        {
            Assert.AreEqual(expected, LevelLimits.IsIgnored(LevelLimits.Parse(LevelLimits.DefaultNpcs), npc, question));
        }

        [TestMethod]
        [DataRow("5, 10-12,20:A:B", "5-5 10-12 20-20A:B")]
        [DataRow("x,3-1,:A,-4,,7", "7-7")]
        [DataRow(null, "")]
        public void MistakesInTheListAreLeftOut(string text, string expected)
        {
            Assert.AreEqual(expected, string.Join(' ', LevelLimits.Parse(text).Select(e => $"{e.From}-{e.To}{e.Question}")));
        }
    }
}
