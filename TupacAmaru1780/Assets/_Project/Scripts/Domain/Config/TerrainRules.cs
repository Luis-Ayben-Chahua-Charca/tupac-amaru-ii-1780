using System;

namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Reglas inmutables de un terreno, tomadas de <c>TerrainDefinition</c>. Por ahora solo lo que
    /// necesita la colocación; el costo de movimiento se agrega con el A* (US-03).
    /// </summary>
    public sealed class TerrainRules
    {
        public string Id { get; }

        /// <summary>Laguna y agua: no se puede construir ni cruzar.</summary>
        public bool IsImpassable { get; }

        public TerrainRules(string id, bool isImpassable)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("El terreno necesita un id.", nameof(id));
            Id = id;
            IsImpassable = isImpassable;
        }
    }
}
