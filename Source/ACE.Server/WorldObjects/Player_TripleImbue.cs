using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Common;
using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Factories;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: tinkering. See Luminarch/TINKERING.md
    partial class Player
    {
        private const int FullBagOfSalvage = 100;

        private const float ImbueDifficulty = 20;   // as RecipeManager.GetMaterialMod has it for all salvage of these imbues

        /// <summary>
        /// Combines a crucible with salvage, or uses a triple imbue bag on a weapon
        /// </summary>
        /// <returns>false if it is neither, so that the recipes of the game get their turn</returns>
        public bool TryUseTripleImbue(WorldObject source, WorldObject target)
        {
            if (Tinkering.FromBag(source.WeenieClassId) != null)
                AskToImbue(source.Guid, target.Guid);
            else if (source.WeenieClassId == Tinkering.Crucible)
                AskToFillCrucible(target);
            else
                return false;

            SendUseDoneEvent();

            return true;
        }

        private void AskToFillCrucible(WorldObject salvage)
        {
            if (Tinkering.FindKind(Tinkering.GetSalvage(salvage.WeenieClassId)) is not { } kind)
            {
                TellAboutStones("Use the crucible on the salvage for the kind of rending you want: Sunstone, Emerald, White Sapphire, Aquamarine, Jet, Red Garnet, Black Garnet, Imperial Topaz or Onyx. It also takes a bag of Black Opal and one of Fire Opal.");
                return;
            }

            if (FindForCrucible(kind, salvage.Guid) is not { } parts)
                return;

            var names = string.Join(", ", parts.Select(p => $"{(Tinkering.IsFoolproof(p.WeenieClassId) ? "FOOLPROOF " : "")}{RecipeManager.GetMaterialName(Tinkering.GetSalvage(p.WeenieClassId).Value)} (workmanship {p.Workmanship ?? 0:0.00})"));
            var bonus = DescribeFoolproof(CountFoolproof(parts));

            Ask($"Use up {WithArticle(GetWeenieName(Tinkering.Crucible))}, {names} to make {WithArticle(GetWeenieName(Tinkering.GetBag(kind)))}?{(bonus == null ? "" : "\n" + bonus)}", () => FillCrucible(kind, salvage.Guid, [.. parts.Select(p => p.Guid)]));
        }

        private void FillCrucible(int kind, ObjectGuid salvage, List<ObjectGuid> agreed)
        {
            if (IsTooBusyForStones() || FindForCrucible(kind, salvage) is not { } parts)
                return;

            if (!parts.Select(p => p.Guid).SequenceEqual(agreed))
            {
                TellAboutStones("Something has changed in the meantime. Try again.");
                return;
            }

            if (WorldObjectFactory.CreateNewWorldObject(Tinkering.GetBag(kind)) is not { } bag)
                return;

            // the average, kept in the way that bags of salvage do
            bag.SetProperty(ACE.Entity.Enum.Properties.PropertyInt.NumItemsInMaterial, parts.Count * 10);
            bag.ItemWorkmanship = (int)Math.Round(parts.Sum(p => p.Workmanship ?? 1) * 10);

            if (CountFoolproof(parts) is > 0 and var foolproof)
                bag.SetProperty(ACE.Entity.Enum.Properties.PropertyInt.FoolproofParts, foolproof);

            // room for the bag first, as the parts can't be given back
            if (!TryCreateInInventoryWithNetworking(bag))
            {
                bag.Destroy();
                TellAboutStones("You need a free slot in your pack for the bag.");
                return;
            }

            TryConsumeFromInventoryWithNetworking(Tinkering.Crucible, 1);

            foreach (var part in parts)
                TryConsumeFromInventoryWithNetworking(part, 1);

            TellAboutStones($"You make {WithArticle(bag.Name)}. Use it on a weapon in your pack.");
        }

        /// <summary>
        /// The salvage that the player chose, and the best full bag of both opals, after telling the player what is missing.
        /// Foolproof opals come first, and the question names them
        /// </summary>
        private List<WorldObject> FindForCrucible(int kind, ObjectGuid chosen)
        {
            if (GetNumInventoryItemsOfWCID(Tinkering.Crucible) < 1)
            {
                TellAboutStones($"You need a {GetWeenieName(Tinkering.Crucible)} in your pack.");
                return null;
            }

            var full = GetAllPossessions().Where(i => i.CurrentWieldedLocation == null && Tinkering.GetSalvage(i.WeenieClassId) != null && i.Structure >= FullBagOfSalvage).ToList();
            var found = new List<WorldObject>();

            foreach (var material in new[] { ACE.Entity.Enum.MaterialType.BlackOpal, ACE.Entity.Enum.MaterialType.FireOpal, Tinkering.Kinds[kind].Salvage })
            {
                if (full.Where(i => Tinkering.GetSalvage(i.WeenieClassId) == material && (material != Tinkering.Kinds[kind].Salvage || i.Guid == chosen)).OrderByDescending(i => Tinkering.IsFoolproof(i.WeenieClassId)).ThenByDescending(i => i.Workmanship ?? 0).ThenBy(i => i.Guid.Full).FirstOrDefault() is not { } bag)
                {
                    TellAboutStones($"You need a full bag of {RecipeManager.GetMaterialName(material)} in your pack.");
                    return null;
                }

                found.Add(bag);
            }

            return found;
        }

        private static int CountFoolproof(List<WorldObject> parts) => parts.Count(p => Tinkering.IsFoolproof(p.WeenieClassId));

        private static string DescribeFoolproof(int parts) => parts switch
        {
            <= 0 => null,
            >= Tinkering.Parts => "All three salvages are foolproof, so the bag can't fail.",
            _ => $"{parts} of the {Tinkering.Parts} salvages {(parts == 1 ? "is" : "are")} foolproof, which takes away {parts} {(parts == 1 ? "third" : "thirds")} of the risk."
        };

        private void AskToImbue(ObjectGuid bagGuid, ObjectGuid weaponGuid)
        {
            if (FindForImbue(bagGuid, weaponGuid) is not { } found)
                return;

            var (bag, weapon, effects, chance) = found;
            var augmented = AugmentationBonusImbueChance > 0 && GetFoolproofParts(bag) == 0 ? $" {AugmentationBonusImbueChance * 5} percent is due to your augmentation." : "";
            var nether = weapon.W_DamageType == DamageType.Nether && !effects.HasFlag(ImbuedEffectType.NetherRending) ? " Only the Nether Triple Imbue Bag has Nether Rending, so this weapon gets only the two critical hit effects." : "";

            var foolproof = DescribeFoolproof(GetFoolproofParts(bag));

            if (foolproof != null)
                foolproof = " " + foolproof;

            // rounded down, so that only a certain success shows 100
            Ask($"You have a {Math.Floor(chance * 100 + 0.0001)} percent chance to imbue your {weapon.NameWithMaterial}.{augmented}{foolproof}{nether}{(chance < 1 ? "\nIf you fail, the weapon is destroyed." : "")}", () => Imbue(bagGuid, weaponGuid, effects, chance));
        }

        private void Imbue(ObjectGuid bagGuid, ObjectGuid weaponGuid, ImbuedEffectType agreedEffects, double agreedChance)
        {
            if (IsTooBusyForStones() || FindForImbue(bagGuid, weaponGuid) is not { } found)
                return;

            var (bag, weapon, effects, chance) = found;

            // a player whose spells ran out should know before losing a weapon
            if (effects != agreedEffects || chance < agreedChance - 0.005)
            {
                TellAboutStones("Something has changed in the meantime. Try again.");
                return;
            }

            if (!TryConsumeFromInventoryWithNetworking(bag, 1))
                return;

            var success = chance >= 1 || ThreadSafeRandom.Next(0.0f, 1.0f) < chance;

            ImbueAttempts++;

            if (success)
            {
                ImbueSuccesses++;

                weapon.ImbuedEffect = effects;
                weapon.TripleImbued = true;
                weapon.NumTimesTinkered++;
                weapon.IconUnderlayId = RecipeManager.IconUnderlay[weapon.W_DamageType == DamageType.Nether && !effects.HasFlag(ImbuedEffectType.NetherRending) ? ImbuedEffectType.CriticalStrike : Tinkering.Kinds[Tinkering.FromBag(bag.WeenieClassId).Value].Effect];
                RecipeManager.HandleTinkerLog(bag, weapon);
                weapon.SaveBiotaToDatabase();

                RecipeManager.UpdateObj(this, weapon);
            }

            RecipeManager.BroadcastTinkering(this, bag, weapon, chance, success);

            if (!success)
                TryConsumeFromInventoryWithNetworking(weapon, 1);
        }

        /// <summary>
        /// Checks everything that the recipes of the game check for a normal imbue, after telling the player what is wrong
        /// </summary>
        private (WorldObject Bag, WorldObject Weapon, ImbuedEffectType Effects, double Chance)? FindForImbue(ObjectGuid bagGuid, ObjectGuid weaponGuid)
        {
            var bag = FindObject(bagGuid.Full, SearchLocations.MyInventory);
            var weapon = FindObject(weaponGuid.Full, SearchLocations.MyInventory);
            string problem;

            if (bag == null || Tinkering.FromBag(bag.WeenieClassId) is not { } kind || weapon is not (MeleeWeapon or MissileLauncher or Caster))
                problem = "This bag goes on a melee weapon, a bow, crossbow or atlatl, or a caster in your pack. Take it out of your hands first.";
            else if (weapon.ItemWorkmanship is not > 0)
                problem = "The target item cannot be tinkered!";
            else if (weapon.NumTimesTinkered >= PropertyManager.GetLong("max_tinkers").Item)
                problem = "The target item has been tinkered too many times already!";
            else if (weapon.ImbuedEffect != ImbuedEffectType.Undef)
                problem = "The target item has been imbued already!";
            else if (Tinkering.GetEffects(kind, weapon is Caster, weapon.W_DamageType) is not { } effects)
                problem = $"The rending of the {bag.Name} would do nothing on your {weapon.NameWithMaterial}.";
            else if (GetImbueSkill() is not { } skill)
                problem = "You are not trained in Weapon Tinkering or Magic Item Tinkering.";
            else
                return (bag, weapon, effects, Tinkering.AddFoolproof(GetImbueChance(skill, bag.Workmanship ?? 0, weapon.Workmanship ?? 0, weapon.NumTimesTinkered, AugmentationBonusImbueChance), GetFoolproofParts(bag)));

            TellAboutStones(problem);

            return null;
        }

        /// <summary>
        /// The better one, as the three imbues need both of them when they are done one at a time
        /// </summary>
        private int? GetImbueSkill()
        {
            var trained = new[] { Skill.WeaponTinkering, Skill.MagicItemTinkering }.Select(s => GetCreatureSkill(s)).Where(s => s.AdvancementClass >= SkillAdvancementClass.Trained).ToList();

            return trained.Count > 0 ? (int)trained.Max(s => s.Current) + LumAugSkilledCraft : null;
        }

        /// <summary>
        /// The same as RecipeManager.GetTinkerChance has it for one imbue
        /// </summary>
        public static double GetImbueChance(int skill, float bagWorkmanship, float weaponWorkmanship, int tinkered, int augmentations)
        {
            var workmanshipMod = bagWorkmanship >= weaponWorkmanship ? 2.0f : 1.0f;
            var difficulty = (int)Math.Floor((ImbueDifficulty * 5.0f + weaponWorkmanship * ImbueDifficulty * 2.0f - bagWorkmanship * workmanshipMod * ImbueDifficulty / 5.0f) * Tinkering.GetDifficultyMod(tinkered));

            return SkillCheck.GetSkillChance(skill, difficulty) / 3.0 + Math.Max(0, augmentations) * 0.05;
        }

        private static int GetFoolproofParts(WorldObject bag) => bag.GetProperty(ACE.Entity.Enum.Properties.PropertyInt.FoolproofParts) ?? 0;

        /// <summary>
        /// For the text of a weapon, as the game itself only shows the names of the effects, and for that of a bag
        /// </summary>
        public static string DescribeTripleImbue(WorldObject weapon)
        {
            if (Tinkering.FromBag(weapon.WeenieClassId) != null)
                return DescribeFoolproof(GetFoolproofParts(weapon));

            if (!weapon.TripleImbued)
                return null;

            return $"Triple imbue: Critical Strike and Crippling Blow are each {GetTripleImbueShare(weapon) * 100:0} percent as strong as alone.";
        }

        /// <summary>
        /// Called when this player gets essences from a boss
        /// </summary>
        private static bool RollForCrucible(int tier) => tier >= Tinkering.LowestCrucibleTier && ThreadSafeRandom.Next(0.0f, 1.0f) < PropertyManager.GetDouble("crucible_chance").Item;
    }

    partial class WorldObject
    {
        // Luminarch: tinkering
        public bool TripleImbued
        {
            get => GetProperty(ACE.Entity.Enum.Properties.PropertyBool.TripleImbued) ?? false;
            set { if (!value) RemoveProperty(ACE.Entity.Enum.Properties.PropertyBool.TripleImbued); else SetProperty(ACE.Entity.Enum.Properties.PropertyBool.TripleImbued, value); }
        }

        /// <summary>
        /// How much a critical hit imbue does on this weapon. Critical hits of spells gain less, so casters keep more
        /// </summary>
        protected static double GetTripleImbueShare(WorldObject weapon) =>
            PropertyManager.GetDouble(weapon is Caster ? "triple_imbue_magic_share" : "triple_imbue_weapon_share").Item;

        private static float SoftenImbue(WorldObject weapon, float without, float with) =>
            weapon.TripleImbued ? Tinkering.Soften(without, with, GetTripleImbueShare(weapon)) : with;
    }
}
