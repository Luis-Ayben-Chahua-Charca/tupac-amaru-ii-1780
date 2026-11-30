using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// PV que la vista usa para contar las figuras de una unidad como grupo (#179, Q1). Hoy el Dominio solo tiene los PV máximos
    /// (<see cref="Unit.Hp"/>): la fuente devuelve el máximo y la unidad se ve completa. Cuando #58 traiga el daño, esta clase leerá los PV
    /// actuales sin cambiar la vista. <see cref="SetOverride"/> es solo de vista, para el panel F9 del sandbox: nunca cambia la partida.
    /// </summary>
    public sealed class UnitHealthSource
    {
        private readonly UnitRoster _roster;
        private readonly Dictionary<UnitId, int> _overrides = new Dictionary<UnitId, int>();

        public UnitHealthSource(UnitRoster roster)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
        }

        /// <summary>PV actuales y máximos de la unidad; falso si no está en el roster o no tiene PV máximos.</summary>
        public bool TryGet(UnitId id, out int hp, out int maxHp)
        {
            hp = 0;
            maxHp = 0;
            if (!_roster.TryGet(id, out Unit unit) || unit.Hp <= 0) return false;
            maxHp = unit.Hp;
            hp = _overrides.TryGetValue(id, out int forced) ? Math.Max(0, Math.Min(forced, maxHp)) : maxHp;
            return true;
        }

        /// <summary>Solo vista (F9): fuerza los PV que se muestran; <c>null</c> vuelve a los de la unidad.</summary>
        public void SetOverride(UnitId id, int? hp)
        {
            if (hp.HasValue) _overrides[id] = hp.Value;
            else _overrides.Remove(id);
        }
    }
}
