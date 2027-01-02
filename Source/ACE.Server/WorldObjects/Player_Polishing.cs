using System;

using ACE.Common;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: tinkering. White Quartz lowers the workmanship of an item. See Luminarch/TINKERING.md
    partial class Player
    {
        /// <returns>false if it isn't White Quartz, so that the recipes of the game get their turn</returns>
        public bool TryUseWhiteQuartz(WorldObject source, WorldObject target)
        {
            if (source.WeenieClassId != Tinkering.WhiteQuartz)
                return false;

            if (FindForPolish(source.Guid, target.Guid) is { } found)
            {
                var (itemGuid, before) = (found.Item.Guid, found.Item.ItemWorkmanship.Value);
                var risk = GetPolishRisk();

                // rounded up, so that only no risk at all shows none
                var warning = risk > 0 ? $"\nThere is a {Math.Ceiling(risk * 100 - 0.0001)} percent chance that the item is destroyed." : "";

                Ask($"Use up a full bag of White Quartz to lower the workmanship of your {found.Item.NameWithMaterial} from {before} to {before - 1}? That makes it easier to tinker.{warning}", () => Polish(source.Guid, itemGuid, before, risk));
            }

            SendUseDoneEvent();

            return true;
        }

        private static double GetPolishRisk() => Math.Clamp(PropertyManager.GetDouble("polish_destroy_chance").Item, 0, 1);

        private void Polish(ObjectGuid bagGuid, ObjectGuid itemGuid, int agreedWorkmanship, double agreedRisk)
        {
            if (IsTooBusyForStones() || FindForPolish(bagGuid, itemGuid) is not { } found)
                return;

            var (bag, item) = found;
            var risk = GetPolishRisk();

            if (item.ItemWorkmanship != agreedWorkmanship || risk > agreedRisk)
            {
                TellAboutStones("Something has changed in the meantime. Try again.");
                return;
            }

            if (!TryConsumeFromInventoryWithNetworking(bag, 1))
                return;

            if (ThreadSafeRandom.Next(0.0f, 1.0f) < risk)
            {
                TellAboutStones($"Your {item.NameWithMaterial} breaks while you polish it, and is destroyed.");
                TryConsumeFromInventoryWithNetworking(item, 1);
                return;
            }

            item.ItemWorkmanship = agreedWorkmanship - 1;
            item.SaveBiotaToDatabase();

            RecipeManager.UpdateObj(this, item);

            TellAboutStones($"You polish your {item.NameWithMaterial}. Its workmanship is {item.ItemWorkmanship} now.");
        }

        /// <summary>
        /// Checks the salvage and the item, after telling the player what is wrong
        /// </summary>
        private (WorldObject Bag, WorldObject Item)? FindForPolish(ObjectGuid bagGuid, ObjectGuid itemGuid)
        {
            const ItemType polishable = ItemType.Weapon | ItemType.Caster | ItemType.Armor | ItemType.Clothing | ItemType.Jewelry;

            var bag = FindObject(bagGuid.Full, SearchLocations.MyInventory);
            var item = FindObject(itemGuid.Full, SearchLocations.MyInventory);
            string problem;

            if (bag?.WeenieClassId != Tinkering.WhiteQuartz || item == null || (item.ItemType & polishable) == 0)
                problem = "White Quartz goes on a weapon, a caster, armor, clothing or jewelry in your pack. Take it off first.";
            else if (!(bag.Structure >= FullBagOfSalvage))
                problem = "The material is not complete!";
            else if (item.ItemWorkmanship is not > 0 || item.NumItemsInMaterial > 1)
                problem = "White Quartz works only on items from treasure.";
            else if (!Tinkering.CanPolish(bag.Workmanship ?? 0, item.ItemWorkmanship.Value))
                problem = item.ItemWorkmanship == 1
                    ? $"The workmanship of your {item.NameWithMaterial} is 1 already, and can't be lower."
                    : $"The workmanship of the salvage is {bag.Workmanship ?? 0:0.00}. Your {item.NameWithMaterial} needs {item.ItemWorkmanship} or more.";
            else
                return (bag, item);

            TellAboutStones(problem);

            return null;
        }
    }
}
