using System.Collections.Generic;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Map;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// Reglas del Dominio ya construidas a partir de las definiciones de Data, listas para el editor de mapa:
    /// el validador, la regla de ríos del pincel de aristas y las reglas de recurso que necesita <c>MapLoader</c>.
    /// Se arma con <see cref="MapEditorSettings.BuildContext"/>.
    /// </summary>
    public sealed class MapEditorContext
    {
        public MapValidator Validator { get; }
        public RiverRules Rivers { get; }
        public IReadOnlyList<ResourceRules> ResourceRules { get; }

        public MapEditorContext(MapValidator validator, RiverRules rivers, IReadOnlyList<ResourceRules> resourceRules)
        {
            Validator = validator;
            Rivers = rivers;
            ResourceRules = resourceRules;
        }
    }
}
