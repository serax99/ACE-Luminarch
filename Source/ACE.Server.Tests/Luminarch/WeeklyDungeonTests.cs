using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Web;

using Level = ACE.Server.Managers.WeeklyDungeonList.Level;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class WeeklyDungeonTests
    {
        private static string content;
        private static WeeklyDungeonList list;

        [ClassInitialize]
        public static void Load(TestContext _)
        {
            var folder = AppContext.BaseDirectory;

            while (folder != null && !File.Exists(Path.Combine(folder, "Luminarch", "Content", WeeklyDungeonList.FileName)))
                folder = Path.GetDirectoryName(folder);

            Assert.IsNotNull(folder, "The list is missing");

            content = Path.Combine(folder, "Luminarch", "Content");
            list = WeeklyDungeonList.Parse(File.ReadAllText(Path.Combine(content, WeeklyDungeonList.FileName)));
        }

        private static string ReadWeenie(uint id) => File.ReadAllText(Directory.EnumerateFiles(Path.Combine(content, "sql", "weenies"), $"{id} *.sql").Single());

        [TestMethod]
        [DataRow("2026-12-28T00:00:00", "2026-12-28")]
        [DataRow("2027-01-03T23:59:59", "2026-12-28")]
        [DataRow("2027-01-04T00:00:00", "2027-01-04")]
        [DataRow("2027-01-06T12:00:00", "2027-01-04")]
        public void AWeekBeginsOnMonday(string now, string monday) => Assert.AreEqual(DateTime.Parse(monday), WeeklyDungeonList.GetMonday(DateTime.Parse(now)));

        [TestMethod]
        public void WeeksFollowEachOtherAndStartOver()
        {
            var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(content, WeeklyDungeonList.FileName))).RootElement;
            var week = json.GetProperty("weeks")[0].GetRawText();
            var three = WeeklyDungeonList.Parse($"{{\"tiers\": {json.GetProperty("tiers").GetRawText()}, \"weeks\": [{week}, {week}, {week}]}}");
            var monday = new DateTime(2026, 12, 28);

            for (var i = 0; i < 9; i++)
                Assert.AreSame(three.Weeks[i % 3], three.GetWeek(monday.AddDays(i * 7 + i % 7)));

            Assert.AreSame(three.Weeks[2], three.GetWeek(monday.AddDays(-1)));
        }

        [TestMethod]
        public void EachWeekHasThreeDungeonsWithinOneLandblock()
        {
            foreach (var week in list.Weeks)
            {
                CollectionAssert.AreEquivalent(Enum.GetValues<Level>(), week.Dungeons.Select(d => d.Level).ToArray());

                foreach (var dungeon in week.Dungeons)
                {
                    Assert.IsTrue(dungeon.Monsters.Select(m => m.Place).Append(dungeon.Boss).All(p => p.Landblock == dungeon.Entrance.Landblock && p.Indoors), dungeon.Name);
                    Assert.AreEqual(dungeon.Portal.Landblock, dungeon.Exit.Landblock, dungeon.Name);
                    Assert.IsTrue(dungeon.Portal.DistanceTo(dungeon.Exit) is > 6 and < 12, $"{dungeon.Name}: players would come out in the portal or a stone");
                    Assert.IsTrue(dungeon.Monsters.Count is >= 30 and <= 100, dungeon.Name);
                }
            }
        }

        /// <summary>
        /// The pages are the greeting, the three dungeons in the order of the list, and the end. The website needs this too
        /// </summary>
        [TestMethod]
        public void TheLetterTellsOfTheThreeDungeons()
        {
            Assert.AreEqual(8, list.Weeks.Count);
            Assert.AreEqual(8, list.Weeks.Select(w => w.Letter).Distinct().Count());

            foreach (var week in list.Weeks)
            {
                var pages = Regex.Matches(ReadWeenie(week.Letter), $@"\({week.Letter}, (\d), 4294967295, 'Maelis Thorne', 'prewritten', True, '((?:[^']|'')*)'\)").Select(m => m.Groups[2].Value.Replace("''", "'").Replace("\r", "")).ToList();

                Assert.AreEqual(5, pages.Count, $"{week.Letter}");
                Assert.IsTrue(pages.All(p => p.Length < 1000 && p.All(char.IsAscii)), $"{week.Letter}");

                for (var i = 0; i < 3; i++)
                {
                    var dungeon = week.Dungeons[i];
                    var lines = pages[i + 1].Split('\n');

                    Assert.AreEqual(dungeon.Name.ToUpperInvariant(), lines[0].Replace("THE ", ""), $"{week.Letter}");
                    Assert.AreEqual(lines[1].Replace(" ", ", "), WeeklyPage.GetPlace(pages[i + 1]), dungeon.Name);

                    // rounding may make a difference of 24 meters
                    var written = Regex.Match(lines[1], @"^(\d+\.\d)([NS]) (\d+\.\d)([EW])$");
                    var (north, east) = GetCoordinates(dungeon.Portal);

                    Assert.IsTrue(written.Success, lines[1]);
                    Assert.AreEqual(north, double.Parse(written.Groups[1].Value, CultureInfo.InvariantCulture) * (written.Groups[2].Value == "N" ? 1 : -1), 0.15, dungeon.Name);
                    Assert.AreEqual(east, double.Parse(written.Groups[3].Value, CultureInfo.InvariantCulture) * (written.Groups[4].Value == "E" ? 1 : -1), 0.15, dungeon.Name);
                    Assert.AreEqual(string.Join('\n', lines[3..]), WeeklyPage.GetStory(pages[i + 1]), dungeon.Name);
                }
            }
        }

        /// <summary>
        /// As the game shows them
        /// </summary>
        private static (double North, double East) GetCoordinates(Position place) =>
            (((place.Cell >> 16 & 0xFF) * 192 + place.PositionY - 24468) / 240, ((place.Cell >> 24) * 192 + place.PositionX - 24468) / 240);

        [TestMethod]
        public void NoDungeonOrBossComesTwice()
        {
            var dungeons = list.Weeks.SelectMany(w => w.Dungeons).ToList();

            Assert.AreEqual(24, dungeons.Select(d => d.Name).Distinct().Count());
            Assert.AreEqual(24, dungeons.Select(d => d.Entrance.Landblock).Distinct().Count());
            Assert.AreEqual(8 * 14, dungeons.SelectMany(d => d.Bosses.Values).Distinct().Count());

            foreach (var dungeon in dungeons)
                CollectionAssert.AreEqual(dungeon.Level switch { Level.Low => [1, 35], Level.Middle => [1, 140], _ => Enumerable.Range(1, 10).ToArray() }, dungeon.Bosses.Keys.ToArray(), dungeon.Name);
        }

        [TestMethod]
        public void EverythingTheListNamesExists()
        {
            foreach (var id in list.Weeks.Select(w => w.Letter).Concat(list.Weeks.SelectMany(w => w.Dungeons).SelectMany(d => d.Bosses.Values)).Concat(list.Creatures.Values.SelectMany(c => c))
                .Concat(Enumerable.Range(0, 3).Select(i => WeeklyDungeonList.PortalClassId + (uint)i)).Concat([WeeklyDungeonList.StoneClassId, WeeklyDungeonList.StoneClassId + 1]).Distinct())
                StringAssert.Contains(ReadWeenie(id), $"VALUES ({id}, 'lum{id}-");
        }

        [TestMethod]
        public void MaelisPaysForEveryTrophy()
        {
            var maelis = ReadWeenie(WeeklyDungeonList.MaelisClassId);
            var last = 0;

            foreach (var trophy in new[] { WeeklyDungeonList.GetTrophy(Level.Low, 0), WeeklyDungeonList.GetTrophy(Level.Middle, 0) }.Concat(Enumerable.Range(1, 10).Select(t => WeeklyDungeonList.GetTrophy(Level.High, t))))
            {
                Assert.IsTrue(WeeklyDungeonList.IsTrophy(trophy));
                ReadWeenie(trophy);

                var match = Regex.Match(maelis, $@"VALUES \(4500470, 6, 1, {trophy}\);.*?4500100, (\d+)\)", RegexOptions.Singleline);
                Assert.IsTrue(match.Success, $"{trophy}");

                var coins = int.Parse(match.Groups[1].Value);
                Assert.IsTrue(coins > last, "A harder dungeon pays more");
                last = coins;
            }

            Assert.AreEqual(120, last);
            Assert.IsFalse(WeeklyDungeonList.IsTrophy(WeeklyDungeonList.MaelisClassId));
            Assert.IsFalse(WeeklyDungeonList.IsTrophy(WeeklyDungeonList.GetTrophy(Level.High, 10) + 1));
        }

        [TestMethod]
        public void TheRewardGrowsWithTheTier()
        {
            Assert.AreEqual((300_000_000L, 3_500_000L, 500L), WeeklyDungeonList.GetReward(1));
            Assert.AreEqual((2_200_000_000L, 280_000_000L, 25_000L), WeeklyDungeonList.GetReward(10));

            for (var t = 2; t <= 10; t++)
                Assert.IsTrue(WeeklyDungeonList.GetReward(t).Experience > WeeklyDungeonList.GetReward(t - 1).Experience && WeeklyDungeonList.GetReward(t).Luminance > WeeklyDungeonList.GetReward(t - 1).Luminance && WeeklyDungeonList.GetReward(t).Radiance > WeeklyDungeonList.GetReward(t - 1).Radiance);
        }

        [TestMethod]
        public void TheBossFitsThePlayers()
        {
            foreach (var dungeon in list.Weeks.SelectMany(w => w.Dungeons))
            {
                Assert.AreEqual(dungeon.Bosses.Values.First(), dungeon.GetBoss(0));
                Assert.AreEqual(dungeon.Bosses.Values.Last(), dungeon.GetBoss(999));

                foreach (var (from, boss) in dungeon.Bosses)
                    Assert.AreEqual(boss, dungeon.GetBoss(from));
            }

            Assert.AreEqual(1, WeeklyDungeonList.GetBossHealth(1));
            Assert.AreEqual(1, WeeklyDungeonList.GetBossHealth(0));
            Assert.AreEqual(2.2, WeeklyDungeonList.GetBossHealth(3), 0.0001);
        }

        [TestMethod]
        public void IfItsPlaceIsTakenTheBossAppearsNearby()
        {
            foreach (var dungeon in list.Weeks.SelectMany(w => w.Dungeons))
            {
                var places = WeeklyDungeonList.GetBossPlaces(dungeon).ToList();

                Assert.AreSame(dungeon.Boss, places[0]);
                Assert.AreEqual(dungeon.Monsters.Count + 1, places.Count);
                Assert.IsTrue(places.Zip(places.Skip(1)).All(p => p.First.DistanceTo(dungeon.Boss) <= p.Second.DistanceTo(dungeon.Boss)), dungeon.Name);
            }
        }

        [TestMethod]
        public void HalfMustFallAndOnlyThePaidGetLoot()
        {
            Assert.AreEqual(27, WeeklyDungeonList.GetNeeded(53));
            Assert.AreEqual(40, WeeklyDungeonList.GetNeeded(80));
            Assert.AreEqual(0, WeeklyDungeonList.GetLootRolls(0));
            Assert.AreEqual(5, WeeklyDungeonList.GetLootRolls(1));
            Assert.AreEqual(8, WeeklyDungeonList.GetLootRolls(2));
            Assert.AreEqual(20, WeeklyDungeonList.GetLootRolls(9));
        }

        [TestMethod]
        [DataRow(4_500_461u, false)]
        [DataRow(4_500_462u, true)]
        [DataRow(4_500_466u, true)]
        [DataRow(4_500_467u, false)]
        public void PortalsAndStonesAreKnown(uint weenie, bool expected) => Assert.AreEqual(expected, WeeklyDungeonList.IsPartOfPortal(weenie));

        [TestMethod]
        public void LowestLevels()
        {
            Assert.AreEqual(15, WeeklyDungeonList.GetLowestLevel(Level.Low, 1));
            Assert.AreEqual(80, WeeklyDungeonList.GetLowestLevel(Level.Middle, 1));
            Assert.AreEqual(275, WeeklyDungeonList.GetLowestLevel(Level.High, 1));
            Assert.AreEqual(0, WeeklyDungeonList.GetLowestLevel(Level.High, 2), "Somebody who was enlightened has a low level again");
        }

        [TestMethod]
        public void ACopyHasNoDoorsChestsOrMonsters()
        {
            Assert.IsTrue(WeeklyDungeons.IsKept(WeenieType.Portal, false));
            Assert.IsTrue(WeeklyDungeons.IsKept(WeenieType.Generic, false));

            foreach (var type in new[] { WeenieType.Door, WeenieType.Chest, WeenieType.Creature, WeenieType.Cow, WeenieType.Vendor, WeenieType.PressurePlate, WeenieType.Food })
                Assert.IsFalse(WeeklyDungeons.IsKept(type, false), $"{type}");

            Assert.IsFalse(WeeklyDungeons.IsKept(WeenieType.Generic, true), "A generator would bring monsters back");
        }

        [TestMethod]
        [DataRow(0f, 50f, 0f, "somewhere to the north")]
        [DataRow(200f, 0f, 0f, "far to the east")]
        [DataRow(0f, -50f, -12f, "somewhere to the south, below you")]
        [DataRow(2f, 2f, 12f, "above you")]
        public void TheWayToTheBoss(float x, float y, float z, string expected) =>
            Assert.AreEqual(expected, WeeklyRun.DescribeWay(new Position(0x01840101, 0, 0, 0, 0, 0, 0, 1), new Position(0x01840101, x, y, z, 0, 0, 0, 1)));

        [TestMethod]
        [DataRow("{}")]
        [DataRow("not json")]
        [DataRow("{\"tiers\": {}, \"weeks\": []}")]
        public void AMistakeIsFound(string json) => Assert.ThrowsExactly<InvalidDataException>(() => WeeklyDungeonList.Parse(json));
    }
}
