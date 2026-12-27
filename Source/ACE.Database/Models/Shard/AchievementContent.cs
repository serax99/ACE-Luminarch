using Microsoft.EntityFrameworkCore;

namespace ACE.Database.Models.Shard;

// Luminarch: achievements. The tables are added by Database/Updates/Shard/2026-12-26-10-Luminarch-Achievements.sql

/// <summary>
/// How much of something an account has earned
/// </summary>
public class AchievementCount
{
    public uint AccountId { get; set; }

    public string Kind { get; set; }

    public decimal Amount { get; set; }
}

/// <summary>
/// A rank that an account has reached
/// </summary>
public class AchievementRank
{
    public uint AccountId { get; set; }

    public string Achievement { get; set; }

    public int Rank { get; set; }
}

public partial class ShardDbContext
{
    public virtual DbSet<AchievementCount> AchievementCount { get; set; }

    public virtual DbSet<AchievementRank> AchievementRank { get; set; }

    private static void CreateAchievementModels(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AchievementCount>(entity =>
        {
            entity.ToTable("achievement_count");
            entity.HasKey(e => new { e.AccountId, e.Kind });
            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.Kind).HasColumnName("kind");
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("decimal(28,0)");
        });

        modelBuilder.Entity<AchievementRank>(entity =>
        {
            entity.ToTable("achievement_rank");
            entity.HasKey(e => new { e.AccountId, e.Achievement, e.Rank });
            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.Achievement).HasColumnName("achievement");
            entity.Property(e => e.Rank).HasColumnName("rank");
        });
    }
}
