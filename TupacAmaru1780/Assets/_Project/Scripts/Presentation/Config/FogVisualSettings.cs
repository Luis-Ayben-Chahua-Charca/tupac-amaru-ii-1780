using TupacAmaru.Domain.Vision;
using UnityEngine;

namespace TupacAmaru.Presentation.Config
{
    /// <summary>
    /// Cómo se ve cada estado de la niebla (US-06; 07 §5.4, decisión 16-10): el multiplicador de <c>_BaseColor</c> que
    /// <c>TileView</c> aplica a la casilla según sea no explorada, explorada o visible. Son datos de Presentación, no de balance.
    /// Al crear el asset se rellenan los valores de 07 §5.4 como sugerencia (<see cref="Reset"/>); son editables. Es la
    /// aproximación del MVP (oscurece y tiñe, no desatura); en el S5 la reemplaza el shader de niebla (ART-T21). Los ríos
    /// tienen factores propios, más suaves (decisión 29-10).
    /// </summary>
    [CreateAssetMenu(fileName = "FogVisualSettings", menuName = "Tupac Amaru/Presentation/Fog Visual Settings")]
    public sealed class FogVisualSettings : ScriptableObject
    {
        [Tooltip("Casilla nunca vista. 07 §5.4: (0,16 · 0,17 · 0,21).")]
        [SerializeField] private Color _unexplored = new Color(0.16f, 0.17f, 0.21f, 1f);

        [Tooltip("Casilla vista antes, hoy fuera de la vista. 07 §5.4: (0,60 · 0,60 · 0,62).")]
        [SerializeField] private Color _explored = new Color(0.60f, 0.60f, 0.62f, 1f);

        [Tooltip("Casilla a la vista. 07 §5.4: blanco.")]
        [SerializeField] private Color _visible = Color.white;

        [Header("Ríos (decisión 29-10): más suaves que la tierra para que el agua no se vuelva negra [D]")]
        [Tooltip("Arista cuyas dos casillas nunca se vieron. Propuesta [D]: más clara que la de la tierra.")]
        [SerializeField] private Color _riverUnexplored = new Color(0.45f, 0.48f, 0.55f, 1f);

        [Tooltip("Arista cuya casilla más conocida está explorada. Propuesta [D].")]
        [SerializeField] private Color _riverExplored = new Color(0.80f, 0.80f, 0.82f, 1f);

        [Tooltip("Arista cuya casilla más conocida está a la vista: blanco.")]
        [SerializeField] private Color _riverVisible = Color.white;

        /// <summary>Multiplicador de color de un río según el estado de su arista (el más conocido de sus dos casillas).</summary>
        public Color RiverFactorOf(VisibilityState state)
        {
            switch (state)
            {
                case VisibilityState.Unexplored: return _riverUnexplored;
                case VisibilityState.Explored: return _riverExplored;
                default: return _riverVisible;
            }
        }

        /// <summary>Multiplicador de color del estado.</summary>
        public Color FactorOf(VisibilityState state)
        {
            switch (state)
            {
                case VisibilityState.Unexplored: return _unexplored;
                case VisibilityState.Explored: return _explored;
                default: return _visible;
            }
        }

        // Valores sugeridos al crear el asset (07 §5.4); se editan en el Inspector.
        private void Reset()
        {
            _unexplored = new Color(0.16f, 0.17f, 0.21f, 1f);
            _explored = new Color(0.60f, 0.60f, 0.62f, 1f);
            _visible = Color.white;
            _riverUnexplored = new Color(0.45f, 0.48f, 0.55f, 1f);
            _riverExplored = new Color(0.80f, 0.80f, 0.82f, 1f);
            _riverVisible = Color.white;
        }
    }
}
