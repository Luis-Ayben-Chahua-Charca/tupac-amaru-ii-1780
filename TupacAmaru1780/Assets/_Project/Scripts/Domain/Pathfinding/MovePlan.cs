using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>
    /// Qué pasaría si una unidad fuera a una casilla: la ruta, su costo y cuánto movimiento le queda; o la razón por la
    /// que no puede. La previsualización la muestra y la ejecución la aplica tal cual, así la ruta previsualizada es la
    /// ejecutada (TC-MOV-09). Es un valor inmutable: se puede conservar entre consultas.
    /// </summary>
    public sealed class MovePlan
    {
        private static readonly HexCoord[] NoPath = new HexCoord[0];

        public bool IsValid { get; }

        /// <summary>Clave de la razón del rechazo (<c>move.*</c>); <c>null</c> si el movimiento es válido.</summary>
        public string ReasonKey { get; }

        /// <summary>Casillas de la ruta, del origen al destino; vacía si no es válido.</summary>
        public IReadOnlyList<HexCoord> Path { get; }

        /// <summary>Costo de la ruta tal como lo calcula <see cref="MovementCost"/>.</summary>
        public Fixed4 PathCost { get; }

        /// <summary>
        /// Movimiento que se gasta. Es el costo de la ruta, salvo al entrar a una vecina que cuesta más que el movimiento
        /// con el movimiento completo (<c>minOneTileMove</c>): entonces se gasta todo.
        /// </summary>
        public Fixed4 Spent { get; }

        /// <summary>Movimiento que le queda a la unidad tras ejecutar el plan.</summary>
        public Fixed4 MovementAfter { get; }

        public HexCoord Destination => Path.Count > 0 ? Path[Path.Count - 1] : default;

        private MovePlan(bool isValid, string reasonKey, IReadOnlyList<HexCoord> path, Fixed4 pathCost, Fixed4 spent, Fixed4 movementAfter)
        {
            IsValid = isValid;
            ReasonKey = reasonKey;
            Path = path;
            PathCost = pathCost;
            Spent = spent;
            MovementAfter = movementAfter;
        }

        public static MovePlan Valid(IReadOnlyList<HexCoord> path, Fixed4 pathCost, Fixed4 spent, Fixed4 movementAfter) =>
            new MovePlan(true, null, path, pathCost, spent, movementAfter);

        public static MovePlan Rejected(string reasonKey) =>
            new MovePlan(false, reasonKey, NoPath, Fixed4.Zero, Fixed4.Zero, Fixed4.Zero);
    }
}
