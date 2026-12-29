using System.Collections.Generic;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class DungeonSpawnTests
    {
        [TestMethod]
        [DataRow(DungeonSpawns.DefaultDungeons, "002B:2 0064:2 00C8:2")]
        [DataRow("0x01ac:3, 002B:9", "01AC:3 002B:5")]
        [DataRow("2B:2,002B,002B:1,002B:x,:2,002B:-2,002B:2:2,", "")]
        [DataRow(null, "")]
        public void MistakesInTheListAreLeftOut(string text, string expected)
        {
            Assert.AreEqual(expected, string.Join(' ', DungeonSpawns.Parse(text).Select(d => $"{d.Key:X4}:{d.Value}")));
        }

        [TestMethod]
        [DataRow(2, 2)]
        [DataRow(100, 20)]
        [DataRow(0, 1)]
        [DataRow(-1, 1)]
        [DataRow(double.NaN, 1)]
        [DataRow(0.01, 0.1)]
        public void SpeedStaysWithinItsLimits(double setting, double expected)
        {
            Assert.AreEqual(expected, DungeonSpawns.GetSpeed(setting));
        }

        [TestMethod]
        public void OnlyMonstersCount()
        {
            static Weenie Make(WeenieType type, bool? attackable) =>
                new() { WeenieType = type, PropertiesBool = attackable is bool value ? new Dictionary<PropertyBool, bool> { [PropertyBool.Attackable] = value } : null };

            Assert.IsTrue(DungeonSpawns.IsCreature(Make(WeenieType.Creature, true)));
            Assert.IsTrue(DungeonSpawns.IsCreature(Make(WeenieType.Creature, null)));
            Assert.IsFalse(DungeonSpawns.IsCreature(Make(WeenieType.Creature, false)), "an NPC");
            Assert.IsFalse(DungeonSpawns.IsCreature(Make(WeenieType.Chest, null)));
            Assert.IsFalse(DungeonSpawns.IsCreature(null));
        }
    }
}
