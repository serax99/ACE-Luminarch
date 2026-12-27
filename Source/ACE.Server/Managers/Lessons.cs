using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.DatLoader;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Network.GameEvent.Events;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: lessons. Things in a shop that teach spells when they are bought. See Luminarch/LESSONS.md<para />
    /// A lesson is a weenie with PropertyBool.Lesson and PropertyBool.VendorService, whose spell book holds what it teaches.
    /// </summary>
    public static class Lessons
    {
        private static readonly HashSet<ObjectGuid> none = new();

        public static bool IsLesson(WorldObject item) => item.GetProperty(PropertyBool.Lesson) == true;

        /// <summary>
        /// The client would list every spell when a player examines the lesson, and there can be more than a hundred
        /// </summary>
        public static void Prepare(WorldObject item)
        {
            if (IsLesson(item))
                item.Biota.PropertiesSpellBook = null;
        }

        /// <returns>The spells of the lesson that the player doesn't know yet</returns>
        private static IEnumerable<uint> GetNewSpells(WorldObject lesson, Player player)
        {
            var spells = DatabaseManager.World.GetCachedWeenie(lesson.WeenieClassId)?.PropertiesSpellBook?.Keys ?? Enumerable.Empty<int>();

            return spells.Select(s => (uint)s).Where(s => DatManager.PortalDat.SpellTable.Spells.ContainsKey(s) && !player.SpellIsKnown(s));
        }

        /// <returns>The lessons of the vendor that have nothing new for the player. The shop doesn't show those</returns>
        public static HashSet<ObjectGuid> GetKnown(Vendor vendor, Player player)
        {
            HashSet<ObjectGuid> known = null;

            foreach (var item in vendor.DefaultItemsForSale.Values)
            {
                if (IsLesson(item) && !GetNewSpells(item, player).Any())
                    (known ??= new()).Add(item.Guid);
            }

            return known ?? none;
        }

        public static void TellIfNothingIsLeft(Vendor vendor, Player player)
        {
            var known = GetKnown(vendor, player).Count;

            if (known > 0 && known == vendor.ItemsForSaleCount)
                player.Session.Network.EnqueueSend(new GameMessageSystemChat($"You already know everything that {vendor.Name} teaches.", ChatMessageType.Broadcast));
        }

        /// <summary>
        /// The shop window of the player can be older than their spell book
        /// </summary>
        public static bool CanBuy(WorldObject item, Player player)
        {
            if (!IsLesson(item) || GetNewSpells(item, player).Any())
                return true;

            player.SendTransientError($"You already know the spells of {item.Name}.");
            return false;
        }

        public static void Teach(WorldObject lesson, Player player)
        {
            var learned = 0;

            foreach (var spell in GetNewSpells(lesson, player).ToList())
            {
                if (!player.AddKnownSpell(spell))
                    continue;

                player.Session.Network.EnqueueSend(new GameEventMagicUpdateSpell(player.Session, (ushort)spell));
                learned++;
            }

            player.ApplyVisualEffects(PlayScript.SkillUpPurple);
            player.Session.Network.EnqueueSend(new GameMessageSystemChat($"{lesson.Name}: you learn {learned} new spell{(learned == 1 ? "" : "s")}.", ChatMessageType.Broadcast));

            lesson.Destroy();
        }
    }
}
