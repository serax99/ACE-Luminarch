using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Database;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class EnlightenmentTests
    {
        private static readonly List<EnlightenmentStage> stages = [new(1), new(6, Item: 100, ItemMinus: 5), new(51, 100_000_000, 100, 5)];

        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(1, 1)]
        [DataRow(5, 1)]
        [DataRow(6, 6)]
        [DataRow(50, 6)]
        [DataRow(51, 51)]
        [DataRow(5000, 51)]
        public void AStageLastsUntilTheNextOneStarts(int enlightenment, int first)
        {
            Assert.AreEqual(first, EnlightenmentStages.Find(stages, enlightenment)?.First ?? 0);
        }

        [TestMethod]
        [DataRow(1, 0L, 0)]
        [DataRow(6, 0L, 1)]
        [DataRow(50, 0L, 45)]
        [DataRow(51, 5_100_000_000L, 46)]
        public void CostsGrowWithTheEnlightenment(int enlightenment, long luminance, int items)
        {
            var stage = EnlightenmentStages.Find(stages, enlightenment);

            Assert.AreEqual(luminance, stage.GetLuminance(enlightenment));
            Assert.AreEqual(items, stage.GetItemCount(enlightenment));
        }

        [TestMethod]
        public void CostsNeverOverflowOrGoBelowZero()
        {
            Assert.AreEqual(long.MaxValue, new EnlightenmentStage(1, long.MaxValue).GetLuminance(3));
            Assert.AreEqual(0, new EnlightenmentStage(1, 0, 100, 50).GetItemCount(3));
        }

        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(1, 1)]
        [DataRow(10, 10)]
        [DataRow(11, 10)]
        [DataRow(20, 15)]
        [DataRow(50, 21)]
        [DataRow(100, 26)]
        public void DamageRatingGrowsSlowerOverTime(int enlightenment, int rating)
        {
            Assert.AreEqual(rating, EnlightenmentStages.GetDamageRating(enlightenment));
        }

        [TestMethod]
        [DataRow(1, "1st")]
        [DataRow(12, "12th")]
        [DataRow(22, "22nd")]
        [DataRow(111, "111th")]
        [DataRow(1003, "1,003rd")]
        public void OrdinalsAreRight(int number, string text)
        {
            Assert.AreEqual(text, EnlightenmentStages.Ordinal(number));
        }
    }
}
