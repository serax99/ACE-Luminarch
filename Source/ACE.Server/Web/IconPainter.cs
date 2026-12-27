using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Numerics;

using ACE.DatLoader;
using ACE.DatLoader.FileTypes;
using ACE.Entity.Enum;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. Draws an icon as the client does: the background of its type, the icon with its white pixels in the color of its effects,
    /// and then its overlays. See Luminarch/WEBSITE.md
    /// </summary>
    public static class IconPainter
    {
        public record struct Icon(uint Id, uint Underlay, uint Overlay, uint Overlay2, uint ItemType, uint Effects);

        public const int Size = 32;

        // tables of the client: the first bit of the type or effect, and its texture
        private const uint Backgrounds = 0x25000008, EffectColors = 0x25000009, Default = 0x21;

        private static readonly ConcurrentDictionary<Icon, byte[]> drawn = new();
        private static readonly uint[] crcTable = MakeCrcTable();

        /// <returns>A PNG, or null if it can't be drawn</returns>
        public static byte[] Draw(Icon icon) => icon.Id == 0 ? null : drawn.GetOrAdd(icon, i =>
        {
            try
            {
                if (Read(i.Id) is not { } middle)
                    return null;

                var canvas = new uint[Size * Size];

                Add(canvas, Read(i.Underlay != 0 ? i.Underlay : GetEntry(Backgrounds, i.ItemType)));
                Add(canvas, Fill(middle, Read(GetEntry(EffectColors, i.Effects))));
                Add(canvas, Read(i.Overlay));
                Add(canvas, Read(i.Overlay2));

                return ToPng(canvas, Size, Size);
            }
            catch (Exception ex) when (ex is NotSupportedException or IndexOutOfRangeException or ArgumentException or IOException)
            {
                return null;
            }
        });

        private static uint GetEntry(uint table, uint flags)
        {
            var map = DatManager.PortalDat.ReadFromDat<DidMapper>(table).ClientEnumToID;
            var key = flags == 0 ? Default : (uint)BitOperations.TrailingZeroCount(flags) + 1;

            return map.TryGetValue(key, out var id) && id != 0 ? id : map.GetValueOrDefault(Default);
        }

        /// <summary>
        /// The white pixels are where the client puts the color of the effects
        /// </summary>
        public static uint[] Fill(uint[] icon, uint[] color)
        {
            var filled = (uint[])icon.Clone();

            for (var i = 0; i < filled.Length; i++)
            {
                if (filled[i] == 0xFFFFFFFF)
                    filled[i] = 0xFF000000 | (color?[i] ?? 0);
            }

            return filled;
        }

        /// <summary>
        /// Puts a layer on top. All colors are ARGB
        /// </summary>
        public static void Add(uint[] canvas, uint[] layer)
        {
            for (var i = 0; layer != null && i < canvas.Length; i++)
            {
                var (above, below) = (layer[i], canvas[i]);
                var (a, b) = (above >> 24, below >> 24);
                var alpha = a * 255 + b * (255 - a);

                if (alpha == 0)
                    continue;

                uint Mix(int shift) => ((above >> shift & 0xFF) * a * 255 + (below >> shift & 0xFF) * b * (255 - a) + alpha / 2) / alpha;

                canvas[i] = (alpha + 127) / 255 << 24 | Mix(16) << 16 | Mix(8) << 8 | Mix(0);
            }
        }

        /// <returns>ARGB colors of 32 x 32 pixels, or null if there is no such picture</returns>
        private static uint[] Read(uint id)
        {
            if (id >> 24 != 0x06 || !DatManager.PortalDat.AllFiles.ContainsKey(id))
                return null;

            var texture = DatManager.PortalDat.ReadFromDat<Texture>(id);

            if (texture.Length == 0 || texture.Width <= 0 || texture.Height <= 0)
                return null;

            var data = texture.SourceData;
            var palette = texture.DefaultPaletteId is { } p ? DatManager.PortalDat.ReadFromDat<Palette>(p).Colors : null;
            var pixels = new uint[Size * Size];

            for (var y = 0; y < Size; y++)
            {
                for (var x = 0; x < Size; x++)
                {
                    var i = y * texture.Height / Size * texture.Width + x * texture.Width / Size;

                    uint Short() => BitConverter.ToUInt16(data, i * 2);

                    pixels[y * Size + x] = texture.Format switch
                    {
                        SurfacePixelFormat.PFID_A8R8G8B8 => BitConverter.ToUInt32(data, i * 4),
                        SurfacePixelFormat.PFID_X8R8G8B8 => BitConverter.ToUInt32(data, i * 4) | 0xFF000000,
                        SurfacePixelFormat.PFID_R8G8B8 => 0xFF000000 | (uint)data[i * 3 + 2] << 16 | (uint)data[i * 3 + 1] << 8 | data[i * 3],
                        SurfacePixelFormat.PFID_P8 => palette[data[i]],
                        SurfacePixelFormat.PFID_INDEX16 => palette[(int)Short()],
                        SurfacePixelFormat.PFID_A4R4G4B4 => (Short() >> 12) * 17 << 24 | (Short() >> 8 & 15) * 17 << 16 | (Short() >> 4 & 15) * 17 << 8 | (Short() & 15) * 17,
                        SurfacePixelFormat.PFID_R5G6B5 => 0xFF000000 | (Short() >> 11) * 255 / 31 << 16 | (Short() >> 5 & 63) * 255 / 63 << 8 | (Short() & 31) * 255 / 31,
                        SurfacePixelFormat.PFID_A8 => (uint)data[i] << 24 | 0xFFFFFF,
                        _ => throw new NotSupportedException(),
                    };
                }
            }

            return pixels;
        }

        /// <param name="pixels">ARGB</param>
        public static byte[] ToPng(uint[] pixels, int width, int height)
        {
            var raw = new byte[height * (width * 4 + 1)];

            for (int y = 0, at = 0; y < height; y++)
            {
                raw[at++] = 0;

                for (var x = 0; x < width; x++, at += 4)
                    BinaryPrimitives.WriteUInt32BigEndian(raw.AsSpan(at), BitOperations.RotateLeft(pixels[y * width + x], 8));
            }

            using var packed = new MemoryStream();
            using (var zip = new ZLibStream(packed, CompressionLevel.Optimal, true))
                zip.Write(raw);

            var head = new byte[13];
            BinaryPrimitives.WriteInt32BigEndian(head, width);
            BinaryPrimitives.WriteInt32BigEndian(head.AsSpan(4), height);
            (head[8], head[9]) = (8, 6); // 8 bits for each of red, green, blue and alpha

            using var png = new MemoryStream();
            png.Write([0x89, (byte)'P', (byte)'N', (byte)'G', 13, 10, 26, 10]);
            WriteChunk(png, "IHDR"u8, head);
            WriteChunk(png, "IDAT"u8, packed.ToArray());
            WriteChunk(png, "IEND"u8, []);

            return png.ToArray();
        }

        private static void WriteChunk(Stream png, ReadOnlySpan<byte> type, ReadOnlySpan<byte> data)
        {
            var chunk = new byte[data.Length + 12];
            BinaryPrimitives.WriteInt32BigEndian(chunk, data.Length);
            type.CopyTo(chunk.AsSpan(4));
            data.CopyTo(chunk.AsSpan(8));

            var crc = 0xFFFFFFFF;
            foreach (var b in chunk.AsSpan(4, data.Length + 4))
                crc = crcTable[(crc ^ b) & 0xFF] ^ crc >> 8;

            BinaryPrimitives.WriteUInt32BigEndian(chunk.AsSpan(data.Length + 8), ~crc);
            png.Write(chunk);
        }

        private static uint[] MakeCrcTable()
        {
            var table = new uint[256];

            for (uint n = 0; n < 256; n++)
            {
                var c = n;
                for (var k = 0; k < 8; k++)
                    c = (c & 1) != 0 ? 0xEDB88320 ^ c >> 1 : c >> 1;
                table[n] = c;
            }

            return table;
        }
    }
}
