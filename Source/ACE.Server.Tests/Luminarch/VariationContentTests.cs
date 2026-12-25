using System.Collections.Generic;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Database.Adapter;
using ACE.Database.Models.World;
using ACE.Entity;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Factories;
using ACE.Server.Managers;

using ShardBiota = ACE.Database.Models.Shard.Biota;

namespace ACE.Server.Tests.Luminarch
{
    /// <summary>
    /// What a copy of an area is filled with, and how positions in it are saved. These need no database.
    /// </summary>
    [TestClass]
    public class VariationContentTests
    {
        private static LandblockInstance Instance(uint guid, uint wcid, bool child, params uint[] children)
        {
            return new LandblockInstance
            {
                Guid = guid, WeenieClassId = wcid, IsLinkChild = child, ObjCellId = 0x8A020001, OriginX = 1, OriginY = 2, OriginZ = 3, AnglesW = 1, AnglesX = 4, AnglesY = 5, AnglesZ = 6,
                LandblockInstanceLink = children.Select(c => new LandblockInstanceLink { ParentGuid = guid, ChildGuid = c }).ToList(),
            };
        }

        [TestMethod]
        public void CopiedInstancesHaveTheirOwnGuidsAndLinks()
        {
            var source = new List<LandblockInstance>
            {
                Instance(0x78A02000, 10, false, 0x78A02001, 0x78A02002),
                Instance(0x78A02001, 11, true, 0x78A02002),
                Instance(0x78A02002, 12, true),
                Instance(0x78A02003, 99, false),
            };

            var copy = VariationInstances.Copy(source, i => i.WeenieClassId != 99);

            CollectionAssert.AreEqual(new uint[] { 10, 11, 12 }, copy.Select(i => i.WeenieClassId).ToArray());
            Assert.IsTrue(copy.All(i => VariationGuids.IsTemporary(new ObjectGuid(i.Guid))));
            Assert.AreEqual(3, copy.Select(i => i.Guid).Distinct().Count());
            CollectionAssert.AreEqual(new[] { copy[1].Guid, copy[2].Guid }, copy[0].LandblockInstanceLink.Select(l => l.ChildGuid).ToArray());
            CollectionAssert.AreEqual(new[] { copy[2].Guid }, copy[1].LandblockInstanceLink.Select(l => l.ChildGuid).ToArray());
            Assert.IsTrue(copy.All(i => i.LandblockInstanceLink.All(l => l.ParentGuid == i.Guid)));
            Assert.IsTrue(copy[1].IsLinkChild);
            Assert.AreEqual((1f, 2f, 3f, 1f, 4f, 5f, 6f), (copy[0].OriginX, copy[0].OriginY, copy[0].OriginZ, copy[0].AnglesW, copy[0].AnglesX, copy[0].AnglesY, copy[0].AnglesZ));

            source[0].PortalVariation = 5;
            Assert.AreEqual(5, VariationInstances.Copy(source, _ => true)[0].PortalVariation);

            // the cached originals are as they were
            CollectionAssert.AreEqual(new uint[] { 0x78A02000, 0x78A02001, 0x78A02002, 0x78A02003 }, source.Select(i => i.Guid).ToArray());
            CollectionAssert.AreEqual(new uint[] { 0x78A02001, 0x78A02002 }, source[0].LandblockInstanceLink.Select(l => l.ChildGuid).ToArray());

            Assert.IsFalse(copy.Select(i => i.Guid).Intersect(VariationInstances.Copy(source, _ => true).Select(i => i.Guid)).Any(), "two copies share a guid");
        }

        [TestMethod]
        public void TemporaryGuidsAreOfPlacedObjectsButOfNoLandblock()
        {
            var guid = VariationGuids.Next();

            Assert.IsTrue(guid.IsStatic());
            Assert.IsFalse(guid.IsDynamic());

            // a placed object's guid is 7, then its landblock, then a number
            Assert.IsFalse(VariationGuids.IsTemporary(new ObjectGuid(0x7FEFEFFF)), "the last placed object of the last landblock");
            Assert.IsFalse(VariationGuids.IsTemporary(new ObjectGuid(ObjectGuid.DynamicMin)));
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow(0)]
        [DataRow(7)]
        public void TheVariationGoesToTheDatabaseAndBack(int? variation)
        {
            var biota = new Biota
            {
                Id = 0x80000001,
                PropertiesPosition = new Dictionary<PositionType, PropertiesPosition> { [PositionType.Location] = new PropertiesPosition { ObjCellId = 0x8A020001, RotationW = 1, Variation = variation } },
            };

            var row = BiotaConverter.ConvertFromEntityBiota(biota);
            Assert.AreEqual(variation, row.BiotaPropertiesPosition.Single().Variation);
            Assert.AreEqual(variation, BiotaConverter.ConvertToEntityBiota(row).PropertiesPosition[PositionType.Location].Variation);

            // a row that is there already, from another variation
            var existing = new ShardBiota { Id = biota.Id };
            existing.BiotaPropertiesPosition.Add(new ACE.Database.Models.Shard.BiotaPropertiesPosition { ObjectId = biota.Id, PositionType = (ushort)PositionType.Location, Variation = 3 });
            BiotaUpdater.UpdateDatabaseBiota(null, biota, existing);
            Assert.AreEqual(variation, existing.BiotaPropertiesPosition.Single().Variation);
        }

        [TestMethod]
        public void OtherVariationsAreOutOfRange()
        {
            var here = new Position(0x8A020001, 10, 10, 0, 0, 0, 0, 1) { Variation = 1 };
            var same = new Position(0x8A020001, 13, 14, 0, 0, 0, 0, 1) { Variation = 1 };
            var other = new Position(same) { Variation = 2 };

            Assert.AreEqual((5f, 25f, 5f, 25f), (here.DistanceTo(same), here.SquaredDistanceTo(same), here.Distance2D(same), here.Distance2DSquared(same)));
            Assert.AreEqual((float.MaxValue, float.MaxValue, float.MaxValue, float.MaxValue), (here.DistanceTo(other), here.SquaredDistanceTo(other), here.Distance2D(other), here.Distance2DSquared(other)));
        }
    }
}
