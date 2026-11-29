using System;
using TupacAmaru.Core.Hud;
using TupacAmaru.Core.Messages;
using TupacAmaru.Presentation.Config;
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
        private const float ProfessionIconSize = 32f; // legible a 32 px (#39, formato [D] de 07 §6.3.2)
        private const float SupplyHeight = 74f;          // ración, abandono y estados (#30)
        private const float RationBarWidth = 120f;
        private const float RationBarHeight = 12f;
        private const float MarkSize = 10f;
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
            var bar = new Rect(0f, 0f, Screen.width, BarHeight);
            GUI.Box(bar, GUIContent.none);
            GuiBlock.Register(bar);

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
                GuiBlock.Register(detail);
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
            GuiBlock.Register(button);
            if (GUI.Button(button, title))
            {
                _showMessages = !_showMessages;
                _controller.SetMessagesOpen(_showMessages);
            }
            if (!_showMessages) return;

            var panel = new Rect(Screen.width - MessagesPanelWidth - Margin, button.yMax + 4f, MessagesPanelWidth, MessagesPanelHeight);
            GUI.Box(panel, GUIContent.none);
            GuiBlock.Register(panel);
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
            float height = UnitPanelHeight + (s.HasUnit && s.HasSupply ? SupplyHeight : 0f);
            var panel = new Rect(
                Screen.width * 0.5f - OrdersPanelHalfWidth - UnitPanelWidth - 2f * Margin, Screen.height - height - Margin,
                UnitPanelWidth, height);
            GUI.Box(panel, GUIContent.none);
            GuiBlock.Register(panel);

            if (!s.HasUnit)
            {
                GUI.Label(new Rect(panel.x + 8f, panel.y + 8f, panel.width - 16f, 24f), s.NoSelectionText, _label);
                return;
            }

            GUI.Label(new Rect(panel.x + 8f, panel.y + 6f, panel.width - 16f, 22f), s.UnitName, _title);
            GUI.Label(new Rect(panel.x + 8f, panel.y + 26f, panel.width - 16f, 20f), s.UnitFaction, _label);
            if (s.ProfessionIcon != null) DrawSprite(new Rect(panel.xMax - 8f - ProfessionIconSize, panel.y + 6f, ProfessionIconSize, ProfessionIconSize), s.ProfessionIcon);
            float y = panel.y + 50f;
            foreach (string line in s.UnitLines)
            {
                GUI.Label(new Rect(panel.x + 8f, y, panel.width - 16f, 18f), line, _label);
                y += 16f;
            }
            if (s.HasSupply) DrawSupply(s, panel.x + 8f, panel.y + UnitPanelHeight - 4f, panel.width - 16f);
        }

        // Icono de la profesión (#39): el sprite puede ser parte de un atlas, así que se dibuja solo su rectángulo.
        private static void DrawSprite(Rect area, Sprite sprite)
        {
            Texture2D texture = sprite.texture;
            if (texture == null) return;
            Rect r = sprite.textureRect;
            var uv = new Rect(r.x / texture.width, r.y / texture.height, r.width / texture.width, r.height / texture.height);
            GUI.DrawTextureWithTexCoords(area, texture, uv, true);
        }

        // Ración, abandono y estados (13 §4, #30): la barra mide la carga y su color dice el margen; junto al color van los turnos («3 t»,
        // con tooltip) y el texto del estado (no solo color). El abandono son marcas 0–límite pegadas a la barra, con ⚑ un turno antes.
        private void DrawSupply(HudSnapshot s, float x, float y, float width)
        {
            RationBarSettings colors = _controller.RationBar;
            GUI.Label(new Rect(x, y, width, 18f), s.RationText, _label);

            var bar = new Rect(x, y + 20f, RationBarWidth, RationBarHeight);
            DrawRect(bar, colors.Background);
            if (s.RationBand == RationBand.Empty) DrawBorder(bar, colors.EmptyBorder, 2f);
            else DrawRect(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(s.RationFill), bar.height), colors.ColorOf(s.RationBand));
            GUI.Label(new Rect(bar.xMax + 6f, y + 16f, 50f, 18f), new GUIContent(s.RationTurnsText, s.RationTurnsTooltip), _label);
            GUI.Label(new Rect(bar.xMax + 56f, y + 16f, width - RationBarWidth - 56f, 18f), s.SupplyStateText, _label);

            // Marcas de abandono pegadas a la barra: llenas hasta el abandono actual. Solo si es mayor que 0 (13 §4).
            float markY = y + 36f;
            if (s.Abandonment > 0)
            {
                GUI.Label(new Rect(x, markY, 70f, 16f), s.AbandonmentLabel, _label);
                for (int i = 0; i < s.DesertionLimit; i++)
                {
                    var mark = new Rect(x + 72f + i * (MarkSize + 3f), markY + 3f, MarkSize, MarkSize);
                    if (i < s.Abandonment) DrawRect(mark, colors.EmptyBorder);
                    else DrawBorder(mark, colors.EmptyBorder, 1f);
                }
                if (s.AbandonmentWarning)
                    GUI.Label(new Rect(x + 76f + s.DesertionLimit * (MarkSize + 3f), markY, 20f, 16f), "⚑", _label);
            }

            if (s.Statuses.Count > 0)
                GUI.Label(new Rect(x, markY + 18f, width, 16f), string.Join(" · ", s.Statuses), _label);
        }

        private static void DrawRect(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private static void DrawBorder(Rect rect, Color color, float thickness)
        {
            DrawRect(new Rect(rect.x, rect.y, rect.width, thickness), color);
            DrawRect(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), color);
            DrawRect(new Rect(rect.x, rect.y, thickness, rect.height), color);
            DrawRect(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), color);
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
