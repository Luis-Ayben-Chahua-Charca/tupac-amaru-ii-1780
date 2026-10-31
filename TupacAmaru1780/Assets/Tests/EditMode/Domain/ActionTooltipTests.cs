using System.Collections.Generic;
using NUnit.Framework;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Text;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Tooltip del panel de órdenes (US-30; 13_Wireframes §6; 04_Guion §12.8): <c>nombre · atajo · razón</c> si está deshabilitada y
    /// <c>nombre · atajo</c> si no (TC-CMD-01, TC-CMD-03). Los textos de las pruebas están copiados de 04_Guion §12.5 y §12.8.
    /// </summary>
    public class ActionTooltipTests
    {
        private static TextTable Texts(params (string key, string text)[] extra)
        {
            var rows = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("action.move", "Mover"),
                new KeyValuePair<string, string>("ui.action.tooltip", "{accion} · {atajo} · {razon}"),
                new KeyValuePair<string, string>("ui.action.tooltipEnabled", "{accion} · {atajo}"),
                new KeyValuePair<string, string>("move.noMovementLeft", "Esta unidad ya no puede moverse este turno.")
            };
            foreach ((string key, string text) in extra) rows.Add(new KeyValuePair<string, string>(key, text));
            return new TextTable(rows);
        }

        [Test]
        public void Build_AccionHabilitada_NoDejaUnPuntoMedioColgando() // TC-CMD-01
        {
            string tooltip = ActionTooltip.Build(Texts(), UnitActionId.Move, "1", null);

            Assert.AreEqual("Mover · 1", tooltip);
        }

        [Test]
        public void Build_AccionDeshabilitada_AgregaLaRazonYaResuelta() // TC-CMD-01 y TC-CMD-03
        {
            string tooltip = ActionTooltip.Build(Texts(), UnitActionId.Move, "1", "move.noMovementLeft");

            Assert.AreEqual("Mover · 1 · Esta unidad ya no puede moverse este turno.", tooltip);
        }

        [Test]
        public void Build_AtajoConSimbolo_SeMuestraTalCual()
        {
            string tooltip = ActionTooltip.Build(Texts(), UnitActionId.Move, "-", null);

            Assert.AreEqual("Mover · -", tooltip);
        }

        [Test]
        public void Build_RazonSinTexto_SeVeLaClaveMarcada()
        {
            string tooltip = ActionTooltip.Build(Texts(), UnitActionId.Move, "1", "move.noPath");

            Assert.AreEqual("Mover · 1 · ⟦move.noPath⟧", tooltip);
        }

        [Test]
        public void Build_NombreSinTexto_SeVeLaClaveMarcada()
        {
            var texts = new TextTable(new[]
            {
                new KeyValuePair<string, string>("ui.action.tooltipEnabled", "{accion} · {atajo}")
            });

            Assert.AreEqual("⟦action.move⟧ · 1", ActionTooltip.Build(texts, UnitActionId.Move, "1", null));
        }

        [Test]
        public void Build_SinLaClaveDelTooltip_SeVeLaClaveMarcada()
        {
            var texts = new TextTable(new[] { new KeyValuePair<string, string>("action.move", "Mover") });

            Assert.AreEqual("⟦ui.action.tooltipEnabled⟧", ActionTooltip.Build(texts, UnitActionId.Move, "1", null));
            Assert.AreEqual("⟦ui.action.tooltip⟧", ActionTooltip.Build(texts, UnitActionId.Move, "1", "move.noPath"));
        }

        [Test]
        public void NameOf_Mover_EsActionMove()
        {
            Assert.AreEqual("action.move", ActionTextKeys.NameOf(UnitActionId.Move));
        }

        [Test]
        public void Claves_SonLasDeLaTablaDe04()
        {
            Assert.AreEqual("ui.action.tooltip", ActionTextKeys.Tooltip);
            Assert.AreEqual("ui.action.tooltipEnabled", ActionTextKeys.TooltipEnabled);
            Assert.AreEqual("ui.order.pickTarget", ActionTextKeys.PickTarget);
            Assert.AreEqual("ui.order.confirmTarget", ActionTextKeys.ConfirmTarget);
        }
    }
}
