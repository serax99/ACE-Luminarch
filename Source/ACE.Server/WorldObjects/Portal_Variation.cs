using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: variations. See Luminarch/VARIATIONS-PLAN.md
    partial class Portal
    {
        /// <summary>
        /// The variation this portal was made to lead to. null if none was chosen.
        /// </summary>
        public int? DestinationVariation { get; private set; }

        /// <summary>
        /// What every portal of this kind is like. Weenie is null for an object that was saved and comes back with its landblock
        /// </summary>
        public Weenie Kind => Weenie ?? DatabaseManager.World.GetCachedWeenie(WeenieClassId);

        /// <summary>
        /// Recalls and ties only save which kind of portal it was, and would lead to the normal world.
        /// So a portal with a chosen variation can't be recalled or tied to.
        /// </summary>
        public void SetDestinationVariation(int? variation)
        {
            DestinationVariation = variation;
            UpdateRestrictions();
        }

        private void UpdateRestrictions()
        {
            var restrictions = Kind?.GetProperty(PropertyInt.PortalBitmask) ?? (int)PortalBitmask.Unrestricted;

            // 0 closes a portal to everybody, so it must stay 0
            if ((DestinationVariation != null || MilestoneRequired != null) && restrictions != 0)
                restrictions |= (int)PortalBitmask.NoRecall;

            SetProperty(PropertyInt.PortalBitmask, restrictions);
        }

        /// <summary>
        /// Without a choice, a portal within one landblock stays in its variation, such as one between two floors of a dungeon.
        /// All others lead to the normal world, as every teleport does.
        /// </summary>
        private void StateVariation(Position destination)
        {
            var run = VariationRuns.Get(Location?.VariationOrNormal ?? Position.NormalWorld);

            // a run of variation 1 is a copy of it, so its portals to variation 1 lead to another place in the run
            if (run != null && run.Source != Position.NormalWorld && DestinationVariation == run.Source)
                destination.Variation = run.Variation;
            else if (DestinationVariation != null)
                destination.Variation = DestinationVariation;
            else if (destination.Variation == null && Location != null && destination.Landblock == Location.Landblock)
                destination.Variation = Location.Variation;
        }
    }
}
