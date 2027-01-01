using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Entity.Enum;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: tinkering. Tourmaline gives a weapon another element. See Luminarch/TINKERING.md
    /// </summary>
    public static class WeaponElements
    {
        public const uint Tourmaline = 21082;

        /// <summary>
        /// A weapon of treasure in all its versions. The first one of a melee weapon is that without an element
        /// </summary>
        public sealed class Family(string name, params uint[] weapons)
        {
            public string Name => name;
            public IReadOnlyList<uint> Weapons => weapons;
        }

        /// <summary>
        /// Each element with the word for it in the names of weapons, and the glow of its icon
        /// </summary>
        public static readonly IReadOnlyList<(DamageType Damage, string Word, UiEffects Glow)> Elements =
        [
            (DamageType.Slash, "Slashing", UiEffects.Slashing),
            (DamageType.Pierce, "Piercing", UiEffects.Piercing),
            (DamageType.Bludgeon, "Blunt", UiEffects.Bludgeoning),
            (DamageType.Cold, "Frost", UiEffects.Frost),
            (DamageType.Fire, "Flaming", UiEffects.Fire),
            (DamageType.Acid, "Acid", UiEffects.Acid),
            (DamageType.Electric, "Lightning", UiEffects.Lightning),
            (DamageType.Nether, "Nether", UiEffects.Nether)
        ];

        /// <summary>
        /// Made from the loot tables by creature-tools/elements.py, outside this repository
        /// </summary>
        public static readonly IReadOnlyList<Family> Families =
        [
            new("Atlatl", 29258, 29257, 29253, 29252, 29255, 29256, 29254),
            new("Slingshot", 31812, 31818, 31814, 31813, 31816, 31817, 31815),
            new("Bow", 29244, 29243, 29239, 29238, 29241, 29242, 29240),
            new("Compound Bow", 31798, 31804, 31800, 31799, 31802, 31803, 31801),
            new("Sceptre", 29265, 29264, 29260, 29259, 29262, 29263, 29261, 43381),
            new("Baton", 31819, 31825, 31821, 31820, 31823, 31824, 31822, 43382),
            new("Staff", 37223, 37222, 37225, 37224, 37220, 37221, 37219, 43383),
            new("Crossbow", 29251, 29250, 29246, 29245, 29248, 29249, 29247),
            new("Compound Crossbow", 31805, 31811, 31807, 31806, 31809, 31810, 31808),
            new("Hatchet", 30556, 30557, 30558, 30559, 30560),
            new("Shou-ono", 342, 3857, 3858, 3859, 3860),
            new("Tungi", 357, 3901, 3902, 3903, 3904),
            new("Knife", 329, 3830, 3831, 3832, 3833),
            new("Lancet", 31794, 31795, 31796, 31797, 31793),
            new("Poniard", 30596, 30600, 30597, 30598, 30599),
            new("Board with Nail", 31774, 31775, 31776, 31777, 31773),
            new("Dabus", 313, 3774, 3775, 3776, 3777),
            new("Jitte", 321, 3802, 3803, 3804, 3805),
            new("Tofun", 356, 3897, 3898, 3899, 3900),
            new("Budiaq", 308, 3762, 3763, 3764, 3765),
            new("Naginata", 7771, 7797, 7798, 7796, 7795),
            new("Bastone", 30606, 30610, 30607, 30608, 30609),
            new("Jo", 22158, 22154, 22155, 22156, 22157),
            new("Sabra", 30566, 30570, 30567, 30568, 30569),
            new("Scimitar", 339, 3849, 3850, 3851, 3852),
            new("Short Sword", 352, 3885, 3886, 3887, 3888),
            new("Simi", 345, 3869, 3870, 3871, 3872),
            new("Rapier", 6853, 45104, 45105, 45106, 45107),
            new("Yaoji", 361, 3909, 3910, 3911, 3912),
            new("Claw", 31784, 31785, 31786, 31787, 31783),
            new("Hand Wraps", 45118, 45119, 45120, 45121, 45122),
            new("Battle Axe", 301, 3750, 3751, 3752, 3753),
            new("Lugian Hammer", 31764, 31765, 31766, 31767, 31763),
            new("Silifi", 344, 3865, 3866, 3867, 3868),
            new("War Axe", 31769, 31770, 31771, 31772, 31768),
            new("Dirk", 22440, 22441, 22442, 22443, 22444),
            new("Jambiya", 319, 3794, 3795, 3796, 3797),
            new("Stiletto", 30601, 30605, 30602, 30603, 30604),
            new("Flanged Mace", 30586, 30587, 30588, 30589, 30590),
            new("Mace", 331, 3834, 3835, 3836, 3837),
            new("Mazule", 30581, 30585, 30582, 30583, 30584),
            new("Morning Star", 332, 3939, 3940, 3937, 3938),
            new("Partizan", 30591, 30594, 30593, 30592, 30595),
            new("Spine Glaive", 31779, 31780, 31781, 31782, 31778),
            new("Trident", 7772, 7793, 7794, 7792, 7791),
            new("Nabut", 22163, 22159, 22160, 22161, 22162),
            new("Stick", 31788, 31789, 31790, 31791, 31792),
            new("Flamberge", 30576, 30579, 30580, 30577, 30578),
            new("Ken", 327, 3822, 3823, 3824, 3825),
            new("Long Sword", 351, 3881, 3882, 3883, 3884),
            new("Schlager", 45108, 45109, 45110, 45111, 45112),
            new("Tachi", 353, 3889, 3890, 3891, 3892),
            new("Takuba", 354, 3893, 3894, 3895, 3896),
            new("Cestus", 4190, 4192, 4194, 4191, 4193),
            new("Nekode", 4195, 4197, 4199, 4196, 4198),
            new("Dolabra", 30561, 30562, 30563, 30564, 30565),
            new("Hand Axe", 303, 3754, 3755, 3756, 3757),
            new("Ono", 336, 3842, 3843, 3844, 3845),
            new("War Hammer", 359, 3905, 3906, 3907, 3908),
            new("Dagger", 314, 3778, 3779, 3780, 3781),
            new("Khanjar", 328, 3826, 3827, 3828, 3829),
            new("Club", 309, 3766, 3767, 3768, 3769),
            new("Kasrullah", 325, 3814, 3815, 3816, 3817),
            new("Spiked Club", 7768, 7789, 7790, 7788, 7787),
            new("Spear", 348, 3873, 3874, 3875, 3876),
            new("Yari", 362, 3913, 3914, 3915, 3916),
            new("Quarter Staff", 22168, 22164, 22165, 22166, 22167),
            new("Broad Sword", 350, 3877, 3878, 3879, 3880),
            new("Dericost Blade", 31759, 31760, 31761, 31762, 31758),
            new("Epee", 45099, 45100, 45101, 45102, 45103),
            new("Kaskara", 324, 3810, 3811, 3812, 3813),
            new("Shamshir", 340, 3853, 3854, 3855, 3856),
            new("Spada", 30571, 30572, 30573, 30574, 30575),
            new("Katar", 326, 3818, 3819, 3820, 3821),
            new("Knuckles", 30611, 30615, 30612, 30613, 30614),
            new("Greataxe", 41052, 41053, 41054, 41055, 41056),
            new("Great Star Mace", 41057, 41058, 41059, 41060, 41061),
            new("Khanda-handled Mace", 41062, 41063, 41064, 41065, 41066),
            new("Quadrelle", 40623, 40624, 40625, 40626, 40627),
            new("Tetsubo", 40635, 40636, 40637, 40638, 40639),
            new("Assagai", 41036, 41037, 41038, 41039, 41040),
            new("Corsesca", 40818, 40819, 40820, 40821, 40822),
            new("Magari Yari", 41041, 41042, 41043, 41044, 41045),
            new("Pike", 41046, 41047, 41048, 41049, 41050),
            new("Nodachi", 40760, 40761, 40762, 40763, 40764),
            new("Shashqa", 41067, 41068, 41069, 41070, 41071),
            new("Spadone", 40618, 40619, 40620, 40621, 40622)
        ];

        private static readonly Dictionary<uint, Family> byWeapon = Families.SelectMany(f => f.Weapons.Select(w => (w, f))).ToDictionary(x => x.w, x => x.f);

        public static Family FindFamily(uint weenieClassId) => byWeapon.GetValueOrDefault(weenieClassId);

        /// <summary>
        /// What a weapon can turn into: every element but the ones it has
        /// </summary>
        public static List<DamageType> GetChoices(DamageType current, bool nether) =>
            [.. Elements.Select(e => e.Damage).Where(d => (current & d) == 0 && (nether || d != DamageType.Nether))];

        /// <summary>
        /// The version of the weapon that the game has for an element, or null if there is none
        /// </summary>
        /// <param name="getDamage">The damage that a version does</param>
        public static uint? FindVersion(Family family, DamageType element, Func<uint, DamageType> getDamage)
        {
            foreach (var weapon in family.Weapons)
            {
                if ((getDamage(weapon) & element) != 0)
                    return weapon;
            }

            return null;
        }

        /// <summary>
        /// The name of a version that the game doesn't have
        /// </summary>
        public static string GetName(Family family, DamageType element) => $"{Elements.First(e => e.Damage == element).Word} {family.Name}";

        /// <summary>
        /// Casters need the skill for their kind of magic, as those from treasure do
        /// </summary>
        public static Skill? GetCasterSkill(Skill? current, DamageType element) =>
            current is Skill.WarMagic or Skill.VoidMagic ? element == DamageType.Nether ? Skill.VoidMagic : Skill.WarMagic : current;
    }
}
