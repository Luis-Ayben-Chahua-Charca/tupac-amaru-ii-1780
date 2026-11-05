using System.Collections.Generic;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Presentation.Config;
using TupacAmaru.Presentation.Layout;
using UnityEngine;

namespace TupacAmaru.Presentation.Views
{
    /// <summary>
    /// Camino de una casilla: una pieza centro más un rayo por bit de <see cref="RoadMask"/>, girado hacia
    /// cada vecina; dos juegos de piezas (sendero y camino real). Si <see cref="GridVisualSettings"/> no trae
    /// prefabs, dibuja piezas greybox por código (respaldo hasta ART-T06). El rayo sube o baja del centro
    /// al borde común (07 §6.1.2); la solución final de la pendiente es de ART-T06. Solo lee datos.
    /// Ver 11_TDD §6.20 (TC-3D-08).
    /// </summary>
    public sealed class RoadView : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private HexLayout _layout;
        private ReliefHeights _heights;
        private GridVisualSettings _settings;
        private MaterialPropertyBlock _block;
        private readonly List<Renderer> _pieces = new List<Renderer>();
        private readonly List<Color> _pieceColors = new List<Color>();
        private Color _fogFactor = Color.white;
        private bool _hasFog;

        public void Initialize(HexLayout layout, ReliefHeights heights, GridVisualSettings settings)
        {
            _layout = layout;
            _heights = heights;
            _settings = settings;
        }

        public void Refresh(Tile tile)
        {
            Clear();
            if (tile.Road == RoadLevel.None) return;

            bool royal = tile.Road == RoadLevel.RoyalRoad;
            float top = _heights.TopOf(tile.Relief);
            Vector3 centerPoint = Vector3.up * (top + _settings.RoadLift); // local a la casilla

            GameObject center = PickVariant(royal ? _settings.RoyalRoadCenters : _settings.TrailCenters, tile.Coord, TileVisualHash.StreamRoadCenter);
            PlacePiece(center, royal, centerPoint, Quaternion.identity, true, 0f);

            float slope = _heights.Edge - top;
            float apothem = _layout.Apothem;
            float length = Mathf.Sqrt(apothem * apothem + slope * slope);
            float pitch = Mathf.Atan2(slope, apothem) * Mathf.Rad2Deg;
            for (int direction = 0; direction < HexDirections.Count; direction++)
            {
                if (!tile.RoadMask.Has(direction)) continue;
                // El rayo se modela desde el centro hacia +X: giro en Y hacia la vecina, luego cabeceo.
                Quaternion rotation = Quaternion.Euler(0f, RoadLayout.RayYawDegrees(direction), 0f) * Quaternion.Euler(0f, 0f, pitch);
                GameObject ray = PickVariant(royal ? _settings.RoyalRoadRays : _settings.TrailRays, tile.Coord, TileVisualHash.StreamRoadRayBase + direction);
                PlacePiece(ray, royal, centerPoint, rotation, false, length);
            }
            ApplyFog();
        }

        /// <summary>Multiplicador de la niebla (US-06; los caminos sí se tiñen, 07 §5.4). Combina con el color de las piezas greybox.</summary>
        public void SetFog(Color factor)
        {
            _fogFactor = factor;
            _hasFog = true;
            ApplyFog();
        }

        private void ApplyFog()
        {
            if (!_hasFog) return;
            if (_block == null) _block = new MaterialPropertyBlock();
            for (int i = 0; i < _pieces.Count; i++)
            {
                if (_pieces[i] == null) continue;
                _pieces[i].GetPropertyBlock(_block);
                _block.SetColor(BaseColorId, _pieceColors[i] * _fogFactor);
                _pieces[i].SetPropertyBlock(_block);
            }
        }

        // Variante determinista por coordenada (mismo mecanismo que ReliefVisualSet); null = greybox.
        private static GameObject PickVariant(GameObject[] variants, HexCoord coord, int stream)
        {
            if (variants == null || variants.Length == 0) return null;
            return variants[TileVisualHash.Pick(coord, variants.Length, stream)];
        }

        private void PlacePiece(GameObject prefab, bool royal, Vector3 position, Quaternion rotation, bool isCenter, float rayLength)
        {
            if (prefab != null)
            {
                GameObject instance = Instantiate(prefab, transform);
                instance.transform.SetLocalPositionAndRotation(position, rotation);
                foreach (Renderer pieceRenderer in instance.GetComponentsInChildren<Renderer>())
                {
                    _pieces.Add(pieceRenderer);
                    _pieceColors.Add(Color.white);
                }
                return;
            }

            float width = royal ? _settings.RoyalRoadWidth : _settings.TrailWidth;
            float thickness = _settings.RoadThickness;
            GameObject piece = GameObject.CreatePrimitive(isCenter ? PrimitiveType.Cylinder : PrimitiveType.Cube);
            Destroy(piece.GetComponent<Collider>());
            piece.name = isCenter ? "road_greybox_centro" : "road_greybox_rayo";

            Transform t = piece.transform;
            t.SetParent(transform, false);
            if (isCenter)
            {
                // El cilindro de Unity mide 2 de alto: la mitad del grosor da el grosor pedido.
                t.SetLocalPositionAndRotation(position, rotation);
                t.localScale = new Vector3(width, thickness * 0.5f, width);
            }
            else
            {
                // La pieza va de 0 a rayLength sobre +X: se centra en la mitad del largo.
                t.SetLocalPositionAndRotation(position + rotation * (Vector3.right * (rayLength * 0.5f)), rotation);
                t.localScale = new Vector3(rayLength, thickness, width);
            }
            Tint(piece.GetComponent<Renderer>(), royal ? _settings.RoyalRoadColor : _settings.TrailColor);
        }

        private void Tint(Renderer pieceRenderer, Color color)
        {
            if (_settings.GreyboxRoadMaterial != null) pieceRenderer.sharedMaterial = _settings.GreyboxRoadMaterial;
            if (_block == null) _block = new MaterialPropertyBlock();
            pieceRenderer.GetPropertyBlock(_block);
            _block.SetColor(BaseColorId, color);
            pieceRenderer.SetPropertyBlock(_block);
            _pieces.Add(pieceRenderer);
            _pieceColors.Add(color);
        }

        private void Clear()
        {
            _pieces.Clear();
            _pieceColors.Clear();
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                // Destroy actúa al final del cuadro: se desprende ya para que no cuente como hijo.
                Transform child = transform.GetChild(i);
                child.SetParent(null);
                Destroy(child.gameObject);
            }
        }
    }
}
