using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Horses
{
    /// <summary>
    /// Valores de los caballos (03_Balance §7.4 y §7.6; decisiones del humano, 29-11), tomados de <c>GameBalanceConfig</c>. Los ids del
    /// objeto de montura del jinete (<c>caballo_ensillado</c>) y de la montura que se gasta al ensillar llegan por datos.
    /// </summary>
    public sealed class HorseSettings
    {
        public HorseSettings(
            int breedTurns, Fixed4 breedFoodCost, int stableCap, int guardRange, int stableRange, int initialStableHorses,
            int initialSaddledHorses, string mountItemId, string saddleItemId)
        {
            if (breedTurns < 1) throw new ArgumentOutOfRangeException(nameof(breedTurns), "La cría necesita al menos 1 turno.");
            if (breedFoodCost.IsNegative) throw new ArgumentOutOfRangeException(nameof(breedFoodCost), "La cría no puede costar negativo.");
            if (stableCap < 0 || guardRange < 0 || stableRange < 0)
                throw new ArgumentException("El tope del Establo y los rangos no pueden ser negativos.");
            if (initialStableHorses < 0 || initialSaddledHorses < 0 || initialSaddledHorses > initialStableHorses)
                throw new ArgumentException("Los caballos iniciales no son válidos (ensillados ≤ caballos).");
            if (string.IsNullOrEmpty(mountItemId)) throw new ArgumentException("Falta el objeto de montura del jinete.", nameof(mountItemId));
            if (string.IsNullOrEmpty(saddleItemId)) throw new ArgumentException("Falta la montura que se gasta al ensillar.", nameof(saddleItemId));

            BreedTurns = breedTurns;
            BreedFoodCost = breedFoodCost;
            StableCap = stableCap;
            GuardRange = guardRange;
            StableRange = stableRange;
            InitialStableHorses = initialStableHorses;
            InitialSaddledHorses = initialSaddledHorses;
            MountItemId = mountItemId;
            SaddleItemId = saddleItemId;
        }

        /// <summary>Turnos de un ciclo de cría (<c>horseBreedTurns</c>, 4).</summary>
        public int BreedTurns { get; }

        /// <summary>Comida que se paga al iniciar el ciclo (<c>horseBreedFoodCost</c>, 3).</summary>
        public Fixed4 BreedFoodCost { get; }

        /// <summary>Tope de caballos guardados en ese Establo (<c>stableHorseCap</c>, 6).</summary>
        public int StableCap { get; }

        /// <summary>Con una unidad propia a esta distancia el caballo suelto no se captura (<c>horseGuardRange</c>, 1).</summary>
        public int GuardRange { get; }

        /// <summary>Distancia al Establo propio para montar o ensillar (<c>equipRange</c>, 1; decisión 29-11, Q3).</summary>
        public int StableRange { get; }

        /// <summary>Caballos en el Establo de la base de abastecimiento al empezar (03 §7.4: 2).</summary>
        public int InitialStableHorses { get; }

        /// <summary>De ellos, cuántos ya ensillados (03 §7.4: 1).</summary>
        public int InitialSaddledHorses { get; }

        /// <summary>Objeto de montura que lleva el jinete en su composición (da +2 movimiento y +1 visión).</summary>
        public string MountItemId { get; }

        /// <summary>Objeto del Depósito que se gasta al ensillar.</summary>
        public string SaddleItemId { get; }
    }
}
