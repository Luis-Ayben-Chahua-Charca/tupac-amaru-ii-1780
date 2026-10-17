using System;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Datos pintados de una casilla, tal como los escribe el editor de mapa. Es un valor plano
    /// y serializable: <c>MapDefinition</c> (Data) lo guarda y <see cref="MapLoader"/> lo convierte
    /// en <see cref="Tile"/>. Los campos son públicos para que Unity los serialice.
    /// Cantidades en cuartos (<c>Fixed4.Quarters</c>); cadena vacía = sin recurso, sin edificio o sin pueblo.
    /// </summary>
    [Serializable]
    public struct TileSpec
    {
        public string Terrain;
        public Relief Relief;
        public CoverType Cover;
        public int WoodStockQuarters;
        public string ResourceId;
        public int ResourceStockQuarters;
        public RoadLevel Road;

        /// <summary>Bits de <c>RiverMask</c> tal como se pintaron (6 bits).</summary>
        public int RiverBits;

        public int DefenseBonus;

        /// <summary>Id del pueblo al que pertenece la casilla; vacío si no pertenece a ninguno.</summary>
        public string SettlementId;

        public ZoneKind Zone;
        public string BuildingId;
    }
}
