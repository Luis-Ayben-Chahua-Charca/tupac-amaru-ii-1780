using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Niebla de guerra por bando (US-06; 11_TDD §5.7): los tres estados, el recálculo paso a paso, "vista alguna vez por una
    /// unidad" y <c>CountRevealed</c>. Cubre TC-FOG-01…06. El comunero tiene visión 2 y el vigía realista visión 4 (03_Balance §4).
    /// </summary>
    public class FogOfWarTests
    {
        private static readonly HexCoord Origin = new OffsetCoord(10, 7).ToHex();
        private const int East = 0;

        private sealed class World
        {
            public readonly MapGrid Grid = new MapGrid(25, 15, TerrainIds.Valle);
            public readonly UnitRoster Roster = new UnitRoster(UnitTestCatalog.Build());
            public readonly FactionVision Vision;
            public readonly List<HexCoord> Changed = new List<HexCoord>();

            public World()
            {
                Vision = new FactionVision(Grid, new VisionRules(TestConfigBuilder.Reliefs()), Roster);
            }

            public Unit Spawn(string definitionId, HexCoord position)
            {
                ValidationResult result = Roster.TryAdd(definitionId, position, out Unit unit);
                Assert.IsTrue(result.IsValid, result.ToString());
                Vision.AddUnit(unit, Changed);
                return unit;
            }

            // Ejecuta el movimiento como lo hará el ejecutor: la unidad cambia de casilla y la visión recorre la ruta.
            public void Walk(Unit unit, params HexCoord[] pathAfterOrigin)
            {
                var path = new List<HexCoord> { unit.Position };
                path.AddRange(pathAfterOrigin);
                Assert.IsTrue(Roster.TryMove(unit.Id, path[path.Count - 1]).IsValid);
                Vision.MoveUnit(unit, path, Changed);
            }

            public VisibilityState Rebel(HexCoord coord) => Vision.MapOf(Faction.Rebel).StateOf(coord);
        }

        private static HexCoord EastOf(int steps) => EastOf(Origin, steps);

        private static HexCoord EastOf(HexCoord from, int steps)
        {
            HexCoord result = from;
            for (int i = 0; i < steps; i++) result = result.Neighbor(East);
            return result;
        }

        private static HexCoord[] EastPath(int steps) => Enumerable.Range(1, steps).Select(i => EastOf(i)).ToArray();

        // ---------- TC-FOG-01 ----------

        [Test]
        public void AddUnit_ComuneroConVisionDos_RevelaSusCasillasDeNoExploradoAVisible() // TC-FOG-01
        {
            var world = new World();
            Assert.AreEqual(VisibilityState.Unexplored, world.Rebel(Origin));

            world.Spawn(UnitIds.Comunero, Origin);

            Assert.AreEqual(19, world.Changed.Count); // hexágono de radio 2: 1 + 3·2·3
            Assert.IsTrue(world.Changed.All(c => world.Rebel(c) == VisibilityState.Visible));
            Assert.AreEqual(VisibilityState.Visible, world.Rebel(EastOf(2)));
            Assert.AreEqual(VisibilityState.Unexplored, world.Rebel(EastOf(3)));
        }

        // ---------- TC-FOG-02 ----------

        [Test]
        public void MoveUnit_SeAleja_LoQueVeiaPasaAExploradoYLoNuevoEsVisible() // TC-FOG-02
        {
            var world = new World();
            Unit unit = world.Spawn(UnitIds.Comunero, Origin);

            world.Walk(unit, EastPath(6));

            Assert.AreEqual(VisibilityState.Explored, world.Rebel(Origin));
            Assert.AreEqual(VisibilityState.Visible, world.Rebel(EastOf(6)));
            Assert.AreEqual(VisibilityState.Visible, world.Rebel(EastOf(8)));
            Assert.AreEqual(VisibilityState.Unexplored, world.Rebel(EastOf(9)));
        }

        [Test]
        public void MoveUnit_CasillasDelMedioDeLaRuta_QuedanExploradasAunqueNoSeanVisiblesAlFinal()
        {
            var world = new World();
            Unit unit = world.Spawn(UnitIds.Comunero, Origin);

            world.Walk(unit, EastPath(8));

            HexCoord middle = EastOf(4); // la unidad pasó por EastOf(3) y EastOf(5): la vio desde ahí, no desde el final (8)
            Assert.AreEqual(VisibilityState.Explored, world.Rebel(middle));
        }

        [Test]
        public void MoveUnit_SoloInformaLasCasillasQueCambiaronDeVerdad()
        {
            var world = new World();
            Unit unit = world.Spawn(UnitIds.Comunero, Origin);

            world.Walk(unit, EastOf(1));

            Assert.IsFalse(world.Changed.Contains(Origin.Neighbor(East)), "se veía antes y se ve después");
            Assert.IsTrue(world.Changed.Contains(EastOf(3)), "pasó de no explorado a visible");
            Assert.IsTrue(world.Changed.Contains(Origin.Neighbor(3).Neighbor(3)), "pasó de visible a explorado");
            Assert.AreEqual(world.Changed.Count, world.Changed.Distinct().Count());
        }

        // ---------- TC-FOG-03 ----------

        [Test]
        public void CountRevealed_PosicionRealistaMasAllaDeLaVision_NoSeDescubre() // TC-FOG-03
        {
            var world = new World();
            HexCoord position = new SpawnSpec(Faction.Realist, UnitIds.LineSoldier, 16, 7).Position.ToHex();

            world.Spawn(UnitIds.Comunero, Origin);

            Assert.AreEqual(0, world.Vision.MapOf(Faction.Rebel).CountRevealed(new[] { position }));
        }

        [Test]
        public void CountRevealed_PosicionRealistaTrasUnaMontana_NoSeDescubre() // TC-FOG-03
        {
            var world = new World();
            HexCoord position = new SpawnSpec(Faction.Realist, UnitIds.LineSoldier, 12, 7).Position.ToHex();
            Assert.AreEqual(2, Origin.DistanceTo(position)); // dentro del radio
            world.Grid.Get(EastOf(1)).Relief = Relief.Mountain;

            world.Spawn(UnitIds.Comunero, Origin);

            Assert.AreEqual(0, world.Vision.MapOf(Faction.Rebel).CountRevealed(new[] { position }));
        }

        [Test]
        public void CountRevealed_LaMismaPosicionSinMontana_SiSeDescubre() // control de TC-FOG-03
        {
            var world = new World();
            HexCoord position = new SpawnSpec(Faction.Realist, UnitIds.LineSoldier, 12, 7).Position.ToHex();

            world.Spawn(UnitIds.Comunero, Origin);

            Assert.AreEqual(1, world.Vision.MapOf(Faction.Rebel).CountRevealed(new[] { position }));
        }

        // ---------- TC-FOG-04 ----------

        [Test]
        public void CountRevealed_CuentaExactoYNoBajaAlAlejarse() // TC-FOG-04
        {
            var world = new World();
            Unit unit = world.Spawn(UnitIds.Comunero, Origin);
            HexCoord[] region = { EastOf(1), EastOf(2), EastOf(3), EastOf(9) };
            VisibilityMap map = world.Vision.MapOf(Faction.Rebel);

            Assert.AreEqual(2, map.CountRevealed(region));

            world.Walk(unit, EastPath(12));
            Assert.AreEqual(4, map.CountRevealed(region), "EastOf(3) y EastOf(9) se vieron de paso");

            world.Walk(unit, Enumerable.Range(1, 12).Select(i => EastOf(12 - i)).ToArray());
            Assert.AreEqual(4, map.CountRevealed(region), "volver atrás no descuenta nada");
        }

        // ---------- TC-FOG-05 ----------

        [Test]
        public void MoveUnit_SubeAUnaColina_ElRadioCrecePorUnoAlTerminarElPaso() // TC-FOG-05
        {
            var world = new World();
            world.Grid.Get(EastOf(1)).Relief = Relief.Hill;
            Unit unit = world.Spawn(UnitIds.Comunero, Origin);
            Assert.AreEqual(VisibilityState.Unexplored, world.Rebel(EastOf(4)), "en plano la vista llega a 2");

            world.Walk(unit, EastOf(1));

            Assert.AreEqual(VisibilityState.Visible, world.Rebel(EastOf(4)), "desde la colina: 2 + 1 = 3 casillas más allá");
            Assert.AreEqual(VisibilityState.Unexplored, world.Rebel(EastOf(5)));
        }

        // ---------- TC-FOG-06 ----------

        [Test]
        public void PosicionRealistaVistaUnaVez_SigueDescubiertaAlSalirDeLaVista() // TC-FOG-06
        {
            var world = new World();
            HexCoord position = new SpawnSpec(Faction.Realist, UnitIds.LineSoldier, 11, 7).Position.ToHex();
            Unit unit = world.Spawn(UnitIds.Comunero, Origin);
            VisibilityMap map = world.Vision.MapOf(Faction.Rebel);
            Assert.IsTrue(map.WasSeenByUnit(position));

            world.Walk(unit, new OffsetCoord(5, 7).ToHex()); // salto lejano; la ruta real la valida el movimiento, aquí solo importa la visión

            Assert.AreEqual(VisibilityState.Explored, map.StateOf(position));
            Assert.IsTrue(map.WasSeenByUnit(position));
            Assert.AreEqual(1, map.CountRevealed(new[] { position }));
        }

        // ---------- niebla inicial ----------

        [Test]
        public void Reveal_Explorado_SeConoceperoNoCuentaComoVistaPorUnaUnidad()
        {
            var world = new World();
            VisibilityMap map = world.Vision.MapOf(Faction.Rebel);

            map.Reveal(new[] { EastOf(1) }, VisibilityState.Explored, world.Changed);

            Assert.AreEqual(VisibilityState.Explored, map.StateOf(EastOf(1)));
            Assert.AreEqual(1, world.Changed.Count);
            Assert.AreEqual(0, map.CountRevealed(new[] { EastOf(1) }));

            world.Spawn(UnitIds.Comunero, Origin);
            Assert.AreEqual(1, map.CountRevealed(new[] { EastOf(1) }));
        }

        [Test]
        public void Reveal_Visible_SeQuedaVisibleAunqueNingunaUnidadLaVea()
        {
            var world = new World();
            VisibilityMap map = world.Vision.MapOf(Faction.Rebel);
            Unit unit = world.Spawn(UnitIds.Comunero, Origin);
            map.Reveal(new[] { Origin }, VisibilityState.Visible, world.Changed);

            world.Walk(unit, EastPath(8));

            Assert.AreEqual(VisibilityState.Visible, map.StateOf(Origin));
        }

        [Test]
        public void Reveal_SinExplorar_Lanza()
        {
            var world = new World();

            Assert.Throws<ArgumentException>(() =>
                world.Vision.MapOf(Faction.Rebel).Reveal(new[] { Origin }, VisibilityState.Unexplored, world.Changed));
        }

        // ---------- bandos, retiro y recálculo ----------

        [Test]
        public void IsVisibleTo_CadaBandoVeSoloLoSuyo()
        {
            var world = new World();
            HexCoord far = new OffsetCoord(20, 7).ToHex();

            world.Spawn(UnitIds.Comunero, Origin);
            world.Spawn(UnitIds.Lookout, far);

            Assert.IsTrue(world.Vision.IsVisibleTo(Faction.Rebel, Origin));
            Assert.IsFalse(world.Vision.IsVisibleTo(Faction.Realist, Origin));
            Assert.IsTrue(world.Vision.IsVisibleTo(Faction.Realist, far));
            Assert.IsFalse(world.Vision.IsVisibleTo(Faction.Rebel, far));
        }

        [Test]
        public void MismaCasillaVistaPorDosUnidades_SeguiraVisibleAlIrseUna()
        {
            var world = new World();
            Unit first = world.Spawn(UnitIds.Comunero, Origin);
            world.Spawn(UnitIds.Comunero, EastOf(1));

            HexCoord west = Origin.Neighbor(3);
            world.Walk(first, west, west.Neighbor(3), west.Neighbor(3).Neighbor(3));

            Assert.AreEqual(VisibilityState.Visible, world.Rebel(EastOf(1)), "la otra unidad sigue viéndola");
        }

        [Test]
        public void RemoveUnit_LoQueVeiaPasaAExploradoYDevuelveSuBando()
        {
            var world = new World();
            Unit unit = world.Spawn(UnitIds.Comunero, Origin);

            Faction side = world.Vision.RemoveUnit(unit.Id, world.Changed);

            Assert.AreEqual(Faction.Rebel, side);
            Assert.AreEqual(19, world.Changed.Count);
            Assert.AreEqual(VisibilityState.Explored, world.Rebel(Origin));
        }

        [Test]
        public void Recalculate_TrasCambiarDeCasilla_DaLoMismoQueMoverPasoAPaso()
        {
            var world = new World();
            Unit unit = world.Spawn(UnitIds.Comunero, Origin);
            Assert.IsTrue(world.Roster.TryMove(unit.Id, EastOf(2)).IsValid);

            world.Vision.Recalculate(Faction.Rebel, world.Changed);

            Assert.AreEqual(VisibilityState.Visible, world.Rebel(EastOf(4)));
            Assert.AreEqual(VisibilityState.Explored, world.Rebel(Origin.Neighbor(3)));
        }

        [Test]
        public void Recalculate_SinCambios_NoInformaNada()
        {
            var world = new World();
            world.Spawn(UnitIds.Comunero, Origin);

            world.Vision.Recalculate(Faction.Rebel, world.Changed);

            Assert.AreEqual(0, world.Changed.Count);
        }

        // ---------- errores de uso ----------

        [Test]
        public void AddUnit_DosVeces_Lanza()
        {
            var world = new World();
            Unit unit = world.Spawn(UnitIds.Comunero, Origin);

            Assert.Throws<InvalidOperationException>(() => world.Vision.AddUnit(unit, world.Changed));
        }

        [Test]
        public void MoveUnit_SinRegistrar_Lanza()
        {
            var world = new World();
            world.Roster.TryAdd(UnitIds.Comunero, Origin, out Unit unit);

            Assert.Throws<InvalidOperationException>(() => world.Vision.MoveUnit(unit, new[] { Origin, EastOf(1) }, world.Changed));
        }

        [Test]
        public void RemoveObserver_SinObservadores_Lanza()
        {
            var map = new VisibilityMap(new MapGrid(5, 5, TerrainIds.Valle));

            Assert.Throws<InvalidOperationException>(() => map.RemoveObserver(new[] { new HexCoord(1, 1) }, new List<HexCoord>()));
        }
    }
}
