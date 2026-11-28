using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Una unidad se retiró a su pueblo (11_TDD §6.1; 03_Balance §7.2; TC-RAT-07): sale del mapa sin imagen de muerte y su pueblo de
    /// origen pierde cupo. <see cref="Origin"/> es <c>null</c> si la unidad no tenía pueblo de origen (no se tocó ningún cupo).
    /// </summary>
    public sealed class UnitRetired : DomainEvent
    {
        public UnitRetired(
            int turn, TurnStep step, string cause, UnitId unit, Faction faction, string definitionId, HexCoord at,
            SettlementId? origin, int quotaLost)
            : base(turn, step, cause)
        {
            Unit = unit;
            Faction = faction;
            DefinitionId = definitionId;
            At = at;
            Origin = origin;
            QuotaLost = quotaLost;
        }

        public UnitId Unit { get; }

        public Faction Faction { get; }

        /// <summary>Definición de la unidad, para su nombre (<c>unit.&lt;id&gt;</c>).</summary>
        public string DefinitionId { get; }

        /// <summary>Casilla donde estaba al retirarse.</summary>
        public HexCoord At { get; }

        public SettlementId? Origin { get; }

        /// <summary>Cupo que perdió de verdad su pueblo (0 si no tenía origen o el cupo ya estaba en 0).</summary>
        public int QuotaLost { get; }
    }
}
