using System;
using System.Linq;

using ACE.Database;
using ACE.Entity;
using ACE.Server.Entity;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class ChallengeTests
    {
        private static readonly Position place = new Position(0xA9B40019, 84.25f, 7.1f, 94.005f, 0.1f, 0.2f, -0.3f, 0.9f) { Variation = 2 };

        private static Challenge Make(ChallengeType type, params int[] waves)
        {
            return new Challenge("test", type, "A Test", true, 3, place, 60, 0.1, 5, 0x7A9B4E00, place) { Spawns = waves.Select(w => new ChallengeSpawn(w, 7, 2, place)).ToList() };
        }

        [TestMethod]
        [DataRow(ChallengeType.Damage, 10, 5, 9, 1, true)]
        [DataRow(ChallengeType.Speed, 10, 10, 9, 9, false)]
        [DataRow(ChallengeType.Speed, 8, 8, 9, 9, true)]
        [DataRow(ChallengeType.Wave, 300, 50, 300, 60, true)]
        [DataRow(ChallengeType.Wave, 300, 60, 300, 60, false)]
        public void IsBetter_ComparesScoreThenTime(ChallengeType type, long score, long time, long otherScore, long otherTime, bool expected)
        {
            Assert.AreEqual(expected, Challenge.IsBetter(type, score, time, otherScore, otherTime));
        }

        [TestMethod]
        [DataRow(ChallengeType.Speed, "b,a,c")]
        [DataRow(ChallengeType.Damage, "c,a,b")]
        public void Rank_OrdersAsIsBetter(ChallengeType type, string expected)
        {
            ChallengeScoreRow Row(string name, long score, long time) => new() { CharacterName = name, Score = score, Time = time };

            Assert.AreEqual(expected, string.Join(',', Challenge.Rank(type, [Row("a", 5, 5), Row("b", 1, 1), Row("c", 9, 9)]).Select(s => s.CharacterName)));
        }

        [TestMethod]
        [DataRow(ChallengeType.Wave, 300, "3 waves")]
        [DataRow(ChallengeType.Wave, 245, "2 waves and 45% of the next")]
        [DataRow(ChallengeType.Speed, 12345, "2:03.45")]
        [DataRow(ChallengeType.Defense, 5, "0:00.05")]
        public void Format_IsReadable(ChallengeType type, long score, string expected)
        {
            Assert.AreEqual(expected, Challenge.Format(type, score));
        }

        [TestMethod]
        public void GetProblem_FindsMissingWaves()
        {
            Assert.IsNotNull(Make(ChallengeType.Wave).GetProblem());
            StringAssert.Contains(Make(ChallengeType.Wave, 1, 4).GetProblem(), "2, 3");
            Assert.IsNull(Make(ChallengeType.Wave, 2, 1, 1).GetProblem());
        }

        [TestMethod]
        public void Row_RoundTrip_KeepsEverything()
        {
            var made = Make(ChallengeType.Defense, 1);
            var read = Challenge.FromRow(made.ToRow(), [new ChallengeSpawnRow { Wave = 1, WeenieClassId = 7, Count = 2, Position = Challenge.ToText(place) }]);

            Assert.AreEqual(Challenge.ToText(place), Challenge.ToText(read.Entrance));
            Assert.AreEqual(place.RotationZ, read.PortalExit.RotationZ);
            Assert.AreEqual(2, read.Entrance.Variation);
            Assert.AreEqual((made.Type, made.Season, made.Growth, made.MinLevel, made.PortalGuid), (read.Type, read.Season, read.Growth, read.MinLevel, read.PortalGuid));
            Assert.AreEqual(1, read.Spawns.Count);
        }
    }
}
