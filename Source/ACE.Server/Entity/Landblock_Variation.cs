using System.Threading;

using Microsoft.Extensions.Logging;

using ACE.Server.WorldObjects;

namespace ACE.Server.Entity
{
    // Luminarch: variations. See Luminarch/VARIATIONS-PLAN.md
    public partial class Landblock
    {
        /// <summary>
        /// How often an object had lost its variation since the server started. Anything but 0 is a bug: the log says which object.
        /// </summary>
        public static int VariationErrors => variationErrors;

        private static int variationErrors;

        /// <summary>
        /// An object that comes into this landblock must be in its variation. If not, some code has lost the variation on the way:
        /// that is logged, and the object is kept here rather than being in two places.
        /// </summary>
        private void CheckVariation(WorldObject wo)
        {
            if (wo.Location == null || wo.Location.VariationOrNormal == Variation)
                return;

            Interlocked.Increment(ref variationErrors);

            log.LogError("[VARIATION] 0x{Guid}:{Name} [{WeenieClassId} - {WeenieType}] at {Location} is in variation {Variation}, but was added to landblock 0x{Landblock:X4} of variation {LandblockVariation}",
                wo.Guid, wo.Name, wo.WeenieClassId, wo.WeenieType, wo.Location.ToLOCString(), wo.Location.Variation, Id.Landblock, Variation);

            wo.Location.Variation = Variation;
        }
    }
}
