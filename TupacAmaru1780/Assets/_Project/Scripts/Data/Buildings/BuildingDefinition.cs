using System;
using System.Collections.Generic;
using TupacAmaru.Data.Common;
using TupacAmaru.Data.Map;
using TupacAmaru.Domain.Buildings;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using UnityEngine;

namespace TupacAmaru.Data.Buildings
{
    /// <summary>
    /// Edificio como ScriptableObject: dónde se puede colocar (US-12; 03_Balance §7.8) y su lista de habilidades (US-14, #31;
    /// 11_TDD §6.8). Los terrenos se eligen arrastrando los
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

        [Tooltip("Qué permite hacer (11 §6.8). Vacía para la iglesia y la base de mando. Fabrication usa Slots y TurnPenalty; Extraction, MaxLots.")]
        [SerializeField] private BuildingAbilityEntry[] _abilities = new BuildingAbilityEntry[0];

        [Header("Forrajeo (03_Balance §7.3, #30)")]
        [Tooltip("Reemplaza el forrajeo del terreno: solo chacra y corral.")]
        [SerializeField] private bool _overridesForage;

        [Tooltip("Comida para un trabajador: chacra 3, corral 3 (la profesión ×1,5 y el armado × armedForageFactor). Múltiplo de 0,25.")]
        [SerializeField] private float _forageWorker;

        [Tooltip("Prefab del edificio (PF_Bld_<id>_NN, Visual a 0,24). TileView lo pone en anchor_center mirando a +Z (#49). " +
                 "La chacra trae anchor_crop_01…NN para las plantas del cultivo.")]
        [SerializeField] private GameObject _visualPrefab;

        public string Id => _id;

        /// <summary>Prefab visual del edificio en el mapa, o <c>null</c> si todavía no tiene (#49).</summary>
        public GameObject VisualPrefab => _visualPrefab;

        /// <summary>
        /// Reglas inmutables del Dominio (11_TDD §4.2): colocación y habilidades. Falla con el nombre del asset si algún terreno está
        /// sin asignar, si una habilidad se repite o si a Fabricar o Desmantelar les faltan sus parámetros.
        /// </summary>
        public BuildingRules ToRules()
        {
            var terrainIds = new List<string>(_terrains.Length);
            foreach (TerrainDefinition terrain in _terrains)
            {
                if (terrain == null)
                    throw new InvalidOperationException($"El edificio '{name}' tiene un terreno sin asignar.");
                terrainIds.Add(terrain.Id);
            }
            var abilities = new List<BuildingAbility>(_abilities.Length);
            foreach (BuildingAbilityEntry entry in _abilities)
            {
                try { abilities.Add(entry.ToAbility(name)); }
                catch (ArgumentException exception)
                {
                    throw new InvalidOperationException($"El edificio '{name}', habilidad {entry.Kind}: {exception.Message}", exception);
                }
            }
            try
            {
                return new BuildingRules(
                    _id, terrainIds, _allowedReliefs, _requiresWorkKind ? _requiredWorkKind : (WorkKind?)null, abilities,
                    _overridesForage ? FixedConversion.FromFloat(_forageWorker, name + ".forageWorker") : (Fixed4?)null);
            }
            catch (ArgumentException exception)
            {
                throw new InvalidOperationException($"El edificio '{name}': {exception.Message}", exception);
            }
        }
    }
}
