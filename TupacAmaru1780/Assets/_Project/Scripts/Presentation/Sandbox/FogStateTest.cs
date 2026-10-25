using UnityEngine;

namespace TupacAmaru.Presentation.Sandbox
{
    /// <summary>
    /// Prueba de arte (solo Sandbox): simula los 3 estados de niebla de una casilla (no explorado,
    /// explorado, visible) multiplicando <c>_BaseColor</c> con un <see cref="MaterialPropertyBlock"/>
    /// en todos los renderers de la casilla (relieve, props y árboles hijos). Los factores son una
    /// propuesta [D] de ART-P02: el Planificador los cierra en 07 §5.4. No usa lógica de juego.
    /// Colócalo en la raíz de la casilla. No lo combines con TerrainTintTest en la misma casilla:
    /// este componente ya aplica la tinta de la tapa en el campo «Cap Tint».
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class FogStateTest : MonoBehaviour
    {
        public enum FogState
        {
            NoExplorado,
            Explorado,
            Visible
        }

        // 07_Biblia_de_Arte §6.1.2: ranura 0 = tapa (tintable), ranura 1 = laderas.
        private const int CapSlot = 0;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private FogState _state = FogState.Visible;

        [Tooltip("Tinta de la tapa (como paletteColor del terreno). Solo en mallas con 2 o más ranuras.")]
        [SerializeField] private Color _capTint = Color.white;

        [Header("Multiplicadores de color por estado [D]")]
        [SerializeField] private Color _noExplorado = new Color(0.16f, 0.17f, 0.21f, 1f);
        [SerializeField] private Color _explorado = new Color(0.60f, 0.60f, 0.62f, 1f);
        [SerializeField] private Color _visible = Color.white;

        private MaterialPropertyBlock _block;

        private void OnEnable() => Apply();

        private void OnValidate() => Apply();

        private void OnDisable()
        {
            // Al desactivar el componente, la casilla vuelve a sus colores originales.
            foreach (Renderer meshRenderer in GetComponentsInChildren<Renderer>(true))
            {
                if (meshRenderer is SkinnedMeshRenderer)
                {
                    continue;
                }

                int slots = meshRenderer.sharedMaterials.Length;
                for (int i = 0; i < slots; i++)
                {
                    meshRenderer.SetPropertyBlock(null, i);
                }
            }
        }

        private Color CurrentFactor()
        {
            switch (_state)
            {
                case FogState.NoExplorado: return _noExplorado;
                case FogState.Explorado: return _explorado;
                default: return _visible;
            }
        }

        private void Apply()
        {
            if (_block == null)
            {
                _block = new MaterialPropertyBlock();
            }

            Color fog = CurrentFactor();

            foreach (Renderer meshRenderer in GetComponentsInChildren<Renderer>(true))
            {
                // Las unidades (SkinnedMeshRenderer) no heredan el tinte ni la niebla de la casilla:
                // llevan su propio tinte de bando y de profesión (07 §6.3, decisión 24-10).
                if (meshRenderer is SkinnedMeshRenderer)
                {
                    continue;
                }

                int slots = meshRenderer.sharedMaterials.Length;
                for (int i = 0; i < slots; i++)
                {
                    bool isCap = slots > 1 && i == CapSlot;
                    meshRenderer.GetPropertyBlock(_block, i);
                    _block.SetColor(BaseColorId, isCap ? fog * _capTint : fog);
                    meshRenderer.SetPropertyBlock(_block, i);
                }
            }
        }
    }
}
