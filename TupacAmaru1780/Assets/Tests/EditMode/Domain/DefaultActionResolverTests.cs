using NUnit.Framework;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Clic derecho (US-30; 11_TDD §6.22, 01_GDD §18.7): TC-CMD-04 (casilla libre alcanzable o no), TC-CMD-07 (enemigo no visto se
    /// resuelve como Mover y no revela nada) y TC-CMD-09 (el mismo resultado en el catálogo, el resolutor y el validador). Sobre un
    /// enemigo visible no hay acción hasta que exista el combate (decisión 31-10): <c>move.occupied</c>.
    /// </summary>
    public class DefaultActionResolverTests
    {
        // ---------- TC-CMD-04 ----------

        [Test]
        public void Resolve_CasillaLibreAlcanzable_EsMoverConSuOrden() // TC-CMD-04
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);

            ActionResolution resolution = f.Resolver.Resolve(unit, ActionFixture.EastOf(2), f.Context);

            Assert.IsTrue(resolution.HasAction);
            Assert.AreEqual(UnitActionId.Move, resolution.Action);
            var move = (MoveCommand)resolution.Command;
            Assert.AreEqual(unit.Id, move.Unit);
            Assert.AreEqual(ActionFixture.EastOf(2), move.Destination);
        }

        [Test]
        public void Resolve_CasillaFueraDeAlcance_NoHaceNadaYDaLaRazon() // TC-CMD-04
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);

            ActionResolution resolution = f.Resolver.Resolve(unit, ActionFixture.EastOf(5), f.Context);

            Assert.IsFalse(resolution.HasAction);
            Assert.IsNull(resolution.Command);
            Assert.AreEqual(MovePlanner.OutOfRange, resolution.ReasonKey);
        }

        [Test]
        public void Resolve_CasillaLaguna_NoHaceNadaYDaLaRazon() // TC-CMD-04: inalcanzable
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            f.Grid.Get(ActionFixture.EastOf(1)).Terrain = TerrainIds.Laguna;

            ActionResolution resolution = f.Resolver.Resolve(unit, ActionFixture.EastOf(1), f.Context);

            Assert.IsFalse(resolution.HasAction);
            Assert.AreEqual(MovePlanner.Impassable, resolution.ReasonKey);
        }

        [Test]
        public void Resolve_SinMovimiento_NoHaceNadaYDaLaRazon() // TC-CMD-02 (movimiento 0)
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            f.SpendAllMovement(unit);

            ActionResolution resolution = f.Resolver.Resolve(unit, ActionFixture.EastOf(1), f.Context);

            Assert.IsFalse(resolution.HasAction);
            Assert.AreEqual(MovePlanner.NoMovementLeft, resolution.ReasonKey);
        }

        // ---------- enemigo visible (sin combate todavía) ----------

        [Test]
        public void Resolve_EnemigoVisible_NoHaceNadaYDiceQueEstaOcupada() // decisión 31-10 (P6)
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            f.Add(UnitIds.LineSoldier, ActionFixture.EastOf(2));

            ActionResolution resolution = f.Resolver.Resolve(unit, ActionFixture.EastOf(2), f.Context);

            Assert.IsFalse(resolution.HasAction);
            Assert.AreEqual(MovePlanner.Occupied, resolution.ReasonKey);
        }

        // ---------- TC-CMD-07 ----------

        [Test]
        public void Resolve_EnemigoNoVisto_EsMoverYNoRevelaNada() // TC-CMD-07
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            f.Add(UnitIds.LineSoldier, ActionFixture.EastOf(2), unseen: true);

            ActionResolution resolution = f.Resolver.Resolve(unit, ActionFixture.EastOf(2), f.Context);

            Assert.IsTrue(resolution.HasAction);
            Assert.AreEqual(UnitActionId.Move, resolution.Action);
        }

        [Test]
        public void Resolve_EnemigoNoVisto_AlEjecutarParaPorEmboscadaConMovimientoCero() // TC-CMD-07
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            f.Add(UnitIds.LineSoldier, ActionFixture.EastOf(2), unseen: true);

            ActionResolution resolution = f.Resolver.Resolve(unit, ActionFixture.EastOf(2), f.Context);
            CommandResult result = f.Executor.Execute(resolution.Command, 1);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(ActionFixture.EastOf(1), unit.Position);
            Assert.AreEqual(Fixed4.Zero, unit.MovementLeft);
        }

        // ---------- TC-CMD-09 ----------

        [Test]
        public void MismoEstadoYObjetivo_ElResolutorYElValidadorDanLaMismaRazon() // TC-CMD-09
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            f.Add(UnitIds.LineSoldier, ActionFixture.EastOf(2));
            f.Grid.Get(ActionFixture.EastOf(1).Neighbor(1)).Terrain = TerrainIds.Laguna;

            foreach (HexCoord target in new[]
            {
                ActionFixture.Origin, ActionFixture.EastOf(1), ActionFixture.EastOf(2), ActionFixture.EastOf(5),
                ActionFixture.EastOf(1).Neighbor(1), new HexCoord(-50, -50)
            })
            {
                ValidationResult catalogSays = new MoveAction().CanTarget(unit, target, f.Context);
                ActionResolution resolverSays = f.Resolver.Resolve(unit, target, f.Context);
                ValidationResult validatorSays = f.Validator.Validate(new MoveCommand(unit.Id, target));

                Assert.AreEqual(validatorSays.IsValid, catalogSays.IsValid, target.ToString());
                Assert.AreEqual(validatorSays.ReasonKey, catalogSays.ReasonKey, target.ToString());
                Assert.AreEqual(validatorSays.IsValid, resolverSays.HasAction, target.ToString());
                Assert.AreEqual(validatorSays.ReasonKey, resolverSays.ReasonKey, target.ToString());
            }
        }

        [Test]
        public void MismoEstado_LaDisponibilidadDelPanelCoincideConLaDelValidador() // TC-CMD-09: sin movimiento
        {
            var f = new ActionFixture();
            Unit unit = f.AddComunero(ActionFixture.Origin);
            f.SpendAllMovement(unit);
            HexCoord target = ActionFixture.EastOf(4);

            AvailableAction panel = f.Catalog.GetAvailableActions(unit, f.Context)[0];
            ValidationResult validator = f.Validator.Validate(new MoveCommand(unit.Id, target));

            Assert.IsFalse(panel.IsEnabled);
            Assert.IsFalse(validator.IsValid);
            Assert.AreEqual(panel.ReasonKey, validator.ReasonKey);
        }
    }
}
