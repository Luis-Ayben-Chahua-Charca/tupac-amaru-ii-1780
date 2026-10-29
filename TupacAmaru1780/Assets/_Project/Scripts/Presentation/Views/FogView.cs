using System;
using TupacAmaru.Core.Events;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.State;
using TupacAmaru.Domain.Vision;
using TupacAmaru.Presentation.Config;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Pinta la niebla del bando del jugador (US-06; 07 §5.4): al empezar aplica el estado de cada casilla y después escucha
    /// <see cref="VisibilityChanged"/> y actualiza solo las casillas que cambiaron (11_TDD §11). Solo lee el estado de la niebla
    /// y escucha eventos; nunca modifica la partida. El bando es un parámetro (<c>playerFaction</c>), no un valor fijo.
    /// El tinte lo escribe <see cref="TileView"/> (único escritor del <c>MaterialPropertyBlock</c>).
    /// </summary>
    public sealed class FogView : MonoBehaviour
    {
        private MapView _map;
        private VisibilityMap _visibility;
        private Faction _player;
        private FogVisualSettings _settings;
        private IDisposable _subscription;

        public void Configure(MapView map, VisibilityMap visibility, Faction playerFaction, EventBus bus, FogVisualSettings settings)
        {
            if (bus == null) throw new ArgumentNullException(nameof(bus));
            _map = map != null ? map : throw new ArgumentNullException(nameof(map));
            _visibility = visibility ?? throw new ArgumentNullException(nameof(visibility));
            _settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));
            _player = playerFaction;

            _subscription?.Dispose();
            foreach (Tile tile in map.Map.Grid.Tiles) Apply(tile.Coord);
            _subscription = bus.Subscribe<VisibilityChanged>(OnVisibilityChanged);
        }

        private void OnVisibilityChanged(VisibilityChanged changed)
        {
            if (changed.Faction != _player) return;
            for (int i = 0; i < changed.Changed.Count; i++) Apply(changed.Changed[i]);
        }

        private void Apply(HexCoord coord) => _map.SetFog(coord, _visibility.StateOf(coord), _settings);

        private void OnDestroy() => _subscription?.Dispose();
    }
}
