using System;
using System.Collections.Generic;
using TupacAmaru.Core.Commands;
using TupacAmaru.Core.Events;
using TupacAmaru.Core.Hud;
using TupacAmaru.Core.Messages;
using TupacAmaru.Core.Selection;
using TupacAmaru.Core.Turns;
using TupacAmaru.Core.Vision;
using TupacAmaru.Data.Buildings;
using TupacAmaru.Data.Config;
using TupacAmaru.Data.Economy;
using TupacAmaru.Data.Items;
using TupacAmaru.Data.Map;
using TupacAmaru.Data.Narrative;
using TupacAmaru.Data.Units;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Commands;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Horses;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Controllers;
using TupacAmaru.Presentation.Views;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TupacAmaru.Presentation.Sandbox
{
    /// <summary>
    /// Solo Sandbox_Grid: arma un <see cref="UnitRoster"/> con unidades de prueba a partir de las definiciones asignadas y
    /// se lo da al <see cref="SelectionController"/> (TC-UNIT-04). Con las referencias de movimiento asignadas (US-05) arma
    /// también el planificador, el <see cref="CommandRunner"/> y las vistas (unidades, anillo, ruta) y conecta el
    /// <see cref="MoveController"/> y el picking de unidades, para probar TC-MOV-09, TC-MOV-13, TC-MOV-16 y TC-MOV-17 a mano.
    /// Si falta alguna referencia de movimiento, avisa y sigue como antes. Rotula cada unidad con una etiqueta de la ventana
    /// Game y ofrece botones para marcar «tiene órdenes» y para simular una orden pendiente. No forma parte del juego; se
    /// retira con el mapa de D-04.
    /// </summary>
    public sealed class SelectionSandbox : MonoBehaviour
    {
        [Serializable]
        private struct TestUnit
        {
            public UnitDefinition Definition;
            public int Col;
            public int Row;
            [Tooltip("Empieza con órdenes este turno: Tab la salta.")]
            public bool HasOrders;
        }

        [SerializeField] private MapView _mapView;
        [SerializeField] private SelectionController _controller;

        [Tooltip("Bando del jugador: Tab recorre solo sus unidades.")]
        [SerializeField] private Faction _playerSide;

        [Header("Definiciones (arrastra los .asset de Data)")]
        [SerializeField] private UnitDefinition[] _units = new UnitDefinition[0];
        [SerializeField] private EquipmentDefinition[] _equipment = new EquipmentDefinition[0];
        [SerializeField] private ProfessionDefinition[] _professions = new ProfessionDefinition[0];

        [Header("Unidades de prueba (columna y fila del mapa; los números salen con la tecla Y)")]
        [SerializeField] private TestUnit[] _testUnits = new TestUnit[0];

        [Tooltip("Cámara con la que se ubican las etiquetas; vacía = la de la etiqueta MainCamera.")]
        [SerializeField] private Camera _camera;

        [Header("Movimiento (US-05); opcionales: sin ellas solo hay selección")]
        [SerializeField] private GameBalanceConfig _balance;
        [Tooltip("Los 5 terrenos: dan el costo de movimiento y la laguna intransitable.")]
        [SerializeField] private TerrainDefinition[] _terrains = new TerrainDefinition[0];
        [SerializeField] private UnitVisualSettings _visualSettings;
        [SerializeField] private UnitViews _unitViews;
        [SerializeField] private SelectionRingView _selectionRing;
        [SerializeField] private PathPreviewView _pathPreview;
        [SerializeField] private MoveController _moveController;
        [SerializeField] private HexPointerInput _pointerInput;
        [Tooltip("Centra la cámara en la unidad que elige Tab (TC-CAM-07); opcional.")]
        [SerializeField] private CameraFocusController _cameraFocus;

        [Header("Panel de órdenes y clic derecho (US-30); opcionales: sin ellos no hay panel, clic derecho ni tecla 1")]
        [SerializeField] private CommandPanelController _commandPanel;
        [SerializeField] private CommandPanelView _commandPanelView;
        [SerializeField] private ContextClickController _contextClick;

        [Header("Niebla (US-06); opcionales: sin ellas todo se ve")]
        [SerializeField] private FogVisualSettings _fogSettings;
        [SerializeField] private FogView _fogView;

        [Header("Turno (US-08); opcionales: sin ellos no hay «Terminar turno»")]
        [Tooltip("Los hitos del calendario (03_Balance §3): se arrastran los CalendarEventDefinition.")]
        [SerializeField] private CalendarEventDefinition[] _calendarEvents = new CalendarEventDefinition[0];
        [SerializeField] private EndTurnController _endTurnController;
        [SerializeField] private EndTurnView _endTurnView;

        [Header("HUD (US-11); opcionales: sin ellos no hay HUD")]
        [SerializeField] private HudController _hudController;
        [SerializeField] private HudView _hudView;
        [Tooltip("Los 5 recursos de la reserva, en el orden de la barra: comida, madera, metal, polvora, textiles (#10). Sin ellos Z1 muestra «—».")]
        [SerializeField] private ResourceDefinition[] _resourceDefinitions = new ResourceDefinition[0];

        [Header("Textos (#138); opcional: sin catálogo las razones de rechazo se ven como ⟦clave⟧")]
        [SerializeField] private TextCatalog _textCatalog;

        [Header("Equipar en el Depósito (#31, #32)")]
        [Tooltip("Los BuildingDefinition del mapa (al menos el Depósito). Sin ellos, la casilla 7 no aparece y F9 no ofrece equipar.")]
        [SerializeField] private BuildingDefinition[] _buildings = new BuildingDefinition[0];

        [Tooltip("Los ItemDefinition con receta (03 §7.7). Sin ellos, F9 no ofrece fabricar.")]
        [SerializeField] private ItemDefinition[] _items = new ItemDefinition[0];

        [Header("Trabajo en bucle (#9)")]
        [Tooltip("Los ResourceNodeDefinition del mapa (los 9). Sin ellos no hay casilla 11 (Trabajar).")]
        [SerializeField] private ResourceNodeDefinition[] _resourceNodes = new ResourceNodeDefinition[0];

        [Header("Caballos (#34)")]
        [Tooltip("Vista de los caballos sueltos. Sin ella los caballos funcionan, pero el suelto no se ve.")]
        [SerializeField] private LooseHorseViews _horseViews;

        [Tooltip("Caballos guardados caminando por el corral del Establo (#179, G10). Sin ella no se ven.")]
        [SerializeField] private FlockView _flockView;

        /// <summary>Tecla que muestra u oculta el panel de pruebas (F1–F3 son de las habilidades de líder).</summary>
        private const string TestPanelBinding = "<Keyboard>/f9";

        private UnitRoster _roster;
        private UnitCatalog _catalog;
        private DepotEquipping _equipping;
        private ProductionSystem _production;
        private bool _logisticsAura;
        private WorkSystem _work;
        private UnitHealthSource _unitHealth;
        private readonly SimulatedWorkAuras _workAuras = new SimulatedWorkAuras();
        private SupplyRules _supply;
        private RationSystem _rations;
        private AbandonmentSystem _abandonment;
        private ForageSystem _forage;
        private QuotaLedger _quotas;
        private EventBus _bus;
        private SelectionState _selection;
        private GUIStyle _labelStyle;
        private bool _movementWired;
        private bool _movementWarned;
        private VisionSystem _visionSystem;
        private TurnRunner _turnRunner;
        private IVisibilityQuery _fogQuery;
        private HudState _hudState;
        private FactionStockpiles _stockpiles;
        private InputAction _toggleTestPanel;
        private bool _showTestPanel;
        private MessageLog _messageLog;
        private IDisposable _retiredSubscription;
        private HorseRegistry _horses;
        private StableLocator _stables;
        private HorseRiding _riding;
        private StableSystem _breeding;
        private HorseCaptureRule _capture;
        private IDisposable _horseMovedSubscription;
        private IDisposable _horseNoticeSubscription;

        private void Start()
        {
            var unitRules = new List<UnitRules>();
            foreach (UnitDefinition unit in _units) unitRules.Add(unit.ToRules());
            var equipmentRules = new List<EquipmentRules>();
            foreach (EquipmentDefinition item in _equipment) equipmentRules.Add(item.ToRules());
            var professionRules = new List<ProfessionRules>();
            foreach (ProfessionDefinition profession in _professions) professionRules.Add(profession.ToRules());

            _catalog = new UnitCatalog(unitRules, equipmentRules, professionRules);
            _roster = new UnitRoster(_catalog);
            foreach (TestUnit test in _testUnits) AddTestUnit(test);

            _selection = new SelectionState();
            _controller.Configure(_roster, _selection, _playerSide);
            if (_cameraFocus != null) _cameraFocus.Configure(_selection, _roster, _mapView);
            else Debug.LogWarning("SelectionSandbox: falta el CameraFocusController; Tab no centra la cámara.", this);
        }

        // El mapa lo carga GridSandbox en su Start; este componente espera a que exista para armar el movimiento.
        private void Update()
        {
            if (_movementWired || _roster == null || _mapView == null || _mapView.Map == null) return;
            WireMovement();
        }

        private void WireMovement()
        {
            if (_balance == null || _terrains.Length == 0 || _visualSettings == null || _unitViews == null
                || _selectionRing == null || _pathPreview == null || _moveController == null || _pointerInput == null)
            {
                if (!_movementWarned)
                    Debug.LogWarning("SelectionSandbox: faltan referencias de movimiento (balance, terrenos, ajustes visuales, vistas, "
                                     + "controlador o picking); solo funciona la selección.", this);
                _movementWarned = true;
                return;
            }

            var terrainRules = new List<TerrainRules>();
            foreach (TerrainDefinition terrain in _terrains) terrainRules.Add(terrain.ToRules());

            var bus = new EventBus();
            _bus = bus;
            MovementCost cost = _balance.ToMovementCost(terrainRules);
            // Niebla (US-06): la visión real sustituye a «todo se ve» y alimenta al planificador, a las casillas y a las unidades.
            FactionVision vision = null;
            if (_fogSettings != null && _fogView != null)
            {
                vision = new FactionVision(_mapView.Map.Grid, new VisionRules(_balance.ToReliefRules()), _roster);
                _visionSystem = new VisionSystem(vision, _roster, bus);
                _fogQuery = vision;
            }
            else
            {
                Debug.LogWarning("SelectionSandbox: falta FogVisualSettings o FogView; sin niebla, todo se ve.", this);
            }

            var planner = new MovePlanner(_mapView.Map.Grid, cost, _roster, vision);
            BuildHorseRules(); // antes del ejecutor: el clic derecho sobre un caballo suelto monta (#34)
            var runner = new CommandRunner(new CommandExecutor(_roster, new CommandValidator(_roster, planner), _riding), bus);

            // Unidades como grupo (#179): PV de la vista (Q1), 1 figura a caballo (Q3) y el bool Work al trabajar (#46).
            _unitHealth = new UnitHealthSource(_roster);
            _unitViews.ConfigureGroups(_unitHealth, unit => _riding != null && _riding.IsMounted(unit), unit => _work != null && _work.IsWorking(unit));
            _unitViews.Build(_roster, _mapView, bus, _visualSettings);
            if (vision != null)
            {
                _fogView.Configure(_mapView, vision.MapOf(_playerSide), _playerSide, bus, _fogSettings);
                _unitViews.ConfigureFog(vision, _playerSide, bus);
                _visionSystem.Start(0); // publica la niebla inicial: las vistas ya escuchan
            }
            Camera view = _camera != null ? _camera : Camera.main;
            _selectionRing.Configure(_selection, _unitViews, _visualSettings);
            if (_textCatalog == null) Debug.LogWarning("SelectionSandbox: falta el TextCatalog; los rechazos de movimiento se ven como ⟦clave⟧.", this);
            _pathPreview.Configure(_mapView, _visualSettings, view, _textCatalog);
            _pointerInput.UseUnitPicking(_unitViews);
            _moveController.Configure(_roster, _selection, _playerSide, planner, runner, () => _turnRunner != null ? _turnRunner.Turn : 0, _textCatalog);
            AssignOrigins();
            WireCommands(planner, runner, vision);
            WireTurn(bus);
            _movementWired = true;
        }

        // Panel de órdenes y clic derecho (US-30): el catálogo con solo «Mover» y el contexto con las mismas piezas que la validación.
        private void WireCommands(MovePlanner planner, CommandRunner runner, IVisibilityQuery vision)
        {
            if (_commandPanel == null || _commandPanelView == null || _contextClick == null)
            {
                Debug.LogWarning("SelectionSandbox: faltan CommandPanelController, CommandPanelView o ContextClickController; "
                                 + "no hay panel de órdenes, clic derecho ni tecla 1.", this);
                return;
            }

            var actions = new List<IUnitAction> { new MoveAction() };
            _equipping = BuildEquipping();
            if (_equipping != null) actions.Add(new EquipAction(_equipping));
            _stockpiles ??= BuildStockpiles();
            _work = BuildWork();
            if (_work != null) actions.Add(new WorkAction(_work)); // casilla 11: Trabajar ⇄ Dejar el trabajo (#9)
            BuildLogistics(actions);                                // casillas 5 (Forrajear ⇄ Abastecerse) y 8 (Marcha forzada), #30
            BuildHorses(actions, vision);                           // casilla 6 (Montar ⇄ Desmontar), #34
            var catalog = new ActionCatalog(actions);
            var context = new ActionContext(_roster, _mapView.Map.Grid, planner, vision, _mapView.Map);
            _commandPanel.Configure(_roster, _selection, _playerSide, catalog, context, _moveController, _textCatalog);
            _commandPanelView.Configure(_commandPanel);
            _commandPanel.Applied += OnOrderApplied;
            _contextClick.Configure(_roster, _selection, _playerSide, new DefaultActionResolver(catalog), context, runner, _controller,
                () => _turnRunner != null ? _turnRunner.Turn : 0, _textCatalog);
        }

        // Equipar (#32): Depósito propio a ≤ equipRange, 1 cambio por turno. Sin edificios o sin los valores del balance no se arma.
        private DepotEquipping BuildEquipping()
        {
            if (_buildings.Length == 0)
            {
                Debug.LogWarning("SelectionSandbox: faltan los BuildingDefinition; no hay casilla 7 (Equipar) ni botones de equipar.", this);
                return null;
            }
            try
            {
                var rules = new List<BuildingRules>();
                foreach (BuildingDefinition building in _buildings) rules.Add(building.ToRules());
                return new DepotEquipping(_catalog, new BuildingLocator(rules), _balance.EquipRange, _balance.EquipChangesPerTurn);
            }
            catch (InvalidOperationException exception)
            {
                Debug.LogWarning("SelectionSandbox: no se puede equipar: " + exception.Message, this);
                return null;
            }
        }

        // Fabricar (#32): taller propio, trabajador en la casilla. Para probar el Obraje de Pomacanchi, dale control rebelde en el mapa.
        private ProductionSystem BuildProduction()
        {
            if (_items.Length == 0 || _buildings.Length == 0 || _stockpiles == null)
            {
                Debug.LogWarning("SelectionSandbox: faltan ItemDefinition, BuildingDefinition o la reserva; F9 no ofrece fabricar.", this);
                return null;
            }
            try
            {
                var items = new List<ItemRules>();
                foreach (ItemDefinition item in _items) items.Add(item.ToItemRules());
                var buildings = new List<BuildingRules>();
                foreach (BuildingDefinition building in _buildings) buildings.Add(building.ToRules());
                return new ProductionSystem(
                    items, buildings, _mapView.Map, _roster, _catalog, _stockpiles, _balance.LogisticsCraftTurnReduction);
            }
            catch (InvalidOperationException exception)
            {
                Debug.LogWarning("SelectionSandbox: no se puede fabricar: " + exception.Message, this);
                return null;
            }
        }

        // Trabajo en bucle (#9): edificios, recursos de casilla y coberturas con su ciclo; aura de Micaela simulada desde F9.
        private WorkSystem BuildWork()
        {
            if (_buildings.Length == 0 || _resourceNodes.Length == 0 || _stockpiles == null)
            {
                Debug.LogWarning("SelectionSandbox: faltan BuildingDefinition, ResourceNodeDefinition o la reserva; no hay casilla 11 (Trabajar).", this);
                return null;
            }
            try
            {
                var buildings = new List<BuildingRules>();
                foreach (BuildingDefinition building in _buildings) buildings.Add(building.ToRules());
                var resources = new List<ResourceRules>();
                foreach (ResourceNodeDefinition resource in _resourceNodes) resources.Add(resource.ToRules());
                return new WorkSystem(_mapView.Map, _roster, _catalog, buildings, resources, _balance.ToCoverRules(), _stockpiles,
                    _workAuras, _balance.ToWorkSettings());
            }
            catch (InvalidOperationException exception)
            {
                Debug.LogWarning("SelectionSandbox: no se puede trabajar en bucle: " + exception.Message, this);
                return null;
            }
        }

        // Raciones, abandono, forrajeo, Abastecerse y marcha forzada (#30). Sin reserva o sin edificios no se arma.
        private void BuildLogistics(List<IUnitAction> actions)
        {
            if (_stockpiles == null || _buildings.Length == 0)
            {
                Debug.LogWarning("SelectionSandbox: faltan la reserva o los BuildingDefinition; no hay raciones ni casillas 5 y 8.", this);
                return;
            }
            try
            {
                var buildings = new List<BuildingRules>();
                foreach (BuildingDefinition building in _buildings) buildings.Add(building.ToRules());
                var terrains = new List<TerrainRules>();
                foreach (TerrainDefinition terrain in _terrains) terrains.Add(terrain.ToRules());

                _supply = new SupplyRules(_mapView.Map, _catalog, _workAuras, _balance.ToLogisticsSettings());
                _quotas = new QuotaLedger(_mapView.Map);
                _rations = new RationSystem(_roster, _stockpiles, _supply);
                _abandonment = new AbandonmentSystem(_roster, _mapView.Map, _supply, _quotas);
                _forage = new ForageSystem(_roster, _mapView.Map, _catalog, _supply, terrains, _balance.ToReliefRules(), buildings);
                var resupply = new DepotResupply(_mapView.Map, new BuildingLocator(buildings), _stockpiles, _supply);
                actions.Add(new ForageAction(_forage, resupply));
                actions.Add(new ForcedMarchAction(new ForcedMarch(_supply)));
            }
            catch (InvalidOperationException exception)
            {
                Debug.LogWarning("SelectionSandbox: no hay raciones: " + exception.Message, this);
                _supply = null;
            }
        }

        // Caballos (#34): registro, Establos de los datos, montar, cría (paso 1g) y captura. Los caballos iniciales van al Establo de la
        // base de abastecimiento del jugador. Sin edificios, reserva o valores del balance no se arma.
        private void BuildHorseRules()
        {
            _stockpiles ??= BuildStockpiles();
            if (_buildings.Length == 0 || _stockpiles == null)
            {
                Debug.LogWarning("SelectionSandbox: faltan los BuildingDefinition o la reserva; no hay caballos ni casilla 6.", this);
                return;
            }
            try
            {
                HorseSettings settings = _balance.ToHorseSettings();
                var buildings = new List<BuildingRules>();
                foreach (BuildingDefinition building in _buildings) buildings.Add(building.ToRules());

                _horses = new HorseRegistry();
                _stables = new StableLocator(_mapView.Map, buildings);
                _riding = new HorseRiding(_horses, _stables, settings);
                _breeding = new StableSystem(_horses, _stables, _stockpiles, settings);
                _capture = new HorseCaptureRule(_horses, _roster, settings);
                if (!HorseSetup.PlaceInitial(_horses, _stables, _playerSide, settings))
                    Debug.LogWarning("SelectionSandbox: el bando del jugador no tiene un Establo en su base de abastecimiento; empieza sin caballos.", this);
            }
            catch (InvalidOperationException exception)
            {
                Debug.LogWarning("SelectionSandbox: no hay caballos: " + exception.Message, this);
                _riding = null;
                _breeding = null;
                _capture = null;
            }
        }

        // Casilla 6, captura tras cada movimiento (Q8), avisos y la vista de los caballos sueltos (#34).
        private void BuildHorses(List<IUnitAction> actions, IVisibilityQuery vision)
        {
            if (_riding == null) return;
            actions.Add(new MountAction(_riding));

            _horseMovedSubscription = _bus.Subscribe<UnitMoved>(OnUnitMovedForHorses);
            _horseNoticeSubscription = _bus.Subscribe<HorsesChanged>(OnHorseNotice);
            if (_horseViews != null) _horseViews.Configure(_horses, _capture, _mapView, _bus, _visualSettings, vision, _playerSide);
            else Debug.LogWarning("SelectionSandbox: falta LooseHorseViews; los caballos sueltos no se ven.", this);
            if (_flockView != null)
                _flockView.Configure(_horses, _mapView, _bus, _visualSettings, _riding.Settings.StableCap, vision, _playerSide);
            else Debug.LogWarning("SelectionSandbox: falta FlockView; los caballos del Establo no se ven.", this);
        }

        // La captura se comprueba cada vez que una unidad termina de moverse (Q8): el caballo capturado sale del mapa.
        private void OnUnitMovedForHorses(UnitMoved moved)
        {
            if (_capture == null || !_roster.TryGet(moved.Unit, out Unit unit)) return;
            var output = new List<DomainEvent>();
            _capture.Apply(unit, moved.Turn, TurnStep.PlayerPhase, output);
            foreach (DomainEvent domainEvent in output) _bus.Publish(domainEvent);
        }

        // Avisos de los caballos del jugador (cría, sin comida, Establo lleno, captura) al registro de mensajes (Z5a).
        private void OnHorseNotice(HorsesChanged changed)
        {
            if (_messageLog == null || changed.NoticeKey == null || changed.Faction != _playerSide) return;
            _messageLog.Add(new NarrativeMessage(changed.Turn, changed.NoticeKey, MessageKind.Info));
        }

        // Forrajear, Abastecerse o marcha forzada cambiaron la carga, el abandono o la reserva; montar o desmontar, la composición y los
        // caballos: el Dominio no publica, lo hace la escena.
        private void OnOrderApplied(Unit unit, UnitActionId action)
        {
            if (_bus == null) return;
            int turn = _turnRunner != null ? _turnRunner.Turn : 0;
            _bus.Publish(new UnitSupplyChanged(turn, TurnStep.PlayerPhase, "Orden de la unidad", unit.Id));
            if (action == UnitActionId.Forage) _bus.Publish(new ResourcesChanged(turn, "Abastecerse", unit.Side));
            if (action == UnitActionId.Mount)
            {
                _bus.Publish(new UnitLoadoutChanged(turn, "Montar o desmontar", unit.Id));
                _bus.Publish(new HorsesChanged(turn, TurnStep.PlayerPhase, "Montar o desmontar", unit.Side));
            }
        }

        // Una unidad se retiró (#30): si estaba seleccionada, la selección se limpia. Si iba montada, su caballo queda suelto (03 §9).
        private void OnUnitRetired(UnitRetired retired)
        {
            _selection?.OnUnitRemoved(retired.Unit);
            if (_riding == null || !_horses.TryGetMountedBy(retired.Unit, out _)) return;
            _riding.OnRiderRetired(retired.Unit, retired.At);
            _bus?.Publish(new HorsesChanged(retired.Turn, retired.Step, "Retiro del jinete", retired.Faction));
        }

        private void OnEnable()
        {
            _toggleTestPanel = new InputAction("ToggleSandboxPanel", InputActionType.Button, TestPanelBinding);
            _toggleTestPanel.performed += OnToggleTestPanel;
            _toggleTestPanel.Enable();
        }

        private void OnDisable()
        {
            _toggleTestPanel.performed -= OnToggleTestPanel;
            _toggleTestPanel.Dispose();
        }

        private void OnToggleTestPanel(InputAction.CallbackContext context) => _showTestPanel = !_showTestPanel;

        private void OnDestroy()
        {
            _visionSystem?.Dispose();
            _hudState?.Dispose();
            _messageLog?.Dispose();
            _retiredSubscription?.Dispose();
            _horseMovedSubscription?.Dispose();
            _horseNoticeSubscription?.Dispose();
            if (_commandPanel != null) _commandPanel.Applied -= OnOrderApplied;
        }

        // Turno (US-08): el calendario de los datos, el pipeline con los manejadores de 1h y «Terminar turno». Empieza la partida al final,
        // cuando todas las vistas ya escuchan el bus.
        private void WireTurn(EventBus bus)
        {
            if (_calendarEvents.Length == 0 || _endTurnController == null || _endTurnView == null)
            {
                Debug.LogWarning("SelectionSandbox: faltan los hitos del calendario, EndTurnController o EndTurnView; no hay «Terminar turno».", this);
                return;
            }

            var calendar = new Calendar(_balance.ToCalendarRules(_calendarEvents));
            var pipeline = new TurnPipeline(calendar, new CalendarState());
            pipeline.AddHandler(new UnitRefreshHandler(_roster));
            if (_visionSystem != null) pipeline.AddHandler(new VisionRefreshHandler(_visionSystem));
            _stockpiles ??= BuildStockpiles();
            _production = BuildProduction();
            if (_production != null) pipeline.AddHandler(_production); // paso 1c: entrega de lo fabricado
            if (_work != null) pipeline.AddHandler(_work);             // paso 1d: trabajo en bucle
            if (_supply != null)
            {
                pipeline.AddHandler(_rations);                         // paso 1e: raciones
                pipeline.AddHandler(_abandonment);                     // paso 1f: abandono y retiro
                pipeline.AddHandler(_forage);                          // paso 3: forrajeo y banderas para el 1f siguiente
                _retiredSubscription = bus.Subscribe<UnitRetired>(OnUnitRetired);
            }
            if (_breeding != null) pipeline.AddHandler(_breeding);     // paso 1g: cría del Establo (#34)

            _turnRunner = new TurnRunner(pipeline, _roster, bus);
            WireHud(calendar, bus);
            _endTurnController.Configure(_turnRunner, _roster, _selection, _playerSide);
            _endTurnView.Configure(_endTurnController);
            _turnRunner.StartGame();
        }

        // HUD (US-11): el estado y el registro de mensajes escuchan el bus antes de empezar la partida, para no perder el hito T0.
        private void WireHud(Calendar calendar, EventBus bus)
        {
            if (_hudController == null || _hudView == null)
            {
                Debug.LogWarning("SelectionSandbox: faltan HudController o HudView; no hay HUD.", this);
                return;
            }

            _stockpiles ??= BuildStockpiles();
            _hudState = new HudState(calendar, _roster, _selection, bus, _playerSide, _fogQuery, _stockpiles, _supply, _riding);
            _messageLog = new MessageLog(bus);
            _hudController.Configure(_hudState, _messageLog, _textCatalog, _resourceDefinitions);
            _hudView.Configure(_hudController);
            // El HUD ya escucha: avisa de la reserva inicial para que Z1 muestre las cifras desde el primer fotograma.
            if (_stockpiles != null) bus.Publish(new ResourcesChanged(0, "Reserva inicial", _playerSide));
        }

        // Reserva y Depósito (#10): los topes de los 5 ResourceDefinition y la reserva inicial de GameBalanceConfig para el bando del
        // jugador (en el MVP solo la rebelde tiene datos). Sin las definiciones no hay economía y Z1 muestra «—».
        private FactionStockpiles BuildStockpiles()
        {
            if (_resourceDefinitions.Length == 0)
            {
                Debug.LogWarning("SelectionSandbox: faltan los ResourceDefinition; Z1 muestra «—» en los recursos.", this);
                return null;
            }

            var stockpiles = new FactionStockpiles(ResourceDefinition.ToCapRules(_resourceDefinitions));
            _balance.ToInitialStock().ApplyTo(stockpiles.Get(_playerSide));
            return stockpiles;
        }

        private void AddTestUnit(TestUnit test)
        {
            var position = new OffsetCoord(test.Col, test.Row).ToHex();
            ValidationResult result = _roster.TryAdd(test.Definition.Id, position, out Unit unit);
            if (!result.IsValid)
            {
                Debug.LogWarning($"No se pudo colocar '{test.Definition.Id}' en {test.Col},{test.Row}: {result.ReasonKey}", this);
                return;
            }
            unit.HasOrders = test.HasOrders;
        }

        // Pueblo de origen (#30, Q2): el de la zona donde empieza; las 7 iniciales de Tinta tienen origen Tinta. Fuera de un pueblo, ninguno.
        private void AssignOrigins()
        {
            foreach (Unit unit in _roster.Units)
                if (_mapView.Map.Grid.TryGet(unit.Position, out Tile tile) && tile.SettlementId.HasValue)
                    unit.OriginSettlement = tile.SettlementId.Value;
        }

        private void OnGUI()
        {
            if (_roster == null) return;
            if (Event.current.type == EventType.Repaint) DrawUnitLabels();

            if (!_showTestPanel) return;

            var area = new Rect(10f, Screen.height - 670f, 340f, 660f);
            GuiBlock.Register(area);
            GUILayout.BeginArea(area, GUI.skin.box);
            GUILayout.Label(Describe());
            Unit selected = SelectedUnit();
            using (new GuiEnabled(selected != null))
            {
                if (GUILayout.Button("Alternar «tiene órdenes»") && selected != null) selected.HasOrders = !selected.HasOrders;
                if (GUILayout.Button("Alternar «Ocupada»") && selected != null) selected.IsBusy = !selected.IsBusy;
            }
            DrawEquipPanel(selected);
            DrawCraftPanel(selected);
            DrawWorkPanel(selected);
            DrawLogisticsPanel(selected);
            DrawHorsePanel(selected);
            DrawFiguresPanel(selected);
            GUILayout.EndArea();
        }

        // Figuras según los PV (#179, TC-3D-22): fuerza solo los PV que se ven, nunca los de la partida (Q1). Hasta #58 no hay daño real.
        private void DrawFiguresPanel(Unit unit)
        {
            if (_unitHealth == null || unit == null || !_unitViews.TryGetGroup(unit.Id, out UnitGroupView group)) return;
            _unitHealth.TryGet(unit.Id, out int hp, out int maxHp);
            GUILayout.Label($"Figuras: {group.Count} · PV vistos {hp}/{maxHp} (solo vista)");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("100 %")) ForceHp(unit, null);
            if (GUILayout.Button("40 %")) ForceHp(unit, maxHp * 2 / 5);
            if (GUILayout.Button("1 PV")) ForceHp(unit, 1);
            if (GUILayout.Button("−1 PV")) ForceHp(unit, Math.Max(1, hp - 1));
            GUILayout.EndHorizontal();
        }

        private void ForceHp(Unit unit, int? hp)
        {
            _unitHealth.SetOverride(unit.Id, hp);
            _unitViews.RefreshFigures(unit.Id);
        }

        // Caballos (#34): ensillar en el Establo a su alcance (TC-HORSE-01) y, para probar a mano, soltar un caballo ensillado en la casilla
        // de la unidad seleccionada y aplicar la captura con ella (TC-HORSE-06: selecciona una unidad realista).
        private void DrawHorsePanel(Unit unit)
        {
            if (_riding == null) return;

            HorseSettings settings = _riding.Settings;
            string mounted = unit != null && _riding.IsMounted(unit) ? " · a caballo" : string.Empty;
            GUILayout.Label($"Caballos: {_horses.Count}{mounted}");
            if (unit == null) return;

            if (unit.Side == _playerSide && _stables.TryFindOwned(unit.Side, unit.Position, settings.StableRange, out HexCoord stable))
            {
                Depot depot = _stockpiles.Get(_playerSide).Depot;
                GUILayout.Label($"Establo: {_horses.CountInStable(stable)}/{settings.StableCap} · ciclo "
                                + (_breeding.ProgressOf(stable) is int turns ? $"{turns}/{settings.BreedTurns}" : "—")
                                + $" · monturas {depot.Count(settings.SaddleItemId)}");
                if (GUILayout.Button("Ensillar un caballo del Establo"))
                {
                    ValidationResult result = _riding.TrySaddle(unit.Side, stable, depot, out _);
                    if (!result.IsValid) Debug.Log("SelectionSandbox: no se ensilló: " + ResolveReason(result.ReasonKey), this);
                    else PublishHorses(unit.Side, "Ensillar");
                }
            }

            if (GUILayout.Button("Soltar caballo rebelde ensillado aquí (depuración)"))
            {
                Horse horse = _horses.AddInStable(Faction.Rebel, unit.Position, true);
                _horses.MoveTo(horse, HorseLocation.Loose, unit.Position, null);
                PublishHorses(Faction.Rebel, "Depuración");
            }
            if (GUILayout.Button("Aplicar captura con esta unidad (depuración)"))
            {
                var output = new List<DomainEvent>();
                int taken = _capture.Apply(unit, _turnRunner != null ? _turnRunner.Turn : 0, TurnStep.PlayerPhase, output);
                foreach (DomainEvent domainEvent in output) _bus?.Publish(domainEvent);
                Debug.Log($"SelectionSandbox: captura con {unit.Id}: {taken} caballo(s).", this);
            }
        }

        private void PublishHorses(Faction faction, string cause) =>
            _bus?.Publish(new HorsesChanged(_turnRunner != null ? _turnRunner.Turn : 0, TurnStep.PlayerPhase, cause, faction));

        // Estado mínimo del trabajo en bucle (#9): aura de Micaela simulada, carga de la unidad y progreso del ciclo. El panel es de #33.
        private void DrawWorkPanel(Unit unit)
        {
            if (_work == null) return;

            _workAuras.Harvest = GUILayout.Toggle(_workAuras.Harvest, "Micaela de la recolección a alcance (simulada)");
            _workAuras.Logistics = _logisticsAura;
            if (unit == null) return;
            string work = _mapView.Map.Grid.TryGet(unit.Position, out Tile tile) && tile.Work != null && tile.Work.Worker == unit.Id
                ? $" · ciclo {tile.Work.Progress}/{tile.Work.CycleTurns}"
                : string.Empty;
            GUILayout.Label($"Carga: {unit.Rations}{work}");
        }

        // Raciones y abandono (#30): Micaela de suministros simulada (TC-RAT-08), estado de la unidad y +1 de abandono para probar el retiro.
        private void DrawLogisticsPanel(Unit unit)
        {
            if (_supply == null) return;

            _workAuras.Supplies = GUILayout.Toggle(_workAuras.Supplies, "Micaela de suministros a alcance (simulada)");
            if (unit == null || !_supply.Consumes(unit)) return;
            string origin = unit.OriginSettlement.HasValue ? $"{unit.OriginSettlement.Value} (cupo {_quotas.Get(unit.OriginSettlement.Value)})" : "ninguno";
            GUILayout.Label($"{_supply.StateOf(unit)} · abandono {unit.Abandonment}/{_supply.Settings.DesertionLimit} · origen {origin}"
                            + (unit.StartedTurnStarving ? " · empezó Sin víveres" : string.Empty));
            if (GUILayout.Button("+1 abandono (depuración)"))
            {
                _abandonment.Raise(unit, 1);
                _bus?.Publish(new UnitSupplyChanged(_turnRunner != null ? _turnRunner.Turn : 0, TurnStep.PlayerPhase, "Depuración", unit.Id));
            }
        }

        // Selector mínimo de equipar (#32, decisión 26-11 P4): la lista definitiva del Depósito es de #33.
        private void DrawEquipPanel(Unit unit)
        {
            if (_equipping == null || _stockpiles == null || unit == null || unit.Side != _playerSide) return;

            Depot depot = _stockpiles.Get(_playerSide).Depot;
            GUILayout.Label($"Equipo: {unit.Loadout.EquipmentId ?? "—"} · montura: {unit.Loadout.MountId ?? "—"}"
                            + $" · cambios: {unit.EquipChangesThisTurn}/{_equipping.ChangesPerTurn}");
            ValidationResult change = _equipping.CanChange(unit, _mapView.Map);
            if (!change.IsValid) GUILayout.Label("No puede equipar: " + ResolveReason(change.ReasonKey));

            foreach (KeyValuePair<string, int> item in depot.Items)
            {
                if (item.Value <= 0 || !_catalog.TryGetEquipment(item.Key, out _)) continue;
                if (GUILayout.Button($"Equipar {item.Key} ({item.Value})"))
                {
                    ReportEquip(unit, _equipping.Equip(unit, _mapView.Map, depot, item.Key));
                    break; // el Depósito cambió: no seguir recorriéndolo
                }
            }
            if (unit.Loadout.EquipmentId != null && GUILayout.Button("Desequipar equipamiento"))
                ReportEquip(unit, _equipping.Unequip(unit, _mapView.Map, depot, EquipmentSlot.Equipment));
            if (unit.Loadout.MountId != null && GUILayout.Button("Desequipar montura o animal"))
                ReportEquip(unit, _equipping.Unequip(unit, _mapView.Map, depot, EquipmentSlot.Mount));
        }

        // Selector mínimo de fabricar (#32): la unidad seleccionada está en la casilla del taller. El panel definitivo es de #33.
        private void DrawCraftPanel(Unit unit)
        {
            if (_production == null) return;

            _logisticsAura = GUILayout.Toggle(_logisticsAura, "Aura logística a alcance (simulada)");
            if (unit != null && unit.Side == _playerSide && _mapView.Map.Grid.TryGet(unit.Position, out Tile tile) && tile.Building != null)
            {
                foreach (ItemDefinition item in _items)
                {
                    ValidationResult preview = _production.Preview(_playerSide, unit.Position, item.Id, _logisticsAura, out int turns);
                    if (preview.ReasonKey == ProductionSystem.NotHere || preview.ReasonKey == ProductionSystem.UnknownItem) continue;
                    string label = preview.IsValid ? $"Fabricar {item.Id} (listo en {turns} t)" : $"{item.Id}: {ResolveReason(preview.ReasonKey)}";
                    using (new GuiEnabled(preview.IsValid))
                    {
                        if (!GUILayout.Button(label)) continue;
                    }
                    int turn = _turnRunner != null ? _turnRunner.Turn : 0;
                    ValidationResult started = _production.TryStart(_playerSide, unit.Position, item.Id, _logisticsAura, turn, out _);
                    if (!started.IsValid) Debug.Log("SelectionSandbox: no se fabricó: " + ResolveReason(started.ReasonKey), this);
                    else _bus?.Publish(new ResourcesChanged(turn, "Orden de fabricación", _playerSide));
                    break;
                }
            }

            foreach (ProductionOrder order in _production.Orders)
            {
                if (!GUILayout.Button($"Cancelar {order.ItemId} (faltan {order.Remaining}/{order.TotalTurns}; sin reembolso)")) continue;
                _production.Cancel(order.Id);
                break;
            }
        }

        private void ReportEquip(Unit unit, ValidationResult result)
        {
            if (!result.IsValid)
            {
                Debug.Log("SelectionSandbox: no se equipó: " + ResolveReason(result.ReasonKey), this);
                return;
            }
            _bus?.Publish(new UnitLoadoutChanged(_turnRunner != null ? _turnRunner.Turn : 0, "Equipar en el Depósito", unit.Id));
        }

        private string ResolveReason(string key) => _textCatalog != null ? _textCatalog.Resolve(key) : key;

        private string Describe()
        {
            Unit selected = SelectedUnit();
            if (selected == null) return "Sin unidad seleccionada";
            return $"{selected.Id} · {selected.DefinitionId}\nÓrdenes: {(selected.HasOrders ? "sí" : "no")}"
                   + $" · Pendiente: {(_selection.HasPendingOrder ? _selection.PendingOrder : "ninguna")}";
        }

        private Unit SelectedUnit() =>
            _selection != null && _selection.Selected.HasValue && _roster.TryGet(_selection.Selected.Value, out Unit unit) ? unit : null;

        private void DrawUnitLabels()
        {
            Camera view = _camera != null ? _camera : Camera.main;
            if (view == null || _mapView == null) return;

            if (_labelStyle == null)
                _labelStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 12, fontStyle = FontStyle.Bold };

            Color previous = GUI.color;
            foreach (Unit unit in _roster.Units)
            {
                Vector3 screen = view.WorldToScreenPoint(_mapView.GetSurfacePoint(unit.Position));
                if (screen.z <= 0f) continue;

                if (_fogQuery != null && unit.Side != _playerSide && !_fogQuery.IsVisibleTo(_playerSide, unit.Position)) continue; // no rotular lo que no se ve

                bool isSelected = _selection.Selected.HasValue && _selection.Selected.Value == unit.Id;
                GUI.color = isSelected ? Color.yellow : unit.Side == Faction.Rebel ? new Color(1f, 0.55f, 0.55f) : new Color(0.6f, 0.75f, 1f);
                string text = unit.HasOrders ? $"{unit.Id} *" : unit.Id.ToString();
                GUI.Label(new Rect(screen.x - 40f, Screen.height - screen.y - 32f, 80f, 22f), text, _labelStyle);
            }
            GUI.color = previous;
        }

        // Activa o desactiva los controles de IMGUI dentro de un bloque using.
        private readonly struct GuiEnabled : IDisposable
        {
            private readonly bool _previous;

            public GuiEnabled(bool enabled)
            {
                _previous = GUI.enabled;
                GUI.enabled = enabled;
            }

            public void Dispose() => GUI.enabled = _previous;
        }
    }
}
