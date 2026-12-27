using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using ACE.Database.Models.World;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: custom content. The numbers that are ours, and the files with our content. See Luminarch/CUSTOM-CONTENT.md
    /// </summary>
    public static class CustomContent
    {
        /// <summary>
        /// The last three hex digits of the guid of an object that we placed. There are 0x1000 for each landblock, and ACE counts up from 0.
        /// </summary>
        public const uint FirstPlaced = 0xE00;
        public const uint LastPlaced = 0xFFF;

        /// <summary>
        /// The first weenie class id that is ours
        /// </summary>
        public const uint FirstWeenie = 4500000;

        public static bool IsOurs(uint guid)
        {
            return (guid & 0xFFF) >= FirstPlaced;
        }

        /// <summary>
        /// The guid for a new object in a landblock of the normal world, or null if all of ours are taken
        /// </summary>
        public static uint? NextGuid(ushort landblock, IEnumerable<LandblockInstance> instances)
        {
            var start = 0x70000000 | (uint)landblock << 12;
            var taken = instances.Select(i => i.Guid).ToHashSet();

            for (var guid = start | FirstPlaced; guid <= (start | LastPlaced); guid++)
            {
                if (!taken.Contains(guid))
                    return guid;
            }

            return null;
        }

        /// <summary>
        /// Whether all of ACE's objects are the same in both lists. Ours are not compared.
        /// </summary>
        public static bool SameAceObjects(IEnumerable<LandblockInstance> a, IEnumerable<LandblockInstance> b)
        {
            return Describe(a).SetEquals(Describe(b));

            static HashSet<string> Describe(IEnumerable<LandblockInstance> list) => list.Where(i => !IsOurs(i.Guid)).Select(i => FormattableString.Invariant(
                $"{i.Guid} {i.WeenieClassId} {i.ObjCellId} {i.OriginX:R} {i.OriginY:R} {i.OriginZ:R} {i.AnglesW:R} {i.AnglesX:R} {i.AnglesY:R} {i.AnglesZ:R} {i.IsLinkChild} ")
                + string.Join(',', i.LandblockInstanceLink.Select(l => l.ChildGuid).Order())).ToHashSet();
        }

        /// <summary>
        /// All .sql files in the folders, in the order they are loaded
        /// </summary>
        public static List<string> FindFiles(IEnumerable<string> folders, bool recurse)
        {
            return folders.Select(GetFullPath)
                .Distinct()
                .Where(Directory.Exists)
                .SelectMany(f => Directory.GetFiles(f, "*.sql", recurse ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly))
                .Distinct()
                .Order(StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>
        /// ACE's default is ".\Content", which only Windows understands
        /// </summary>
        public static string GetFullPath(string folder) => Path.GetFullPath(Path.DirectorySeparatorChar == '/' ? folder.Replace('\\', '/') : folder);

        /// <summary>
        /// The text of a file as the database needs it
        /// </summary>
        public static string Prepare(string sql, string database)
        {
            sql = sql.Replace("\r\n", "\n");

            // Lifestoned puts a log after the content that isn't valid SQL. ACE's import skips it too.
            var log = sql.IndexOf("/* Lifestoned Changelog:", StringComparison.Ordinal);
            if (log >= 0)
                sql = sql[..log];

            return Regex.Replace(sql, @"\bace_world\b", database.Replace("$", "$$")).Trim();
        }
    }
}
