using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Parada por emboscada (US-06, decisión 26-10; 11_TDD §5.6; parte de ejecución de TC-CMD-07): la validación usa solo lo que
    /// el bando ve, así que un enemigo no visto en la ruta no rechaza la orden; al ejecutar, la unidad se detiene en la última
    /// casilla libre anterior. Sin reembolso de movimiento. Vale para ambos bandos.
    /// </summary>
    public class AmbushStopTests
    {
        private static readonly HexCoord Origin = new OffsetCoord(2, 4).ToHex();
        private const int East = 0;

        private sealed class SetVisibility : IVisibilityQuery
        {
            public readonly HashSet<HexCoord> Hidden = new HashSet<HexCoord>();

            public bool IsVisibleTo(Faction observer, HexCoord coord) => !Hidden.Contains(coord);
        }

        private sealed class Fixture
        {
            public readonly MapGrid Grid = new MapGrid(11, 9, TerrainIds.Valle);
            public readonly UnitRoster Roster = new UnitRoster(UnitTestCatalog.Build());
            public readonly SetVisibility Visibility = new SetVisibility();
            public readonly CommandValidator Validator;
            public readonly CommandExecutor Executor;

            public Fixture()
            {
                var planner = new MovePlanner(Grid, TestConfigBuilder.NewMovementCost(), Roster, Visibility);
                Validator = new CommandValidator(Roster, planner);
                Executor = new CommandExecutor(Roster, Validator);
            }

            public Unit Add(string definitionId, HexCoord position, bool unseen = false)
            {
                ValidationResult result = Roster.TryAdd(definitionId, position, out Unit unit);
                Assert.IsTrue(result.IsValid, result.ToString());
                if (unseen) Visibility.Hidden.Add(position);
                return unit;
            }
        }

        private static HexCoord EastOf(int steps)
        {
            HexCoord result = Origin;
            for (int i = 0; i < steps; i++) result = result.Neighbor(East);
            return result;
        }

        private static UnitMoved MovedOf(CommandResult result) => (UnitMoved)result.Events.Single();

        [Test]
        public void Validate_EnemigoNoVistoEnElDestino_NoRechazaLaOrden() // no filtra información
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.LineSoldier, EastOf(3), unseen: true);

            ValidationResult result = f.Validator.Validate(new MoveCommand(unit.Id, EastOf(3)));

            Assert.IsTrue(result.IsValid, result.ReasonKey);
        }

        [Test]
        public void Execute_EnemigoNoVistoEnElDestino_SeDetieneEnLaCasillaAnterior() // TC-CMD-07
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.LineSoldier, EastOf(3), unseen: true);

            CommandResult result = f.Executor.Execute(new MoveCommand(unit.Id, EastOf(3)), 4);

            Assert.IsTrue(result.IsValid, result.ReasonKey);
            UnitMoved moved = MovedOf(result);
            Assert.IsTrue(moved.StoppedByAmbush);
            CollectionAssert.AreEqual(new[] { Origin, EastOf(1), EastOf(2) }, moved.Path);
            Assert.AreEqual(EastOf(2), unit.Position);
            Assert.AreEqual(4, moved.Turn);
        }

        [Test]
        public void Execute_Emboscada_TerminaElMovimientoDelTurno()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.LineSoldier, EastOf(3), unseen: true);

            UnitMoved moved = MovedOf(f.Executor.Execute(new MoveCommand(unit.Id, EastOf(3)), 1));

            Assert.AreEqual(Fixed4.FromUnits(3), moved.Cost, "se gasta todo el movimiento que le quedaba");
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);
            Assert.AreEqual(Fixed4.Zero, moved.MovementLeft);
            Assert.IsTrue(unit.HasOrders);
        }

        [Test]
        public void Execute_EmboscadaConMovimientoSobrante_AunAsiQuedaEnCero() // decisión 29-10
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.LineSoldier, EastOf(2), unseen: true);

            UnitMoved moved = MovedOf(f.Executor.Execute(new MoveCommand(unit.Id, EastOf(2)), 1));

            Assert.IsTrue(moved.StoppedByAmbush);
            Assert.AreEqual(EastOf(1), unit.Position);
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft, "la orden costaba 2 de 3, pero la emboscada acaba el movimiento");
            Assert.AreEqual(Fixed4.FromUnits(3), moved.Cost);
        }

        [Test]
        public void Execute_EnemigoNoVistoEnMedioDeLaRuta_SeDetieneAntesDeEl()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.LineSoldier, EastOf(2), unseen: true);

            UnitMoved moved = MovedOf(f.Executor.Execute(new MoveCommand(unit.Id, EastOf(3)), 1));

            Assert.IsTrue(moved.StoppedByAmbush);
            Assert.AreEqual(EastOf(1), unit.Position);
            CollectionAssert.AreEqual(new[] { Origin, EastOf(1) }, moved.Path);
        }

        [Test]
        public void Execute_AliadoEnLaCasillaDeParada_RetrocedeALaUltimaLibre()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.Comunero, EastOf(2)); // aliado: se atraviesa, pero no se termina sobre él (I23)
            f.Add(UnitIds.LineSoldier, EastOf(3), unseen: true);

            UnitMoved moved = MovedOf(f.Executor.Execute(new MoveCommand(unit.Id, EastOf(3)), 1));

            Assert.AreEqual(EastOf(1), unit.Position);
            CollectionAssert.AreEqual(new[] { Origin, EastOf(1) }, moved.Path);
            Assert.AreEqual(3, f.Roster.Units.Select(u => u.Position).Distinct().Count(), "cada unidad en su casilla (I23)");
        }

        [Test]
        public void Execute_EnemigoNoVistoEnLaPrimeraCasilla_NoSeMuevePeroGastaLaOrden()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.LineSoldier, EastOf(1), unseen: true);

            CommandResult result = f.Executor.Execute(new MoveCommand(unit.Id, EastOf(3)), 1);

            Assert.IsTrue(result.IsValid, result.ReasonKey);
            UnitMoved moved = MovedOf(result);
            Assert.IsTrue(moved.StoppedByAmbush);
            CollectionAssert.AreEqual(new[] { Origin }, moved.Path);
            Assert.AreEqual(Origin, unit.Position);
            Assert.IsTrue(unit.HasOrders);
        }

        [Test]
        public void Execute_ParaAmbosBandos_UnRealistaTambienSeDetiene()
        {
            var f = new Fixture();
            Unit realist = f.Add(UnitIds.LineSoldier, Origin);
            f.Add(UnitIds.Comunero, EastOf(2), unseen: true);

            UnitMoved moved = MovedOf(f.Executor.Execute(new MoveCommand(realist.Id, EastOf(2)), 1));

            Assert.IsTrue(moved.StoppedByAmbush);
            Assert.AreEqual(EastOf(1), realist.Position);
        }

        [Test]
        public void Execute_SinEnemigosEnLaRuta_NoHayParada()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);

            UnitMoved moved = MovedOf(f.Executor.Execute(new MoveCommand(unit.Id, EastOf(3)), 1));

            Assert.IsFalse(moved.StoppedByAmbush);
            Assert.AreEqual(EastOf(3), unit.Position);
            Assert.AreEqual(4, moved.Path.Count);
        }

        [Test]
        public void Execute_LaMismaEmboscadaDosVeces_DaElMismoResultado()
        {
            HexCoord[] first = RunOnce();
            HexCoord[] second = RunOnce();

            CollectionAssert.AreEqual(first, second);
        }

        private static HexCoord[] RunOnce()
        {
            var f = new Fixture();
            Unit unit = f.Add(UnitIds.Comunero, Origin);
            f.Add(UnitIds.LineSoldier, EastOf(3), unseen: true);
            return MovedOf(f.Executor.Execute(new MoveCommand(unit.Id, EastOf(3)), 1)).Path.ToArray();
        }

        [Test]
        public void UnitMoved_RutaDeUnaCasillaSinParada_Lanza()
        {
            Assert.Throws<ArgumentException>(() =>
                new UnitMoved(1, "causa", new UnitId(1), new[] { Origin }, Fixed4.Zero, Fixed4.Zero));
        }

        [Test]
        public void UnitMoved_RutaDeUnaCasillaPorEmboscada_Vale()
        {
            var moved = new UnitMoved(1, "causa", new UnitId(1), new[] { Origin }, Fixed4.Zero, Fixed4.Zero, true);

            Assert.AreEqual(Origin, moved.From);
            Assert.AreEqual(Origin, moved.To);
        }
    }
}
