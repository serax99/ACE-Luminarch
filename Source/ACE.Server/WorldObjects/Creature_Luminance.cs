using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: luminance of the original game's monsters. See Luminarch/LUMINANCE.md
    partial class Creature
    {
        /// <summary>
        /// Weenie class ids from here on are our own content, which sets its luminance itself. See Luminarch/CUSTOM-CONTENT.md
        /// </summary>
        public const uint FirstCustomClassId = 4_500_000;

        /// <summary>
        /// Leaves out creatures of a high level that are no real fight, such as a sarcophagus with 45 health
        /// </summary>
        public const int MinExperienceForLuminance = 100_000;

        /// <returns>The luminance for killing this creature, before bonuses, or null for none</returns>
        private int? GetLuminanceForKill()
        {
            if (this is Player)
                return LuminanceAward;

            return GetLuminanceForKill(LuminanceAward, WeenieClassId, Level ?? 0, XpOverride ?? 0, PropertyManager.GetLong("retail_luminance_level").Item, PropertyManager.GetLong("retail_luminance_min").Item);
        }

        /// <summary>
        /// Raises the luminance of the original game's strong monsters to the minimum. It never lowers it.
        /// </summary>
        public static int? GetLuminanceForKill(int? own, uint classId, int level, int experience, long minLevel, long minLuminance)
        {
            if (classId >= FirstCustomClassId || level < minLevel || experience < MinExperienceForLuminance || minLuminance <= (own ?? 0))
                return own;

            return (int)long.Min(minLuminance, int.MaxValue);
        }
    }
}
