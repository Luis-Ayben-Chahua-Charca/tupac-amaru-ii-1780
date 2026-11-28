using System.Collections.Generic;

namespace TupacAmaru.Presentation.Layout
{
    /// <summary>
    /// Zonas de la pantalla que ocupa la interfaz IMGUI (panel de órdenes, HUD, «Terminar turno», paneles de prueba): un clic dentro de
    /// ellas es de la interfaz y el mapa no lo recibe (<c>HexPointerInput</c>; corrección de #30). Las vistas registran cada fotograma lo
    /// que dibujaron; como el mapa lee el ratón en <c>Update</c>, antes del <c>OnGUI</c> del mismo fotograma, se consultan las zonas del
    /// fotograma anterior y las del actual. Una zona que deja de dibujarse deja de bloquear al fotograma siguiente. Coordenadas de GUI:
    /// origen arriba a la izquierda. C# puro.
    /// </summary>
    public sealed class ScreenBlockers
    {
        /// <summary>El registro que comparten las vistas y la entrada del puntero de la escena.</summary>
        public static readonly ScreenBlockers Shared = new ScreenBlockers();

        private readonly struct Area
        {
            public Area(float x, float y, float width, float height)
            {
                X = x;
                Y = y;
                Width = width;
                Height = height;
            }

            public float X { get; }
            public float Y { get; }
            public float Width { get; }
            public float Height { get; }

            public bool Contains(float x, float y) => x >= X && x < X + Width && y >= Y && y < Y + Height;
        }

        private List<Area> _current = new List<Area>();
        private List<Area> _previous = new List<Area>();
        private int _currentFrame = int.MinValue;
        private int _previousFrame = int.MinValue;

        /// <summary>Registra una zona dibujada en el fotograma <paramref name="frame"/>.</summary>
        public void Add(int frame, float x, float y, float width, float height)
        {
            if (width <= 0f || height <= 0f) return;
            if (frame != _currentFrame)
            {
                List<Area> recycled = _previous;
                _previous = _current;
                _previousFrame = _currentFrame;
                _current = recycled;
                _current.Clear();
                _currentFrame = frame;
            }
            _current.Add(new Area(x, y, width, height));
        }

        /// <summary>Si el punto (coordenadas de GUI) cae en una zona dibujada en <paramref name="frame"/> o en el fotograma anterior.</summary>
        public bool Contains(int frame, float x, float y) =>
            (IsRecent(_currentFrame, frame) && Hits(_current, x, y)) || (IsRecent(_previousFrame, frame) && Hits(_previous, x, y));

        /// <summary>Olvida todas las zonas (al cambiar de escena o en las pruebas).</summary>
        public void Clear()
        {
            _current.Clear();
            _previous.Clear();
            _currentFrame = int.MinValue;
            _previousFrame = int.MinValue;
        }

        private static bool IsRecent(int drawnAt, int frame) => drawnAt != int.MinValue && (drawnAt == frame || drawnAt == frame - 1);

        private static bool Hits(List<Area> areas, float x, float y)
        {
            for (int i = 0; i < areas.Count; i++)
                if (areas[i].Contains(x, y)) return true;
            return false;
        }
    }
}
