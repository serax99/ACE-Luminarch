using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Server.Managers;

namespace ACE.Server.Web
{
    /// <summary>
    /// Luminarch: website. All quests with what an account has done of them, for the quest journal. See Luminarch/WEBSITE.md
    /// </summary>
    public record QuestJournal(long Points, int Total, IReadOnlyList<QuestJournal.Quest> Quests)
    {
        /// <param name="Ending">If it can be finished. Groups of small things can't</param>
        /// <param name="Bonus">What finishing it gives, if that is no step of its own</param>
        public record Quest(string Name, int Points, int Worth, bool Ending, bool Finished, int Bonus, IReadOnlyList<Step> Steps);

        /// <param name="Required">If the quest isn't finished without it, or without another one of the same choice</param>
        /// <param name="With">The step that pays for both</param>
        /// <param name="Needs">The level that somebody asks for on the way, 0 if nobody does. Null if it isn't known</param>
        /// <param name="Danger">About the level of the creatures there</param>
        /// <param name="UpTo">The highest level that portals let in, if there is one</param>
        public record Step(string Id, string Name, string Type, int Worth, bool Done, bool Required, string Choice, string With, int? Needs, int? Danger, int? UpTo);

        /// <param name="has">If the account has the step</param>
        /// <param name="isExcluded">If an admin has excluded the step, so that it gives nothing</param>
        /// <param name="levels">How strong a character should be for a step of a quest, if that is known</param>
        public static QuestJournal From(QuestPoints list, Func<string, bool> has, Func<string, bool> isExcluded, Func<string, string, WorldPlacesLoader.StepPlace> levels = null)
        {
            return new QuestJournal(list.Count(has, isExcluded), list.Total, list.Quests.Select(quest => new Quest(
                quest.Name,
                quest.Count(has, isExcluded),
                quest.Worth,
                quest.Completion || quest.Steps.Any(s => s.Type == QuestPoints.CompletionType),
                quest.IsFinished(has),
                quest.CompletionWorth,
                quest.Steps.Select(step => (Step: step, Level: levels?.Invoke(quest.Name, step.Id))).Select(s => ToStep(s.Step, s.Level, has, isExcluded)).ToList())).ToList());
        }

        private static Step ToStep(QuestPoints.Step step, WorldPlacesLoader.StepPlace level, Func<string, bool> has, Func<string, bool> isExcluded)
        {
            return new Step(step.Id, step.Name, step.Type, isExcluded(step.Id) ? 0 : step.Worth, has(step.Id), step.Required, step.Choice, step.With, level?.Known == true || level?.Needs + level?.Danger > 0 ? level.Needs : null, level?.Danger, level?.UpTo is int.MaxValue ? null : level?.UpTo);
        }
    }
}
