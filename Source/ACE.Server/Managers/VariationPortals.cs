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
    /// Luminarch: variations. Which portals lead to a variation.<para />
    /// For a portal of the normal world that is saved by its guid. One in a variation has it in its landblock's own list of objects.
    /// </summary>
    public static class VariationPortals
    {
        private static readonly Lazy<ConcurrentDictionary<uint, (uint WeenieClassId, int Variation)>> normalWorld = new(() =>
            new(VariationDatabase.GetPortals().Select(p => KeyValuePair.Create(p.Guid, (p.WeenieClassId, p.Variation)))));

        /// <summary>
        /// Tells a portal that comes into a landblock where it leads. Our own kinds of portals can have a variation from the start.
        /// </summary>
        public static void Apply(Portal portal, Landblock landblock)
        {
            int? variation = null;

            if (landblock.Variation != Position.NormalWorld)
                variation = landblock.Instances?.FirstOrDefault(i => i.Guid == portal.Guid.Full)?.PortalVariation;
            else if (normalWorld.Value.TryGetValue(portal.Guid.Full, out var saved) && saved.WeenieClassId == portal.WeenieClassId)
                variation = saved.Variation;

            variation ??= portal.Weenie.GetProperty(PropertyInt.PortalVariation);

            if (variation != null)
                portal.SetDestinationVariation(variation);
        }

        /// <summary>
        /// Saves where a portal of the normal world leads. null makes it an ordinary portal again.
        /// </summary>
        public static void Set(Portal portal, int? variation)
        {
            VariationDatabase.SetPortal(portal.Guid.Full, portal.WeenieClassId, variation);

            if (variation != null)
                normalWorld.Value[portal.Guid.Full] = (portal.WeenieClassId, variation.Value);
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
                VariationDatabase.SetPortal(guid, saved.WeenieClassId, null);
                normalWorld.Value.TryRemove(guid, out _);
            }

            if (missing.Count > 0)
                VariationFiles.SavePortals();
        }
    }
}
