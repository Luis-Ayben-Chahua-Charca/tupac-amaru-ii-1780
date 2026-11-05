using System;
using System.Collections.Generic;
using TupacAmaru.Core.Vision;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Core.Turns
{
    /// <summary>
    /// Paso 1h (Restaurar): rehace la visión de ambos bandos al empezar el turno (11_TDD §5.7). Devuelve el
    /// <see cref="VisibilityChanged"/> de cada bando cuya niebla cambió, en lugar de publicarlo, para que <see cref="TurnRunner"/>
    /// los publique en su sitio, dentro del paso 1h y no antes de <see cref="TurnStarted"/>.
    /// </summary>
    public sealed class VisionRefreshHandler : ITurnStepHandler
    {
        private readonly VisionSystem _vision;

        public VisionRefreshHandler(VisionSystem vision)
        {
            _vision = vision ?? throw new ArgumentNullException(nameof(vision));
        }

        public TurnStep Step => TurnStep.Refresh;

        public void Run(int turn, List<DomainEvent> output)
        {
            foreach (Faction side in (Faction[])Enum.GetValues(typeof(Faction)))
            {
                VisibilityChanged changed = _vision.Rebuild(side, turn);
                if (changed != null) output.Add(changed);
            }
        }
    }
}
