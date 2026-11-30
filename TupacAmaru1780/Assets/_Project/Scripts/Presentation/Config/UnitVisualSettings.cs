using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace TupacAmaru.Presentation.Config
{
    /// <summary>
    /// Datos de Presentación de las unidades (US-05, decisión 25-10): la velocidad visual de marcha, el ritmo de la animación,
    /// el picking de respaldo, el anillo de selección y la línea de ruta. No son reglas del juego: las reglas de movimiento son
    /// casillas por turno (<c>03_Balance</c>) y viven en <c>GameBalanceConfig</c>. <c>unitMoveSpeed</c> es solo la sensación
    /// visual, único en el MVP. La escala de la unidad es un solo dato aquí (<c>unitVisualScale</c>), que <c>UnitView</c> aplica al
    /// hijo <c>Visual</c> de cada prefab (07 §5.2; #37, decisión del humano, 28-11). Al crear el asset se rellenan los valores de 07 §5.3 como sugerencia (<see cref="Reset"/>); son editables.
    /// </summary>
    [CreateAssetMenu(fileName = "UnitVisualSettings", menuName = "Tupac Amaru/Presentation/Unit Visual Settings")]
    public sealed class UnitVisualSettings : ScriptableObject
    {
        [Header("Marcha (07 §5.3)")]
        [Tooltip("Velocidad de la unidad en el mundo (m/s): solo la sensación visual. 07 §5.3: 1,6 (~1 s por casilla).")]
        [SerializeField] private float _unitMoveSpeed;

        [Tooltip("Velocidad del clip walk a escala 1,0 (m/s). 07 §5.3: 1,6. Es propiedad del clip: se retira cuando cada Visual lleve su perfil (US-16).")]
        [SerializeField] private float _humanWalkSpeed;

        [Tooltip("Tope del Animator.speed. 07 §5.3: 2,0.")]
        [SerializeField] private float _maxAnimatorSpeed;

        [Tooltip("Escala del hijo Visual de toda unidad: 0,30 (07 §5.2; decisión del humano, 30-11; antes 0,5). La aplica UnitView al instanciar; los prefabs PF_Unit_* van " +
                 "a 1. También la usa Animator.speed (07 §5.3) y la heredan las armas en la mano.")]
        [FormerlySerializedAs("_fallbackVisualScale")]
        [SerializeField] private float _unitVisualScale;

        [Tooltip("Escala del Visual de los líderes: 0,35, para que destaquen sobre los grupos (07 §5.2; decisión del humano, 30-11). " +
                 "Si el líder va montado, el caballo escala con él.")]
        [SerializeField] private float _leaderVisualScale;

        [Tooltip("Definiciones de unidad que son líderes: usan leaderVisualScale y se ven con 1 figura, sin grupo. Provisional: #62 (líderes) " +
                 "puede reemplazarla por su tipo de líder (Planificador, 30-11).")]
        [SerializeField] private TupacAmaru.Data.Units.UnitDefinition[] _leaderUnits = new TupacAmaru.Data.Units.UnitDefinition[0];

        [Tooltip("Giro hacia el rumbo del tramo, en grados por segundo.")]
        [SerializeField] private float _turnSpeed;

        [Header("Picking de respaldo (decisión 25-10)")]
        [Tooltip("Radio del cilindro de picking si la raíz del prefab no tiene CapsuleCollider (m).")]
        [SerializeField] private float _fallbackPickRadius;

        [Tooltip("Altura del cilindro de picking si la raíz del prefab no tiene CapsuleCollider (m). ~0,85 a escala 0,5.")]
        [SerializeField] private float _fallbackPickHeight;

        [Header("Prefabs por bando (TODO US-04/US-16: sustituir por UnitDefinition → UnitVisualSet)")]
        [Tooltip("Parche temporal del placeholder A-00 (Unit_Rebelde).")]
        [SerializeField] private GameObject _rebelPrefab;

        [Tooltip("Parche temporal del placeholder A-00 (Unit_Realista).")]
        [SerializeField] private GameObject _realistPrefab;

        [Header("Figuras de la unidad como grupo (#179, Q4)")]
        [Tooltip("Variantes de figura del bando rebelde (PF_Unit_Comunero_01, _02). Cada figura elige una por hash del id de la unidad y del " +
                 "índice de la figura. Vacío = el prefab del bando, como hoy (1 figura).")]
        [SerializeField] private GameObject[] _rebelFigurePrefabs = new GameObject[0];

        [Tooltip("Variantes de figura del bando realista. Vacío = el prefab del bando y 1 figura, hasta tener sus modelos (S4).")]
        [SerializeField] private GameObject[] _realistFigurePrefabs = new GameObject[0];

        [Header("Anillo de selección")]
        [Tooltip("Radio del anillo en metros. 07 ART-U10: ~1,2 m de diámetro, es decir, 0,6.")]
        [SerializeField] private float _selectionRingRadius;
        [SerializeField] private Color _selectionRingColor = Color.yellow;

        [Header("Línea de ruta")]
        [SerializeField] private Color _pathColor = Color.white;
        [SerializeField] private Color _pathRejectedColor = Color.red;

        [Tooltip("Grosor de las líneas del anillo y de la ruta, en metros.")]
        [SerializeField] private float _lineWidth;

        [Tooltip("Cuánto se levantan las líneas sobre la superficie, en metros.")]
        [SerializeField] private float _lineLift;

        [Tooltip("Material de las líneas (URP Unlit). Vacío = Sprites/Default por código.")]
        [SerializeField] private Material _lineMaterial;

        [Header("Prop en la mano (#37)")]
        [Tooltip("Hueso de la mano derecha del rig donde va el arma: mixamorig:RightHand. Vacío = no se muestran props.")]
        [SerializeField] private string _handBoneName;

        [Header("Distintivo de profesión (07 §6.3.2, #39)")]
        [Tooltip("Color de la prenda de cabeza sin profesión: Adobe #C9A27A. Alfa 0 = sin escribir: no se pinta la ranura 2.")]
        [SerializeField] private Color _neutralGarmentColor;

        [Header("Caballo suelto (#34)")]
        [Tooltip("Prefabs del caballo ensillado, uno por pelaje (PF_Unit_Caballo_Ensillado_01/_02/_03). Cada caballo usa siempre el mismo, " +
                 "elegido por su id; es solo variedad. Raíz y Visual a escala 1: la vista aplica unitVisualScale a Visual. Vacío = cápsula greybox.")]
        [SerializeField] private GameObject[] _looseHorsePrefabs = new GameObject[0];

        [Tooltip("Marcador del caballo suelto: la herradura UI_marcador_caballo (silueta blanca, se tiñe; 07 §6.3.3, ART-U14). Vacío = sin marcador.")]
        [SerializeField] private Sprite _horseMarkerSprite;

        [Tooltip("Color del marcador de un caballo rebelde: Terracota #A5533A (07 §3).")]
        [SerializeField] private Color _rebelMarkerColor;

        [Tooltip("Color del marcador de un caballo realista: Índigo #2F4B7C (07 §3).")]
        [SerializeField] private Color _realistMarkerColor;

        [Tooltip("Color del marcador con riesgo de captura (sin unidad propia a horseGuardRange): Ámbar #D9A520 (07 §6.3.3).")]
        [SerializeField] private Color _horseRiskColor;

        [Tooltip("Altura del marcador sobre el suelo, en metros, ya escalada (sobre el lomo del caballo). [D] 1,2.")]
        [SerializeField] private float _horseMarkerHeight;

        [Tooltip("Lado del marcador en metros. [D] 0,5.")]
        [SerializeField] private float _horseMarkerSize;

        public float UnitMoveSpeed => Positive(_unitMoveSpeed, nameof(_unitMoveSpeed));
        public float HumanWalkSpeed => Positive(_humanWalkSpeed, nameof(_humanWalkSpeed));
        public float MaxAnimatorSpeed => Positive(_maxAnimatorSpeed, nameof(_maxAnimatorSpeed));
        /// <summary>Escala del Visual de las unidades (decisión del humano, 28-11, #37): un solo dato; cambiarlo no exige tocar prefabs.</summary>
        public float UnitVisualScale => Positive(_unitVisualScale, nameof(_unitVisualScale));
        /// <summary>Escala del Visual de los líderes (decisión del humano, 30-11).</summary>
        public float LeaderVisualScale => Positive(_leaderVisualScale, nameof(_leaderVisualScale));

        /// <summary>La definición <paramref name="definitionId"/> es de un líder (lista <c>leaderUnits</c>, provisional hasta #62).</summary>
        public bool IsLeader(string definitionId)
        {
            if (string.IsNullOrEmpty(definitionId) || _leaderUnits == null) return false;
            foreach (TupacAmaru.Data.Units.UnitDefinition leader in _leaderUnits)
                if (leader != null && leader.Id == definitionId) return true;
            return false;
        }

        /// <summary>Escala del Visual de una unidad: la de líder si su definición es de líder; si no, <see cref="UnitVisualScale"/>.</summary>
        public float VisualScaleFor(string definitionId) => IsLeader(definitionId) ? LeaderVisualScale : UnitVisualScale;

        public float TurnSpeed => Mathf.Max(0f, _turnSpeed);
        public float FallbackPickRadius => Positive(_fallbackPickRadius, nameof(_fallbackPickRadius));
        public float FallbackPickHeight => Positive(_fallbackPickHeight, nameof(_fallbackPickHeight));
        public float SelectionRingRadius => Positive(_selectionRingRadius, nameof(_selectionRingRadius));
        public Color SelectionRingColor => _selectionRingColor;
        public Color PathColor => _pathColor;
        public Color PathRejectedColor => _pathRejectedColor;
        public float LineWidth => Positive(_lineWidth, nameof(_lineWidth));
        public float LineLift => _lineLift;

        /// <summary>Nombre del hueso de la mano derecha donde va el prop del equipamiento (#37); vacío = sin props.</summary>
        public string HandBoneName => _handBoneName;

        /// <summary>Color de la prenda de cabeza de una unidad sin profesión (#39); alfa 0 si no se escribió en el .asset.</summary>
        public Color NeutralGarmentColor => _neutralGarmentColor;
        public Material LineMaterial => _lineMaterial;

        /// <summary>Prefab del caballo suelto según su id (pelaje estable, #34); <c>null</c> si la lista está vacía o el elemento falta.</summary>
        public GameObject LooseHorsePrefabFor(int horseId)
        {
            int index = TupacAmaru.Presentation.Layout.HorseCoat.IndexFor(horseId, _looseHorsePrefabs.Length);
            return index < 0 ? null : _looseHorsePrefabs[index];
        }

        /// <summary>Sprite del marcador del caballo suelto (#34); <c>null</c> = sin marcador.</summary>
        public Sprite HorseMarkerSprite => _horseMarkerSprite;

        /// <summary>Color del marcador: ámbar con riesgo de captura; si no, el del bando dueño (07 §6.3.3).</summary>
        public Color HorseMarkerColor(TupacAmaru.Domain.Common.Faction owner, bool atRisk) =>
            atRisk ? _horseRiskColor : owner == TupacAmaru.Domain.Common.Faction.Rebel ? _rebelMarkerColor : _realistMarkerColor;

        public float HorseMarkerHeight => Positive(_horseMarkerHeight, nameof(_horseMarkerHeight));
        public float HorseMarkerSize => Positive(_horseMarkerSize, nameof(_horseMarkerSize));

        /// <summary>Prefab del placeholder según el bando (parche temporal hasta <c>UnitVisualSet</c>); puede ser <c>null</c>.</summary>
        public GameObject PrefabFor(TupacAmaru.Domain.Common.Faction side) =>
            side == TupacAmaru.Domain.Common.Faction.Rebel ? _rebelPrefab : _realistPrefab;

        /// <summary>Hay variantes de figura para el bando: sus unidades se ven como grupo (#179).</summary>
        public bool HasFigurePrefabs(TupacAmaru.Domain.Common.Faction side) => FigurePrefabs(side).Length > 0;

        /// <summary>
        /// Prefab de la figura <paramref name="figureIndex"/> de la unidad <paramref name="unitId"/>: la variante por hash
        /// (<c>TileVisualHash.StreamFigureVariant</c>); si la lista está vacía, el prefab del bando. Puede ser <c>null</c>.
        /// </summary>
        public GameObject FigurePrefabFor(TupacAmaru.Domain.Common.Faction side, int unitId, int figureIndex)
        {
            GameObject[] list = FigurePrefabs(side);
            if (list.Length == 0) return PrefabFor(side);
            GameObject pick = list[TupacAmaru.Presentation.Layout.TileVisualHash.Pick(
                unitId, figureIndex, list.Length, TupacAmaru.Presentation.Layout.TileVisualHash.StreamFigureVariant)];
            return pick != null ? pick : PrefabFor(side);
        }

        private GameObject[] FigurePrefabs(TupacAmaru.Domain.Common.Faction side) =>
            (side == TupacAmaru.Domain.Common.Faction.Rebel ? _rebelFigurePrefabs : _realistFigurePrefabs) ?? new GameObject[0];

        // Valores sugeridos al crear el asset; vienen de 07 §5.2 y §5.3 y se editan en el Inspector.
        private void Reset()
        {
            _unitMoveSpeed = 1.2f;
            _humanWalkSpeed = 1.6f;
            _maxAnimatorSpeed = 2.5f;
            _unitVisualScale = 0.3f;
            _leaderVisualScale = 0.35f;
            _turnSpeed = 540f;
            _fallbackPickRadius = 0.3f;
            _fallbackPickHeight = 0.85f;
            _selectionRingRadius = 0.6f;
            _lineWidth = 0.08f;
            _lineLift = 0.05f;
            _rebelMarkerColor = new Color32(0xA5, 0x53, 0x3A, 0xFF);
            _realistMarkerColor = new Color32(0x2F, 0x4B, 0x7C, 0xFF);
            _horseRiskColor = new Color32(0xD9, 0xA5, 0x20, 0xFF);
            _horseMarkerHeight = 1.2f;
            _horseMarkerSize = 0.5f;
        }

        private float Positive(float value, string field)
        {
            if (value <= 0f)
                throw new InvalidOperationException($"{name}: '{field}' debe ser mayor que cero (vale {value}); complétalo en el .asset.");
            return value;
        }
    }
}
