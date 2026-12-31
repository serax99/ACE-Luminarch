using System;
using System.Collections.Generic;

using ACE.Entity.Enum;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: slayer stones. A core sets the tier, and essences the kind of creature. See Luminarch/SLAYER-STONES.md
    /// </summary>
    public static class SlayerStones
    {
        public const int HighestTier = 10;

        private const uint FirstEssence = 4_500_400, FirstCore = 4_500_410, FirstStone = 4_500_500;

        /// <summary>
        /// The number of a kind is part of the numbers of its items, so never change the order. New ones go at the end, up to 9
        /// </summary>
        public static readonly IReadOnlyList<CreatureType> Kinds =
            [CreatureType.Lugian, CreatureType.Tusker, CreatureType.Virindi, CreatureType.Drudge, CreatureType.Banderling, CreatureType.Mosswart, CreatureType.Sclavus];

        public static uint GetEssence(CreatureType kind) => FirstEssence + GetNumber(kind);

        public static uint GetCore(int tier) => FirstCore + (uint)CheckTier(tier);

        public static uint GetStone(int tier, CreatureType kind) => FirstStone + (uint)CheckTier(tier) * 10 + GetNumber(kind);

        public static CreatureType? FromEssence(uint weenieClassId) => weenieClassId > FirstEssence && weenieClassId <= FirstEssence + Kinds.Count ? Kinds[(int)(weenieClassId - FirstEssence) - 1] : null;

        /// <returns>The tier, or null if this isn't a core</returns>
        public static int? FromCore(uint weenieClassId) => weenieClassId > FirstCore && weenieClassId <= FirstCore + HighestTier ? (int)(weenieClassId - FirstCore) : null;

        public static (int Tier, CreatureType Kind)? FromStone(uint weenieClassId)
        {
            if (weenieClassId < FirstStone + 10 || weenieClassId >= FirstStone + HighestTier * 10 + 10)
                return null;

            var number = (int)(weenieClassId - FirstStone);

            return number % 10 >= 1 && number % 10 <= Kinds.Count ? (number / 10, Kinds[number % 10 - 1]) : null;
        }

        public static bool IsPart(uint weenieClassId) => FromEssence(weenieClassId) != null || FromCore(weenieClassId) != null;

        /// <summary>
        /// How many essences a stone takes. It is also how many a boss gives, so a higher one is worth more
        /// </summary>
        public static int GetEssences(int tier) => CheckTier(tier);

        /// <summary>
        /// Players can have the essences of each boss once in the time that this quest has
        /// </summary>
        public static string GetBossQuest(int tier, CreatureType kind) => $"LumBoss{kind}{CheckTier(tier):00}";

        /// <summary>
        /// What stands in the way of using a stone on a weapon
        /// </summary>
        /// <param name="slayer">What the weapon is good against now</param>
        /// <param name="stoneTier">The tier of the stone that did that. null if it wasn't one of ours</param>
        public static StoneUse CheckWeapon(CreatureType? slayer, int? stoneTier, int tier, CreatureType kind)
        {
            if (slayer is null or CreatureType.Invalid)
                return StoneUse.New;

            if (stoneTier == null)
                return StoneUse.HasItsOwn;

            if (slayer != kind)
                return StoneUse.ReplacesOther;

            return stoneTier < tier ? StoneUse.Upgrade : StoneUse.NotBetter;
        }

        private static uint GetNumber(CreatureType kind)
        {
            for (var i = 0; i < Kinds.Count; i++)
            {
                if (Kinds[i] == kind)
                    return (uint)i + 1;
            }

            throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
        }

        private static int CheckTier(int tier) => tier is >= 1 and <= HighestTier ? tier : throw new ArgumentOutOfRangeException(nameof(tier), tier, null);
    }

    public enum StoneUse
    {
        New,
        Upgrade,

        /// <summary>
        /// The weapon loses what it had against another kind of creature
        /// </summary>
        ReplacesOther,

        /// <summary>
        /// The weapon has as good a stone, or a better one
        /// </summary>
        NotBetter,

        /// <summary>
        /// The weapon came with a slayer property, or has it from a stone of the original game
        /// </summary>
        HasItsOwn
    }
}
