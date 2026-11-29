using TupacAmaru.Data.Common;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using UnityEngine;

namespace TupacAmaru.Data.Items
{
    /// <summary>
    /// Objeto que la unidad lleva puesto, como ScriptableObject: equipamiento, montura o animal de carga (<c>slot</c>), con las
    /// estadísticas de <c>03_Balance</c> §4.2 y §4.3 (decisión 23-10). Hereda de <see cref="ItemDefinition"/> el id y la receta (#32,
    /// decisión 26-11) y el trabajo que concede (<c>grantsWork</c>, #9). Sin valores por defecto: se escriben en el .asset.
    /// «Sin equipamiento» no es un asset: es no asignar ninguno.
    /// Ver 11_Arquitectura_Tecnica_TDD §4.1.
    /// </summary>
    [CreateAssetMenu(fileName = "EquipmentDefinition", menuName = "Tupac Amaru/Equipment Definition")]
    public sealed class EquipmentDefinition : ItemDefinition
    {
        [Tooltip("Ranura que ocupa: equipamiento (lanza, mosquete…), montura (caballo ensillado) o animal de carga.")]
        [SerializeField] private EquipmentSlot _slot;

        [Header("Estadísticas (03_Balance §4.2 y §4.3)")]
        [Tooltip("Se suma al ataque. Puede ser negativo (alforjas −2, equipo de explorador −1).")]
        [SerializeField] private int _attackBonus;

        [SerializeField] private int _defenseBonus;

        [Tooltip("Rango del objeto: 2 para huaraca y mosquete, 1 para el resto de equipamiento, 0 en monturas. El de la unidad es el mayor entre su base y sus objetos.")]
        [SerializeField] private int _range;

        [Tooltip("Se suma al movimiento. Múltiplo de 0,25 y no negativo (caballo +2, equipo de explorador +1).")]
        [SerializeField] private float _moveBonus;

        [Tooltip("Marcar para que el movimiento base se reemplace por el valor de abajo (alforjas: 5); los bonos se suman después.")]
        [SerializeField] private bool _fixesMovement;

        [SerializeField] private float _fixedMovement;

        [Tooltip("Se suma a la visión (caballo +1).")]
        [SerializeField] private int _visionBonus;

        [Tooltip("Marcar para que la visión base se reemplace por el valor de abajo (equipo de explorador: 5); los bonos se suman después.")]
        [SerializeField] private bool _fixesVision;

        [SerializeField] private int _fixedVision;

        [Tooltip("Concede la habilidad Ocultarse (equipo de explorador, 03_Balance §6.4).")]
        [SerializeField] private bool _canHide;

        [Header("Trabajo (11_TDD §6.7, #9)")]
        [Tooltip("Marcar si es herramienta: taclla → Harvest, lazo → Herd, hacha → Chop, pico y martillo → Dismantle.")]
        [SerializeField] private bool _grantsWork;

        [SerializeField] private WorkKind _workKind;

        [Header("Vista (#37)")]
        [Tooltip("Prefab en la mano (PF_Prop_<Nombre>: raíz en el agarre, escala 1, hijo Visual). Opcional: sin él no se muestra nada.")]
        [SerializeField] private GameObject _handProp;

        [Tooltip("Hueso del rig donde va el prop (p. ej. el hombro para el lazo y las alforjas, #38). Vacío = la mano de UnitVisualSettings.")]
        [SerializeField] private string _handBone;

        public EquipmentSlot Slot => _slot;

        /// <summary>Hueso propio del prop; <c>null</c> si va al de la mano de <c>UnitVisualSettings</c> (#38).</summary>
        public string HandBone => string.IsNullOrEmpty(_handBone) ? null : _handBone;

        /// <summary>Prefab que la unidad lleva en la mano con este objeto; <c>null</c> si no se muestra (#37, decisión del humano, 28-11).</summary>
        public GameObject HandProp => _handProp;

        /// <summary>Reglas inmutables del Dominio; falla si algún valor fijo no es múltiplo de 0,25 o es negativo.</summary>
        public EquipmentRules ToRules() => new EquipmentRules(
            Id,
            _slot,
            _attackBonus,
            _defenseBonus,
            _range,
            FixedConversion.FromFloat(_moveBonus, name + ".moveBonus"),
            _fixesMovement ? FixedConversion.FromFloat(_fixedMovement, name + ".fixedMovement") : (Fixed4?)null,
            _visionBonus,
            _fixesVision ? _fixedVision : (int?)null,
            _canHide,
            _grantsWork ? _workKind : (WorkKind?)null);

        private void OnValidate()
        {
            _range = Mathf.Max(0, _range);
            _fixedVision = Mathf.Max(0, _fixedVision);
        }
    }
}
