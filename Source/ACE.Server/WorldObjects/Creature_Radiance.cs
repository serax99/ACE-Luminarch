using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: radiance. See Luminarch/RADIANCE.md
    partial class Creature
    {
        /// <returns>How much Radiance killing this creature gives on average. Nothing raises it</returns>
        private double GetRadianceForKill()
        {
            if (this is Player)
                return 0;

            return GetRadianceForKill(GetProperty(PropertyFloat.RadianceAward), WeenieClassId, Level ?? 0, XpOverride ?? 0, PropertyManager.GetDouble("retail_radiance").Item,
                PropertyManager.GetLong("retail_radiance_min_level").Item, PropertyManager.GetLong("retail_radiance_max_level").Item);
        }

        /// <param name="own">What the creature says itself, which always counts</param>
        /// <param name="retail">What monsters of the original game give, from the lowest to the highest level. A highest level of 0 is no limit</param>
        public static double GetRadianceForKill(double? own, uint classId, int level, int experience, double retail, long minLevel, long maxLevel)
        {
            var amount = own ?? (classId < FirstCustomClassId && level >= minLevel && (level <= maxLevel || maxLevel == 0) && experience >= MinExperienceForLuminance ? retail : 0);

            return amount > 0 ? amount : 0;
        }
    }
}
