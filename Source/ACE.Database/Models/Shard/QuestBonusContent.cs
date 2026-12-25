using Microsoft.EntityFrameworkCore;

namespace ACE.Database.Models.Shard;

// Luminarch: quest bonus. The tables are added by Database/Updates/Shard/2026-12-25-02-Luminarch-Quest-Bonus.sql

/// <summary>
/// A quest that a character of the account has received, and maybe completed
/// </summary>
public class QuestBonusQuest
{
    public uint AccountId { get; set; }

    public string Quest { get; set; }

    public bool Completed { get; set; }
}

/// <summary>
/// A quest that gives no quest bonus
/// </summary>
public class QuestBonusExcluded
{
    public string Quest { get; set; }
}

public partial class ShardDbContext
{
    public virtual DbSet<QuestBonusQuest> QuestBonus { get; set; }

    public virtual DbSet<QuestBonusExcluded> QuestBonusExcluded { get; set; }

    private static void CreateQuestBonusModels(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QuestBonusQuest>(entity =>
        {
            entity.ToTable("quest_bonus");
            entity.HasKey(e => new { e.AccountId, e.Quest });
            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.Quest).HasColumnName("quest");
            entity.Property(e => e.Completed).HasColumnName("completed");
        });

        modelBuilder.Entity<QuestBonusExcluded>(entity =>
        {
            entity.ToTable("quest_bonus_excluded");
            entity.HasKey(e => e.Quest);
            entity.Property(e => e.Quest).HasColumnName("quest");
        });
    }
}
