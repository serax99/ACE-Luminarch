using System;
using System.Collections.Generic;
using System.Linq;

using ACE.DatLoader;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;
using ACE.Server.WorldObjects;

namespace ACE.Server.Entity
{
    /// <summary>
    /// Luminarch: vault. What an account has in storage. See Luminarch/VAULT.md<para />
    /// Use only while it is locked with lock, as admins and later the website use it from other threads than the player.
    /// </summary>
    public class Vault
    {
        public readonly uint AccountId;

        /// <summary>
        /// The real items by their guid. They are in no container and no landblock.
        /// </summary>
        public readonly Dictionary<uint, WorldObject> Items;

        public int ExtraSlots { get; set; }
        public bool Locked { get; set; }

        public Vault(uint accountId, IEnumerable<WorldObject> items, int extraSlots, bool locked)
        {
            AccountId = accountId;
            Items = items.ToDictionary(i => i.Guid.Full);
            ExtraSlots = extraSlots;
            Locked = locked;
        }

        public long Slots => Math.Max(0, PropertyManager.GetLong("vault_slots").Item + ExtraSlots);

        public List<WorldObject> Find(string text)
        {
            return Items.Values.Where(i => Matches(text, GetSearchText(i)))
                .OrderBy(i => i.ItemType).ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase).ThenBy(i => i.Guid.Full).ToList();
        }

        /// <returns>Whether all the words are in it, in any order</returns>
        public static bool Matches(string words, string text)
        {
            return (words ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).All(w => text.Contains(w, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// The name, the armor set and the spells of an item
        /// </summary>
        public static string GetSearchText(WorldObject item)
        {
            var spells = (item.Biota.PropertiesSpellBook?.Keys ?? Enumerable.Empty<int>()).Select(s => (uint)s);

            if (item.SpellDID != null)
                spells = spells.Append(item.SpellDID.Value);

            var names = spells.Select(s => DatManager.PortalDat.SpellTable.Spells.TryGetValue(s, out var spell) ? spell.Name : "");
            var set = item.GetProperty(PropertyInt.EquipmentSetId) is int id ? $"{(ACE.Entity.Enum.EquipmentSet)id} {ItemInfo.Spaced((ACE.Entity.Enum.EquipmentSet)id)} set" : "";

            return $"{item.NameWithMaterial}\n{set}\n{string.Join('\n', names)}";
        }

        /// <returns>Why the item can't be stored, or null</returns>
        public static string GetProblem(WorldObject item)
        {
            if (item is Container { Inventory.Count: > 0 })
                return "it isn't empty";
            if (item.IsAttunedOrContainsAttuned && !PropertyManager.GetBool("vault_takes_attuned").Item)
                return "it is attuned to you";
            if (item.Lifespan != null)
                return "it doesn't last";

            return null;
        }
    }
}
