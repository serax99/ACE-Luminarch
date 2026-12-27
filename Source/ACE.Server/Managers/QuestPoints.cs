using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: quest bonus. The list of quests, their steps, and what each step is worth. See Luminarch/QUEST-BONUS.md<para />
    /// It never changes once it is loaded. A new list replaces it as a whole.
    /// </summary>
    public class QuestPoints
    {
        /// <summary>
        /// One thing to do. An account can have it once.
        /// </summary>
        public class Step
        {
            /// <summary>
            /// The name it is recorded with. For a flag of ACE, the name of the flag.
            /// </summary>
            public string Id { get; set; }

            /// <summary>
            /// What players read, if the id doesn't say it
            /// </summary>
            public string Name { get; set; }

            public string Type { get; set; }

            /// <summary>
            /// What it is worth, if that isn't what its type is worth
            /// </summary>
            public int? Points { get; set; }

            /// <summary>
            /// The step that comes from the same action and gives the points for both
            /// </summary>
            public string With { get; set; }

            /// <summary>
            /// If the quest isn't finished without it. Only used by quests that ACE has no flag for when they are finished.
            /// </summary>
            public bool Required { get; set; }

            /// <summary>
            /// Of the steps with the same choice, one is enough to finish the quest
            /// </summary>
            public string Choice { get; set; }

            /// <summary>
            /// Flags with points of their own that the NPC may give for the same item, because they belong to something else
            /// </summary>
            public List<string> Also { get; set; }

            /// <summary>
            /// For a turn-in without a flag: the weenies of the NPC, and of the item
            /// </summary>
            public List<uint> Npcs { get; set; }
            public uint? Item { get; set; }

            /// <summary>
            /// For a turn-in: more items that count as the same one, so that it pays once for all of them
            /// </summary>
            public List<uint> SameItems { get; set; }

            public IEnumerable<uint> GetItems() => Item.HasValue ? (SameItems ?? []).Prepend(Item.Value) : [];

            /// <summary>
            /// For a pickup without a flag: the weenie of the item
            /// </summary>
            public uint? Pickup { get; set; }

            [JsonIgnore]
            public int Worth { get; internal set; }

            [JsonIgnore]
            public Quest Quest { get; internal set; }

            [JsonIgnore]
            public string Title => Name ?? Id;
        }

        public class Quest
        {
            /// <summary>
            /// Empty for the steps that belong to no known quest
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// ACE has no flag for finishing it, so all required steps together finish it
            /// </summary>
            public bool Completion { get; set; }

            public List<Step> Steps { get; set; }

            [JsonIgnore]
            public int CompletionWorth { get; internal set; }

            [JsonIgnore]
            public int Worth => Steps.Sum(s => s.Worth) + CompletionWorth;

            public bool IsFinished(Func<string, bool> has)
            {
                return Completion
                    ? Steps.Where(s => s.Required).GroupBy(s => s.Choice ?? s.Id, StringComparer.OrdinalIgnoreCase).All(choice => choice.Any(s => has(s.Id)))
                    : Steps.Any(s => s.Type == CompletionType && has(s.Id));
            }

            public int Count(Func<string, bool> has, Func<string, bool> isExcluded)
            {
                return Steps.Where(s => s.Worth != 0 && has(s.Id) && !isExcluded(s.Id)).Sum(s => s.Worth) + (Completion && IsFinished(has) ? CompletionWorth : 0);
            }
        }

        private class File
        {
            public Dictionary<string, int> Points { get; set; }
            public List<Quest> Quests { get; set; }
        }

        public const string CompletionType = "completion";

        public const string FileName = "quest-points.json";

        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, // finds spelling mistakes
        };

        private readonly Dictionary<string, Step> steps = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<(uint Npc, uint Item), Step> turnIns = new();
        private readonly Dictionary<uint, Step> pickups = new();

        public IReadOnlyList<Quest> Quests { get; private init; }

        /// <summary>
        /// What each type of step is worth
        /// </summary>
        public IReadOnlyDictionary<string, int> Points { get; private init; }
        public IReadOnlyCollection<Step> Steps => steps.Values;
        public int Total => Quests.Sum(q => q.Worth);

        private QuestPoints() { }

        public Step Find(string id) => steps.GetValueOrDefault(id);
        public Step FindTurnIn(uint npc, uint item) => turnIns.GetValueOrDefault((npc, item));
        public Step FindPickup(uint item) => pickups.GetValueOrDefault(item);

        /// <exception cref="InvalidDataException">Something in the list is wrong. The message says what.</exception>
        public static QuestPoints Parse(string json)
        {
            File file;

            try
            {
                file = JsonSerializer.Deserialize<File>(json, options);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(ex.Message, ex);
            }

            if (file?.Points == null || file.Quests == null)
                throw new InvalidDataException("The list needs \"points\" and \"quests\".");

            if (file.Points.FirstOrDefault(p => p.Value < 0) is { Key: not null } negative)
                throw new InvalidDataException($"The type {negative.Key} has less than 0 points.");

            var list = new QuestPoints { Quests = file.Quests, Points = file.Points };

            foreach (var quest in file.Quests)
            {
                quest.Name ??= "";
                quest.Steps ??= [];

                if (quest.Completion)
                {
                    if (!quest.Steps.Any(s => s.Required))
                        throw new InvalidDataException($"The quest {quest.Name} has \"completion\", but no required step.");
                    if (quest.Steps.Any(s => s.Type == CompletionType))
                        throw new InvalidDataException($"The quest {quest.Name} has \"completion\" and a step of that type. It would pay twice.");

                    quest.CompletionWorth = file.Points.GetValueOrDefault(CompletionType);
                }

                foreach (var step in quest.Steps)
                    list.Add(quest, step, file.Points);
            }

            foreach (var step in list.steps.Values.Where(s => s.With != null))
            {
                if (list.Find(step.With) is not { With: null })
                    throw new InvalidDataException($"The step {step.Id} is paid with {step.With}, which isn't a step that is paid itself.");
            }

            return list;
        }

        private static readonly JsonSerializerOptions plain = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        /// <summary>
        /// The list as a file, with a line for each step, so that a change is easy to see in Git
        /// </summary>
        public static string Write(IReadOnlyDictionary<string, int> points, IEnumerable<Quest> quests)
        {
            static string Value(object value) => value is List<uint> or List<string>
                ? $"[{string.Join(", ", ((System.Collections.IList)value).Cast<object>().Select(Value))}]"
                : JsonSerializer.Serialize(value, plain);

            static string Fields(params (string Name, object Value)[] fields) => string.Join(", ", fields.Where(f => f.Value is not (null or false or System.Collections.ICollection { Count: 0 })).Select(f => $"{Value(f.Name)}: {Value(f.Value)}"));

            var text = new StringBuilder();

            text.Append($"{{\n  \"points\": {{{Fields(points.Select(p => (p.Key, (object)p.Value)).ToArray())}}},\n  \"quests\": [\n");
            text.AppendJoin(",\n", quests.Select(q => $"    {{ {Fields(("name", q.Name), ("completion", q.Completion))}, \"steps\": [\n{string.Join(",\n", q.Steps.Select(s => $"      {{{Fields(("id", s.Id), ("name", s.Name), ("type", s.Type), ("points", s.Points), ("with", s.With), ("required", s.Required), ("choice", s.Choice), ("pickup", s.Pickup), ("npcs", s.Npcs), ("item", s.Item), ("sameItems", s.SameItems), ("also", s.Also))}}}"))}\n    ] }}"));
            text.Append("\n  ]\n}\n");

            return text.ToString();
        }

        private void Add(Quest quest, Step step, Dictionary<string, int> points)
        {
            if (string.IsNullOrWhiteSpace(step.Id) || step.Id.Length > 255)
                throw new InvalidDataException($"A step of the quest {quest.Name} has no id, or one that is too long.");
            if (step.Type == null || !points.TryGetValue(step.Type, out var worth))
                throw new InvalidDataException($"The step {step.Id} has the type {step.Type}, which has no points.");
            if (step.Points < 0)
                throw new InvalidDataException($"The step {step.Id} has less than 0 points.");
            if (!steps.TryAdd(step.Id, step))
                throw new InvalidDataException($"The step {step.Id} is in the list twice.");
            if (step.Npcs is { Count: > 0 } != step.Item.HasValue)
                throw new InvalidDataException($"The step {step.Id} needs both \"npcs\" and \"item\", or neither.");
            if (step.SameItems != null && !step.Item.HasValue)
                throw new InvalidDataException($"The step {step.Id} has \"sameItems\", but no \"item\".");

            step.Quest = quest;
            step.Worth = step.With != null ? 0 : step.Points ?? worth;

            foreach (var npc in step.Npcs ?? [])
            {
                foreach (var item in step.GetItems())
                {
                    if (!turnIns.TryAdd((npc, item), step))
                        throw new InvalidDataException($"The step {step.Id} is the same turn-in as {turnIns[(npc, item)].Id}.");
                }
            }

            if (step.Pickup.HasValue && !pickups.TryAdd(step.Pickup.Value, step))
                throw new InvalidDataException($"The step {step.Id} is the same pickup as {pickups[step.Pickup.Value].Id}.");
        }

        /// <param name="has">If the account has the step</param>
        /// <param name="isExcluded">If an admin has excluded the step</param>
        public long Count(Func<string, bool> has, Func<string, bool> isExcluded)
        {
            return Quests.Sum(q => (long)q.Count(has, isExcluded));
        }

        /// <returns>How many quests are finished. Those that give nothing don't count, and neither do groups of steps, which have no ending</returns>
        public int CountFinished(Func<string, bool> has, Func<string, bool> isExcluded)
        {
            return Quests.Count(q => q.Name != "" && q.IsFinished(has) && q.Count(has, isExcluded) > 0);
        }
    }
}
