using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;
using ACE.Database.Models.World;

namespace ACE.Database
{
    /// <summary>
    /// Luminarch: variations. The objects placed in permanent variations, and the portals that lead there.<para />
    /// They are in the shard database, because an update of the world database deletes everything in it.
    /// </summary>
    public static class VariationDatabase
    {
        /// <summary>
        /// Guids have room for this many objects in a landblock, as in the normal world
        /// </summary>
        public const int MaxInstances = 0x1000;

        public record Content(List<LandblockInstance> Instances, bool Encounters);

        private static uint FirstGuid(ushort landblock) => 0x70000000 | (uint)landblock << 12;

        /// <summary>
        /// The objects a landblock has in a variation, or null if it has no list of its own: then it has the objects of the normal world.
        /// </summary>
        public static Content Get(ushort landblock, int variation)
        {
            using var context = new ShardDbContext();
            context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

            var own = context.VariationLandblock.FirstOrDefault(l => l.Variation == variation && l.Landblock == landblock);

            if (own == null)
                return null;

            var min = FirstGuid(landblock);
            var max = min | 0xFFF;

            var rows = context.VariationLandblockInstance.Where(i => i.Variation == variation && i.Guid >= min && i.Guid <= max).OrderBy(i => i.Guid).ToList();
            var links = context.VariationLandblockInstanceLink.Where(l => l.Variation == variation && l.ParentGuid >= min && l.ParentGuid <= max).ToList().ToLookup(l => l.ParentGuid);

            var instances = rows.Select(i => new LandblockInstance
            {
                Guid = i.Guid,
                Landblock = landblock,
                WeenieClassId = i.WeenieClassId,
                ObjCellId = i.ObjCellId,
                OriginX = i.OriginX,
                OriginY = i.OriginY,
                OriginZ = i.OriginZ,
                AnglesW = i.AnglesW,
                AnglesX = i.AnglesX,
                AnglesY = i.AnglesY,
                AnglesZ = i.AnglesZ,
                IsLinkChild = i.IsLinkChild,
                PortalVariation = i.PortalVariation,
                PortalMilestone = i.PortalMilestone,
                LandblockInstanceLink = links[i.Guid].Select(l => new LandblockInstanceLink { ParentGuid = l.ParentGuid, ChildGuid = l.ChildGuid }).ToList(),
            }).ToList();

            return new Content(instances, own.Encounters);
        }

        /// <summary>
        /// Gives a landblock its own list of objects in a variation, in place of the one it had.<para />
        /// The instances can have any guids: they are numbered anew here.
        /// </summary>
        public static void Save(ushort landblock, int variation, List<LandblockInstance> instances, bool encounters)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(variation, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(instances.Count, MaxInstances);

            var guids = instances.Select((instance, number) => (instance.Guid, Saved: FirstGuid(landblock) | (uint)number)).ToDictionary(g => g.Guid, g => g.Saved);

            Replace(landblock, variation, context =>
            {
                context.VariationLandblock.Add(new VariationLandblock { Variation = variation, Landblock = landblock, Encounters = encounters });

                context.VariationLandblockInstance.AddRange(instances.Select(i => new VariationLandblockInstance
                {
                    Variation = variation,
                    Guid = guids[i.Guid],
                    WeenieClassId = i.WeenieClassId,
                    ObjCellId = i.ObjCellId,
                    OriginX = i.OriginX,
                    OriginY = i.OriginY,
                    OriginZ = i.OriginZ,
                    AnglesW = i.AnglesW,
                    AnglesX = i.AnglesX,
                    AnglesY = i.AnglesY,
                    AnglesZ = i.AnglesZ,
                    IsLinkChild = i.IsLinkChild,
                    PortalVariation = i.PortalVariation,
                    PortalMilestone = i.PortalMilestone,
                }));

                context.VariationLandblockInstanceLink.AddRange(instances
                    .SelectMany(i => i.LandblockInstanceLink.Select(l => l.ChildGuid).Where(guids.ContainsKey).Distinct()
                        .Select(child => new VariationLandblockInstanceLink { Variation = variation, ParentGuid = guids[i.Guid], ChildGuid = guids[child] })));
            });
        }

        /// <summary>
        /// Removes a landblock's own list, so that it has the objects of the normal world again
        /// </summary>
        public static void Remove(ushort landblock, int variation)
        {
            Replace(landblock, variation, _ => { });
        }

        private static void Replace(ushort landblock, int variation, Action<ShardDbContext> add)
        {
            var min = FirstGuid(landblock);
            var max = min | 0xFFF;

            using var context = new ShardDbContext();

            // all of it or nothing, also if the connection fails halfway and it is tried again
            context.Database.CreateExecutionStrategy().Execute(() =>
            {
                context.ChangeTracker.Clear();

                using var transaction = context.Database.BeginTransaction();

                context.VariationLandblockInstanceLink.Where(l => l.Variation == variation && l.ParentGuid >= min && l.ParentGuid <= max).ExecuteDelete();
                context.VariationLandblockInstance.Where(i => i.Variation == variation && i.Guid >= min && i.Guid <= max).ExecuteDelete();
                context.VariationLandblock.Where(l => l.Variation == variation && l.Landblock == landblock).ExecuteDelete();

                add(context);

                context.SaveChanges();
                transaction.Commit();
            });
        }

        /// <summary>
        /// The landblocks that have their own objects, by variation
        /// </summary>
        public static List<VariationLandblock> GetLandblocks()
        {
            using var context = new ShardDbContext();

            return context.VariationLandblock.AsNoTracking().OrderBy(l => l.Variation).ThenBy(l => l.Landblock).ToList();
        }

        // The files with the same content, see VariationFiles. The hash is of what the file and the database had in common when they were last compared.

        public static List<string> GetFileNames()
        {
            using var context = new ShardDbContext();

            return context.VariationFile.AsNoTracking().Select(f => f.Name).ToList();
        }

        /// <returns>null if the file isn't known</returns>
        public static string GetFileHash(string name)
        {
            using var context = new ShardDbContext();

            return context.VariationFile.AsNoTracking().FirstOrDefault(f => f.Name == name)?.Hash;
        }

        /// <param name="hash">null if there is no such file any more</param>
        public static void SetFileHash(string name, string hash)
        {
            using var context = new ShardDbContext();

            if (hash == null)
                context.Database.ExecuteSql($"DELETE FROM variation_file WHERE name = {name}");
            else
                context.Database.ExecuteSql($"REPLACE INTO variation_file (name, hash) VALUES ({name}, {hash})");
        }

        public static void ForgetFiles()
        {
            using var context = new ShardDbContext();

            context.VariationFile.ExecuteDelete();
        }

        public static List<VariationPortal> GetPortals()
        {
            using var context = new ShardDbContext();

            return context.VariationPortal.AsNoTracking().ToList();
        }

        /// <summary>
        /// The portals in variations that ask for a milestone
        /// </summary>
        public static List<VariationLandblockInstance> GetPortalsWithMilestone()
        {
            using var context = new ShardDbContext();

            return context.VariationLandblockInstance.AsNoTracking().Where(i => i.PortalMilestone != null).OrderBy(i => i.Variation).ThenBy(i => i.Guid).ToList();
        }

        /// <summary>
        /// Saves which variation a portal of the normal world leads to. null removes it.
        /// </summary>
        public static void SetPortal(uint guid, uint weenieClassId, int? variation)
        {
            using var context = new ShardDbContext();

            var portal = context.VariationPortal.FirstOrDefault(p => p.Guid == guid);

            if (variation == null)
            {
                if (portal != null)
                    context.VariationPortal.Remove(portal);
            }
            else
            {
                if (portal == null)
                    context.VariationPortal.Add(portal = new VariationPortal { Guid = guid });

                portal.WeenieClassId = weenieClassId;
                portal.Variation = variation.Value;
            }

            context.SaveChanges();
        }
    }
}
