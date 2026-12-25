using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.Database.Models.World;
using ACE.Entity.Enum;
using ACE.Server.Managers;

namespace ACE.Server.Factories
{
    /// <summary>
    /// Luminarch: variations. The objects placed in a landblock, made ready for a copy of it.
    /// </summary>
    public static class VariationInstances
    {
        /// <summary>
        /// Copies the instances of the normal world. The copies have temporary guids, and are linked to each other as the originals are.<para />
        /// Houses are left out: a house has one owner, and is known everywhere by its guid.
        /// </summary>
        public static List<LandblockInstance> Copy(List<LandblockInstance> instances)
        {
            return Copy(instances, i => !IsHousing(DatabaseManager.World.GetCachedWeenie(i.WeenieClassId)?.WeenieType));
        }

        public static List<LandblockInstance> Copy(List<LandblockInstance> instances, Func<LandblockInstance, bool> include)
        {
            var included = instances.Where(include).ToList();
            var guids = included.ToDictionary(i => i.Guid, _ => VariationGuids.Next().Full);

            // The instances are the world database's cached ones, so they must not be changed.
            return included.Select(i => new LandblockInstance
            {
                Guid = guids[i.Guid],
                Landblock = i.Landblock,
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
                LastModified = i.LastModified,
                LandblockInstanceLink = i.LandblockInstanceLink.Where(l => guids.ContainsKey(l.ChildGuid)).Select(l => new LandblockInstanceLink
                {
                    Id = l.Id,
                    ParentGuid = guids[i.Guid],
                    ChildGuid = guids[l.ChildGuid],
                    LastModified = l.LastModified,
                }).ToList(),
            }).ToList();
        }

        private static bool IsHousing(WeenieType? type)
        {
            return type is WeenieType.House or WeenieType.SlumLord or WeenieType.Hook or WeenieType.Storage or WeenieType.HousePortal or WeenieType.BootSpot;
        }
    }
}
