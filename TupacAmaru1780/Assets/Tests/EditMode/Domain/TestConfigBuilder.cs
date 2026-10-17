using System.Linq;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>
    /// Arma a mano la configuración inmutable que el Dominio recibe desde Data (11_TDD §4.2),
    /// citando el origen de cada valor.
    /// </summary>
    public static class TestConfigBuilder
    {
        /// <summary>Los 6 recursos de casilla con sus ids y <c>workKind</c> fijos.</summary>
        public static ResourceRules[] Resources() => new[]
        {
            new ResourceRules("maiz", WorkKind.Harvest, Fixed4.Zero),                   // 11_TDD §4.1
            new ResourceRules("ovejas", WorkKind.Herd, Fixed4.Zero),                    // 11_TDD §4.1
            new ResourceRules("vacas", WorkKind.Herd, Fixed4.Zero),                     // 11_TDD §4.1
            new ResourceRules("llamas_alpacas", WorkKind.Herd, Fixed4.Zero),            // 11_TDD §4.1
            new ResourceRules("vizcachas", WorkKind.Hunt, Fixed4.Zero),                 // 11_TDD §4.1
            new ResourceRules("frutales", WorkKind.Gather, Fixed4.FromUnits(12))        // 11_TDD §4.1; stock 12: 03_Balance §7.5
        };

        /// <summary>Crea el nodo de recurso de una casilla igual que lo haría <c>MapLoader</c>.</summary>
        public static ResourceNode NodeOf(string resourceId) =>
            Resources().First(rules => rules.Id == resourceId).CreateNode();
    }
}
