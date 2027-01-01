using ACE.Common.Extensions;
using ACE.Database;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Factories;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: slayer stones. See Luminarch/SLAYER-STONES.md
    partial class Player
    {
        /// <summary>
        /// Combines a core with essences, or uses a stone on a weapon
        /// </summary>
        /// <returns>false if it is neither, so that the recipes of the game get their turn</returns>
        public bool TryUseSlayerItem(WorldObject source, WorldObject target)
        {
            if (SlayerStones.FromStone(source.WeenieClassId) is { } stone)
                AskToUseStone(source.Guid, target.Guid, stone.Tier, stone.Kind);
            else if (SlayerStones.IsPart(source.WeenieClassId))
                AskToCombine(source.WeenieClassId, target.WeenieClassId);
            else
                return false;

            SendUseDoneEvent();

            return true;
        }

        private void AskToCombine(uint first, uint second)
        {
            if ((SlayerStones.FromCore(first) ?? SlayerStones.FromCore(second)) is not { } tier || (SlayerStones.FromEssence(first) ?? SlayerStones.FromEssence(second)) is not { } kind)
            {
                TellAboutStones("A slayer stone takes a core and essences. Use one on the other.");
                return;
            }

            if (DatabaseManager.World.GetCachedWeenie(SlayerStones.GetStone(tier, kind)) is not { } stone)
            {
                TellAboutStones("These two don't fit together yet.");
                return;
            }

            var name = stone.PropertiesString[PropertyString.Name];

            if (GetProblemWithParts(tier, kind, name) is { } problem)
                TellAboutStones(problem);
            else
                Ask($"Combine 1 {GetWeenieName(SlayerStones.GetCore(tier))} and {SlayerStones.GetEssences(tier)} {GetWeenieName(SlayerStones.GetEssence(kind), SlayerStones.GetEssences(tier))} into {WithArticle(name)}?", () => Combine(tier, kind, name));
        }

        private void Combine(int tier, CreatureType kind, string name)
        {
            if (IsTooBusyForStones())
                return;

            if (GetProblemWithParts(tier, kind, name) is { } problem)
            {
                TellAboutStones(problem);
                return;
            }

            // room for the stone first, as the parts can't be given back
            if (WorldObjectFactory.CreateNewWorldObject(SlayerStones.GetStone(tier, kind)) is not { } stone)
                return;

            if (!TryCreateInInventoryWithNetworking(stone))
            {
                stone.Destroy();
                TellAboutStones("You need a free slot in your pack for the stone.");
                return;
            }

            TryConsumeFromInventoryWithNetworking(SlayerStones.GetCore(tier), 1);
            TryConsumeFromInventoryWithNetworking(SlayerStones.GetEssence(kind), SlayerStones.GetEssences(tier));

            TellAboutStones($"You combine them into {WithArticle(name)}. Use it on a weapon.");
        }

        private string GetProblemWithParts(int tier, CreatureType kind, string name)
        {
            uint core = SlayerStones.GetCore(tier), essence = SlayerStones.GetEssence(kind);
            int needed = SlayerStones.GetEssences(tier), have = GetNumInventoryItemsOfWCID(essence);

            if (GetNumInventoryItemsOfWCID(core) < 1)
                return $"You need a {GetWeenieName(core)} in your pack.";

            return have < needed ? $"The {name} takes {needed} {GetWeenieName(essence, needed)}, and you have {have}." : null;
        }

        private void AskToUseStone(ObjectGuid stone, ObjectGuid weapon, int tier, CreatureType kind)
        {
            if (FindForStone(stone, weapon) is not { } found)
                return;

            var use = SlayerStones.CheckWeapon(found.Weapon.SlayerCreatureType, found.Weapon.SlayerStoneTier, tier, kind);

            if (use == StoneUse.HasItsOwn)
                TellAboutStones($"The {found.Weapon.NameWithMaterial} already has a slayer property of its own, which would be lost.");
            else if (use == StoneUse.NotBetter)
                TellAboutStones($"The {found.Weapon.NameWithMaterial} already has a slayer stone that is as good or better.");
            else
            {
                var loses = use == StoneUse.ReplacesOther ? $" It will lose its {found.Weapon.SlayerCreatureType} Slayer property." : "";

                Ask($"Use the {found.Stone.Name} on your {found.Weapon.NameWithMaterial}?{loses}", () => UseStone(stone, weapon, tier, kind, use));
            }
        }

        private void UseStone(ObjectGuid stoneGuid, ObjectGuid weaponGuid, int tier, CreatureType kind, StoneUse agreed)
        {
            if (IsTooBusyForStones() || FindForStone(stoneGuid, weaponGuid) is not { } found)
                return;

            var (stone, weapon) = found;

            if (SlayerStones.CheckWeapon(weapon.SlayerCreatureType, weapon.SlayerStoneTier, tier, kind) != agreed || stone.SlayerDamageBonus is not > 0)
            {
                TellAboutStones("Something has changed in the meantime. Try again.");
                return;
            }

            var bonus = stone.SlayerDamageBonus.Value;

            if (!TryConsumeFromInventoryWithNetworking(stone, 1))
                return;

            weapon.SlayerCreatureType = kind;
            weapon.SlayerDamageBonus = bonus;
            weapon.SlayerStoneTier = tier;
            weapon.SaveBiotaToDatabase();

            RecipeManager.UpdateObj(this, weapon);

            TellAboutStones($"Your {weapon.NameWithMaterial} now does {bonus:0.##} times the damage to {kind} creatures.");
        }

        private (WorldObject Stone, WorldObject Weapon)? FindForStone(ObjectGuid stoneGuid, ObjectGuid weaponGuid)
        {
            var stone = FindObject(stoneGuid.Full, SearchLocations.MyInventory);
            var weapon = FindObject(weaponGuid.Full, SearchLocations.MyInventory);

            if (stone != null && weapon is MeleeWeapon or MissileLauncher or Caster)
                return (stone, weapon);

            TellAboutStones("A slayer stone goes on a melee weapon, a bow, crossbow or atlatl, or a caster in your pack. Take it out of your hands first.");

            return null;
        }

        /// <summary>
        /// For the text of a weapon, as the game itself only shows the kind of creature
        /// </summary>
        public static string DescribeStone(WorldObject weapon) =>
            weapon.SlayerStoneTier > 0 && weapon.SlayerCreatureType is { } kind && weapon.SlayerDamageBonus is { } bonus ? $"{kind} Slayer: {bonus:0.##} times the damage to {kind} creatures." : null;

        private bool IsTooBusyForStones()
        {
            if (!IsBusy && !Teleporting && !IsLoggingOut && !IsDead && !IsTrading && !TradeTransferInProgress)
                return false;

            TellAboutStones("You are too busy to do that.");

            return true;
        }

        private void Ask(string question, System.Action agreed)
        {
            if (!ConfirmationManager.EnqueueSend(new Confirmation_Custom(Guid, agreed), question))
                SendWeenieError(WeenieError.ConfirmationInProgress);
        }

        private static string GetWeenieName(uint weenieClassId, int count = 1)
        {
            var strings = DatabaseManager.World.GetCachedWeenie(weenieClassId)?.PropertiesString;

            if (strings == null)
                return "unknown item";

            return count != 1 && strings.TryGetValue(PropertyString.PluralName, out var plural) ? plural : strings[PropertyString.Name];
        }

        private static string WithArticle(string name) => ("AEIOU".Contains(name[0]) ? "an " : "a ") + name;

        private void TellAboutStones(string text) => Session.Network.EnqueueSend(new GameMessageSystemChat(text, ChatMessageType.Craft));

        /// <summary>
        /// Called when a boss dies that this player has hurt
        /// </summary>
        public void GiveEssences(Creature boss, int tier, CreatureType kind)
        {
            var quest = SlayerStones.GetBossQuest(tier, kind);
            var essence = SlayerStones.GetEssence(kind);
            var count = SlayerStones.GetEssences(tier);

            if (!QuestManager.CanSolve(quest))
            {
                TellAboutStones($"You can get {GetWeenieName(essence, 2)} from {boss.Name} again in {QuestManager.GetNextSolveTime(quest).GetFriendlyString()}.");
                return;
            }

            var room = new ItemsToReceive(this);
            room.Add(essence, count);

            var findsCrucible = RollForCrucible(tier); // Luminarch: tinkering

            if (findsCrucible)
                room.Add(Tinkering.Crucible, 1);

            if (room.PlayerExceedsLimits || WorldObjectFactory.CreateNewWorldObject(essence) is not { } item)
            {
                TellAboutStones($"You have no room for the {GetWeenieName(essence, 2)}, so you got none. You can try again when {boss.Name} is back.");
                return;
            }

            item.SetStackSize(count);

            if (!TryCreateInInventoryWithNetworking(item))
            {
                item.Destroy();
                return;
            }

            QuestManager.Update(quest);

            TellAboutStones($"You take {count} {GetWeenieName(essence, count)} from {boss.Name}.");

            if (findsCrucible && WorldObjectFactory.CreateNewWorldObject(Tinkering.Crucible) is { } crucible)
            {
                if (TryCreateInInventoryWithNetworking(crucible))
                    TellAboutStones($"You also find {WithArticle(crucible.Name)}!");
                else
                    crucible.Destroy();
            }
        }
    }
}
