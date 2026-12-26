using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: suit builder. See Luminarch/SUIT-BUILDER.md
    partial class Player
    {
        /// <summary>
        /// The part of CheckWieldRequirements that depends on skills, attributes and level
        /// </summary>
        public bool MeetsRequirements(Gear gear)
        {
            if (!PropertyManager.GetBool("use_wield_requirements").Item)
                return true;

            foreach (var r in gear.Requires)
                if (CheckWieldRequirement((WieldRequirement)r[0], r[1], r[2]) != WeenieError.None)
                    return false;

            return true;
        }
    }
}
