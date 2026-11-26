using System;
using NUnit.Framework;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Tests.EditMode
{
    // TC-3D-13: variante y rotación deterministas por coordenada.
    public class TileVisualHashTests
    {
        // Valores calculados aparte con una implementación independiente de SplitMix64 (Python):
        // fijan el resultado para que no cambie entre ejecuciones ni entre PCs.
        [TestCase(0, 0, TileVisualHash.StreamVariant, 0x6E789E6AA1B965F4UL)]
        [TestCase(1, 0, TileVisualHash.StreamVariant, 0xFB5D8D4532FD49D8UL)]
        [TestCase(0, 1, TileVisualHash.StreamVariant, 0xBFA4E094C6A0A686UL)]
        [TestCase(-3, 7, TileVisualHash.StreamRotation, 0x27D225EDA7361D15UL)]
        [TestCase(29, 14, TileVisualHash.StreamVariant, 0x9F5FFA9007D07948UL)]
        [TestCase(5, 5, TileVisualHash.StreamTreeCount, 0x330ECC0663098CA2UL)]
        public void Mix_ValoresConocidos_SonLosMismosSiempre(int q, int r, int stream, ulong esperado)
        {
            Assert.AreEqual(esperado, TileVisualHash.Mix(q, r, stream));
        }

        [Test]
        public void Pick_MismaCasillaDosVeces_DaLoMismo()
        {
            var coord = new HexCoord(11, -4);
            Assert.AreEqual(
                TileVisualHash.Pick(coord, 3, TileVisualHash.StreamVariant),
                TileVisualHash.Pick(coord, 3, TileVisualHash.StreamVariant));
        }

        [Test]
        public void Pick_ListaDeUnElemento_SiempreDaCero()
        {
            // Cambiar la lista de variantes a 1 elemento no requiere código.
            for (int q = -10; q <= 10; q++)
            for (int r = -10; r <= 10; r++)
                Assert.AreEqual(0, TileVisualHash.Pick(new HexCoord(q, r), 1, TileVisualHash.StreamVariant));
        }

        [Test]
        public void Pick_SiempreDentroDelRango()
        {
            for (int q = -20; q <= 20; q++)
            for (int r = -20; r <= 20; r++)
            {
                int variant = TileVisualHash.Pick(new HexCoord(q, r), 3, TileVisualHash.StreamVariant);
                int rotation = TileVisualHash.Pick(new HexCoord(q, r), 6, TileVisualHash.StreamRotation);
                Assert.That(variant, Is.InRange(0, 2));
                Assert.That(rotation, Is.InRange(0, 5));
            }
        }

        [Test]
        public void Pick_ConteoNoPositivo_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => TileVisualHash.Pick(HexCoord.Zero, 0, TileVisualHash.StreamVariant));
        }

        [Test]
        public void StreamsDeRecurso_NoSeSolapanConLosDeDetallesNiCamino() // #49
        {
            // Cada anclaje anchor_decor_01…05 suma su número al stream base: los rangos no deben compartir ningún valor.
            int[] bases =
            {
                TileVisualHash.StreamDecorBase, TileVisualHash.StreamDecorYawBase, TileVisualHash.StreamRoadRayBase,
                TileVisualHash.StreamResourcePropBase, TileVisualHash.StreamResourceYawBase
            };
            var used = new System.Collections.Generic.HashSet<int>
            {
                TileVisualHash.StreamVariant, TileVisualHash.StreamRotation, TileVisualHash.StreamTreeCount,
                TileVisualHash.StreamRoadCenter
            };
            for (int i = 1; i <= 4; i++) Assert.IsTrue(used.Add(TileVisualHash.StreamTreeSpeciesBase + i));
            foreach (int streamBase in bases)
            for (int i = 0; i <= 5; i++)
                Assert.IsTrue(used.Add(streamBase + i), $"El stream {streamBase + i} se repite.");

            // anchor_crop_01…MaxCropAnchors del edificio (chacra).
            foreach (int streamBase in new[] { TileVisualHash.StreamCropPropBase, TileVisualHash.StreamCropYawBase })
            for (int i = 1; i <= TileVisualHash.MaxCropAnchors; i++)
                Assert.IsTrue(used.Add(streamBase + i), $"El stream {streamBase + i} se repite.");
        }

        [Test]
        public void Pick_EnUnMapaDe30Por15_ReparteLasTresVariantes()
        {
            var counts = new int[3];
            var grid = new MapGrid(30, 15, "valle");
            foreach (Tile tile in grid.Tiles)
                counts[TileVisualHash.Pick(tile.Coord, 3, TileVisualHash.StreamVariant)]++;

            // Reparto razonablemente parejo (450 casillas: ideal 150 por variante).
            foreach (int count in counts)
                Assert.That(count, Is.InRange(100, 200));
        }

        [Test]
        public void Pick_StreamsDistintos_NoEstanCorrelacionados()
        {
            int equal = 0;
            var grid = new MapGrid(30, 15, "valle");
            foreach (Tile tile in grid.Tiles)
            {
                if (TileVisualHash.Pick(tile.Coord, 6, TileVisualHash.StreamVariant) ==
                    TileVisualHash.Pick(tile.Coord, 6, TileVisualHash.StreamRotation))
                    equal++;
            }
            // Si fueran el mismo valor coincidirían en las 450; al azar, ~75.
            Assert.That(equal, Is.LessThan(150));
        }

        [Test]
        public void Streams_NoSeSolapanEntreUsos()
        {
            var used = new System.Collections.Generic.List<int>
            {
                TileVisualHash.StreamVariant, TileVisualHash.StreamRotation,
                TileVisualHash.StreamTreeCount, TileVisualHash.StreamRoadCenter
            };
            for (int i = 1; i <= 4; i++) used.Add(TileVisualHash.StreamTreeSpeciesBase + i);   // árboles
            for (int i = 1; i <= 5; i++) used.Add(TileVisualHash.StreamDecorBase + i);        // detalles
            for (int i = 1; i <= 5; i++) used.Add(TileVisualHash.StreamDecorYawBase + i);     // giro de detalles
            for (int d = 0; d < 6; d++) used.Add(TileVisualHash.StreamRoadRayBase + d);       // rayos de camino

            Assert.AreEqual(used.Count, new System.Collections.Generic.HashSet<int>(used).Count);
        }
    }
}
