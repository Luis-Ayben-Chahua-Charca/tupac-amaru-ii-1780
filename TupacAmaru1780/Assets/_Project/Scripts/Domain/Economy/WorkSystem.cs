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
    /// Trabajo en bucle (11_TDD §6.7, DA-46 y DA-47; 03_Balance §7.5; TC-WORK-01…13, TC-ACT-05; decisiones del humano, 26-11). La unidad
    /// trabaja la casilla donde está y queda Ocupada; cada ciclo entrega sin nueva orden.
    /// <list type="bullet">
    /// <item>Fuente: con edificio, su habilidad Production o Extraction (y nada más); sin edificio, el recurso que se trabaja suelto
    /// (nunca un cultivo: la cosecha solo en una Chacra, 02 §4.1) y si no, la cobertura (tala).</item>
    /// <item>Herramienta: Cosecha, Rebaño, Tala y Desmantelar piden una que conceda ese trabajo; Caza, Recolección y el Obraje, no.</item>
    /// <item>Dueño: un edificio con dueño solo lo trabaja su bando; sin dueño, el recurso suelto y el bosque, cualquiera.</item>
    /// <item>Snapshot al empezar cada ciclo: primero la profesión (×1,5 con su herramienta, redondeo hacia abajo a la unidad), después
    /// Micaela de la recolección (+1 Comida, chacras y corrales); Micaela logística −1 turno al Obraje y la Casa del corregidor.</item>
    /// <item>Stock (frutales, madera del bosque, lotes de la Casa del corregidor): la entrega se limita a lo que queda; en 0 el trabajo
    /// termina, la unidad queda libre y la fuente sigue en la casilla, agotada.</item>
    /// </list>
    /// </summary>
    public sealed class WorkSystem : ITurnStepHandler
    {
        /// <summary>Le falta la herramienta que concede ese trabajo. El texto lleva <c>herramienta</c> (04 §12.19), que pone la interfaz.</summary>
        public const string NoTool = "work.noTool";

        /// <summary>En la casilla no hay nada que se pueda trabajar.</summary>
        public const string NotWorkable = "work.notWorkable";

        /// <summary>La casilla ya tiene a alguien trabajando (I11).</summary>
        public const string TileOccupied = "work.tileOccupied";

        /// <summary>La fuente se agotó (stock 0, bosque sin madera o lotes terminados).</summary>
        public const string Depleted = "work.depleted";

        private readonly Dictionary<string, BuildingRules> _buildings = new Dictionary<string, BuildingRules>();
        private readonly Dictionary<string, ResourceRules> _resources = new Dictionary<string, ResourceRules>();
        private readonly Dictionary<CoverType, CoverRules> _covers = new Dictionary<CoverType, CoverRules>();
        private readonly List<HexCoord> _active = new List<HexCoord>();
        private readonly MapData _map;
        private readonly UnitRoster _roster;
        private readonly UnitCatalog _catalog;
        private readonly FactionStockpiles _stockpiles;
        private readonly IWorkAuras _auras;
        private readonly WorkSettings _settings;

        public WorkSystem(
            MapData map, UnitRoster roster, UnitCatalog catalog, IEnumerable<BuildingRules> buildings, IEnumerable<ResourceRules> resources,
            IEnumerable<CoverRules> covers, FactionStockpiles stockpiles, IWorkAuras auras, WorkSettings settings)
        {
            _map = map ?? throw new ArgumentNullException(nameof(map));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            foreach (BuildingRules building in buildings ?? throw new ArgumentNullException(nameof(buildings)))
                _buildings[building.Id] = building;
            foreach (ResourceRules resource in resources ?? throw new ArgumentNullException(nameof(resources)))
                _resources[resource.Id] = resource;
            foreach (CoverRules cover in covers ?? throw new ArgumentNullException(nameof(covers)))
                _covers[cover.Cover] = cover;
            _stockpiles = stockpiles ?? throw new ArgumentNullException(nameof(stockpiles));
            _auras = auras ?? throw new ArgumentNullException(nameof(auras));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public TurnStep Step => TurnStep.Work;

        /// <summary>Casillas con trabajo en curso, en el orden en que empezaron.</summary>
        public IReadOnlyList<HexCoord> ActiveTiles => _active;

        /// <summary>Si la unidad está trabajando en bucle (no fabricando): entonces su única orden es Dejar el trabajo.</summary>
        public bool IsWorking(Unit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            return _map.Grid.TryGet(unit.Position, out Tile tile) && tile.Work != null && tile.Work.Worker == unit.Id;
        }

        /// <summary>
        /// Clase de trabajo de la casilla (para el parámetro <c>herramienta</c> de <see cref="NoTool"/>, #33); <c>null</c> si no se trabaja
        /// o no pide clase (Obraje).
        /// </summary>
        public WorkKind? KindAt(HexCoord at) =>
            _map.Grid.TryGet(at, out Tile tile) && TryResolve(tile, out Source source) ? source.Kind : null;

        /// <summary>
        /// Si la unidad puede empezar a trabajar la casilla donde está. En este orden: Ocupada, casilla con trabajador, algo que trabajar,
        /// dueño del edificio, fuente agotada y herramienta.
        /// </summary>
        public ValidationResult CanStart(Unit unit) => Check(unit, out _, out _);

        /// <summary>Empieza el trabajo: fija el primer ciclo y deja Ocupada a la unidad. Si algo falla, nada cambia.</summary>
        public ValidationResult TryStart(Unit unit)
        {
            ValidationResult result = Check(unit, out Tile tile, out Source source);
            if (!result.IsValid) return result;
            tile.Work = new TileWork(unit.Id, unit.Side, CycleFor(unit, tile, source), SnapshotFor(unit, tile, source));
            unit.IsBusy = true;
            _active.Add(tile.Coord);
            return ValidationResult.Ok;
        }

        /// <summary>Deja el trabajo: el progreso se pierde y la unidad queda libre (TC-WORK-05). Falso si no estaba trabajando.</summary>
        public bool Stop(Unit unit)
        {
            if (!IsWorking(unit)) return false;
            _map.Grid.TryGet(unit.Position, out Tile tile);
            End(tile, unit);
            return true;
        }

        /// <summary>Paso 1d: cada trabajo suma un turno; el que completa su ciclo entrega y empieza otro, o termina si la fuente se agotó.</summary>
        public void Run(int turn, List<DomainEvent> output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            for (int i = 0; i < _active.Count; i++)
            {
                HexCoord at = _active[i];
                _map.Grid.TryGet(at, out Tile tile);
                TileWork work = tile.Work;
                if (work == null || !_roster.TryGet(work.Worker, out Unit unit) || unit.Position != at || !TryResolve(tile, out Source source))
                {
                    // Defensa: el trabajador ya no está o la casilla dejó de trabajarse; el progreso se pierde.
                    tile.Work = null;
                    if (work != null && _roster.TryGet(work.Worker, out Unit gone)) gone.IsBusy = false;
                    _active.RemoveAt(i--);
                    continue;
                }

                if (!work.Advance()) continue;

                ResourceCost delivered = TakeFromStock(tile, source, work.YieldSnapshot);
                Deliver(unit, delivered, source.Yield.ToCarry);
                bool finished = IsDepleted(tile, source);
                output.Add(new WorkCycleCompleted(
                    turn, "Trabajo en bucle", work.Faction, at, unit.Id, delivered, source.Yield.ToCarry, finished));

                if (finished)
                {
                    tile.Work = null;
                    unit.IsBusy = false;
                    _active.RemoveAt(i--);
                    continue;
                }
                work.StartCycle(CycleFor(unit, tile, source), SnapshotFor(unit, tile, source));
            }
        }

        private ValidationResult Check(Unit unit, out Tile tile, out Source source)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            source = default;
            if (!_map.Grid.TryGet(unit.Position, out tile)) return ValidationResult.Fail(NotWorkable);
            if (unit.IsBusy) return ValidationResult.Fail(Unit.BusyReason);
            if (tile.Work != null) return ValidationResult.Fail(TileOccupied);
            if (!TryResolve(tile, out source)) return ValidationResult.Fail(NotWorkable);
            if (source.FromBuilding)
            {
                Faction? owner = BuildingLocator.OwnerOf(_map, tile);
                if (owner.HasValue && owner.Value != unit.Side) return ValidationResult.Fail(BuildingLocator.NotOwned);
            }
            if (IsDepleted(tile, source)) return ValidationResult.Fail(Depleted);
            if (NeedsTool(source.Kind) && !HasTool(unit, source.Kind.Value)) return ValidationResult.Fail(NoTool);
            return ValidationResult.Ok;
        }

        private bool TryResolve(Tile tile, out Source source)
        {
            source = default;
            if (tile.Building != null)
            {
                if (!_buildings.TryGetValue(tile.Building.DefinitionId, out BuildingRules rules)) return false;
                if (rules.TryGet(BuildingAbilityKind.Production, out BuildingAbility production) && production.Work != null)
                {
                    WorkKind? kind = rules.RequiredWorkKind;
                    bool fieldOrPen = kind == WorkKind.Harvest || kind == WorkKind.Herd;
                    source = new Source(production.Work, kind, true, null, fieldOrPen, !kind.HasValue);
                    return true;
                }
                if (rules.TryGet(BuildingAbilityKind.Extraction, out BuildingAbility extraction) && extraction.Work != null)
                {
                    source = new Source(extraction.Work, WorkKind.Dismantle, true, extraction, false, true);
                    return true;
                }
                return false; // Con edificio mandan sus valores: si no se trabaja, la casilla no se trabaja.
            }

            ResourceNode node = tile.Resource;
            if (node != null && node.WorkKind != WorkKind.Harvest
                && _resources.TryGetValue(node.Id, out ResourceRules resource) && resource.Work != null)
            {
                source = new Source(resource.Work, node.WorkKind, false, null, false, false);
                return true;
            }

            if (_covers.TryGetValue(tile.Cover, out CoverRules cover) && cover.Work != null)
            {
                source = new Source(cover.Work, WorkKind.Chop, false, null, false, false);
                return true;
            }
            return false;
        }

        private static bool NeedsTool(WorkKind? kind) =>
            kind.HasValue && kind.Value != WorkKind.Hunt && kind.Value != WorkKind.Gather;

        private bool HasTool(Unit unit, WorkKind kind) =>
            _catalog.TryGetEquipment(unit.Loadout.EquipmentId, out EquipmentRules tool) && tool.GrantsWork == kind;

        private static bool IsDepleted(Tile tile, Source source)
        {
            if (source.Extraction != null) return tile.Building.LotsTaken >= source.Extraction.MaxLots;
            if (source.FromBuilding) return false;
            if (source.Kind == WorkKind.Chop) return tile.WoodStock == Fixed4.Zero;
            return tile.Resource.IsDepleted;
        }

        private int CycleFor(Unit unit, Tile tile, Source source)
        {
            int turns = source.Yield.CycleTurns;
            if (source.LogisticsAura && _auras.HasLogisticsAura(unit.Side, tile.Coord))
                turns -= _settings.LogisticsTurnReduction;
            return Math.Max(1, turns);
        }

        private ResourceCost SnapshotFor(Unit unit, Tile tile, Source source)
        {
            ResourceCost yield = source.Yield.Yield;
            if (NeedsTool(source.Kind)) yield = WithProfession(unit, yield);
            if (source.HarvestAura && _auras.HasHarvestAura(unit.Side, tile.Coord))
                yield = yield.With(ResourceType.Food, yield.Get(ResourceType.Food) + _settings.HarvestAuraFood);
            return yield;
        }

        // Profesión con su herramienta: ×YieldPercent a todo lo que rinde, redondeo hacia abajo a la unidad (decisión 26-11).
        private ResourceCost WithProfession(Unit unit, ResourceCost yield)
        {
            string professionId = unit.Loadout.ProfessionId;
            if (professionId == null || !_catalog.TryGetProfession(professionId, out ProfessionRules profession)) return yield;
            int percent = profession.YieldPercentWith(unit.Loadout.EquipmentId);
            if (percent == 100) return yield;

            ResourceCost result = ResourceCost.None;
            for (int i = 0; i < ResourceTypes.Count; i++)
            {
                ResourceType type = ResourceTypes.At(i);
                Fixed4 scaled = yield.Get(type).ScalePercent(percent);
                result = result.With(type, Fixed4.FromUnits(scaled.Quarters / Fixed4.One.Quarters));
            }
            return result;
        }

        // Limita la entrega a lo que queda y lo descuenta: lotes, madera del bosque o stock del recurso.
        private static ResourceCost TakeFromStock(Tile tile, Source source, ResourceCost snapshot)
        {
            if (source.Extraction != null)
            {
                tile.Building.LotsTaken++;
                return snapshot;
            }
            if (source.FromBuilding) return snapshot;
            if (source.Kind == WorkKind.Chop)
            {
                Fixed4 wood = tile.WoodStock;
                ResourceCost taken = Limit(snapshot, ref wood);
                tile.WoodStock = wood;
                return taken;
            }
            ResourceNode node = tile.Resource;
            if (node.IsUnlimited) return snapshot;
            Fixed4 stock = node.RemainingStock.Value;
            ResourceCost limited = Limit(snapshot, ref stock);
            node.RemainingStock = stock;
            return limited;
        }

        private static ResourceCost Limit(ResourceCost amount, ref Fixed4 stock)
        {
            ResourceCost result = ResourceCost.None;
            for (int i = 0; i < ResourceTypes.Count; i++)
            {
                ResourceType type = ResourceTypes.At(i);
                Fixed4 take = Fixed4.Min(amount.Get(type), stock);
                stock -= take;
                result = result.With(type, take);
            }
            return result;
        }

        // A la reserva del bando; la caza y la recolección, a la carga de la unidad (la Comida, con tope; lo demás, a la reserva).
        private void Deliver(Unit unit, ResourceCost amount, bool toCarry)
        {
            ResourcePool reserve = _stockpiles.Get(unit.Side).Resources;
            if (!toCarry)
            {
                reserve.AddAll(amount);
                return;
            }
            unit.Rations = Fixed4.Min(_settings.RationCapacity, unit.Rations + amount.Get(ResourceType.Food));
            reserve.AddAll(amount.With(ResourceType.Food, Fixed4.Zero));
        }

        private void End(Tile tile, Unit unit)
        {
            tile.Work = null;
            unit.IsBusy = false;
            _active.Remove(tile.Coord);
        }

        private readonly struct Source
        {
            public Source(WorkYield yield, WorkKind? kind, bool fromBuilding, BuildingAbility extraction, bool harvestAura, bool logisticsAura)
            {
                Yield = yield;
                Kind = kind;
                FromBuilding = fromBuilding;
                Extraction = extraction;
                HarvestAura = harvestAura;
                LogisticsAura = logisticsAura;
            }

            public WorkYield Yield { get; }

            /// <summary>Clase de trabajo; <c>null</c> en un edificio que no pide ninguna (Obraje).</summary>
            public WorkKind? Kind { get; }

            public bool FromBuilding { get; }

            /// <summary>La habilidad de Desmantelar, con sus <c>maxLots</c>; <c>null</c> si no se desmantela.</summary>
            public BuildingAbility Extraction { get; }

            /// <summary>Recibe a Micaela de la recolección: chacras y corrales (edificio que pide Cosecha o Rebaño).</summary>
            public bool HarvestAura { get; }

            /// <summary>Recibe a Micaela logística: Obraje (edificio sin clase de trabajo) y Casa del corregidor.</summary>
            public bool LogisticsAura { get; }
        }
    }
}
