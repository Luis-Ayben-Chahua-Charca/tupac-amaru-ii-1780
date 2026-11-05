using System;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Lo que <see cref="InvariantChecker"/> puede inspeccionar. Hasta que exista <c>GameState</c> (11_TDD §4.4) agrupa solo
    /// la reserva y el Depósito de cada bando; cada Issue que añade una invariante agrega aquí lo que necesita (#9: trabajadores
    /// por casilla; #34: caballos).
    /// </summary>
    public sealed class InvariantContext
    {
        public FactionStockpiles Stockpiles { get; }

        public InvariantContext(FactionStockpiles stockpiles)
        {
            Stockpiles = stockpiles ?? throw new ArgumentNullException(nameof(stockpiles));
        }
    }
}
