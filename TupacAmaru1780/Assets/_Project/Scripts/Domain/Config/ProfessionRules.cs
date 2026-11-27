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

        /// <summary>Herramienta con la que la profesión aplica sus bonos de trabajo (<c>associatedTool</c>, 03_Balance §4.4 y 11 §4: Artesano → martillo); <c>null</c> si no tiene.</summary>
        public string AssociatedTool { get; }

        /// <summary>Turnos que resta al fabricar si lleva su herramienta puesta (Artesano: <c>craftTurnReduction = 1</c>, 03_Balance §4.4).</summary>
        public int CraftTurnReduction { get; }

        /// <summary>
        /// Rendimiento del trabajo en bucle en porcentaje si lleva su herramienta (Agricultor y Pastor: <c>yieldMultiplier = 1.5</c> → 150;
        /// 03_Balance §4.4). 100 = sin bono.
        /// </summary>
        public int YieldPercent { get; }

        public ProfessionRules(
            string id, int attackBonus, int defenseBonus, Fixed4 moveBonus, Faction? factionOnly, bool ignoresReload,
            string associatedTool = null, int craftTurnReduction = 0, int yieldPercent = 100)
        {
            if (yieldPercent < 100)
                throw new ArgumentOutOfRangeException(nameof(yieldPercent), $"La profesión '{id}' no puede bajar el rendimiento.");
            YieldPercent = yieldPercent;
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("La profesión necesita un id.", nameof(id));

            Id = id;
            AttackBonus = attackBonus;
            DefenseBonus = defenseBonus;
            MoveBonus = moveBonus;
            FactionOnly = factionOnly;
            IgnoresReload = ignoresReload;
            if (craftTurnReduction < 0)
                throw new ArgumentOutOfRangeException(nameof(craftTurnReduction), $"La profesión '{id}' no puede sumar turnos al fabricar.");
            AssociatedTool = string.IsNullOrEmpty(associatedTool) ? null : associatedTool;
            CraftTurnReduction = craftTurnReduction;
        }

        /// <summary>Turnos que resta esta profesión al fabricar con ese equipo: solo si lleva su herramienta (decisión 26-11).</summary>
        public int CraftReductionWith(string equipmentId) =>
            CraftTurnReduction > 0 && AssociatedTool != null && equipmentId == AssociatedTool ? CraftTurnReduction : 0;

        /// <summary>Porcentaje de rendimiento con ese equipo: <see cref="YieldPercent"/> solo si lleva su herramienta; si no, 100.</summary>
        public int YieldPercentWith(string equipmentId) =>
            AssociatedTool != null && equipmentId == AssociatedTool ? YieldPercent : 100;
    }
}
