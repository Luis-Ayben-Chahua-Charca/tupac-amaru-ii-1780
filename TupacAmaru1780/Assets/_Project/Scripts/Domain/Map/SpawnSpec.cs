using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Posición inicial de una unidad, un líder o un marcador, tal como la guarda <c>MapDefinition</c>
    /// (<c>spawns[]</c>, lista única; decisión 23-10). Valor plano y serializable: los campos son públicos
    /// para que Unity los serialice. La guarnición de un pueblo se deriva de los spawns realistas de su zona.
    /// </summary>
    [Serializable]
    public struct SpawnSpec
    {
        public Faction Side;

        /// <summary>Id de <see cref="UnitIds"/>: tipo de unidad, líder o marcador.</summary>
        public string UnitId;

        public int Col;
        public int Row;

        public SpawnSpec(Faction side, string unitId, int col, int row)
        {
            Side = side;
            UnitId = unitId;
            Col = col;
            Row = row;
        }

        /// <summary>Casilla de la posición, en coordenadas de columna y fila.</summary>
        public OffsetCoord Position => new OffsetCoord(Col, Row);
    }
}
