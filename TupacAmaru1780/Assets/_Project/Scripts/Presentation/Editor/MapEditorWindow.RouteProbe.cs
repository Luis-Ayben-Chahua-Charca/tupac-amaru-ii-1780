using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Map;
using TupacAmaru.Domain.Pathfinding;
using UnityEditor;
using UnityEngine;

namespace TupacAmaru.Presentation.EditorTools
{
    /// <summary>
    /// «Prueba de recorrido» (TC-MAP-14, US-05): mide cuántos turnos de marcha cuesta ir del pueblo de origen a la Plaza de Armas
    /// del de destino (<see cref="RouteEndpoints"/>) con cada movimiento de <c>MapEditorSettings</c> (2 y 3). Usa el mismo
    /// <c>MovementCost</c> del juego (<c>GameBalanceConfig</c>) y <see cref="RouteProbe"/>, y compara con el objetivo de turnos
    /// de los ajustes (7–10 en <c>03_Balance</c>/<c>02_LDD</c> §6.3). Solo informa: ajustar mapa o movimiento es decisión de
    /// diseño. La medición oficial la hace el Planificador con el mapa de D-04.
    /// </summary>
    public sealed partial class MapEditorWindow
    {
        private readonly List<string> _probeLines = new List<string>();

        private void DrawRouteProbe()
        {
            if (GUILayout.Button("Prueba de recorrido")) RunRouteProbe();
            foreach (string line in _probeLines) EditorGUILayout.LabelField(line, EditorStyles.wordWrappedLabel);
        }

        private void RunRouteProbe()
        {
            _probeLines.Clear();
            try
            {
                MapEditorContext context = _settings.BuildContext();
                MovementCost cost = _settings.BuildMovementCost();
                MapData data = MapLoader.Load(CurrentSpec(), context.ResourceRules);
                RouteEndpoints.Resolve(
                    data, new SettlementId(_settings.ProbeFrom), new SettlementId(_settings.ProbeTo), out HexCoord start, out HexCoord goal);

                int[] movements = _settings.ProbeMovements;
                if (movements.Length == 0)
                {
                    _probeLines.Add("MapEditorSettings no tiene movimientos para la prueba (p. ej. 2 y 3).");
                    return;
                }

                var probe = new RouteProbe(data.Grid, cost);
                _probeLines.Add($"{_settings.ProbeFrom} → {_settings.ProbeTo}: de {Describe(start)} a {Describe(goal)}.");
                foreach (int movement in movements)
                    _probeLines.Add(Measure(probe, start, goal, movement));
            }
            catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException)
            {
                _probeLines.Add("No se pudo medir el recorrido: " + exception.Message);
            }
        }

        private string Measure(RouteProbe probe, HexCoord start, HexCoord goal, int movement)
        {
            RouteProbeResult result = probe.Measure(start, goal, Fixed4.FromUnits(movement));
            if (!result.Found) return $"Movimiento {movement}: no hay ruta (o no se puede avanzar con ese movimiento).";

            string verdict = Verdict(result.Turns);
            return $"Movimiento {movement}: {result.Turns} turno(s), costo total {result.TotalCost}{verdict}";
        }

        // El objetivo (TC-MAP-14: 7–10 turnos) es dato de MapEditorSettings; sin él solo se informan los turnos.
        private string Verdict(int turns)
        {
            int min = _settings.ProbeMinTurns;
            int max = _settings.ProbeMaxTurns;
            if (min <= 0 || max < min) return ".";
            if (turns < min) return $" — por debajo del objetivo ({min}–{max}).";
            return turns > max ? $" — por encima del objetivo ({min}–{max})." : $" — dentro del objetivo ({min}–{max}).";
        }

        private static string Describe(HexCoord coord)
        {
            OffsetCoord offset = OffsetCoord.FromHex(coord);
            return $"({offset.Col}, {offset.Row})";
        }
    }
}
