using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Commands
{
    /// <summary>
    /// Montar el caballo suelto ensillado de una casilla (clic derecho, 01 §18.7; TC-CMD-06; #34). La valida y ejecuta
    /// <see cref="CommandExecutor"/> con <c>HorseRiding.TryMountAt</c>; la casilla 6 del panel usa <c>MountAction.Toggle</c>.
    /// </summary>
    public sealed class MountCommand : ICommand
    {
        public MountCommand(UnitId unit, HexCoord target)
        {
            Unit = unit;
            Target = target;
        }

        public UnitId Unit { get; }

        /// <summary>Casilla del caballo: la de la unidad o una vecina.</summary>
        public HexCoord Target { get; }
    }
}
