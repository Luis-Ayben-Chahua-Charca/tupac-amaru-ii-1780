using System;
using System.Collections.Generic;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Actions;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Text;
using TupacAmaru.Domain.Units;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// Panel de órdenes (US-30; 01_GDD §18.7, 13_Wireframes §6): une el <see cref="ActionCatalog"/> con los botones y los atajos. Los
    /// atajos de las casillas que tienen acción (<see cref="CommandSlot.Responds"/>) son <see cref="InputAction"/>s con la tecla de
    /// <see cref="CommandSlots"/>, nunca un <c>KeyCode</c>: las casillas reservadas, libres o sin acción no responden (TC-CMD-03). Pulsar una
    /// acción disponible la inicia (hoy <i>Mover</i> → <see cref="MoveController.BeginMove"/>, y un segundo pulso la cancela); pulsar una
    /// deshabilitada no hace nada y muestra su razón (<see cref="Feedback"/>). No contiene reglas: la disponibilidad sale del catálogo, la
    /// misma que usa el validador (TC-CMD-09). La vista provisional es <c>CommandPanelView</c>; la final (ART-UI22) usará este controlador.
    /// </summary>
    public sealed class CommandPanelController : MonoBehaviour
    {
        /// <summary>Una casilla del panel con lo que la vista necesita para dibujarla.</summary>
        public readonly struct Entry
        {
            public Entry(CommandSlot slot, bool hasAction, UnitActionId action, bool enabled, string reasonKey, bool isActive, string nameKey = null)
            {
                Slot = slot;
                HasAction = hasAction;
                Action = action;
                Enabled = enabled;
                ReasonKey = reasonKey;
                IsActive = isActive;
                NameKey = nameKey ?? (hasAction ? ActionTextKeys.NameOf(action) : null);
            }

            /// <summary>Clave del nombre del botón (Trabajar ⇄ Dejar el trabajo cambia con la unidad, #9).</summary>
            public string NameKey { get; }

            public CommandSlot Slot { get; }

            /// <summary>La casilla tiene una acción registrada; si no, queda vacía en su posición.</summary>
            public bool HasAction { get; }

            public UnitActionId Action { get; }

            public bool Enabled { get; }

            /// <summary>Clave de la razón de la deshabilitación; <c>null</c> si está disponible.</summary>
            public string ReasonKey { get; }

            /// <summary>La orden de esta casilla está esperando objetivo.</summary>
            public bool IsActive { get; }
        }

        private static readonly ITextProvider NoTexts = new TextTable(new List<KeyValuePair<string, string>>());

        [Tooltip("Segundos que se muestra la razón de una acción deshabilitada al pulsarla.")]
        [SerializeField] private float _feedbackSeconds = 2f;

        private readonly List<Entry> _entries = new List<Entry>(CommandSlots.All.Count);
        private readonly Dictionary<InputAction, CommandSlot> _slotOfAction = new Dictionary<InputAction, CommandSlot>();
        private UnitRoster _roster;
        private SelectionState _selection;
        private Faction _playerSide;
        private ActionCatalog _catalog;
        private ActionContext _context;
        private MoveController _move;
        private ITextProvider _texts;
        private string _feedback;
        private float _feedbackUntil;

        /// <summary>La unidad seleccionada es del jugador: solo entonces hay panel.</summary>
        public bool HasUnit => SelectedPlayerUnit() != null;

        /// <summary>La razón de la última acción deshabilitada que se pulsó; <c>null</c> cuando ya pasó su tiempo.</summary>
        public string Feedback => _feedback != null && Time.unscaledTime < _feedbackUntil ? _feedback : null;

        /// <param name="texts">Catálogo de textos; <c>null</c> = se ven las claves como <c>⟦clave⟧</c>.</param>
        public void Configure(
            UnitRoster roster, SelectionState selection, Faction playerSide, ActionCatalog catalog, ActionContext context,
            MoveController move, ITextProvider texts = null)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _playerSide = playerSide;
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _move = move != null ? move : throw new ArgumentNullException(nameof(move));
            _texts = texts;
        }

        private void OnEnable()
        {
            foreach (CommandSlot slot in CommandSlots.All)
            {
                if (!slot.Responds) continue;

                var action = new InputAction("Command" + slot.Number, InputActionType.Button, "<Keyboard>/" + slot.Shortcut);
                action.performed += OnShortcut;
                action.Enable();
                _slotOfAction.Add(action, slot);
            }
        }

        private void OnDisable()
        {
            foreach (InputAction action in _slotOfAction.Keys)
            {
                action.performed -= OnShortcut;
                action.Dispose();
            }
            _slotOfAction.Clear();
        }

        /// <summary>
        /// Las casillas del panel para la unidad seleccionada, en el orden de <see cref="CommandSlots.All"/>; vacía si no hay una unidad
        /// del jugador. La lista se reutiliza: vale hasta la siguiente llamada.
        /// </summary>
        public IReadOnlyList<Entry> GetEntries()
        {
            _entries.Clear();
            Unit unit = SelectedPlayerUnit();
            if (unit == null || _catalog == null) return _entries;

            IReadOnlyList<AvailableAction> available = _catalog.GetAvailableActions(unit, _context);
            foreach (CommandSlot slot in CommandSlots.All)
            {
                if (!slot.Action.HasValue || !TryFind(available, slot.Action.Value, out AvailableAction action))
                {
                    _entries.Add(new Entry(slot, false, default, false, null, false));
                    continue;
                }

                _entries.Add(new Entry(slot, true, action.Id, action.IsEnabled, action.ReasonKey, IsActive(action.Id), action.NameKey));
            }
            return _entries;
        }

        /// <summary>Nombre de la acción de una casilla, del catálogo de textos.</summary>
        public string NameOf(Entry entry) => Texts.Resolve(entry.NameKey ?? ActionTextKeys.NameOf(entry.Action));

        /// <summary>Tooltip de la casilla: «nombre · atajo» o «nombre · atajo · razón» (13_Wireframes §6).</summary>
        public string TooltipOf(Entry entry) =>
            ActionTooltip.Build(Texts, entry.NameKey ?? ActionTextKeys.NameOf(entry.Action), entry.Slot.Label, entry.ReasonKey);

        /// <summary>
        /// El botón o el atajo de una casilla. Disponible: inicia la orden (o la cancela si ya espera objetivo). Deshabilitada: no hace
        /// nada y muestra la razón. Una casilla sin acción no hace nada.
        /// </summary>
        public void Activate(CommandSlot slot)
        {
            if (slot == null || !slot.Responds) return;

            Unit unit = SelectedPlayerUnit();
            if (unit == null) return;

            IReadOnlyList<AvailableAction> available = _catalog.GetAvailableActions(unit, _context);
            if (!TryFind(available, slot.Action.Value, out AvailableAction action)) return;

            var entry = new Entry(slot, true, action.Id, action.IsEnabled, action.ReasonKey, IsActive(action.Id), action.NameKey);
            if (!action.IsEnabled)
            {
                ShowFeedback(TooltipOf(entry));
                return;
            }

            switch (action.Id)
            {
                case UnitActionId.Move:
                    if (_move.IsActive) _move.Cancel();
                    else _move.BeginMove();
                    break;
                case UnitActionId.Work:
                    // Trabajar ⇄ Dejar el trabajo (#9): no espera objetivo, se aplica sobre la casilla de la unidad.
                    if (action.Action is WorkAction work)
                    {
                        ValidationResult result = work.Toggle(unit);
                        if (!result.IsValid) ShowFeedback(Texts.Resolve(result.ReasonKey));
                    }
                    break;
                case UnitActionId.Forage:
                    // Forrajear ⇄ Abastecerse (#30): sin objetivo. En montaña se puede, pero avisa que da 0 (04 §12.20).
                    if (action.Action is ForageAction forage)
                    {
                        bool resupply = forage.IsResupply(unit);
                        ValidationResult result = forage.Apply(unit);
                        if (!result.IsValid) ShowFeedback(Texts.Resolve(result.ReasonKey));
                        else
                        {
                            if (!resupply && forage.ForageAmount(unit) == Fixed4.Zero) ShowFeedback(Texts.Resolve(ForageSystem.MountainZero));
                            Applied?.Invoke(unit, action.Id);
                        }
                    }
                    break;
                case UnitActionId.ForcedMarch:
                    // Marcha forzada (#30): sin objetivo; después la unidad se mueve con Mover y el movimiento extra.
                    if (action.Action is ForcedMarchAction march)
                    {
                        ValidationResult result = march.Apply(unit);
                        if (!result.IsValid) ShowFeedback(Texts.Resolve(result.ReasonKey));
                        else Applied?.Invoke(unit, action.Id);
                    }
                    break;
                case UnitActionId.Mount:
                    // Montar ⇄ Desmontar (#34): sin objetivo; el caballo sale de su casilla o del Establo, o vuelve a ellos.
                    if (action.Action is MountAction mount)
                    {
                        ValidationResult result = mount.Toggle(unit);
                        if (!result.IsValid) ShowFeedback(Texts.Resolve(result.ReasonKey));
                        else Applied?.Invoke(unit, action.Id);
                    }
                    break;
            }
        }

        /// <summary>
        /// Se aplicó una orden sin objetivo que cambia la carga, el abandono o la reserva (Forrajear, Abastecerse, Marcha forzada; #30) o los caballos (Montar, Desmontar; #34).
        /// Quien arma la escena publica los eventos en el bus para que el HUD vuelva a leer (el Dominio no publica).
        /// </summary>
        public event Action<Unit, UnitActionId> Applied;

        private void ShowFeedback(string text)
        {
            _feedback = text;
            _feedbackUntil = Time.unscaledTime + _feedbackSeconds;
        }

        private ITextProvider Texts => _texts ?? NoTexts;

        private bool IsActive(UnitActionId action) => action == UnitActionId.Move && _move != null && _move.IsActive;

        private Unit SelectedPlayerUnit()
        {
            if (_selection == null || _roster == null || !_selection.Selected.HasValue) return null;
            return _roster.TryGet(_selection.Selected.Value, out Unit unit) && unit.Side == _playerSide ? unit : null;
        }

        private static bool TryFind(IReadOnlyList<AvailableAction> available, UnitActionId id, out AvailableAction found)
        {
            foreach (AvailableAction candidate in available)
            {
                if (candidate.Id != id) continue;
                found = candidate;
                return true;
            }

            found = default;
            return false;
        }

        private void OnShortcut(InputAction.CallbackContext context)
        {
            if (_slotOfAction.TryGetValue(context.action, out CommandSlot slot)) Activate(slot);
        }
    }
}
