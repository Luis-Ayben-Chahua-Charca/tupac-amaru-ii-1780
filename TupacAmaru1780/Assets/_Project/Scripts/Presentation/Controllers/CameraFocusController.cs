using System;
using TupacAmaru.Core.Selection;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Units;
using TupacAmaru.Presentation.Views;
using UnityEngine;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// Centra la cámara en la unidad que eligió <c>Tab</c> (o «Revisar» del aviso de fin de turno) para ver qué unidad falta por ordenar
    /// (TC-CAM-07; 01_GDD §18). Escucha <see cref="SelectionState.NextUnitSelected"/>, que un clic sobre una unidad no dispara, así que
    /// seleccionar con el ratón no mueve la cámara. El foco no sale de los límites del mapa: una unidad en la esquina deja la cámara en el
    /// borde (lo hace <c>RtsCameraModel.FocusOn</c>). El salto es instantáneo; un movimiento suave queda para después del curso.
    /// </summary>
    public sealed class CameraFocusController : MonoBehaviour
    {
        [SerializeField] private RtsCameraController _camera;

        private SelectionState _selection;
        private UnitRoster _roster;
        private MapView _map;

        public void Configure(SelectionState selection, UnitRoster roster, MapView map)
        {
            Unsubscribe();
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _map = map != null ? map : throw new ArgumentNullException(nameof(map));
            if (isActiveAndEnabled) Subscribe();
        }

        private void OnEnable()
        {
            if (_selection != null) Subscribe();
        }

        private void OnDisable() => Unsubscribe();

        private void Subscribe() => _selection.NextUnitSelected += OnNextUnitSelected;

        private void Unsubscribe()
        {
            if (_selection != null) _selection.NextUnitSelected -= OnNextUnitSelected;
        }

        private void OnNextUnitSelected(UnitId id)
        {
            if (_camera == null || _map == null || _map.Map == null || !_roster.TryGet(id, out Unit unit)) return;

            Vector3 point = _map.GetSurfacePoint(unit.Position);
            _camera.FocusOn(point.x, point.z);
        }
    }
}
