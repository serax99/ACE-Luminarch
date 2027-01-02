using System.Collections.Generic;
using System.Linq;

using ACE.Entity;
using ACE.Server.WorldObjects;

namespace ACE.Server.Entity
{
    /// <summary>
    /// Luminarch: treasure maps. The guards that came when a player started to dig. Only in memory: after a restart, the player meets them again
    /// </summary>
    public class TreasureHunt(ObjectGuid map, uint cell, ObjectGuid player)
    {
        private readonly List<Creature> guards = [];

        public ObjectGuid Map { get; } = map;

        /// <summary>
        /// Where the map led. Another map can get the guid of one that is gone
        /// </summary>
        public uint Cell { get; } = cell;

        public ObjectGuid Player { get; } = player;

        public void Add(Creature guard)
        {
            lock (guards)
                guards.Add(guard);
        }

        public void Remove(Creature guard)
        {
            lock (guards)
                guards.Remove(guard);
        }

        public int Living
        {
            get
            {
                lock (guards)
                    return guards.Count(g => !g.IsDead && !g.IsDestroyed);
            }
        }

        /// <summary>
        /// All of them were killed. Those that went away after a while don't count
        /// </summary>
        public bool IsWon
        {
            get
            {
                lock (guards)
                    return guards.All(g => g.IsDead);
            }
        }
    }
}
