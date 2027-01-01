using System.Collections.Generic;
using System.Linq;

using ACE.Entity;
using ACE.Entity.Models;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: tinkering. The black look of nether weapons that the game doesn't have. See Luminarch/TINKERING.md
    /// </summary>
    public static class NetherLook
    {
        /// <summary>
        /// The game's own template for black. It leaves most blades silver, but has the black icon
        /// </summary>
        public const int BlackTemplate = 39;

        /// <summary>
        /// For the models of weapons: dark palettes that keep the shading of their metal and wood.
        /// Each part is palette@first+count, in steps of 8 colors. Made by creature-tools/nether-look, outside this repository
        /// </summary>
        private static readonly (string Palettes, uint[] Setups)[] looks =
        [
            // Atlatl
            ("67116746@0+2,67116828@2+119,67116746@121+1,67116828@122+1,67116746@123+1,67116828@124+12,67116746@136+2,67116828@138+2,67116746@140+2,67116828@142+1,67116746@143+2,67116828@145+3,67116746@148+3,67116828@151+2,67116746@153+2,67116828@155+2,67116746@157+5,67116828@162+1,67116746@163+1,67116828@164+1,67116746@165+3,67116828@168+1,67116746@169+7,67116828@176+2,67116746@178+6,67116828@184+1,67116746@185+3,67116828@188+1,67116746@189+67", [33559241]),
            // Slingshot
            ("67111840@0+256", [33559694]),
            // Bow, Crossbow
            ("67115376@0+256", [33559028, 33559234]),
            // Compound Bow, Compound Crossbow
            ("67114415@0+256", [33559688, 33559691]),
            // Hatchet, Sabra, Flamberge, Dolabra, Spada, Greataxe, Great Star Mace, Khanda-handled Mace, Assagai, Magari Yari, Pike, Shashqa, Spadone
            ("67115481@0+256", [33559448, 33559321, 33559305, 33559318, 33559317, 33560802, 33560829, 33560882, 33560868, 33560795, 33560875, 33560824, 33559307]),
            // Shou-ono, Jambiya, War Hammer
            ("67115153@0+214,67116820@214+42", [33554727, 33554887, 33554766]),
            // Tungi, Silifi, Yari
            ("67114421@0+214,67116440@214+42", [33554938, 33554753, 33554824]),
            // Knife, Budiaq, Khanjar
            ("67114421@0+198,67110016@198+58", [33554745, 33554756, 33554744]),
            // Lancet, Dericost Blade
            ("67116841@0+256", [33559628, 33559637]),
            // Poniard, Stiletto
            ("67114190@0+256", [33559483, 33559488]),
            // Board with Nail
            ("67114413@0+256", [33559627]),
            // Dabus, Tofun
            ("67114508@0+214,67116820@214+42", [33554747, 33554746]),
            // Jitte
            ("67112889@0+256", [33554740]),
            // Naginata
            ("67116027@0+198,67110016@198+16,67116820@214+16,67113159@230+26", [33556640]),
            // Bastone
            ("67112986@0+256", [33559493]),
            // Jo, Nabut, Quarter Staff
            ("67115252@0+256", [33558065, 33558064, 33558063]),
            // Scimitar
            ("67115153@0+214,67116820@214+16,67113159@230+1,67116820@231+2,67113159@233+1,67116820@234+1,67113159@235+1,67116820@236+1,67113159@237+1,67116820@238+1,67113159@239+1,67116820@240+1,67113159@241+15", [33554750]),
            // Short Sword, Ken, Long Sword, Takuba, Dagger, Broad Sword
            ("67114421@0+214,67116820@214+17,67113172@231+2,67116820@233+1,67113172@234+1,67116820@235+1,67113172@236+20", [33554760, 33554759, 33554533, 33554763, 33554735, 33554758]),
            // Simi
            ("67115252@0+175,67114421@175+14,67115252@189+1,67114421@190+8,67110016@198+16,67115252@214+42", [33554751]),
            // Rapier
            ("67114421@0+214,67116820@214+16,67113189@230+15,67116820@245+11", [33556588]),
            // Yaoji, Tachi
            ("67116027@0+214,67116820@214+16,67113159@230+1,67116820@231+2,67113159@233+1,67116820@234+1,67113159@235+1,67116820@236+1,67113159@237+1,67116820@238+1,67113159@239+1,67116820@240+1,67113159@241+1,67116027@242+1,67113159@243+13", [33554765, 33554742]),
            // Claw, Lugian Hammer
            ("67114799@0+256", [33559624, 33559631]),
            // Hand Wraps, Knuckles
            ("67112996@0+256", [33561411, 33559498]),
            // Battle Axe, War Axe
            ("67115153@0+214,67116440@214+42", [33554725, 33554726]),
            // Dirk, Schlager
            ("67114452@0+184,67114771@184+3,67114452@187+11,67114771@198+16,67113189@214+20,67113159@234+2,67113189@236+1,67113159@237+1,67113189@238+1,67113159@239+1,67113189@240+1,67113172@241+2,67113189@243+2,67113172@245+11", [33558089, 33561441]),
            // Flanged Mace, Mazule, Partizan, Corsesca
            ("67112888@0+256", [33559474, 33559469, 33559320, 33560788]),
            // Morning Star
            ("67114421@0+214,67116820@214+42", [33554748]),
            // Spine Glaive
            ("67115714@0+256", [33559626]),
            // Trident
            ("67114421@0+198,67110016@198+32,67113159@230+26", [33556641]),
            // Stick, Tetsubo
            ("67112862@0+256", [33559625, 33560728]),
            // Cestus
            ("67110556@0+214,67116820@214+18,67113172@232+1,67116820@233+1,67113172@234+1,67116820@235+2,67113172@237+19", [33555997]),
            // Nekode
            ("67110556@0+214,67116820@214+17,67113172@231+2,67116820@233+1,67113172@234+1,67116820@235+2,67113172@237+19", [33555996]),
            // Club
            ("67110016@0+256", [33554731]),
            // Kasrullah
            ("67110016@0+214,67116440@214+42", [33554741]),
            // Spiked Club, Quadrelle
            ("67116820@0+256", [33556627, 33559359]),
            // Epee
            ("67114421@0+214,67112862@214+16,67113189@230+5,67112862@235+1,67113189@236+9,67112862@245+11", [33561436]),
            // Katar
            ("67114421@0+189,67110556@189+8,67114421@197+33,67113159@230+26", [33554743]),
            // Nodachi
            ("67116027@0+214,67116820@214+16,67113159@230+1,67116820@231+1,67113159@232+4,67116820@236+1,67113159@237+1,67116027@238+1,67113159@239+1,67116820@240+1,67113159@241+1,67116027@242+1,67113159@243+13", [33560763])
        ];

        private static readonly Dictionary<uint, PropertiesPalette[]> palettes = looks
            .SelectMany(l => l.Setups.Select(s => (Setup: s, Palettes: l.Palettes.Split(',').Select(Parse).ToArray())))
            .ToDictionary(x => x.Setup, x => x.Palettes);

        /// <summary>
        /// Bows, crossbows and atlatls glow in their element. These models don't glow and are held in the same way,
        /// so the weapon is shown in the place of them
        /// </summary>
        private static readonly Dictionary<uint, uint> withoutGlow = new()
        {
            [33559241] = 33557433, // Atlatl
            [33559694] = 33559574, // Slingshot
            [33559028] = 33557225, // Bow
            [33559688] = 33559573, // Compound Bow
            [33559234] = 33558377, // Crossbow
            [33559691] = 33559629  // Compound Crossbow
        };

        /// <summary>
        /// Textures that have their own colors instead of those of a palette, and dark ones for them
        /// </summary>
        private static readonly Dictionary<uint, uint> darkTextures = new()
        {
            [83895599] = 83890974, // orange tips of bows, crossbows and atlatls
            [83897966] = 83890974, // Great Star Mace
            [83896154] = 83896132, // Greataxe
            [83896155] = 83896132, // Great Star Mace, Assagai, Magari Yari, Pike
            [83897303] = 83896132  // Khanda-handled Mace, Tetsubo
        };

        private static PropertiesPalette Parse(string part)
        {
            var numbers = part.Split('@', '+').Select(uint.Parse).ToArray();

            return new PropertiesPalette { SubPaletteId = numbers[0], Offset = (ushort)numbers[1], Length = (ushort)numbers[2] };
        }

        public static bool Has(uint setup) => palettes.ContainsKey(setup);

        public static uint GetShownSetup(uint setup) => withoutGlow.GetValueOrDefault(setup, setup);

        /// <param name="model">The only part of the weapon's own model</param>
        /// <param name="textures">The textures that this part has</param>
        public static void Apply(ObjDesc objDesc, uint setup, uint model, IEnumerable<uint> textures)
        {
            if (!palettes.TryGetValue(setup, out var black))
                return;

            objDesc.SubPalettes.Clear();
            objDesc.SubPalettes.AddRange(black.Select(p => new PropertiesPalette { SubPaletteId = p.SubPaletteId, Offset = p.Offset, Length = p.Length }));

            foreach (var texture in textures.Distinct().Where(darkTextures.ContainsKey))
            {
                objDesc.TextureChanges.RemoveAll(t => t.OldTexture == texture);
                objDesc.TextureChanges.Add(new PropertiesTextureMap { PartIndex = 0, OldTexture = texture, NewTexture = darkTextures[texture] });
            }

            if (GetShownSetup(setup) != setup && objDesc.AnimPartChanges.All(p => p.Index != 0))
                objDesc.AnimPartChanges.Add(new PropertiesAnimPart { Index = 0, AnimationId = model });
        }
    }
}
