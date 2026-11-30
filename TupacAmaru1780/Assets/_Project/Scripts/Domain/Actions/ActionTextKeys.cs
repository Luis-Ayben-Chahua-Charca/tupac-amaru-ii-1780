namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Claves de texto del panel de órdenes (04_Guion §12.8; decisión 31-10). El nombre de una acción es <c>action.&lt;id&gt;</c> con el
    /// id en camelCase (<c>action.move</c>). Los textos viven en el catálogo; aquí solo las claves.
    /// </summary>
    public static class ActionTextKeys
    {
        /// <summary>Tooltip de una acción deshabilitada: <c>{accion} · {atajo} · {razon}</c>.</summary>
        public const string Tooltip = "ui.action.tooltip";

        /// <summary>Tooltip de una acción habilitada: <c>{accion} · {atajo}</c> (sin razón, sin «·» colgando).</summary>
        public const string TooltipEnabled = "ui.action.tooltipEnabled";

        /// <summary>Mensaje de una orden que espera objetivo: «Elige el objetivo · Esc cancela».</summary>
        public const string PickTarget = "ui.order.pickTarget";

        /// <summary>Pista del clic derecho con una previsualización activa: «Clic derecho otra vez para confirmar · Esc cancela». Reemplaza a <see cref="PickTarget"/>.</summary>
        public const string ConfirmTarget = "ui.order.confirmTarget";

        /// <summary>Nombre de la casilla 11 cuando la unidad ya trabaja: «Dejar el trabajo» (04 §12.19, #9).</summary>
        public const string StopWork = "action.stopWork";

        /// <summary>Nombre de la casilla 5 junto a un Depósito propio: «Abastecerse» (04 §12.20, #30).</summary>
        public const string Resupply = "action.resupply";

        /// <summary>Nombre de la casilla 6 con la unidad montada: «Desmontar» (04 §12.21, #34).</summary>
        public const string Dismount = "action.dismount";

        private const string NamePrefix = "action.";

        /// <summary>Clave del nombre de una acción: <c>action.move</c> para <see cref="UnitActionId.Move"/>.</summary>
        public static string NameOf(UnitActionId action)
        {
            string id = action.ToString();
            return NamePrefix + char.ToLowerInvariant(id[0]) + id.Substring(1);
        }
    }
}
