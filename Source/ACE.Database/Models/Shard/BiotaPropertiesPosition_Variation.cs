using Microsoft.EntityFrameworkCore;

namespace ACE.Database.Models.Shard;

// Luminarch: variations. The column is added by Database/Updates/Shard/2026-12-24-00-Luminarch-Position-Variation.sql
public partial class BiotaPropertiesPosition
{
    /// <summary>
    /// The variation this position is in. null and 0 are the normal world.
    /// </summary>
    public int? Variation { get; set; }
}

public partial class ShardDbContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BiotaPropertiesPosition>().Property(e => e.Variation).HasColumnName("variation");
        CreateVariationModels(modelBuilder);
        CreateVariationRunModel(modelBuilder);
        CreateQuestBonusModels(modelBuilder);
        CreateAchievementModels(modelBuilder);
    }
}
