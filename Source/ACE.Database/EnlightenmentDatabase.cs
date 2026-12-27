using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;

namespace ACE.Database
{
    /// <summary>
    /// What the enlightenments from this one on need, until the next stage starts
    /// </summary>
    /// <param name="First">The first enlightenment it is for</param>
    /// <param name="Luminance">Times the number of the enlightenment, minus <paramref name="LuminanceMinus"/></param>
    /// <param name="Item">The weenie class id of the item it costs</param>
    /// <param name="ItemMinus">It costs as many items as the number of the enlightenment, minus this, for every <paramref name="ItemEvery"/></param>
    /// <param name="ItemEvery">With 5, five enlightenments in a row cost the same, and the next five one more</param>
    /// <param name="Quest">A quest the character must have completed</param>
    /// <param name="Auras">If the character needs all luminance auras</param>
    /// <param name="Society">If the character has to be Master of a society</param>
    /// <param name="Radiance">Radiance, times the number of the enlightenment, minus <paramref name="RadianceMinus"/></param>
    /// <param name="QuestPoints">The points of the quest bonus that the account must have. They aren't spent</param>
    public record EnlightenmentStage(int First, long Luminance = 0, uint? Item = null, int ItemMinus = 0, string Quest = null, bool Auras = false, bool Society = false,
        int LuminanceMinus = 0, long Radiance = 0, int RadianceMinus = 0, long QuestPoints = 0, int ItemEvery = 1)
    {
        public long GetLuminance(int enlightenment) => Multiply(Luminance, enlightenment - LuminanceMinus);

        public long GetRadiance(int enlightenment) => Multiply(Radiance, enlightenment - RadianceMinus);

        private static long Multiply(long amount, int times) => (long)Int128.Min((Int128)amount * Math.Max(0, times), long.MaxValue);

        public int GetItemCount(int enlightenment) => Item == null ? 0 : (int)(((long)Math.Max(0, enlightenment - ItemMinus) + Math.Max(1, ItemEvery) - 1) / Math.Max(1, ItemEvery));
    }

    /// <summary>
    /// Luminarch: enlightenment. The table is added by Database/Updates/Shard/2026-12-25-04-Luminarch-Enlightenment.sql, and 2026-12-27-17-Luminarch-Enlightenment-Costs.sql
    /// </summary>
    public static class EnlightenmentDatabase
    {
        private class StageRow
        {
            public int First { get; set; }
            public long Luminance { get; set; }
            public uint? Item { get; set; }
            public int ItemMinus { get; set; }
            public string Quest { get; set; }
            public bool Auras { get; set; }
            public bool Society { get; set; }
            public int LuminanceMinus { get; set; }
            public long Radiance { get; set; }
            public int RadianceMinus { get; set; }
            public long QuestPoints { get; set; }
            public int ItemEvery { get; set; }
        }

        public static List<EnlightenmentStage> GetStages()
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<StageRow>($"SELECT `first` AS First, luminance AS Luminance, item AS Item, item_minus AS ItemMinus, quest AS Quest, auras AS Auras, society AS Society, luminance_minus AS LuminanceMinus, radiance AS Radiance, radiance_minus AS RadianceMinus, quest_points AS QuestPoints, item_every AS ItemEvery FROM enlightenment_stage")
                .ToList().OrderBy(r => r.First).Select(r => new EnlightenmentStage(r.First, r.Luminance, r.Item, r.ItemMinus, r.Quest, r.Auras, r.Society, r.LuminanceMinus, r.Radiance, r.RadianceMinus, r.QuestPoints, r.ItemEvery)).ToList();
        }

        public static void SaveStage(EnlightenmentStage s)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"REPLACE INTO enlightenment_stage (`first`, luminance, item, item_minus, quest, auras, society, luminance_minus, radiance, radiance_minus, quest_points, item_every) VALUES ({s.First}, {s.Luminance}, {s.Item}, {s.ItemMinus}, {s.Quest}, {s.Auras}, {s.Society}, {s.LuminanceMinus}, {s.Radiance}, {s.RadianceMinus}, {s.QuestPoints}, {s.ItemEvery})");
        }

        public static void RemoveStage(int first)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"DELETE FROM enlightenment_stage WHERE `first` = {first}");
        }
    }
}
