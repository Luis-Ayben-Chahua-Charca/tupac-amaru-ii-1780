using System;
using System.Collections.Generic;
using TupacAmaru.Data.Common;
using TupacAmaru.Domain.Economy;
using UnityEngine;

namespace TupacAmaru.Data.Economy
{
    /// <summary>
    /// Uno de los 5 recursos de la reserva como ScriptableObject (11_TDD §4.1; decisión 05-11, #10): hay exactamente cinco
    /// assets, uno por <see cref="ResourceType"/>, con los ids fijos <c>comida</c>, <c>madera</c>, <c>metal</c>, <c>polvora</c> y
    /// <c>textiles</c>. <c>nameKey</c> es <c>resource.&lt;id&gt;</c> (la barra usa también <c>resource.&lt;id&gt;.short</c>, 04_Guion §12.11).
    /// El tope sale de 03_Balance §7.4: Comida 100; Madera, Metal, Pólvora y Textiles 50. Sin valores por defecto: se escriben en el .asset.
    /// </summary>
    [CreateAssetMenu(fileName = "ResourceDefinition", menuName = "Tupac Amaru/Resource Definition")]
    public sealed class ResourceDefinition : ScriptableObject
    {
        [Tooltip("Id fijo del recurso: comida, madera, metal, polvora o textiles.")]
        [SerializeField] private string _id;

        [SerializeField] private ResourceType _type;

        [Tooltip("Clave del nombre en el catálogo de textos: resource.<id> (la variante .short es la etiqueta de la barra).")]
        [SerializeField] private string _nameKey;

        [Tooltip("Icono de la barra del HUD (ART-UI02). Puede quedar vacío hasta que el Design Master lo entregue.")]
        [SerializeField] private Sprite _icon;

        [Tooltip("Tope de la reserva: Comida 100; Madera, Metal, Pólvora y Textiles 50 (03_Balance §7.4). Múltiplo de 0,25 y mayor que cero.")]
        [SerializeField] private float _cap;

        public string Id => _id;
        public ResourceType Type => _type;
        public string NameKey => _nameKey;
        public Sprite Icon => _icon;

        /// <summary>El tope del Dominio; falla si el valor no es múltiplo de 0,25 o no es mayor que cero.</summary>
        public ResourceCapRules ToCapRules()
        {
            if (string.IsNullOrEmpty(_id))
                throw new InvalidOperationException($"{name}: el recurso necesita un id.");
            return new ResourceCapRules(_type, FixedConversion.FromFloat(_cap, name + ".cap"));
        }

        /// <summary>
        /// Los topes de todos los recursos del juego; falla si falta alguno, si hay uno sin asignar o si un id o un tipo se repite.
        /// </summary>
        public static ResourceCapRules[] ToCapRules(IEnumerable<ResourceDefinition> definitions)
        {
            if (definitions == null) throw new ArgumentNullException(nameof(definitions));

            var rules = new List<ResourceCapRules>(ResourceTypes.Count);
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var types = new HashSet<ResourceType>();
            foreach (ResourceDefinition definition in definitions)
            {
                if (definition == null)
                    throw new InvalidOperationException("Hay un recurso de la reserva sin asignar.");

                ResourceCapRules rule = definition.ToCapRules();
                if (!ids.Add(definition._id))
                    throw new InvalidOperationException($"El id de recurso '{definition._id}' está repetido.");
                if (!types.Add(rule.Type))
                    throw new InvalidOperationException($"Hay dos recursos del tipo {rule.Type}.");
                rules.Add(rule);
            }

            for (int i = 0; i < ResourceTypes.Count; i++)
            {
                if (!types.Contains(ResourceTypes.At(i)))
                    throw new InvalidOperationException($"Falta el recurso {ResourceTypes.At(i)} (debe haber cinco ResourceDefinition).");
            }
            return rules.ToArray();
        }
    }
}
