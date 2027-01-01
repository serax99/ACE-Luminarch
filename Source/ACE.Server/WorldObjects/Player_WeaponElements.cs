using System.Linq;

using ACE.Common;
using ACE.Database;
using ACE.DatLoader;
using ACE.DatLoader.FileTypes;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.Factories;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: tinkering. Tourmaline gives a weapon another element. See Luminarch/TINKERING.md
    partial class Player
    {
        /// <returns>false if it isn't Tourmaline, so that the recipes of the game get their turn</returns>
        public bool TryUseTourmaline(WorldObject source, WorldObject target)
        {
            if (source.WeenieClassId != WeaponElements.Tourmaline)
                return false;

            if (FindForElement(source.Guid, target.Guid) is { } found)
            {
                var (_, weapon, _) = found;
                var nether = PropertyManager.GetBool("element_reroll_nether").Item;
                var choices = WeaponElements.GetChoices(weapon.W_DamageType, nether).Select(DescribeElement).ToList();
                var skill = weapon.WieldRequirements == WieldRequirement.RawSkill ? (Skill?)weapon.WieldSkillType : null;
                var warning = "";

                if (weapon is Caster && weapon.W_DamageType == DamageType.Nether && skill == Skill.VoidMagic)
                    warning = " It will then need War Magic instead of Void Magic.";
                else if (weapon is Caster && nether && skill == Skill.WarMagic)
                    warning = " If it becomes nether, it will need Void Magic instead of War Magic.";

                var damage = string.Join(" and ", WeaponElements.Elements.Where(e => (weapon.W_DamageType & e.Damage) != 0).Select(e => DescribeElement(e.Damage)));
                var (weaponGuid, had) = (weapon.Guid, weapon.W_DamageType);

                Ask($"Use up a full bag of Tourmaline to change the damage of your {weapon.NameWithMaterial} from {damage} to another kind by chance: {string.Join(", ", choices.SkipLast(1))} or {choices[^1]}?{warning}", () => ChangeElement(source.Guid, weaponGuid, had));
            }

            SendUseDoneEvent();

            return true;
        }

        private static string DescribeElement(DamageType element) => element == DamageType.Electric ? "lightning" : element.GetName().ToLower();

        private void ChangeElement(ObjectGuid bagGuid, ObjectGuid weaponGuid, DamageType agreed)
        {
            if (IsTooBusyForStones() || FindForElement(bagGuid, weaponGuid) is not { } found)
                return;

            var (bag, weapon, family) = found;

            if (weapon.W_DamageType != agreed)
            {
                TellAboutStones("Something has changed in the meantime. Try again.");
                return;
            }

            if (!TryConsumeFromInventoryWithNetworking(bag, 1))
                return;

            var choices = WeaponElements.GetChoices(weapon.W_DamageType, PropertyManager.GetBool("element_reroll_nether").Item);
            var before = weapon.NameWithMaterial;

            weapon.SetElement(family, choices[ThreadSafeRandom.Next(0, choices.Count - 1)]);
            weapon.SaveBiotaToDatabase();

            RecipeManager.UpdateObj(this, weapon);

            TellAboutStones($"The Tourmaline turns your {before} into {WithArticle(weapon.NameWithMaterial)}.");
        }

        /// <summary>
        /// Checks the salvage and the weapon, after telling the player what is wrong
        /// </summary>
        private (WorldObject Bag, WorldObject Weapon, WeaponElements.Family Family)? FindForElement(ObjectGuid bagGuid, ObjectGuid weaponGuid)
        {
            var bag = FindObject(bagGuid.Full, SearchLocations.MyInventory);
            var weapon = FindObject(weaponGuid.Full, SearchLocations.MyInventory);
            string problem;

            if (bag?.WeenieClassId != WeaponElements.Tourmaline || weapon is not (MeleeWeapon or MissileLauncher or Caster))
                problem = "Tourmaline goes on a melee weapon, a bow, crossbow or atlatl, or a caster in your pack. Take it out of your hands first.";
            else if (!(bag.Structure >= FullBagOfSalvage))
                problem = "The material is not complete!";
            else if (weapon.W_DamageType == DamageType.Undef)
                problem = $"Your {weapon.NameWithMaterial} has no damage type of its own that could change.";
            else if (weapon.ItemWorkmanship is not > 0 || WeaponElements.FindFamily(weapon.WeenieClassId) is not { } family)
                problem = "Tourmaline works only on weapons from treasure.";
            else if (weapon.ImbuedEffect != ImbuedEffectType.Undef)
                problem = "The target item has been imbued already! Its rending would not fit another kind of damage.";
            else
                return (bag, weapon, family);

            TellAboutStones(problem);

            return null;
        }
    }

    partial class WorldObject
    {
        /// <summary>
        /// Turns a weapon into the version of it that does another kind of damage. Its numbers stay as they are.
        /// If the game has no such version, it gets the look of the first one, and nether is black
        /// </summary>
        public void SetElement(WeaponElements.Family family, DamageType element)
        {
            static Weenie Get(uint id) => DatabaseManager.World.GetCachedWeenie(id);
            static DamageType GetDamage(uint id) => (DamageType)(Get(id)?.GetProperty(PropertyInt.DamageType) ?? 0);

            var version = WeaponElements.FindVersion(family, element, GetDamage);
            var look = Get(version ?? family.Weapons[0]);

            if (look == null)
                return;

            W_DamageType = version != null ? GetDamage(version.Value) : element;
            Name = version != null ? look.GetProperty(PropertyString.Name) : WeaponElements.GetName(family, element);

            SetupTableId = look.GetProperty(PropertyDataId.Setup) ?? SetupTableId;
            IconId = look.GetProperty(PropertyDataId.Icon) ?? IconId;

            // the color comes from the material, and stays if the other version can have it
            if (look.GetProperty(PropertyDataId.ClothingBase) is { } clothing && clothing != ClothingBase)
            {
                ClothingBase = clothing;

                if (PaletteTemplate != null && !DatManager.PortalDat.ReadFromDat<ClothingTable>(clothing).ClothingSubPalEffects.ContainsKey((uint)PaletteTemplate))
                    PaletteTemplate = look.GetProperty(PropertyInt.PaletteTemplate);
            }

            // treasure with spells glows as magical, and not in its element
            if (version == null)
                UiEffects = WeaponElements.Elements.First(e => e.Damage == element).Glow;
            else if (ItemMaxMana > 0)
                UiEffects = ACE.Entity.Enum.UiEffects.Magical;
            else
                UiEffects = (UiEffects?)look.GetProperty(PropertyInt.UiEffects);

            if (this is Caster && WieldRequirements == WieldRequirement.RawSkill)
                WieldSkillType = (int?)WeaponElements.GetCasterSkill((Skill?)WieldSkillType, element);

            if (LongDesc != null)
                LongDesc = LootGenerationFactory.GetLongDesc(this);
        }

        /// <summary>
        /// Treasure that Tourmaline turned into nether, and for which the game has no nether version
        /// </summary>
        private bool LooksNether => this is MeleeWeapon or MissileLauncher && W_DamageType == DamageType.Nether && WeaponElements.FindFamily(WeenieClassId) != null;

        /// <summary>
        /// The model that players are sent
        /// </summary>
        public uint GetShownSetup() => LooksNether ? NetherLook.GetShownSetup(SetupTableId) : SetupTableId;

        /// <summary>
        /// Black for nether. The color of the weapon stays saved, and comes back with another element
        /// </summary>
        private int? GetShownPalette(ClothingTable clothing) =>
            LooksNether && clothing.ClothingSubPalEffects.ContainsKey(NetherLook.BlackTemplate) ? NetherLook.BlackTemplate : PaletteTemplate;

        private void AddNetherLook(ACE.Entity.ObjDesc objDesc)
        {
            if (!LooksNether || !NetherLook.Has(SetupTableId))
                return;

            var own = CSetup.Parts[0];
            var model = objDesc.AnimPartChanges.FirstOrDefault(p => p.Index == 0)?.AnimationId ?? own;
            var textures = DatManager.PortalDat.ReadFromDat<GfxObj>(model).Surfaces.Select(s => DatManager.PortalDat.ReadFromDat<Surface>(s).OrigTextureId);

            NetherLook.Apply(objDesc, SetupTableId, own, textures);
        }
    }
}
