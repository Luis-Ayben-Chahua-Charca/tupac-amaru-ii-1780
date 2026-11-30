using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Horses
{
    /// <summary>
    /// Caballos de la partida al empezar (03 §7.4; decisión 29-11, Q2): <c>initialStableHorses</c> en el Establo propio de la base de
    /// abastecimiento del bando (Tinta), los primeros <c>initialSaddledHorses</c> ensillados. Sin ids de pueblo ni de edificio en el código.
    /// </summary>
    public static class HorseSetup
    {
        /// <summary>Pone los caballos iniciales; falso si el bando no tiene un Establo en su base (no pone ninguno).</summary>
        public static bool PlaceInitial(HorseRegistry horses, StableLocator stables, Faction faction, HorseSettings settings)
        {
            if (horses == null) throw new ArgumentNullException(nameof(horses));
            if (stables == null) throw new ArgumentNullException(nameof(stables));
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            if (!stables.TryFindInSupplyBase(faction, out HexCoord stable)) return false;

            for (int i = 0; i < settings.InitialStableHorses; i++)
                horses.AddInStable(faction, stable, i < settings.InitialSaddledHorses);
            return true;
        }
    }
}
