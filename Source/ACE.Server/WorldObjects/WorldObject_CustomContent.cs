using ACE.Entity;
using ACE.Entity.Models;
using ACE.Server.Managers;

namespace ACE.Server.WorldObjects
{
    partial class WorldObject
    {
        /// <summary>
        /// Luminarch: custom content. Lets the weenie of a plain object of ours replace parts, colors and textures of its model, as ACE does for creatures.
        /// ACE's own objects stay as they are.
        /// </summary>
        private void AddCustomModelData(ObjDesc objDesc)
        {
            if (WeenieClassId < CustomContent.FirstWeenie || this is Creature)
                return;

            Biota.PropertiesAnimPart.CopyTo(objDesc.AnimPartChanges, BiotaDatabaseLock);
            Biota.PropertiesPalette.CopyTo(objDesc.SubPalettes, BiotaDatabaseLock);
            Biota.PropertiesTextureMap.CopyTo(objDesc.TextureChanges, BiotaDatabaseLock);
        }
    }
}
