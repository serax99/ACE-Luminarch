using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Database;
using ACE.Database.Models.World;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    /// <summary>
    /// The files with what is built in variations. How they are kept the same as the database is in VariationDatabaseTests.
    /// </summary>
    [TestClass]
    public class VariationFilesTests
    {
        private const string Name = "1/01AC";

        private static LandblockInstance Object(uint guid, uint wcid, params uint[] children) => new()
        {
            Guid = guid, WeenieClassId = wcid, ObjCellId = 0x01AC0123, OriginX = 1.23456789f, OriginY = -20, OriginZ = -0f, AnglesW = 0.7071068f, AnglesZ = -0.7071068f,
            LandblockInstanceLink = children.Select(c => new LandblockInstanceLink { ParentGuid = guid, ChildGuid = c }).ToList(),
        };

        private static string Text(params LandblockInstance[] instances) => VariationFiles.ToText(new VariationDatabase.Content([.. instances], true), false);

        [TestMethod]
        public void AFileHasEverythingAboutALandblock()
        {
            var portal = Object(5, 100);
            portal.PortalVariation = 0;
            portal.PortalMilestone = "milestone-2";
            var child = Object(9, 101);
            child.IsLinkChild = true;

            var text = Text(portal, Object(7, 102, 9), child);
            var content = (VariationDatabase.Content)VariationFiles.Parse(Name, text);

            Assert.IsTrue(content.Encounters);
            CollectionAssert.AreEqual(new uint[] { 100, 102, 101 }, content.Instances.Select(i => i.WeenieClassId).ToList());
            Assert.AreEqual(0, content.Instances[0].PortalVariation);
            Assert.AreEqual("milestone-2", content.Instances[0].PortalMilestone);
            Assert.IsNull(content.Instances[1].PortalVariation);
            Assert.AreEqual(content.Instances[2].Guid, content.Instances[1].LandblockInstanceLink.Single().ChildGuid);
            Assert.IsTrue(content.Instances[2].IsLinkChild);
            Assert.AreEqual(1.23457f, content.Instances[0].OriginX);
            Assert.AreEqual(0x01AC0123u, content.Instances[0].ObjCellId);
            Assert.AreEqual(text, VariationFiles.ToText(content, false));
        }

        [TestMethod]
        public void TakingOneAwayChangesOneLine()
        {
            var before = Text(Object(1, 100), Object(2, 101), Object(3, 102, 4), Object(4, 103)).Split('\n');
            var after = Text(Object(1, 100), Object(3, 102, 4), Object(4, 103)).Split('\n');

            Assert.HasCount(1, before.Except(after).ToList());
            Assert.IsEmpty(after.Except(before).ToList());
        }

        [TestMethod]
        public void AnEmptyLandblockAndWindowsLineEndingsWork()
        {
            var content = (VariationDatabase.Content)VariationFiles.Parse(Name, Text().Replace("\n", "\r\n"));

            Assert.IsEmpty(content.Instances);
        }

        [TestMethod]
        [DataRow("not json")]
        [DataRow("null")]
        [DataRow("{}")]
        [DataRow("{\"randomEncounters\":true,\"objects\":[null]}")]
        [DataRow("{\"randomEncounters\":true,\"objects\":[{\"wcid\":1,\"cell\":\"01AC0123\",\"position\":[1,2],\"rotation\":[1,0,0,0]}]}")]
        [DataRow("{\"randomEncounters\":true,\"objects\":[{\"wcid\":1,\"cell\":\"01AC\",\"position\":[1,2,3],\"rotation\":[1,0,0,0]}]}")]
        [DataRow("{\"randomEncounters\":true,\"objects\":[{\"wcid\":1,\"cell\":\"01AC0123\",\"position\":[1,2,3],\"rotation\":[1,0,0,0],\"links\":[1]}]}")]
        [DataRow("{\"randomEncounters\":true,\"objects\":[{\"wcid\":1,\"cell\":\"01AC0123\",\"position\":[1,2,3],\"rotation\":[1,0,0,0],\"portalVariaton\":1}]}")]
        public void AMistakeIsFound(string text)
        {
            Assert.ThrowsExactly<InvalidDataException>(() => VariationFiles.Parse(Name, text));
        }

        [TestMethod]
        public void PortalsGoToTheFileAndBack()
        {
            List<VariationFiles.PlacedPortal> portals = [new(0x77D64E00, 100, 1, null), new(0x7A9B4001, 101, null, "milestone-1")];
            var text = VariationFiles.ToText(portals, false);

            CollectionAssert.AreEqual(portals, (List<VariationFiles.PlacedPortal>)VariationFiles.Parse(VariationFiles.Portals, text));
            Assert.ThrowsExactly<InvalidDataException>(() => VariationFiles.Parse(VariationFiles.Portals, text.Replace("7A9B4001", "77D64E00")), "the same portal twice");
        }

        [TestMethod]
        [DataRow("1/01AC", true)]
        [DataRow("12/FFFF", true)]
        [DataRow("0/01AC", false)]
        [DataRow("-1/01AC", false)]
        [DataRow("1/01ac", false)]
        [DataRow("99999999999/01AC", false)]
        [DataRow("01AC", false)]
        public void OnlySomeNamesAreLandblocks(string name, bool valid)
        {
            Assert.AreEqual(valid, VariationFiles.TryParseName(name, out var landblock, out var variation));

            if (valid)
                Assert.AreEqual(name, VariationFiles.NameOf(landblock, variation));
        }
    }
}
