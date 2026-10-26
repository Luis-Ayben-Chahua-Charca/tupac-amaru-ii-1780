using System.Collections.Generic;
using UnityEngine;

namespace TupacAmaru.Presentation.Sandbox
{
    /// <summary>
    /// Prueba de rendimiento (solo Sandbox, adelanto parcial de TC-3D-05): al entrar en Play coloca N
    /// copias de una unidad en cuadrícula y muestra en pantalla los triángulos de las unidades y los FPS.
    /// Las copias solo existen en Play: no ensucian la escena. No usa lógica de juego.
    /// </summary>
    public sealed class UnitCrowdTest : MonoBehaviour
    {
        [Header("Unidades (arrastra el FBX o el prefab del comunero)")]
        [SerializeField] private GameObject _prefabA;
        [Tooltip("Opcional: segunda variante (p. ej. el chullo). Se alterna con la primera.")]
        [SerializeField] private GameObject _prefabB;

        [Header("Cuadrícula")]
        [SerializeField, Range(1, 200)] private int _count = 30;
        [SerializeField, Range(1, 20)] private int _columns = 6;
        [Tooltip("Separación entre unidades (m). Una casilla mide ~1,73 m entre lados.")]
        [SerializeField] private float _spacing = 1.8f;

        [Header("Poncho")]
        [Tooltip("Activa el hijo «poncho» en una de cada dos unidades (peor caso mezclado).")]
        [SerializeField] private bool _ponchoInAlternateUnits = true;

        private readonly List<GameObject> _spawned = new List<GameObject>();
        private int _unitTriangles;
        private float _smoothedDelta;
        private float _minFps = float.MaxValue;
        private int _framesSinceReset;

        private void Start() => Spawn();

        private void OnDestroy() => Clear();

        private void Spawn()
        {
            Clear();
            if (_prefabA == null)
            {
                Debug.LogWarning("UnitCrowdTest necesita al menos «Prefab A».", this);
                return;
            }

            int columns = Mathf.Max(1, _columns);
            for (int i = 0; i < _count; i++)
            {
                GameObject source = (_prefabB != null && i % 2 == 1) ? _prefabB : _prefabA;
                Vector3 offset = new Vector3((i % columns) * _spacing, 0f, (i / columns) * _spacing);
                GameObject unit = Instantiate(source, transform.position + offset, transform.rotation, transform);
                unit.name = $"{source.name}_{i:00}";
                SetPoncho(unit, _ponchoInAlternateUnits && i % 2 == 0);
                _spawned.Add(unit);
            }

            _unitTriangles = CountTriangles();
            _framesSinceReset = 0;
            _minFps = float.MaxValue;
        }

        private void Clear()
        {
            foreach (GameObject unit in _spawned)
            {
                if (unit != null)
                {
                    Destroy(unit);
                }
            }

            _spawned.Clear();
        }

        private static void SetPoncho(GameObject unit, bool active)
        {
            foreach (Transform child in unit.GetComponentsInChildren<Transform>(true))
            {
                if (child.name.ToLowerInvariant().Contains("poncho"))
                {
                    child.gameObject.SetActive(active);
                }
            }
        }

        private int CountTriangles()
        {
            int indices = 0;
            foreach (GameObject unit in _spawned)
            {
                foreach (SkinnedMeshRenderer smr in unit.GetComponentsInChildren<SkinnedMeshRenderer>(false))
                {
                    Mesh mesh = smr.sharedMesh;
                    if (mesh == null)
                    {
                        continue;
                    }

                    for (int s = 0; s < mesh.subMeshCount; s++)
                    {
                        indices += (int)mesh.GetSubMesh(s).indexCount;
                    }
                }
            }

            return indices / 3;
        }

        private void Update()
        {
            _smoothedDelta = _smoothedDelta <= 0f
                ? Time.unscaledDeltaTime
                : Mathf.Lerp(_smoothedDelta, Time.unscaledDeltaTime, 0.05f);

            // Se ignoran los primeros fotogramas (carga e instanciado) para no falsear el mínimo.
            _framesSinceReset++;
            if (_framesSinceReset > 60 && Time.unscaledDeltaTime > 0f)
            {
                _minFps = Mathf.Min(_minFps, 1f / Time.unscaledDeltaTime);
            }
        }

        private void OnGUI()
        {
            float fps = _smoothedDelta > 0f ? 1f / _smoothedDelta : 0f;
            string min = _minFps == float.MaxValue ? "—" : _minFps.ToString("0");
            GUI.Box(new Rect(10, 10, 360, 70), GUIContent.none);
            GUI.Label(new Rect(18, 14, 350, 22), $"Unidades: {_spawned.Count}   Tris de unidades: {_unitTriangles:N0}");
            GUI.Label(new Rect(18, 36, 350, 22), $"FPS: {fps:0}   (mínimo: {min})");
            GUI.Label(new Rect(18, 56, 350, 22), "Compara con Game → Stats → Tris");
        }
    }
}
