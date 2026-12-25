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
    /// <param name="Luminance">Times the number of the enlightenment</param>
    /// <param name="Item">The weenie class id of the item it costs</param>
    /// <param name="ItemMinus">It costs as many items as the number of the enlightenment, minus this</param>
    /// <param name="Quest">A quest the character must have completed</param>
    /// <param name="Auras">If the character needs all luminance auras</param>
    /// <param name="Society">If the character has to be Master of a society</param>
    public record EnlightenmentStage(int First, long Luminance = 0, uint? Item = null, int ItemMinus = 0, string Quest = null, bool Auras = false, bool Society = false)
    {
        public long GetLuminance(int enlightenment) => (long)Int128.Min((Int128)Luminance * enlightenment, long.MaxValue);

        public int GetItemCount(int enlightenment) => Item == null ? 0 : Math.Max(0, enlightenment - ItemMinus);
    }

    /// <summary>
    /// Luminarch: enlightenment. The table is added by Database/Updates/Shard/2026-12-25-04-Luminarch-Enlightenment.sql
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
        }

        public static List<EnlightenmentStage> GetStages()
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<StageRow>($"SELECT `first` AS First, luminance AS Luminance, item AS Item, item_minus AS ItemMinus, quest AS Quest, auras AS Auras, society AS Society FROM enlightenment_stage")
                .ToList().OrderBy(r => r.First).Select(r => new EnlightenmentStage(r.First, r.Luminance, r.Item, r.ItemMinus, r.Quest, r.Auras, r.Society)).ToList();
        }

        public static void SaveStage(EnlightenmentStage s)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"REPLACE INTO enlightenment_stage (`first`, luminance, item, item_minus, quest, auras, society) VALUES ({s.First}, {s.Luminance}, {s.Item}, {s.ItemMinus}, {s.Quest}, {s.Auras}, {s.Society})");
        }

        public static void RemoveStage(int first)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"DELETE FROM enlightenment_stage WHERE `first` = {first}");
        }
    }
}
