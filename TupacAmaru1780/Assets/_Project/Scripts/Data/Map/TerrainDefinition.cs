using UnityEngine;

namespace TupacAmaru.Data.Map
{
    /// <summary>
    /// Terreno base como ScriptableObject. Por ahora solo la parte visual (US-02): el id fijo
    /// (<c>valle</c>, <c>pradera</c>, <c>puna</c>, <c>laguna</c>, <c>ciudad</c>; ver <c>TerrainIds</c>), el
    /// tinte de la tapa, los detalles y el prefab propio de laguna y ciudad. Los campos de juego llegan con
    /// <c>moveCost</c>, <c>impassable</c> e <c>isWater</c> (US-03), <c>forageWorker</c> y <c>forageArmed</c>
    /// (US-13) y <c>canHostSettlement</c> (US-12). Sin Río: es una máscara de aristas.
    /// Ver 11_Arquitectura_Tecnica_TDD §4.1 y §6.20, y 07_Biblia_de_Arte §6.1.1.
    /// </summary>
    [CreateAssetMenu(fileName = "TerrainDefinition", menuName = "Tupac Amaru/Terrain Definition")]
    public sealed class TerrainDefinition : ScriptableObject
    {
        /// <summary>Cantidad de anclajes <c>anchor_decor_NN</c> de cada forma de relieve (07 §6.1.2b).</summary>
        public const int MaxDetailAnchors = 5;

        [SerializeField] private string _id;

        [Tooltip("Tinte de la tapa: el color final de la celda blanca 'Tapa' (07 §6.1.1).")]
        [SerializeField] private Color _paletteColor = Color.white;

        [Tooltip("Props sueltos (ichu, piedras, matorral). Se eligen por coordenada, sin azar.")]
        [SerializeField] private GameObject[] _detailProps = new GameObject[0];

        [Tooltip("Cuántos anchor_decor se llenan, de 0 a 5 (07 §6.1.1).")]
        [SerializeField] private int _detailAnchorCount;

        [Tooltip("Solo laguna y ciudad: pieza propia que reemplaza la forma de relieve y no se tiñe.")]
        [SerializeField] private GameObject _visualPrefab;

        public string Id => _id;
        public Color PaletteColor => _paletteColor;
        public GameObject[] DetailProps => _detailProps;
        public int DetailAnchorCount => Mathf.Clamp(_detailAnchorCount, 0, MaxDetailAnchors);
        public GameObject VisualPrefab => _visualPrefab;

        private void OnValidate()
        {
            _detailAnchorCount = Mathf.Clamp(_detailAnchorCount, 0, MaxDetailAnchors);
        }
    }
}
