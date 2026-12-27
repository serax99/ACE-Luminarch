using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Entity.Actions;
using ACE.Server.Managers;
using ACE.Server.Network.GameEvent.Events;
using ACE.Server.Network.GameMessages.Messages;
using ACE.Server.Network.Structure;

namespace ACE.Server.WorldObjects
{
    // Luminarch: buff bot. See Luminarch/BUFF-BOT.md
    partial class Creature
    {
        private const float BuffBotRange = 20.0f;

        /// <summary>
        /// Called when somebody uses a creature
        /// </summary>
        private void UseBuffBot(Player player)
        {
            if (GetProperty(PropertyBool.BuffBot) != true || !player.TryStartBuffBot())
                return;

            var castTime = PreCastMotion(player);

            var chain = new ActionChain();
            chain.AddDelaySeconds(castTime > 0 ? castTime : 1.0f);
            chain.AddAction(this, () =>
            {
                PostCastMotion();

                if (player.Session != null && !player.IsDead && !player.Teleporting && player.CurrentLandblock != null && Location.Variation == player.Location.Variation && GetCylinderDistance(player) <= BuffBotRange)
                    player.ReceiveBuffs(this);
            });
            chain.EnqueueChain();
        }
    }

    partial class Player
    {
        private const int LowestBuffLevel = 4;

        private static readonly TimeSpan buffBotDelay = TimeSpan.FromSeconds(5);

        private DateTime nextBuffBot;

        private record BuffBotSpell(Spell Spell, bool IsBane);

        /// <summary>
        /// The spells of each level, which are always the same
        /// </summary>
        private static readonly ConcurrentDictionary<int, List<BuffBotSpell>> buffBotSpells = new();

        /// <returns>False if the player asked a moment ago</returns>
        public bool TryStartBuffBot()
        {
            if (DateTime.UtcNow < nextBuffBot)
                return false;

            nextBuffBot = DateTime.UtcNow + buffBotDelay;
            return true;
        }

        /// <summary>
        /// The level of the spells for a character, from 4 to 7
        /// </summary>
        /// <param name="needed">The character levels for the spell levels 5, 6 and 7</param>
        public static int GetBuffLevel(int level, params ReadOnlySpan<long> needed)
        {
            var result = LowestBuffLevel;

            for (var i = 0; i < needed.Length; i++)
            {
                if (level >= needed[i])
                    result = LowestBuffLevel + 1 + i;
            }

            return result;
        }

        /// <summary>
        /// The same spells as ACE's command /buff for admins
        /// </summary>
        private static List<BuffBotSpell> GetBuffBotSpells(int spellLevel) => buffBotSpells.GetOrAdd(spellLevel, _ =>
        {
            var result = new List<BuffBotSpell>();

            foreach (var name in Buffs)
            {
                var isBane = name.StartsWith('@');

                // some only exist as a spell for oneself
                foreach (var suffix in isBane ? new[] { "" } : ["Other", "Self"])
                {
                    if (!Enum.TryParse<SpellId>(name.TrimStart('@') + suffix + spellLevel, out var id))
                        continue;

                    var spell = new Spell(id);

                    if (spell.NotFound)
                        continue;

                    result.Add(new BuffBotSpell(spell, isBane));
                    break;
                }
            }

            return result;
        });

        /// <summary>
        /// Skills that the character can't use would only fill the list of active spells
        /// </summary>
        private bool CanUseBuff(Spell spell)
        {
            return !spell.StatModType.HasFlag(EnchantmentTypeFlags.Skill) || GetCreatureSkill((Skill)spell.StatModKey, false)?.IsUsable == true;
        }

        public void ReceiveBuffs(Creature caster)
        {
            var needed = new[] { "buffbot_level_5", "buffbot_level_6", "buffbot_level_7" }.Select(k => PropertyManager.GetLong(k).Item).ToArray();
            var spellLevel = GetBuffLevel(Level ?? 1, needed);
            var spells = GetBuffBotSpells(spellLevel);

            if (spells.Count == 0)
                return;

            var forPlayer = spells.Where(s => !s.IsBane && CanUseBuff(s.Spell)).Select(s => s.Spell).ToList();

            foreach (var spell in forPlayer)
            {
                var added = EnchantmentManager.Add(spell, caster, null);

                Session.Network.EnqueueSend(new GameEventMagicUpdateEnchantment(Session, new Enchantment(this, added.Enchantment)));
                HandleSpellHooks(spell);
            }

            // each effect once, or there would be dozens at the same time
            foreach (var effect in forPlayer.Select(s => s.TargetEffect).Distinct())
                EnqueueBroadcast(new GameMessageScript(Guid, effect, 1.0f));

            foreach (var item in EquippedObjects.Values.Where(i => (i.WeenieType == WeenieType.Clothing || i.IsShield) && i.IsEnchantable))
            {
                foreach (var bane in spells.Where(s => s.IsBane))
                    item.EnchantmentManager.Add(bane.Spell, caster, null);
            }

            var message = $"{caster.Name} casts enchantments of level {ToRoman(spellLevel)} on you and what you wear. They last {spells.Min(s => s.Spell.Duration) / 60:N0} minutes.";
            var next = needed.Skip(spellLevel - LowestBuffLevel).Where(l => l > (Level ?? 1)).DefaultIfEmpty(0).Min();

            if (next > 0)
                message += $" Stronger ones are waiting for you at level {next:N0}.";

            Session.Network.EnqueueSend(new GameMessageSystemChat(message, ChatMessageType.Magic));
        }

        private static string ToRoman(int spellLevel) => spellLevel switch { 4 => "IV", 5 => "V", 6 => "VI", _ => "VII" };
    }
}
