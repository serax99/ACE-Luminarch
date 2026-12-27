using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Server.Web;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class ObjectBrowserTests
    {
        private static ObjectBrowser.Row Row(uint id, string name, string kind, uint icon) => new(id, name, kind, "", false, new(icon, 0, 0, 0, 0, 0));

        private static readonly ObjectBrowser all = new([Row(1, "Old Gold Coin", "Gems", 7), Row(2, "Coin", "Gems", 7), Row(3, "Coin of Gold", "Gems", 8), Row(4, "Golem", "Creatures", 9), Row(5, "Level 3 Ghost", "Creatures", 0)]);

        private static uint[] Ids(string search = "", string kind = "", uint icon = 0, bool once = false, int skip = 0, int take = 10) => all.Find(search, kind, icon, once, skip, take).Hits.Select(h => h.Row.Id).ToArray();

        [TestMethod]
        public void FindsByNameAndNumber()
        {
            CollectionAssert.AreEqual(new uint[] { 2, 3, 1 }, Ids("coin"));
            CollectionAssert.AreEqual(new uint[] { 3, 1 }, Ids("GOLD coin "));
            CollectionAssert.AreEqual(new uint[] { 3, 5 }, Ids("3"));
            CollectionAssert.AreEqual(new uint[] { 4, 5 }, Ids(kind: "Creatures"));
            CollectionAssert.AreEqual(new uint[] { 2, 1 }, Ids(icon: 7));
        }

        [TestMethod]
        public void ShowsEachIconOnce()
        {
            var (total, hits) = all.Find("", "", 0, true, 0, 10);

            Assert.AreEqual(3, total);
            Assert.AreEqual(2, hits.Single(h => h.Row.Icon.Id == 7).Uses);
        }

        [TestMethod]
        public void GivesOnePageAtATime()
        {
            var (total, hits) = all.Find("coin", null, 0, false, 1, 1);

            Assert.AreEqual(3, total);
            Assert.AreEqual(3u, hits.Single().Row.Id);
            Assert.AreEqual(0, Ids(skip: 100).Length);
        }

        [TestMethod]
        public void SortsByKind()
        {
            Assert.AreEqual(("NPCs", true), ObjectBrowserApi.GetKind(WeenieType.Creature, ItemType.Creature, false, false));
            Assert.AreEqual(("Creatures", true), ObjectBrowserApi.GetKind(WeenieType.Creature, ItemType.Creature, false, true));
            Assert.AreEqual(("Decorations and other fixed things", true), ObjectBrowserApi.GetKind(WeenieType.Generic, ItemType.Misc, true, true));
            Assert.AreEqual(("Gems and tokens", false), ObjectBrowserApi.GetKind(WeenieType.Generic, ItemType.Gem, false, true));
        }

        [TestMethod]
        public void DrawsLayers()
        {
            var canvas = new uint[] { 0, 0xFF0000FF, 0xFF0000FF, 0xFF0000FF };
            IconPainter.Add(canvas, [0x80FF0000, 0x00FF0000, 0xFFFF0000, 0x80FF0000]);
            CollectionAssert.AreEqual(new[] { 0x80FF0000, 0xFF0000FF, 0xFFFF0000, 0xFF80007F }, canvas);

            CollectionAssert.AreEqual(new uint[] { 0xFF123456, 0xFFFFFFFE, 0x00FFFFFF }, IconPainter.Fill([0xFFFFFFFF, 0xFFFFFFFE, 0x00FFFFFF], [0x00123456, 1, 1]));
            CollectionAssert.AreEqual(new[] { 0xFF000000 }, IconPainter.Fill([0xFFFFFFFF], null));
        }

        [TestMethod]
        public void MakesPngs()
        {
            var png = IconPainter.ToPng([0xFFFF0000, 0], 2, 1);

            // the checksum that every PNG ends with
            CollectionAssert.AreEqual(new byte[] { 0xAE, 0x42, 0x60, 0x82 }, png[^4..]);
            CollectionAssert.AreEqual(new byte[] { 0, 0, 0, 2, 0, 0, 0, 1 }, png[16..24]);
        }
    }
}
