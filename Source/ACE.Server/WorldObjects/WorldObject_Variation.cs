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
    }
}
