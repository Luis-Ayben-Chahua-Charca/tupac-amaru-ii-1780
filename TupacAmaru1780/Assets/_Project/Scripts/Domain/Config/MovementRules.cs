using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Parámetros generales del costo de movimiento (<c>GameBalanceConfig</c>): el mínimo por casilla
    /// (<c>minMoveCost</c>), el recargo por cruzar una arista con río (<c>riverCrossCost</c>) y la regla de
    /// movimiento mínimo (<c>minOneTileMove</c>). Ver 03_Balance §6.1 y §6.2, y 11_TDD §5.6.
    /// </summary>
    public sealed class MovementRules
    {
        public Fixed4 MinMoveCost { get; }
        public Fixed4 RiverCrossCost { get; }

        /// <summary>
        /// Con el movimiento completo, una unidad siempre puede entrar a una casilla vecina transitable aunque
        /// cueste más que su movimiento, y gasta todo (decisión 22-10, 03_Balance §6.2).
        /// </summary>
        public bool MinOneTileMove { get; }

        public MovementRules(Fixed4 minMoveCost, Fixed4 riverCrossCost, bool minOneTileMove)
        {
            if (!(minMoveCost > Fixed4.Zero))
                throw new ArgumentOutOfRangeException(nameof(minMoveCost), "El costo mínimo debe ser mayor que cero.");
            if (riverCrossCost.IsNegative)
                throw new ArgumentException("El recargo del río no puede ser negativo.", nameof(riverCrossCost));
            MinMoveCost = minMoveCost;
            RiverCrossCost = riverCrossCost;
            MinOneTileMove = minOneTileMove;
        }
    }
}
