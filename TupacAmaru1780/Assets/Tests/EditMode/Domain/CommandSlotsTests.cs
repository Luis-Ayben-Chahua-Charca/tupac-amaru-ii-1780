using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TupacAmaru.Domain.Actions;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Las casillas fijas del panel y sus atajos (US-30; decisión 22-10; 01_GDD §18.7): TC-CMD-03. Los atajos se leen de un
    /// <c>InputAction</c> en la presentación; aquí se prueba la tabla: 12 + 3 casillas, orden de fila, sin choques con otras teclas
    /// y las reservadas sin respuesta.
    /// </summary>
    public class CommandSlotsTests
    {
        [Test]
        public void All_TieneDoceCasillasFijasYTresDeLider() // TC-CMD-03
        {
            Assert.AreEqual(15, CommandSlots.All.Count);
            Assert.AreEqual(12, CommandSlots.All.Count(s => s.Kind != CommandSlotKind.Leader));
            Assert.AreEqual(3, CommandSlots.All.Count(s => s.Kind == CommandSlotKind.Leader));
        }

        [Test]
        public void All_LosAtajosSonLosDelDocumentoEnOrdenDeFila() // TC-CMD-03 · 01 §18.7
        {
            string[] expected = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "-", "=", "F1", "F2", "F3" };

            CollectionAssert.AreEqual(expected, CommandSlots.All.Select(s => s.Label).ToArray());
            CollectionAssert.AreEqual(
                new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "minus", "equals", "f1", "f2", "f3" },
                CommandSlots.All.Select(s => s.Shortcut).ToArray());
        }

        [Test]
        public void All_LosNumerosVanDeUnoAQuinceSinRepetirse()
        {
            CollectionAssert.AreEqual(Enumerable.Range(1, 15).ToArray(), CommandSlots.All.Select(s => s.Number).ToArray());
        }

        [Test]
        public void All_NingunAtajoSeRepiteNiChocaConOtroSistema() // TC-CMD-03: WASD, Q/E, G, O, C, Tab, Espacio, Esc
        {
            var shortcuts = CommandSlots.All.Select(s => s.Shortcut).ToList();

            Assert.AreEqual(shortcuts.Count, new HashSet<string>(shortcuts).Count, "Hay un atajo repetido.");
            foreach (string key in CommandSlots.ConflictingKeys)
                CollectionAssert.DoesNotContain(shortcuts, key);
        }

        [Test]
        public void ConflictingKeys_ListaLasTeclasDelDocumento()
        {
            CollectionAssert.AreEquivalent(
                new[] { "w", "a", "s", "d", "q", "e", "g", "o", "c", "tab", "space", "escape" },
                CommandSlots.ConflictingKeys);
        }

        [Test]
        public void All_PatrullarYConstruirEstanReservadasYNoResponden() // TC-CMD-03
        {
            CommandSlot patrol = CommandSlots.All[3];
            CommandSlot construct = CommandSlots.All[11];

            Assert.AreEqual(CommandSlotKind.Reserved, patrol.Kind);
            Assert.AreEqual(CommandSlotKind.Reserved, construct.Kind);
            Assert.IsFalse(patrol.Responds);
            Assert.IsFalse(construct.Responds);
        }

        [Test]
        public void All_LaCasillaOchoEsMarchaForzada() // decisión 28-11 (#30): la 8 deja de estar libre
        {
            CommandSlot march = CommandSlots.All[7];

            Assert.AreEqual(CommandSlotKind.Action, march.Kind);
            Assert.AreEqual(UnitActionId.ForcedMarch, march.Action);
            Assert.IsTrue(march.Responds);
        }

        [Test]
        public void All_HoyMoverForrajearMontarMarchaEquiparYTrabajarTienenCasilla_LasDemasQuedanVacias() // 31-10; 7 (#32); 11 (#9); 5 y 8 (#30); 6 (#34)
        {
            CollectionAssert.AreEqual(new[] { 1, 5, 6, 7, 8, 11 }, CommandSlots.All.Where(s => s.Responds).Select(s => s.Number).ToArray());
        }

        [Test]
        public void TryGetSlotOf_Equipar_EsLaCasillaSieteConLaTeclaSiete() // 01_GDD §18.7; #32
        {
            Assert.IsTrue(CommandSlots.TryGetSlotOf(UnitActionId.Equip, out CommandSlot slot));

            Assert.AreEqual(7, slot.Number);
            Assert.AreEqual("7", slot.Shortcut);
        }

        [Test]
        public void TryGetSlotOf_Mover_EsLaCasillaUnoConLaTeclaUno()
        {
            Assert.IsTrue(CommandSlots.TryGetSlotOf(UnitActionId.Move, out CommandSlot slot));

            Assert.AreEqual(1, slot.Number);
            Assert.AreEqual("1", slot.Shortcut);
            Assert.IsTrue(slot.Responds);
        }

        [Test]
        public void TryGetSlotOf_AccionSinCasilla_DevuelveFalso()
        {
            Assert.IsFalse(CommandSlots.TryGetSlotOf((UnitActionId)99, out CommandSlot slot));
            Assert.IsNull(slot);
        }

        [Test]
        public void All_CadaAccionDelCatalogoTieneCasilla() // el catálogo y la tabla no se desincronizan
        {
            foreach (IUnitAction action in ActionCatalog.Default().Actions)
                Assert.IsTrue(CommandSlots.TryGetSlotOf(action.Id, out _), action.Id.ToString());
        }
    }
}
