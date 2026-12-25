using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class BankTests
    {
        [TestMethod]
        [DataRow("1", 1L)]
        [DataRow("25,000", 25_000L)]
        [DataRow("10k", 10_000L)]
        [DataRow("1.5M", 1_500_000L)]
        [DataRow("2b", 2_000_000_000L)]
        [DataRow("9223372036854775807", long.MaxValue)]
        public void AmountsAreRead(string text, long amount)
        {
            Assert.IsTrue(Bank.TryParseAmount(text, out var read));
            Assert.AreEqual(amount, read);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("k")]
        [DataRow("0")]
        [DataRow("-5")]
        [DataRow("1.5")]
        [DataRow("0.0001k")]
        [DataRow("1e9")]
        [DataRow("NaN")]
        [DataRow("9223372036854775808")]
        [DataRow("9999999999t")]
        [DataRow("99999999999999999999999999999999999")]
        public void NoOtherAmountIsAccepted(string text)
        {
            Assert.IsFalse(Bank.TryParseAmount(text, out _));
        }

        [TestMethod]
        [DataRow("p", "pyreals")]
        [DataRow("L", "luminance")]
        [DataRow("k", "legendarykeys")]
        [DataRow("lum", "luminance")]
        [DataRow("marks", "marks")]
        [DataRow("mark", null)]
        [DataRow("", null)]
        [DataRow("gold", null)]
        public void ACurrencyIsFoundByItsNameOrAStartThatOnlyItHas(string text, string currency)
        {
            Assert.AreEqual(currency, Bank.FindCurrency(text, new List<string> { "pyreals", "luminance", "legendarykeys", "marks", "markers" }));
        }
    }
}
