using System;

using ACE.Database;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Models;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: stack limits. An item keeps the limit and the weight it was made with, so what players already have takes those of our files when it is loaded
    /// </summary>
    public static class StackLimits
    {
        public const uint Pyreal = 273;
        public const uint PrismaticTaper = 20631;

        public static void Update(WorldObject stack)
        {
            if (stack.WeenieClassId is not (Pyreal or PrismaticTaper))
                return;

            var weenie = DatabaseManager.World.GetCachedWeenie(stack.WeenieClassId);

            if (weenie == null)
                return;

            // never below what is in the stack already
            var limit = Math.Max(weenie.GetProperty(PropertyInt.MaxStackSize) ?? 1, stack.StackSize ?? 1);

            if (stack.MaxStackSize != limit)
                stack.MaxStackSize = (ushort)Math.Min(limit, ushort.MaxValue);

            var burden = weenie.GetProperty(PropertyInt.StackUnitEncumbrance);

            if (burden != null && stack.StackUnitEncumbrance != burden)
                stack.StackUnitEncumbrance = burden;
        }
    }
}
