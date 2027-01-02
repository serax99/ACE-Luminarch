using System;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum;
using ACE.Server.Managers;
using ACE.Server.Web;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class CodexTests
    {
        [TestMethod]
        [DataRow(0, null, "Novice")]
        [DataRow(99, null, "Novice")]
        [DataRow(100, "Novice", "Tracker")]
        [DataRow(999, "Novice", "Tracker")]
        [DataRow(1_000, "Tracker", "Hunter")]
        [DataRow(99_999, "Slayer", "Bane")]
        [DataRow(500_000, "Scourge", null)]
        [DataRow(9_000_000, "Scourge", null)]
        public void KillsGiveRanks(int kills, string rank, string next)
        {
            Assert.AreEqual(rank, Codex.GetRank(kills)?.Name);
            Assert.AreEqual(next, Codex.GetNext(kills)?.Name);
        }

        [TestMethod]
        public void EachRankIsHarderAndBetter()
        {
            for (var i = 1; i < Codex.Ranks.Count; i++)
            {
                Assert.IsGreaterThan(Codex.Ranks[i - 1].Kills, Codex.Ranks[i].Kills);
                Assert.IsGreaterThan(Codex.Ranks[i - 1].Bonus, Codex.Ranks[i].Bonus);
            }

            Assert.AreEqual(0.03, Codex.Ranks[^1].Bonus);
        }

        [TestMethod]
        [DataRow(7, 5, true)]           // a beginner
        [DataRow(7, 14, true)]
        [DataRow(7, 16, false)]
        [DataRow(80, 275, false)]
        [DataRow(100, 275, true)]
        [DataRow(100, 1000, true)]
        [DataRow(7, 1, true)]           // just enlightened
        public void WeakOnesOnlyCountForWeakPlayers(int creature, int player, bool expected) => Assert.AreEqual(expected, Codex.IsWorthy(creature, player, 100));

        [TestMethod]
        public void EverySpeciesHasAKindThatFits()
        {
            Assert.IsTrue(Codex.Species.Keys.All(s => Codex.GetKind(s).Length <= 30)); // as in the database
            Assert.AreEqual(Codex.Species.Count, Codex.Species.Keys.Select(Codex.GetKind).Distinct().Count());
            Assert.AreEqual(Codex.Species.Count, Codex.Species.Values.Distinct().Count());
            Assert.AreEqual("Phyntos Wasp", Codex.Species[CreatureType.PhyntosWasp]);
            Assert.AreEqual("kills:3", Codex.GetKind(CreatureType.Drudge));
            Assert.IsNull(Codex.GetKind(CreatureType.Target));
            Assert.IsNull(Codex.GetKind((CreatureType)28640));
            Assert.IsFalse(Codex.Species.Keys.Select(Codex.GetKind).Intersect(Achievements.Kinds).Any());
        }

        /// <param name="weapon">Slash, pierce, bludgeon, fire, cold, acid, electric, nether</param>
        private static Bestiary.Damage[] Through(float[] weapon, float[] spell) => Bestiary.Types.Select((t, i) => new Bestiary.Damage(t.ToString(), weapon[i], spell[i])).ToArray();

        [TestMethod]
        public void TellsWhatWorks()
        {
            float[] same = [1, 1, 1, 1, 1, 1, 1, 1], fire = [0.5f, 0.7f, 0.7f, 1, 0.98f, 0.7f, 0.5f, 2], noLightning = [1, 1, 1, 1, 1, 1, 0, 1];

            Assert.AreEqual("All kinds of damage do about the same.", Codex.DescribeDamages(Through(same, same)));
            Assert.AreEqual("Weapons and spells: fire and cold best, slash and lightning worst.", Codex.DescribeDamages(Through(fire, fire)));
            Assert.AreEqual("Weapons: fire and cold best, slash and lightning worst. Spells: lightning worst.", Codex.DescribeDamages(Through(fire, noLightning)));
            Assert.AreEqual("Weapons: all about the same. Spells: lightning worst.", Codex.DescribeDamages(Through(same, noLightning)));
            Assert.AreEqual("All kinds of damage do about the same.", Codex.DescribeDamages(Through(new float[8], new float[8])));
        }
    }
}
