using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    // I23: una casilla tiene como máximo una unidad (11_TDD §9). El orden de creación es el orden de Tab.
    public class UnitRosterTests
    {
        private static readonly HexCoord A = new HexCoord(0, 0);
        private static readonly HexCoord B = new HexCoord(1, 0);
        private static readonly HexCoord C = new HexCoord(0, 1);

        private static UnitRoster NewRoster() => new UnitRoster(UnitTestCatalog.Build());

        private static Unit Add(UnitRoster roster, string definitionId, HexCoord position)
        {
            ValidationResult result = roster.TryAdd(definitionId, position, out Unit unit);
            Assert.IsTrue(result.IsValid, result.ToString());
            return unit;
        }

        [Test]
        public void TryAdd_CasillaLibre_CreaLaUnidadConSuDefinicion()
        {
            UnitRoster roster = NewRoster();

            Unit unit = Add(roster, UnitIds.Dragoon, A);

            Assert.AreEqual(UnitIds.Dragoon, unit.DefinitionId);
            Assert.AreEqual(Faction.Realist, unit.Side);
            Assert.AreEqual(A, unit.Position);
            Assert.AreEqual(10, unit.Hp);
            Assert.IsFalse(unit.HasOrders);
            // Composición por defecto del dragón (03_Balance §4.6): lanza + caballo + Formación militar
            Assert.AreEqual(UnitTestCatalog.Horse, unit.Loadout.MountId);
        }

        [Test]
        public void TryAdd_DosUnidadesEnLaMismaCasilla_LaSegundaSeRechaza()
        {
            // I23
            UnitRoster roster = NewRoster();
            Add(roster, UnitIds.Comunero, A);

            ValidationResult result = roster.TryAdd(UnitIds.Militia, A, out Unit second);

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(UnitRoster.Occupied, result.ReasonKey);
            Assert.IsNull(second);
            Assert.AreEqual(1, roster.Count);
        }

        [Test]
        public void TryAdd_AunqueSeaOtroBando_LaCasillaOcupadaSeRechaza()
        {
            UnitRoster roster = NewRoster();
            Add(roster, UnitIds.Comunero, A);

            Assert.AreEqual(UnitRoster.Occupied, roster.TryAdd(UnitIds.LineSoldier, A, out _).ReasonKey);
        }

        [Test]
        public void TryAdd_ComposicionIncoherente_SeRechazaYNoOcupaLaCasilla()
        {
            UnitRoster roster = NewRoster();
            var invalid = new UnitLoadout(null, UnitTestCatalog.Spear, null); // una lanza como montura

            ValidationResult result = roster.TryAdd(UnitIds.Comunero, A, out _, invalid);

            Assert.AreEqual(LoadoutValidator.WrongSlot, result.ReasonKey);
            Assert.IsFalse(roster.TryGetAt(A, out _));
        }

        [Test]
        public void TryAdd_DefinicionInexistente_Lanza()
        {
            Assert.Throws<ArgumentException>(() => NewRoster().TryAdd("no_existe", A, out _));
        }

        [Test]
        public void TryAdd_AsignaIdsCrecientesYConservaElOrdenDeCreacion()
        {
            UnitRoster roster = NewRoster();

            Unit first = Add(roster, UnitIds.Comunero, A);
            Unit second = Add(roster, UnitIds.Militia, B);
            Unit third = Add(roster, UnitIds.Comunero, C);

            Assert.AreEqual(new[] { first.Id, second.Id, third.Id }, new[] { roster.Units[0].Id, roster.Units[1].Id, roster.Units[2].Id });
            Assert.That(first.Id, Is.LessThan(second.Id));
            Assert.That(second.Id, Is.LessThan(third.Id));
        }

        [Test]
        public void TryGetAt_DevuelveLaUnidadDeLaCasilla()
        {
            UnitRoster roster = NewRoster();
            Unit unit = Add(roster, UnitIds.Comunero, B);

            Assert.IsTrue(roster.TryGetAt(B, out Unit found));
            Assert.AreSame(unit, found);
            Assert.IsFalse(roster.TryGetAt(A, out _));
        }

        [Test]
        public void TryMove_CasillaLibre_ActualizaLaUnidadYElIndice()
        {
            UnitRoster roster = NewRoster();
            Unit unit = Add(roster, UnitIds.Comunero, A);

            Assert.IsTrue(roster.TryMove(unit.Id, B).IsValid);

            Assert.AreEqual(B, unit.Position);
            Assert.IsFalse(roster.TryGetAt(A, out _));
            Assert.IsTrue(roster.TryGetAt(B, out _));
        }

        [Test]
        public void TryMove_CasillaOcupada_SeRechazaYLaUnidadSeQuedaDondeEstaba()
        {
            // I23
            UnitRoster roster = NewRoster();
            Unit mover = Add(roster, UnitIds.Comunero, A);
            Unit blocker = Add(roster, UnitIds.Militia, B);

            ValidationResult result = roster.TryMove(mover.Id, B);

            Assert.AreEqual(UnitRoster.Occupied, result.ReasonKey);
            Assert.AreEqual(A, mover.Position);
            Assert.AreSame(blocker, roster.Units[1]);
            Assert.IsTrue(roster.TryGetAt(A, out Unit atA));
            Assert.AreSame(mover, atA);
        }

        [Test]
        public void TryMove_ALaMismaCasilla_EsValidoYNoCambiaNada()
        {
            UnitRoster roster = NewRoster();
            Unit unit = Add(roster, UnitIds.Comunero, A);

            Assert.IsTrue(roster.TryMove(unit.Id, A).IsValid);
            Assert.AreEqual(A, unit.Position);
        }

        [Test]
        public void Remove_LiberaLaCasillaYSacaLaUnidadDeLaLista()
        {
            UnitRoster roster = NewRoster();
            Unit unit = Add(roster, UnitIds.Comunero, A);

            roster.Remove(unit.Id);

            Assert.AreEqual(0, roster.Count);
            Assert.IsFalse(roster.TryGetAt(A, out _));
            Assert.IsFalse(roster.TryGet(unit.Id, out _));
            Add(roster, UnitIds.Militia, A); // la casilla vuelve a estar libre
        }

        [Test]
        public void Remove_NoReutilizaElId()
        {
            UnitRoster roster = NewRoster();
            Unit first = Add(roster, UnitIds.Comunero, A);
            roster.Remove(first.Id);

            Unit second = Add(roster, UnitIds.Comunero, A);

            Assert.That(second.Id, Is.GreaterThan(first.Id));
        }

        [Test]
        public void TryMove_UnidadInexistente_Lanza()
        {
            Assert.Throws<ArgumentException>(() => NewRoster().TryMove(new UnitId(99), A));
        }

        [Test]
        public void UnitId_CeroONegativo_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new UnitId(0));
        }
    }
}
