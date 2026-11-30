using System;
using System.Collections.Generic;
using TupacAmaru.Core.Hud;
using TupacAmaru.Core.Messages;
using TupacAmaru.Data.Economy;
using TupacAmaru.Data.Units;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Text;
using TupacAmaru.Presentation.Config;
using UnityEngine;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// Une el estado del HUD (<see cref="HudState"/>) y el registro de mensajes (<see cref="MessageLog"/>) con los textos del catálogo
    /// (US-11; 13_Wireframes §3, §4 y §7). Cuando llega un evento reconstruye el <see cref="HudSnapshot"/> con los textos ya resueltos; la
    /// vista solo lo lee. Una clave que falta se ve como <c>⟦clave⟧</c>. Las cifras de recursos son la reserva del bando del jugador
    /// (#10); sin reserva siguen en «—» (decisión 31-10). Mientras el panel de mensajes está abierto, lo que llega se marca como leído.
    /// </summary>
    public sealed class HudController : MonoBehaviour
    {
        /// <summary>Cifra de un recurso mientras no exista la economía (decisión 31-10).</summary>
        private const string NoValue = "—";

        private static readonly ITextProvider NoTexts = new TextTable(new List<KeyValuePair<string, string>>());

        private HudState _state;
        private MessageLog _log;
        private ITextProvider _texts;
        private IReadOnlyList<ResourceDefinition> _resources = new ResourceDefinition[0];
        private bool _messagesOpen;

        [Tooltip("Umbrales y colores de la barra de ración de Z4 (13 §4, #30). Sin él, Z4 no dibuja la barra.")]
        [SerializeField] private RationBarSettings _rationBar;

        [Tooltip("Las ProfessionDefinition con su icono: Z4 lo dibuja junto al texto de la profesión (#39).")]
        [SerializeField] private ProfessionDefinition[] _professions = new ProfessionDefinition[0];

        /// <summary>Umbrales y colores de la barra de ración; <c>null</c> si no se asignó.</summary>
        public RationBarSettings RationBar => _rationBar;

        public HudSnapshot Snapshot { get; } = new HudSnapshot();

        /// <param name="texts">Catálogo de textos; <c>null</c> = se ven las claves como <c>⟦clave⟧</c>.</param>
        /// <param name="resources">Los recursos en el orden de la barra (comida, madera, metal, polvora, textiles); de ellos salen la clave del nombre y el tipo.</param>
        public void Configure(HudState state, MessageLog log, ITextProvider texts = null, IReadOnlyList<ResourceDefinition> resources = null)
        {
            Unsubscribe();
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _log = log ?? throw new ArgumentNullException(nameof(log));
            _texts = texts;
            _resources = resources ?? new ResourceDefinition[0];
            if (isActiveAndEnabled) Subscribe();

            RebuildHud();
            RebuildMessages();
        }

        /// <summary>El jugador abrió o cerró el panel de mensajes: abierto, nada queda sin leer.</summary>
        public void SetMessagesOpen(bool open)
        {
            _messagesOpen = open;
            if (open && _log != null) _log.MarkAllRead();
        }

        private void OnEnable()
        {
            if (_state != null) Subscribe();
        }

        private void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            _state.Changed += RebuildHud;
            _log.Changed += OnLogChanged;
        }

        private void Unsubscribe()
        {
            if (_state != null) _state.Changed -= RebuildHud;
            if (_log != null) _log.Changed -= OnLogChanged;
        }

        private ITextProvider Texts => _texts ?? NoTexts;

        private string Resolve(string key, params TextArg[] args) => Texts.Resolve(key, args);

        private void OnLogChanged()
        {
            if (_messagesOpen && _log.HasUnread)
            {
                _log.MarkAllRead(); // vuelve a avisar con Changed y se reconstruye ya sin no leídos
                return;
            }
            RebuildMessages();
        }

        private void RebuildHud()
        {
            HudSnapshot s = Snapshot;
            s.HasTurn = _state.Turn > 0;
            s.Resources.Clear();
            foreach (ResourceDefinition resource in _resources)
            {
                string value = _state.HasResources ? _state.Resource(resource.Type).ToString() : NoValue;
                s.Resources.Add(new HudSnapshot.ResourceEntry($"{Resolve(resource.NameKey + ".short")} {value}", Resolve(resource.NameKey)));
            }

            if (s.HasTurn) BuildCalendar(s);
            BuildUnit(s);
        }

        private void BuildCalendar(HudSnapshot s)
        {
            int phase = _state.Phase;
            s.TurnText = Resolve("ui.hud.turn", new TextArg("n", _state.Turn), new TextArg("total", _state.TotalTurns));
            s.TurnTooltip = Resolve(
                "ui.hud.turnTooltip", new TextArg("f", phase), new TextArg("fase", Resolve("ui.phase." + phase)),
                new TextArg("fecha", Resolve("ui.phase." + phase + ".date")));
            s.DetailText = Resolve("ui.calendar.detail", new TextArg("f", phase), new TextArg("n", _state.Turn), new TextArg("total", _state.TotalTurns));

            if (!_state.HasNextMilestone) s.NextMilestoneText = Resolve("ui.calendar.noMilestone");
            else if (_state.TurnsToNextMilestone == 1) s.NextMilestoneText = Resolve("ui.calendar.nextMilestone.one", new TextArg("turno", _state.NextMilestoneTurn));
            else s.NextMilestoneText = Resolve("ui.calendar.nextMilestone", new TextArg("turno", _state.NextMilestoneTurn), new TextArg("n", _state.TurnsToNextMilestone));
        }

        private void BuildUnit(HudSnapshot s)
        {
            s.NoSelectionText = Resolve("ui.hud.noSelection");
            s.UnitLines.Clear();
            s.ProfessionIcon = null;

            SelectedUnitInfo unit = _state.Selected;
            s.HasUnit = unit != null;
            if (unit == null) return;

            s.UnitName = Resolve("unit." + unit.DefinitionId);
            s.UnitFaction = Resolve(unit.Side == Faction.Rebel ? "ui.faction.rebel" : "ui.faction.realist");

            s.UnitLines.Add($"{Resolve("ui.stat.hp")} {unit.Hp}/{unit.MaxHp}");
            s.UnitLines.Add($"{Resolve("ui.stat.attack")} {unit.Attack}");
            s.UnitLines.Add($"{Resolve("ui.stat.defense")} {unit.Defense}");
            // Propia: movimiento restante y total, y visión. Enemiga visible: solo el total, sin visión (13 §4).
            s.UnitLines.Add(unit.MovementLeft.HasValue
                ? $"{Resolve("ui.stat.movement")} {unit.MovementLeft.Value}/{unit.Movement}"
                : $"{Resolve("ui.stat.movement")} {unit.Movement}");
            s.UnitLines.Add($"{Resolve("ui.stat.range")} {unit.Range}");
            if (unit.Vision.HasValue) s.UnitLines.Add($"{Resolve("ui.stat.vision")} {unit.Vision.Value}");
            // Equipo de la unidad propia (#32, decisión 26-11 P6; 04 §12.16 y §12.17). Sin retrato: aún no hay icono de tipo de unidad.
            if (unit.EquipmentId != null) s.UnitLines.Add(Resolve("item." + unit.EquipmentId));
            if (unit.MountId != null) s.UnitLines.Add(Resolve("item." + unit.MountId));
            if (unit.ProfessionId != null)
            {
                s.UnitLines.Add(Resolve("profession." + unit.ProfessionId));
                s.ProfessionIcon = IconOf(unit.ProfessionId); // #39: el icono viene del campo de la definición, no del archivo
            }
            BuildSupply(s, unit.Supply);
        }

        private Sprite IconOf(string professionId)
        {
            foreach (ProfessionDefinition profession in _professions)
                if (profession != null && profession.Id == professionId) return profession.Icon;
            return null;
        }

        // Z4 · ración, abandono y estados (#30; 13 §4; 04 §12.11 y §12.20).
        private void BuildSupply(HudSnapshot s, SupplyInfo supply)
        {
            s.Statuses.Clear();
            s.HasSupply = supply != null && _rationBar != null;
            if (supply != null && _rationBar == null)
                Debug.LogWarning("HudController: falta RationBarSettings; Z4 no dibuja la barra de ración.", this);
            if (!s.HasSupply) return;

            s.RationText = Resolve("ui.stat.rations", new TextArg("n", supply.Rations.ToString()), new TextArg("max", supply.Capacity.ToString()));
            s.RationTurnsText = Resolve("ui.stat.rationTurns", new TextArg("n", supply.TurnsLeft));
            s.RationTurnsTooltip = Resolve("ui.stat.rationTurns.tooltip", new TextArg("n", supply.TurnsLeft));
            s.RationFill = supply.Capacity > Fixed4.Zero ? (float)supply.Rations.Quarters / supply.Capacity.Quarters : 0f;
            s.RationBand = RationGauge.Band(supply.Rations, supply.TurnsLeft, _rationBar.GoodAbove, _rationBar.WatchFrom);
            s.SupplyStateText = Resolve(StateKey(supply.State));
            s.AbandonmentLabel = Resolve("ui.stat.abandonment");
            s.Abandonment = supply.Abandonment;
            s.DesertionLimit = supply.DesertionLimit;
            s.AbandonmentWarning = supply.AbandonmentWarning;

            // Fila de estados (13 §4): Ocupada, Forrajeando, Sin víveres y A caballo (#34). Recargando, Fortificado y Oculto llegan con su historia.
            if (supply.IsBusy) s.Statuses.Add(Resolve("status.busy"));
            if (supply.IsForaging) s.Statuses.Add(Resolve("status.foraging"));
            if (supply.State == SupplyState.Starving) s.Statuses.Add(Resolve("status.starving"));
            if (supply.IsMounted) s.Statuses.Add(Resolve("status.mounted"));
        }

        private static string StateKey(SupplyState state)
        {
            switch (state)
            {
                case SupplyState.Supplied: return "status.supplied";
                case SupplyState.Deployed: return "status.deployed";
                case SupplyState.Starving: return "status.starving";
                default: throw new ArgumentOutOfRangeException(nameof(state), state, "Una unidad sin raciones no tiene estado de suministro.");
            }
        }

        private void RebuildMessages()
        {
            HudSnapshot s = Snapshot;
            s.MessagesTitle = Resolve("ui.hud.messages");
            s.NoMessagesText = Resolve("ui.hud.noMessages");
            s.Unread = _log.UnreadCount;
            s.Messages.Clear();
            foreach (NarrativeMessage message in _log.Messages)
            {
                var args = new TextArg[message.Args.Count];
                for (int i = 0; i < args.Length; i++) args[i] = message.Args[i];
                s.Messages.Add(new HudSnapshot.MessageEntry(message.Turn, Resolve(message.TextKey, args), message.Kind));
            }
        }
    }
}
