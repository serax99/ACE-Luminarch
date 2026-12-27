using System;
using System.Globalization;

using ACE.Entity;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    /// <summary>
    /// Luminarch: marketplace. Lets /marketplace lead to a place of our own, which can be in a variation. See Luminarch/CUSTOM-CONTENT.md
    /// </summary>
    partial class Player
    {
        public const string MarketplaceSetting = "marketplace_location";

        private static Position GetMarketplace() => ParseMarketplace(PropertyManager.GetString(MarketplaceSetting).Item) ?? MarketplaceDrop;

        /// <summary>
        /// The cell, the position, the rotation (W, X, Y, Z) and the variation, with spaces between them
        /// </summary>
        public static string FormatMarketplace(Position position)
        {
            return FormattableString.Invariant($"0x{position.Cell:X8} {position.PositionX:R} {position.PositionY:R} {position.PositionZ:R} {position.RotationW:R} {position.RotationX:R} {position.RotationY:R} {position.RotationZ:R} {position.VariationOrNormal}");
        }

        /// <returns>null if the text isn't a position. Then ACE's marketplace is used</returns>
        public static Position ParseMarketplace(string text)
        {
            var parts = (text ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 9 || !parts[0].StartsWith("0x") || !uint.TryParse(parts[0][2..], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var cell) || (cell & 0xFFFF) == 0
                || !int.TryParse(parts[8], NumberStyles.None, CultureInfo.InvariantCulture, out var variation))
                return null;

            var n = new float[7];

            for (var i = 0; i < n.Length; i++)
            {
                if (!float.TryParse(parts[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out n[i]) || !float.IsFinite(n[i]))
                    return null;
            }

            return new Position(cell, n[0], n[1], n[2], n[4], n[5], n[6], n[3]) { Variation = variation };
        }
    }
}
