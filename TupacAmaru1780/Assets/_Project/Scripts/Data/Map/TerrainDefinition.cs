using TupacAmaru.Data.Common;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using UnityEngine;

namespace TupacAmaru.Data.Map
{
    /// <summary>
    /// Terreno base como ScriptableObject: la parte visual (US-02) y las reglas de juego que ya usa el Dominio
    /// (<c>moveCost</c>, <c>impassable</c> e <c>isWater</c>, US-12). El id es fijo (<c>valle</c>, <c>pradera</c>,
    /// <c>puna</c>, <c>laguna</c>, <c>ciudad</c>; ver <c>TerrainIds</c>). <c>forageWorker</c> y <c>forageArmed</c> llegan
    /// con US-13 y <c>canHostSettlement</c> con su historia. Sin Río: es una máscara de aristas.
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

        [Header("Reglas de juego (03_Balance §6.1)")]
        [Tooltip("Costo de entrar con relieve plano. Múltiplo de 0,25. Valle 1, pradera 1, puna 2, ciudad 1; en la laguna no se usa.")]
        [SerializeField] private float _moveCost;

        [Tooltip("No se puede cruzar ni construir en él. Solo la laguna.")]
        [SerializeField] private bool _impassable;

        [Tooltip("Es agua: no admite ríos en sus aristas (07 §6.1.8). Solo la laguna.")]
        [SerializeField] private bool _isWater;

        [Tooltip("No admite recursos ni edificios que los exploten (decisión 26-11). Solo la ciudad/pueblo.")]
        [SerializeField] private bool _rejectsResource;

        [Header("Forrajeo (03_Balance §7.3, #30)")]
        [Tooltip("Se puede forrajear aquí. Apagado solo en la ciudad/pueblo (ahí se come de la reserva) y en la laguna.")]
        [SerializeField] private bool _canForage;

        [Tooltip("Comida para un trabajador: valle 1, pradera 1, puna 0,5. El armado recibe × armedForageFactor. Múltiplo de 0,25.")]
        [SerializeField] private float _forageWorker;

        public string Id => _id;
        public Color PaletteColor => _paletteColor;
        public GameObject[] DetailProps => _detailProps;
        public int DetailAnchorCount => Mathf.Clamp(_detailAnchorCount, 0, MaxDetailAnchors);
        public GameObject VisualPrefab => _visualPrefab;

        /// <summary>Reglas inmutables del Dominio; falla si el costo no es múltiplo de 0,25.</summary>
        public TerrainRules ToRules() =>
            new TerrainRules(
                _id, _impassable, _isWater, FixedConversion.FromFloat(_moveCost, name + ".moveCost"), _rejectsResource,
                _canForage ? FixedConversion.FromFloat(_forageWorker, name + ".forageWorker") : (Fixed4?)null);

        private void OnValidate()
        {
            _detailAnchorCount = Mathf.Clamp(_detailAnchorCount, 0, MaxDetailAnchors);
        }
    }
}
