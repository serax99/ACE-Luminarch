using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.Database.Models.World;
using ACE.Entity;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Entity;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: achievements. Which placed portals ask for a milestone.<para />
    /// For a portal of the normal world that is saved by its guid. One in a variation has it in its landblock's own list of objects.
    /// Where a variation or a private run has the objects of the normal world, it also has their milestones.
    /// </summary>
    public static class PortalMilestones
    {
        private static readonly Lazy<ConcurrentDictionary<uint, (uint WeenieClassId, string Milestone)>> normalWorld = new(() =>
            new(AchievementDatabase.GetPortals().Select(p => KeyValuePair.Create(p.Guid, (p.WeenieClassId, p.Milestone)))));

        /// <summary>
        /// The milestone that is saved for an object of the normal world. null if there is none.
        /// </summary>
        public static string Find(uint guid, uint weenieClassId)
        {
            return normalWorld.Value.TryGetValue(guid, out var saved) && saved.WeenieClassId == weenieClassId ? saved.Milestone : null;
        }

        /// <summary>
        /// Tells a portal that comes into a landblock which milestone it asks for. Our own kinds of portals can have one from the start.
        /// </summary>
        public static void Apply(Portal portal, Landblock landblock)
        {
            if (!portal.Guid.IsStatic())
                return;

            var milestone = landblock.Variation == Position.NormalWorld
                ? Find(portal.Guid.Full, portal.WeenieClassId)
                : landblock.Instances?.FirstOrDefault(i => i.Guid == portal.Guid.Full)?.PortalMilestone;

            milestone ??= portal.Weenie.GetProperty(PropertyString.MilestoneRequired);

            if (milestone != null)
                portal.SetMilestoneRequired(milestone);
        }

        /// <summary>
        /// Saves the milestone that a portal of the normal world asks for. null removes it.
        /// </summary>
        public static void Set(Portal portal, string milestone)
        {
            AchievementDatabase.SetPortal(portal.Guid.Full, portal.WeenieClassId, milestone);

            if (milestone != null)
                normalWorld.Value[portal.Guid.Full] = (portal.WeenieClassId, milestone);
            else
                normalWorld.Value.TryRemove(portal.Guid.Full, out _);

            VariationFiles.SavePortals();
        }

        /// <summary>
        /// Forgets the portals that are no longer placed in a landblock of the normal world, as their guids can be used again
        /// </summary>
        public static void RemoveMissing(ushort landblock, List<LandblockInstance> instances)
        {
            var missing = normalWorld.Value.Where(p => (ushort)(p.Key >> 12) == landblock && instances.All(i => i.Guid != p.Key)).ToList();

            foreach (var (guid, saved) in missing)
            {
                AchievementDatabase.SetPortal(guid, saved.WeenieClassId, null);
                normalWorld.Value.TryRemove(guid, out _);
            }

            if (missing.Count > 0)
                VariationFiles.SavePortals();
        }
    }
}
