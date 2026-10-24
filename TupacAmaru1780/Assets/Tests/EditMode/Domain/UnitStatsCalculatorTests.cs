using System;
using NUnit.Framework;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Tests.EditMode
{
    // TC-UNIT-01: estadísticas = base + equipamiento + montura + profesión, un solo cálculo, valores de datos.
    public class UnitStatsCalculatorTests
    {
        private static readonly UnitCatalog Catalog = UnitTestCatalog.Build();

        private static UnitStats Compute(string unitId, UnitLoadout loadout) =>
            UnitStatsCalculator.Compute(Catalog.GetUnit(unitId), loadout, Catalog);

        private static UnitStats Expected(int hp, int attack, int defense, int movement, int vision, int range) =>
            new UnitStats(hp, attack, defense, Fixed4.FromUnits(movement), vision, range);

        // ---------- rebeldes: 03_Balance §4.5 ----------

        [Test]
        public void Compute_ComuneroSinObjetos_EsLaBase()
        {
            // 03_Balance §4.1: PV 10, Atq 3, Def 1, Mov 3, Vis 2, Rango 1
            Assert.AreEqual(Expected(10, 3, 1, 3, 2, 1), Compute(UnitIds.Comunero, UnitLoadout.Empty));
        }

        [Test]
        public void Compute_ComuneroLanzaCaballoPastor_SumaBaseEquipamientoMonturaYProfesion()
        {
            // TC-UNIT-01 y 03_Balance §4.5 (Jinete): Atq 3+2, Mov 3+2, Vis 2+1; el Pastor no suma estadísticas (§4.4)
            var loadout = new UnitLoadout(UnitTestCatalog.Spear, UnitTestCatalog.Horse, UnitTestCatalog.Shepherd);
            Assert.AreEqual(Expected(10, 5, 1, 5, 3, 1), Compute(UnitIds.Comunero, loadout));
        }

        [Test]
        public void Compute_Lancero_AtaqueCinco()
        {
            // 03_Balance §4.5: Lancero 10/5/1/3/2/1
            var loadout = UnitLoadout.Empty.WithEquipment(UnitTestCatalog.Spear);
            Assert.AreEqual(Expected(10, 5, 1, 3, 2, 1), Compute(UnitIds.Comunero, loadout));
        }

        [Test]
        public void Compute_Hondero_RangoDos()
        {
            // 03_Balance §4.5: Hondero 10/3/1/3/2/2
            var loadout = UnitLoadout.Empty.WithEquipment(UnitTestCatalog.Sling);
            Assert.AreEqual(Expected(10, 3, 1, 3, 2, 2), Compute(UnitIds.Comunero, loadout));
        }

        [Test]
        public void Compute_MosqueteroRebelde_AtaqueSeisRangoDos()
        {
            // 03_Balance §4.5: Mosquetero (rebelde) 10/6/1/3/2/2
            var loadout = UnitLoadout.Empty.WithEquipment(UnitTestCatalog.Musket);
            Assert.AreEqual(Expected(10, 6, 1, 3, 2, 2), Compute(UnitIds.Comunero, loadout));
        }

        [Test]
        public void Compute_Explorador_VisionFijaCincoYMasUnMovimiento()
        {
            // 03_Balance §4.5: Explorador 10/2/1/4/5/1 (visión 5 fija la base; +1 movimiento; −1 ataque)
            var loadout = UnitLoadout.Empty.WithEquipment(UnitTestCatalog.ScoutKit);
            Assert.AreEqual(Expected(10, 2, 1, 4, 5, 1), Compute(UnitIds.Comunero, loadout));
        }

        [Test]
        public void Compute_ExploradorACaballo_LaMonturaSumaSobreLaVisionFija()
        {
            // 03_Balance §4.5: Explorador a caballo 10/2/1/6/6/1 (visión 5 fija + 1 del caballo; mov 3+1+2)
            var loadout = new UnitLoadout(UnitTestCatalog.ScoutKit, UnitTestCatalog.Horse, null);
            Assert.AreEqual(Expected(10, 2, 1, 6, 6, 1), Compute(UnitIds.Comunero, loadout));
        }

        [Test]
        public void Compute_Arriero_MovimientoFijoCinco()
        {
            // 03_Balance §4.5: Arriero 10/1/1/5/2/1 (alforjas: −2 Atq y movimiento fijo 5; el animal de carga no suma)
            var loadout = new UnitLoadout(UnitTestCatalog.Saddlebags, UnitTestCatalog.PackAnimal, null);
            Assert.AreEqual(Expected(10, 1, 1, 5, 2, 1), Compute(UnitIds.Comunero, loadout));
        }

        // ---------- realistas: 03_Balance §4.6 (composición por defecto de cada tipo) ----------

        [TestCase(UnitIds.LineSoldier, 10, 7, 2, 3, 2, 2)]    // §4.6: Soldado de línea
        [TestCase(UnitIds.Dragoon, 10, 6, 2, 5, 3, 1)]        // §4.6: Dragón (+2 de carga es de combate, no de estadística)
        [TestCase(UnitIds.SpearAuxiliary, 10, 5, 1, 3, 2, 1)] // §4.6: Auxiliar indígena de lanza
        [TestCase(UnitIds.Militia, 9, 3, 1, 3, 2, 1)]         // §4.6: Milicia del Cusco, PV 9
        [TestCase(UnitIds.Lookout, 4, 0, 0, 0, 4, 0)]         // §4.6: Vigía, estático
        public void Compute_TipoRealistaConSuComposicionPorDefecto_CoincideConLaTabla(
            string unitId, int hp, int attack, int defense, int movement, int vision, int range)
        {
            UnitRules unit = Catalog.GetUnit(unitId);
            UnitStats stats = UnitStatsCalculator.Compute(unit, UnitLoadout.FromDefaults(unit), Catalog);
            Assert.AreEqual(Expected(hp, attack, defense, movement, vision, range), stats);
        }

        // ---------- reglas del cálculo ----------

        [Test]
        public void Compute_ValoresSolosSeLeenDelCatalogo_NoDelOrdenDeLasLlamadas()
        {
            var a = UnitLoadout.Empty.WithEquipment(UnitTestCatalog.Spear).WithMount(UnitTestCatalog.Horse);
            var b = UnitLoadout.Empty.WithMount(UnitTestCatalog.Horse).WithEquipment(UnitTestCatalog.Spear);
            Assert.AreEqual(Compute(UnitIds.Comunero, a), Compute(UnitIds.Comunero, b));
        }

        [Test]
        public void Compute_BonoNegativoQueSuperaLaBase_NoBajaDeCero()
        {
            // El vigía tiene Atq 0 (§4.6) y el Equipo de explorador resta 1 (§4.2): el resultado se queda en 0.
            var loadout = UnitLoadout.Empty.WithEquipment(UnitTestCatalog.ScoutKit);
            Assert.AreEqual(0, Compute(UnitIds.Lookout, loadout).Attack);
        }

        [Test]
        public void Compute_ObjetoInexistente_Lanza()
        {
            var loadout = UnitLoadout.Empty.WithEquipment("no_existe");
            Assert.Throws<ArgumentException>(() => Compute(UnitIds.Comunero, loadout));
        }

        [Test]
        public void FromDefaults_UnidadSinComposicion_EsVacia()
        {
            UnitLoadout loadout = UnitLoadout.FromDefaults(Catalog.GetUnit(UnitIds.Comunero));
            Assert.IsNull(loadout.EquipmentId);
            Assert.IsNull(loadout.MountId);
            Assert.IsNull(loadout.ProfessionId);
        }

        [Test]
        public void FromDefaults_Dragon_TraeLanzaCaballoYFormacion()
        {
            UnitLoadout loadout = UnitLoadout.FromDefaults(Catalog.GetUnit(UnitIds.Dragoon));
            Assert.AreEqual(UnitTestCatalog.Spear, loadout.EquipmentId);
            Assert.AreEqual(UnitTestCatalog.Horse, loadout.MountId);
            Assert.AreEqual(UnitTestCatalog.MilitaryTraining, loadout.ProfessionId);
        }
    }
}
