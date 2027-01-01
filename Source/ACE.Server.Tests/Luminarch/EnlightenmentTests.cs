using System.Collections.Generic;
using System.Linq;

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
        [DataRow(50, 0L, 0L)]
        [DataRow(51, 100_000L, 0L)]
        [DataRow(150, 10_000_000L, 0L)]
        [DataRow(151, 10_100_000L, 1_000L)]
        [DataRow(300, 25_000_000L, 150_000L)]
        public void LuminanceStartsSmallWhereItIsAdded(int enlightenment, long luminance, long radiance)
        {
            var stage = new EnlightenmentStage(1, 100_000, LuminanceMinus: 50, Radiance: 1_000, RadianceMinus: 150);

            Assert.AreEqual(luminance, stage.GetLuminance(enlightenment));
            Assert.AreEqual(radiance, stage.GetRadiance(enlightenment));
        }

        [TestMethod]
        [DataRow(1, 1)]
        [DataRow(5, 1)]
        [DataRow(6, 2)]
        [DataRow(50, 10)]
        [DataRow(300, 60)]
        public void ItemsCanGrowSlower(int enlightenment, int items)
        {
            Assert.AreEqual(items, new EnlightenmentStage(1, 0, 100, ItemEvery: 5).GetItemCount(enlightenment));
        }

        [TestMethod]
        [DataRow(1, 1)]
        [DataRow(10, 2)]
        [DataRow(50, 50)]
        [DataRow(100, 200)]
        [DataRow(150, 450)]
        [DataRow(200, 825)]
        [DataRow(300, 2475)]
        [DataRow(int.MaxValue, int.MaxValue)]
        public void ItemsCanFollowACurve(int enlightenment, int items)
        {
            var stage = new EnlightenmentStage(1, 0, 100, ItemEvery: 5, ItemSquare: 0.02, ItemCube: 0.0002, ItemCubeFrom: 150);

            Assert.AreEqual(items, stage.GetItemCount(enlightenment));
            Assert.AreEqual(0, (stage with { Item = null }).GetItemCount(enlightenment));
        }

        [TestMethod]
        public void AChangeGoesToLaterStagesThatHadTheSame()
        {
            List<EnlightenmentStage> all = [new(1), new(25, QuestPoints: 400), new(51, 100, QuestPoints: 400), new(75, 100, QuestPoints: 800), new(151, 200, QuestPoints: 800)];

            CollectionAssert.AreEqual(new[] { 51, 75 }, EnlightenmentStages.Change(all, 51, s => s.Luminance, s => s with { Luminance = 300 }).Select(s => s.First).ToArray());

            var added = EnlightenmentStages.Change(all, 60, s => s.Luminance, s => s with { Luminance = 300 });
            CollectionAssert.AreEqual(new[] { 60, 75 }, added.Select(s => s.First).ToArray());
            Assert.AreEqual(new EnlightenmentStage(60, 300, QuestPoints: 400), added[0]);
            Assert.AreEqual(new EnlightenmentStage(75, 300, QuestPoints: 800), added[1]);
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
