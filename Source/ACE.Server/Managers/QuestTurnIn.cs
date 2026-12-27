using System;
using System.Collections.Generic;
using System.Linq;

using ACE.Database;
using ACE.Entity.Enum;
using ACE.Entity.Models;
using ACE.Server.WorldObjects;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: quest bonus. An item that a player just gave to an NPC, which gives points once the NPC rewards the player for it.
    /// An NPC may also take the item and only say that it is too early.
    /// </summary>
    public class QuestTurnIn
    {
        private readonly Player player;
        private readonly QuestPoints.Step step;
        private readonly uint item;

        private bool taken;
        private bool rewarded;

        public QuestTurnIn(Player player, QuestPoints.Step step, uint item, bool taken)
        {
            this.player = player;
            this.step = step;
            this.item = item;
            this.taken = taken;
        }

        /// <summary>
        /// Called when an NPC gets an item, before it answers. An NPC answers one player at a time.
        /// </summary>
        /// <param name="taken">False if the NPC only looks at the item. It may take it as a part of its answer.</param>
        public static void Start(WorldObject npc, Player player, WorldObject item, bool taken = true)
        {
            Achievements.Gave(player, npc, item);

            var step = QuestBonus.List?.FindTurnIn(npc.WeenieClassId, item.WeenieClassId);

            npc.EmoteManager.QuestTurnIn = step != null ? new QuestTurnIn(player, step, item.WeenieClassId, taken) : null;
        }

        /// <summary>
        /// Called for everything the NPC does, before it does it
        /// </summary>
        /// <returns>What the NPC is still to be watched for</returns>
        public QuestTurnIn OnEmote(PropertiesEmote set, PropertiesEmoteAction emote, WorldObject target)
        {
            // it was used, or saw something, so this no longer is the answer to the item
            if (IsStart(set.Category) && set.Category is not (EmoteCategory.Give or EmoteCategory.Refuse))
                return null;

            if (target != player || !IsDone(emote))
                return this;

            QuestBonus.Record(player, step);
            return null;
        }

        /// <summary>
        /// If the NPC has both taken the item and given a reward, in any order
        /// </summary>
        public bool IsDone(PropertiesEmoteAction emote)
        {
            taken |= (EmoteType)emote.Type == EmoteType.TakeItems && emote.WeenieClassId == item;
            rewarded |= IsReward(emote, item);

            return taken && rewarded;
        }

        /// <summary>
        /// If something from outside starts this set, and not another set of the same NPC
        /// </summary>
        private static bool IsStart(EmoteCategory category)
        {
            return category is not (EmoteCategory.QuestSuccess or EmoteCategory.QuestFailure or EmoteCategory.TestSuccess or EmoteCategory.TestFailure or EmoteCategory.TestNoQuality
                or EmoteCategory.EventSuccess or EmoteCategory.EventFailure or EmoteCategory.QuestNoFellow or EmoteCategory.TestNoFellow or EmoteCategory.GotoSet
                or EmoteCategory.NumFellowsSuccess or EmoteCategory.NumFellowsFailure or EmoteCategory.NumCharacterTitlesSuccess or EmoteCategory.NumCharacterTitlesFailure);
        }

        public static bool IsReward(PropertiesEmoteAction emote, uint item)
        {
            return (EmoteType)emote.Type switch
            {
                EmoteType.AwardXP => (emote.Amount64 ?? emote.Amount ?? 0) > 0, // less than 0 takes it
                EmoteType.AwardNoShareXP or EmoteType.AwardLevelProportionalXP or EmoteType.AwardLuminance or EmoteType.AwardSkillXP or EmoteType.AwardSkillPoints
                    or EmoteType.AwardLevelProportionalSkillXP or EmoteType.AwardTrainingCredits or EmoteType.AddCharacterTitle => true,
                EmoteType.Give => emote.WeenieClassId != item, // or it gives the item back
                _ => false,
            };
        }

        /// <summary>
        /// The flags that an NPC can give for an item
        /// </summary>
        public static HashSet<string> GetFlags(IEnumerable<PropertiesEmote> sets, uint item)
        {
            var all = sets.ToList();
            var flags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var open = new Queue<PropertiesEmote>(all.Where(s => s.Category is (EmoteCategory.Give or EmoteCategory.Refuse) && s.WeenieClassId == item));
            var seen = open.ToHashSet();

            while (open.TryDequeue(out var set))
            {
                foreach (var emote in set.PropertiesEmoteAction.Where(e => !string.IsNullOrEmpty(e.Message)))
                {
                    if ((EmoteType)emote.Type is EmoteType.StampQuest or EmoteType.UpdateQuest or EmoteType.IncrementQuest or EmoteType.SetQuestCompletions or EmoteType.SetQuestBitsOn)
                        flags.Add(QuestManager.GetQuestName(emote.Message));

                    foreach (var next in all.Where(s => !IsStart(s.Category) && emote.Message.Equals(s.Quest, StringComparison.OrdinalIgnoreCase)))
                    {
                        if (seen.Add(next))
                            open.Enqueue(next);
                    }
                }
            }

            return flags;
        }

        /// <summary>
        /// Compares the list with ACE's world: finds turn-ins that would pay twice, or never
        /// </summary>
        public static List<string> Check(QuestPoints list)
        {
            var problems = new List<string>();

            foreach (var step in list.Steps.Where(s => s.Item.HasValue))
            {
                foreach (var (npc, item) in step.Npcs.SelectMany(npc => step.GetItems().Select(item => (npc, item))))
                {
                    var sets = DatabaseManager.World.GetCachedWeenie(npc)?.PropertiesEmote;

                    if (sets == null || !sets.Any(s => s.Category is (EmoteCategory.Give or EmoteCategory.Refuse) && s.WeenieClassId == item))
                    {
                        problems.Add($"{step.Id}: the NPC {npc} doesn't take the item {item}, so nobody can get it.");
                        continue;
                    }

                    foreach (var flag in GetFlags(sets, item).Where(f => list.Find(f) is { Worth: > 0 } other && other != step && step.Also?.Contains(f, StringComparer.OrdinalIgnoreCase) != true))
                        problems.Add($"{step.Id}: the NPC {npc} also gives the flag {flag}, which has points. Take one of them off the list.");
                }
            }

            foreach (var step in list.Steps.Where(s => s.Pickup.HasValue))
            {
                var weenie = DatabaseManager.World.GetCachedWeenie(step.Pickup.Value);

                if (weenie == null)
                    problems.Add($"{step.Id}: there is no item {step.Pickup}.");
                else if (weenie.PropertiesString != null && weenie.PropertiesString.TryGetValue(ACE.Entity.Enum.Properties.PropertyString.Quest, out var flag)
                    && list.Find(QuestManager.GetQuestName(flag)) is { Worth: > 0 } other && other != step)
                    problems.Add($"{step.Id}: the item also gives the flag {flag}, which has points. Take one of them off the list.");
            }

            return problems;
        }
    }
}
