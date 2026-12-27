using System.Collections.Generic;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Server.Web;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class BestiaryTests
    {
        private static Bestiary.Stats Rat(int level, int health = 50, params Bestiary.Damage[] damages) => new(level, health, null, null, damages, [], [], []);

        private static WorldPlaces.Homes Places(int count) => new(count, [], 0, [], []);

        [TestMethod]
        public void ArmorOnlyStopsWeapons()
        {
            // armor of 66.67 stops half
            var damage = Bestiary.GetDamage(DamageType.Fire, [(100, 1f)], 2 / 3.0, 0.5);
            Assert.AreEqual(0.25f, damage.Weapon, 0.001f);
            Assert.AreEqual(0.5f, damage.Spell, 0.001f);
        }

        [TestMethod]
        public void PartsThatAreHitMoreOftenCountMore()
        {
            Assert.AreEqual(0.875f, Bestiary.GetDamage(DamageType.Cold, [(0, 3f), (200, 1f)], 1 / 3.0, 1).Weapon, 0.001f);
            Assert.AreEqual(1f, Bestiary.GetDamage(DamageType.Cold, [], 1, 1).Weapon);
        }

        [TestMethod]
        public void OnlyAClearWeaknessIsNamed()
        {
            Bestiary.Damage[] Through(params float[] through) => Bestiary.Types.Zip(through, (t, x) => new Bestiary.Damage(t.ToString(), x, x)).ToArray();

            CollectionAssert.AreEqual(new[] { "Fire", "Slash" }, Bestiary.GetBest(Through(0.98f, 0.5f, 0.5f, 1, 0.6f, 0.5f, 0.5f), d => d.Spell).ToArray());
            Assert.AreEqual(0, Bestiary.GetBest(Through(1, 1, 1, 1.05f, 1, 1, 1), d => d.Spell).Count);
            Assert.AreEqual(0, Bestiary.GetBest(Through(0, 0, 0, 0, 0, 0, 0), d => d.Spell).Count);

            // only void magic has nether
            Assert.AreEqual(0, Bestiary.GetBest(Through(1, 1, 1, 1, 1, 1, 1, 9), d => d.Spell).Count);
        }

        [TestMethod]
        public void OneOfEachSetIsCarried()
        {
            var drops = Bestiary.GetDrops([("Beans", 0, 0.03f, true), (null, 0, 0.97f, true), ("Head", 1, 0.5f, true), ("Head", 1, 0.25f, true), (null, 0, 0.25f, true), ("Head", 1, 0.5f, true), ("Letter", 2, 0, false)]).ToDictionary(d => d.Name);

            Assert.AreEqual(0.03f, drops["Beans"].Chance.Value, 0.0001f);
            Assert.AreEqual(0.875f, drops["Head"].Chance.Value, 0.0001f);
            Assert.AreEqual(1f, drops["Letter"].Chance.Value);
            Assert.AreEqual(2, drops["Letter"].Count);
            Assert.AreEqual(1, drops["Head"].Count);
        }

        [TestMethod]
        public void TheRateOfTheServerCounts()
        {
            Assert.AreEqual(0.06f, Bestiary.GetDrops([("Beans", 1, 0.03f, true)], 2).Single().Chance.Value, 0.0001f);
            Assert.AreEqual(1f, Bestiary.GetDrops([("Beans", 1, 0.6f, true)], 2).Single().Chance.Value);
        }

        [TestMethod]
        public void ThoseWithTheSameNameShareAPage()
        {
            var fire = new Bestiary.Damage("Fire", 1, 1);
            var cold = new Bestiary.Damage("Cold", 1, 0.5f);
            var acid = new Bestiary.Damage("Acid", 1, 0.4f);

            var found = new List<uint[]>();
            var quests = new[] { ("rat", "Rats!") }.ToLookup(q => q.Item1, q => q.Item2, System.StringComparer.OrdinalIgnoreCase);
            var all = new Bestiary([(1, "Rat", "Rat", Rat(5)), (2, "Rat", "Rat", Rat(3, 40, fire, cold, acid)), (3, "Rat", "Rat", Rat(5)), (4, "Ghost", "", Rat(9))],
                ids => { found.Add(ids.ToArray()); return ids.Contains(4u) ? null : Places(ids.Contains(2u) ? 10 : 1); }, quests);

            // nobody can get to the ghost
            var row = all.Rows.Single();
            Assert.AreEqual((3, 5, 40, 50), (row.MinLevel, row.MaxLevel, row.MinHealth, row.MaxHealth));

            // of the one there is most of
            CollectionAssert.AreEqual(new[] { "Fire" }, row.Spell.ToArray());
            Assert.AreEqual(0, row.Weapon.Count);

            Assert.IsTrue(found.Any(f => f.SequenceEqual(new uint[] { 1, 3 })));
            CollectionAssert.AreEqual(new[] { 3, 5 }, all.Creatures["RAT"].Variants.Select(v => v.Stats.Level).ToArray());
            Assert.AreEqual("Rats!", all.Creatures["Rat"].Quests.Single());
        }

        [TestMethod]
        public void TheSecretsAreTakenOut()
        {
            var stats = new Bestiary.Stats(50, 900, null, 3, [new("Fire", 1, 1)], [new("hit", "", "Slash", 40)], ["Frost Bolt"], [new("Hide", 1, 0.5f), new("Claw", 1, 0.1f)]);
            var homes = new WorldPlaces.Homes(7, [new("in Sewer", 2)], 3, ["near Holtburg"], [new(1, 2)]);

            var shown = Bestiary.WithoutSecrets(new("Bird", "Test", [new(stats, homes)], ["A Quest"]));
            var variant = shown.Variants.Single();

            Assert.AreEqual(0, variant.Stats.Damages.Count);
            Assert.AreEqual(0, variant.Homes.Dungeons.Count + variant.Homes.More + variant.Homes.Outdoors.Count + variant.Homes.Points.Count);

            Assert.AreEqual(7, variant.Homes.Count);
            Assert.AreEqual(900, variant.Stats.Health);
            Assert.AreEqual(1, variant.Stats.Attacks.Count);
            CollectionAssert.AreEqual(new[] { "Claw", "Hide" }, variant.Stats.Drops.Select(d => d.Name).ToArray());
            Assert.IsTrue(variant.Stats.Drops.All(d => d.Chance == null));
            Assert.AreEqual("A Quest", shown.Quests.Single());
        }

        [TestMethod]
        public void HomesAreInTheWildAndInDungeons()
        {
            const ushort field = 0xA0B4, sewer = 0x0101, lost = 0x0103;
            var world = new WorldPlaces { IsDungeon = block => block < 0x0200 };
            world.Names[2] = "Sewer Portal";
            world.AddSpot(2, new(field, 0, 0));
            world.AddWay(2, sewer, true);

            foreach (var x in new[] { 1, 2, 3 })
                world.AddSpot(5, new(sewer, x, 1));

            world.AddSpot(5, new(field, 3, 3));
            world.AddSpot(5, new(field, 5, 3));
            world.AddSpot(5, new(lost, 1, 1));
            world.AddSpot(6, new(lost, 1, 1));

            var homes = world.GetHomes([5]);
            Assert.AreEqual(5, homes.Count);
            Assert.AreEqual(3, homes.Dungeons.Single().Count);
            Assert.IsTrue(homes.Dungeons.Single().At.StartsWith("in Sewer, entrance at"));
            Assert.AreEqual(1, homes.Points.Count);
            Assert.AreEqual(1, homes.Outdoors.Count);
            Assert.IsNull(world.GetHomes([6]));
            Assert.IsFalse(world.IsSomewhere(7));
        }
    }
}
