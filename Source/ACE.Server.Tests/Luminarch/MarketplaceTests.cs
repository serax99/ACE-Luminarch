using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity;
using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class MarketplaceTests
    {
        [TestMethod]
        public void APlaceStaysTheSame()
        {
            var place = new Position(0x01AC011F, 38.107f, -18.367f, 0.005f, 0, 0, -0.7071068f, 0.7071068f) { Variation = 1 };
            var saved = Player.ParseMarketplace(Player.FormatMarketplace(place));

            Assert.IsTrue(place.Equals(saved));
            Assert.AreEqual(1, saved.VariationOrNormal);

            place.Variation = null;
            Assert.AreEqual(Position.NormalWorld, Player.ParseMarketplace(Player.FormatMarketplace(place)).VariationOrNormal);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("here")]
        [DataRow("0x01AC0000 1 2 3 1 0 0 0 1")]
        [DataRow("0x01AC011F 1 2 3 1 0 0 0")]
        [DataRow("0x01AC011F 1 NaN 3 1 0 0 0 1")]
        [DataRow("0x01AC011F 1 2 3 1 0 0 0 -1")]
        public void AnythingElseIsAcesMarketplace(string text)
        {
            Assert.IsNull(Player.ParseMarketplace(text));
        }
    }
}
