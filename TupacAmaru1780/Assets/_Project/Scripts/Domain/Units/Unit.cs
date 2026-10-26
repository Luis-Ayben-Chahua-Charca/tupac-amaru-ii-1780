using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Units
{
    /// <summary>
    /// Unidad mínima de la partida (US-04): quién es, de qué bando, dónde está, cómo está compuesta y si ya tiene
    /// órdenes este turno. El estado completo de 11_TDD §6.3 (actividad, suministro, ocultación, banderas del turno)
    /// llega con US-05 (movimiento restante) y US-08. La casilla la cambia solo <see cref="UnitRoster"/>, que mantiene el índice por casilla
    /// (I23); la composición solo cambia por <see cref="TryEquip"/> y <see cref="TryAssignProfession"/>, que la validan.
    /// </summary>
    public sealed class Unit
    {
        private readonly UnitCatalog _catalog;

        public UnitId Id { get; }

        /// <summary>Id de datos de la <c>UnitDefinition</c>: comunero, soldado de línea…</summary>
        public string DefinitionId { get; }

        public Faction Side { get; }

        public HexCoord Position { get; internal set; }

        public UnitLoadout Loadout { get; private set; }

        public int Hp { get; }

        /// <summary>Ya recibió una orden este turno. Lo activa el sistema de órdenes (US-05) y se limpia al empezar el turno.</summary>
        public bool HasOrders { get; set; }

        /// <summary>
        /// Movimiento que le queda este turno (11_TDD §6.3). Lo gasta <c>CommandExecutor</c> al mover; se restaura con
        /// <see cref="ResetTurnState"/>. Una unidad puede mover varias veces mientras le quede (decisión 25-10).
        /// </summary>
        public Fixed4 MovementLeft { get; internal set; }

        /// <summary>Si conserva todo su movimiento: es la condición de <c>minOneTileMove</c> (decisión 22-10).</summary>
        public bool HasFullMovement => MovementLeft == Stats.Movement;

        internal Unit(UnitId id, UnitRules rules, HexCoord position, UnitLoadout loadout, UnitCatalog catalog)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            Id = id;
            DefinitionId = rules.Id;
            Side = rules.Side;
            Position = position;
            Loadout = loadout;
            Hp = rules.Hp;
            MovementLeft = Stats.Movement;
        }

        /// <summary>
        /// Restaura el movimiento y limpia «tiene órdenes» para el turno que empieza. Lo llama el sistema de turnos (US-08);
        /// la interfaz no.
        /// </summary>
        public void ResetTurnState()
        {
            MovementLeft = Stats.Movement;
            HasOrders = false;
        }

        public UnitStats Stats => UnitStatsCalculator.Compute(_catalog.GetUnit(DefinitionId), Loadout, _catalog);

        /// <summary>Equipa el objeto si la ranura está libre; si no, no cambia nada y devuelve la razón.</summary>
        public ValidationResult TryEquip(string itemId)
        {
            ValidationResult result = LoadoutValidator.CanEquip(Loadout, itemId, _catalog);
            if (!result.IsValid) return result;

            bool isMount = _catalog.GetEquipment(itemId).Slot != EquipmentSlot.Equipment;
            Loadout = isMount ? Loadout.WithMount(itemId) : Loadout.WithEquipment(itemId);
            return result;
        }

        /// <summary>Asigna la profesión si no tiene otra y es de su bando; si no, no cambia nada y devuelve la razón.</summary>
        public ValidationResult TryAssignProfession(string professionId)
        {
            ValidationResult result =
                LoadoutValidator.CanAssignProfession(_catalog.GetUnit(DefinitionId), Loadout, professionId, _catalog);
            if (result.IsValid) Loadout = Loadout.WithProfession(professionId);
            return result;
        }
    }
}
