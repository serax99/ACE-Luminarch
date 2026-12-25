using ACE.Entity;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;

namespace ACE.Server.WorldObjects
{
    // Luminarch: variations. See Luminarch/VARIATIONS-PLAN.md
    partial class WorldObject
    {
        /// <summary>
        /// A new Location that doesn't state its variation takes the one this object is in now,
        /// or the normal world when it has no location yet.
        /// </summary>
        protected void StateLocationVariation(Position newLocation)
        {
            if (newLocation.Variation != null)
                return;

            // Not GetPosition(): it calls this while it loads the Location.
            var current = positionCache.TryGetValue(PositionType.Location, out var cached) && cached != null
                ? cached.Variation
                : Biota.GetProperty(PositionType.Location, BiotaDatabaseLock)?.Variation;

            newLocation.StateVariation(current ?? Position.NormalWorld);
        }

        /// <summary>
        /// A teleport by a script or spell usually leads to the normal world. But one that leads to another place in this object's
        /// landblock, such as the next room of a dungeon, stays in its variation. Portals follow the same rule.
        /// </summary>
        public void StayInVariation(Position destination)
        {
            if (destination.Variation == null && Location != null && destination.Landblock == Location.Landblock)
                destination.Variation = Location.Variation;
        }
    }
}
