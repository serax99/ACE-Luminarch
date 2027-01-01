using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity;
using ACE.Entity.Models;
using ACE.Server.Managers;

namespace ACE.Server.Tests.Luminarch
{
    [TestClass]
    public class NetherLookTests
    {
        private const uint Flamberge = 33559305, Bow = 33559028, Tips = 83895599;

        private static ObjDesc Apply(uint setup, params uint[] textures)
        {
            var objDesc = new ObjDesc();
            objDesc.SubPalettes.Add(new PropertiesPalette { SubPaletteId = 1, Offset = 0, Length = 8 });
            NetherLook.Apply(objDesc, setup, 5, textures);

            return objDesc;
        }

        [TestMethod]
        [DataRow(Flamberge)]
        [DataRow(33554533u)] // Long Sword, with different palettes for blade and grip
        public void ThePalettesCoverAllColorsOnce(uint setup)
        {
            var covered = Apply(setup).SubPalettes.SelectMany(p => Enumerable.Range(p.Offset, p.Length)).ToList();

            CollectionAssert.AreEqual(Enumerable.Range(0, 256).ToList(), covered);
        }

        [TestMethod]
        public void ABowLosesItsGlowAndItsOrangeTips()
        {
            var objDesc = Apply(Bow, 7, Tips, Tips);

            Assert.AreNotEqual(Bow, NetherLook.GetShownSetup(Bow));
            Assert.AreEqual(5u, objDesc.AnimPartChanges.Single().AnimationId);
            Assert.AreEqual(Tips, objDesc.TextureChanges.Single().OldTexture);
        }

        [TestMethod]
        public void ASwordKeepsItsModel()
        {
            Assert.AreEqual(Flamberge, NetherLook.GetShownSetup(Flamberge));
            Assert.AreEqual(0, Apply(Flamberge, 7).AnimPartChanges.Count);
            Assert.AreEqual(0, Apply(Flamberge, 7).TextureChanges.Count);
        }

        [TestMethod]
        public void OtherModelsStayAsTheyAre()
        {
            Assert.IsFalse(NetherLook.Has(123));
            Assert.AreEqual(1u, Apply(123, Tips).SubPalettes.Single().SubPaletteId);
            Assert.AreEqual(0, Apply(123, Tips).TextureChanges.Count);
        }
    }
}
