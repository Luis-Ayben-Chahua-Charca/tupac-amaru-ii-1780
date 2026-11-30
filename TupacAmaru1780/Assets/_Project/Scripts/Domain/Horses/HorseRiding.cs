using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Horses
{
    /// <summary>
    /// Montar, desmontar y ensillar (01 §10.4; 03 §4.3 y §7.6; 11 §6.9; decisiones del humano, 29-11; TC-HORSE-01…04, 10):
    /// <list type="bullet">
    /// <item>Montar: un caballo propio ensillado suelto en su casilla o al lado, o guardado en un Establo propio a ≤ <c>equipRange</c>.
    /// Exige movimiento &gt; 0, gasta el que le queda y deja <c>mountMoveBonus</c> (2) para el resto del turno; el turno siguiente mueve como jinete (el objeto de montura da +2 movimiento y
    /// +1 visión). En el turno en que montó no puede desmontar (Q16).</item>
    /// <item>Desmontar: no cuesta movimiento. En la zona de un pueblo con Establo propio el caballo se guarda; en otra casilla queda suelto.
    /// El movimiento que le queda se limita al de la unidad a pie.</item>
    /// <item>Ensillar: en un Establo propio, gasta una montura del Depósito; el caballo queda ensillado para siempre.</item>
    /// </list>
    /// Montar o desmontar no reinicia el límite de un ataque por turno (I24): no toca el estado de combate de la unidad.
    /// </summary>
    public sealed class HorseRiding
    {
        /// <summary>No hay un caballo ensillado propio al lado ni en un Establo a su alcance.</summary>
        public const string NoneNear = "horse.noneNear";

        /// <summary>Ya va montada.</summary>
        public const string AlreadyMounted = "horse.alreadyMounted";

        /// <summary>Hay caballo cerca, pero sin ensillar.</summary>
        public const string NotSaddled = "horse.notSaddled";

        /// <summary>No hay monturas en el Depósito para ensillar.</summary>
        public const string NoSaddle = "horse.noSaddle";

        /// <summary>Lleva un animal de carga en el hueco de montura (#35).</summary>
        public const string PackAnimal = "horse.packAnimal";

        /// <summary>No va montada: no hay nada que desmontar.</summary>
        public const string NotMounted = "horse.notMounted";

        /// <summary>Montó este turno: desmonta en el siguiente (Q16).</summary>
        public const string JustMounted = "horse.justMounted";

        /// <summary>Montar exige movimiento &gt; 0 (Q16): después de desmontar se vuelve a montar solo si queda movimiento.</summary>
        public const string NoMovement = "horse.noMovement";

        /// <summary>Todos los caballos del Establo ya están ensillados.</summary>
        public const string AllSaddled = "horse.allSaddled";

        private readonly HorseRegistry _horses;
        private readonly StableLocator _stables;
        private readonly HorseSettings _settings;

        public HorseRiding(HorseRegistry horses, StableLocator stables, HorseSettings settings)
        {
            _horses = horses ?? throw new ArgumentNullException(nameof(horses));
            _stables = stables ?? throw new ArgumentNullException(nameof(stables));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public HorseSettings Settings => _settings;

        public bool IsMounted(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return _horses.TryGetMountedBy(unit.Id, out _);
        }

        /// <summary>En este orden: Ocupada, ya montada (o con animal de carga), caballo ensillado a su alcance.</summary>
        public ValidationResult CanMount(Unit unit) => Check(unit, out _);

        /// <summary>Monta el caballo más cercano (suelto en su casilla, suelto al lado por id, o del Establo). Si algo falla, nada cambia.</summary>
        public ValidationResult TryMount(Unit unit)
        {
            ValidationResult result = Check(unit, out Horse horse);
            if (!result.IsValid) return result;
            Mount(unit, horse);
            return ValidationResult.Ok;
        }

        /// <summary>
        /// Clic derecho (01 §18.7, TC-CMD-06): si la unidad puede montar un caballo propio suelto y ensillado de <paramref name="tile"/>, su
        /// casilla o una vecina. Sin caballo suelto propio allí: <c>horse.noneNear</c>; solo sin ensillar: <c>horse.notSaddled</c>.
        /// </summary>
        public ValidationResult CanMountAt(Unit unit, HexCoord tile) => CheckAt(unit, tile, out _);

        /// <summary>Monta el caballo suelto ensillado de <paramref name="tile"/> (el de menor id si hay varios). Si algo falla, nada cambia.</summary>
        public ValidationResult TryMountAt(Unit unit, HexCoord tile)
        {
            ValidationResult result = CheckAt(unit, tile, out Horse horse);
            if (!result.IsValid) return result;
            Mount(unit, horse);
            return ValidationResult.Ok;
        }

        // Montar consume el movimiento restante y deja el bonus de la montura (mountMoveBonus, 2) para el resto del turno, para alcanzar un
        // caballo y huir (decisión del humano, 29-11). El bonus sale de los datos: movimiento de jinete − movimiento a pie.
        private void Mount(Unit unit, Horse horse)
        {
            Fixed4 onFoot = unit.Stats.Movement;
            _horses.MoveTo(horse, HorseLocation.Mounted, null, unit.Id);
            unit.SetMount(_settings.MountItemId);
            Fixed4 bonus = unit.Stats.Movement - onFoot;
            unit.MovementLeft = bonus.IsNegative ? Fixed4.Zero : bonus;
            unit.MountedThisTurn = true;     // y no se desmonta en ese turno (Q16)
        }

        private ValidationResult CheckAt(Unit unit, HexCoord tile, out Horse horse)
        {
            horse = null;
            ValidationResult basic = CheckRider(unit);
            if (!basic.IsValid) return basic;
            if (unit.Position.DistanceTo(tile) > 1) return ValidationResult.Fail(NoneNear);

            bool unsaddled = false;
            foreach (Horse candidate in _horses.LooseAt(tile))
            {
                if (candidate.Side != unit.Side) continue;
                if (!candidate.Saddled)
                {
                    unsaddled = true;
                    continue;
                }
                horse = candidate;
                return ValidationResult.Ok;
            }
            return ValidationResult.Fail(unsaddled ? NotSaddled : NoneNear);
        }

        // Ocupada, ya montada o con animal de carga: no puede montar nada.
        private ValidationResult CheckRider(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (unit.IsBusy) return ValidationResult.Fail(Unit.BusyReason);
            if (IsMounted(unit)) return ValidationResult.Fail(AlreadyMounted);
            if (unit.Loadout.MountId != null) return ValidationResult.Fail(PackAnimal);
            return unit.MovementLeft > Fixed4.Zero ? ValidationResult.Ok : ValidationResult.Fail(NoMovement);
        }

        public ValidationResult CanDismount(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (unit.IsBusy) return ValidationResult.Fail(Unit.BusyReason);
            if (!IsMounted(unit)) return ValidationResult.Fail(NotMounted);
            return unit.MountedThisTurn ? ValidationResult.Fail(JustMounted) : ValidationResult.Ok;
        }

        /// <summary>Desmonta: el caballo se guarda (zona con Establo propio) o queda suelto en la casilla. Devuelve dónde quedó.</summary>
        public ValidationResult TryDismount(Unit unit, out Horse horse)
        {
            horse = null;
            ValidationResult result = CanDismount(unit);
            if (!result.IsValid) return result;

            _horses.TryGetMountedBy(unit.Id, out horse);
            Release(horse, unit.Side, unit.Position);
            unit.SetMount(null);
            unit.MovementLeft = Fixed4.Min(unit.MovementLeft, unit.Stats.Movement); // a pie no conserva movimiento de jinete
            return ValidationResult.Ok;
        }

        /// <summary>La unidad se retiró montada (abandono o 0 PV): el caballo queda suelto en su casilla (03 §9).</summary>
        public void OnRiderRetired(UnitId rider, HexCoord at)
        {
            if (_horses.TryGetMountedBy(rider, out Horse horse)) _horses.MoveTo(horse, HorseLocation.Loose, at, null);
        }

        /// <summary>Si se puede ensillar un caballo guardado en el Establo de <paramref name="stable"/> con una montura del Depósito.</summary>
        public ValidationResult CanSaddle(Faction faction, HexCoord stable, Depot depot) => CheckSaddle(faction, stable, depot, out _);

        /// <summary>Ensilla el primer caballo sin ensillar del Establo y gasta 1 montura del Depósito (TC-HORSE-01).</summary>
        public ValidationResult TrySaddle(Faction faction, HexCoord stable, Depot depot, out Horse saddled)
        {
            ValidationResult result = CheckSaddle(faction, stable, depot, out saddled);
            if (!result.IsValid) return result;
            depot.TryRemove(_settings.SaddleItemId, 1);
            saddled.Saddled = true;
            return ValidationResult.Ok;
        }

        private ValidationResult CheckSaddle(Faction faction, HexCoord stable, Depot depot, out Horse horse)
        {
            if (depot == null) throw new ArgumentNullException(nameof(depot));
            horse = null;
            if (_stables.OwnerOf(stable) != faction) return ValidationResult.Fail(NoneNear);
            foreach (Horse candidate in _horses.Horses)
            {
                if (candidate.Location != HorseLocation.InStable || candidate.Tile != stable || candidate.Saddled) continue;
                horse = candidate;
                break;
            }
            if (horse == null) return ValidationResult.Fail(AllSaddled);
            return depot.Count(_settings.SaddleItemId) > 0 ? ValidationResult.Ok : ValidationResult.Fail(NoSaddle);
        }

        private void Release(Horse horse, Faction side, HexCoord at)
        {
            if (_stables.TryFindInZone(side, at, out HexCoord stable)) _horses.MoveTo(horse, HorseLocation.InStable, stable, null);
            else _horses.MoveTo(horse, HorseLocation.Loose, at, null);
        }

        private ValidationResult Check(Unit unit, out Horse horse)
        {
            horse = null;
            ValidationResult basic = CheckRider(unit);
            if (!basic.IsValid) return basic;

            bool unsaddledNear = false;
            Horse adjacent = null;
            foreach (Horse candidate in _horses.Horses)
            {
                if (candidate.Side != unit.Side || candidate.Location != HorseLocation.Loose) continue;
                int distance = unit.Position.DistanceTo(candidate.Tile.Value);
                if (distance > 1) continue;
                if (!candidate.Saddled)
                {
                    unsaddledNear = true;
                    continue;
                }
                if (distance == 0)
                {
                    horse = candidate;
                    return ValidationResult.Ok;
                }
                if (adjacent == null) adjacent = candidate;
            }
            if (adjacent != null)
            {
                horse = adjacent;
                return ValidationResult.Ok;
            }

            if (_stables.TryFindOwned(unit.Side, unit.Position, _settings.StableRange, out HexCoord stable))
            {
                foreach (Horse candidate in _horses.Horses)
                {
                    if (candidate.Location != HorseLocation.InStable || candidate.Tile != stable) continue;
                    if (!candidate.Saddled)
                    {
                        unsaddledNear = true;
                        continue;
                    }
                    horse = candidate;
                    return ValidationResult.Ok;
                }
            }
            return ValidationResult.Fail(unsaddledNear ? NotSaddled : NoneNear);
        }
    }
}
