using System;
using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Layout;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Picking de unidades (TC-MOV-16, nota del 24-10): primero los límites de la unidad y después la casilla. El picking de
    /// T-01 apunta a la altura de la casilla, así que un clic en la cabeza de una unidad alta caería en la casilla de atrás.
    /// La unidad mide ~0,85 m a escala 0,5, con el pivote en los pies (07 §5.2).
    /// </summary>
    public class UnitBoundsPickerTests
    {
        private const float Height = 0.85f;     // 07 §5.2: ~0,85 m a escala 0,5
        private const float Radius = 0.3f;

        private static readonly HexCoord UnitTile = new HexCoord(2, 3);
        private static readonly HexCoord TileBehind = new HexCoord(2, 4);

        private sealed class FixedTilePicker : IHexPicker
        {
            public HexCoord? Result;

            public HexCoord? TryPick(Ray3 ray) => Result;
        }

        private sealed class ListSource : IUnitBoundsSource
        {
            public readonly List<UnitBounds> Items = new List<UnitBounds>();

            public IReadOnlyList<UnitBounds> Bounds => Items;
        }

        private static UnitBounds UnitAt(HexCoord tile, float x, float z, float feetY = 0f) =>
            new UnitBounds(tile, x, feetY, z, Radius, Height);

        // Cámara detrás y arriba (z negativa) mirando hacia +z y abajo, como la cámara RTS.
        private static Ray3 RayTowards(float targetX, float targetY, float targetZ)
        {
            const float cx = 0f, cy = 5f, cz = -5f;
            return new Ray3(cx, cy, cz, targetX - cx, targetY - cy, targetZ - cz);
        }

        [Test]
        public void TryPick_ClicEnLaCabezaDeUnaUnidadAlta_LaSeleccionaAElla() // TC-MOV-16
        {
            var source = new ListSource();
            source.Items.Add(UnitAt(UnitTile, 0f, 0f));
            var picker = new UnitFirstHexPicker(new FixedTilePicker { Result = TileBehind }, source);

            HexCoord? picked = picker.TryPick(RayTowards(0f, Height - 0.05f, 0f));

            Assert.AreEqual(UnitTile, picked); // sin la regla, el rayo caería en la casilla de atrás
        }

        [Test]
        public void TryPick_ClicFueraDeLosLimitesDeLaUnidad_CaeEnLaCasilla() // TC-MOV-16
        {
            var source = new ListSource();
            source.Items.Add(UnitAt(UnitTile, 0f, 0f));
            var picker = new UnitFirstHexPicker(new FixedTilePicker { Result = TileBehind }, source);

            HexCoord? picked = picker.TryPick(RayTowards(1.5f, 0.1f, 0f));

            Assert.AreEqual(TileBehind, picked);
        }

        [Test]
        public void TryPick_RayoVerticalSobreLaCabeza_LaSelecciona()
        {
            var source = new ListSource();
            source.Items.Add(UnitAt(UnitTile, 0f, 0f));
            var picker = new UnitFirstHexPicker(new FixedTilePicker { Result = TileBehind }, source);

            HexCoord? picked = picker.TryPick(new Ray3(0.1f, 10f, 0f, 0f, -1f, 0f));

            Assert.AreEqual(UnitTile, picked);
        }

        [Test]
        public void TryPick_RayoPorEncimaDeLaCabeza_NoLaSelecciona()
        {
            var source = new ListSource();
            source.Items.Add(UnitAt(UnitTile, 0f, 0f));
            var picker = new UnitFirstHexPicker(new FixedTilePicker { Result = TileBehind }, source);

            HexCoord? picked = picker.TryPick(new Ray3(0f, 10f, 0f, 0f, 0f, 1f)); // horizontal a 10 m: pasa de largo

            Assert.AreEqual(TileBehind, picked);
        }

        [Test]
        public void TryPick_DosUnidadesEnLaLineaDelRayo_GanaLaMasCercana()
        {
            var source = new ListSource();
            source.Items.Add(UnitAt(TileBehind, 0f, 1.5f));
            source.Items.Add(UnitAt(UnitTile, 0f, 0f)); // más cerca de la cámara
            var picker = new UnitFirstHexPicker(new FixedTilePicker(), source);

            HexCoord? picked = picker.TryPick(new Ray3(0f, 0.4f, -5f, 0f, 0f, 1f));

            Assert.AreEqual(UnitTile, picked);
        }

        [Test]
        public void TryPick_UnidadSobreUnaColina_UsaLaAlturaDeSusPies()
        {
            var source = new ListSource();
            source.Items.Add(UnitAt(UnitTile, 0f, 0f, 0.4f)); // los pies en la cima de una colina
            var picker = new UnitFirstHexPicker(new FixedTilePicker { Result = TileBehind }, source);

            Assert.AreEqual(UnitTile, picker.TryPick(new Ray3(0f, 1.0f, -5f, 0f, 0f, 1f))); // 0,4 + 0,6
            Assert.AreEqual(TileBehind, picker.TryPick(new Ray3(0f, 0.2f, -5f, 0f, 0f, 1f))); // por debajo de los pies
        }

        [Test]
        public void TryPick_RayoQueSeAlejaDeLaUnidad_NoLaSelecciona()
        {
            var source = new ListSource();
            source.Items.Add(UnitAt(UnitTile, 0f, 0f));
            var picker = new UnitFirstHexPicker(new FixedTilePicker { Result = null }, source);

            HexCoord? picked = picker.TryPick(new Ray3(0f, 0.4f, -5f, 0f, 0f, -1f));

            Assert.IsNull(picked);
        }

        [Test]
        public void TryPick_SinUnidades_DelegaEnElPickerDeCasillas()
        {
            var picker = new UnitFirstHexPicker(new FixedTilePicker { Result = TileBehind }, new ListSource());

            Assert.AreEqual(TileBehind, picker.TryPick(RayTowards(0f, 0f, 0f)));
        }

        [Test]
        public void UnitBounds_RadioOAlturaNoPositivos_LanzaExcepcion()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new UnitBounds(UnitTile, 0f, 0f, 0f, 0f, Height));
            Assert.Throws<ArgumentOutOfRangeException>(() => new UnitBounds(UnitTile, 0f, 0f, 0f, Radius, 0f));
        }

        [Test]
        public void Constructor_SinPickerOSinFuente_LanzaExcepcion()
        {
            Assert.Throws<ArgumentNullException>(() => new UnitFirstHexPicker(null, new ListSource()));
            Assert.Throws<ArgumentNullException>(() => new UnitFirstHexPicker(new FixedTilePicker(), null));
        }
    }
}
