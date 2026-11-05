using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Commands
{
    /// <summary>Orden de mover una unidad a una casilla. La ruta no viaja en la orden: la calcula <c>MovePlanner</c>.</summary>
    public sealed class MoveCommand : ICommand
    {
        public UnitId Unit { get; }

        public HexCoord Destination { get; }

        public MoveCommand(UnitId unit, HexCoord destination)
        {
            Unit = unit;
            Destination = destination;
        }
    }
}
