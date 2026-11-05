using System.Collections.Generic;

namespace TupacAmaru.Domain.Map.Authoring
{
    /// <summary>
    /// Qué hizo un pincel: cuántas casillas pintó, cuántas rechazó y por qué, y qué capas limpió al pintar un terreno de
    /// agua (decisión 22-10). La ventana del editor lo muestra al usuario.
    /// </summary>
    public sealed class BrushResult
    {
        public int Painted { get; internal set; }

        /// <summary>Casillas cuya capa no se pintó porque su terreno no la admite.</summary>
        public int Rejected { get; internal set; }

        /// <summary>Razón del rechazo (clave de <see cref="TerrainLayerRules"/>); <c>null</c> si no hubo rechazos.</summary>
        public string RejectedReason { get; internal set; }

        public int RemovedRoads { get; internal set; }
        public int RemovedResources { get; internal set; }
        public int RemovedCovers { get; internal set; }
        public int RemovedReliefs { get; internal set; }
        public int RemovedBuildings { get; internal set; }
        public int RemovedSettlements { get; internal set; }

        public int RemovedDefenses { get; internal set; }

        /// <summary>Aristas con río que se apagaron (cada una en las dos casillas).</summary>
        public int RemovedRivers { get; internal set; }

        public bool RemovedPlaza { get; internal set; }

        public bool HasCleanup =>
            RemovedRoads + RemovedResources + RemovedCovers + RemovedReliefs + RemovedBuildings + RemovedSettlements
            + RemovedDefenses + RemovedRivers > 0
            || RemovedPlaza;

        /// <summary>Lista en español de lo que se quitó, p. ej. "camino, bosque y 2 ríos"; vacía si no se quitó nada.</summary>
        public string DescribeCleanup()
        {
            var parts = new List<string>();
            Add(parts, RemovedRoads, "camino", "caminos");
            Add(parts, RemovedResources, "recurso", "recursos");
            Add(parts, RemovedCovers, "bosque", "bosques");
            Add(parts, RemovedReliefs, "relieve", "relieves");
            Add(parts, RemovedBuildings, "edificio", "edificios");
            Add(parts, RemovedSettlements, "pueblo o zona", "pueblos o zonas");
            Add(parts, RemovedDefenses, "fortificación", "fortificaciones");
            Add(parts, RemovedRivers, "río", "ríos");
            if (RemovedPlaza) parts.Add("la Plaza de Armas");

            if (parts.Count == 0) return string.Empty;
            if (parts.Count == 1) return parts[0];
            return string.Join(", ", parts.GetRange(0, parts.Count - 1)) + " y " + parts[parts.Count - 1];
        }

        internal void Reject(string reason)
        {
            Rejected++;
            RejectedReason = reason;
        }

        private static void Add(List<string> parts, int count, string singular, string plural)
        {
            if (count == 1) parts.Add(singular);
            else if (count > 1) parts.Add(count + " " + plural);
        }
    }
}
