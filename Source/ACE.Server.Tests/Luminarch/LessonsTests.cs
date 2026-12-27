using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class LessonsTests
    {
        private static string Read(string pattern, [CallerFilePath] string path = null)
        {
            var folder = Path.Combine(Path.GetDirectoryName(path), "../../../Luminarch/Content/sql/weenies");

            return File.ReadAllText(Directory.GetFiles(folder, pattern).Single());
        }

        private static List<uint> Numbers(string text, string pattern) => Regex.Matches(text, pattern).Select(m => uint.Parse(m.Groups[1].Value)).ToList();

        [TestMethod]
        [DataRow(53381, 4500041, "War Magic", 6_647_000)]
        [DataRow(53382, 4500011, "Creature Magic", 16_350_000)]
        [DataRow(53383, 4500021, "Item Magic", 6_662_000)]
        [DataRow(53384, 4500031, "Life Magic", 9_845_000)]
        [DataRow(53385, 4500051, "Void Magic", 1_663_000)]
        public void AProfessorSellsSevenLessons(int professor, int first, string school, int total)
        {
            var lessons = Enumerable.Range(first, 7).ToList();
            var shop = Read($"{professor} *.sql");
            var goods = Read($"{first} *.sql");

            CollectionAssert.AreEqual(lessons, Numbers(shop, $@"\({professor}, 4, (\d+), -1,").Select(n => (int)n).ToList());
            StringAssert.Contains(shop, $"VALUES ({professor}, 'ace{professor}-");
            StringAssert.Matches(shop, new Regex(@"', 12, '[^']*'\) /\* Vendor"));

            var prices = new List<uint>();

            for (var level = 1; level <= 7; level++)
            {
                var id = lessons[level - 1];

                StringAssert.Contains(goods, $"({id}, 1, '{school} {new[] { "I", "II", "III", "IV", "V", "VI", "VII" }[level - 1]}')");
                StringAssert.Contains(goods, $"({id}, 45002, True)");
                StringAssert.Contains(goods, $"({id}, 51, True)");
                StringAssert.Contains(goods, $"({id}, 50, 0x{0x06006C33 + level:X8})");

                prices.AddRange(Numbers(goods, $@"\({id}, 19, (\d+)\) /\* Value"));

                var spells = Numbers(goods, $@"\({id}, (\d+), 2\)");
                Assert.IsTrue(spells.Count > 0);
                Assert.AreEqual(spells.Count, spells.Distinct().Count());
                StringAssert.Contains(goods, $"Teaches the {spells.Count} ");
            }

            Assert.AreEqual(7, prices.Count);
            CollectionAssert.AreEqual(prices.Order().ToList(), prices);
            Assert.AreEqual(total, prices.Sum(p => (int)p));
        }
    }
}
