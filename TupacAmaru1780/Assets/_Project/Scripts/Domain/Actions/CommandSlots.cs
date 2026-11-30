using System.Collections.Generic;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Las 12 casillas fijas del panel de órdenes más las 3 de líder, con su atajo (decisión 22-10; 01_GDD §18.7; 13_Wireframes §6).
    /// Cada orden va siempre en el mismo lugar. Hoy solo <i>Mover</i> tiene casilla asignada (decisión 31-10); las demás quedan vacías
    /// en su posición y cada historia asigna la suya: 2 Atacar · 3 Fortificar · 5 Forrajear ⇄ Abastecerse · 6 Montar/Desmontar ·
    /// 7 Equipar material · 8 Marcha forzada (decisión 28-11) · 9 Ocultarse · 10 Repartir carga · 11 Trabajar. Las casillas 4 (Patrullar)
    /// y 12 (Construir) están reservadas y ocultas.
    /// </summary>
    public static class CommandSlots
    {
        /// <summary>
        /// Teclas de otros sistemas (01_GDD §18.7, TC-CMD-03): cámara <c>WASD</c> y <c>Q</c>/<c>E</c>, rejilla <c>G</c>, ocultarse <c>O</c>,
        /// <c>C</c>, <c>Tab</c>, <c>Espacio</c> y <c>Esc</c>. Ningún atajo del panel puede ser una de ellas.
        /// </summary>
        public static readonly IReadOnlyCollection<string> ConflictingKeys = new[]
        {
            "w", "a", "s", "d", "q", "e", "g", "o", "c", "tab", "space", "escape"
        };

        private static readonly CommandSlot[] Table =
        {
            // Fila 1 · movimiento y ataque
            new CommandSlot(1, "1", "1", CommandSlotKind.Action, UnitActionId.Move),
            new CommandSlot(2, "2", "2", CommandSlotKind.Action),
            new CommandSlot(3, "3", "3", CommandSlotKind.Action),
            new CommandSlot(4, "4", "4", CommandSlotKind.Reserved),

            // Fila 2 · acciones de toda unidad
            new CommandSlot(5, "5", "5", CommandSlotKind.Action, UnitActionId.Forage),
            new CommandSlot(6, "6", "6", CommandSlotKind.Action, UnitActionId.Mount),
            new CommandSlot(7, "7", "7", CommandSlotKind.Action, UnitActionId.Equip),
            new CommandSlot(8, "8", "8", CommandSlotKind.Action, UnitActionId.ForcedMarch),

            // Fila 3 · acciones condicionadas
            new CommandSlot(9, "9", "9", CommandSlotKind.Action),
            new CommandSlot(10, "0", "0", CommandSlotKind.Action),
            new CommandSlot(11, "minus", "-", CommandSlotKind.Action, UnitActionId.Work),
            new CommandSlot(12, "equals", "=", CommandSlotKind.Reserved),

            // Habilidades de líder
            new CommandSlot(13, "f1", "F1", CommandSlotKind.Leader),
            new CommandSlot(14, "f2", "F2", CommandSlotKind.Leader),
            new CommandSlot(15, "f3", "F3", CommandSlotKind.Leader)
        };

        /// <summary>Las 15 casillas por número (1–12 cuadrícula, 13–15 líder).</summary>
        public static IReadOnlyList<CommandSlot> All => Table;

        /// <summary>La casilla que ocupa una acción; <c>false</c> si ninguna la tiene asignada.</summary>
        public static bool TryGetSlotOf(UnitActionId action, out CommandSlot slot)
        {
            foreach (CommandSlot candidate in Table)
            {
                if (candidate.Action != action) continue;
                slot = candidate;
                return true;
            }

            slot = null;
            return false;
        }
    }
}
