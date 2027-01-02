using System;

using ACE.Common;
using ACE.Entity;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Factories;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    // Luminarch: treasure maps. See Luminarch/TREASURE-MAPS.md
    partial class Creature
    {
        /// <summary>
        /// Set for guards of a treasure. They leave no corpse, so that nobody digs for what they drop
        /// </summary>
        public TreasureHunt TreasureHunt { get; set; }

        /// <returns>The map this creature drops this time, or null for none</returns>
        private WorldObject CreateTreasureMap()
        {
            if (!HasTreasureMaps || ThreadSafeRandom.Next(0.0f, 1.0f) >= PropertyManager.GetDouble("treasure_map_chance").Item)
                return null;

            return CreateTreasureMap(WeenieClassId, Name, Level ?? 1);
        }

        private bool HasTreasureMaps => DeathTreasure != null && !GivesEssences && this is not Player and not Pet && GetProperty(PropertyBool.AiImmobile) != true
            && TreasureMaps.CanGuard(Level ?? 0, Health.MaxValue);

        /// <param name="creature">The weenie class id of the guards</param>
        public static WorldObject CreateTreasureMap(uint creature, string name, int level)
        {
            if (TreasureMaps.Pick(TreasureMaps.Sites, level) is not { } site || WorldObjectFactory.CreateNewWorldObject(TreasureMaps.MapClassId) is not { } map)
                return null;

            map.TreasureMapCreature = (int)creature;
            map.Name = $"Level {level} Treasure Map";
            map.SetTreasureSite(site, name);

            return map;
        }

        private void OnDeath_GuardedTreasure()
        {
            if (TreasureHunt is not { Living: 0, IsWon: true } hunt || PlayerManager.GetOnlinePlayer(hunt.Player) is not { } player)
                return;

            player.TellAboutTreasure("The last guard has fallen. Use the map again to dig up the treasure.");
        }
    }

    partial class Chest
    {
        /// <summary>
        /// Makes this the chest of one player. Without a reset, as that would empty it after two minutes
        /// </summary>
        public void Bury(Player owner, int seconds)
        {
            AllowedActivator = owner.Guid.Full;
            ResetInterval = double.PositiveInfinity;
            TimeToRot = seconds;
        }
    }

    partial class WorldObject
    {
        /// <summary>
        /// The weenie class id of the creature that had this treasure map, and whose kind guards the treasure
        /// </summary>
        public int? TreasureMapCreature
        {
            get => GetProperty(PropertyInt.TreasureMapCreature);
            set { if (!value.HasValue) RemoveProperty(PropertyInt.TreasureMapCreature); else SetProperty(PropertyInt.TreasureMapCreature, value.Value); }
        }

        /// <param name="owner">The name of the creature that had the map</param>
        public void SetTreasureSite(TreasureMaps.Site site, string owner)
        {
            var position = site.GetPosition();

            SetPosition(PositionType.Destination, position);
            LongDesc = $"Taken from a {owner}. An X marks a spot at {position.GetMapCoordStr()}. More of its kind may be guarding what is buried there.";
        }
    }
}
