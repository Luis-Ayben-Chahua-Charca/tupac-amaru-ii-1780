using System;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Datos de un pueblo tal como los guarda <c>MapDefinition</c>. Valor plano y serializable;
    /// los campos son públicos para que Unity los serialice.
    /// </summary>
    [Serializable]
    public struct SettlementSpec
    {
        public string Id;
        public string NameKey;
        public bool IsIndestructible;
    }
}
