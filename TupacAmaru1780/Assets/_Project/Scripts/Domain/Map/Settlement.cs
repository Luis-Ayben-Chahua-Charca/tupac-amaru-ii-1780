using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Territory;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Pueblo o ciudad del mapa: id, clave de nombre (<c>place.id</c>), indestructibilidad, cupo y control inicial.
    /// Refuerzos pasivos llegan con US-20; pueblo aliado con US-19.
    /// <see cref="Zone"/> y <see cref="Garrison"/> no se guardan: <see cref="MapData"/> las deriva al cargar
    /// (la zona, de las casillas; la guarnición, de los spawns realistas dentro de la zona).
    /// Ver 11_Arquitectura_Tecnica_TDD §5.4.
    /// </summary>
    public sealed class Settlement
    {
        private readonly List<HexCoord> _zone = new List<HexCoord>();
        private readonly List<SpawnSpec> _garrison = new List<SpawnSpec>();

        public SettlementId Id { get; }

        /// <summary>Clave del texto del nombre; el texto vive en el archivo de localización.</summary>
        public string NameKey { get; }

        /// <summary>Solo el Cusco en este escenario: sus casillas nunca se destruyen (I1).</summary>
        public bool IsIndestructible { get; }

        /// <summary>Reclutas neutrales disponibles (03_Balance §8.1). Se carga tal cual; <c>MapValidator</c> informa los negativos.</summary>
        public int NeutralQuota { get; }

        /// <summary>Control al empezar la partida.</summary>
        public SettlementControl InitialControl { get; }

        /// <summary>
        /// Base de abastecimiento (Tinta en este escenario; 11_TDD §5.4 y §6.4, #30): en su zona, las unidades del bando que lo controla
        /// están Abastecidas y comen de la reserva.
        /// </summary>
        public bool IsSupplyBase { get; }

        /// <summary>
        /// Control actual: decide qué edificios son propios de cada bando (11_TDD §6.8, decisión 26-11). Hoy es el inicial;
        /// lo cambiará <c>TerritorySystem</c> (S4, 11_TDD §6.16).
        /// </summary>
        public SettlementControl Control { get; }

        /// <summary>Casillas del pueblo, en orden de índice del mapa.</summary>
        public IReadOnlyList<HexCoord> Zone => _zone;

        /// <summary>
        /// Unidades realistas iniciales dentro de la zona, en el orden de los spawns. Sin marcadores
        /// (caballo, animal de carga) ni unidades rebeldes.
        /// </summary>
        public IReadOnlyList<SpawnSpec> Garrison => _garrison;

        public Settlement(
            SettlementId id, string nameKey, bool isIndestructible,
            int neutralQuota = 0, SettlementControl initialControl = SettlementControl.Neutral, bool isSupplyBase = false)
        {
            if (string.IsNullOrEmpty(nameKey))
                throw new ArgumentException("El pueblo necesita la clave de su nombre.", nameof(nameKey));
            Id = id;
            NameKey = nameKey;
            IsIndestructible = isIndestructible;
            NeutralQuota = neutralQuota;
            InitialControl = initialControl;
            Control = initialControl;
            IsSupplyBase = isSupplyBase;
        }

        internal void AddToZone(HexCoord coord) => _zone.Add(coord);

        internal void AddToGarrison(SpawnSpec spawn) => _garrison.Add(spawn);
    }
}
