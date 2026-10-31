using System;
using TupacAmaru.Core.Messages;
using TupacAmaru.Presentation.Controllers;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// HUD provisional (US-11; 13_Wireframes §3, §4 y §7), con el patrón de <c>EndTurnView</c> y <c>CommandPanelView</c>: IMGUI hasta que el
    /// Design Master entregue ART-UI* sobre el mismo <see cref="HudController"/>. Dibuja <see cref="HudSnapshot"/> tal cual, sin calcular
    /// nada: <b>Z1</b> arriba (los 5 recursos con «—» y «Turno n / 60» con el tooltip de fase; pulsar el turno abre el detalle de
    /// calendario), <b>Z5a</b> arriba a la derecha (botón «Mensajes» con los no leídos y el panel, del más reciente al más antiguo) y
    /// <b>Z4</b> abajo en el centro, a la izquierda del panel de órdenes (la unidad seleccionada). Z5b es <c>EndTurnView</c>.
    /// </summary>
    public sealed class HudView : MonoBehaviour
    {
        private const float BarHeight = 30f;
        private const float Margin = 10f;
        private const float ResourceWidth = 96f;
        private const float TurnWidth = 190f;
        private const float MessagesButtonWidth = 190f;
        private const float MessagesPanelWidth = 340f;
        private const float MessagesPanelHeight = 260f;
        private const float DetailHeight = 52f;
        private const float UnitPanelWidth = 280f;
        private const float UnitPanelHeight = 150f;
        private const float OrdersPanelHalfWidth = 128f; // mitad del panel de órdenes (CommandPanelView) más su margen

        private static readonly Color WarningColor = new Color(1f, 0.82f, 0.35f);

        private HudController _controller;
        private bool _showDetail;
        private bool _showMessages;
        private Vector2 _scroll;
        private GUIStyle _label;
        private GUIStyle _wrapped;
        private GUIStyle _title;

        public void Configure(HudController controller)
        {
            _controller = controller != null ? controller : throw new ArgumentNullException(nameof(controller));
        }

        private void OnGUI()
        {
            if (_controller == null) return;

            EnsureStyles();
            HudSnapshot s = _controller.Snapshot;
            DrawTopBar(s);
            DrawMessages(s);
            DrawUnit(s);
            if (!string.IsNullOrEmpty(GUI.tooltip))
                GUI.Box(new Rect(Margin, BarHeight + 4f, Mathf.Min(Screen.width - 2f * Margin, 420f), 24f), GUI.tooltip, _label);
        }

        // Z1: recursos a la izquierda y turno a la derecha. El tooltip de cada uno se dibuja debajo de la barra.
        private void DrawTopBar(HudSnapshot s)
        {
            GUI.Box(new Rect(0f, 0f, Screen.width, BarHeight), GUIContent.none);

            float x = Margin;
            foreach (HudSnapshot.ResourceEntry resource in s.Resources)
            {
                GUI.Label(new Rect(x, 4f, ResourceWidth, BarHeight - 6f), new GUIContent(resource.Label, resource.Tooltip), _label);
                x += ResourceWidth;
            }

            if (!s.HasTurn) return;

            var turn = new Rect(Screen.width - TurnWidth - Margin, 2f, TurnWidth, BarHeight - 4f);
            if (GUI.Button(turn, new GUIContent(s.TurnText, s.TurnTooltip))) _showDetail = !_showDetail;

            if (_showDetail)
            {
                var detail = new Rect(turn.x - 40f, BarHeight + 4f, TurnWidth + 40f, DetailHeight);
                GUI.Box(detail, GUIContent.none);
                GUI.Label(new Rect(detail.x + 6f, detail.y + 4f, detail.width - 12f, 20f), s.DetailText, _title);
                GUI.Label(new Rect(detail.x + 6f, detail.y + 26f, detail.width - 12f, 22f), s.NextMilestoneText, _label);
            }
        }

        // Z5a: botón con los no leídos y, abierto, la lista del más reciente al más antiguo.
        private void DrawMessages(HudSnapshot s)
        {
            float top = BarHeight + (_showDetail ? DetailHeight + 8f : 4f);
            var button = new Rect(Screen.width - MessagesButtonWidth - Margin, top, MessagesButtonWidth, 26f);
            string title = s.Unread > 0 ? $"{s.MessagesTitle} ({s.Unread})" : s.MessagesTitle;
            if (GUI.Button(button, title))
            {
                _showMessages = !_showMessages;
                _controller.SetMessagesOpen(_showMessages);
            }
            if (!_showMessages) return;

            var panel = new Rect(Screen.width - MessagesPanelWidth - Margin, button.yMax + 4f, MessagesPanelWidth, MessagesPanelHeight);
            GUI.Box(panel, GUIContent.none);
            if (s.Messages.Count == 0)
            {
                GUI.Label(new Rect(panel.x + 8f, panel.y + 6f, panel.width - 16f, 24f), s.NoMessagesText, _label);
                return;
            }

            float lineHeight = 0f;
            foreach (HudSnapshot.MessageEntry message in s.Messages)
                lineHeight += _wrapped.CalcHeight(new GUIContent($"T{message.Turn} · {message.Text}"), panel.width - 40f) + 6f;

            var content = new Rect(0f, 0f, panel.width - 24f, lineHeight);
            _scroll = GUI.BeginScrollView(new Rect(panel.x + 4f, panel.y + 4f, panel.width - 8f, panel.height - 8f), _scroll, content);
            float y = 0f;
            Color previous = GUI.color;
            foreach (HudSnapshot.MessageEntry message in s.Messages)
            {
                var text = new GUIContent($"T{message.Turn} · {message.Text}");
                float height = _wrapped.CalcHeight(text, content.width - 8f);
                GUI.color = message.Kind == MessageKind.Warning ? WarningColor : previous;
                GUI.Label(new Rect(4f, y, content.width - 8f, height), text, _wrapped);
                y += height + 6f;
            }
            GUI.color = previous;
            GUI.EndScrollView();
        }

        // Z4: la unidad seleccionada. Sin selección, el aviso breve (13 §3).
        private void DrawUnit(HudSnapshot s)
        {
            var panel = new Rect(
                Screen.width * 0.5f - OrdersPanelHalfWidth - UnitPanelWidth - 2f * Margin, Screen.height - UnitPanelHeight - Margin,
                UnitPanelWidth, UnitPanelHeight);
            GUI.Box(panel, GUIContent.none);

            if (!s.HasUnit)
            {
                GUI.Label(new Rect(panel.x + 8f, panel.y + 8f, panel.width - 16f, 24f), s.NoSelectionText, _label);
                return;
            }

            GUI.Label(new Rect(panel.x + 8f, panel.y + 6f, panel.width - 16f, 22f), s.UnitName, _title);
            GUI.Label(new Rect(panel.x + 8f, panel.y + 26f, panel.width - 16f, 20f), s.UnitFaction, _label);
            float y = panel.y + 50f;
            foreach (string line in s.UnitLines)
            {
                GUI.Label(new Rect(panel.x + 8f, y, panel.width - 16f, 18f), line, _label);
                y += 16f;
            }
        }

        private void EnsureStyles()
        {
            if (_label != null) return;

            _label = new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.MiddleLeft };
            _wrapped = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true, alignment = TextAnchor.UpperLeft };
            _title = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        }
    }
}
