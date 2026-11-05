using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>Reserva general: tope, gasto atómico y nunca negativo (US-10; 12_Plan §4.8).</summary>
    public class ResourcePoolTests
    {
        [Test]
        public void TrySpend_DiezUnidadesUnTurnoEnLaCiudad_ComidaBajaCinco()
        {
            // TC-RES-01 (#10: aritmética del gasto; el caso con unidades se prueba en #30, TC-RAT-01).
            // 03_Balance §7.1: Abastecido consume 0,5 por unidad y turno; §7.4: reserva inicial de Comida 40.
            ResourcePool pool = EconomyFixture.InitialPool();
            ResourceCost cost = ResourceCost.None.With(ResourceType.Food, Fixed4.Half * 10);

            bool spent = pool.TrySpend(cost);

            Assert.IsTrue(spent);
            Assert.AreEqual(Fixed4.FromUnits(35), pool.Get(ResourceType.Food));
        }

        [Test]
        public void TrySpend_GastarTodoExacto_QuedaEnCeroYNoEnNegativo()
        {
            // TC-RES-04: el presupuesto exacto es válido; 03_Balance §7.4 (Metal 6).
            ResourcePool pool = EconomyFixture.InitialPool();

            bool spent = pool.TrySpend(ResourceCost.None.With(ResourceType.Metal, Fixed4.FromUnits(6)));

            Assert.IsTrue(spent);
            Assert.AreEqual(Fixed4.Zero, pool.Get(ResourceType.Metal));
        }

        [Test]
        public void TrySpend_UnCuartoMasDeLoQueHay_RechazaYNoCambiaNada()
        {
            // TC-RES-04: nunca < 0. 03_Balance §7.4 (Metal 6).
            ResourcePool pool = EconomyFixture.InitialPool();
            Fixed4 overBudget = Fixed4.FromUnits(6) + Fixed4.Quarter;

            bool spent = pool.TrySpend(ResourceCost.None.With(ResourceType.Metal, overBudget));

            Assert.IsFalse(spent);
            Assert.AreEqual(Fixed4.FromUnits(6), pool.Get(ResourceType.Metal));
        }

        [Test]
        public void TrySpend_UnRecursoInsuficiente_NoDescuentaNadaDeLosDemas()
        {
            // TC-RES-06: gasto multi-recurso atómico. 03_Balance §7.4 (Comida 40, Metal 6).
            ResourcePool pool = EconomyFixture.InitialPool();
            ResourceCost cost = ResourceCost.None
                .With(ResourceType.Food, Fixed4.FromUnits(5))
                .With(ResourceType.Metal, Fixed4.FromUnits(10));

            bool spent = pool.TrySpend(cost);

            Assert.IsFalse(spent);
            Assert.AreEqual(Fixed4.FromUnits(40), pool.Get(ResourceType.Food));
            Assert.AreEqual(Fixed4.FromUnits(6), pool.Get(ResourceType.Metal));
        }

        [Test]
        public void TrySpend_VariosRecursosQueAlcanzan_DescuentaTodos()
        {
            // TC-RES-06 (caso feliz). 03_Balance §7.4.
            ResourcePool pool = EconomyFixture.InitialPool();
            ResourceCost cost = ResourceCost.None
                .With(ResourceType.Wood, Fixed4.FromUnits(3))
                .With(ResourceType.Textiles, Fixed4.FromUnits(2));

            Assert.IsTrue(pool.TrySpend(cost));
            Assert.AreEqual(Fixed4.FromUnits(7), pool.Get(ResourceType.Wood));
            Assert.AreEqual(Fixed4.FromUnits(4), pool.Get(ResourceType.Textiles));
        }

        [Test]
        public void TrySpend_CostoVacio_EsValidoYNoCambiaNada()
        {
            ResourcePool pool = EconomyFixture.InitialPool();

            Assert.IsTrue(pool.TrySpend(ResourceCost.None));
            Assert.AreEqual(Fixed4.FromUnits(40), pool.Get(ResourceType.Food));
        }

        [Test]
        public void Add_SuperaElTope_SeAplicaElTopeYSeDevuelveLoQueEntro()
        {
            // TC-RES-07: lo que pasa del tope se pierde. 03_Balance §7.4 (Comida 40, tope 100).
            ResourcePool pool = EconomyFixture.InitialPool();

            Fixed4 added = pool.Add(ResourceType.Food, Fixed4.FromUnits(70));

            Assert.AreEqual(Fixed4.FromUnits(60), added);
            Assert.AreEqual(Fixed4.FromUnits(100), pool.Get(ResourceType.Food));
        }

        [Test]
        public void Add_ConTopeLleno_NoEntraNadaYNoLanza()
        {
            // TC-RES-07. 03_Balance §7.4 (Madera, tope 50).
            var pool = new ResourcePool(EconomyFixture.Caps());
            pool.Add(ResourceType.Wood, Fixed4.FromUnits(50));

            Fixed4 added = pool.Add(ResourceType.Wood, Fixed4.One);

            Assert.AreEqual(Fixed4.Zero, added);
            Assert.AreEqual(Fixed4.FromUnits(50), pool.Get(ResourceType.Wood));
        }

        [Test]
        public void Add_HastaElTopeExacto_EntraTodo()
        {
            var pool = new ResourcePool(EconomyFixture.Caps());

            Fixed4 added = pool.Add(ResourceType.Powder, Fixed4.FromUnits(50));

            Assert.AreEqual(Fixed4.FromUnits(50), added);
        }

        [Test]
        public void Add_Negativo_LanzaExcepcion()
        {
            var pool = new ResourcePool(EconomyFixture.Caps());

            Assert.Throws<ArgumentException>(() => pool.Add(ResourceType.Food, Fixed4.FromQuarters(-1)));
        }

        [Test]
        public void AddAll_AplicaElTopeDeCadaRecursoPorSeparado()
        {
            // TC-RES-07 con varios recursos. 03_Balance §7.4: topes 100 y 50.
            ResourcePool pool = EconomyFixture.InitialPool();
            ResourceCost income = ResourceCost.None
                .With(ResourceType.Food, Fixed4.FromUnits(10))
                .With(ResourceType.Metal, Fixed4.FromUnits(100));

            ResourceCost added = pool.AddAll(income);

            Assert.AreEqual(Fixed4.FromUnits(10), added.Get(ResourceType.Food));
            Assert.AreEqual(Fixed4.FromUnits(44), added.Get(ResourceType.Metal)); // 50 − 6
            Assert.AreEqual(Fixed4.FromUnits(50), pool.Get(ResourceType.Food));
            Assert.AreEqual(Fixed4.FromUnits(50), pool.Get(ResourceType.Metal));
        }

        [Test]
        public void Constructor_ReservaNueva_EmpiezaEnCero()
        {
            var pool = new ResourcePool(EconomyFixture.Caps());

            for (int i = 0; i < ResourceTypes.Count; i++)
                Assert.AreEqual(Fixed4.Zero, pool.Get(ResourceTypes.At(i)));
        }

        [Test]
        public void CapOf_DevuelveElTopeDeLaDefinicion()
        {
            // 03_Balance §7.4: Comida 100; el resto 50.
            var pool = new ResourcePool(EconomyFixture.Caps());

            Assert.AreEqual(Fixed4.FromUnits(100), pool.CapOf(ResourceType.Food));
            Assert.AreEqual(Fixed4.FromUnits(50), pool.CapOf(ResourceType.Textiles));
        }

        [Test]
        public void Constructor_FaltaUnTope_LanzaExcepcionConElRecurso()
        {
            var caps = EconomyFixture.Caps();
            caps.RemoveAt(2); // Metal

            var ex = Assert.Throws<ArgumentException>(() => new ResourcePool(caps));
            StringAssert.Contains("Metal", ex.Message);
        }

        [Test]
        public void Constructor_TopeRepetido_LanzaExcepcion()
        {
            var caps = EconomyFixture.Caps();
            caps.Add(new ResourceCapRules(ResourceType.Food, Fixed4.FromUnits(10)));

            Assert.Throws<ArgumentException>(() => new ResourcePool(caps));
        }

        [Test]
        public void ResourceCapRules_TopeEnCero_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => new ResourceCapRules(ResourceType.Food, Fixed4.Zero));
        }

        [Test]
        public void Restore_EscribeElValorTalCual()
        {
            // Cargar una partida: no valida signo ni tope; InvariantChecker (I2) lo detecta.
            var pool = new ResourcePool(EconomyFixture.Caps());

            pool.Restore(ResourceType.Food, Fixed4.FromQuarters(-4));

            Assert.AreEqual(Fixed4.FromQuarters(-4), pool.Get(ResourceType.Food));
        }
    }
}
