using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de un terreno, tomadas de <c>TerrainDefinition</c>: si es intransitable y su costo
    /// base de movimiento (03_Balance §6.1). Los demás campos (forrajeo, etc.) llegan con su historia.
    /// </summary>
    public sealed class TerrainRules
    {
        public string Id { get; }

        /// <summary>Laguna y agua: no se puede construir ni cruzar.</summary>
        public bool IsImpassable { get; }

        /// <summary>Costo de entrar con relieve plano; no se usa si el terreno es intransitable.</summary>
        public Fixed4 MoveCost { get; }

        public TerrainRules(string id, bool isImpassable, Fixed4 moveCost)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El terreno necesita un id.", nameof(id));
            if (moveCost.IsNegative)
                throw new ArgumentException("El costo de movimiento no puede ser negativo.", nameof(moveCost));
            Id = id;
            IsImpassable = isImpassable;
            MoveCost = moveCost;
        }
    }
}
