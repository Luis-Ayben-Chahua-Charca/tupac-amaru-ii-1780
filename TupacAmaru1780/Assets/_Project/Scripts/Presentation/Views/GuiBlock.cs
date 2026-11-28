using TupacAmaru.Presentation.Layout;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Registra en <see cref="ScreenBlockers.Shared"/> la zona que ocupa un panel IMGUI, para que el clic sobre él no llegue también a la
    /// casilla de debajo (corrección de #30). Se llama desde <c>OnGUI</c> con el mismo <see cref="Rect"/> que se dibuja; solo cuenta el
    /// evento de repintado, una vez por fotograma.
    /// </summary>
    public static class GuiBlock
    {
        public static void Register(Rect area)
        {
            if (Event.current == null || Event.current.type != EventType.Repaint) return;
            ScreenBlockers.Shared.Add(Time.frameCount, area.x, area.y, area.width, area.height);
        }
    }
}
