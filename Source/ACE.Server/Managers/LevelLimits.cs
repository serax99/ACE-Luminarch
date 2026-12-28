using System;
using System.Collections.Generic;
using System.Linq;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: level limits. NPCs and gates that refuse players above a level, which would lock them out of quests. See Luminarch/LEVELS.md<para />
    /// Many others also ask for a highest level, but only to choose between the versions of a quest. They have to stay as they are.
    /// </summary>
    public static class LevelLimits
    {
        /// <summary>
        /// With a name after the number, only the question of that name, as others of the same NPC find out who is too weak
        /// </summary>
        public const string DefaultNpcs = "5020,26558,26562,27161-27163,27938,27939:CorridorPass,27950,27951,28422,28423,29039,29040,29094,30462:MidCheck,30464:HighCheck,30779-30791,33875,33876,33913,33914,88247";

        public record struct Entry(uint From, uint To, string Question);

        private static Tuple<string, List<Entry>> known;

        /// <returns>The highest level that passes a question of an NPC</returns>
        public static int GetHighestAllowed(int? max, uint npc, string question)
        {
            var text = PropertyManager.GetString("npc_no_max_level").Item;
            var current = known;

            if (current == null || current.Item1 != text)
                known = current = Tuple.Create(text, Parse(text));

            return IsIgnored(current.Item2, npc, question) ? int.MaxValue : LevelCap.GetHighestAllowed(max);
        }

        public static bool IsIgnored(List<Entry> entries, uint npc, string question)
        {
            return entries.Any(e => npc >= e.From && npc <= e.To && (e.Question == null || e.Question.Equals(question, StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>
        /// Reads numbers and ranges, such as 5,10-12,20:MidCheck. What isn't one is left out
        /// </summary>
        public static List<Entry> Parse(string text)
        {
            var entries = new List<Entry>();

            foreach (var part in (text ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var halves = part.Split(':', 2);
                var ends = halves[0].Split('-');

                if (ends.Length <= 2 && uint.TryParse(ends[0], out var from) && uint.TryParse(ends[^1], out var to) && from <= to)
                    entries.Add(new(from, to, halves.Length == 2 ? halves[1] : null));
            }

            return entries;
        }
    }
}
