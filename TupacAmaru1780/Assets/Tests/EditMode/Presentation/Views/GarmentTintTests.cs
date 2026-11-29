using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Presentation.Views;
using UnityEngine;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Distintivo de profesión (#39; TC-3D-20, parte automática): color por profesión, neutro sin profesión y que solo se escribe la
    /// ranura 2 del cuerpo (la 1, de bando, queda intacta). Lo visual se prueba a mano con TC-3D-20.
    /// </summary>
    public class GarmentTintTests
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object o in _created)
                if (o != null) Object.DestroyImmediate(o);
            _created.Clear();
        }

        private MeshRenderer RendererWithSlots(int slots)
        {
            var go = new GameObject("Cuerpo");
            _created.Add(go);
            var mr = go.AddComponent<MeshRenderer>();
            var materials = new Material[slots];
            for (int i = 0; i < slots; i++)
            {
                materials[i] = new Material(Shader.Find("Hidden/InternalErrorShader"));
                _created.Add(materials[i]);
            }
            mr.sharedMaterials = materials;
            return mr;
        }

        [Test]
        public void ColorFor_ProfesionConColor_DevuelveSuColor()
        {
            var colors = new Dictionary<string, Color> { ["agricultor"] = Color.green };
            Assert.AreEqual(Color.green, GarmentTint.ColorFor("agricultor", colors, Color.gray));
        }

        [Test]
        public void ColorFor_SinProfesion_DevuelveElNeutro()
        {
            var colors = new Dictionary<string, Color> { ["agricultor"] = Color.green };
            Assert.AreEqual(Color.gray, GarmentTint.ColorFor(null, colors, Color.gray));
        }

        [Test]
        public void ColorFor_SinProfesionYNeutroSinEscribir_NoPinta()
        {
            Assert.IsNull(GarmentTint.ColorFor(null, new Dictionary<string, Color>(), new Color(0f, 0f, 0f, 0f)));
        }

        [Test]
        public void Paint_SoloEscribeLaRanura2DelCuerpo()
        {
            MeshRenderer body = RendererWithSlots(3);
            MeshRenderer poncho = RendererWithSlots(1);
            var block = new MaterialPropertyBlock();
            body.GetPropertyBlock(block, 1);
            block.SetColor(BaseColorId, Color.red); // tinte de bando previo en la ranura 1
            body.SetPropertyBlock(block, 1);

            int painted = GarmentTint.Paint(new Renderer[] { body, poncho }, Color.green, new MaterialPropertyBlock());

            Assert.AreEqual(1, painted);
            var read = new MaterialPropertyBlock();
            body.GetPropertyBlock(read, GarmentTint.GarmentSlot);
            Assert.AreEqual(Color.green, read.GetColor(BaseColorId));
            body.GetPropertyBlock(read, 1);
            Assert.AreEqual(Color.red, read.GetColor(BaseColorId));
        }
    }
}
