using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Orden de fabricación en curso (11_TDD §6.6, DA-42; #32). Los recursos ya se descontaron al crearla y <see cref="TotalTurns"/>
    /// se fijó una sola vez (I12): si el Artesano o el aura cambian después, la orden no cambia. <see cref="Remaining"/> baja 1 en el
    /// paso 1c; en 0 entrega el objeto al Depósito y libera al trabajador. La crea y la avanza <see cref="ProductionSystem"/>.
    /// </summary>
    public sealed class ProductionOrder
    {
        internal ProductionOrder(
            int id, string itemId, string buildingId, HexCoord building, UnitId worker, Faction faction, int createdTurn, int totalTurns)
        {
            Id = id;
            ItemId = itemId;
            BuildingId = buildingId;
            Building = building;
            Worker = worker;
            Faction = faction;
            CreatedTurn = createdTurn;
            TotalTurns = totalTurns;
            Remaining = totalTurns;
        }

        /// <summary>Número de la orden, único en la partida.</summary>
        public int Id { get; }

        public string ItemId { get; }

        /// <summary>Id del edificio donde se fabrica (Herrería u Obraje).</summary>
        public string BuildingId { get; }

        /// <summary>Casilla del edificio; el trabajador está en ella.</summary>
        public HexCoord Building { get; }

        /// <summary>Comunero Ocupado hasta la entrega o la cancelación (decisión 26-11).</summary>
        public UnitId Worker { get; }

        public Faction Faction { get; }

        public int CreatedTurn { get; }

        /// <summary>Turnos totales, fijados al crear: <c>max(1, base − Artesano − logística + penalización)</c>. Inmutable (I12).</summary>
        public int TotalTurns { get; }

        /// <summary>Turnos que faltan; en 0 se entrega.</summary>
        public int Remaining { get; private set; }

        /// <summary>Turno en que se entrega (paso 1c): nunca antes de <c>CreatedTurn + TotalTurns</c> (I7).</summary>
        public int DeliveryTurn => CreatedTurn + TotalTurns;

        internal bool Advance()
        {
            Remaining--;
            return Remaining <= 0;
        }
    }
}
