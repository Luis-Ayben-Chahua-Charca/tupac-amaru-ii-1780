using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Una unidad se movió por una ruta. Lleva la ruta completa, del origen al destino: la lógica ya terminó y la vista
    /// (<c>UnitView</c>) la recorre con animación (11_TDD §6.20). La casilla de la unidad ya es la del destino. Si la
    /// unidad cayó en una emboscada (había un enemigo que no veía en su ruta), la ruta llega solo hasta donde se detuvo
    /// y <see cref="StoppedByAmbush"/> es verdadero (decisión 26-10); si se detuvo en la primera casilla, la ruta
    /// es solo el origen.
    /// </summary>
    public sealed class UnitMoved : DomainEvent
    {
        public UnitId Unit { get; }

        /// <summary>Casillas del recorrido, del origen al destino (al menos dos; solo el origen si la emboscada la frenó de entrada).</summary>
        public IReadOnlyList<HexCoord> Path { get; }

        /// <summary>Movimiento que se gastó.</summary>
        public Fixed4 Cost { get; }

        /// <summary>Movimiento que le queda a la unidad tras moverse.</summary>
        public Fixed4 MovementLeft { get; }

        /// <summary>La unidad se detuvo antes del destino porque había un enemigo no visto en la ruta (11_TDD §5.6).</summary>
        public bool StoppedByAmbush { get; }

        public HexCoord From => Path[0];

        public HexCoord To => Path[Path.Count - 1];

        public UnitMoved(
            int turn, string cause, UnitId unit, IReadOnlyList<HexCoord> path, Fixed4 cost, Fixed4 movementLeft,
            bool stoppedByAmbush = false)
            : base(turn, cause)
        {
            if (path == null || path.Count < (stoppedByAmbush ? 1 : 2))
                throw new ArgumentException("El recorrido necesita al menos el origen y el destino.", nameof(path));
            StoppedByAmbush = stoppedByAmbush;
            Unit = unit;
            Path = path;
            Cost = cost;
            MovementLeft = movementLeft;
        }
    }
}
