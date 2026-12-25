using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using ACE.Common;
using ACE.Server.Managers;

using Microsoft.Extensions.Logging;

namespace ACE.Server
{
    partial class Program
    {
        /// <summary>
        /// Luminarch: custom content. Puts our own items, monsters, quests and placed objects in the world database, from the .sql files in the content folder.<para />
        /// This happens at every start, so the files are the real copy, and ACE's world database can be replaced at any time.
        /// It takes the place of ACE's AutoApplyWorldCustomizations, which runs only together with ACE's automatic update of the world,
        /// and leaves a file that has an error half applied.
        /// </summary>
        private static void ApplyCustomContent()
        {
            var config = ConfigManager.Config;
            var folders = new List<string> { GetContentFolder() };
            folders.AddRange(config.Offline.WorldCustomizationAddedPaths ?? []);

            var files = CustomContent.FindFiles(folders, config.Offline.RecurseWorldCustomizationPaths);

            if (files.Count == 0)
            {
                log.LogInformation("Custom content: there are no files to load.");
                return;
            }

            var world = config.MySql.World;
            var failed = new List<string>();

            using var connection = new MySqlConnector.MySqlConnection($"server={world.Host};port={world.Port};user={world.Username};password={world.Password};database={world.Database};{world.ConnectionOptions}");
            connection.Open();

            foreach (var file in files)
            {
                using var transaction = connection.BeginTransaction();

                try
                {
                    var sql = CustomContent.Prepare(File.ReadAllText(file), world.Database);

                    if (sql.Length > 0)
                    {
                        using var command = new MySqlConnector.MySqlCommand(sql, connection, transaction);
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch (Exception ex) when (ex is MySqlConnector.MySqlException or IOException or UnauthorizedAccessException)
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                        transaction.Rollback();
                    else
                        connection.Open();

                    failed.Add(file);
                    log.LogError("Custom content: {File} was not loaded: {Message}", file, ex.Message);
                }
            }

            if (failed.Count == 0)
                log.LogInformation("Custom content: loaded all {Count} files.", files.Count);
            else
                log.LogError("Custom content: {Failed} of {Count} files were NOT loaded: {Names}", failed.Count, files.Count, string.Join(", ", failed.Select(Path.GetFileName)));
        }
    }
}
