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
    /// <param name="Curve">The cost times the number of the augmentation to this power. 1 is a straight line, and higher makes later ones dearer</param>
    /// <param name="Max">The most a character can buy</param>
    /// <param name="Effect">Multiplies what it does</param>
    /// <param name="GemStep">After so many, each one takes one gem more than before. 0 for always one</param>
    /// <param name="Radiance">How much more Radiance each one costs after <paramref name="RadianceFrom"/></param>
    /// <param name="RadianceFrom">The last one without Radiance</param>
    public record AugmentTerms(string Name, long Cost, double Curve, int Max, double Effect, int GemStep = 0, long Radiance = 0, int RadianceFrom = 1000);

    /// <summary>
    /// Luminarch: augmentations. The table is added by Database/Updates/Shard/2026-12-25-05-Luminarch-Augments.sql, and 2026-12-27-16-Luminarch-Augment-Gems.sql and 2026-12-27-18-Luminarch-Augment-Curve.sql
    /// </summary>
    public static class AugmentDatabase
    {
        private class TermsRow
        {
            public string Name { get; set; }
            public long Cost { get; set; }
            public double Curve { get; set; }
            public int Max { get; set; }
            public double Effect { get; set; }
            public int GemStep { get; set; }
            public long Radiance { get; set; }
            public int RadianceFrom { get; set; }
        }

        public static List<AugmentTerms> GetTerms()
        {
            using var context = new ShardDbContext();

            return context.Database.SqlQuery<TermsRow>($"SELECT name AS Name, cost AS Cost, curve AS Curve, max AS Max, effect AS Effect, gem_step AS GemStep, radiance AS Radiance, radiance_from AS RadianceFrom FROM augment")
                .ToList().Select(r => new AugmentTerms(r.Name, r.Cost, r.Curve, r.Max, r.Effect, r.GemStep, r.Radiance, r.RadianceFrom)).ToList();
        }

        public static void Save(AugmentTerms t)
        {
            using var context = new ShardDbContext();

            context.Database.ExecuteSql($"REPLACE INTO augment (name, cost, curve, max, effect, gem_step, radiance, radiance_from) VALUES ({t.Name}, {t.Cost}, {t.Curve}, {t.Max}, {t.Effect}, {t.GemStep}, {t.Radiance}, {t.RadianceFrom})");
        }
    }
}
