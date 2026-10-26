using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Una unidad se movió por una ruta. Lleva la ruta completa, del origen al destino: la lógica ya terminó y la vista
    /// (<c>UnitView</c>) la recorre con animación (11_TDD §6.20). La casilla de la unidad ya es la del destino.
    /// </summary>
    public sealed class UnitMoved : DomainEvent
    {
        public UnitId Unit { get; }

        /// <summary>Casillas del recorrido, del origen al destino (al menos dos).</summary>
        public IReadOnlyList<HexCoord> Path { get; }

        /// <summary>Movimiento que se gastó.</summary>
        public Fixed4 Cost { get; }

        /// <summary>Movimiento que le queda a la unidad tras moverse.</summary>
        public Fixed4 MovementLeft { get; }

        public HexCoord From => Path[0];

        public HexCoord To => Path[Path.Count - 1];

        public UnitMoved(int turn, string cause, UnitId unit, IReadOnlyList<HexCoord> path, Fixed4 cost, Fixed4 movementLeft)
            : base(turn, cause)
        {
            if (path == null || path.Count < 2)
                throw new ArgumentException("El recorrido necesita al menos el origen y el destino.", nameof(path));
            Unit = unit;
            Path = path;
            Cost = cost;
            MovementLeft = movementLeft;
        }
    }
}
