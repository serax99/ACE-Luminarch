using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Common;
using ACE.Database;
using ACE.Database.Models.World;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Factories;
using ACE.Server.Managers;
using ACE.Server.Physics.Managers;
using ACE.Server.Tests.Physics.Library;
using ACE.Server.WorldObjects;

using HousePortal = ACE.Server.WorldObjects.HousePortal;

namespace ACE.Server.Tests.Luminarch
{
    /// <summary>
    /// Copies of real areas, filled from the world database and run by the server's own tick.<para />
    /// These need the dat files, and LUMINARCH_TEST_CONFIG: the path of a Config.js whose databases are only for tests, as things are saved in them.
    /// </summary>
    [TestClass]
    public class VariationDatabaseTests
    {
        private const ushort Dungeon = 0x8A02;      // Facility Hub
        private const ushort Town = 0xA9B4;         // Holtburg

        private static bool started;

        [ClassInitialize]
        public static void StartServer(TestContext _)
        {
            DatFiles.Require();

            var config = Environment.GetEnvironmentVariable("LUMINARCH_TEST_CONFIG");
            if (string.IsNullOrEmpty(config))
                Assert.Inconclusive("LUMINARCH_TEST_CONFIG is not set");

            ConfigManager.Initialize(config);
            DatabaseManager.Initialize();
            DatabaseManager.Start();
            started = true;
            PropertyManager.Initialize();
            GuidManager.Initialize();
            EventManager.Initialize();
        }

        [ClassCleanup]
        public static void StopServer()
        {
            if (started)
                DatabaseManager.Stop();
        }

        [TestCleanup]
        public void NothingLostItsVariation()
        {
            Assert.AreEqual(0, Landblock.VariationErrors);
        }

        private static Landblock Load(ushort id, int variation)
        {
            var landblock = LandblockManager.GetLandblock(new LandblockId((uint)id << 16 | 0xFFFF), variation, false);
            var timeout = Stopwatch.StartNew();

            while (!landblock.CreateWorldObjectsCompleted)
            {
                Assert.IsLessThan(30, timeout.Elapsed.TotalSeconds, $"{id:X4} did not load");
                LandblockManager.Tick(0);
                Thread.Sleep(5);
            }

            return landblock;
        }

        private static void Run(double seconds)
        {
            var time = Stopwatch.StartNew();

            while (time.Elapsed.TotalSeconds < seconds)
            {
                WorldManager.ActionQueue.RunActions();  // what is in containers is loaded through this
                LandblockManager.Tick(0);
                Thread.Sleep(15);
            }
        }

        /// <summary>
        /// Unloads a landblock as if nobody had been there for a while
        /// </summary>
        private static void Unload(Landblock landblock)
        {
            typeof(Landblock).GetField("lastActiveTime", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(landblock, DateTime.MinValue);
            LandblockManager.AddToDestructionQueue(landblock);
            LandblockManager.Tick(0);

            Assert.DoesNotContain(landblock, LandblockManager.GetLoadedLandblocks());
        }

        private static void WaitForSaves()
        {
            var saved = new ManualResetEventSlim();
            DatabaseManager.Shard.GetCurrentQueueWaitTime(_ => saved.Set());
            Assert.IsTrue(saved.Wait(10000));
        }

        private static List<WorldObject> Placed(Landblock landblock)
        {
            return landblock.GetAllWorldObjectsForDiagnostics().Where(w => w.Guid.IsStatic()).ToList();
        }

        /// <summary>
        /// A house or part of one, and whatever is linked to it
        /// </summary>
        private static bool IsHousing(WorldObject wo)
        {
            return (wo.ParentLink != null && IsHousing(wo.ParentLink)) || wo is House or SlumLord or Hook or Storage or HousePortal || wo.WeenieType == WeenieType.BootSpot;
        }

        private static void AssertAllIn(Landblock landblock, int variation)
        {
            foreach (var wo in landblock.GetAllWorldObjectsForDiagnostics())
            {
                var what = $"{wo.Name} 0x{wo.Guid} in {landblock.Id.Landblock:X4}";

                Assert.AreEqual(variation, wo.Location.Variation, what);
                Assert.AreSame(landblock, wo.CurrentLandblock, what);

                if (wo.PhysicsObj.CurCell == null)
                    continue;   // linkspots are never put in a cell

                Assert.AreEqual(variation, wo.PhysicsObj.Position.Variation, what);
                Assert.AreEqual(variation, wo.PhysicsObj.CurCell.Variation, what);
                Assert.IsTrue(wo.PhysicsObj.ObjMaint.GetKnownObjectsValues().All(o => o.Position.Variation == variation), what + " knows an object of another copy");
            }
        }

        [TestMethod]
        [DataRow(Dungeon)]
        [DataRow(Town)]
        [DataRow((ushort)0x0007)]
        [DataRow((ushort)0x01E3)]
        [DataRow((ushort)0x7F04)]
        public void ACopyHasTheObjectsOfTheNormalWorld(ushort id)
        {
            var normal = Load(id, 0);
            var first = Load(id, 1);
            var second = Load(id, 2);

            Run(6);     // generators spawn

            var expected = Placed(normal).Where(w => !IsHousing(w)).Select(w => w.WeenieClassId).Order().ToList();
            Console.WriteLine($"{id:X4}: {expected.Count} placed, {string.Join(" / ", new[] { normal, first, second }.Select(l => l.GetAllWorldObjectsForDiagnostics().Count))} in all");
            Assert.IsNotEmpty(expected);

            foreach (var copy in new[] { first, second })
            {
                var placed = Placed(copy);

                Assert.IsTrue(placed.All(w => VariationGuids.IsTemporary(w.Guid)));
                Assert.IsFalse(placed.Any(IsHousing));
                CollectionAssert.AreEqual(expected, placed.Select(w => w.WeenieClassId).Order().ToList());

                // as many things came from generators, give or take what is random
                var spawned = copy.GetAllWorldObjectsForDiagnostics().Count - placed.Count;
                var normallySpawned = normal.GetAllWorldObjectsForDiagnostics().Count(w => !w.Guid.IsStatic());

                Assert.IsLessThanOrEqualTo(Math.Max(5, normallySpawned / 4), Math.Abs(spawned - normallySpawned), $"{spawned} spawned, {normallySpawned} in the normal world");
            }

            AssertAllIn(normal, 0);
            AssertAllIn(first, 1);
            AssertAllIn(second, 2);

            Assert.IsFalse(first.GetAllWorldObjectsForDiagnostics().Select(w => w.Guid).Intersect(second.GetAllWorldObjectsForDiagnostics().Select(w => w.Guid)).Any());
        }

        [TestMethod]
        public void ADroppedItemIsSavedInItsVariationOnly()
        {
            Load(Dungeon, 0);

            var item = WorldObjectFactory.CreateNewWorldObject(273);    // pyreal
            item.Location = new Position(0x8A0201C2, 59.822445f, -59.574703f, 0.005f, 0, 0, 0, 1) { Variation = 5 };
            Assert.IsTrue(item.EnterWorld());

            item.SaveBiotaToDatabase();

            WaitForSaves();

            try
            {
                var shard = DatabaseManager.Shard.BaseDatabase;

                Assert.IsFalse(shard.GetDynamicObjectsByLandblock(Dungeon, 0).Any(b => b.Id == item.Guid.Full), "the item is in the normal world too");
                Assert.IsFalse(shard.GetDynamicObjectsByLandblock(Dungeon, 6).Any(b => b.Id == item.Guid.Full));

                var row = shard.GetDynamicObjectsByLandblock(Dungeon, 5).Single(b => b.Id == item.Guid.Full);
                Assert.AreEqual(5, WorldObjectFactory.CreateWorldObject(row).Location.Variation);
            }
            finally
            {
                item.Destroy();
            }
        }

        [TestMethod]
        public void ACorpseComesBackInItsVariationWithItsItems()
        {
            const int variation = 7;

            Load(Dungeon, variation);

            var corpse = (Corpse)WorldObjectFactory.CreateNewWorldObject(DatabaseManager.World.GetCachedWeenie("corpse"));
            corpse.Name = "Corpse of a test";
            corpse.Level = 50;
            corpse.TimeToRot = 3600;
            corpse.VictimId = 0x50000001;
            corpse.Location = new Position(0x8A0201C2, 59.822445f, -59.574703f, 0.005f, 0, 0, 0, 1) { Variation = variation };

            var item = WorldObjectFactory.CreateNewWorldObject(273);    // pyreal
            Assert.IsTrue(corpse.TryAddToInventory(item));
            Assert.IsTrue(corpse.EnterWorld());

            // as Creature.CreateCorpse does
            corpse.SaveBiotaToDatabase();
            item.SaveBiotaToDatabase();
            Run(0.5);

            Unload(corpse.CurrentLandblock);
            WaitForSaves();

            var again = Load(Dungeon, variation);
            Run(2);

            var returned = again.GetObject(corpse.Guid) as Corpse;

            try
            {
                Assert.IsNotNull(returned, "the corpse is gone");
                Assert.AreNotSame(corpse, returned);
                Assert.AreEqual(variation, returned.Location.Variation);
                Assert.IsTrue(returned.InventoryLoaded);
                Assert.IsTrue(returned.Inventory.ContainsKey(item.Guid), "the corpse has lost its item");

                foreach (var other in new[] { 0, variation + 1 })
                {
                    var landblock = Load(Dungeon, other);
                    Run(1);
                    Assert.IsNull(landblock.GetObject(corpse.Guid), $"the corpse is in {other} too");
                }
            }
            finally
            {
                (returned ?? corpse).Destroy();
            }
        }

        /// <summary>
        /// What a list of instances looks like, whatever its guids are
        /// </summary>
        private static List<string> Describe(List<LandblockInstance> instances)
        {
            var wcids = instances.ToDictionary(i => i.Guid, i => i.WeenieClassId);

            return instances.Select(i => $"{i.WeenieClassId} {i.ObjCellId:X8} {i.OriginX} {i.OriginY} {i.OriginZ} {i.AnglesW} {i.AnglesX} {i.AnglesY} {i.AnglesZ} {i.IsLinkChild} {i.PortalVariation} > " +
                string.Join(",", i.LandblockInstanceLink.Select(l => wcids[l.ChildGuid]).Order())).Order().ToList();
        }

        [TestMethod]
        [DataRow(Dungeon)]
        [DataRow(Town)]
        public void AVariationKeepsItsOwnObjects(ushort id)
        {
            const int variation = 30;

            VariationDatabase.Remove(id, variation);

            try
            {
                var landblock = Load(id, variation);
                var other = Load(id, variation + 1);
                Assert.IsFalse(landblock.HasOwnInstances);
                CollectionAssert.AreEqual(Describe(other.Instances), Describe(landblock.Instances));

                // take one away, move one, let one lead elsewhere, and add one
                var instances = landblock.Instances;
                Assert.IsTrue(instances.Any(i => i.LandblockInstanceLink.Count > 0), "nothing is linked here");
                instances.Remove(instances.First(i => !i.IsLinkChild && i.LandblockInstanceLink.Count == 0));
                instances[0].OriginX += 0.25f;
                instances[1].PortalVariation = 4;
                instances.AddRange(VariationInstances.Copy([instances.First(i => !i.IsLinkChild && i.LandblockInstanceLink.Count == 0)]));

                VariationDatabase.Save(id, variation, instances, true);
                VariationDatabase.Save(id, variation, instances, true);     // again, over the first
                var expected = Describe(instances);

                Unload(landblock);
                var again = Load(id, variation);

                Assert.IsTrue(again.HasOwnInstances);
                Assert.IsTrue(again.SpawnsEncounters);
                CollectionAssert.AreEqual(expected, Describe(again.Instances));
                Assert.IsTrue(again.Instances.All(i => VariationGuids.IsTemporary(new ObjectGuid(i.Guid))));

                CollectionAssert.AreEqual(Describe(other.Instances), Describe(VariationInstances.Copy(DatabaseManager.World.GetCachedInstancesByLandblock(id))), "the normal world has changed");
                Assert.IsTrue(VariationDatabase.GetLandblocks().Any(l => l.Landblock == id && l.Variation == variation));
                Assert.IsNull(VariationDatabase.Get(id, variation + 1));

                // and back to the normal world's
                VariationDatabase.Remove(id, variation);
                Unload(again);
                var reset = Load(id, variation);

                Assert.IsFalse(reset.HasOwnInstances);
                CollectionAssert.AreEqual(Describe(other.Instances), Describe(reset.Instances));
            }
            finally
            {
                VariationDatabase.Remove(id, variation);
            }
        }

        [TestMethod]
        public void AnEmptiedLandblockHasNothing()
        {
            const int variation = 40;

            ushort id;
            using (var context = new WorldDbContext())
            {
                var placed = context.LandblockInstance.Select(i => i.Landblock.Value).Distinct().ToHashSet();
                id = (ushort)context.Encounter.GroupBy(e => e.Landblock).Where(g => g.Count() > 5).Select(g => g.Key).ToList().Order().First(l => placed.Contains(l));
            }

            var full = Load(id, variation + 1);

            VariationDatabase.Save(id, variation, [], false);

            try
            {
                var empty = Load(id, variation);
                Run(3);

                Assert.IsGreaterThan(5, full.GetAllWorldObjectsForDiagnostics().Count);
                Assert.IsEmpty(empty.GetAllWorldObjectsForDiagnostics());
            }
            finally
            {
                VariationDatabase.Remove(id, variation);
            }
        }

        /// <summary>
        /// Goes through everything that can happen to a file and to the database between two starts of the server
        /// </summary>
        [TestMethod]
        public void FilesAndTheDatabaseStayTheSame()
        {
            const int variation = 90;

            var root = System.IO.Directory.CreateTempSubdirectory("luminarch").FullName;
            var folder = System.IO.Path.Combine(root, "variations");
            var file = System.IO.Path.Combine(folder, "90", "8A02.json");
            var portals = System.IO.Path.Combine(folder, "portals.json");

            void Start() => VariationFiles.Initialize(root);
            string Read(string f) => System.IO.File.ReadAllText(f);
            void Edit(string f, string from, string to) { StringAssert.Contains(Read(f), from); System.IO.File.WriteAllText(f, Read(f).Replace(from, to)); }
            VariationDatabase.Content Saved() => VariationDatabase.Get(Dungeon, variation);
            void Build(bool encounters) => VariationDatabase.Save(Dungeon, variation, VariationInstances.Copy(DatabaseManager.World.GetCachedInstancesByLandblock(Dungeon)), encounters);

            try
            {
                // built before there were files: they are written, and the database keeps what it has
                Build(true);
                VariationDatabase.SetPortal(0x7A9B4FF0, 1, 3);
                AchievementDatabase.SetPortal(0x7A9B4FF0, 1, "milestone-4");
                var built = Describe(Saved().Instances);
                Start();
                CollectionAssert.AreEqual(built, Describe(Saved().Instances));
                CollectionAssert.AreEqual(built, Describe(((VariationDatabase.Content)VariationFiles.Parse("90/8A02", Read(file))).Instances));
                StringAssert.Contains(Read(portals), "\"variation\":3,\"milestone\":\"milestone-4\"");
                var first = Read(file);

                // nothing has changed
                Start();
                Assert.AreEqual(first, Read(file));

                // a file changed, as by Git
                Edit(file, "\"randomEncounters\": true", "\"randomEncounters\": false");
                Edit(portals, "\"variation\":3", "\"variation\":5");
                Start();
                Assert.IsFalse(Saved().Encounters);
                Assert.AreEqual(5, VariationDatabase.GetPortals().Single(p => p.Guid == 0x7A9B4FF0).Variation);

                // a change in the game
                Build(true);
                Assert.IsNull(VariationFiles.Save(Dungeon, variation));
                StringAssert.Contains(Read(file), "\"randomEncounters\": true");

                // one that didn't get into its file
                Build(false);
                Start();
                StringAssert.Contains(Read(file), "\"randomEncounters\": false");
                Assert.IsFalse(System.IO.File.Exists(file + ".old"));

                // a mistake in the file: the database stays, and so does the file until something is changed in the game
                var good = Read(file);
                System.IO.File.WriteAllText(file, "{ oops");
                Start();
                CollectionAssert.AreEqual(built, Describe(Saved().Instances));
                Assert.AreEqual("{ oops", Read(file));
                Build(true);
                Assert.IsNull(VariationFiles.Save(Dungeon, variation));
                Assert.AreEqual("{ oops", Read(file + ".old"));
                Assert.AreEqual(first, Read(file));

                // both changed: at a start the file counts, and the other is kept
                Build(false);
                System.IO.File.WriteAllText(file, VariationFiles.ToText(new VariationDatabase.Content([], true), true));
                Start();
                Assert.IsEmpty(Saved().Instances);
                Assert.AreEqual(good, Read(file + ".old"));

                // the whole folder is missing: nothing is lost
                System.IO.Directory.Delete(folder, true);
                Start();
                Assert.IsNotNull(Saved());
                Assert.IsTrue(System.IO.File.Exists(file));

                // a file taken away
                System.IO.File.Delete(file);
                System.IO.File.Delete(portals);
                Start();
                Assert.IsNull(Saved());
                Assert.IsFalse(VariationDatabase.GetPortals().Any(p => p.Guid == 0x7A9B4FF0));
                Assert.IsFalse(AchievementDatabase.GetPortals().Any(p => p.Guid == 0x7A9B4FF0));

                // a new file from somebody else, and a reset in the game
                System.IO.File.WriteAllText(file, first);
                Start();
                CollectionAssert.AreEqual(built, Describe(Saved().Instances));
                VariationDatabase.Remove(Dungeon, variation);
                Assert.IsNull(VariationFiles.Save(Dungeon, variation));
                Assert.IsFalse(System.IO.File.Exists(file));
                Start();
                Assert.IsNull(Saved());
            }
            finally
            {
                VariationFiles.Initialize(null);
                VariationDatabase.Remove(Dungeon, variation);
                VariationDatabase.SetPortal(0x7A9B4FF0, 1, null);
                AchievementDatabase.SetPortal(0x7A9B4FF0, 1, null);
                VariationDatabase.ForgetFiles();
                System.IO.Directory.Delete(root, true);
            }
        }

        [TestMethod]
        public void APortalAsksForItsMilestone()
        {
            const int variation = 71;

            var portal = Placed(Load(Town, 0)).OfType<Portal>().First(p => !p.NoRecall && p is not HousePortal);
            Portal In(int v) => Placed(Load(Town, v)).OfType<Portal>().Single(p => p.WeenieClassId == portal.WeenieClassId);

            try
            {
                PortalMilestones.Set(portal, "milestone-4");
                PortalMilestones.Apply(portal, portal.CurrentLandblock);
                Assert.AreEqual("milestone-4", portal.MilestoneRequired);
                Assert.IsTrue(portal.NoRecall);

                // it stays locked when only its destination changes
                portal.SetDestinationVariation(null);
                Assert.IsTrue(portal.NoRecall);

                // a copy that follows the normal world asks for it too, and so does a private run
                Assert.AreEqual("milestone-4", In(variation).MilestoneRequired);
                Assert.IsTrue(In(variation).NoRecall);
                var run = VariationRuns.Create(portal.Location, portal.Location);
                Assert.AreEqual("milestone-4", In(run.Variation).MilestoneRequired);
                WaitUntilClosed(run);

                // one with its own objects has its own milestones. Its guids can be the same as in the normal world
                var instances = VariationInstances.Copy(DatabaseManager.World.GetCachedInstancesByLandblock(Town));
                VariationDatabase.Save(Town, variation + 1, instances, false);
                Assert.IsNull(In(variation + 1).MilestoneRequired);
                Assert.IsFalse(In(variation + 1).NoRecall);

                instances.Single(i => i.WeenieClassId == portal.WeenieClassId).PortalMilestone = "milestone-6";
                VariationDatabase.Save(Town, variation + 2, instances, false);
                Assert.AreEqual("milestone-6", In(variation + 2).MilestoneRequired);
                Assert.AreEqual((variation + 2, "milestone-6"), VariationDatabase.GetPortalsWithMilestone().Where(p => p.Variation >= variation).Select(p => (p.Variation, p.PortalMilestone)).Single());

                // still placed: kept. No longer placed: forgotten
                PortalMilestones.RemoveMissing(Town, DatabaseManager.World.GetCachedInstancesByLandblock(Town));
                Assert.IsNotNull(PortalMilestones.Find(portal.Guid.Full, portal.WeenieClassId));
                Assert.IsNull(PortalMilestones.Find(portal.Guid.Full, 1));
                PortalMilestones.RemoveMissing(Town, []);
                Assert.IsNull(PortalMilestones.Find(portal.Guid.Full, portal.WeenieClassId));
                Assert.IsFalse(AchievementDatabase.GetPortals().Any(p => p.Guid == portal.Guid.Full));
            }
            finally
            {
                PortalMilestones.Set(portal, null);
                portal.SetMilestoneRequired(null);
                VariationDatabase.Remove(Town, variation + 1);
                VariationDatabase.Remove(Town, variation + 2);
            }

            Assert.IsFalse(portal.NoRecall);
        }

        [TestMethod]
        public void APortalOfTheNormalWorldLeadsToItsVariation()
        {
            var portal = Placed(Load(Town, 0)).OfType<Portal>().First(p => !p.NoRecall && p is not HousePortal);

            try
            {
                Assert.IsNull(portal.DestinationVariation);
                VariationPortals.Set(portal, 6);
                Assert.AreEqual((portal.WeenieClassId, 6), VariationDatabase.GetPortals().Where(p => p.Guid == portal.Guid.Full).Select(p => (p.WeenieClassId, p.Variation)).Single());

                VariationPortals.Apply(portal, portal.CurrentLandblock);
                Assert.AreEqual(6, portal.DestinationVariation);
                Assert.IsTrue(portal.NoRecall);

                // its copy is another portal
                Assert.IsTrue(Placed(Load(Town, 1)).OfType<Portal>().All(p => p.DestinationVariation == null));

                // still placed: kept. No longer placed: forgotten
                VariationPortals.RemoveMissing(Town, DatabaseManager.World.GetCachedInstancesByLandblock(Town));
                Assert.IsTrue(VariationDatabase.GetPortals().Any(p => p.Guid == portal.Guid.Full));
                VariationPortals.RemoveMissing(Town, []);
                Assert.IsFalse(VariationDatabase.GetPortals().Any(p => p.Guid == portal.Guid.Full));
            }
            finally
            {
                VariationPortals.Set(portal, null);
                portal.SetDestinationVariation(null);
            }

            Assert.IsFalse(portal.NoRecall);
        }

        private static readonly Position hub = new(0x8A0201C2, 59.822445f, -59.574703f, 0.005f, 0, 0, 0, 1);
        private static readonly Position town = new(0xA9B40019, 84, 7.1f, 94, 0, 0, 0, 1);

        private static Corpse PlayerCorpse(Position location, params WorldObject[] items)
        {
            var corpse = (Corpse)WorldObjectFactory.CreateNewWorldObject(DatabaseManager.World.GetCachedWeenie("corpse"));
            corpse.Name = "Corpse of a test";
            corpse.Level = 50;
            corpse.TimeToRot = 3600;
            corpse.VictimId = 0x50000001;
            corpse.Location = location;

            foreach (var item in items)
                Assert.IsTrue(corpse.TryAddToInventory(item));

            return corpse;
        }

        private static void WaitUntilClosed(params VariationRun[] runs)
        {
            foreach (var run in runs)
                VariationRuns.Close(run);

            var timeout = Stopwatch.StartNew();

            while (runs.Any(r => VariationRuns.Get(r.Variation) != null))
            {
                Assert.IsLessThan(20, timeout.Elapsed.TotalSeconds, "the runs don't close");
                Run(0.1);
            }

            WaitForSaves();
        }

        private static bool IsSaved(WorldObject wo) => DatabaseManager.Shard.BaseDatabase.GetBiota(wo.Guid.Full, true) != null;

        [TestMethod]
        [DataRow(0)]
        [DataRow(3)]    // the exit can be in a permanent variation too
        public void ACorpseLeavesARunWhenItClosesAndTheRestIsGone(int exitVariation)
        {
            var exit = new Position(town) { Variation = exitVariation };
            var run = VariationRuns.Create(hub, exit, deathPenalty: true);
            Assert.IsTrue(VariationRuns.IsOpen(run.Variation));
            Assert.IsLessThan(0, run.Variation);

            var landblock = Load(Dungeon, run.Variation);
            var normal = Load(Dungeon, 0);
            CollectionAssert.AreEqual(Placed(normal).Where(w => !IsHousing(w)).Select(w => w.WeenieClassId).Order().ToList(), Placed(landblock).Select(w => w.WeenieClassId).Order().ToList());

            var item = WorldObjectFactory.CreateNewWorldObject(273);
            var corpse = PlayerCorpse(new Position(run.Entrance), item);
            var empty = PlayerCorpse(new Position(run.Entrance));
            var dropped = WorldObjectFactory.CreateNewWorldObject(273);
            dropped.Location = new Position(run.Entrance);

            foreach (var wo in new[] { corpse, empty, dropped })
            {
                Assert.IsTrue(wo.EnterWorld());
                wo.SaveBiotaToDatabase();
            }

            item.SaveBiotaToDatabase();
            Run(0.5);

            // however long nobody has been here, it stays loaded while the run is open
            typeof(Landblock).GetField("lastActiveTime", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(landblock, DateTime.MinValue);
            LandblockManager.AddToDestructionQueue(landblock);
            LandblockManager.Tick(0);
            Assert.Contains(landblock, LandblockManager.GetLoadedLandblocks());

            WaitUntilClosed(run);
            Run(0.5);

            Assert.IsFalse(LandblockManager.GetLoadedLandblocks().Any(l => l.Variation == run.Variation));
            Assert.IsFalse(ServerObjectManager.ServerObjects.Values.Any(o => o.Position.Variation == run.Variation), "objects of the run are left behind");
            Assert.IsFalse(VariationRunDatabase.GetAll().Any(r => r.Id == run.Id));
            Assert.IsFalse(IsSaved(empty) || IsSaved(dropped));

            // in the world, and once more from the database
            var moved = LandblockManager.GetLandblock(exit.LandblockId, exitVariation, false);
            Assert.AreSame(corpse, moved.GetObject(corpse.Guid));
            Assert.IsNotNull(corpse.PhysicsObj.CurCell);
            Assert.AreEqual(exitVariation, corpse.Location.Variation);

            Unload(moved);
            WaitForSaves();
            moved = Load(Town, exitVariation);
            Run(2);
            var again = (Corpse)moved.GetObject(corpse.Guid);

            Assert.IsNotNull(again);
            Assert.AreNotSame(corpse, again);
            Assert.IsTrue(again.Inventory.ContainsKey(item.Guid));
            Assert.AreEqual(1, moved.GetAllWorldObjectsForDiagnostics().Count(w => w.Guid == corpse.Guid));
            again.Destroy();
        }

        [TestMethod]
        public void ManyRunsLeaveNothingBehind()
        {
            Load(Dungeon, 0);
            Run(1);

            var landblocks = LandblockManager.GetLoadedLandblocks().Count;
            var temporary = ServerObjectManager.ServerObjects.Keys.Count(g => VariationGuids.IsTemporary(new ObjectGuid(g)));
            var numbers = new HashSet<int>();

            for (var round = 0; round < 3; round++)
            {
                var runs = Enumerable.Range(0, 15).Select(_ => VariationRuns.Create(hub, hub)).ToArray();
                Assert.IsTrue(runs.All(r => numbers.Add(r.Id)), "a number was used twice");

                foreach (var run in runs)
                    Load(Dungeon, run.Variation);

                if (round > 0)
                    Run(3);     // in the first round they close while they are still filling up

                WaitUntilClosed(runs);
            }

            Run(1);

            Assert.AreEqual(landblocks, LandblockManager.GetLoadedLandblocks().Count);
            Assert.AreEqual(temporary, ServerObjectManager.ServerObjects.Keys.Count(g => VariationGuids.IsTemporary(new ObjectGuid(g))));
            Assert.IsFalse(ServerObjectManager.ServerObjects.Values.Any(o => numbers.Contains(-o.Position.Variation)));
            Assert.IsFalse(VariationRunDatabase.GetAll().Any(r => numbers.Contains(r.Id)));
        }

        [TestMethod]
        public void ARunHasTheObjectsOfItsSource()
        {
            const int variation = 50;

            var sign = VariationInstances.Copy([DatabaseManager.World.GetCachedInstancesByLandblock(Dungeon).First(i => !i.IsLinkChild && i.LandblockInstanceLink.Count == 0)]);
            VariationDatabase.Save(Dungeon, variation, sign, false);

            try
            {
                var run = VariationRuns.Create(hub, hub, variation);
                var landblock = Load(Dungeon, run.Variation);

                CollectionAssert.AreEqual(Describe(sign), Describe(landblock.Instances));
                Assert.IsFalse(landblock.SpawnsEncounters);

                WaitUntilClosed(run);

                // what arrives too late finds nothing, and it unloads as any other
                var late = Load(Dungeon, run.Variation);
                Assert.IsEmpty(late.Instances);
                Unload(late);
            }
            finally
            {
                VariationDatabase.Remove(Dungeon, variation);
            }
        }

        [TestMethod]
        public void AnEmptyRunClosesByItself()
        {
            var run = VariationRuns.Create(hub, hub);
            Load(Dungeon, run.Variation);

            run.LastUsed = DateTime.UtcNow - VariationRuns.EmptyTime + TimeSpan.FromSeconds(3);
            Run(1.5);
            Assert.IsTrue(VariationRuns.IsOpen(run.Variation));

            Run(4);
            Assert.IsNull(VariationRuns.Get(run.Variation));
            Assert.IsFalse(LandblockManager.GetLoadedLandblocks().Any(l => l.Variation == run.Variation));
        }

        [TestMethod]
        public void ThereIsALimitToTheNumberOfRuns()
        {
            var runs = Enumerable.Range(0, VariationRuns.MaxOpen).Select(_ => VariationRuns.Create(hub, hub)).ToArray();

            try
            {
                Assert.IsTrue(runs.All(r => r != null));
                Assert.IsNull(VariationRuns.Create(hub, hub));
            }
            finally
            {
                WaitUntilClosed(runs.Where(r => r != null).ToArray());
            }

            Assert.IsFalse(VariationRunDatabase.GetAll().Any(saved => runs.Any(r => r?.Id == saved.Id)));
        }

        [TestMethod]
        public void APlayerInACopyIsNotOnAHousesProperty()
        {
            const ushort cottages = 0x3B9C;
            var instance = DatabaseManager.World.GetCachedInstancesByLandblock(cottages).First(i => DatabaseManager.World.GetCachedWeenie(i.WeenieClassId).WeenieType == WeenieType.House);
            var house = House.Load(instance.Guid);

            Player NewPlayer(int variation) => new(DatabaseManager.World.GetCachedWeenie("human"), GuidManager.NewPlayerGuid(), 0)
            {
                Location = new Position(house.Location) { Variation = variation }
            };

            Assert.IsTrue(house.OnProperty(NewPlayer(0)));
            Assert.IsFalse(house.OnProperty(NewPlayer(1)));
            Assert.IsFalse(house.OnProperty(NewPlayer(-1)));
        }

        [TestMethod]
        public void APortalSummonedAtAFixedPlaceIsInTheSummonersCopy()
        {
            const uint dais = 29713;    // has a PortalSummonLoc
            const int variation = 951;

            var caster = WorldObjectFactory.CreateNewWorldObject(dais);
            var place = caster.PortalSummonLoc;
            Assert.IsNull(place.Variation);

            var landblock = LandblockManager.GetLandblock(place.LandblockId, variation, false);
            caster.Location = new Position(place) { Variation = variation };
            caster.LinkedPortalOneDID = 42851;

            typeof(WorldObject).GetMethod("HandleCastSpell_PortalSummon", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(caster, [new ACE.Server.Entity.Spell(157), null, caster]);

            Assert.IsTrue(SpinWait.SpinUntil(() => { LandblockManager.Tick(0); return Gateways(landblock).Any(); }, 10000), "no portal in the summoner's copy");
            Assert.AreEqual(variation, Gateways(landblock).Single().Location.Variation);

            static IEnumerable<Portal> Gateways(Landblock l) => l.GetWorldObjectsForPhysicsHandling().OfType<Portal>().Where(p => p.OriginalPortal == 42851);
        }

        [TestMethod]
        public void NobodyLogsInToAClosedRun()
        {
            ACE.Entity.Models.PropertiesPosition At(uint cell, int variation) => new() { ObjCellId = cell, RotationW = 1, Variation = variation };

            ACE.Entity.Models.PropertiesPosition Login(int variation, int? lifestone)
            {
                var biota = new ACE.Entity.Models.Biota { PropertiesPosition = new Dictionary<PositionType, ACE.Entity.Models.PropertiesPosition> { [PositionType.Location] = At(hub.Cell, variation) } };
                if (lifestone != null)
                    biota.PropertiesPosition[PositionType.Sanctuary] = At(town.Cell, lifestone.Value);

                VariationRuns.CheckLogin(biota);
                return biota.PropertiesPosition[PositionType.Location];
            }

            const int closed = -2000000000;
            Assert.AreEqual((town.Cell, 1), (Login(closed, 1).ObjCellId, Login(closed, 1).Variation));
            Assert.AreEqual((hub.Cell, 0), (Login(closed, null).ObjCellId, Login(closed, null).Variation));
            Assert.AreEqual((hub.Cell, 0), (Login(closed, closed).ObjCellId, Login(closed, closed).Variation));
            Assert.AreEqual((hub.Cell, 2), (Login(2, 1).ObjCellId, Login(2, 1).Variation));

            var run = VariationRuns.Create(hub, hub);
            Assert.AreEqual((hub.Cell, run.Variation), (Login(run.Variation, 1).ObjCellId, Login(run.Variation, 1).Variation));
            WaitUntilClosed(run);
        }

        [TestMethod]
        public void ARunThatWasOpenWhenTheServerStoppedIsClearedUp()
        {
            var exit = new Position(town) { Variation = 60 };
            var id = VariationRunDatabase.Add(exit);
            var there = new Position(hub) { Variation = -id };

            var item = WorldObjectFactory.CreateNewWorldObject(273);
            var corpse = PlayerCorpse(new Position(there), item);
            var pack = (Container)WorldObjectFactory.CreateNewWorldObject(136);     // pack
            var packed = WorldObjectFactory.CreateNewWorldObject(273);
            Assert.IsTrue(pack.TryAddToInventory(packed));
            pack.Location = new Position(there);

            // it was picked up in the run, and still has its place there
            var carried = WorldObjectFactory.CreateNewWorldObject(273);
            carried.Location = new Position(there);
            carried.ContainerId = 0x50000001;

            WorldObject[] all = [item, corpse, pack, packed, carried];

            // not through the server's own database object: that remembers what it saved, but not after a restart
            var shard = new ShardDatabase();
            foreach (var wo in all)
                Assert.IsTrue(shard.SaveBiota(wo.Biota, wo.BiotaDatabaseLock));

            try
            {
                VariationRuns.Recover();
                WaitForSaves();

                Assert.IsFalse(IsSaved(pack) || IsSaved(packed), "what was dropped is still there");
                Assert.IsTrue(IsSaved(carried), "something a player carries is gone");
                Assert.IsTrue(IsSaved(corpse) && IsSaved(item));
                Assert.IsFalse(VariationRunDatabase.GetAll().Any(r => r.Id == id));

                var landblock = Load(Town, 60);
                Run(2);
                var again = (Corpse)landblock.GetObject(corpse.Guid);
                Assert.IsNotNull(again);
                Assert.IsTrue(again.Inventory.ContainsKey(item.Guid));
                Assert.AreEqual(60, again.Location.Variation);
                again.Destroy();
            }
            finally
            {
                foreach (var wo in all)
                    DatabaseManager.Shard.RemoveBiota(wo.Guid.Full, null);
            }
        }

        /// <summary>
        /// The lifestone, the places for recalls, and so on
        /// </summary>
        [TestMethod]
        public void OtherSavedPositionsKeepTheirVariation()
        {
            var types = new[] { PositionType.Sanctuary, PositionType.LinkedLifestone, PositionType.LastOutsideDeath, PositionType.TeleportedCharacter, PositionType.Save1 };
            var wo = WorldObjectFactory.CreateNewWorldObject(273);

            try
            {
                // new rows, then changed ones
                foreach (var variation in new int?[] { 4, 0, 9, null })
                {
                    foreach (var type in types)
                        wo.SetPosition(type, new Position(0xA9B40019, 84, 7.1f, 94, 0, 0, 0, 1) { Variation = variation });

                    wo.SaveBiotaToDatabase();
                    WaitForSaves();

                    var loaded = WorldObjectFactory.CreateWorldObject(DatabaseManager.Shard.BaseDatabase.GetBiota(wo.Guid.Full, true));

                    foreach (var type in types)
                        Assert.AreEqual(variation, loaded.GetPosition(type).Variation, type.ToString());
                }
            }
            finally
            {
                wo.Destroy();
            }
        }

        /// <summary>
        /// One in every 50 landblocks with something in it, all over the world
        /// </summary>
        [TestMethod]
        public void CopiesFromAllOverTheWorldAreComplete()
        {
            List<ushort> ids;
            using (var context = new WorldDbContext())
                ids = context.LandblockInstance.Select(i => i.Landblock.Value).Distinct().ToList().Order().Where((_, i) => i % 50 == 0).Select(i => (ushort)i).ToList();

            Assert.IsGreaterThan(20, ids.Count);
            Assert.IsTrue(ids.Any(i => i >> 8 > 0x80), "no landblocks from the east");

            var total = 0;

            foreach (var id in ids)
            {
                var normal = Load(id, 0);
                var copy = Load(id, 3);
                Run(0.05);

                var expected = Placed(normal).Where(w => !IsHousing(w)).Select(w => w.WeenieClassId).Order().ToList();
                var actual = Placed(copy).Select(w => w.WeenieClassId).Order().ToList();
                CollectionAssert.AreEqual(expected, actual, $"{id:X4}: {string.Join(" ", expected)} / {string.Join(" ", actual)} after {total}, {LandblockManager.GetLoadedLandblocks().Count} loaded");
                total += expected.Count;

                AssertAllIn(copy, 3);
                AssertAllIn(normal, 0);
            }

            Console.WriteLine($"{ids.Count} landblocks, {total} placed objects");
        }

        [TestMethod]
        public void PlacedObjectsOfACopyAreNeverSaved()
        {
            var placed = Placed(Load(Dungeon, 8));
            Assert.IsNotEmpty(placed);

            foreach (var wo in placed)
            {
                wo.SaveBiotaToDatabase();

                Assert.IsFalse(wo.BiotaOriginatedFromOrHasBeenSavedToDatabase());
                Assert.IsFalse(wo.IsStaticThatShouldPersistToShard() || wo.IsDynamicThatShouldPersistToShard(), wo.Name);
            }
        }

        [TestMethod]
        public void AnUnloadedCopyLeavesNothingBehind()
        {
            var ids = new HashSet<uint>();

            for (var i = 0; i < 10; i++)
            {
                var landblock = Load(Dungeon, 900);
                Run(0.5);

                foreach (var wo in landblock.GetAllWorldObjectsForDiagnostics())
                    ids.Add(wo.Guid.Full);

                Unload(landblock);
            }

            Assert.IsGreaterThan(100, ids.Count);
            Assert.AreEqual(0, ids.Count(g => ServerObjectManager.GetObjectA(g) != null), "objects are left behind");
        }
    }
}
