using System;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Server.Entity;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class GearTests
    {
        [TestMethod]
        [DataRow(EquipMask.HeadWear, CoverageMask.Head, 0x4000u)]
        [DataRow(EquipMask.ChestArmor | EquipMask.AbdomenArmor, CoverageMask.OuterwearChest | CoverageMask.OuterwearAbdomen | CoverageMask.Unknown, 0xC00u)]
        [DataRow(EquipMask.FingerWear, (CoverageMask)0, 3u << 20)]
        [DataRow(EquipMask.Cloak, CoverageMask.OuterwearChest, 1u << 23)]
        [DataRow(EquipMask.MeleeWeapon, (CoverageMask)0, 0u)]
        [DataRow(EquipMask.Shield, (CoverageMask)0, 0u)]
        public void GetParts_KnowsWhatClashes(EquipMask slots, CoverageMask covers, uint expected)
        {
            Assert.AreEqual(expected, Gear.GetParts(slots, covers));
        }

        [TestMethod]
        public void GetParts_OfJewelryAreNoPartsOfTheBody()
        {
            var body = Enum.GetValues<CoverageMask>().Aggregate(0u, (all, part) => all | (uint)part);

            foreach (var slot in new[] { EquipMask.NeckWear, EquipMask.WristWear, EquipMask.FingerWear, EquipMask.TrinketOne, EquipMask.Cloak })
                Assert.AreEqual(0u, Gear.GetParts(slot, 0) & body);
        }

        [TestMethod]
        // the tools: 0 main, 1 lower, 2 middle
        [DataRow(EquipMask.ChestArmor | EquipMask.AbdomenArmor | EquipMask.UpperArmArmor, "OuterwearChest 0")]
        [DataRow(EquipMask.UpperArmArmor | EquipMask.LowerArmArmor, "OuterwearUpperArms 0, OuterwearLowerArms 1")]
        [DataRow(EquipMask.AbdomenArmor | EquipMask.UpperLegArmor | EquipMask.LowerLegArmor, "OuterwearAbdomen 0, OuterwearLowerLegs 1, OuterwearUpperLegs 2")]
        [DataRow(EquipMask.LowerLegArmor | EquipMask.FootWear, "Feet 1")]
        [DataRow(EquipMask.HeadWear, "")]
        public void GetCuts_AreThoseOfTailoring(EquipMask slots, string expected)
        {
            Assert.AreEqual(expected, string.Join(", ", Gear.GetCuts(slots, 0xFFFFFF).Select(c => $"{(CoverageMask)c[0]} {c[1]}")));
        }

        [TestMethod]
        public void GetCuts_LeavesOutWhatChangesNothing()
        {
            Assert.AreEqual(0, Gear.GetCuts(EquipMask.ChestArmor, (uint)CoverageMask.OuterwearChest).Length);
        }
    }
}
