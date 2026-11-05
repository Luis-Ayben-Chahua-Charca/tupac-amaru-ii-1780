using System;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Capas de una casilla (DA-48) que pueden cambiar a la vez. Las usa <see cref="TileChanged"/>
    /// para que cada vista redibuje solo lo que le toca. Ver 11_TDD §6.20.
    /// </summary>
    [Flags]
    public enum TileLayers
    {
        None = 0,
        Terrain = 1,
        Relief = 2,
        Cover = 4,
        Resource = 8,
        Road = 16,
        River = 32,
        Building = 64
    }
}
