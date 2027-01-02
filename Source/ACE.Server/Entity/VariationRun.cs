using System;

using ACE.Entity;

namespace ACE.Server.Entity
{
    /// <summary>
    /// Luminarch: variations. A private run: a temporary copy of an area for one player or group. See VariationRuns.
    /// </summary>
    public class VariationRun
    {
        public int Id { get; }

        public int Variation => -Id;

        /// <summary>
        /// The permanent variation whose objects this run has, or 0 for those of the normal world
        /// </summary>
        public int Source { get; }

        public Position Entrance { get; }

        /// <summary>
        /// Where players and their corpses go when the run closes
        /// </summary>
        public Position Exit { get; }

        /// <summary>
        /// Do players who die here leave a corpse and get vitae, as everywhere else?
        /// </summary>
        public bool DeathPenalty { get; }

        /// <summary>
        /// Is this a challenge? Then players who die here return to the exit and keep their good enchantments, and monsters give no experience or loot.
        /// </summary>
        public bool IsTrial { get; set; }

        /// <summary>
        /// Is this a dungeon of the week? null if not. Then players die as everywhere else
        /// </summary>
        public WeeklyRun Weekly { get; set; }

        /// <summary>
        /// Do monsters give no experience, loot and progress here?
        /// </summary>
        public bool GivesNothing => IsTrial || Weekly != null;

        /// <summary>
        /// When the run was made, or a player was last seen in it
        /// </summary>
        public DateTime LastUsed { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When the run began to close, or null while it is open. From then on nobody can enter.
        /// </summary>
        public DateTime? ClosingSince { get; set; }

        public VariationRun(int id, int source, Position entrance, Position exit, bool deathPenalty)
        {
            Id = id;
            Source = source;
            Entrance = new Position(entrance) { Variation = Variation };
            Exit = new Position(exit);
            DeathPenalty = deathPenalty;
        }
    }
}
