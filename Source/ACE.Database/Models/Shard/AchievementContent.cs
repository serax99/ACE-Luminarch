using System;

using Microsoft.EntityFrameworkCore;

namespace ACE.Database.Models.Shard;

// Luminarch: achievements. The tables are added by Database/Updates/Shard/2026-12-26-10 to 13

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

    /// <summary>
    /// When its rewards were paid
    /// </summary>
    public DateTime? Claimed { get; set; }
}

/// <summary>
/// A milestone that an account has reached
/// </summary>
public class AccountMilestone
{
    public uint AccountId { get; set; }

    public string Id { get; set; }

    /// <summary>
    /// When the rewards were paid
    /// </summary>
    public DateTime? Claimed { get; set; }
}

/// <summary>
/// A portal of the normal world that asks for a milestone
/// </summary>
public class PortalMilestone
{
    public uint Guid { get; set; }

    public uint WeenieClassId { get; set; }

    public string Milestone { get; set; }
}

public partial class ShardDbContext
{
    public virtual DbSet<AchievementCount> AchievementCount { get; set; }

    public virtual DbSet<AchievementRank> AchievementRank { get; set; }

    public virtual DbSet<AccountMilestone> Milestone { get; set; }

    public virtual DbSet<PortalMilestone> PortalMilestone { get; set; }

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
            entity.Property(e => e.Claimed).HasColumnName("claimed");
        });

        modelBuilder.Entity<AccountMilestone>(entity =>
        {
            entity.ToTable("milestone");
            entity.HasKey(e => new { e.AccountId, e.Id });
            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.Id).HasColumnName("milestone");
            entity.Property(e => e.Claimed).HasColumnName("claimed");
        });

        modelBuilder.Entity<PortalMilestone>(entity =>
        {
            entity.ToTable("portal_milestone");
            entity.HasKey(e => e.Guid);
            entity.Property(e => e.Guid).HasColumnName("guid").ValueGeneratedNever();
            entity.Property(e => e.WeenieClassId).HasColumnName("weenie_class_id");
            entity.Property(e => e.Milestone).HasColumnName("milestone");
        });
    }
}
