using Microsoft.EntityFrameworkCore;

namespace ACE.Database.Models.Shard;

// Luminarch: variations. The tables are added by Database/Updates/Shard/2026-12-25-00-Luminarch-Variation-Content.sql

/// <summary>
/// A landblock that has its own objects in a variation
/// </summary>
public class VariationLandblock
{
    public int Variation { get; set; }

    public uint Landblock { get; set; }

    public bool Encounters { get; set; }
}

public class VariationLandblockInstance
{
    public int Variation { get; set; }

    public uint Guid { get; set; }

    public uint WeenieClassId { get; set; }

    public uint ObjCellId { get; set; }

    public float OriginX { get; set; }

    public float OriginY { get; set; }

    public float OriginZ { get; set; }

    public float AnglesW { get; set; }

    public float AnglesX { get; set; }

    public float AnglesY { get; set; }

    public float AnglesZ { get; set; }

    public bool IsLinkChild { get; set; }

    public int? PortalVariation { get; set; }

    public string PortalMilestone { get; set; }
}

public class VariationLandblockInstanceLink
{
    public int Variation { get; set; }

    public uint ParentGuid { get; set; }

    public uint ChildGuid { get; set; }
}

/// <summary>
/// A portal of the normal world that leads to a variation
/// </summary>
public class VariationPortal
{
    public uint Guid { get; set; }

    public uint WeenieClassId { get; set; }

    public int Variation { get; set; }
}

/// <summary>
/// A file with content of variations, as it was when it had the same as the database. Added by 2026-12-26-14-Luminarch-Variation-Files.sql
/// </summary>
public class VariationFile
{
    public string Name { get; set; }

    public string Hash { get; set; }
}

public partial class ShardDbContext
{
    public virtual DbSet<VariationLandblock> VariationLandblock { get; set; }

    public virtual DbSet<VariationLandblockInstance> VariationLandblockInstance { get; set; }

    public virtual DbSet<VariationLandblockInstanceLink> VariationLandblockInstanceLink { get; set; }

    public virtual DbSet<VariationPortal> VariationPortal { get; set; }

    public virtual DbSet<VariationFile> VariationFile { get; set; }

    private static void CreateVariationModels(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VariationFile>(entity =>
        {
            entity.ToTable("variation_file");
            entity.HasKey(e => e.Name);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(32);
            entity.Property(e => e.Hash).HasColumnName("hash").HasMaxLength(64);
        });

        modelBuilder.Entity<VariationLandblock>(entity =>
        {
            entity.ToTable("variation_landblock");
            entity.HasKey(e => new { e.Variation, e.Landblock });
            entity.Property(e => e.Variation).HasColumnName("variation").ValueGeneratedNever();
            entity.Property(e => e.Landblock).HasColumnName("landblock").ValueGeneratedNever();
            entity.Property(e => e.Encounters).HasColumnName("encounters").ValueGeneratedNever();
        });

        modelBuilder.Entity<VariationLandblockInstance>(entity =>
        {
            entity.ToTable("variation_landblock_instance");
            entity.HasKey(e => new { e.Variation, e.Guid });
            entity.Property(e => e.Variation).HasColumnName("variation").ValueGeneratedNever();
            entity.Property(e => e.Guid).HasColumnName("guid").ValueGeneratedNever();
            entity.Property(e => e.WeenieClassId).HasColumnName("weenie_class_id");
            entity.Property(e => e.ObjCellId).HasColumnName("obj_cell_id");
            entity.Property(e => e.OriginX).HasColumnName("origin_x");
            entity.Property(e => e.OriginY).HasColumnName("origin_y");
            entity.Property(e => e.OriginZ).HasColumnName("origin_z");
            entity.Property(e => e.AnglesW).HasColumnName("angles_w");
            entity.Property(e => e.AnglesX).HasColumnName("angles_x");
            entity.Property(e => e.AnglesY).HasColumnName("angles_y");
            entity.Property(e => e.AnglesZ).HasColumnName("angles_z");
            entity.Property(e => e.IsLinkChild).HasColumnName("is_link_child");
            entity.Property(e => e.PortalVariation).HasColumnName("portal_variation");
            entity.Property(e => e.PortalMilestone).HasColumnName("portal_milestone");
        });

        modelBuilder.Entity<VariationLandblockInstanceLink>(entity =>
        {
            entity.ToTable("variation_landblock_instance_link");
            entity.HasKey(e => new { e.Variation, e.ParentGuid, e.ChildGuid });
            entity.Property(e => e.Variation).HasColumnName("variation").ValueGeneratedNever();
            entity.Property(e => e.ParentGuid).HasColumnName("parent_guid").ValueGeneratedNever();
            entity.Property(e => e.ChildGuid).HasColumnName("child_guid").ValueGeneratedNever();
        });

        modelBuilder.Entity<VariationPortal>(entity =>
        {
            entity.ToTable("variation_portal");
            entity.HasKey(e => e.Guid);
            entity.Property(e => e.Guid).HasColumnName("guid").ValueGeneratedNever();
            entity.Property(e => e.WeenieClassId).HasColumnName("weenie_class_id");
            entity.Property(e => e.Variation).HasColumnName("variation");
        });
    }
}
