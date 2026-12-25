using System;
using System.Threading;

using ACE.Entity;
using ACE.Server.Physics.Managers;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: variations. Temporary guids for the objects placed in a variation.<para />
    /// They are in the range of placed objects, so such an object can't be picked up, doesn't rot, and isn't saved, as in the normal world.
    /// Placed objects have their landblock in their guid, and there are no landblocks with an X of FF, so nothing else uses these.
    /// </summary>
    public static class VariationGuids
    {
        public const uint Min = 0x7FF00000;
        public const uint Max = 0x7FFFFFFF;

        private const uint Count = Max - Min + 1;

        private static uint last;

        public static bool IsTemporary(ObjectGuid guid)
        {
            return guid.Full >= Min && guid.Full <= Max;
        }

        /// <summary>
        /// The next guid that no object in the world has. A guid returns only after all the others have had their turn.
        /// </summary>
        public static ObjectGuid Next()
        {
            for (var i = 0u; i < Count; i++)
            {
                var guid = Min + Interlocked.Increment(ref last) % Count;

                if (ServerObjectManager.GetObjectA(guid) == null)
                    return new ObjectGuid(guid);
            }

            throw new InvalidOperationException("All the guids for objects in variations are in use.");
        }
    }
}
