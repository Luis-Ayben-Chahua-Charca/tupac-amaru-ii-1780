using System;
using System.Collections.Generic;
using TupacAmaru.Data.Map;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using UnityEngine;

namespace TupacAmaru.Data.Buildings
{
    /// <summary>
    /// Edificio como ScriptableObject (mínimo de US-12): dónde se puede colocar. Los valores salen de
    /// 03_Balance §7.8 (Chacra, Corral, Tambo y edificios de asentamiento). Los terrenos se eligen arrastrando los
    /// <see cref="TerrainDefinition"/> y los relieves con un desplegable; costos, ranuras y habilidades llegan con su
    /// historia (S3). Ver 11_Arquitectura_Tecnica_TDD §4.1 y §5.5.
    /// </summary>
    [CreateAssetMenu(fileName = "BuildingDefinition", menuName = "Tupac Amaru/Building Definition")]
    public sealed class BuildingDefinition : ScriptableObject
    {
        [SerializeField] private string _id;

        [Tooltip("Terrenos donde se puede colocar: arrastra los TerrainDefinition (valle, pradera, puna, ciudad…).")]
        [SerializeField] private TerrainDefinition[] _terrains = new TerrainDefinition[0];

        [Tooltip("Relieves donde se puede colocar.")]
        [SerializeField] private Relief[] _allowedReliefs = new Relief[0];

        [Tooltip("Marcar si la casilla debe tener un recurso de una clase de trabajo (Chacra: Cosecha; Corral: Rebaño).")]
        [SerializeField] private bool _requiresWorkKind;

        [SerializeField] private WorkKind _requiredWorkKind;

        public string Id => _id;

        /// <summary>Reglas inmutables de colocación del Dominio (11_TDD §4.2); falla si algún terreno está sin asignar.</summary>
        public BuildingRules ToRules()
        {
            var terrainIds = new List<string>(_terrains.Length);
            foreach (TerrainDefinition terrain in _terrains)
            {
                if (terrain == null)
                    throw new InvalidOperationException($"El edificio '{name}' tiene un terreno sin asignar.");
                terrainIds.Add(terrain.Id);
            }
            return new BuildingRules(_id, terrainIds, _allowedReliefs, _requiresWorkKind ? _requiredWorkKind : (WorkKind?)null);
        }
    }
}
