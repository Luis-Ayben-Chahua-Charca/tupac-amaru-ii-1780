using TupacAmaru.Data.Common;
using TupacAmaru.Data.Economy;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using UnityEngine;

namespace TupacAmaru.Data.Map
{
    /// <summary>
    /// Recurso de casilla como ScriptableObject (mínimo de US-12): id fijo, clave de nombre, clase de trabajo y stock
    /// inicial. Ids: <c>maiz</c>, <c>papa</c>, <c>quinua</c> y <c>trigo</c> (Cosecha), <c>ovejas</c>, <c>vacas</c> y
    /// <c>llamas_alpacas</c> (Rebaño), <c>vizcachas</c> (Caza) y <c>frutales</c> (Recolección) (11_TDD §4.1, decisión
    /// 22-10). Los cultivos llevan además props visuales que <c>TileView</c> pone en los <c>anchor_decor</c> en lugar de
    /// los detalles del terreno (decisión del humano, 26-11, #49; 07 §6.1.1). El ícono llega con su historia.
    /// </summary>
    [CreateAssetMenu(fileName = "ResourceNodeDefinition", menuName = "Tupac Amaru/Resource Node Definition")]
    public sealed class ResourceNodeDefinition : ScriptableObject
    {
        [SerializeField] private string _id;

        [Tooltip("Clave del texto del nombre: res.<id>, p. ej. res.maiz. El texto va en la tabla de 04_Guion §12.")]
        [SerializeField] private string _nameKey;

        [Tooltip("Cosecha: maiz, papa, quinua, trigo. Rebaño: ovejas, vacas, llamas_alpacas. Caza: vizcachas. Recolección: frutales.")]
        [SerializeField] private WorkKind _workKind;

        [Tooltip("Stock inicial. 0 = sin límite; frutales 12 (03_Balance §7.5). Múltiplo de 0,25.")]
        [SerializeField] private float _stock;

        [Header("Trabajo sin edificio (03_Balance §7.5, #9)")]
        [Tooltip("Solo lo que se trabaja suelto: frutales 2 / Comida 4 a la carga; vizcachas 2 / Comida 3 a la carga; ovejas, vacas y " +
                 "llamas_alpacas 2 / Comida 4 (rebaño fuera de la ciudad). Cultivos: ciclo 0 (solo se cosechan en una Chacra, 02 §4.1).")]
        [SerializeField] private WorkYieldEntry _work;

        [Header("Vista (07 §6.1.1, #49)")]
        [Tooltip("Props del recurso (PF_Res_<Cultivo>_NN). Vacía: la casilla muestra los detalles del terreno. Se eligen por coordenada, sin azar.")]
        [SerializeField] private GameObject[] _visualProps = new GameObject[0];

        [Tooltip("Cuántos anchor_decor llenan los props, de 0 a 5. Cultivos: 3 [D], se ajusta con TC-3D-05 (07 §6.1.1).")]
        [SerializeField] private int _visualAnchorCount;

        public string Id => _id;
        public string NameKey => _nameKey;

        /// <summary>Props visuales del recurso; vacía si la casilla conserva los detalles del terreno.</summary>
        public GameObject[] VisualProps => _visualProps;

        /// <summary>Anclajes <c>anchor_decor_NN</c> que llenan los props (0…<see cref="TerrainDefinition.MaxDetailAnchors"/>).</summary>
        public int VisualAnchorCount => Mathf.Clamp(_visualAnchorCount, 0, TerrainDefinition.MaxDetailAnchors);

        /// <summary>Si el recurso reemplaza los detalles del terreno por sus props.</summary>
        public bool HasVisualProps => _visualProps != null && _visualProps.Length > 0;

        /// <summary>Reglas inmutables del Dominio (11_TDD §4.2); stock 0 en la definición significa sin límite.</summary>
        public ResourceRules ToRules() =>
            new ResourceRules(_id, _workKind, FixedConversion.FromFloat(_stock, name + ".stock"), _work.ToWorkYield(name + ".work"));

        private void OnValidate()
        {
            _visualAnchorCount = Mathf.Clamp(_visualAnchorCount, 0, TerrainDefinition.MaxDetailAnchors);
        }
    }
}
