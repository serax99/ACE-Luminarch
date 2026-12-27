using System.Collections.Generic;
using System.Linq;
using System.Threading;

using Microsoft.Extensions.Logging;

using ACE.Database.Models.World;
using ACE.Entity;
using ACE.Server.Managers;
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
        /// In a variation, the objects placed here, with the temporary guids they have in the world. null in the normal world, and until they are loaded.<para />
        /// The commands that place objects change this list, and then save it.
        /// </summary>
        public List<LandblockInstance> Instances { get; private set; }

        /// <summary>
        /// Does this landblock have its own objects in this variation? If not, it has those of the normal world.
        /// </summary>
        public bool HasOwnInstances { get; set; }

        /// <summary>
        /// Do the random encounters of the normal world spawn here?
        /// </summary>
        public bool SpawnsEncounters { get; private set; } = true;

        public void SetInstances(List<LandblockInstance> instances, bool own, bool encounters)
        {
            // another list, as the landblock is still being filled from that one
            Instances = new List<LandblockInstance>(instances);
            HasOwnInstances = own;
            SpawnsEncounters = encounters;
        }

        /// <summary>
        /// Have the objects that are saved here, such as corpses, been added?
        /// </summary>
        public bool DynamicsLoaded { get; private set; }

        /// <summary>
        /// The landblocks of a private run stay loaded until it closes. Otherwise its monsters would be back when its players return.
        /// </summary>
        private bool KeptForRun => Variation < Position.NormalWorld && VariationRuns.Get(Variation) != null;

        /// <summary>
        /// Then this can unload at once, without having been inactive for a while
        /// </summary>
        private bool RunHasClosed => Variation < Position.NormalWorld && !KeptForRun && !HasPlayers;

        /// <summary>
        /// The corpses of players that have something in them
        /// </summary>
        public List<Corpse> GetPlayerCorpses()
        {
            ProcessPendingWorldObjectAdditionsAndRemovals();

            return worldObjects.Values.OfType<Corpse>().Where(c => !c.IsDestroyed && !c.IsMonster && c.Inventory.Count > 0).ToList();
        }

        /// <summary>
        /// Destroys all that is here, also what is saved in the database. Only for a private run, once its players have left.
        /// </summary>
        public void DestroyContents()
        {
            ProcessPendingWorldObjectAdditionsAndRemovals();

            foreach (var wo in worldObjects.Values.Where(w => w is not Player).ToList())
                wo.Destroy(false, true);

            ProcessPendingWorldObjectAdditionsAndRemovals();
        }

        /// <summary>
        /// Called for each object that comes into this landblock
        /// </summary>
        private void CheckVariation(WorldObject wo)
        {
            KeepInVariation(wo);

            if (wo is Portal portal)
            {
                VariationPortals.Apply(portal, this);
                PortalMilestones.Apply(portal, this);
            }
        }

        /// <summary>
        /// An object that comes into this landblock must be in its variation. If not, some code has lost the variation on the way:
        /// that is logged, and the object is kept here rather than being in two places.
        /// </summary>
        private void KeepInVariation(WorldObject wo)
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
