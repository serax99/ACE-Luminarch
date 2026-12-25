namespace ACE.Entity
{
    // Luminarch: variations. See Luminarch/VARIATIONS-PLAN.md
    public partial class Position
    {
        /// <summary>
        /// The variation that is the normal world
        /// </summary>
        public const int NormalWorld = 0;

        /// <summary>
        /// Which copy of the area this position is in. The client knows nothing of it.<para />
        /// null: not stated. 0: the normal world. 1 and up: a permanent variation. Below 0: a private run.<para />
        /// The Location of a WorldObject always states it.
        /// </summary>
        public int? Variation { get; set; }

        /// <summary>
        /// The variation to look things up in: the normal world when this position doesn't state one
        /// </summary>
        public int VariationOrNormal => Variation ?? NormalWorld;

        /// <summary>
        /// Gives a position that doesn't state its variation the one passed in. A stated variation is kept.
        /// </summary>
        public void StateVariation(int variation)
        {
            Variation ??= variation;
        }

        /// <summary>
        /// False only when both positions state a variation and they differ
        /// </summary>
        public bool InSameVariation(Position p)
        {
            return Variation == null || p.Variation == null || Variation == p.Variation;
        }
    }
}
