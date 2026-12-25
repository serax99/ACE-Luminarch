using ACE.Server.Entity;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class VaultTests
    {
        private const string Item = "Gold Yoroi Sleeves\nWarriors set\nLegendary Strength\nImpenetrability VIII";

        [TestMethod]
        [DataRow("", true)]
        [DataRow(null, true)]
        [DataRow("yoroi", true)]
        [DataRow("legendary  SLEEVES", true)]
        [DataRow("warriors set gold", true)]
        [DataRow("yoroi epic", false)]
        [DataRow("yoroi, gold", false)]
        public void Matches_NeedsEveryWordInAnyOrder(string words, bool expected)
        {
            Assert.AreEqual(expected, Vault.Matches(words, Item));
        }
    }
}
