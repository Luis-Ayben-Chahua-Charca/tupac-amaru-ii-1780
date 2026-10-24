using TupacAmaru.Data.Common;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using UnityEngine;

namespace TupacAmaru.Data.Items
{
    /// <summary>
    /// Objeto de una unidad como ScriptableObject: equipamiento, montura o animal de carga (<c>slot</c>). Por ahora
    /// solo lo que cambia las estadísticas, con los nombres de <c>03_Balance</c> §4.2 y §4.3 (decisión 23-10); costo,
    /// fabricación y trabajo que concede llegan en S3, y no hay base <c>ItemDefinition</c> todavía. Sin valores por
    /// defecto: se escriben en el .asset. «Sin equipamiento» no es un asset: es no asignar ninguno.
    /// Ver 11_Arquitectura_Tecnica_TDD §4.1.
    /// </summary>
    [CreateAssetMenu(fileName = "EquipmentDefinition", menuName = "Tupac Amaru/Equipment Definition")]
    public sealed class EquipmentDefinition : ScriptableObject
    {
        [SerializeField] private string _id;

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

        public string Id => _id;
        public EquipmentSlot Slot => _slot;

        /// <summary>Reglas inmutables del Dominio; falla si algún valor fijo no es múltiplo de 0,25 o es negativo.</summary>
        public EquipmentRules ToRules() => new EquipmentRules(
            _id,
            _slot,
            _attackBonus,
            _defenseBonus,
            _range,
            FixedConversion.FromFloat(_moveBonus, name + ".moveBonus"),
            _fixesMovement ? FixedConversion.FromFloat(_fixedMovement, name + ".fixedMovement") : (Fixed4?)null,
            _visionBonus,
            _fixesVision ? _fixedVision : (int?)null,
            _canHide);

        private void OnValidate()
        {
            _range = Mathf.Max(0, _range);
            _fixedVision = Mathf.Max(0, _fixedVision);
        }
    }
}
