using System;
using System.Collections.Generic;

using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: codex. See Luminarch/CODEX.md
    partial class Player
    {
        private static readonly TimeSpan codexInterval = TimeSpan.FromMinutes(10);

        private readonly Dictionary<string, DateTime> codexTold = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// If this player doesn't want to read about creatures in the chat
        /// </summary>
        public bool CodexQuiet
        {
            get => GetProperty(PropertyBool.CodexQuiet) ?? false;
            set { if (!value) RemoveProperty(PropertyBool.CodexQuiet); else SetProperty(PropertyBool.CodexQuiet, value); }
        }

        /// <summary>
        /// Called when this player has successfully assessed something. Some plugins assess all that is selected, so that each kind is told only now and then
        /// </summary>
        private void TellAboutCreature(WorldObject target)
        {
            if (CodexQuiet || target is not Creature { Attackable: true } creature || creature is Player or Pet || creature.CreatureType is not { } species || Codex.GetKind(species) == null || string.IsNullOrWhiteSpace(creature.Name))
                return;

            var name = creature.Name.Trim();
            var now = DateTime.UtcNow;

            if (codexTold.TryGetValue(name, out var told) && now - told < codexInterval)
                return;

            var entry = Codex.Get(Character.AccountId, species);
            var known = CreatureStudies.Get(name).Revealed;

            if (entry.Kills == 0 && !known)
                return;

            codexTold[name] = now;

            Session.Network.EnqueueSend(new GameMessageSystemChat($"Codex: {name}. {(known ? $"{Codex.DescribeDamages(Codex.GetDamages(creature))} " : "")}{Codex.Describe(entry)}.", ChatMessageType.Broadcast));
        }
    }
}
