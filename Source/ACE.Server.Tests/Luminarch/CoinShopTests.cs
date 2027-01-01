using System.Linq;

using ACE.Server.WorldObjects;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class CoinShopTests
    {
        [TestMethod]
        public void PricesCanBeForOneItemOrARange()
        {
            var prices = Vendor.ParseShopPrices("36619-36621=250, 30254=100");

            CollectionAssert.AreEquivalent(new uint[] { 36619, 36620, 36621, 30254 }, prices.Keys.ToArray());
            Assert.AreEqual(250, prices[36620]);
            Assert.AreEqual(100, prices[30254]);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("30254")]
        [DataRow("30254=0")]
        [DataRow("30254=-5")]
        [DataRow("20-10=5")]
        [DataRow("1-4000000000=5")]
        [DataRow("a=b,1=2=3")]
        public void WrongPricesAreLeftOut(string text) => Assert.IsEmpty(Vendor.ParseShopPrices(text));
    }
}
