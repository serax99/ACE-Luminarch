using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Logging;

using ACE.Common.Logging;
using ACE.Database;
using ACE.Entity.Enum;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: enlightenment. See Luminarch/ENLIGHTENMENT.md
    /// </summary>
    public static class EnlightenmentStages
    {
        private static readonly ILogger log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private static volatile List<EnlightenmentStage> stages;

        /// <returns>All stages in order, or an empty list if they can't be read at the moment</returns>
        public static IReadOnlyList<EnlightenmentStage> GetAll()
        {
            try
            {
                return stages ??= EnlightenmentDatabase.GetStages();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Could not read the stages of enlightenment");
                return [];
            }
        }

        public static void Save(EnlightenmentStage stage)
        {
            EnlightenmentDatabase.SaveStage(stage);
            stages = null;
        }

        public static void Remove(int first)
        {
            EnlightenmentDatabase.RemoveStage(first);
            stages = null;
        }

        /// <summary>
        /// Changes one stage, and with it those after it that had the same until now
        /// </summary>
        /// <param name="get">What is changed</param>
        /// <returns>The stages to save</returns>
        public static List<EnlightenmentStage> Change<T>(IReadOnlyList<EnlightenmentStage> stages, int first, Func<EnlightenmentStage, T> get, Func<EnlightenmentStage, EnlightenmentStage> change)
        {
            var before = Find(stages, first) ?? stages[0];
            var later = stages.Where(s => s.First > first).TakeWhile(s => EqualityComparer<T>.Default.Equals(get(s), get(before)));

            return later.Prepend(before with { First = first }).Select(change).ToList();
        }

        /// <returns>The stage an enlightenment belongs to, or null if there is none</returns>
        public static EnlightenmentStage Find(IReadOnlyList<EnlightenmentStage> stages, int enlightenment) => stages.LastOrDefault(s => s.First <= enlightenment);

        /// <returns>Whether ACE's own enlightenment is behind using it, as with the Font of Enlightenment and Rebirth</returns>
        public static bool IsFont(WorldObject item) => item.Biota.PropertiesEmote?.Any(e => e.PropertiesEmoteAction.Any(a => a.Type == (uint)EmoteType.Enlightenment)) == true;

        /// <summary>
        /// Returns the damage rating from enlightenments: 1 for each of the first 10, for every 2 up to 20, for every 5 up to 50, and for every 10 after that
        /// </summary>
        public static int GetDamageRating(int enlightenment)
        {
            return Math.Clamp(enlightenment, 0, 10) + Math.Clamp(enlightenment - 10, 0, 10) / 2 + Math.Clamp(enlightenment - 20, 0, 30) / 5 + Math.Max(enlightenment - 50, 0) / 10;
        }

        public static string Ordinal(int number)
        {
            var ending = (number % 100) is >= 11 and <= 13 ? "th" : (number % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" };

            return $"{number:N0}{ending}";
        }
    }
}
