using TupacAmaru.Data.Common;
using TupacAmaru.Data.Items;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using UnityEngine;
using UnityEngine.Serialization;

namespace TupacAmaru.Data.Units
{
    /// <summary>
    /// Profesión como ScriptableObject. Por ahora solo lo que cambia las estadísticas y quién puede tenerla
    /// (<c>03_Balance</c> §4.4); el rendimiento y los turnos de fabricación o construcción llegan en S3. Sin valores
    /// por defecto: se escriben en el .asset. Ver 11_Arquitectura_Tecnica_TDD §4.1.
    /// </summary>
    [CreateAssetMenu(fileName = "ProfessionDefinition", menuName = "Tupac Amaru/Profession Definition")]
    public sealed class ProfessionDefinition : ScriptableObject
    {
        [SerializeField] private string _id;

        [Header("Estadísticas (03_Balance §4.4)")]
        [Tooltip("Formación militar +1.")]
        [SerializeField] private int _attackBonus;

        [Tooltip("Formación militar +1.")]
        [SerializeField] private int _defenseBonus;

        [Tooltip("Múltiplo de 0,25 y no negativo.")]
        [SerializeField] private float _moveBonus;

        [Header("Quién puede tenerla")]
        [Tooltip("Marcar para limitarla a un solo bando (Formación militar: solo realistas).")]
        [SerializeField] private bool _restrictedToFaction;

        [SerializeField] private Faction _factionOnly;

        [Tooltip("La unidad no se queda recargando el mosquete (Formación militar).")]
        [SerializeField] private bool _ignoresReload;

        [Header("Trabajo (03_Balance §4.4)")]
        [Tooltip("Herramienta con la que aplica sus bonos de trabajo: Agricultor → taclla, Pastor → lazo, Artesano → martillo, Constructor → pico.")]
        [FormerlySerializedAs("_tool")]
        [SerializeField] private EquipmentDefinition _associatedTool;

        [Tooltip("Turnos que resta al fabricar con la herramienta puesta (Artesano 1; el resto 0). craftTurnReduction.")]
        [SerializeField] private int _craftTurnReduction;

        [Tooltip("Rendimiento del trabajo en bucle con la herramienta puesta: Agricultor y Pastor 1,5 (03 §4.4, yieldMultiplier). " +
                 "0 o 1 = sin bono.")]
        [SerializeField] private float _yieldMultiplier;

        [Header("Distintivo (07 §6.3.2, #39)")]
        [Tooltip("Color de la prenda de cabeza (ranura 2 del cuerpo): una celda de 07 §6.3.2, nunca terracota ni índigo.")]
        [SerializeField] private Color _garmentColor = Color.white;

        [Tooltip("Icono de la profesión en Z4 (Art/UI/Icons/icon_prof_<id>.png).")]
        [SerializeField] private Sprite _icon;

        public string Id => _id;

        /// <summary>Color de la prenda de cabeza de la profesión (#39).</summary>
        public Color GarmentColor => _garmentColor;

        /// <summary>Icono de la profesión para el panel de selección; puede ser <c>null</c>.</summary>
        public Sprite Icon => _icon;

        /// <summary>Reglas inmutables del Dominio; falla si el bono de movimiento no es múltiplo de 0,25.</summary>
        public ProfessionRules ToRules() => new ProfessionRules(
            _id,
            _attackBonus,
            _defenseBonus,
            FixedConversion.FromFloat(_moveBonus, name + ".moveBonus"),
            _restrictedToFaction ? _factionOnly : (Faction?)null,
            _ignoresReload,
            _associatedTool != null ? _associatedTool.Id : null,
            _craftTurnReduction,
            YieldPercent());

        // 1,5 → 150; 0 (campo sin escribir) o 1 → 100. Solo múltiplos de 0,25, como el resto de valores fraccionarios.
        private int YieldPercent()
        {
            if (_yieldMultiplier == 0f) return 100;
            Fixed4 multiplier = FixedConversion.FromFloat(_yieldMultiplier, name + ".yieldMultiplier");
            return multiplier.Quarters * 25;
        }
    }
}
