using System.Collections.Concurrent;
using System.Threading;

using ACE.Entity;
using ACE.Server.Entity;

namespace ACE.Server.Managers
{
    // Luminarch: variations. See Luminarch/VARIATIONS-PLAN.md
    /// <summary>
    /// The landblocks of every variation. The normal world has an array, as upstream does, so finding one there costs no more than before.<para />
    /// An entry can be read without a lock.
    /// </summary>
    internal sealed class LandblockTable
    {
        private readonly Landblock[,] normalWorld = new Landblock[255, 255];

        private readonly ConcurrentDictionary<(int Variation, ushort Landblock), Landblock> variations = new ConcurrentDictionary<(int, ushort), Landblock>();

        /// <summary>
        /// Null when the landblock isn't loaded. Setting null removes it.
        /// </summary>
        public Landblock this[LandblockId id, int variation]
        {
            get
            {
                if (variation == Position.NormalWorld)
                    return Volatile.Read(ref normalWorld[id.LandblockX, id.LandblockY]);

                return variations.TryGetValue((variation, id.Landblock), out var landblock) ? landblock : null;
            }
            set
            {
                if (variation == Position.NormalWorld)
                    Volatile.Write(ref normalWorld[id.LandblockX, id.LandblockY], value);
                else if (value == null)
                    variations.TryRemove((variation, id.Landblock), out _);
                else
                    variations[(variation, id.Landblock)] = value;
            }
        }
    }
}
