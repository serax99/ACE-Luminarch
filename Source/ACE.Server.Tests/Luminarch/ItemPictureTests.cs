using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class ItemPictureTests
    {
        private const int Gem = 38, CraftTool = 44;

        /// <summary>
        /// The picture, the one drawn over it and the background
        /// </summary>
        private static readonly uint[] pictureProperties = [8, 50, 52];

        private static uint ParseNumber(string text) => text.StartsWith("0x") ? uint.Parse(text[2..], NumberStyles.HexNumber) : uint.Parse(text);

        /// <summary>
        /// Players should be able to tell our gems, cores, stones and bags apart in their pack
        /// </summary>
        [TestMethod]
        public void OurGemsAndMaterialsLookDifferent()
        {
            var folder = AppContext.BaseDirectory;

            while (folder != null && !Directory.Exists(Path.Combine(folder, "Luminarch", "Content", "sql", "weenies")))
                folder = Path.GetDirectoryName(folder);

            Assert.IsNotNull(folder, "Our items are missing");

            var items = new HashSet<uint>();
            var pictures = new Dictionary<uint, SortedDictionary<uint, uint>>();

            foreach (var file in Directory.EnumerateFiles(Path.Combine(folder, "Luminarch", "Content", "sql", "weenies"), "45*.sql"))
            {
                var sql = File.ReadAllText(file);

                foreach (Match match in Regex.Matches(sql, @"INSERT INTO `weenie` [^;]*?VALUES \((\d+), '[^']*', (\d+),"))
                {
                    if (int.Parse(match.Groups[2].Value) is Gem or CraftTool)
                        items.Add(uint.Parse(match.Groups[1].Value));
                }

                foreach (Match block in Regex.Matches(sql, @"INSERT INTO `weenie_properties_d_i_d`[^;]*;"))
                {
                    foreach (Match match in Regex.Matches(block.Value, @"\((\d+), (\d+), (0x[0-9A-Fa-f]+|\d+)\)"))
                    {
                        if (ParseNumber(match.Groups[2].Value) is var type && pictureProperties.Contains(type))
                        {
                            var item = uint.Parse(match.Groups[1].Value);

                            if (!pictures.TryGetValue(item, out var own))
                                pictures[item] = own = new();

                            own[type] = ParseNumber(match.Groups[3].Value);
                        }
                    }
                }
            }

            Assert.IsTrue(items.Count > 90, $"Only {items.Count} items were found");

            var same = items.GroupBy(i => string.Join(" ", pictures[i].Select(p => $"{p.Key}:{p.Value:X8}"))).Where(g => g.Count() > 1).Select(g => string.Join(", ", g)).ToList();

            Assert.AreEqual(0, same.Count, "These look the same: " + string.Join(" | ", same));
        }
    }
}
