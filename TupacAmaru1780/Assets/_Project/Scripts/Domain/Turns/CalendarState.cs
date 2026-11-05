using System;
using System.Collections.Generic;

namespace TupacAmaru.Domain.Turns
{
    /// <summary>
    /// Qué hitos y avisos del calendario ya se dispararon (11_TDD §6.2). Es lo que garantiza que cada hito se dispara exactamente una vez
    /// (I4), aunque se repita el paso 1a del mismo turno o se salten turnos en depuración (TC-TURN-07). Parte del estado de la partida.
    /// </summary>
    public sealed class CalendarState
    {
        private readonly HashSet<string> _firedMilestones = new HashSet<string>();
        private readonly HashSet<string> _shownWarnings = new HashSet<string>();

        /// <summary>Cuántos hitos se dispararon.</summary>
        public int FiredMilestoneCount => _firedMilestones.Count;

        public bool IsMilestoneFired(string id) => _firedMilestones.Contains(id ?? string.Empty);

        /// <summary>Marca el hito como disparado; falso si ya lo estaba.</summary>
        public bool TryMarkMilestoneFired(string id) => _firedMilestones.Add(Require(id));

        /// <summary>Marca el aviso del hito en ese turno como mostrado; falso si ya lo estaba.</summary>
        public bool TryMarkWarningShown(string id, int turn) => _shownWarnings.Add($"{Require(id)}@{turn}");

        private static string Require(string id)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("Falta el id del hito.", nameof(id));
            return id;
        }
    }
}
