using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Un error del mapa con su casilla (y la segunda casilla si afecta a una arista). El mensaje está en
    /// español y usa columna y fila, las mismas que muestra el editor.
    /// </summary>
    public sealed class MapIssue
    {
        public MapIssueKind Kind { get; }

        /// <summary>Casilla del error; <c>null</c> si el error no es de una casilla concreta.</summary>
        public HexCoord? Coord { get; }

        /// <summary>Segunda casilla cuando el error es de una arista (río asimétrico).</summary>
        public HexCoord? OtherCoord { get; }

        public string Message { get; }

        /// <summary>Capa afectada, cuando el error es de una capa concreta (agua con camino, recurso…).</summary>
        public MapLayer? Layer { get; }

        public MapIssue(MapIssueKind kind, HexCoord? coord, HexCoord? otherCoord, string message)
            : this(kind, coord, otherCoord, message, null)
        {
        }

        public MapIssue(MapIssueKind kind, HexCoord? coord, HexCoord? otherCoord, string message, MapLayer? layer)
        {
            if (string.IsNullOrEmpty(message))
                throw new ArgumentException("Un error del mapa necesita un mensaje.", nameof(message));
            Kind = kind;
            Coord = coord;
            OtherCoord = otherCoord;
            Message = message;
            Layer = layer;
        }

        public override string ToString() => $"{Kind}: {Message}";
    }
}
