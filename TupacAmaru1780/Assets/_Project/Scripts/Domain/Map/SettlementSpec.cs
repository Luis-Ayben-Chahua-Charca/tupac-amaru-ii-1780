using System;
using TupacAmaru.Domain.Territory;

namespace TupacAmaru.Domain.Map
{
    /// <summary>
    /// Datos de un pueblo tal como los guarda <c>MapDefinition</c>. Valor plano y serializable;
    /// los campos son públicos para que Unity los serialice. La guarnición no se guarda: se deriva de los
    /// spawns realistas dentro de la zona del pueblo (decisión 23-10).
    /// </summary>
    [Serializable]
    public struct SettlementSpec
    {
        public string Id;
        public string NameKey;
        public bool IsIndestructible;

        /// <summary>Reclutas neutrales disponibles en el pueblo (03_Balance §8.1).</summary>
        public int NeutralQuota;

        /// <summary>Control al empezar la partida; el valor por defecto es <see cref="SettlementControl.Neutral"/>.</summary>
        public SettlementControl InitialControl;

        /// <summary>Base de abastecimiento: en su zona, las unidades del bando que lo controla están Abastecidas (Tinta; 11_TDD §5.4, #30).</summary>
        public bool IsSupplyBase;
    }
}
