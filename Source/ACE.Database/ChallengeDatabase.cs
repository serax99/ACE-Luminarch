using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;

namespace ACE.Database
{
    public class ChallengeRow
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public bool Enabled { get; set; }
        public int Season { get; set; }
        public string Entrance { get; set; }
        public int Seconds { get; set; }
        public double Growth { get; set; }
        public int MinLevel { get; set; }
        public uint? PortalGuid { get; set; }
        public string PortalExit { get; set; }
    }

    public class ChallengeSpawnRow
    {
        public string Challenge { get; set; }
        public int Wave { get; set; }
        public uint WeenieClassId { get; set; }
        public int Count { get; set; }
        public string Position { get; set; }
    }

    public class ChallengeScoreRow
    {
        public string Challenge { get; set; }
        public int Season { get; set; }
        public uint CharacterId { get; set; }
        public string CharacterName { get; set; }
        public int Level { get; set; }
        public long Score { get; set; }
        public long Time { get; set; }
        public DateTime ReachedAt { get; set; }
    }

    /// <summary>
    /// Luminarch: Proving Grounds. The tables are added by Database/Updates/Shard/2026-12-25-06-Luminarch-Challenges.sql
    /// </summary>
    public static class ChallengeDatabase
    {
        public static List<ChallengeRow> GetChallenges()
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<ChallengeRow>($"SELECT name AS Name, type AS Type, title AS Title, enabled = 1 AS Enabled, season AS Season, entrance AS Entrance, seconds AS Seconds, growth AS Growth, min_level AS MinLevel, portal_guid AS PortalGuid, portal_exit AS PortalExit FROM challenge").ToList();
        }

        public static List<ChallengeSpawnRow> GetSpawns()
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<ChallengeSpawnRow>($"SELECT challenge AS Challenge, wave AS Wave, weenie_class_id AS WeenieClassId, count AS Count, position AS Position FROM challenge_spawn ORDER BY id").ToList();
        }

        public static List<ChallengeScoreRow> GetScores()
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<ChallengeScoreRow>($"SELECT challenge AS Challenge, season AS Season, character_id AS CharacterId, character_name AS CharacterName, level AS Level, score AS Score, time AS Time, reached_at AS ReachedAt FROM challenge_score").ToList();
        }

        public static void Save(ChallengeRow c)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"REPLACE INTO challenge (name, type, title, enabled, season, entrance, seconds, growth, min_level, portal_guid, portal_exit) VALUES ({c.Name}, {c.Type}, {c.Title}, {c.Enabled}, {c.Season}, {c.Entrance}, {c.Seconds}, {c.Growth}, {c.MinLevel}, {c.PortalGuid}, {c.PortalExit})");
        }

        public static void AddSpawn(ChallengeSpawnRow s)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"INSERT INTO challenge_spawn (challenge, wave, weenie_class_id, count, position) VALUES ({s.Challenge}, {s.Wave}, {s.WeenieClassId}, {s.Count}, {s.Position})");
        }

        /// <param name="wave">null for all of them</param>
        public static void RemoveSpawns(string challenge, int? wave)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"DELETE FROM challenge_spawn WHERE challenge = {challenge} AND ({wave} IS NULL OR wave = {wave})");
        }

        public static void SaveScore(ChallengeScoreRow s)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"REPLACE INTO challenge_score (challenge, season, character_id, character_name, level, score, time, reached_at) VALUES ({s.Challenge}, {s.Season}, {s.CharacterId}, {s.CharacterName}, {s.Level}, {s.Score}, {s.Time}, {s.ReachedAt})");
        }

        public static void RemoveScore(string challenge, int season, uint characterId)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"DELETE FROM challenge_score WHERE challenge = {challenge} AND season = {season} AND character_id = {characterId}");
        }

        /// <summary>
        /// Removes a challenge with its spawns and all its scores
        /// </summary>
        public static void Remove(string challenge)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"DELETE FROM challenge_spawn WHERE challenge = {challenge}");
            context.Database.ExecuteSql($"DELETE FROM challenge_score WHERE challenge = {challenge}");
            context.Database.ExecuteSql($"DELETE FROM challenge WHERE name = {challenge}");
        }
    }
}
