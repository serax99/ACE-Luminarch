using ACE.Entity;

namespace ACE.Server.WorldObjects
{
    // Luminarch: variations. See Luminarch/VARIATIONS-PLAN.md
    partial class Corpse
    {
        /// <summary>
        /// Gives a corpse that was taken out of a private run its new place. It must be saved and put in the landblock there after this.
        /// </summary>
        public void MoveToExit(Position exit)
        {
            // whoever had it open is no longer near
            IsOpen = false;
            Viewer = 0;

            // the old one belongs to the run, and is gone from its cells. The landblock at the exit makes a new one.
            PhysicsObj = null;
            Location = new Position(exit);

            SaveBiotaToDatabase(false);
        }
    }
}
