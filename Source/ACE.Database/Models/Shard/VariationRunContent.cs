using Microsoft.EntityFrameworkCore;

namespace ACE.Database.Models.Shard;

// Luminarch: variations. The table is added by Database/Updates/Shard/2026-12-25-01-Luminarch-Variation-Runs.sql

/// <summary>
/// A private run that is open, and where its players and corpses go when it closes
/// </summary>
public class SavedVariationRun
{
    public int Id { get; set; }

    public uint ExitObjCellId { get; set; }

    public float ExitOriginX { get; set; }

    public float ExitOriginY { get; set; }

    public float ExitOriginZ { get; set; }

    public float ExitAnglesW { get; set; }

    public float ExitAnglesX { get; set; }

    public float ExitAnglesY { get; set; }

    public float ExitAnglesZ { get; set; }

    public int ExitVariation { get; set; }
}

public partial class ShardDbContext
{
    public virtual DbSet<SavedVariationRun> VariationRun { get; set; }

    private static void CreateVariationRunModel(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SavedVariationRun>(entity =>
        {
            entity.ToTable("variation_run");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(e => e.ExitObjCellId).HasColumnName("exit_obj_cell_id");
            entity.Property(e => e.ExitOriginX).HasColumnName("exit_origin_x");
            entity.Property(e => e.ExitOriginY).HasColumnName("exit_origin_y");
            entity.Property(e => e.ExitOriginZ).HasColumnName("exit_origin_z");
            entity.Property(e => e.ExitAnglesW).HasColumnName("exit_angles_w");
            entity.Property(e => e.ExitAnglesX).HasColumnName("exit_angles_x");
            entity.Property(e => e.ExitAnglesY).HasColumnName("exit_angles_y");
            entity.Property(e => e.ExitAnglesZ).HasColumnName("exit_angles_z");
            entity.Property(e => e.ExitVariation).HasColumnName("exit_variation");
        });
    }
}
