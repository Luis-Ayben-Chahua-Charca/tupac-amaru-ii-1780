using System;
using TupacAmaru.Domain.Text;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Arma el tooltip de un botón del panel (13_Wireframes §6; 04_Guion §12.8): <c>nombre · atajo</c> si la acción está habilitada y
    /// <c>nombre · atajo · razón</c> si no. Son dos claves para que una acción habilitada no deje un «·» colgando. El nombre y la razón
    /// llegan ya resueltos desde el catálogo; el atajo es la tecla tal como se muestra y no es un texto del catálogo. Una clave que
    /// falta se ve como <c>⟦clave⟧</c>.
    /// </summary>
    public static class ActionTooltip
    {
        /// <param name="shortcutLabel">La tecla como se muestra (<c>1</c>, <c>-</c>, <c>F1</c>…).</param>
        /// <param name="reasonKey">Clave de la razón de la deshabilitación; <c>null</c> si la acción está disponible.</param>
        public static string Build(ITextProvider texts, UnitActionId action, string shortcutLabel, string reasonKey) =>
            Build(texts, ActionTextKeys.NameOf(action), shortcutLabel, reasonKey);

        /// <summary>Igual, con la clave del nombre ya elegida (acciones cuyo nombre cambia, <see cref="IUnitActionLabel"/>).</summary>
        public static string Build(ITextProvider texts, string nameKey, string shortcutLabel, string reasonKey)
        {
            if (texts == null) throw new ArgumentNullException(nameof(texts));

            var name = new TextArg("accion", texts.Resolve(nameKey));
            var shortcut = new TextArg("atajo", shortcutLabel);
            if (string.IsNullOrEmpty(reasonKey)) return texts.Resolve(ActionTextKeys.TooltipEnabled, name, shortcut);

            return texts.Resolve(ActionTextKeys.Tooltip, name, shortcut, new TextArg("razon", texts.Resolve(reasonKey)));
        }
    }
}
