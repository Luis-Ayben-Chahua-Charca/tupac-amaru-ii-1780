using System;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TupacAmaru.Presentation.Controllers
{
    /// <summary>
    /// Entrada del puntero sobre el mapa: convierte la posición del ratón en un rayo, pregunta a
    /// <see cref="IHexPicker"/> qué casilla toca y avisa con eventos de C# de Presentación. No son
    /// <c>DomainEvent</c> (la entrada del jugador no es un hecho del dominio) y no ejecutan órdenes:
    /// solo entregan la coordenada; las órdenes pasan por <c>GetAvailableActions</c> o por los comandos.
    /// Ver 11_TDD §6.20.
    /// </summary>
    public sealed class HexPointerInput : MonoBehaviour
    {
        private IHexPicker _tilePicker;
        private IHexPicker _picker;
        private UnityEngine.Camera _camera;
        private HexCoord? _hovered;

        /// <summary>La casilla bajo el puntero cambió (<c>null</c> = ninguna). US-05 lo usa para previsualizar la ruta.</summary>
        public event Action<HexCoord?> HexHovered;

        /// <summary>Se pulsó un botón sobre una casilla. El botón derecho lo usa US-30 para la acción por defecto.</summary>
        public event Action<HexCoord, PointerButton> HexClicked;

        public HexCoord? Hovered => _hovered;

        /// <summary>Configura el picking con el mapa cargado, la rejilla y las alturas de relieve.</summary>
        public void Configure(MapGrid grid, HexLayout layout, ReliefHeights heights, UnityEngine.Camera camera)
        {
            var tops = new ReliefTopHeights(
                heights.TopOf(Relief.Flat), heights.TopOf(Relief.Hill), heights.TopOf(Relief.Mountain));
            Configure(new HexPicker(layout, grid, tops), camera);
        }

        public void Configure(IHexPicker picker, UnityEngine.Camera camera)
        {
            _tilePicker = picker ?? throw new ArgumentNullException(nameof(picker));
            _picker = _tilePicker;
            _camera = camera != null ? camera : throw new ArgumentNullException(nameof(camera));
        }

        /// <summary>
        /// Prueba primero los límites de las unidades y después la casilla (nota del 24-10, TC-MOV-16). Se puede llamar de nuevo
        /// con otra fuente; siempre envuelve al picker de casillas configurado, no a sí mismo.
        /// </summary>
        public void UseUnitPicking(IUnitBoundsSource units)
        {
            if (_tilePicker == null) throw new InvalidOperationException("Configura el picking de casillas antes de agregar el de unidades.");
            _picker = new UnitFirstHexPicker(_tilePicker, units ?? throw new ArgumentNullException(nameof(units)));
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (_picker == null || mouse == null) return;

            Vector2 position = mouse.position.ReadValue();
            // Sobre un panel de la interfaz el clic es del panel: el mapa no lo recibe ni resalta la casilla de debajo (#30).
            if (ScreenBlockers.Shared.Contains(Time.frameCount, position.x, Screen.height - position.y))
            {
                ClearHover();
                return;
            }

            UpdateHover(position);
            if (!_hovered.HasValue) return;

            if (mouse.leftButton.wasPressedThisFrame) HexClicked?.Invoke(_hovered.Value, PointerButton.Left);
            if (mouse.rightButton.wasPressedThisFrame) HexClicked?.Invoke(_hovered.Value, PointerButton.Right);
            if (mouse.middleButton.wasPressedThisFrame) HexClicked?.Invoke(_hovered.Value, PointerButton.Middle);
        }

        private void ClearHover()
        {
            if (!_hovered.HasValue) return;
            _hovered = null;
            HexHovered?.Invoke(null);
        }

        private void UpdateHover(Vector2 screenPosition)
        {
            Ray ray = _camera.ScreenPointToRay(screenPosition);
            HexCoord? picked = _picker.TryPick(
                new Ray3(ray.origin.x, ray.origin.y, ray.origin.z, ray.direction.x, ray.direction.y, ray.direction.z));

            // Comparación explícita: Nullable.Equals(object) haría boxing en cada frame.
            bool unchanged = picked.HasValue == _hovered.HasValue && (!picked.HasValue || picked.Value == _hovered.Value);
            if (unchanged) return;
            _hovered = picked;
            HexHovered?.Invoke(_hovered);
        }
    }
}
