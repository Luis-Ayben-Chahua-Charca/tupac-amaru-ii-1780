using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Un trabajo en bucle terminó un ciclo y entregó (paso 1d; #9). Si <see cref="Finished"/>, la fuente se agotó y el trabajador ya
    /// quedó libre; si no, empezó otro ciclo sin nueva orden.
    /// </summary>
    public sealed class WorkCycleCompleted : DomainEvent
    {
        public Faction Faction { get; }

        public HexCoord Tile { get; }

        public UnitId Worker { get; }

        /// <summary>Lo entregado, ya limitado por el stock (antes del tope de la reserva o de la carga).</summary>
        public ResourceCost Delivered { get; }

        /// <summary>Fue a la carga de la unidad (caza y recolección), no a la reserva.</summary>
        public bool ToCarry { get; }

        /// <summary>La fuente se agotó: el trabajo terminó y la unidad quedó libre.</summary>
        public bool Finished { get; }

        public WorkCycleCompleted(
            int turn, string cause, Faction faction, HexCoord tile, UnitId worker, ResourceCost delivered, bool toCarry, bool finished)
            : base(turn, TurnStep.Work, cause)
        {
            Faction = faction;
            Tile = tile;
            Worker = worker;
            Delivered = delivered;
            ToCarry = toCarry;
            Finished = finished;
        }
    }
}
