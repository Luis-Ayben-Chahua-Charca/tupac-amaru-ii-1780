using System;
using System.Collections.Generic;
using TupacAmaru.Data.Common;
using TupacAmaru.Data.Economy;
using TupacAmaru.Data.Narrative;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Economy;
using TupacAmaru.Domain.Grid;
using TupacAmaru.Domain.Horses;
using TupacAmaru.Domain.Logistics;
using TupacAmaru.Domain.Pathfinding;
using TupacAmaru.Domain.Turns;
using UnityEngine;

namespace TupacAmaru.Data.Config
{
    /// <summary>
    /// Configuración de balance como ScriptableObject único. Por ahora las reglas de relieve (US-12: por cada relieve,
    /// si admite construir, si admite ríos y cómo afecta al movimiento) y las de movimiento de US-05: caminos,
    /// cobertura, mínimo por casilla, recargo de río y <c>minOneTileMove</c>. Sin valores por defecto en código:
    /// se escriben en el .asset a partir de 03_Balance §6.1 y §6.2 y 07_Biblia_de_Arte §6.1.8.
    /// Ver 11_Arquitectura_Tecnica_TDD §4.1.
    /// </summary>
    [CreateAssetMenu(fileName = "GameBalanceConfig", menuName = "Tupac Amaru/Game Balance Config")]
    public sealed class GameBalanceConfig : ScriptableObject
    {
        /// <summary>Reglas de un relieve tal como se escriben en el Inspector.</summary>
        [Serializable]
        public struct ReliefEntry
        {
            public Relief Relief;

            [Tooltip("Montaña = no: nada se construye en montaña (I16).")]
            public bool AllowsBuilding;

            [Tooltip("Plano sí; colina y montaña no hasta ART-T20 (07 §6.1.8).")]
            public bool AllowsRiver;

            [Tooltip("Sumar al costo del terreno (plano, colina) o reemplazarlo (montaña).")]
            public TupacAmaru.Domain.Config.MoveMode MoveMode;

            [Tooltip("Plano 0, colina 1 (suma) y montaña 3 (fijo). Múltiplo de 0,25.")]
            public float MoveValue;

            [Tooltip("Radio extra de visión desde este relieve: plano 0, colina 1, montaña 2 (03_Balance §6.1).")]
            public int VisionBonus;

            [Tooltip("Tapa la línea de visión a quien está más abajo: solo la montaña (03_Balance §6.3).")]
            public bool BlocksLineOfSight;

            [Tooltip("Quien observa desde aquí ve por encima de lo que bloquea: solo la montaña (03_Balance §6.1).")]
            public bool SeesOverBlockers;

            [Tooltip("Reemplaza el forrajeo del terreno: solo la montaña, con 0 (03_Balance §7.3, #30).")]
            public bool OverridesForage;

            [Tooltip("Forrajeo de trabajador si lo reemplaza: montaña 0. Múltiplo de 0,25.")]
            public float ForageOverride;
        }

        /// <summary>Reglas de movimiento de una cobertura tal como se escriben en el Inspector.</summary>
        [Serializable]
        public struct CoverEntry
        {
            public CoverType Cover;

            [Tooltip("Suma al costo de entrar: ninguna 0, bosque 1 (03_Balance §6.1). Múltiplo de 0,25.")]
            public float MoveCostAdd;

            [Tooltip("Solo bosque: la tala, 2 turnos / Madera 5 del stock de la casilla (03_Balance §7.5, #9). Ninguna: ciclo 0.")]
            public WorkYieldEntry Work;
        }

        /// <summary>Cantidad inicial de un recurso de la reserva tal como se escribe en el Inspector.</summary>
        [Serializable]
        public struct ResourceAmountEntry
        {
            public ResourceType Type;

            [Tooltip("Múltiplo de 0,25 y no negativo.")]
            public float Amount;
        }

        /// <summary>Objeto inicial del Depósito tal como se escribe en el Inspector.</summary>
        [Serializable]
        public struct DepotItemEntry
        {
            [Tooltip("Id del tipo de objeto (el mismo de su definición).")]
            public string ItemId;

            [Tooltip("Cuántos hay; mayor que cero.")]
            public int Quantity;
        }

        [Tooltip("Una entrada por cada relieve: plano, colina y montaña.")]
        [SerializeField] private ReliefEntry[] _reliefs = new ReliefEntry[0];

        [Header("Movimiento (03_Balance §6.1 y §6.2)")]
        [Tooltip("Una entrada por cada cobertura: ninguna y bosque.")]
        [SerializeField] private CoverEntry[] _covers = new CoverEntry[0];

        [Tooltip("Camino real: porcentaje entero del costo (50 = ×0,5).")]
        [SerializeField] private int _royalRoadPercent;

        [Tooltip("Sendero: porcentaje entero del costo (75 = ×0,75).")]
        [SerializeField] private int _trailPercent;

        [Tooltip("Costo mínimo por casilla (0,5). Múltiplo de 0,25 y mayor que cero.")]
        [SerializeField] private float _minMoveCost;

        [Tooltip("Recargo por cruzar una arista con río sin puente (1). Múltiplo de 0,25.")]
        [SerializeField] private float _riverCrossCost;

        [Tooltip("Con el movimiento completo, la unidad puede entrar a una vecina transitable aunque cueste más; gasta todo (decisión 22-10).")]
        [SerializeField] private bool _minOneTileMove;

        [Header("Calendario (03_Balance §3)")]
        [Tooltip("Turnos por fase (L): 20; probar 15. Los hitos se mueven solos al cambiarlo.")]
        [SerializeField] private int _turnsPerPhase;

        [Tooltip("Fases de la partida: 3 (→ 60 turnos con L = 20; 45 con L = 15).")]
        [SerializeField] private int _phaseCount;

        [Header("Reserva inicial (03_Balance §7.4)")]
        [Tooltip("Reserva con la que empieza el bando del jugador: Comida 40, Madera 10, Metal 6, Pólvora 12, Textiles 6. Un recurso sin entrada empieza en 0.")]
        [SerializeField] private ResourceAmountEntry[] _initialReserve = new ResourceAmountEntry[0];

        [Tooltip("Objetos que quedan en el Depósito al empezar (03_Balance §7.4): 3 mosquetes, 4 lanzas, 4 huaracas, 1 montura, 2 alforjas y 1 equipo de explorador.")]
        [SerializeField] private DepotItemEntry[] _initialDepotItems = new DepotItemEntry[0];

        [Header("Edificios (03_Balance §4 y §7.1)")]
        [Tooltip("Equipar y desequipar en el Depósito o a esta distancia en casillas: 1 (03 §4, equipRange).")]
        [SerializeField] private int _equipRange;

        [Tooltip("Abastecerse en el Depósito o a esta distancia en casillas: 1 (03 §7.1, resupplyRange).")]
        [SerializeField] private int _resupplyRange;

        [Tooltip("Cambios de equipo por unidad y por turno: 1 (03 §4, equipChangesPerTurn; cambiar un objeto por otro cuenta como 1).")]
        [SerializeField] private int _equipChangesPerTurn;

        [Header("Fabricación (03_Balance §5 y §7.7)")]
        [Tooltip("Turnos que resta el aura logística de Micaela al fabricar: 1 (03 §5, logisticsCraftTurnReduction; en S3 el aura se simula).")]
        [SerializeField] private int _logisticsCraftTurnReduction;

        [Header("Trabajo en bucle (03_Balance §5 y §7.1, #9)")]
        [Tooltip("Comida que suma Micaela de la recolección por ciclo en chacras y corrales: 1 (03 §5; en S3 el aura se simula).")]
        [SerializeField] private float _harvestAuraFood;

        [Tooltip("Carga máxima de raciones por unidad: 8 (03 §7.1, rationCapacity). La llenan la caza, la recolección, el forrajeo y el mando.")]
        [SerializeField] private float _rationCapacity;

        [Header("Raciones, abandono, forrajeo y marcha forzada (03_Balance §6.2 y §7.1–§7.3, #30)")]
        [Tooltip("Consumo Abastecido, de la reserva: 0,5 por turno (03 §7.1, suppliedConsumption). Múltiplo de 0,25.")]
        [SerializeField] private float _suppliedConsumption;

        [Tooltip("Consumo Desplegado, de su carga: 1 por turno (03 §7.1, deployedConsumption). Múltiplo de 0,25.")]
        [SerializeField] private float _deployedConsumption;

        [Tooltip("Abandono por turno terminado Sin víveres o forrajeando: 1 (03 §7.2, desertionPerTurn).")]
        [SerializeField] private int _desertionPerTurn;

        [Tooltip("Con este abandono la unidad se retira: 4 (03 §7.2, desertionLimit).")]
        [SerializeField] private int _desertionLimit;

        [Tooltip("Cupo que pierde el pueblo de origen de una unidad retirada: 1 (03 §8.2, retiredQuotaLoss).")]
        [SerializeField] private int _retiredQuotaLoss;

        [Tooltip("Raciones de la carga que cuesta la marcha forzada: 2 (03 §6.2, forcedMarchCost). Múltiplo de 0,25.")]
        [SerializeField] private float _forcedMarchCost;

        [Tooltip("Movimiento extra de la marcha forzada en porcentaje del total: 50 (03 §6.2, forcedMarchBonus = 0.5).")]
        [SerializeField] private int _forcedMarchBonusPercent;

        [Tooltip("Forrajeo de una unidad armada respecto del trabajador: 50 (03 §7.3, armedForageFactor = 0.5).")]
        [SerializeField] private int _armedForagePercent;

        [Header("Caballos y Establo (03_Balance §7.4 y §7.6, #34)")]
        [Tooltip("Turnos de un ciclo de cría del Establo: 4 (03 §7.6, horseBreedTurns).")]
        [SerializeField] private int _horseBreedTurns;

        [Tooltip("Comida que se paga al iniciar el ciclo de cría: 3 (03 §7.6, horseBreedFoodCost). Múltiplo de 0,25.")]
        [SerializeField] private float _horseBreedFoodCost;

        [Tooltip("Tope de caballos guardados en un Establo: 6 (03 §7.6, stableHorseCap; los caballos fuera no cuentan).")]
        [SerializeField] private int _stableHorseCap;

        [Tooltip("Con una unidad propia a esta distancia el caballo suelto no se captura: 1 (03 §7.6, horseGuardRange).")]
        [SerializeField] private int _horseGuardRange;

        [Tooltip("Caballos en el Establo de la base de abastecimiento al empezar: 2 (03 §7.4 y §7.6, initialStableHorses).")]
        [SerializeField] private int _initialStableHorses;

        [Tooltip("De ellos, cuántos empiezan ensillados: 1 (03 §7.4 y §7.6, initialSaddledHorses).")]
        [SerializeField] private int _initialSaddledHorses;

        [Tooltip("Id del objeto de montura que lleva el jinete (ranura Mount): caballo_ensillado (03 §4.3).")]
        [SerializeField] private string _mountItemId;

        [Tooltip("Id del objeto del Depósito que se gasta al ensillar: montura (03 §7.4).")]
        [SerializeField] private string _saddleItemId;

        /// <summary>Distancia máxima a un Depósito propio para equipar (03_Balance §4); falla si no se escribió en el .asset.</summary>
        public int EquipRange => RequireRange(_equipRange, "equipRange");

        /// <summary>Distancia máxima a un Depósito propio para abastecerse (03_Balance §7.1); falla si no se escribió en el .asset.</summary>
        public int ResupplyRange => RequireRange(_resupplyRange, "resupplyRange");

        /// <summary>Cambios de equipo por unidad y por turno (03_Balance §4, decisión 26-11); falla si no se escribió en el .asset.</summary>
        public int EquipChangesPerTurn => RequireRange(_equipChangesPerTurn, "equipChangesPerTurn");

        /// <summary>Turnos que resta el aura logística al fabricar (03_Balance §5, decisión 26-11); falla si no se escribió en el .asset.</summary>
        public int LogisticsCraftTurnReduction => RequireRange(_logisticsCraftTurnReduction, "logisticsCraftTurnReduction");

        /// <summary>
        /// Valores del trabajo en bucle (#9): reducción logística, Comida de la recolección y carga máxima. Falla si no se escribieron en el
        /// .asset (03_Balance §5: 1 y 1; §7.1: 8).
        /// </summary>
        public WorkSettings ToWorkSettings()
        {
            Fixed4 harvest = FixedConversion.FromFloat(_harvestAuraFood, name + ".harvestAuraFood");
            Fixed4 capacity = FixedConversion.FromFloat(_rationCapacity, name + ".rationCapacity");
            if (!(harvest > Fixed4.Zero))
                throw new InvalidOperationException($"{name}: harvestAuraFood debe ser mayor que 0 (03_Balance §5 da 1); tiene {_harvestAuraFood}.");
            if (!(capacity > Fixed4.Zero))
                throw new InvalidOperationException($"{name}: rationCapacity debe ser mayor que 0 (03_Balance §7.1 da 8); tiene {_rationCapacity}.");
            return new WorkSettings(LogisticsCraftTurnReduction, harvest, capacity);
        }

        /// <summary>
        /// Valores de raciones, abandono, forrajeo y marcha forzada (#30). Falla si alguno no se escribió en el .asset (03_Balance §7.1:
        /// 0,5 / 1 / 8; §7.2: 1 / 4; §8.2: 1; §6.2: 2 / 50; §7.3: 50; §7.1: resupplyRange 1).
        /// </summary>
        public LogisticsSettings ToLogisticsSettings()
        {
            Fixed4 supplied = RequirePositive(_suppliedConsumption, "suppliedConsumption", "0,5");
            Fixed4 deployed = RequirePositive(_deployedConsumption, "deployedConsumption", "1");
            Fixed4 capacity = RequirePositive(_rationCapacity, "rationCapacity", "8");
            Fixed4 marchCost = RequirePositive(_forcedMarchCost, "forcedMarchCost", "2");
            return new LogisticsSettings(
                supplied, deployed, capacity, RequireCount(_desertionPerTurn, "desertionPerTurn", 1),
                RequireCount(_desertionLimit, "desertionLimit", 4), RequireCount(_retiredQuotaLoss, "retiredQuotaLoss", 1), marchCost,
                RequireCount(_forcedMarchBonusPercent, "forcedMarchBonusPercent", 50), ResupplyRange,
                RequireCount(_armedForagePercent, "armedForagePercent", 50));
        }

        /// <summary>
        /// Valores de los caballos (#34). Falla si alguno no se escribió en el .asset (03_Balance §7.6: 4 / 3 / 6 / 1; §7.4: 2 y 1; la
        /// distancia para montar o ensillar es equipRange, decisión 29-11, Q3).
        /// </summary>
        public HorseSettings ToHorseSettings()
        {
            Fixed4 breedCost = RequirePositive(_horseBreedFoodCost, "horseBreedFoodCost", "3");
            if (_initialStableHorses < 0 || _initialSaddledHorses < 0 || _initialSaddledHorses > _initialStableHorses)
                throw new InvalidOperationException(
                    $"{name}: initialSaddledHorses ({_initialSaddledHorses}) debe estar entre 0 e initialStableHorses ({_initialStableHorses}); 03_Balance da 1 y 2.");
            if (string.IsNullOrEmpty(_mountItemId))
                throw new InvalidOperationException($"{name}: falta mountItemId (03_Balance §4.3: caballo_ensillado).");
            if (string.IsNullOrEmpty(_saddleItemId))
                throw new InvalidOperationException($"{name}: falta saddleItemId (03_Balance §7.4: montura).");
            return new HorseSettings(
                RequireCount(_horseBreedTurns, "horseBreedTurns", 4), breedCost, RequireCount(_stableHorseCap, "stableHorseCap", 6),
                RequireCount(_horseGuardRange, "horseGuardRange", 1), EquipRange, _initialStableHorses, _initialSaddledHorses, _mountItemId,
                _saddleItemId);
        }

        private int RequireCount(int value, string field, int expected)
        {
            if (value < 1)
                throw new InvalidOperationException($"{name}: {field} debe ser al menos 1 (03_Balance da {expected}); tiene {value}.");
            return value;
        }

        private Fixed4 RequirePositive(float value, string field, string expected)
        {
            Fixed4 result = FixedConversion.FromFloat(value, name + "." + field);
            if (!(result > Fixed4.Zero))
                throw new InvalidOperationException($"{name}: {field} debe ser mayor que 0 (03_Balance da {expected}); tiene {value}.");
            return result;
        }

        // Sin valores por defecto en código: un 0 es un campo sin escribir (03 da 1 a los cuatro).
        private int RequireRange(int value, string field)
        {
            if (value < 1)
                throw new InvalidOperationException($"{name}: {field} debe ser al menos 1 (03_Balance da 1); tiene {value}.");
            return value;
        }

        /// <summary>
        /// Reserva y objetos iniciales del Depósito (03_Balance §7.4). Falla con un mensaje claro si un recurso o un objeto se repite,
        /// si un valor no es múltiplo de 0,25 o negativo, o si una cantidad de objetos no es mayor que cero.
        /// </summary>
        public InitialStock ToInitialStock()
        {
            ResourceCost reserve = ResourceCost.None;
            var types = new HashSet<ResourceType>();
            foreach (ResourceAmountEntry entry in _initialReserve)
            {
                if (!types.Add(entry.Type))
                    throw new InvalidOperationException($"{name}: la reserva inicial repite el recurso {entry.Type}.");
                reserve = reserve.With(entry.Type, FixedConversion.FromFloat(entry.Amount, name + ".initialReserve." + entry.Type));
            }

            var items = new List<KeyValuePair<string, int>>(_initialDepotItems.Length);
            foreach (DepotItemEntry entry in _initialDepotItems)
                items.Add(new KeyValuePair<string, int>(entry.ItemId, entry.Quantity));
            return new InitialStock(reserve, items);
        }

        /// <summary>Porcentajes de los caminos; falla con un mensaje claro si no se escribieron en el .asset.</summary>
        public RoadRules ToRoadRules()
        {
            RequirePercent(_royalRoadPercent, nameof(_royalRoadPercent));
            RequirePercent(_trailPercent, nameof(_trailPercent));
            return new RoadRules(_royalRoadPercent, _trailPercent);
        }

        /// <summary>Reglas de las coberturas; falla si falta alguna o está repetida.</summary>
        public CoverRules[] ToCoverRules()
        {
            var rules = new List<CoverRules>(_covers.Length);
            var seen = new HashSet<CoverType>();
            foreach (CoverEntry entry in _covers)
            {
                if (!seen.Add(entry.Cover))
                    throw new InvalidOperationException($"GameBalanceConfig repite la cobertura {entry.Cover}.");
                rules.Add(new CoverRules(
                    entry.Cover, FixedConversion.FromFloat(entry.MoveCostAdd, name + "." + entry.Cover + ".moveCostAdd"),
                    entry.Work.ToWorkYield(name + "." + entry.Cover + ".work")));
            }

            foreach (CoverType cover in (CoverType[])Enum.GetValues(typeof(CoverType)))
            {
                if (!seen.Contains(cover))
                    throw new InvalidOperationException($"GameBalanceConfig no tiene reglas para la cobertura {cover}.");
            }
            return rules.ToArray();
        }

        /// <summary>Mínimo por casilla, recargo de río y <c>minOneTileMove</c>; falla si el mínimo no es mayor que cero.</summary>
        public MovementRules ToMovementRules()
        {
            Fixed4 minimum = FixedConversion.FromFloat(_minMoveCost, name + ".minMoveCost");
            if (!(minimum > Fixed4.Zero))
                throw new InvalidOperationException($"{name}: el costo mínimo por casilla debe ser mayor que cero (03_Balance §6.1: 0,5).");
            return new MovementRules(minimum, FixedConversion.FromFloat(_riverCrossCost, name + ".riverCrossCost"), _minOneTileMove);
        }

        /// <summary>
        /// La función de costo de movimiento del juego: los terrenos que da quien llama (de <c>TerrainDefinition</c>) más las
        /// reglas de relieve, cobertura, caminos y movimiento de este asset. Es la que usan la previsualización, la ejecución
        /// y la prueba de recorrido del editor.
        /// </summary>
        public MovementCost ToMovementCost(IEnumerable<TerrainRules> terrains) =>
            new MovementCost(terrains, ToReliefRules(), ToCoverRules(), ToRoadRules(), ToMovementRules());

        /// <summary>
        /// Reglas del calendario: <c>turnsPerPhase</c> y <c>phaseCount</c> de este asset y los hitos que da quien llama (los
        /// <see cref="CalendarEventDefinition"/>). Falla con un mensaje claro si no se escribieron en el .asset.
        /// </summary>
        public CalendarRules ToCalendarRules(IEnumerable<CalendarEventDefinition> events)
        {
            if (events == null) throw new ArgumentNullException(nameof(events));
            if (_turnsPerPhase < 1)
                throw new InvalidOperationException($"{name}: 'turnsPerPhase' debe ser al menos 1 (03_Balance §3: 20); vale {_turnsPerPhase}.");
            if (_phaseCount < 1)
                throw new InvalidOperationException($"{name}: 'phaseCount' debe ser al menos 1 (03_Balance §3: 3); vale {_phaseCount}.");

            var rules = new List<CalendarEventRules>();
            foreach (CalendarEventDefinition definition in events)
            {
                if (definition == null)
                    throw new InvalidOperationException($"{name}: hay un hito del calendario sin asignar.");
                rules.Add(definition.ToRules());
            }
            return new CalendarRules(_turnsPerPhase, _phaseCount, rules);
        }

        private void RequirePercent(int percent, string field)
        {
            if (percent < 1 || percent > 100)
                throw new InvalidOperationException($"{name}: '{field}' debe estar entre 1 y 100 (03_Balance §6.1: camino real 50, sendero 75); vale {percent}.");
        }

        /// <summary>Reglas inmutables de los tres relieves; falla si falta alguno o está repetido.</summary>
        public ReliefRules[] ToReliefRules()
        {
            var rules = new List<ReliefRules>(_reliefs.Length);
            var seen = new HashSet<Relief>();
            foreach (ReliefEntry entry in _reliefs)
            {
                if (!seen.Add(entry.Relief))
                    throw new InvalidOperationException($"GameBalanceConfig repite el relieve {entry.Relief}.");
                rules.Add(new ReliefRules(
                    entry.Relief,
                    entry.AllowsBuilding,
                    entry.AllowsRiver,
                    entry.MoveMode,
                    FixedConversion.FromFloat(entry.MoveValue, name + "." + entry.Relief + ".moveValue"),
                    entry.VisionBonus,
                    entry.BlocksLineOfSight,
                    entry.SeesOverBlockers,
                    entry.OverridesForage
                        ? FixedConversion.FromFloat(entry.ForageOverride, name + "." + entry.Relief + ".forageOverride")
                        : (Fixed4?)null));
            }

            foreach (Relief relief in (Relief[])Enum.GetValues(typeof(Relief)))
            {
                if (!seen.Contains(relief))
                    throw new InvalidOperationException($"GameBalanceConfig no tiene reglas para el relieve {relief}.");
            }
            return rules.ToArray();
        }
    }
}
