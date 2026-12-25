using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Physics;
using ACE.Server.Physics.Common;
using ACE.Server.Physics.Util;
using ACE.Server.Tests.Physics.Library;
using ACE.Server.WorldObjects;

using Position = ACE.Entity.Position;
using PhysicsPosition = ACE.Server.Physics.Common.Position;

namespace ACE.Server.Tests.Luminarch
{
    /// <summary>
    /// Copies of the same area, loaded side by side in the server's physics. These need the dat files.<para />
    /// Each test uses variations of its own, so none finds another's landblocks.
    /// </summary>
    [TestClass]
    public class VariationWorldTests
    {
        private const uint Dungeon = 0x8A020000;
        private const uint Town = 0xA9B40000;       // Holtburg: buildings and open ground

        private static uint nextGuid = 0x8E000001;

        [ClassInitialize]
        public static void RequireDats(TestContext _) => DatFiles.Require();

        private static Creature NewCreature(Position location)
        {
            var weenie = new Weenie
            {
                WeenieClassId = 1,
                ClassName = "variation test",
                WeenieType = WeenieType.Creature,
                PropertiesDID = new Dictionary<PropertyDataId, uint> { [PropertyDataId.Setup] = 0x02000001, [PropertyDataId.MotionTable] = 0x09000001 },
                PropertiesInt = new Dictionary<PropertyInt, int>
                {
                    [PropertyInt.PhysicsState] = (int)(PhysicsState.Gravity | PhysicsState.ReportCollisions),
                    [PropertyInt.ItemType] = (int)ItemType.Creature,
                },
                PropertiesString = new Dictionary<PropertyString, string> { [PropertyString.Name] = "variation test" },
            };

            var creature = new Creature(weenie, new ObjectGuid(nextGuid++)) { Location = new Position(location) };
            creature.InitPhysicsObj();
            return creature;
        }

        private static Creature Place(Position location)
        {
            var creature = NewCreature(location);
            Assert.IsTrue(creature.AddPhysicsObj(), $"no place at {location.ToLOCString()} in variation {location.Variation}");
            return creature;
        }

        private static Position In(Position position, int variation) => new Position(position) { Variation = variation };

        private static Position DungeonSpot(int variation)
        {
            foreach (var cell in LScape.get_landblock(Dungeon, variation).get_envcells())
            {
                var spot = new Position(cell.ID, cell.Pos.Frame.Origin + new Vector3(0, 0, 0.01f), Quaternion.Identity) { Variation = variation };
                var creature = NewCreature(spot);

                if (!creature.AddPhysicsObj())
                    continue;

                var found = creature.PhysicsObj.Position.ACEPosition();
                creature.PhysicsObj.DestroyObject();
                return found;
            }

            throw new AssertFailedException("no place found in the dungeon");
        }

        private static Position TownSpot(float x, float y, int variation)
        {
            var z = LScape.get_landblock(Town, variation).GetZ(new Vector3(x, y, 0)) + 0.01f;
            return new Position(Town, new Vector3(x, y, z), Quaternion.Identity) { Variation = variation };
        }

        [TestMethod]
        [DataRow(Dungeon)]
        [DataRow(Town)]
        public void EachVariationHasCellsOfItsOwn(uint id)
        {
            var normal = LScape.get_landblock(id, 0);
            var copy = LScape.get_landblock(id, 101);

            Assert.AreNotSame(normal, copy);
            Assert.AreSame(copy, LScape.get_landblock(id, 101));
            Assert.AreEqual(101, copy.Variation);

            var normalRooms = normal.get_envcells();
            var rooms = copy.get_envcells();

            Assert.AreEqual(normalRooms.Count, rooms.Count);
            Assert.IsGreaterThan(10, rooms.Count);

            for (var i = 0; i < rooms.Count; i++)
            {
                Assert.AreNotSame(normalRooms[i], rooms[i]);
                Assert.IsFalse(rooms[i].Equals(normalRooms[i]));
                Assert.IsTrue(rooms[i].VisibleCells.Values.All(c => c == null || c.Variation == 101), "a room sees into another variation");
                Assert.IsTrue(normalRooms[i].VisibleCells.Values.All(c => c == null || c.Variation == 0), "a room of the normal world sees into a variation");
                Assert.IsTrue(rooms[i].StaticObjects.All(o => o.ShadowObjects.Values.All(s => s.Cell == null || s.Cell.Variation == 101)));
            }

            Assert.IsTrue(copy.LandCells.Values.All(c => c.Variation == 101));
            Assert.IsTrue(copy.Buildings.SelectMany(b => b.get_building_cells()).All(c => c.Variation == 101));
            Assert.IsTrue(copy.StaticObjects.Concat(copy.Scenery).All(o => o.ShadowObjects.Values.All(s => s.Cell == null || s.Cell.Variation == 101)));
        }

        [TestMethod]
        public void ObjectsInDifferentCopiesOfADungeonDoNotMeet()
        {
            AssertCopiesAreApart(DungeonSpot(201), 201, 202);
        }

        [TestMethod]
        public void ObjectsInDifferentCopiesOfATownDoNotMeet()
        {
            AssertCopiesAreApart(TownSpot(100, 100, 211), 211, 212);
        }

        private static void AssertCopiesAreApart(Position spot, int first, int second)
        {
            var a = Place(In(spot, first));
            var b = Place(In(spot, second));
            var place = a.PhysicsObj.Position.Frame.Origin;

            Assert.IsLessThan(0.01f, Vector3.Distance(place, b.PhysicsObj.Position.Frame.Origin), "an object in another copy was in the way");

            // the same place in the same copy is taken, so the check above can fail
            var c = NewCreature(In(spot, second));
            if (c.AddPhysicsObj())
                Assert.IsGreaterThan(0.1f, Vector3.Distance(place, c.PhysicsObj.Position.Frame.Origin), "two objects stand in one place");
            else
                c = null;

            foreach (var (wo, variation) in new[] { (a, first), (b, second) })
            {
                Assert.AreEqual(variation, wo.Location.Variation);
                Assert.AreEqual(variation, wo.Home.Variation);
                Assert.AreEqual(variation, wo.PhysicsObj.CurCell.Variation);
                Assert.AreEqual(variation, wo.PhysicsObj.CurLandblock.Variation);
                Assert.IsTrue(wo.PhysicsObj.ShadowObjects.Values.All(s => s.Cell.Variation == variation));
            }

            Assert.IsFalse(Seen(a).Contains(b.PhysicsObj));
            Assert.IsFalse(Seen(b).Contains(a.PhysicsObj));

            if (c != null)
                Assert.IsTrue(Seen(b).Contains(c.PhysicsObj), "objects in one copy see each other");
        }

        private static List<PhysicsObj> Seen(Creature creature)
        {
            return creature.PhysicsObj.ObjMaint.GetVisibleObjects(creature.PhysicsObj.CurCell);
        }

        [TestMethod]
        public void WalkingOverALandblockBorderStaysInTheCopy()
        {
            // the border with the landblock to the east
            var creature = Place(TownSpot(191.8f, 100, 301));
            var obj = creature.PhysicsObj;

            Assert.IsTrue(obj.ShadowObjects.Values.Any(s => s.Cell.ID >> 16 != Town >> 16), "the object doesn't reach over the border");
            Assert.IsTrue(obj.ShadowObjects.Values.All(s => s.Cell.Variation == 301));

            var goal = new PhysicsPosition(obj.Position);
            goal.Frame.Origin.X += 2;

            var transition = obj.transition(obj.Position, goal, false);

            Assert.IsNotNull(transition);
            Assert.AreNotEqual(Town >> 16, transition.SpherePath.CurCell.ID >> 16, "the object didn't cross the border");
            Assert.AreEqual(301, transition.SpherePath.CurCell.Variation);

            obj.SetPositionInternal(transition);

            Assert.AreEqual(301, obj.CurCell.Variation);
            Assert.AreEqual(301, obj.CurLandblock.Variation);
            Assert.AreEqual(301, obj.Position.ACEPosition().Variation);
        }

        [TestMethod]
        public void TeleportingToTheSamePlaceInAnotherCopyMovesTheObject()
        {
            var spot = DungeonSpot(401);
            var creature = Place(spot);
            var obj = creature.PhysicsObj;
            var oldCell = obj.CurCell;
            var oldLandblock = obj.CurLandblock;

            var result = obj.SetPosition(new SetPosition(new PhysicsPosition(In(spot, 402)), SetPositionFlags.Teleport | SetPositionFlags.Placement | SetPositionFlags.Slide));

            Assert.AreEqual(SetPositionError.OK, result);
            Assert.AreEqual(oldCell.ID, obj.CurCell.ID);
            Assert.AreEqual(402, obj.CurCell.Variation);
            Assert.AreEqual(402, obj.CurLandblock.Variation);
            Assert.IsTrue(obj.ShadowObjects.Values.All(s => s.Cell.Variation == 402));

            Assert.IsFalse(oldCell.ObjectList.Contains(obj), "the object is still in the old cell");
            Assert.IsFalse(oldCell.ShadowObjectList.Any(s => s.PhysicsObj == obj), "the object can still be run into in the old copy");
            Assert.IsFalse(oldLandblock.ServerObjects.Contains(obj), "the object is still in the old landblock");
        }

        [TestMethod]
        public void SettingThePositionToTheSameCellInAnotherCopyChangesTheCell()
        {
            var spot = DungeonSpot(411);
            var obj = Place(spot).PhysicsObj;
            var cell = obj.CurCell.ID;

            obj.set_current_pos(new PhysicsPosition(In(spot, 412)));

            Assert.AreEqual(cell, obj.CurCell.ID);
            Assert.AreEqual(412, obj.Position.Variation);
            Assert.AreEqual(412, obj.CurCell.Variation);
        }

        [TestMethod]
        public void NothingIsNearSomethingInAnotherCopy()
        {
            var spot = TownSpot(100, 100, 421);
            var a = Place(spot);
            var b = Place(In(spot, 422));

            PhysicsPosition from = a.PhysicsObj.Position, to = b.PhysicsObj.Position;

            Assert.AreEqual(float.MaxValue, from.Distance(to));
            Assert.AreEqual(float.MaxValue, from.DistanceSquared(to));
            Assert.AreEqual(float.MaxValue, from.Distance2DSquared(to));
            Assert.AreEqual(float.MaxValue, a.GetCylinderDistance(b));
            Assert.AreEqual(float.MaxValue, a.PhysicsObj.get_distance_to_object(b.PhysicsObj, true));
            Assert.AreEqual(float.MaxValue, a.PhysicsObj.get_distance_sq_to_object(b.PhysicsObj, true));

            var near = new PhysicsPosition(from);
            near.Frame.Origin.X += 3;
            Assert.AreEqual(3, from.Distance(near), 0.01f);
        }

        [TestMethod]
        public void AWalkToAnUnstatedPositionStaysInTheCopy()
        {
            var creature = Place(TownSpot(100, 100, 431));

            // as a script gives it
            var goal = TownSpot(105, 100, 431);
            goal.Variation = null;

            creature.MoveTo(goal);

            var walk = creature.PhysicsObj.MovementManager.MoveToManager;
            Assert.AreEqual(431, walk.CurrentTargetPosition.Variation);
            Assert.IsLessThan(6f, walk.GetCurrentDistance());
        }

        [TestMethod]
        public void AWatcherIsToldOnceWhenItsTargetChangesCopies()
        {
            var spot = TownSpot(100, 100, 441);
            var target = Place(spot).PhysicsObj;

            target.add_voyeur(1, 0.5f, 0);
            var watcher = target.TargetManager.VoyeurTable[1];
            Assert.AreEqual(441, watcher.LastSentPosition.Variation);

            target.set_current_pos(new PhysicsPosition(In(spot, 442)));
            target.TargetManager.CheckAndUpdateVoyeur(watcher);

            Assert.AreEqual(442, watcher.LastSentPosition.Variation);
        }

        [TestMethod]
        public void OnlyATeleportWithinTheLandblockStaysInTheCopy()
        {
            var creature = Place(TownSpot(100, 100, 451));

            var near = TownSpot(20, 20, 0);
            near.Variation = null;
            creature.StayInVariation(near);
            Assert.AreEqual(451, near.Variation);

            var far = new Position(Dungeon | 0x100, Vector3.Zero, Quaternion.Identity);
            creature.StayInVariation(far);
            Assert.IsNull(far.Variation);

            var stated = TownSpot(20, 20, 0);
            creature.StayInVariation(stated);
            Assert.AreEqual(0, stated.Variation);
        }

        [TestMethod]
        public void APhysicsPositionKeepsTheVariation()
        {
            Assert.AreEqual(5, TownSpot(20, 20, 5).PhysPosition().Variation);
        }

        [TestMethod]
        public void LandblockGroupsHoldOneVariation()
        {
            var id = new LandblockId(Town | 0xFFFF);
            var east = new LandblockId((byte)(id.LandblockX + 1), id.LandblockY);

            var group = new LandblockGroup(LandblockManager.GetLandblock(id, 501, false));

            Assert.IsTrue(group.ShouldBeAddedToThisLandblockGroup(LandblockManager.GetLandblock(east, 501, false)));
            Assert.IsFalse(group.ShouldBeAddedToThisLandblockGroup(LandblockManager.GetLandblock(east, 502, false)));
            Assert.IsFalse(group.ShouldBeAddedToThisLandblockGroup(LandblockManager.GetLandblock(id, 502, false)));
        }

        [TestMethod]
        public void NeighboursAreOfTheSameVariation()
        {
            var landblock = LandblockManager.GetLandblock(new LandblockId(Town | 0xFFFF), 601, true);

            Assert.HasCount(8, landblock.Adjacents);
            Assert.IsTrue(landblock.Adjacents.All(a => a.Variation == 601));
            Assert.IsTrue(landblock.PhysicsLandblock.get_adjacents().All(a => a.Variation == 601));
        }

        [TestMethod]
        public void UnloadingACopyLeavesTheOthers()
        {
            var id = new LandblockId(Dungeon | 0xFFFF);
            var kept = LandblockManager.GetLandblock(id, 702, false);
            var normal = LandblockManager.GetLandblock(id, false);
            _ = AdjustCell.Get(id.Landblock, 702);

            var weak = LoadAndUnload(id, 701);

            Assert.AreSame(kept, LandblockManager.GetLandblock(id, 702, false));
            Assert.AreSame(normal, LandblockManager.GetLandblock(id, false));
            Assert.IsTrue(AdjustCell.AdjustCells.ContainsKey((id.Landblock, 702)));
            Assert.IsFalse(AdjustCell.AdjustCells.ContainsKey((id.Landblock, 701)));

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            Assert.IsFalse(weak.IsAlive, "the unloaded copy stays in memory");

            Assert.AreNotSame(kept, LandblockManager.GetLandblock(id, 701, false), "it loads again when asked for");
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static WeakReference LoadAndUnload(LandblockId id, int variation)
        {
            const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

            var landblock = LandblockManager.GetLandblock(id, variation, false);
            landblock.PhysicsLandblock.get_envcells();
            _ = AdjustCell.Get(id.Landblock, variation);

            // as if nobody had been there for a while
            typeof(ACE.Server.Entity.Landblock).GetField("lastActiveTime", hidden).SetValue(landblock, DateTime.MinValue);

            // the tick puts a new landblock in a group, and takes it out of the pending ones
            typeof(LandblockManager).GetMethod("ProcessPendingLandblockGroupAdditions", hidden).Invoke(null, null);
            LandblockManager.AddToDestructionQueue(landblock);

            // unloading queues a save: a queue that was never started takes it, and nothing is written
            var shard = typeof(DatabaseManager).GetProperty(nameof(DatabaseManager.Shard));
            var oldShard = DatabaseManager.Shard;
            shard.SetValue(null, Activator.CreateInstance(typeof(SerializedShardDatabase), hidden, null, [null], null));
            try
            {
                typeof(LandblockManager).GetMethod("UnloadLandblocks", hidden).Invoke(null, null);
            }
            finally
            {
                shard.SetValue(null, oldShard);
            }

            Assert.DoesNotContain(landblock, LandblockManager.GetLoadedLandblocks());
            return new WeakReference(landblock);
        }

        [TestMethod]
        [DataRow(Dungeon, "dungeon")]
        [DataRow(Town, "town")]
        public void MemoryOfACopy(uint id, string what)
        {
            const int copies = 20;

            LScape.get_landblock(id, 801).get_envcells();   // whatever is shared is loaded now
            var before = GC.GetTotalMemory(true);

            for (var i = 0; i < copies; i++)
                LScape.get_landblock(id, 802 + i).get_envcells();

            Console.WriteLine($"{what}: {(GC.GetTotalMemory(true) - before) / copies / 1024:N0} KB a copy, {LScape.get_landblock(id, 801).get_envcells().Count} rooms");
        }
    }
}
