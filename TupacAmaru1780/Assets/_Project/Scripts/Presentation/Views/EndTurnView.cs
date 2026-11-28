using System;
using TupacAmaru.Presentation.Controllers;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Botón «Terminar turno» y su aviso (US-08; 13_Wireframes §7, Z5b: abajo a la derecha). IMGUI provisional hasta el HUD de US-11, con
    /// los textos del wireframe aprobado: «Terminar turno», «Hay n unidades sin órdenes.» y «Revisar (Tab)». El botón se deshabilita cuando no se
    /// puede terminar el turno. No decide nada: llama al <see cref="EndTurnController"/>.
    /// </summary>
    public sealed class EndTurnView : MonoBehaviour
    {
        private const float ButtonWidth = 160f;
        private const float ButtonHeight = 36f;
        private const float Margin = 12f;

        private EndTurnController _controller;
        private GUIStyle _promptStyle;

        public void Configure(EndTurnController controller)
        {
            _controller = controller != null ? controller : throw new ArgumentNullException(nameof(controller));
        }

        private void OnGUI()
        {
            if (_controller == null) return;

            bool previous = GUI.enabled;
            GUI.enabled = _controller.CanEndTurn;
            var button = new Rect(Screen.width - ButtonWidth - Margin, Screen.height - ButtonHeight - Margin, ButtonWidth, ButtonHeight);
            GuiBlock.Register(button);
            if (GUI.Button(button, "Terminar turno")) _controller.RequestEndTurn();
            GUI.enabled = previous;

            if (_controller.IsConfirming) DrawPrompt(button);
        }

        // 13 §7: «⚑ Hay <n> unidades sin órdenes.» con [Revisar (Tab)] y [Terminar turno].
        private void DrawPrompt(Rect anchor)
        {
            if (_promptStyle == null)
                _promptStyle = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, wordWrap = true, fontSize = 13 };

            const float width = 280f;
            const float height = 96f;
            var box = new Rect(anchor.xMax - width, anchor.y - height - 8f, width, height);
            GUI.Box(box, $"Hay {_controller.UnitsWithoutOrders} unidades sin órdenes.", _promptStyle);
            GuiBlock.Register(box);

            float half = (width - 30f) * 0.5f;
            if (GUI.Button(new Rect(box.x + 10f, box.yMax - 38f, half, 28f), "Revisar (Tab)")) _controller.Review();
            if (GUI.Button(new Rect(box.xMax - 10f - half, box.yMax - 38f, half, 28f), "Terminar turno")) _controller.Confirm();
        }
    }
}
