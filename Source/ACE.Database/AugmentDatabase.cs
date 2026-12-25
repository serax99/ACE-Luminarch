using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;

namespace ACE.Database
{
    /// <summary>
    /// What an augmentation costs and how much it does
    /// </summary>
    /// <param name="Cost">The luminance the first one costs</param>
    /// <param name="Step">How much more each one costs than the one before it</param>
    /// <param name="Max">The most a character can buy</param>
    /// <param name="Effect">Multiplies what it does</param>
    public record AugmentTerms(string Name, long Cost, long Step, int Max, double Effect);

    /// <summary>
    /// Luminarch: augmentations. The table is added by Database/Updates/Shard/2026-12-25-05-Luminarch-Augments.sql
    /// </summary>
    public static class AugmentDatabase
    {
        private class TermsRow
        {
            public string Name { get; set; }
            public long Cost { get; set; }
            public long Step { get; set; }
            public int Max { get; set; }
            public double Effect { get; set; }
        }

        public static List<AugmentTerms> GetTerms()
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<TermsRow>($"SELECT name AS Name, cost AS Cost, step AS Step, max AS Max, effect AS Effect FROM augment")
                .ToList().Select(r => new AugmentTerms(r.Name, r.Cost, r.Step, r.Max, r.Effect)).ToList();
        }

        public static void Save(AugmentTerms t)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"REPLACE INTO augment (name, cost, step, max, effect) VALUES ({t.Name}, {t.Cost}, {t.Step}, {t.Max}, {t.Effect})");
        }
    }
}
