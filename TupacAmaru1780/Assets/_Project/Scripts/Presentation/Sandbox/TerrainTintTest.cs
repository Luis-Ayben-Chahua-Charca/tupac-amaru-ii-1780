using UnityEngine;

namespace TupacAmaru.Presentation.Sandbox
{
    /// <summary>
    /// Prueba de arte (solo Sandbox): tiñe la ranura 0 (tapa) de una forma de relieve con un
    /// <see cref="MaterialPropertyBlock"/>, igual que lo hará TileView con
    /// TerrainDefinition.paletteColor. Las laderas (ranura 1) no se tiñen.
    /// Colócalo en el GameObject que tiene el Mesh Renderer de la forma de relieve.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class TerrainTintTest : MonoBehaviour
    {
        // 07_Biblia_de_Arte §6.1.2: ranura 0 = tapa, ranura 1 = laderas.
        private const int CapSlot = 0;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Color _tint = Color.white;

        private MaterialPropertyBlock _block;

        private void OnEnable() => Apply();

        private void OnValidate() => Apply();

        private void OnDisable()
        {
            // Al desactivar el componente, la tapa vuelve a su color original (blanco).
            if (TryGetComponent(out MeshRenderer meshRenderer))
            {
                meshRenderer.SetPropertyBlock(null, CapSlot);
            }
        }

        /// <summary>
        /// Diagnóstico: escribe en la Console qué parte del modelo es cada ranura. La ranura de la
        /// tapa es la de mayor altura media (Centro Y); las laderas quedan más abajo.
        /// </summary>
        [ContextMenu("Diagnosticar ranuras")]
        private void LogSlots()
        {
            if (!TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null)
            {
                Debug.LogWarning("TerrainTintTest necesita un MeshFilter con malla.", this);
                return;
            }

            Mesh mesh = filter.sharedMesh;
            for (int i = 0; i < mesh.subMeshCount; i++)
            {
                Bounds bounds = mesh.GetSubMesh(i).bounds;
                Debug.Log($"Ranura {i}: centro Y {bounds.center.y:0.###} m, alto {bounds.size.y:0.###} m", this);
            }
        }

        private void Apply()
        {
            if (!TryGetComponent(out MeshRenderer meshRenderer))
            {
                Debug.LogWarning("TerrainTintTest necesita un MeshRenderer en este GameObject.", this);
                return;
            }

            if (_block == null)
            {
                _block = new MaterialPropertyBlock();
            }

            meshRenderer.GetPropertyBlock(_block, CapSlot);
            _block.SetColor(BaseColorId, _tint);
            meshRenderer.SetPropertyBlock(_block, CapSlot);
        }
    }
}
