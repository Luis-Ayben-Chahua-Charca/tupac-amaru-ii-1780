using System;
using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Text;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Resolución de textos por clave (#138; 11_TDD §6.18; 04_Guion §12): TC-TEXT-01 (clave existente), TC-TEXT-02 (parámetros) y
    /// TC-TEXT-03 (clave faltante → <c>⟦clave⟧</c>, también en la build). Los textos de las pruebas están copiados de 04_Guion.
    /// </summary>
    public class TextTableTests
    {
        private static TextTable Table(params (string key, string text)[] entries)
        {
            var list = new List<KeyValuePair<string, string>>();
            foreach ((string key, string text) in entries) list.Add(new KeyValuePair<string, string>(key, text));
            return new TextTable(list);
        }

        // ---------- TC-TEXT-01 ----------

        [Test]
        public void Resolve_ClaveExistente_DevuelveSuTexto() // TC-TEXT-01 · 04 §12.2
        {
            TextTable table = Table(("res.maiz", "Maíz"), ("res.papa", "Papa"));

            Assert.AreEqual("Maíz", table.Resolve("res.maiz"));
            Assert.AreEqual("Papa", table.Resolve("res.papa"));
        }

        [Test]
        public void Contains_DistingueClavesExistentesDeFaltantes()
        {
            TextTable table = Table(("res.maiz", "Maíz"));

            Assert.IsTrue(table.Contains("res.maiz"));
            Assert.IsFalse(table.Contains("res.papa"));
            Assert.IsFalse(table.Contains(""));
            Assert.IsFalse(table.Contains(null));
        }

        [Test]
        public void Resolve_LasClavesDistinguenMayusculas()
        {
            TextTable table = Table(("E-01a", "aviso"), ("E-01A", "otro"));

            Assert.AreEqual("aviso", table.Resolve("E-01a"));
            Assert.AreEqual("otro", table.Resolve("E-01A"));
        }

        [Test]
        public void Resolve_TextoSinLlaves_DevuelveElMismoTextoSinCopiarlo()
        {
            TextTable table = Table(("move.noPath", "No hay camino hasta allí."));

            Assert.AreSame(table.Resolve("move.noPath"), table.Resolve("move.noPath", new TextArg("n", 3)));
        }

        // ---------- TC-TEXT-02 ----------

        [Test]
        public void Resolve_ConParametros_SustituyeCadaUno() // TC-TEXT-02 · 04 §6 N-02
        {
            TextTable table = Table(("n02", "{lider} se retira a Tinta. Volverá en {n} turnos."));

            string text = table.Resolve("n02", new TextArg("lider", "Pumacahua"), new TextArg("n", 3));

            Assert.AreEqual("Pumacahua se retira a Tinta. Volverá en 3 turnos.", text);
        }

        [Test]
        public void Resolve_ParametroRepetido_SeSustituyeEnCadaAparicion() // TC-TEXT-02 · 04 §4 E-02b
        {
            TextTable table = Table(("e02b", "La unidad de {pueblo} se retira a su pueblo. {pueblo} tendrá un comunero menos para enviar."));

            string text = table.Resolve("e02b", new TextArg("pueblo", "Tinta"));

            Assert.AreEqual("La unidad de Tinta se retira a su pueblo. Tinta tendrá un comunero menos para enviar.", text);
        }

        [Test]
        public void Resolve_ParametroSinValor_QuedaVisibleComoEstaEscrito()
        {
            TextTable table = Table(("t", "Volverá en {n} turnos."));

            Assert.AreEqual("Volverá en {n} turnos.", table.Resolve("t"));
            Assert.AreEqual("Volverá en {n} turnos.", table.Resolve("t", new TextArg("pueblo", "Tinta")));
        }

        [Test]
        public void Resolve_ParametrosDeMas_SeIgnoran()
        {
            TextTable table = Table(("t", "Hola {n}."));

            Assert.AreEqual("Hola 2.", table.Resolve("t", new TextArg("n", 2), new TextArg("pueblo", "Tinta")));
        }

        [Test]
        public void Resolve_NombreDeParametroDistingueMayusculas()
        {
            TextTable table = Table(("t", "{N} y {n}"));

            Assert.AreEqual("{N} y 7", table.Resolve("t", new TextArg("n", 7)));
        }

        [Test]
        public void Resolve_ValorConLlaves_NoSeVuelveASustituir()
        {
            TextTable table = Table(("t", "{a} {b}"));

            string text = table.Resolve("t", new TextArg("a", "{b}"), new TextArg("b", "listo"));

            Assert.AreEqual("{b} listo", text);
        }

        [Test]
        public void Resolve_LlavesSueltas_NoRompenLaSustitucion()
        {
            TextTable table = Table(("sinCerrar", "Hola {n"), ("vacias", "a {} b {n}"), ("anidada", "{ {n}"));

            Assert.AreEqual("Hola {n", table.Resolve("sinCerrar", new TextArg("n", 1)));
            Assert.AreEqual("a {} b 1", table.Resolve("vacias", new TextArg("n", 1)));
            Assert.AreEqual("{ 1", table.Resolve("anidada", new TextArg("n", 1)));
        }

        [Test]
        public void TextArg_ConEnteroNegativo_UsaCulturaInvariante()
        {
            Assert.AreEqual("-4", new TextArg("n", -4).Value);
        }

        [Test]
        public void TextArg_SinNombre_Lanza()
        {
            Assert.Throws<ArgumentException>(() => new TextArg("", "x"));
            Assert.Throws<ArgumentException>(() => new TextArg(null, "x"));
        }

        // ---------- TC-TEXT-03 ----------

        [Test]
        public void Resolve_ClaveFaltante_DevuelveElMarcador() // TC-TEXT-03 · 04 §12.1 (también en la build)
        {
            TextTable table = Table(("res.maiz", "Maíz"));

            Assert.AreEqual("⟦move.noPath⟧", table.Resolve("move.noPath"));
            Assert.AreEqual("⟦place.nuevo⟧", table.Resolve("place.nuevo", new TextArg("n", 1)));
        }

        [Test]
        public void Resolve_ClaveVaciaONula_DevuelveMarcadorSinLanzar()
        {
            TextTable table = Table(("res.maiz", "Maíz"));

            Assert.AreEqual("⟦⟧", table.Resolve(""));
            Assert.AreEqual("⟦⟧", table.Resolve(null));
        }

        // ---------- Construcción ----------

        [Test]
        public void Constructor_ClaveRepetida_LanzaNombrandoLaClave()
        {
            var ex = Assert.Throws<ArgumentException>(() => Table(("res.maiz", "Maíz"), ("res.maiz", "Choclo")));

            StringAssert.Contains("res.maiz", ex.Message);
        }

        [Test]
        public void Constructor_ClaveVacia_Lanza()
        {
            Assert.Throws<ArgumentException>(() => Table(("", "texto")));
            Assert.Throws<ArgumentException>(() => Table(("  ", "texto")));
        }

        [Test]
        public void Constructor_ClaveSinTexto_LanzaNombrandoLaClave()
        {
            var ex = Assert.Throws<ArgumentException>(() => Table(("move.noPath", "")));

            StringAssert.Contains("move.noPath", ex.Message);
        }

        [Test]
        public void Constructor_EntradasNulas_Lanza()
        {
            Assert.Throws<ArgumentNullException>(() => new TextTable(null));
        }

        // ---------- Clave base y variantes (04 §12.1) ----------

        [Test]
        public void HasKeyOrVariants_ClaveBaseConVariantes_EsVerdadero()
        {
            TextTable table = Table(("E-01.preparado", "a"), ("E-01.noPreparado", "b"), ("E-00", "c"));

            Assert.IsTrue(table.HasKeyOrVariants("E-01"));
            Assert.IsTrue(table.HasKeyOrVariants("E-00"));
        }

        [Test]
        public void HasKeyOrVariants_PrefijoSinPunto_NoEsVariante()
        {
            TextTable table = Table(("E-01a", "aviso"), ("E-010", "otro"));

            Assert.IsFalse(table.HasKeyOrVariants("E-01"));
            Assert.IsFalse(table.HasKeyOrVariants("E-02"));
            Assert.IsFalse(table.HasKeyOrVariants(""));
            Assert.IsFalse(table.HasKeyOrVariants(null));
        }

        [Test]
        public void Keys_ListaTodasLasClaves()
        {
            TextTable table = Table(("a", "1"), ("b", "2"));

            CollectionAssert.AreEquivalent(new[] { "a", "b" }, new List<string>(table.Keys));
            Assert.AreEqual(2, table.Count);
        }
    }
}
