using ACE.Entity;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    partial class Creature
    {
        /// <summary>
        /// Luminarch: Proving Grounds. Is this in a challenge?
        /// </summary>
        protected bool InTrial => Location != null && VariationRuns.Get(Location.VariationOrNormal)?.IsTrial == true;
    }

    // Luminarch: variations. See Luminarch/VARIATIONS-PLAN.md
    partial class Player
    {
        /// <summary>
        /// When a teleport leads to another variation, this player and everything around it forget each other at once.<para />
        /// Usually that happens 25 seconds after they lose sight of each other. But to the client, all copies of an area are the same place,
        /// so until then the player would see the objects of both.
        /// </summary>
        /// <returns>false if the new position is in the same variation: then nothing was done</returns>
        private bool LeaveVariation(Position newPosition)
        {
            if (Location.InSameVariation(newPosition))
                return false;

            foreach (var known in GetKnownObjects())
            {
                known.PhysicsObj.ObjMaint.RemoveObject(PhysicsObj);

                if (known is Player knownPlayer)
                    knownPlayer.RemoveTrackedObject(this, false);

                ObjMaint.RemoveObject(known.PhysicsObj);
                RemoveTrackedObject(known, false);
            }

            return true;
        }

        /// <summary>
        /// In most private runs a player who dies leaves no corpse, so loses no items, and gets no vitae
        /// </summary>
        private bool DiesWithoutPenalty => Location != null && VariationRuns.Get(Location.VariationOrNormal)?.DeathPenalty == false;

        /// <summary>
        /// Where a player who dies in a challenge goes, or null everywhere else
        /// </summary>
        private Position TrialExit => InTrial ? VariationRuns.Get(Location.VariationOrNormal).Exit : null;

        /// <summary>
        /// After a teleport, ACE waits a second before it sends the objects around the player.
        /// By then the player can have left for another variation.
        /// </summary>
        private bool IsInOtherVariation(WorldObject wo)
        {
            return wo.CurrentLandblock != null && wo.Location != null && Location != null && !Location.InSameVariation(wo.Location);
        }
    }
}
