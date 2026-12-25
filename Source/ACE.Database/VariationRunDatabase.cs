using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database.Models.Shard;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;

namespace ACE.Database
{
    /// <summary>
    /// Luminarch: variations. The private runs that are open.<para />
    /// A run doesn't survive a restart, but corpses in it do, and players can have logged out there. This tells where they go.
    /// </summary>
    public static class VariationRunDatabase
    {
        /// <returns>The number of the new run. Its variation is that number below 0.</returns>
        public static int Add(Position exit)
        {
            using var context = new ShardDbContext();

            var run = new SavedVariationRun
            {
                ExitObjCellId = exit.Cell,
                ExitOriginX = exit.PositionX,
                ExitOriginY = exit.PositionY,
                ExitOriginZ = exit.PositionZ,
                ExitAnglesW = exit.RotationW,
                ExitAnglesX = exit.RotationX,
                ExitAnglesY = exit.RotationY,
                ExitAnglesZ = exit.RotationZ,
                ExitVariation = exit.VariationOrNormal,
            };

            context.VariationRun.Add(run);
            context.SaveChanges();

            return run.Id;
        }

        public static void Remove(int id)
        {
            using var context = new ShardDbContext();

            context.VariationRun.Where(r => r.Id == id).ExecuteDelete();
        }

        public static List<(int Id, Position Exit)> GetAll()
        {
            using var context = new ShardDbContext();

            return context.VariationRun.AsNoTracking().OrderBy(r => r.Id).ToList().Select(r => (r.Id,
                new Position(r.ExitObjCellId, r.ExitOriginX, r.ExitOriginY, r.ExitOriginZ, r.ExitAnglesX, r.ExitAnglesY, r.ExitAnglesZ, r.ExitAnglesW) { Variation = r.ExitVariation })).ToList();
        }

        /// <summary>
        /// Moves the saved corpses of a variation to the exit, and removes everything else that lies there.<para />
        /// This reads the whole table of positions, so it is only for runs that were still open when the server stopped.
        /// </summary>
        public static (int Corpses, int Items) Clear(int variation, Position exit)
        {
            const ushort location = (ushort)PositionType.Location;

            var shard = DatabaseManager.Shard.BaseDatabase;
            int corpses = 0, items = 0;

            using var context = new ShardDbContext();

            var objects = context.BiotaPropertiesPosition
                .Where(p => p.PositionType == location && p.Variation == variation && p.ObjectId >= 0x80000000)
                .Join(context.Biota, p => p.ObjectId, b => b.Id, (_, b) => new { b.Id, b.WeenieType })
                .ToList();

            foreach (var wo in objects)
            {
                // Something that was picked up there can still have that location, though it is in a pack or worn by now
                if (context.BiotaPropertiesIID.Any(i => i.ObjectId == wo.Id && i.Value != 0
                    && (i.Type == (ushort)PropertyInstanceId.Container || i.Type == (ushort)PropertyInstanceId.Wielder)))
                    continue;

                if (wo.WeenieType == (int)WeenieType.Corpse)
                {
                    context.BiotaPropertiesPosition.Where(p => p.ObjectId == wo.Id && p.PositionType == location).ExecuteUpdate(p => p
                        .SetProperty(x => x.ObjCellId, exit.Cell)
                        .SetProperty(x => x.OriginX, exit.PositionX)
                        .SetProperty(x => x.OriginY, exit.PositionY)
                        .SetProperty(x => x.OriginZ, exit.PositionZ)
                        .SetProperty(x => x.AnglesW, exit.RotationW)
                        .SetProperty(x => x.AnglesX, exit.RotationX)
                        .SetProperty(x => x.AnglesY, exit.RotationY)
                        .SetProperty(x => x.AnglesZ, exit.RotationZ)
                        .SetProperty(x => x.Variation, exit.VariationOrNormal));

                    corpses++;
                }
                else
                {
                    shard.RemoveBiotasInParallel(shard.GetInventoryInParallel(wo.Id, true).Select(i => i.Id).Append(wo.Id));
                    items++;
                }
            }

            return (corpses, items);
        }
    }
}
