using System;

using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    public static class SkillCheck
    {
        public static double GetSkillChance(int skill, int difficulty, float factor = 0.03f)
        {
            var chance = 1.0 - (1.0 / (1.0 + Math.Exp(factor * (skill - difficulty))));

            return Math.Min(1.0, Math.Max(0.0, chance));
        }

        public static double GetSkillChance(uint skill, uint difficulty, float factor = 0.03f)
        {
            return GetSkillChance((int)skill, (int)difficulty, factor);
        }

        /// <summary>
        /// Luminarch: fight skills. The chance to hit, evade and resist. Up to an average skill of <paramref name="percentFrom"/> it is as in the original game,
        /// where 100 points of difference decide everything. Above it, what counts is by how many percent the two skills differ
        /// </summary>
        /// <param name="percentFrom">0 is the original game for all skills</param>
        public static double GetFightChance(uint skill, uint difficulty, long percentFrom)
        {
            var average = ((double)skill + difficulty) / 2;

            return GetSkillChance((int)skill, (int)difficulty, percentFrom > 0 && average > percentFrom ? (float)(0.03 * percentFrom / average) : 0.03f);
        }

        public static double GetFightChance(uint skill, uint difficulty)
        {
            return GetFightChance(skill, difficulty, PropertyManager.GetLong("fight_skill_percent_from").Item);
        }

        public static double GetMagicSkillChance(int skill, int difficulty)
        {
            return GetSkillChance(skill, difficulty, 0.07f);
        }
    }
}
