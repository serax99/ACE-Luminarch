using System;
using System.Collections.Generic;

using ACE.DatLoader;
using ACE.Entity.Enum;
using ACE.Entity.Enum.Properties;
using ACE.Server.Managers;
using ACE.Server.Network.GameMessages.Messages;

namespace ACE.Server.WorldObjects
{
    // Luminarch: attributes. See Luminarch/ATTRIBUTES.md
    partial class Player
    {
        public uint GetAttributeBase(PropertyAttribute attribute) => Attributes[attribute].Base;

        public uint GetVitalBase(PropertyAttribute2nd vital) => Vitals[vital].Base;

        /// <returns>The experience to raise the attribute by an amount of ranks, or null if it can't be raised that far</returns>
        public Int128? GetAttributePrice(PropertyAttribute attribute, int amount)
        {
            var stat = Attributes[attribute];

            return GetRankPrice(DatManager.PortalDat.XpTable.AttributeXpList, stat.Ranks, stat.ExperienceSpent, amount, "attribute_xp_growth");
        }

        /// <returns>The experience to raise the vital by an amount of ranks, or null if it can't be raised that far</returns>
        public Int128? GetVitalPrice(PropertyAttribute2nd vital, int amount)
        {
            var stat = Vitals[vital];

            return GetRankPrice(DatManager.PortalDat.XpTable.VitalXpList, stat.Ranks, stat.ExperienceSpent, amount, "vital_xp_growth");
        }

        private static Int128? GetRankPrice(List<uint> table, uint rank, uint spent, int amount, string growth)
        {
            return AttributeRanks.GetPrice(table, rank, spent, amount, PropertyManager.GetDouble(growth).Item, PropertyManager.GetLong("attribute_max_rank").Item);
        }

        /// <returns>FALSE if the character can't pay for it, or can't raise it that far</returns>
        public bool BuyAttributeRanks(PropertyAttribute attribute, int amount)
        {
            if (GetAttributePrice(attribute, amount) is not Int128 price || !SpendFullExperience(price))
                return false;

            var stat = Attributes[attribute];
            var table = DatManager.PortalDat.XpTable.AttributeXpList;

            stat.Ranks += (uint)amount;
            stat.ExperienceSpent = table[(int)Math.Min(stat.Ranks, table.Count - 1)];

            // the same updates as in HandleActionRaiseAttribute
            Session.Network.EnqueueSend(new GameMessagePrivateUpdateAttribute(this, stat), new GameMessageSound(Guid, Sound.RaiseTrait));

            if (attribute == PropertyAttribute.Endurance)
                Session.Network.EnqueueSend(new GameMessagePrivateUpdateVital(this, Health));
            else if (attribute == PropertyAttribute.Self)
                Session.Network.EnqueueSend(new GameMessagePrivateUpdateVital(this, Mana));

            if ((attribute == PropertyAttribute.Strength || attribute == PropertyAttribute.Quickness) && PropertyManager.GetBool("runrate_add_hooks").Item)
                HandleRunRateUpdate();

            return true;
        }

        /// <returns>FALSE if the character can't pay for it, or can't raise it that far</returns>
        public bool BuyVitalRanks(PropertyAttribute2nd vital, int amount)
        {
            if (GetVitalPrice(vital, amount) is not Int128 price || !SpendFullExperience(price))
                return false;

            var stat = Vitals[vital];
            var table = DatManager.PortalDat.XpTable.VitalXpList;

            stat.Ranks += (uint)amount;
            stat.ExperienceSpent = table[(int)Math.Min(stat.Ranks, table.Count - 1)];

            Session.Network.EnqueueSend(new GameMessagePrivateUpdateVital(this, stat), new GameMessageSound(Guid, Sound.RaiseTrait));

            if (Fellowship != null)
                FellowVitalUpdate = true;

            return true;
        }
    }
}
