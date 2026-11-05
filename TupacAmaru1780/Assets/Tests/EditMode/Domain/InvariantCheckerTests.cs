using System;
using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.State;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// InvariantChecker con estados corruptos a propósito (US-10; 12_Plan §4.22, TC-INV-05, parte I2). «Dos trabajadores» y
    /// «caballo en dos lugares» se prueban en #9 y #34.
    /// </summary>
    public class InvariantCheckerTests
    {
        private static FactionStockpiles HealthyStockpiles()
        {
            var stockpiles = new FactionStockpiles(EconomyFixture.Caps());
            stockpiles.Get(Faction.Rebel).Resources.AddAll(EconomyFixture.InitialReserve());
            return stockpiles;
        }

        [Test]
        public void Check_EstadoSano_NoEncuentraViolaciones()
        {
            var context = new InvariantContext(HealthyStockpiles());

            Assert.IsEmpty(InvariantChecker.CreateDefault().Check(context));
        }

        [Test]
        public void Check_RecursoNegativo_ReportaI2ConElRecursoYElBando()
        {
            // TC-INV-05 (parte I2): recurso negativo.
            FactionStockpiles stockpiles = HealthyStockpiles();
            stockpiles.Get(Faction.Rebel).Resources.Restore(ResourceType.Wood, Fixed4.FromQuarters(-4));

            IReadOnlyList<InvariantViolation> violations = InvariantChecker.CreateDefault().Check(new InvariantContext(stockpiles));

            Assert.AreEqual(1, violations.Count);
            Assert.AreEqual("I2", violations[0].InvariantId);
            StringAssert.Contains("Wood", violations[0].Message);
            StringAssert.Contains("Rebel", violations[0].Message);
        }

        [Test]
        public void Check_NegativosEnVariosRecursosYBandos_ReportaCadaUnoEnOrdenFijo()
        {
            FactionStockpiles stockpiles = HealthyStockpiles();
            stockpiles.Get(Faction.Rebel).Resources.Restore(ResourceType.Metal, Fixed4.FromQuarters(-1));
            stockpiles.Get(Faction.Rebel).Resources.Restore(ResourceType.Food, Fixed4.FromQuarters(-2));
            stockpiles.Get(Faction.Realist).Resources.Restore(ResourceType.Powder, Fixed4.FromQuarters(-3));

            IReadOnlyList<InvariantViolation> violations = InvariantChecker.CreateDefault().Check(new InvariantContext(stockpiles));

            Assert.AreEqual(3, violations.Count);
            StringAssert.Contains("Food", violations[0].Message);   // Rebel: orden de la enumeración de recursos
            StringAssert.Contains("Metal", violations[1].Message);
            StringAssert.Contains("Powder", violations[2].Message); // Realist va después de Rebel
            foreach (InvariantViolation violation in violations) Assert.AreEqual("I2", violation.InvariantId);
        }

        [Test]
        public void Check_RecursoEnCero_NoEsViolacion()
        {
            // El borde: 0 es válido, solo lo negativo viola I2.
            FactionStockpiles stockpiles = HealthyStockpiles();
            stockpiles.Get(Faction.Rebel).Resources.Restore(ResourceType.Food, Fixed4.Zero);

            Assert.IsEmpty(InvariantChecker.CreateDefault().Check(new InvariantContext(stockpiles)));
        }

        [Test]
        public void Check_ReglaNuevaAgregada_SeEjecutaJuntoALasDemas()
        {
            // Extensible: #9 y #34 agregan su regla sin tocar el comprobador.
            var checker = new InvariantChecker(new IInvariantRule[] { new NonNegativeResourcesRule(), new AlwaysFailsRule() });

            IReadOnlyList<InvariantViolation> violations = checker.Check(new InvariantContext(HealthyStockpiles()));

            Assert.AreEqual(1, violations.Count);
            Assert.AreEqual("I99", violations[0].InvariantId);
        }

        [Test]
        public void Constructor_ReglaNula_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new InvariantChecker(new IInvariantRule[] { null }));
        }

        [Test]
        public void Check_ContextoNulo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentNullException>(() => InvariantChecker.CreateDefault().Check(null));
        }

        [Test]
        public void InvariantViolation_SinId_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new InvariantViolation("", "mensaje"));
        }

        private sealed class AlwaysFailsRule : IInvariantRule
        {
            public string InvariantId => "I99";

            public void Check(InvariantContext context, List<InvariantViolation> violations) =>
                violations.Add(new InvariantViolation(InvariantId, "regla de prueba"));
        }
    }
}
