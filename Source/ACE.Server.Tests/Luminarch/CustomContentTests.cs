using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using ACE.Database.Models.World;
using ACE.Server.Managers;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class CustomContentTests
    {
        private static LandblockInstance Object(uint guid, float x = 1, params uint[] children)
        {
            return new LandblockInstance { Guid = guid, WeenieClassId = 7, ObjCellId = 0x7D640001, OriginX = x, LandblockInstanceLink = children.Select(c => new LandblockInstanceLink { ParentGuid = guid, ChildGuid = c }).ToList() };
        }

        [TestMethod]
        public void NextGuid_StartsInOurRange_AndFillsGaps()
        {
            Assert.AreEqual(0x77D64E00u, CustomContent.NextGuid(0x7D64, [Object(0x77D64000), Object(0x77D6407B)]));
            Assert.AreEqual(0x77D64E01u, CustomContent.NextGuid(0x7D64, [Object(0x77D64E00), Object(0x77D64E02)]));
        }

        [TestMethod]
        public void NextGuid_IsNull_WhenAllAreTaken()
        {
            var all = Enumerable.Range(0xE00, 0x200).Select(i => Object(0x77D64000 | (uint)i)).ToList();

            Assert.IsNull(CustomContent.NextGuid(0x7D64, all));
        }

        [TestMethod]
        public void SameAceObjects_IgnoresOurs()
        {
            List<LandblockInstance> ace = [Object(0x77D64000), Object(0x77D64001, 2, 0x77D64000)];

            Assert.IsTrue(CustomContent.SameAceObjects(ace, [ace[1], ace[0], Object(0x77D64E00)]));
        }

        [TestMethod]
        public void SameAceObjects_SeesMovedRemovedAndLinked()
        {
            List<LandblockInstance> ace = [Object(0x77D64000), Object(0x77D64001)];

            Assert.IsFalse(CustomContent.SameAceObjects(ace, [Object(0x77D64000, 1.0001f), ace[1]]));
            Assert.IsFalse(CustomContent.SameAceObjects(ace, [ace[0]]));
            Assert.IsFalse(CustomContent.SameAceObjects(ace, [ace[0], Object(0x77D64001, 1, 0x77D64E00)]));
        }

        [TestMethod]
        public void Prepare_UsesTheConfiguredDatabase_AndDropsTheLifestonedLog()
        {
            Assert.AreEqual("DELETE FROM `my_world`.`quest`;\nSELECT 'ace_worlds';",
                CustomContent.Prepare("DELETE FROM `ace_world`.`quest`;\r\nSELECT 'ace_worlds';\r\n/* Lifestoned Changelog:\n it's broken", "my_world"));
        }

        [TestMethod]
        public void FindFiles_SortsOnce_AndSkipsMissingFolders()
        {
            var root = Directory.CreateTempSubdirectory().FullName;

            try
            {
                Directory.CreateDirectory(Path.Combine(root, "sql"));
                foreach (var name in new[] { "b.sql", "a.sql", "note.txt", Path.Combine("sql", "c.sql") })
                    File.WriteAllText(Path.Combine(root, name), "");

                string[] Names(bool recurse) => CustomContent.FindFiles([root, root, Path.Combine(root, "missing")], recurse).Select(f => Path.GetRelativePath(root, f).Replace('\\', '/')).ToArray();

                CollectionAssert.AreEqual(new[] { "a.sql", "b.sql", "sql/c.sql" }, Names(true));
                CollectionAssert.AreEqual(new[] { "a.sql", "b.sql" }, Names(false));
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }
    }
}
