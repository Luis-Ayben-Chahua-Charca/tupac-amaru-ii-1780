using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Una fila de la tabla provisional de bando por id de posición inicial (decisión 23-10): de qué bando es la unidad,
    /// el líder o el marcador, y si el mapa puede colocarlo al empezar la partida. Valor plano y serializable: lo guarda
    /// <c>MapEditorSettings</c> (dato de editor). En US-04 se reemplaza por <c>UnitDefinition.faction</c> y una marca del
    /// dato (p. ej. <c>allowedAsSpawn = false</c>).
    /// </summary>
    [Serializable]
    public struct SpawnUnitRule
    {
        public string UnitId;
        public Faction Side;

        /// <summary>Falso si el id no se coloca como posición inicial (Avilés llega por evento, 03_Balance §10.4).</summary>
        public bool AllowedAsSpawn;

        public SpawnUnitRule(string unitId, Faction side, bool allowedAsSpawn = true)
        {
            UnitId = unitId;
            Side = side;
            AllowedAsSpawn = allowedAsSpawn;
        }
    }
}
