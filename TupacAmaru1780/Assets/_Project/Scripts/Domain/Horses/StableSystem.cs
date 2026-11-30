using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.Horses
{
    /// <summary>
    /// Paso 1g · Cría del Establo (03 §7.6; 11 §6.9; TC-HORSE-07, 11). Cada Establo con dueño cría por su cuenta: al iniciar el ciclo paga
    /// <c>horseBreedFoodCost</c> de la reserva de su bando; a los <c>horseBreedTurns</c> turnos nace un caballo sin ensillar, guardado, y
    /// empieza el ciclo siguiente. El ciclo no empieza ni se paga si falta Comida (aviso <c>horse.breedNoFood</c>, una vez hasta que vuelva a
    /// empezar) o si ese Establo ya guarda <c>stableHorseCap</c> caballos (decisión del humano, 29-11: los caballos fuera no cuentan; aviso
    /// <c>horse.stableFull</c>, también una vez hasta que vuelva a empezar [D]).
    /// </summary>
    public sealed class StableSystem : ITurnStepHandler
    {
        public const string Bred = "horse.bred";
        public const string NoFood = "horse.breedNoFood";
        public const string StableFull = "horse.stableFull";
        private const string Cause = "Cría del Establo";

        private readonly HorseRegistry _horses;
        private readonly StableLocator _stables;
        private readonly FactionStockpiles _stockpiles;
        private readonly HorseSettings _settings;
        private readonly Dictionary<HexCoord, int> _progress = new Dictionary<HexCoord, int>();
        private readonly Dictionary<HexCoord, string> _warned = new Dictionary<HexCoord, string>();

        public StableSystem(HorseRegistry horses, StableLocator stables, FactionStockpiles stockpiles, HorseSettings settings)
        {
            _horses = horses ?? throw new ArgumentNullException(nameof(horses));
            _stables = stables ?? throw new ArgumentNullException(nameof(stables));
            _stockpiles = stockpiles ?? throw new ArgumentNullException(nameof(stockpiles));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public TurnStep Step => TurnStep.Logistics;

        /// <summary>Turnos que lleva el ciclo en curso del Establo; <c>null</c> si no hay ciclo.</summary>
        public int? ProgressOf(HexCoord stable) => _progress.TryGetValue(stable, out int turns) ? turns : (int?)null;

        public void Run(int turn, List<DomainEvent> output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            foreach (HexCoord stable in _stables.All)
            {
                Faction? owner = _stables.OwnerOf(stable);
                if (!owner.HasValue)
                {
                    _progress.Remove(stable);
                    continue;
                }

                if (_progress.TryGetValue(stable, out int turns))
                {
                    turns++;
                    if (turns < _settings.BreedTurns)
                    {
                        _progress[stable] = turns;
                        continue;
                    }
                    _progress.Remove(stable);
                    _horses.AddInStable(owner.Value, stable, false);
                    output.Add(new HorsesChanged(turn, Step, Cause, owner.Value, Bred));
                }
                TryStart(turn, stable, owner.Value, output);
            }
        }

        private void TryStart(int turn, HexCoord stable, Faction owner, List<DomainEvent> output)
        {
            if (_horses.CountInStable(stable) >= _settings.StableCap)
            {
                Warn(turn, stable, owner, StableFull, output);
                return;
            }
            ResourceCost cost = ResourceCost.None.With(ResourceType.Food, _settings.BreedFoodCost);
            if (!_stockpiles.Get(owner).Resources.TrySpend(cost))
            {
                Warn(turn, stable, owner, NoFood, output);
                return;
            }
            _warned.Remove(stable);
            _progress[stable] = 0;
            output.Add(new ResourcesChanged(turn, Cause, owner));
        }

        // Un aviso por Establo y por motivo hasta que el ciclo vuelva a empezar (no uno por turno).
        private void Warn(int turn, HexCoord stable, Faction owner, string key, List<DomainEvent> output)
        {
            if (_warned.TryGetValue(stable, out string last) && last == key) return;
            _warned[stable] = key;
            output.Add(new HorsesChanged(turn, Step, Cause, owner, key));
        }
    }
}
