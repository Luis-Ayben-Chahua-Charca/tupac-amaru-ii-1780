using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de un terreno, tomadas de <c>TerrainDefinition</c>: si es intransitable, si es agua y su
    /// costo base de movimiento (03_Balance §6.1). Los demás campos (forrajeo, etc.) llegan con su historia.
    /// </summary>
    public sealed class TerrainRules
    {
        public string Id { get; }

        /// <summary>No se puede cruzar ni construir en él (la laguna hoy).</summary>
        public bool IsImpassable { get; }

        /// <summary>Es agua: no admite ríos en sus aristas (07_Biblia_de_Arte §6.1.8). No es lo mismo que intransitable.</summary>
        public bool IsWater { get; }

        /// <summary>Costo de entrar con relieve plano; no se usa si el terreno es intransitable.</summary>
        public Fixed4 MoveCost { get; }

        /// <summary>
        /// No admite la capa de recurso (decisión 26-11: terreno Ciudad/pueblo). Pintar el terreno sobre un recurso sí se puede;
        /// <c>MapValidator</c> informa el error en esa casilla.
        /// </summary>
        public bool RejectsResource { get; }

        /// <summary>
        /// Comida que da forrajear aquí a un trabajador (03_Balance §7.3); el armado recibe ×<c>armedForageFactor</c>. <c>null</c> = no se
        /// forrajea (Ciudad/pueblo: ahí se come de la reserva).
        /// </summary>
        public Fixed4? ForageWorker { get; }

        public TerrainRules(
            string id, bool isImpassable, bool isWater, Fixed4 moveCost, bool rejectsResource = false, Fixed4? forageWorker = null)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El terreno necesita un id.", nameof(id));
            if (moveCost.IsNegative)
                throw new ArgumentException("El costo de movimiento no puede ser negativo.", nameof(moveCost));
            Id = id;
            IsImpassable = isImpassable;
            IsWater = isWater;
            MoveCost = moveCost;
            RejectsResource = rejectsResource;
            if (forageWorker.HasValue && forageWorker.Value.IsNegative)
                throw new ArgumentException($"El terreno '{id}' no puede tener forrajeo negativo.", nameof(forageWorker));
            ForageWorker = forageWorker;
        }
    }
}
