using System.Collections.Generic;
using System.Numerics;
using System.Threading;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.WorldObjects;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class VariationPositionTests
    {
        private const uint Cell = 0x01250100;

        private static Position At(float x, int? variation = null)
        {
            return new Position(Cell, new Vector3(x, 20, 0), Quaternion.Identity) { Variation = variation };
        }

        private static WorldObject NewObject()
        {
            return new GenericObject(new Weenie { WeenieClassId = 1, ClassName = "test", WeenieType = WeenieType.Generic }, new ObjectGuid(0x80000001));
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow(0)]
        [DataRow(5)]
        [DataRow(-3)]
        public void DerivedPositionsKeepTheVariation(int? variation)
        {
            var position = At(10, variation);

            Assert.AreEqual(variation, new Position(position).Variation);
            Assert.AreEqual(variation, position.InFrontOf(2).Variation);
            Assert.AreEqual(variation, position.InFrontOf(2, true).Variation);
        }

        [TestMethod]
        public void StatingAVariationKeepsOneAlreadyStated()
        {
            var unstated = At(10);
            unstated.StateVariation(5);
            Assert.AreEqual(5, unstated.Variation);

            var normalWorld = At(10, 0);
            normalWorld.StateVariation(5);
            Assert.AreEqual(0, normalWorld.Variation);
        }

        [TestMethod]
        public void EqualityFollowsTheVariation()
        {
            Assert.IsTrue(At(10, 5).Equals(At(10, 5)));
            Assert.IsFalse(At(10, 5).Equals(At(10, 0)));
            Assert.IsTrue(At(10, 5).Equals(At(10)), "a position that states no variation matches any");
        }

        [TestMethod]
        public void BiotaKeepsTheVariation()
        {
            var biota = new Biota();
            using var rwLock = new ReaderWriterLockSlim();

            biota.SetPosition(PositionType.Home, At(10, -3), rwLock);

            Assert.AreEqual(-3, biota.GetPosition(PositionType.Home, rwLock).Variation);
            Assert.AreEqual(-3, biota.PropertiesPosition[PositionType.Home].Clone().Variation);
        }

        [TestMethod]
        public void FirstLocationIsInTheNormalWorldUnlessStated()
        {
            var plain = NewObject();
            plain.Location = At(10);
            Assert.AreEqual(0, plain.Location.Variation);

            var placed = NewObject();
            placed.Location = At(10, 5);
            Assert.AreEqual(5, placed.Location.Variation);
        }

        [TestMethod]
        public void MovingKeepsTheVariation()
        {
            var wo = NewObject();
            wo.Location = At(10, 5);

            wo.Location = At(11);
            Assert.AreEqual(5, wo.Location.Variation);

            wo.Location = At(12, 0);
            Assert.AreEqual(0, wo.Location.Variation);
        }

        /// <summary>
        /// Teleport() sets the destination as the Location for one message and then sets the old one back
        /// </summary>
        [TestMethod]
        public void SwappingTheLocationAndBackKeepsTheOldVariation()
        {
            var wo = NewObject();
            wo.Location = At(10);

            var previous = wo.Location;
            wo.Location = At(50, 5);
            wo.Location = previous;

            Assert.AreEqual(0, wo.Location.Variation);
        }

        [TestMethod]
        public void LoadedLocationStatesItsVariation()
        {
            var old = NewObject();
            old.Biota.PropertiesPosition = new Dictionary<PositionType, PropertiesPosition>
            {
                [PositionType.Location] = new PropertiesPosition { ObjCellId = Cell, RotationW = 1 },
                [PositionType.Home] = new PropertiesPosition { ObjCellId = Cell, RotationW = 1 },
            };
            Assert.AreEqual(0, old.Location.Variation);
            Assert.IsNull(old.Home.Variation, "only the Location is made to state it");

            var saved = NewObject();
            saved.Biota.PropertiesPosition = new Dictionary<PositionType, PropertiesPosition>
            {
                [PositionType.Location] = new PropertiesPosition { ObjCellId = Cell, RotationW = 1, Variation = 5 },
            };

            // moved before the Location was ever read
            saved.Location = At(11);
            Assert.AreEqual(5, saved.Location.Variation);
            Assert.AreEqual(5, saved.GetAllPositions()[PositionType.Location].Variation);
        }
    }
}
