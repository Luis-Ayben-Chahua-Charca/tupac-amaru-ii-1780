using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Pueblo o ciudad del mapa. Mínimo de US-01: id, clave de nombre e indestructibilidad.
    /// Cupo, control inicial y guarnición llegan con US-12; refuerzos con US-20; pueblo aliado con US-19.
    /// <see cref="Zone"/> no se guarda: <see cref="MapData"/> la deriva de las casillas al cargar.
    /// Ver 11_Arquitectura_Tecnica_TDD §5.4.
    /// </summary>
    public sealed class Settlement
    {
        private readonly List<HexCoord> _zone = new List<HexCoord>();

        public SettlementId Id { get; }

        /// <summary>Clave del texto del nombre; el texto vive en el archivo de localización.</summary>
        public string NameKey { get; }

        /// <summary>Solo el Cusco en este escenario: sus casillas nunca se destruyen (I1).</summary>
        public bool IsIndestructible { get; }

        /// <summary>Casillas del pueblo, en orden de índice del mapa.</summary>
        public IReadOnlyList<HexCoord> Zone => _zone;

        public Settlement(SettlementId id, string nameKey, bool isIndestructible)
        {
            if (string.IsNullOrEmpty(nameKey))
                throw new ArgumentException("El pueblo necesita la clave de su nombre.", nameof(nameKey));
            Id = id;
            NameKey = nameKey;
            IsIndestructible = isIndestructible;
        }

        internal void AddToZone(HexCoord coord) => _zone.Add(coord);
    }
}
