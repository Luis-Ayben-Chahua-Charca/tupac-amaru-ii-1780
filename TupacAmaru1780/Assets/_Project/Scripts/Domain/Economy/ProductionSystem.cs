using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Órdenes de fabricación (11_TDD §6.6, DA-42; TC-PROD-01…05, 07, 08 y 09; decisiones 26-11). Se fabrica en un edificio propio con
    /// Fabrication y la receta del objeto, con un comunero del bando en la casilla del edificio, que queda Ocupado hasta la entrega o la
    /// cancelación (un trabajador por casilla, I11). Al crear la orden se descuentan los recursos y se fija
    /// <c>TotalTurns = max(1, baseTurns − Artesano con su herramienta − aura logística + penalización del taller)</c> una sola vez (I12).
    /// En el paso 1c cada orden baja 1; en 0 entrega al Depósito del bando (I7). Cancelar no devuelve recursos (DA-18).
    /// </summary>
    public sealed class ProductionSystem : ITurnStepHandler
    {
        /// <summary>El objeto no existe o no se fabrica.</summary>
        public const string UnknownItem = "craft.unknownItem";

        /// <summary>En esa casilla no hay un taller donde se haga ese objeto (con Fabrication y su receta).</summary>
        public const string NotHere = "craft.notHere";

        /// <summary>No hay un comunero del bando en la casilla del taller.</summary>
        public const string NoWorker = "craft.noWorker";

        /// <summary>La casilla ya tiene a alguien trabajando (Ocupado: otra orden o trabajo en bucle).</summary>
        public const string TileOccupied = "craft.tileOccupied";

        /// <summary>El taller ya usa todas sus ranuras.</summary>
        public const string SlotBusy = "craft.slotBusy";

        /// <summary>La reserva no alcanza para el costo. El texto lleva el parámetro <c>recursos</c> (04 §12.18), que pone la interfaz.</summary>
        public const string NoResources = "craft.noResources";

        private readonly Dictionary<string, ItemRules> _items = new Dictionary<string, ItemRules>();
        private readonly Dictionary<string, BuildingRules> _buildings = new Dictionary<string, BuildingRules>();
        private readonly List<ProductionOrder> _orders = new List<ProductionOrder>();
        private readonly MapData _map;
        private readonly UnitRoster _roster;
        private readonly UnitCatalog _catalog;
        private readonly FactionStockpiles _stockpiles;
        private readonly int _logisticsReduction;
        private int _nextId = 1;

        /// <param name="logisticsCraftTurnReduction">03_Balance §5, Micaela: <c>logisticsCraftTurnReduction</c> (aura simulada en S3).</param>
        public ProductionSystem(
            IEnumerable<ItemRules> items, IEnumerable<BuildingRules> buildings, MapData map, UnitRoster roster, UnitCatalog catalog,
            FactionStockpiles stockpiles, int logisticsCraftTurnReduction)
        {
            foreach (ItemRules item in items ?? throw new ArgumentNullException(nameof(items))) _items[item.Id] = item;
            foreach (BuildingRules building in buildings ?? throw new ArgumentNullException(nameof(buildings)))
                _buildings[building.Id] = building;
            _map = map ?? throw new ArgumentNullException(nameof(map));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _stockpiles = stockpiles ?? throw new ArgumentNullException(nameof(stockpiles));
            if (logisticsCraftTurnReduction < 0)
                throw new ArgumentOutOfRangeException(nameof(logisticsCraftTurnReduction), "La reducción logística no puede ser negativa.");
            _logisticsReduction = logisticsCraftTurnReduction;
        }

        public TurnStep Step => TurnStep.Production;

        /// <summary>Órdenes en curso, en el orden en que se crearon.</summary>
        public IReadOnlyList<ProductionOrder> Orders => _orders;

        /// <summary>
        /// Si <paramref name="faction"/> puede fabricar <paramref name="itemId"/> en el taller de <paramref name="building"/>. En este orden:
        /// objeto, taller y receta, edificio propio, ranuras, trabajador en la casilla y recursos.
        /// </summary>
        public ValidationResult CanStart(Faction faction, HexCoord building, string itemId) =>
            Check(faction, building, itemId, out _, out _, out _);

        /// <summary>
        /// Turnos que tardaría la orden si se creara ahora («Listo en N turnos», TC-PROD-08): la misma función que fija
        /// <see cref="ProductionOrder.TotalTurns"/>. Falla con la razón si la orden no se puede crear.
        /// </summary>
        public ValidationResult Preview(Faction faction, HexCoord building, string itemId, bool logisticsAura, out int totalTurns)
        {
            ValidationResult result = Check(faction, building, itemId, out ItemRules item, out BuildingAbility workshop, out Unit worker);
            totalTurns = result.IsValid ? TotalTurnsFor(item, workshop, worker, logisticsAura) : 0;
            return result;
        }

        /// <summary>
        /// Crea la orden: descuenta los recursos de la reserva del bando, fija los turnos y deja Ocupado al trabajador. Si algo falla,
        /// nada cambia. <paramref name="logisticsAura"/>: el aura logística está a alcance (simulada en S3, decisión 26-11).
        /// </summary>
        public ValidationResult TryStart(
            Faction faction, HexCoord building, string itemId, bool logisticsAura, int turn, out ProductionOrder order)
        {
            order = null;
            ValidationResult result = Check(faction, building, itemId, out ItemRules item, out BuildingAbility workshop, out Unit worker);
            if (!result.IsValid) return result;
            if (!_stockpiles.Get(faction).Resources.TrySpend(item.Cost)) return ValidationResult.Fail(NoResources);

            order = new ProductionOrder(
                _nextId++, item.Id, item.ProducedAt, building, worker.Id, faction, turn, TotalTurnsFor(item, workshop, worker, logisticsAura));
            worker.IsBusy = true;
            _orders.Add(order);
            return ValidationResult.Ok;
        }

        /// <summary>Cancela la orden: libera al trabajador y no devuelve recursos (DA-18, TC-PROD-07).</summary>
        public bool Cancel(int orderId)
        {
            for (int i = 0; i < _orders.Count; i++)
            {
                if (_orders[i].Id != orderId) continue;
                Release(_orders[i]);
                _orders.RemoveAt(i);
                return true;
            }
            return false;
        }

        /// <summary>Paso 1c: cada orden baja 1; la que llega a 0 entrega al Depósito y libera al trabajador.</summary>
        public void Run(int turn, List<DomainEvent> output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            for (int i = 0; i < _orders.Count; i++)
            {
                ProductionOrder order = _orders[i];
                if (!order.Advance()) continue;

                _stockpiles.Get(order.Faction).Depot.Add(order.ItemId, 1);
                Release(order);
                _orders.RemoveAt(i);
                i--;
                output.Add(new ItemProduced(turn, $"Se fabricó {order.ItemId}", order.Faction, order.ItemId, order.Building, order.Worker));
            }
        }

        private ValidationResult Check(
            Faction faction, HexCoord building, string itemId, out ItemRules item, out BuildingAbility workshop, out Unit worker)
        {
            workshop = null;
            worker = null;
            if (!_items.TryGetValue(itemId ?? string.Empty, out item) || !item.IsCraftable) return ValidationResult.Fail(UnknownItem);

            if (!_map.Grid.TryGet(building, out Tile tile) || tile.Building == null
                || !_buildings.TryGetValue(tile.Building.DefinitionId, out BuildingRules rules)
                || !item.CanBeMadeAt(rules) || !rules.TryGet(BuildingAbilityKind.Fabrication, out workshop))
                return ValidationResult.Fail(NotHere);

            if (BuildingLocator.OwnerOf(_map, tile) != faction) return ValidationResult.Fail(BuildingLocator.NotOwned);
            if (ActiveOrdersAt(building) >= workshop.Slots) return ValidationResult.Fail(SlotBusy);

            if (!_roster.TryGetAt(building, out worker) || worker.Side != faction)
            {
                worker = null;
                return ValidationResult.Fail(NoWorker);
            }
            if (worker.IsBusy) return ValidationResult.Fail(TileOccupied);

            return _stockpiles.Get(faction).Resources.CanAfford(item.Cost) ? ValidationResult.Ok : ValidationResult.Fail(NoResources);
        }

        private int TotalTurnsFor(ItemRules item, BuildingAbility workshop, Unit worker, bool logisticsAura)
        {
            int craftsman = 0;
            string professionId = worker.Loadout.ProfessionId;
            if (professionId != null && _catalog.TryGetProfession(professionId, out ProfessionRules profession))
                craftsman = profession.CraftReductionWith(worker.Loadout.EquipmentId);
            int logistics = logisticsAura ? _logisticsReduction : 0;
            return Math.Max(1, item.BaseTurns - craftsman - logistics + workshop.TurnPenalty);
        }

        private int ActiveOrdersAt(HexCoord building)
        {
            int count = 0;
            for (int i = 0; i < _orders.Count; i++)
                if (_orders[i].Building == building) count++;
            return count;
        }

        private void Release(ProductionOrder order)
        {
            if (_roster.TryGet(order.Worker, out Unit worker)) worker.IsBusy = false;
        }
    }
}
