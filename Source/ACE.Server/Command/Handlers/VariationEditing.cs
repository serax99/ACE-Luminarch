using System;
using System.Collections.Generic;

using ACE.Database;
using ACE.Database.Models.World;
using ACE.Entity;
using ACE.Entity.Enum;
using ACE.Server.Entity;
using ACE.Server.Factories;
using ACE.Server.Managers;
using ACE.Server.Network;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.WorldObjects;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: variations. Lets ACE's commands for placed objects (createinst, removeinst, nudge, rotate) work on the variation the object is in.<para />
    /// There they change the list of its landblock, which has the same guids as the objects in the world. The first change saves the whole list,
    /// and from then on that landblock no longer follows the normal world.
    /// </summary>
    public static class VariationEditing
    {
        public static Landblock GetLandblock(ushort landblock, int variation)
        {
            return LandblockManager.GetLandblock(new LandblockId((uint)landblock << 16 | 0xFFFF), variation, false);
        }

        /// <summary>
        /// The placed objects of a landblock, in the variation wo is in
        /// </summary>
        public static List<LandblockInstance> GetInstances(WorldObject wo, ushort landblock)
        {
            var variation = wo.Location.VariationOrNormal;

            if (variation == Position.NormalWorld)
                return DatabaseManager.World.GetCachedInstancesByLandblock(landblock);

            return GetLandblock(landblock, variation).Instances ?? [];
        }

        /// <summary>
        /// The landblock a placed object belongs to. In the normal world its guid tells that, but not in a variation.
        /// </summary>
        public static ushort LandblockOf(WorldObject wo)
        {
            if (!VariationGuids.IsTemporary(wo.Guid))
                return (ushort)(wo.Guid.Full >> 12);

            return (ushort)(wo.Home ?? wo.Location).Landblock;
        }

        /// <summary>
        /// The guid for a new object where the player is, or null in the normal world
        /// </summary>
        public static uint? NextGuid(Player player)
        {
            return player.Location.VariationOrNormal == Position.NormalWorld ? null : VariationGuids.Next().Full;
        }

        /// <summary>
        /// Tells the player why, if this object can't be placed in the variation they are in
        /// </summary>
        public static bool MayPlace(Session session, Weenie weenie, string[] parameters)
        {
            var landblock = session.Player.CurrentLandblock;

            if (landblock.Variation == Position.NormalWorld)
                return true;

            string problem = null;

            if (landblock.Variation < Position.NormalWorld)
                problem = "This is a private run. Nothing can be placed in it.";
            else if (landblock.Instances == null || !landblock.CreateWorldObjectsCompleted)
                problem = "This area is still loading. Try again in a moment.";
            else if (landblock.Instances.Count >= VariationDatabase.MaxInstances)
                problem = $"This landblock has the maximum of {VariationDatabase.MaxInstances} objects.";
            else if (VariationInstances.IsHousing((WeenieType)weenie.Type))
                problem = "Houses and their parts can only be in the normal world.";
            else if (parameters.Length == 2 && !parameters[0].StartsWith('-'))
                problem = "In a variation you can't choose the guid.";

            if (problem != null)
                Tell(session, problem);

            return problem == null;
        }

        /// <summary>
        /// Saves the changed list of a landblock in the variation the player is in
        /// </summary>
        /// <returns>false in the normal world: then it is up to the caller</returns>
        public static bool Save(Session session, ushort landblockId, List<LandblockInstance> instances)
        {
            var variation = session.Player.Location.VariationOrNormal;

            if (variation == Position.NormalWorld)
            {
                PortalMilestones.RemoveMissing(landblockId, instances);
                VariationPortals.RemoveMissing(landblockId, instances);
                return false;
            }

            var landblock = GetLandblock(landblockId, variation);

            // anything but its own list would replace everything in it
            if (variation < Position.NormalWorld || !ReferenceEquals(instances, landblock.Instances))
            {
                Tell(session, $"This change was not saved: 0x{landblockId:X4} of variation {variation} can't be changed now.");
                return true;
            }

            VariationDatabase.Save(landblockId, variation, instances, landblock.SpawnsEncounters);
            SaveFile(session, landblockId, variation);

            if (!landblock.HasOwnInstances)
            {
                landblock.HasOwnInstances = true;
                Tell(session, $"0x{landblockId:X4} now has its own {instances.Count} objects in variation {variation}, and no longer follows the normal world. @variation reset undoes that.");
            }

            return true;
        }

        /// <summary>
        /// Writes the file of a landblock after a change in the database, and tells the player if that fails
        /// </summary>
        public static void SaveFile(Session session, ushort landblock, int variation)
        {
            var problem = VariationFiles.Save(landblock, variation);

            if (problem != null)
                Tell(session, $"This change is in the database, but its file could not be written: {problem} The server tries again with the next change here, and when it starts.");
        }

        /// <summary>
        /// Changes and saves a portal in the list of its variation
        /// </summary>
        /// <returns>false if it isn't in that list. The player has been told</returns>
        public static bool ChangePortal(Session session, Portal portal, Action<LandblockInstance> change)
        {
            var landblock = LandblockOf(portal);
            var instances = GetInstances(portal, landblock);
            var instance = instances.Find(i => i.Guid == portal.Guid.Full);

            if (instance == null)
            {
                Tell(session, $"Couldn't find {portal.Name} among the objects placed here.");
                return false;
            }

            change(instance);
            Save(session, landblock, instances);
            return true;
        }

        public static bool RefuseEncounters(Session session)
        {
            if (session.Player.Location.VariationOrNormal == Position.NormalWorld)
                return false;

            Tell(session, "Random encounters can only be changed in the normal world. Here, place a generator with @createinst.");
            return true;
        }

        public static void Tell(Session session, string message)
        {
            session.Network.EnqueueSend(new GameMessageSystemChat(message, ChatMessageType.Broadcast));
        }
    }
}
