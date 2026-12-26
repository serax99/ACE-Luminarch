using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using ACE.DatLoader;
using ACE.DatLoader.FileTypes;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. Finds the land that nobody can walk to, from the terrain in the game's files. Players can't cross a cell that is all water
    /// </summary>
    public static class WorldIslands
    {
        private const int Blocks = 0xFF, Cells = 8, Side = Blocks * Cells;

        /// <returns>For each landblock that isn't on the mainland, a landblock that stands for its island</returns>
        public static Dictionary<ushort, ushort?> Load()
        {
            var land = new bool[Side, Side];

            Parallel.For(0, Blocks, new ParallelOptions { MaxDegreeOfParallelism = 4 }, x =>
            {
                for (var y = 0; y < Blocks; y++)
                {
                    var file = (uint)(x << 24 | y << 16) | 0xFFFF;

                    if (!DatManager.CellDat.AllFiles.ContainsKey(file))
                        continue;

                    // not from the cache, which would keep all of them
                    var landblock = new CellLandblock();
                    using (var stream = new MemoryStream(DatManager.CellDat.GetReaderForFile(file).Buffer))
                    using (var reader = new BinaryReader(stream))
                        landblock.Unpack(reader);

                    var terrain = landblock.Terrain;

                    bool IsWater(int cx, int cy) => (terrain[cx * 9 + cy] >> 2 & 0x1F) is >= 0x10 and <= 0x14;

                    for (var cx = 0; cx < Cells; cx++)
                        for (var cy = 0; cy < Cells; cy++)
                            land[x * Cells + cx, y * Cells + cy] = !(IsWater(cx, cy) && IsWater(cx + 1, cy) && IsWater(cx, cy + 1) && IsWater(cx + 1, cy + 1));
                }
            });

            return Find(land, Cells);
        }

        /// <param name="land">The cells that players can walk on</param>
        /// <param name="size">The cells on each side of a landblock</param>
        public static Dictionary<ushort, ushort?> Find(bool[,] land, int size)
        {
            var (width, height) = (land.GetLength(0), land.GetLength(1));
            var island = new int[width, height];
            var sizes = new List<int> { 0 };
            var next = new Stack<(int X, int Y)>();

            for (var x = 0; x < width; x++)
                for (var y = 0; y < height; y++)
                {
                    if (!land[x, y] || island[x, y] != 0)
                        continue;

                    var (id, count) = (sizes.Count, 0);
                    island[x, y] = id;
                    next.Push((x, y));

                    while (next.TryPop(out var at))
                    {
                        count++;

                        for (var nx = System.Math.Max(0, at.X - 1); nx <= System.Math.Min(width - 1, at.X + 1); nx++)
                            for (var ny = System.Math.Max(0, at.Y - 1); ny <= System.Math.Min(height - 1, at.Y + 1); ny++)
                                if (land[nx, ny] && island[nx, ny] == 0)
                                {
                                    island[nx, ny] = id;
                                    next.Push((nx, ny));
                                }
                    }

                    sizes.Add(count);
                }

            var mainland = sizes.IndexOf(sizes.Max());
            var names = new Dictionary<int, ushort>();
            var result = new Dictionary<ushort, ushort?>();

            for (var x = 0; x < width / size; x++)
                for (var y = 0; y < height / size; y++)
                {
                    var here = Enumerable.Range(0, size * size).Select(i => island[x * size + i / size, y * size + i % size]).Where(i => i != 0).ToHashSet();

                    // the mainland if it is there at all, or else the largest
                    if (here.Count == 0 || here.Contains(mainland))
                        continue;

                    var block = (ushort)(x << 8 | y);
                    var largest = here.MaxBy(i => sizes[i]);
                    names.TryAdd(largest, block);
                    result[block] = names[largest];
                }

            return result;
        }
    }
}
