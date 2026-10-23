using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Qué bando puede colocar cada id como posición inicial, guiado por datos (decisión 23-10): un dragón no es
    /// rebelde, un comunero no es realista, y Avilés no se coloca al inicio porque llega por evento. La tabla es
    /// provisional hasta US-04 (<c>UnitDefinition.faction</c>). La usan el pincel de posiciones, el validador y la
    /// ventana (que solo ofrece los ids del bando elegido).
    /// </summary>
    public sealed class SpawnSideRules
    {
        /// <summary>El id no está en la tabla.</summary>
        public const string UnknownUnit = "spawn.unknownUnit";

        /// <summary>El id no se coloca como posición inicial (llega por evento).</summary>
        public const string NotAllowed = "spawn.notAllowed";

        /// <summary>El id es del otro bando.</summary>
        public const string WrongSide = "spawn.wrongSide";

        private readonly List<SpawnUnitRule> _rules = new List<SpawnUnitRule>();
        private readonly Dictionary<string, SpawnUnitRule> _byId = new Dictionary<string, SpawnUnitRule>();

        public SpawnSideRules(IEnumerable<SpawnUnitRule> rules)
        {
            foreach (SpawnUnitRule rule in rules ?? throw new ArgumentNullException(nameof(rules)))
            {
                if (string.IsNullOrEmpty(rule.UnitId))
                    throw new ArgumentException("Una fila de la tabla de bandos no tiene id.", nameof(rules));
                if (_byId.ContainsKey(rule.UnitId))
                    throw new ArgumentException($"El id '{rule.UnitId}' está repetido en la tabla de bandos.", nameof(rules));
                _byId.Add(rule.UnitId, rule);
                _rules.Add(rule);
            }
        }

        /// <summary>Si el bando puede tener esa unidad al empezar; si no, la razón. Se comprueba en ese orden: tabla, permiso, bando.</summary>
        public ValidationResult CanSpawn(SpawnSide side, string unitId)
        {
            if (!_byId.TryGetValue(unitId ?? string.Empty, out SpawnUnitRule rule)) return ValidationResult.Fail(UnknownUnit);
            if (!rule.AllowedAsSpawn) return ValidationResult.Fail(NotAllowed);
            return rule.Side == side ? ValidationResult.Ok : ValidationResult.Fail(WrongSide);
        }

        /// <summary>Ids que el bando puede colocar, en el orden de la tabla (la lista que ofrece la ventana).</summary>
        public IReadOnlyList<string> AllowedIds(SpawnSide side)
        {
            var ids = new List<string>();
            foreach (SpawnUnitRule rule in _rules)
                if (rule.AllowedAsSpawn && rule.Side == side) ids.Add(rule.UnitId);
            return ids;
        }
    }
}
