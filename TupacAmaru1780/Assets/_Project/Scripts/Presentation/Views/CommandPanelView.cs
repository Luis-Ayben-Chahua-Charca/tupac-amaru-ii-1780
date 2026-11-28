using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Presentation.Controllers;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Panel de órdenes provisional (US-30; 13_Wireframes §6): cuadrícula fija de 4 × 3 casillas abajo en el centro, con el patrón de
    /// <c>EndTurnView</c> (IMGUI hasta que el Design Master entregue ART-UI22 sobre el mismo <see cref="CommandPanelController"/>).
    /// Una casilla sin acción queda vacía en su posición; las reservadas (Patrullar, Construir) no se dibujan; la fila de líder solo
    /// existirá para los líderes. Una acción deshabilitada se ve atenuada y, al pulsarla, el controlador muestra su razón; la orden
    /// activa se marca con corchetes (no solo con color). El tooltip es «nombre · atajo» o «nombre · atajo · razón». No decide nada.
    /// </summary>
    public sealed class CommandPanelView : MonoBehaviour
    {
        private const int Columns = 4;
        private const int GridSlots = 12;
        private const float CellSize = 58f;
        private const float Gap = 4f;
        private const float Margin = 12f;
        private const float DisabledAlpha = 0.45f;

        private CommandPanelController _controller;
        private GUIStyle _buttonStyle;
        private GUIStyle _feedbackStyle;
        private GUIStyle _tooltipStyle;

        public void Configure(CommandPanelController controller)
        {
            _controller = controller != null ? controller : throw new ArgumentNullException(nameof(controller));
        }

        private void OnGUI()
        {
            if (_controller == null || !_controller.HasUnit) return;

            EnsureStyles();
            IReadOnlyList<CommandPanelController.Entry> entries = _controller.GetEntries();
            int rows = GridSlots / Columns;
            float width = Columns * CellSize + (Columns - 1) * Gap;
            float height = rows * CellSize + (rows - 1) * Gap;
            var origin = new Vector2((Screen.width - width) * 0.5f, Screen.height - height - Margin);

            var frame = new Rect(origin.x - Gap, origin.y - Gap, width + 2f * Gap, height + 2f * Gap);
            GUI.Box(frame, GUIContent.none);
            GuiBlock.Register(frame); // el clic en un botón no llega al mapa de debajo

            Color previous = GUI.color;
            foreach (CommandPanelController.Entry entry in entries)
            {
                CommandSlot slot = entry.Slot;
                if (slot.Number > GridSlots || slot.Kind == CommandSlotKind.Reserved) continue;

                int index = slot.Number - 1;
                var rect = new Rect(
                    origin.x + (index % Columns) * (CellSize + Gap), origin.y + (index / Columns) * (CellSize + Gap), CellSize, CellSize);

                if (!entry.HasAction)
                {
                    GUI.Box(rect, GUIContent.none);
                    continue;
                }

                string name = _controller.NameOf(entry);
                string text = entry.IsActive ? $"{slot.Label}\n[{name}]" : $"{slot.Label}\n{name}";
                GUI.color = entry.Enabled ? previous : new Color(previous.r, previous.g, previous.b, DisabledAlpha);
                if (GUI.Button(rect, new GUIContent(text, _controller.TooltipOf(entry)), _buttonStyle)) _controller.Activate(slot);
            }
            GUI.color = previous;

            string feedback = _controller.Feedback;
            if (!string.IsNullOrEmpty(feedback))
                GUI.Label(new Rect(origin.x - 120f, origin.y - 34f, width + 240f, 26f), feedback, _feedbackStyle);

            if (!string.IsNullOrEmpty(GUI.tooltip))
                GUI.Box(new Rect(origin.x - 120f, origin.y - (string.IsNullOrEmpty(feedback) ? 34f : 66f), width + 240f, 26f), GUI.tooltip, _tooltipStyle);
        }

        private void EnsureStyles()
        {
            if (_buttonStyle != null) return;

            _buttonStyle = new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleCenter, wordWrap = true, fontSize = 11 };
            _feedbackStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 13, fontStyle = FontStyle.Bold };
            _tooltipStyle = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 12 };
        }
    }
}
