using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Server.Web;

using static ACE.Server.Web.NpcDirectory;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class NpcDirectoryTests
    {
        private static readonly Role nothing = new("Guard", null, [], []);

        private static NpcDirectory Create(params (uint Id, string Name, Role Role)[] all)
        {
            var world = new WorldPlaces { IsDungeon = block => block < 0x0200 };

            // the last one is where nobody gets to
            foreach (var id in new uint[] { 1, 2, 3 })
                world.AddSpot(id, new((ushort)(0xA0B4 + id), 0, 0));

            world.AddSpot(4, new(0x0103, 0, 0));

            return new(all, world.GetHomes, world.GetPlace);
        }

        [TestMethod]
        public void ThoseWhoDoTheSameAreTogether()
        {
            var quest = nothing with { Quests = [new("Quest", "Talk")] };
            var all = Create((1, "Guard", nothing), (2, "Guard", quest), (3, "guard", nothing), (4, "Lost", nothing));

            Assert.AreEqual(1, all.Npcs.Count);
            CollectionAssert.AreEqual(new[] { 1, 2 }, all.Npcs["GUARD"].Variants.Select(v => v.Homes.Count).ToArray());

            // who does the most is first
            CollectionAssert.AreEqual(new[] { ("quest", 0, 0), ("", 1, 1) }, all.Rows.Select(r => (string.Join(',', r.Does), r.More, r.Which)).ToArray());
        }

        [TestMethod]
        public void WhatAnNpcDoesIsShown()
        {
            var role = new Role("Grocer", new([new("Apple", 7)], null, [], 1), [new("Hide", "Sword")], [new("Quest", "")]);

            CollectionAssert.AreEqual(new[] { "sells", "trades", "quest" }, Create((1, "Grocer", role)).Rows.Single().Does.ToArray());
        }

        [TestMethod]
        public void NothingIsSaidTwice()
        {
            var trades = Tidy([new("Hide", null), new("Hide", "Sword"), new(null, "Sword"), new(null, "Letter"), new("Head", null), new("Hide", "Sword"), new(null, null)]);

            CollectionAssert.AreEqual(new Trade[] { new("Head", null), new("Hide", "Sword"), new(null, "Letter") }, trades);
        }

        [TestMethod]
        public void TheKindsAreInWords() => CollectionAssert.AreEqual(new[] { "armor", "jewelry" }, GetKinds(ItemType.Jewelry | ItemType.Armor));
    }
}
