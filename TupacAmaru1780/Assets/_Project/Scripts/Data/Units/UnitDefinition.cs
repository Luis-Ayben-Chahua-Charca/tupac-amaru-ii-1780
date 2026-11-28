using TupacAmaru.Data.Common;
using TupacAmaru.Data.Items;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Map;
using UnityEngine;

namespace TupacAmaru.Data.Units
{
    /// <summary>
    /// Base de una unidad como ScriptableObject: el comunero rebelde o un tipo realista (<c>03_Balance</c> §4.1 y §4.6).
    /// Ya no hay «tipos» fijos: la unidad se compone con equipamiento, montura y profesión (11_TDD §6.3). Los tipos que
    /// nacen equipados (soldado de línea, dragón) guardan su composición por defecto. Sin valores por defecto: se
    /// escriben en el .asset. Los líderes tienen su propia definición (US-25) y los caballos sueltos no son unidades.
    /// Ver 11_Arquitectura_Tecnica_TDD §4.1.
    /// </summary>
    [CreateAssetMenu(fileName = "UnitDefinition", menuName = "Tupac Amaru/Unit Definition")]
    public sealed class UnitDefinition : ScriptableObject
    {
        [SerializeField] private string _id;

        [Tooltip("Bando de la unidad.")]
        [SerializeField] private Faction _faction;

        [Header("Estadísticas base (03_Balance §4.1 y §4.6)")]
        [Tooltip("Puntos de vida: 10 el comunero, 9 la milicia, 4 el vigía.")]
        [SerializeField] private int _hp;

        [SerializeField] private int _attack;
        [SerializeField] private int _defense;

        [Tooltip("Múltiplo de 0,25 y no negativo.")]
        [SerializeField] private float _movement;

        [SerializeField] private int _vision;

        [Tooltip("Rango de ataque. El vigía no ataca (« — » en 03_Balance §4.6): 0.")]
        [SerializeField] private int _range;

        [Header("Mapa")]
        [Tooltip("Apagado = no se coloca como posición inicial en el mapa (p. ej. tropas que llegan por evento).")]
        [SerializeField] private bool _allowedAsSpawn = true;

        [Header("Logística (#30)")]
        [Tooltip("Consume raciones y acumula abandono. En el MVP solo el comunero rebelde; líderes y realistas no (decisión del humano, 28-11).")]
        [SerializeField] private bool _consumesRations;

        [Header("Composición por defecto (solo los tipos que nacen equipados)")]
        [SerializeField] private EquipmentDefinition _defaultEquipment;
        [SerializeField] private EquipmentDefinition _defaultMount;
        [SerializeField] private ProfessionDefinition _defaultProfession;

        [Header("Vista")]
        [Tooltip("Prefab PF_* de la unidad (11_TDD §6.20). Lo usa UnitView en US-05.")]
        [SerializeField] private GameObject _visualPrefab;

        public string Id => _id;
        public Faction Side => _faction;
        public GameObject VisualPrefab => _visualPrefab;

        /// <summary>Reglas inmutables del Dominio; falla si el movimiento no es múltiplo de 0,25.</summary>
        public UnitRules ToRules() => new UnitRules(
            _id,
            _faction,
            _hp,
            _attack,
            _defense,
            FixedConversion.FromFloat(_movement, name + ".movement"),
            _vision,
            _range,
            _allowedAsSpawn,
            _defaultEquipment != null ? _defaultEquipment.Id : null,
            _defaultMount != null ? _defaultMount.Id : null,
            _defaultProfession != null ? _defaultProfession.Id : null,
            _consumesRations);

        /// <summary>
        /// Fila de la tabla de bandos del editor de mapa para esta unidad (decisión 23-10). Líderes y marcadores
        /// siguen en la tabla de <c>MapEditorSettings</c> hasta US-25 y US-16.
        /// </summary>
        public SpawnUnitRule ToSpawnRule() => new SpawnUnitRule(_id, _faction, _allowedAsSpawn);
    }
}
