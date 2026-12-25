using System.ComponentModel;

namespace ACE.Entity.Enum.Properties
{
    // No properties are sent to the client unless they featured an attribute.
    // SendOnLogin gets sent to players in the PlayerDescription event
    // AssessmentProperty gets sent in successful appraisal
    public enum PropertyInt64 : ushort
    {
        Undef                 = 0,
        [Ephemeral]
        QuestBonus            = 45000, // Luminarch: quest bonus. The points of the player's account
        AugCreature           = 45001, // Luminarch: augmentations. How many the player has, in the order of the enum Augment
        AugItem               = 45002, // Luminarch: augmentations
        AugLife               = 45003, // Luminarch: augmentations
        AugWar                = 45004, // Luminarch: augmentations
        AugVoid               = 45005, // Luminarch: augmentations
        AugMelee              = 45006, // Luminarch: augmentations
        AugMissile            = 45007, // Luminarch: augmentations
        AugSummon             = 45008, // Luminarch: augmentations
        AugMeleeDefense       = 45009, // Luminarch: augmentations
        AugMissileDefense     = 45010, // Luminarch: augmentations
        AugMagicDefense       = 45011, // Luminarch: augmentations
        AugDuration           = 45012, // Luminarch: augmentations
        AugSpecialize         = 45013, // Luminarch: augmentations
        [SendOnLogin]
        TotalExperience       = 1,
        [SendOnLogin]
        AvailableExperience   = 2,
        [AssessmentProperty]
        AugmentationCost      = 3,
        [AssessmentProperty]
        ItemTotalXp           = 4,
        [AssessmentProperty]
        ItemBaseXp            = 5,
        [SendOnLogin]
        AvailableLuminance    = 6,
        [SendOnLogin]
        MaximumLuminance      = 7,
        InteractionReqs       = 8,

        /* Custom Properties */
        AllegianceXPCached    = 9000,
        AllegianceXPGenerated = 9001,
        AllegianceXPReceived  = 9002,
        VerifyXp              = 9003,
    }
}
