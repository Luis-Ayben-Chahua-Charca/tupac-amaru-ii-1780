using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Comprueba las invariantes de 11_TDD §9 y devuelve cada violación con su id (TC-INV-05). Es extensible: recibe sus reglas,
    /// y cada Issue agrega la suya. En #10 solo existe I2 (<see cref="NonNegativeResourcesRule"/>); #9 sumará «un trabajador por
    /// casilla» y #34 «un caballo en un solo lugar». Las reglas se ejecutan en el orden recibido, así el resultado es determinista.
    /// </summary>
    public sealed class InvariantChecker
    {
        private readonly List<IInvariantRule> _rules = new List<IInvariantRule>();

        public InvariantChecker(IEnumerable<IInvariantRule> rules)
        {
            foreach (IInvariantRule rule in rules ?? throw new ArgumentNullException(nameof(rules)))
                _rules.Add(rule ?? throw new ArgumentException("Una regla de invariante no puede ser nula.", nameof(rules)));
        }

        /// <summary>Un comprobador con las reglas que ya existen (hoy solo I2).</summary>
        public static InvariantChecker CreateDefault() => new InvariantChecker(new IInvariantRule[] { new NonNegativeResourcesRule() });

        /// <summary>Todas las violaciones del estado; la lista está vacía si todo se cumple.</summary>
        public IReadOnlyList<InvariantViolation> Check(InvariantContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));

            var violations = new List<InvariantViolation>();
            foreach (IInvariantRule rule in _rules)
                rule.Check(context, violations);
            return violations;
        }
    }
}
