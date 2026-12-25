using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using ACE.Database;
using ACE.Database.Models.World;
using ACE.Database.SQLFormatters.World;
using ACE.Server.Command.Handlers.Processors;
using ACE.Server.Managers;
using ACE.Server.Network;

namespace ACE.Server.Command.Handlers
{
    /// <summary>
    /// Luminarch: custom content. ACE's commands for placed objects save the whole landblock in a file. Loading that file later removes whatever
    /// ACE has added there since. So as long as only our own objects were changed, this saves only those, in a file of their own.
    /// </summary>
    public static class CustomContentEditing
    {
        /// <returns>false if ACE has to save the whole landblock</returns>
        public static bool Save(Session session, string landblockFolder, ushort landblock, List<LandblockInstance> instances)
        {
            var wholeFile = Path.Combine(landblockFolder, $"{landblock:X4}.sql");
            var ourFile = Path.Combine(landblockFolder, $"{landblock:X4}-custom.sql");

            if (File.Exists(wholeFile))
                return false;

            using (var ctx = new WorldDbContext())
            {
                var saved = ctx.LandblockInstance.AsNoTracking().Include(i => i.LandblockInstanceLink).Where(i => i.Landblock == landblock).ToList();

                if (!CustomContent.SameAceObjects(saved, instances))
                {
                    // the file of the whole landblock has ours too
                    File.Delete(ourFile);
                    VariationEditing.Tell(session, $"This changes ACE's own objects, so all of 0x{landblock:X4} is saved in {landblock:X4}.sql. That file also replaces what ACE changes there later.");
                    return false;
                }
            }

            var ours = instances.Where(i => CustomContent.IsOurs(i.Guid)).ToList();
            var start = 0x70000000 | (uint)landblock << 12;
            var delete = $"DELETE FROM `landblock_instance` WHERE `guid` BETWEEN 0x{start | CustomContent.FirstPlaced:X8} AND 0x{start | CustomContent.LastPlaced:X8};";

            if (ours.Count == 0)
            {
                File.Delete(ourFile);

                using var ctx = new WorldDbContext();
                ctx.Database.ExecuteSqlRaw(delete);
            }
            else
            {
                Directory.CreateDirectory(landblockFolder);

                using (var file = new StreamWriter(ourFile))
                {
                    file.WriteLine(delete);
                    file.WriteLine();

                    new LandblockInstanceWriter { WeenieNames = DatabaseManager.World.GetAllWeenieNames() }.CreateSQLINSERTStatement(ours, file);
                }

                DeveloperContentCommands.ImportSQL(ourFile);
            }

            DatabaseManager.World.ClearCachedInstancesByLandblock(landblock);
            return true;
        }
    }
}
