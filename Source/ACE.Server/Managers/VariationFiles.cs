using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Database.Models.World;
using ACE.Entity.Models;
using ACE.Server.Entity;

using Microsoft.Extensions.Logging;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: variations. Keeps what is built in variations in files too, so that it can be in Git. See Luminarch/CUSTOM-CONTENT.md<para />
    /// There is a file for each landblock that has its own objects, and one for the portals of the normal world that lead to a variation or ask for a milestone.
    /// A change in the game is written to its file at once. A change in a file gets into the database at the next start.
    /// </summary>
    public static class VariationFiles
    {
        private static readonly ILogger log = LogManager.GetLogger(typeof(VariationFiles));

        public const string FolderName = "variations";
        public const string Portals = "portals";

        /// <summary>
        /// A portal of the normal world
        /// </summary>
        public record PlacedPortal(uint Guid, uint WeenieClassId, int? Variation, string Milestone);

        private class ObjectLine
        {
            /// <summary>Only for objects that another one links to</summary>
            public int? Id { get; set; }
            public required uint Wcid { get; set; }
            /// <summary>Only for the reader</summary>
            public string Name { get; set; }
            public required string Cell { get; set; }
            public required float[] Position { get; set; }
            /// <summary>W, X, Y, Z</summary>
            public required float[] Rotation { get; set; }
            public bool? LinkChild { get; set; }
            public int[] Links { get; set; }
            public int? PortalVariation { get; set; }
            public string PortalMilestone { get; set; }
        }

        private class LandblockFile
        {
            public required bool RandomEncounters { get; set; }
            public required List<ObjectLine> Objects { get; set; }
        }

        private class PortalLine
        {
            public required string Guid { get; set; }
            public required uint Wcid { get; set; }
            public string Name { get; set; }
            public int? Variation { get; set; }
            public string Milestone { get; set; }
        }

        private class PortalFile
        {
            public required List<PortalLine> Portals { get; set; }
        }

        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        private static readonly object sync = new();

        /// <summary>null while there are no files, as in tests</summary>
        private static string folder;

        /// <summary>
        /// Brings the files and the database together, when the server starts
        /// </summary>
        public static void Initialize(string contentFolder)
        {
            lock (sync)
            {
                folder = contentFolder == null ? null : Path.Combine(CustomContent.GetFullPath(contentFolder), FolderName);

                if (folder == null)
                    return;

                // Without the folder this is more likely a wrong path than a wish to delete everything. The files are written again.
                if (!Directory.Exists(folder))
                    VariationDatabase.ForgetFiles();

                var names = new SortedSet<string>(StringComparer.Ordinal) { Portals };
                names.UnionWith(VariationDatabase.GetFileNames());
                names.UnionWith(VariationDatabase.GetLandblocks().Select(l => NameOf((ushort)l.Landblock, l.Variation)));

                if (Directory.Exists(folder))
                {
                    foreach (var file in Directory.GetFiles(folder, "*.json", SearchOption.AllDirectories))
                    {
                        var name = Path.GetRelativePath(folder, file)[..^".json".Length].Replace('\\', '/');

                        if (name == Portals || TryParseName(name, out _, out _))
                            names.Add(name);
                        else
                            log.LogError("Variations: {File} was NOT loaded. The name must be like 1/01AC.json: the variation, and the landblock with four digits in capitals.", file);
                    }
                }

                var failed = names.Count(name => Synchronize(name, false) != null);

                if (failed > 0)
                    log.LogError("Variations: {Failed} files were NOT loaded or written. What is in the database is used for them.", failed);
                else
                    log.LogInformation("Variations: {Count} landblocks with their own objects are the same in the files and the database.", VariationDatabase.GetLandblocks().Count);
            }
        }

        /// <summary>
        /// Writes the file of a landblock after its objects in the database have changed
        /// </summary>
        /// <returns>What went wrong, or null</returns>
        public static string Save(ushort landblock, int variation) => Write(NameOf(landblock, variation));

        /// <summary>
        /// Writes the file of the normal world's portals after one has changed in the database
        /// </summary>
        /// <returns>What went wrong, or null</returns>
        public static string SavePortals() => Write(Portals);

        private static string Write(string name)
        {
            lock (sync)
                return folder == null ? null : Synchronize(name, true);
        }

        /// <param name="fromGame">Whether this follows a change in the game. Then the database is right, and otherwise a file that has changed is.</param>
        private static string Synchronize(string name, bool fromGame)
        {
            var path = Path.Combine(folder, name + ".json");

            try
            {
                var known = VariationDatabase.GetFileHash(name);
                var database = Hash(FromDatabase(name, false));

                string file = null;
                object content = null;

                if (File.Exists(path))
                {
                    try
                    {
                        content = Parse(name, File.ReadAllText(path));
                        file = Hash(ToText(content, false));
                    }
                    catch (InvalidDataException) when (fromGame)
                    {
                        file = "mistake";
                    }
                }

                if (file == database)
                {
                    if (known != database)
                        VariationDatabase.SetFileHash(name, database);
                    return null;
                }

                var fileChanged = file != known;
                var databaseChanged = database != known;

                if (fromGame && !databaseChanged)
                    return null;    // the file is newer, and is loaded at the next start

                var useFile = fileChanged && !fromGame;

                // both have changed, so one of them is about to be lost
                if (fileChanged && databaseChanged && (useFile ? database : file) != null)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path));

                    if (useFile)
                        File.WriteAllText(path + ".old", FromDatabase(name, true));
                    else
                        File.Copy(path, path + ".old", true);

                    log.LogWarning("Variations: {Name} was changed both in its file and in the game. The one from the {Used} is used, and the other is now in {Path}.old", name, useFile ? "file" : "game", path);
                }

                if (useFile)
                {
                    ToDatabase(name, content);
                    log.LogInformation("Variations: {Name} was {Done}.", name, content == null ? "removed, because its file is gone" : "loaded from its file");
                }
                else if (database == null)
                    File.Delete(path);
                else
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path + ".tmp", FromDatabase(name, true));
                    File.Move(path + ".tmp", path, true);
                }

                VariationDatabase.SetFileHash(name, useFile ? file : database);
                return null;
            }
            catch (Exception ex)
            {
                log.LogError("Variations: {Path} was NOT {Tried}: {Message}", path, fromGame ? "written" : "loaded or written", ex.Message);
                return ex.Message;
            }
        }

        private static string FromDatabase(string name, bool names)
        {
            if (TryParseName(name, out var landblock, out var variation))
                return VariationDatabase.Get(landblock, variation) is { } content ? ToText(content, names) : null;

            var portals = GetPortals();
            return portals.Count > 0 ? ToText(portals, names) : null;
        }

        private static List<PlacedPortal> GetPortals()
        {
            var variations = VariationDatabase.GetPortals().ToDictionary(p => (p.Guid, p.WeenieClassId), p => p.Variation);
            var milestones = AchievementDatabase.GetPortals().ToDictionary(p => (p.Guid, p.WeenieClassId), p => p.Milestone);

            return variations.Keys.Union(milestones.Keys).Order()
                .Select(p => new PlacedPortal(p.Guid, p.WeenieClassId, variations.TryGetValue(p, out var variation) ? variation : null, milestones.GetValueOrDefault(p))).ToList();
        }

        private static void ToDatabase(string name, object content)
        {
            if (TryParseName(name, out var landblock, out var variation))
            {
                if (content is VariationDatabase.Content own)
                    VariationDatabase.Save(landblock, variation, own.Instances, own.Encounters);
                else
                    VariationDatabase.Remove(landblock, variation);
                return;
            }

            var portals = (List<PlacedPortal>)content ?? [];

            foreach (var old in GetPortals().Where(p => portals.All(n => n.Guid != p.Guid)))
            {
                VariationDatabase.SetPortal(old.Guid, old.WeenieClassId, null);
                AchievementDatabase.SetPortal(old.Guid, old.WeenieClassId, null);
            }

            foreach (var portal in portals)
            {
                VariationDatabase.SetPortal(portal.Guid, portal.WeenieClassId, portal.Variation);
                AchievementDatabase.SetPortal(portal.Guid, portal.WeenieClassId, portal.Milestone);
            }
        }

        public static string NameOf(ushort landblock, int variation) => FormattableString.Invariant($"{variation}/{landblock:X4}");

        public static bool TryParseName(string name, out ushort landblock, out int variation)
        {
            landblock = 0;
            variation = 0;

            var match = Regex.Match(name, @"\A([1-9][0-9]{0,9})/([0-9A-F]{4})\z");

            return match.Success && int.TryParse(match.Groups[1].Value, out variation) && ushort.TryParse(match.Groups[2].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out landblock);
        }

        /// <summary>
        /// The text of a file
        /// </summary>
        /// <param name="content">The Content of a landblock, or a list of PlacedPortal</param>
        /// <param name="names">Whether to add the names of the objects, which are only for the reader</param>
        public static string ToText(object content, bool names)
        {
            string Name(uint wcid) => names ? DatabaseManager.World.GetCachedWeenie(wcid)?.GetName() : null;

            // one line for each object, so that Git shows what has changed
            static string Lines<T>(IEnumerable<T> lines) => string.Join(",", lines.Select(l => "\n    " + JsonSerializer.Serialize(l, options)));

            if (content is List<PlacedPortal> portals)
            {
                return "{\n  \"portals\": [" + Lines(portals.OrderBy(p => p.Guid).ThenBy(p => p.WeenieClassId).Select(p =>
                    new PortalLine { Guid = $"{p.Guid:X8}", Wcid = p.WeenieClassId, Name = Name(p.WeenieClassId), Variation = p.Variation, Milestone = p.Milestone })) + "\n  ]\n}\n";
            }

            var (instances, encounters) = (VariationDatabase.Content)content;

            var linked = instances.SelectMany(i => i.LandblockInstanceLink).Select(l => l.ChildGuid).ToHashSet();
            var ids = instances.Where(i => linked.Contains(i.Guid)).Select((i, number) => (i.Guid, Id: number + 1)).ToDictionary(i => i.Guid, i => i.Id);

            return $"{{\n  \"randomEncounters\": {(encounters ? "true" : "false")},\n  \"objects\": [" + Lines(instances.Select(i =>
            {
                var links = i.LandblockInstanceLink.Where(l => ids.ContainsKey(l.ChildGuid)).Select(l => ids[l.ChildGuid]).Distinct().Order().ToArray();

                return new ObjectLine
                {
                    Id = ids.TryGetValue(i.Guid, out var id) ? id : null,
                    Wcid = i.WeenieClassId,
                    Name = Name(i.WeenieClassId),
                    Cell = $"{i.ObjCellId:X8}",
                    Position = [Round(i.OriginX), Round(i.OriginY), Round(i.OriginZ)],
                    Rotation = [Round(i.AnglesW), Round(i.AnglesX), Round(i.AnglesY), Round(i.AnglesZ)],
                    LinkChild = i.IsLinkChild ? true : null,
                    Links = links.Length > 0 ? links : null,
                    PortalVariation = i.PortalVariation,
                    PortalMilestone = i.PortalMilestone,
                };
            })) + "\n  ]\n}\n";
        }

        /// <exception cref="InvalidDataException">The text has a mistake</exception>
        public static object Parse(string name, string text)
        {
            try
            {
                return TryParseName(name, out var landblock, out _) ? ParseLandblock(landblock, text) : ParsePortals(text);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(ex.Message, ex);
            }
        }

        private static VariationDatabase.Content ParseLandblock(ushort landblock, string text)
        {
            var file = JsonSerializer.Deserialize<LandblockFile>(text, options);
            var lines = file?.Objects;

            if (lines == null || lines.Contains(null))
                throw new InvalidDataException("There is no list of objects, or one of them is empty.");
            if (lines.Count > VariationDatabase.MaxInstances)
                throw new InvalidDataException($"There are more than {VariationDatabase.MaxInstances} objects.");

            var guids = new Dictionary<int, uint>();

            for (var i = 0; i < lines.Count; i++)
            {
                if (lines[i].Id is { } id && !guids.TryAdd(id, (uint)i))
                    throw new InvalidDataException($"The id {id} is there twice.");
            }

            var instances = lines.Select((line, number) =>
            {
                if (line.Position?.Length != 3 || line.Rotation?.Length != 4)
                    throw new InvalidDataException($"Object {number + 1} needs 3 numbers for its position, and 4 for its rotation.");
                if (line.PortalVariation < 0)
                    throw new InvalidDataException($"Object {number + 1} leads to a variation below 0.");

                return new LandblockInstance
                {
                    Guid = (uint)number,
                    Landblock = landblock,
                    WeenieClassId = line.Wcid,
                    ObjCellId = ParseHex(line.Cell),
                    OriginX = Round(line.Position[0]),
                    OriginY = Round(line.Position[1]),
                    OriginZ = Round(line.Position[2]),
                    AnglesW = Round(line.Rotation[0]),
                    AnglesX = Round(line.Rotation[1]),
                    AnglesY = Round(line.Rotation[2]),
                    AnglesZ = Round(line.Rotation[3]),
                    IsLinkChild = line.LinkChild == true,
                    PortalVariation = line.PortalVariation,
                    PortalMilestone = line.PortalMilestone,
                    LandblockInstanceLink = (line.Links ?? []).Select(link => new LandblockInstanceLink
                    {
                        ParentGuid = (uint)number,
                        ChildGuid = guids.TryGetValue(link, out var child) ? child : throw new InvalidDataException($"Object {number + 1} links to id {link}, which no object has."),
                    }).ToList(),
                };
            }).ToList();

            return new(instances, file.RandomEncounters);
        }

        private static List<PlacedPortal> ParsePortals(string text)
        {
            var lines = JsonSerializer.Deserialize<PortalFile>(text, options)?.Portals;

            if (lines == null || lines.Contains(null))
                throw new InvalidDataException("There is no list of portals, or one of them is empty.");

            var portals = lines.Select(l => new PlacedPortal(ParseHex(l.Guid), l.Wcid, l.Variation, l.Milestone)).ToList();

            if (portals.Any(p => p.Variation < 0))
                throw new InvalidDataException("A portal leads to a variation below 0.");
            if (portals.GroupBy(p => p.Guid).FirstOrDefault(g => g.Count() > 1) is { } twice)
                throw new InvalidDataException($"The portal {twice.Key:X8} is there twice.");

            return portals;
        }

        private static uint ParseHex(string text)
        {
            return text?.Length == 8 && uint.TryParse(text, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var number) ? number
                : throw new InvalidDataException($"\"{text}\" is not a number of 8 hex digits.");
        }

        /// <summary>
        /// MySQL gives back six digits of a float, so the files have no more than that. Adding 0 turns -0 into 0.
        /// </summary>
        private static float Round(float number) => float.Parse(number.ToString("G6", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) + 0f;

        private static string Hash(string text) => text == null ? null : Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }
}
