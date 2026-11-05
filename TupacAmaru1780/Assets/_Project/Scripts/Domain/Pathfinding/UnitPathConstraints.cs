using System;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Units;
using TupacAmaru.Domain.Vision;

namespace TupacAmaru.Domain.Pathfinding
{
    /// <summary>
    /// La regla de una unidad por casilla (I23) para el buscador de rutas (11_TDD §5.6): un enemigo que el bando ve es
    /// intransitable, un aliado se atraviesa pero no se termina en su casilla. Un enemigo que el bando no ve cuenta como
    /// casilla libre: la previsualización solo usa lo visible y no filtra información. Al ejecutar, <c>CommandExecutor</c>
    /// detiene a la unidad antes de ese enemigo (parada por emboscada, decisión 26-10).
    /// </summary>
    public sealed class UnitPathConstraints : IPathConstraints
    {
        private readonly UnitRoster _roster;
        private readonly Unit _mover;
        private readonly IVisibilityQuery _visibility;

        public UnitPathConstraints(UnitRoster roster, Unit mover, IVisibilityQuery visibility)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _visibility = visibility ?? throw new ArgumentNullException(nameof(visibility));
        }

        public bool CanEnter(HexCoord coord) => !HasVisibleEnemy(coord);

        public bool CanEndAt(HexCoord coord) => !_roster.TryGetAt(coord, out Unit occupant) || IsUnseenEnemy(occupant) || occupant == _mover;

        private bool HasVisibleEnemy(HexCoord coord) =>
            _roster.TryGetAt(coord, out Unit occupant) && occupant.Side != _mover.Side && _visibility.IsVisibleTo(_mover.Side, coord);

        private bool IsUnseenEnemy(Unit occupant) =>
            occupant.Side != _mover.Side && !_visibility.IsVisibleTo(_mover.Side, occupant.Position);
    }
}
