using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Domain.Actions
{
    /// <summary>
    /// Las acciones registradas, en orden fijo (el de registro), y su disponibilidad para una unidad (11_TDD §6.22). Una casilla del panel
    /// sin acción registrada queda vacía: no hay acciones «de relleno». Hoy solo está <see cref="MoveAction"/>; cada historia registra la suya.
    /// </summary>
    public sealed class ActionCatalog
    {
        private readonly List<IUnitAction> _actions = new List<IUnitAction>();
        private readonly Dictionary<UnitActionId, IUnitAction> _byId = new Dictionary<UnitActionId, IUnitAction>();

        public ActionCatalog(IEnumerable<IUnitAction> actions)
        {
            if (actions == null) throw new ArgumentNullException(nameof(actions));

            foreach (IUnitAction action in actions)
            {
                if (action == null) throw new ArgumentException("El catálogo de acciones no admite entradas nulas.", nameof(actions));
                if (_byId.ContainsKey(action.Id))
                    throw new ArgumentException($"La acción '{action.Id}' está registrada dos veces en el catálogo.", nameof(actions));

                _byId.Add(action.Id, action);
                _actions.Add(action);
            }
        }

        /// <summary>El catálogo del juego: las acciones que existen hoy.</summary>
        public static ActionCatalog Default() => new ActionCatalog(new IUnitAction[] { new MoveAction() });

        public IReadOnlyList<IUnitAction> Actions => _actions;

        public bool TryGet(UnitActionId id, out IUnitAction action) => _byId.TryGetValue(id, out action);

        /// <summary>Una entrada por acción registrada, en orden fijo, con su disponibilidad (y la razón si está deshabilitada).</summary>
        public IReadOnlyList<AvailableAction> GetAvailableActions(Unit unit, ActionContext context)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            if (context == null) throw new ArgumentNullException(nameof(context));

            var result = new List<AvailableAction>(_actions.Count);
            foreach (IUnitAction action in _actions)
                result.Add(new AvailableAction(
                    action, action.CanExecute(unit, context), (action as IUnitActionLabel)?.NameKeyFor(unit)));
            return result;
        }
    }
}
