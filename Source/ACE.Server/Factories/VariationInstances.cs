using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.Database.Models.World;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;

namespace ACE.Server.Factories
{
    /// <summary>
    /// Luminarch: variations. The objects placed in a landblock, made ready for a copy of it.
    /// </summary>
    public static class VariationInstances
    {
        /// <summary>
        /// The instances for a landblock of a variation: its own ones if it has any, or else those of the normal world.<para />
        /// A private run has those of the variation it was made from.
        /// </summary>
        public static List<LandblockInstance> Load(Landblock landblock, List<LandblockInstance> normal)
        {
            var run = VariationRuns.Get(landblock.Variation);

            if (landblock.Variation < 0 && run == null)
            {
                // Something came here after the run closed. There is nothing to see.
                landblock.SetInstances([], false, false);
                return [];
            }

            var source = run?.Source ?? landblock.Variation;
            var own = source > 0 ? VariationDatabase.Get(landblock.Id.Landblock, source) : null;

            // Every challenge of the Proving Grounds is a fresh copy, so its chests would be full each time
            var instances = Copy(own?.Instances ?? normal, i => DatabaseManager.World.GetCachedWeenie(i.WeenieClassId) is var weenie && weenie?.WeenieType is var type && !IsHousing(type) && (run?.Weekly == null || weenie != null && WeeklyDungeons.IsKept(weenie.WeenieType, weenie.PropertiesGenerator is { Count: > 0 })) && !(run?.IsTrial == true && type == WeenieType.Chest),
                own == null ? i => PortalMilestones.Find(i.Guid, i.WeenieClassId) : null);   // a copy of the normal world must not be a way around its milestones

            landblock.SetInstances(instances, own != null, own?.Encounters ?? true);

            return instances;
        }

        /// <summary>
        /// Copies the instances of the normal world. The copies have temporary guids, and are linked to each other as the originals are.<para />
        /// Houses are left out: a house has one owner, and is known everywhere by its guid.
        /// </summary>
        public static List<LandblockInstance> Copy(List<LandblockInstance> instances)
        {
            return Copy(instances, i => !IsHousing(DatabaseManager.World.GetCachedWeenie(i.WeenieClassId)?.WeenieType));
        }

        /// <param name="milestone">The milestone that a portal asks for. By default, the one in its list</param>
        public static List<LandblockInstance> Copy(List<LandblockInstance> instances, Func<LandblockInstance, bool> include, Func<LandblockInstance, string> milestone = null)
        {
            milestone ??= i => i.PortalMilestone;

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
                PortalVariation = i.PortalVariation,
                PortalMilestone = milestone(i),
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

        public static bool IsHousing(WeenieType? type)
        {
            return type is WeenieType.House or WeenieType.SlumLord or WeenieType.Hook or WeenieType.Storage or WeenieType.HousePortal or WeenieType.BootSpot;
        }
    }
}
