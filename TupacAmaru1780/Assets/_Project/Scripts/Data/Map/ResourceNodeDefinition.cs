using TupacAmaru.Data.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using UnityEngine;

namespace TupacAmaru.Data.Map
{
    /// <summary>
    /// Recurso de casilla como ScriptableObject (mínimo de US-12): id fijo, clave de nombre, clase de trabajo y stock
    /// inicial. Ids: <c>maiz</c>, <c>papa</c>, <c>quinua</c> y <c>trigo</c> (Cosecha), <c>ovejas</c>, <c>vacas</c> y
    /// <c>llamas_alpacas</c> (Rebaño), <c>vizcachas</c> (Caza) y <c>frutales</c> (Recolección) (11_TDD §4.1, decisión
    /// 22-10). Ícono y prefab visual llegan con su historia.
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

        public string Id => _id;
        public string NameKey => _nameKey;

        /// <summary>Reglas inmutables del Dominio (11_TDD §4.2); stock 0 en la definición significa sin límite.</summary>
        public ResourceRules ToRules() =>
            new ResourceRules(_id, _workKind, FixedConversion.FromFloat(_stock, name + ".stock"));
    }
}
