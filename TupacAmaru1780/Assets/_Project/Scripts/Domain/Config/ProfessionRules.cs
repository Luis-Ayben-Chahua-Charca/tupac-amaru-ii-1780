using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de una profesión, tomadas de <c>ProfessionDefinition</c>. Solo lo que cambia las
    /// estadísticas y quién puede tenerla (<c>03_Balance</c> §4.4); los bonos de rendimiento y de turnos llegan en S3.
    /// </summary>
    public sealed class ProfessionRules
    {
        public string Id { get; }
        public int AttackBonus { get; }
        public int DefenseBonus { get; }
        public Fixed4 MoveBonus { get; }

        /// <summary>Si tiene valor, solo ese bando puede tener la profesión (Formación militar: solo realistas).</summary>
        public Faction? FactionOnly { get; }

        /// <summary>La unidad no se queda recargando el mosquete (Formación militar).</summary>
        public bool IgnoresReload { get; }

        public ProfessionRules(string id, int attackBonus, int defenseBonus, Fixed4 moveBonus, Faction? factionOnly, bool ignoresReload)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("La profesión necesita un id.", nameof(id));

            Id = id;
            AttackBonus = attackBonus;
            DefenseBonus = defenseBonus;
            MoveBonus = moveBonus;
            FactionOnly = factionOnly;
            IgnoresReload = ignoresReload;
        }
    }
}
