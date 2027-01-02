using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Entity;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: leech. Weapons that give back some of their damage as health. See Luminarch/TINKERING.md
    partial class Player
    {
        private const double SecondsBetweenLeechMessages = 5;

        private readonly LeechLimit leechLimit = new();
        private double lastLeechMessage;
        private int leechedSinceMessage;

        /// <summary>
        /// Called when this player has hurt something
        /// </summary>
        /// <param name="weapon">What did it. null for a spell or damage over time, which count for what the player holds</param>
        /// <param name="damage">The health that the target really lost</param>
        public void LeechFrom(Creature target, WorldObject weapon, double damage)
        {
            if (damage <= 0 || target is Player || IsDead)
                return;

            weapon ??= GetEquippedWand() ?? GetEquippedWeapon();

            if (weapon?.HasLeech != true)
                return;

            var strength = Leech.GetStrength(GetCreatureSkill(Skill.Healing).AdvancementClass, PropertyManager.GetDouble("leech_untrained").Item, PropertyManager.GetDouble("leech_specialized").Item);
            var share = GetLeechShare(weapon) * strength;
            var perSecond = PropertyManager.GetDouble("leech_health_per_second").Item * strength * Health.MaxValue;
            var now = Timers.RunningTime;

            var health = leechLimit.Take(now, damage, share, perSecond, Health.Missing);

            if (health <= 0)
                return;

            health = UpdateVitalDelta(Health, health);

            if (health <= 0)
                return;

            DamageHistory.OnHeal((uint)health);

            leechedSinceMessage += health;

            // fast weapons would fill the chat
            if (now - lastLeechMessage < SecondsBetweenLeechMessages)
                return;

            Session.Network.EnqueueSend(new GameMessageSystemChat($"Your {weapon.NameWithMaterial} leeches {leechedSinceMessage:N0} health.", ChatMessageType.Combat));

            lastLeechMessage = now;
            leechedSinceMessage = 0;
        }

        /// <summary>
        /// Spells do less damage than weapons, and Void the least, so they give back more of it. The limit is the same for all
        /// </summary>
        private static double GetLeechShare(WorldObject weapon) => PropertyManager.GetDouble("leech_share").Item * (weapon is Caster ? PropertyManager.GetDouble("leech_magic").Item : 1);

        /// <returns>What to show about a weapon with leech, or null if it has none</returns>
        public static string DescribeLeech(WorldObject weapon)
        {
            if (!weapon.HasLeech)
                return null;

            var share = GetLeechShare(weapon) * 100;
            var most = PropertyManager.GetDouble("leech_health_per_second").Item * 100;

            string Describe(SkillAdvancementClass healing)
            {
                var strength = Leech.GetStrength(healing, PropertyManager.GetDouble("leech_untrained").Item, PropertyManager.GetDouble("leech_specialized").Item);

                return $"{share * strength:0.##} percent, up to {most * strength:0.##} percent of your health each second";
            }

            return "Leech: damage to monsters heals you. How much depends on your Healing skill:\n"
                + $"Untrained: {Describe(SkillAdvancementClass.Untrained)}\nTrained: {Describe(SkillAdvancementClass.Trained)}\nSpecialized: {Describe(SkillAdvancementClass.Specialized)}";
        }
    }

    partial class WorldObject
    {
        // Luminarch: leech
        public bool HasLeech => GetProperty(PropertyInt.Leech) > 0;
    }
}
