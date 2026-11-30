# 11 — Documento de Arquitectura Técnica (TDD)
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.1 · **Estado:** 🟡 arquitectura v2 aprobada para Sprint 2–5 · **Fecha:** 30-09-2026
**Depende de:** `01_GDD`, `02_LDD`, `03_Balance`, `12_Plan_de_Pruebas_y_QA` · **Fuentes v2:** `propuestas/P-01`, `propuestas/P-02`, `propuestas/P-03`

> Audiencia: programadores. Todo es **[D]** salvo que se indique otra marca. Objetivo: arquitectura simple, **guiada por datos**, **determinista** y **fácil de probar**, adecuada a 2 personas y ~12 semanas (entrega el 30 nov, `DA-08`).
> **Números:** este documento no fija valores de balance. La fuente única es `03_Balance`; aquí solo aparecen como ejemplo y siempre citados.
> Alcance: 🟢 **Núcleo** (entrega) · 🟡 **Extensión** (solo si M3 se cumple el 11 nov) · 🔵 **Futuro** (después del curso). La **estructura** del código soporta el Futuro; el **contenido** se limita al Núcleo.
>
> **v2.1 (30-09-2026): integra P-03 y el nuevo plan de 5 sprints.** `VisibilityMap` por bando + paso de ocultación (`Concealment`: Ocultarse del explorador, bosque que oculta, vigía) con parada por emboscada (§5.8); marco de acciones `IUnitAction` / `GetAvailableActions` para panel de órdenes, clic derecho e IA (§6.22); cámara en perspectiva ~55° con rotación de 60° y picking con relieve (§6.20); sprints S2–S5 e hitos M1 14 oct · M2 28 oct · M3 11 nov · M4 22 nov (congelamiento) · M5 30 nov (§3.2, §14).
>
> **v2.0 (30-09-2026): integra P-01 y P-02.** Casilla por capas (terreno, relieve, cobertura, recurso, camino, edificio, obra, zona), mapa de ~450 casillas con editor, visión por relieve, turno en 5 pasos con calendario de 3 fases, unidad = comunero + equipamiento, raciones y abandono, 5 recursos, `ProductionOrder` y `TileWork`, caballos, arriero y encargos, combate con modificadores, líderes y auras, reclutamiento, IA con refuerzos pasivos, finales y control territorial. Sustituye a `ActionQueue` genérica, "elevación 0–3", reclutas/suministros y derrota narrativa.
> **v1.2 (25-09-2026):** presentación **3D low-poly** (plantilla *Universal 3D*). **v1.1 (25-09-2026):** proyecto Unity en `TupacAmaru1780/`, *assembly definitions* por capa (§7.1), flujo de ramas (§8).

---

## 1. Motor y plataforma
| Aspecto | Decisión |
|---|---|
| Motor | Unity 6 LTS 🔶 `DA-17`: la versión exacta es la de `TupacAmaru1780/ProjectSettings/ProjectVersion.txt` y **no se cambia sin acuerdo** |
| Lenguaje | C# 9 · el Dominio compila como **.NET Standard 2.1** |
| Plataforma | PC (Windows); build standalone |
| Render | **3D** (plantilla **Universal 3D**, URP) · low-poly con textura-paleta (`07_Biblia_de_Arte` §5) |
| UI | uGUI (Canvas, *Screen Space – Overlay*) + TextMeshPro ✅ `DA-17` (cerrada, decisión 22-10) |
| Cámara y cinemáticas | **Cinemachine** (cámara RTS y cinemáticas) + **Timeline** (cinemáticas de finales, opcionales, `DA-20`) |
| Animación | Animator (Mecanim); rig humano compartido + rig de caballo. **Sin animaciones por terreno** (DA-52) |
| Entrada | Input System (paquete) |
| Pruebas | NUnit 3: Dominio con `dotnet test` **y** Unity Test Framework (EditMode / PlayMode) |
| Control de versiones | Git + `.gitignore` de Unity; Git LFS para binarios grandes (`.gitattributes`) |

## 2. Principios de arquitectura
1. **Separar lógica de presentación:** el estado del juego (`GameState`) vive en clases C# puras, sin `MonoBehaviour`, y se prueba sin Unity.
2. **Guiado por datos (P-01 §1):** ningún número de balance en el código. Cada valor vive en **un solo lugar** editable en el Inspector (`GameBalanceConfig` u otra definición, §4.1). El Dominio **recibe** los valores ya convertidos a objetos de configuración inmutables (§4.2); no conoce los `ScriptableObject`.
3. **Determinismo:** misma semilla + mismas órdenes ⇒ mismo estado (invariante I15). Combate sin azar; orden fijo del turno (§6.1); iteración siempre en orden de `Id`; cantidades en punto fijo (§4.3); RNG propio con semilla (§4.3).
4. **Comunicación por eventos:** el Dominio devuelve una lista de *hechos* (`DomainEvent`) por cada paso; la capa Core los publica en el `EventBus`. La Presentación solo escucha.
5. **Validar antes de mutar:** toda orden del jugador pasa por un validador que devuelve `Ok` o una **razón** (clave de texto) para mostrarla en la interfaz; la mutación es atómica.
6. **Invariantes explícitas:** el sistema comprueba reglas que jamás deben violarse (§9) al final de cada paso en builds de desarrollo.
7. **Greybox primero:** todo prefab tiene un hijo `Visual`; el placeholder vive ahí y el arte final lo reemplaza sin tocar código (P-02 §16).

## 3. Vista de módulos

### 3.1 Capas y dependencias
```text
[ Presentación ]  MonoBehaviours, vistas 3D, UI, audio, editor de mapa (solo Editor)
        ▲   escucha eventos / envía órdenes
[ Core ]          GameSession, TurnRunner, EventBus, AiRunner, Narrative, Debug   (capa Aplicación)
        ▲
[ Datos ]         ScriptableObjects (definiciones) → convierten a configuración del Dominio
        ▲
[ Dominio ]       GameState + reglas (C# puro, .NET Standard 2.1, sin UnityEngine)
```
Dependencias permitidas: **Domain ← Data ← Core ← Presentation** (la flecha apunta a quien depende). Nunca al revés (§7.1).

### 3.2 Módulos del Dominio (namespace = carpeta)
Raíz: `Assets/_Project/Scripts/Domain/` · namespace `TupacAmaru.Domain.<Módulo>`.

| Módulo (carpeta) | Tipos principales | Responsabilidad | Sprint |
|---|---|---|:-:|
| `Common` | `Fixed4`, `UnitId`, `SettlementId`, `HorseId`, `BuildingId`, `Faction`, `ValidationResult`, `IRandomSource`, `SplitMix64Random` | Tipos base, identificadores, punto fijo, RNG con semilla. **`Faction`** (`Rebel`, `Realist`) es el bando del Dominio y **reemplaza a `SpawnSide`**, el nombre provisional del editor de mapa (decisión 23-10, US-04) | S2 |
| `Config` | `BalanceConfig`, `TerrainRules`, `ReliefRules`, `CoverRules`, **`ResourceRules`**, `RoadRules`, `ItemRules`, `ProfessionRules`, `BuildingRules`, `CalendarRules`, `CombatModifierRule`… | Configuración **inmutable** que el Dominio recibe desde Data | S2 |
| `Grid` | `HexCoord`, `HexLine`, `OffsetCoord`, `Tile`, `Relief`, `CoverType`, `ResourceNode`, `RoadLevel`, `RoadMask`, `RiverMask`, `MapGrid` | Rejilla y casilla por capas (§5) | S2 |
| `Map` | `MapData`, `Settlement`, `Zone`, `ZoneKind`, `PatrolRoute`, `SpawnPoint`, `MapValidator` | Mapa del escenario, pueblos, zonas, Plaza de Armas (§5.4) | S2 |
| `Pathfinding` | `MovementCost`, `AStarPathfinder`, `PathResult` | Costos (terreno + relieve + camino, mín. 0,5) y A* (§5.6) | S2 |
| `Vision` | `LineOfSight`, `VisionCalculator`, `VisibilityMap`, `VisibilityState` | Línea de visión por relieve y niebla **por bando** (rebelde y realista) (§5.7) | S2 |
| `Concealment` | `ConcealmentSystem`, `ConcealmentRules`, `HideState`, `AmbushStop` | Ocultarse, bosque que oculta, revelado por adyacencia/vigía/ataque; filtro sobre `VisibilityMap` (§5.8) | S4 |
| `Turns` | `TurnPipeline`, `TurnStep`, `Calendar`, `MilestoneScheduler` | Turno en 5 pasos y calendario de 3 fases (§6.1, §6.2) | S2 (efectos S5) |
| `Commands` | `ICommand`, `MoveCommand`, `AttackCommand`, `EquipCommand`… `CommandValidator`, `CommandLog` | Órdenes del jugador validadas y registrables (repetición) | S2–S4 |
| `Actions` | `IUnitAction`, `UnitActionId`, `AvailableAction`, `ActionCatalog`, `DefaultActionResolver` | Acciones disponibles por unidad con `ValidationResult`; fuente única para panel de órdenes, clic derecho e IA (§6.22) | S2 (acciones de S3–S4 se agregan a la lista) |
| `Units` | `Unit`, `UnitActivity`, `SupplyState`, `UnitStats`, `UnitStatsCalculator` | Unidad = comunero + equipamiento + montura + profesión + talento (§6.3). **US-04 (decisión 23-10):** `Unit` mínima (id, definición, bando, casilla, composición, PV y «tiene órdenes») y `UnitRoster` (índice por casilla que hace cumplir I23); el estado completo de §6.3 llega con US-05 y US-08 | S2 (datos) / S3 |
| `Logistics` | `RationSystem`, `AbandonmentSystem`, `ForageSystem`, `ForcedMarchRule` | Raciones, abandono, forrajeo, marcha forzada (§6.4) | S3 |
| `Economy` | `ResourceType`, `ResourcePool`, `ResourceCost`, `Depot`, `ProductionOrder`, `ProductionSystem`, `TileWork`, `WorkSystem` | 5 recursos, Depósito, fabricación y trabajo en bucle (§6.5–§6.7) | S3 |
| `Buildings` | `Building`, `BuildingAbility`, `Construction`, `PlacementValidator`, `ConstructionSystem` | Edificios por datos, validación de colocación, obras (§6.8) | S2 (validador) / S3 |
| `Horses` | `Horse`, `HorseLocation`, `MountRules`, `StableSystem`, `HorseCaptureRule` | Caballo como entidad: ensillar, montar, reata, captura, cría (§6.9) | S3 |
| `Errands` | `ArrieroRules`, `Errand`, `ErrandSystem` | Arriero, Repartir, encargos del Tambo (§6.10) | S3 |
| `Combat` | `CombatResolver`, `CombatContext`, `CombatPreview`, `ICombatModifier`, `ModifierFactory`, `ReloadRule`, `RetreatRule` | Fórmula + tubería de modificadores de datos (§6.11) | S4 |
| `Leaders` | `AbilityState`, `AuraRegistry`, `MicaelaMode`, `LeaderRules` | Líderes, auras al inicio del turno, habilidades con recarga y usos (§6.12) | S4 |
| `Recruitment` | `NeutralPool`, `RecruitmentSystem`, `AlliedTownSender` | Contacto, *Convocar*, pueblos aliados (§6.13) | S4 (Convocar con los líderes, US-25) |
| `AI` | `RealistAI`, `AiUnitMode`, `DetectionSystem`, `ReinforcementSystem`, `MobilizationRule` | IA realista determinista, con su propia visibilidad y ocultación (§6.14) | S4 (Movilización con los líderes, US-25) |
| `Territory` | `SettlementControl`, `TerritorySystem` | Control de pueblos Rebelde / Realista / Neutral / Neutral aliado (§6.16) | S4 |
| `Endings` | `CuscoCaptureRule`, `EndingEvaluator`, `EndingId`, `ArmyDissolvedRule` | Tomar el Cusco (2 vías), 3 finales, final anticipado (§6.15) | S5 |
| `Objectives` | `ObjectiveState`, `ObjectiveSystem` | Objetivos v2 por fase 🔶 `DA-56` (§6.17) | S5 |
| `State` | `GameState`, `GameStateHasher`, `InvariantChecker`, `DomainEvent` (base mínima en **US-07**: `Turn` y `Cause`; **US-08** le agrega `Step`, decisión 17-10) | Estado completo, hash para pruebas de determinismo, invariantes (§4.4, §9) | S2; `InvariantChecker` se crea en #10 (S3) y cada Issue añade su regla |

**Sprints (P-03 §1, `10_Plan`):** S2 2–14 oct (rejilla, editor de mapa, movimiento, visión/niebla, turno + calendario, panel de órdenes/clic derecho, cámara) · S3 15–28 oct (recursos, producción/trabajo en bucle, raciones, edificios, objetos, paneles de UI, caballos, arriero) · S4 29 oct–11 nov (combate, IA + visibilidad realista, reclutamiento, territorio, Animator, ocultación, líderes) · S5 12–30 nov (eventos del calendario, finales, objetivos, narrativa, audio, menús, QA, entrega). Hitos: **M1** 14 oct · **M2** 28 oct · **M3** 11 nov · **M4** 22 nov (congelamiento) · **M5** 30 nov.

### 3.3 Capa Core (`TupacAmaru.Core.*`)
| Clase | Namespace | Papel |
|---|---|---|
| `GameSession` | `Core.Game` | Crea `GameState` desde `MapDefinition` + `GameBalanceConfig`; recibe órdenes; guarda la semilla y el `CommandLog` |
| `TurnRunner` | `Core.Turns` | Ejecuta `TurnPipeline` paso a paso y publica cada `DomainEvent` en el `EventBus` (sustituye al `TurnManager` v1) |
| `EventBus` | `Core.Events` | Publicar/suscribir tipado; log estructurado en desarrollo (§13). **`Core/Events` es C# puro** (sin `UnityEngine`; decisión 17-10): compila en Unity y en `tools/DomainTests` (el `.csproj` incluye `Core/Events/**`), y sus pruebas corren con `dotnet test` |
| `AiRunner` | `Core.Ai` | Llama a `RealistAI` en el paso 4 y reproduce sus acciones con tiempo para la vista |
| `NarrativeService` | `Core.Narrative` | Resuelve claves de texto (briefings, cartas, finales) y muestra fichas |
| `EndingPresenter` | `Core.Endings` | Recibe `EndingId` y pide a la vista cinemática (si existe) + ilustración |
| `DebugConsole` | `Core.Debugging` | Avanzar turnos, forzar hitos, revelar mapa, dar recursos (solo desarrollo) |
| `SaveService` | `Core.Save` | 🔶 `DA-15` |

## 4. Modelo de datos

### 4.1 Definiciones (ScriptableObject, `TupacAmaru.Data.*`)
Carpeta `Scripts/Data/<Área>/`. Los `.asset` viven en `Assets/_Project/Data/` y los crea el humano.

| Definición | Namespace | Campos clave | Notas |
|---|---|---|---|
| `GameBalanceConfig` (único) | `Data.Config` | consumo Abastecido/Desplegado, carga máx., límite de abandono, costo y bono de marcha forzada, mín. de movimiento, multiplicadores de camino, **reglas de relieve** (3 entradas), modificadores de combate, `turnosPorFase`, N y tope de refuerzos, tamaño mínimo del ejército, reserva inicial, **ocultación** (`revealAdjacentRange` = 1, `vigiaHiddenDetectRange` = 2 🔶, `rangedAttackRevealTurns`) | Valores en `03_Balance` §2–§10 |
| `TerrainDefinition` | `Data.Map` | `id`, `moveCost`, `impassable`, `forageWorker`, `isWater`, **`rejectsResource`** (falso por defecto; solo Ciudad/pueblo en verdadero, decisión 26-11, §5.2), `canHostSettlement`, `paletteColor` (**tinte de la tapa**, §6.20), `detailProps` (props de detalle, §6.20), **`detailAnchorCount`** (cuántos `anchor_decor` se llenan, 0–5; valores en `07` §6.1.1, decisión 19-10), `visualPrefab` (solo Laguna y Ciudad). **Reparto:** `id` (fijos: `valle`, `pradera`, `puna`, `laguna`, `ciudad`), `paletteColor`, `detailProps`, `detailAnchorCount` y `visualPrefab` en **US-02**; `moveCost`, `impassable` e `isWater` en **US-12** (US-03 solo crea los tipos del Dominio, decisión 21-10; pasan a US-12, decisión 22-10); `rejectsResource` en **#154**; `forageWorker` en **US-13**; `canHostSettlement` en **US-12** | Valle, Pradera/pajonal, Puna, Laguna, Ciudad. **Sin Río**: es máscara de aristas (§5.2). Se retira `isRiver` (07-10-2026) |
| Reglas de relieve | `Data.Config` (dentro de `GameBalanceConfig`) | por `Relief`: `moveMode` (Sumar / Fijar), `moveValue`, `defense`, `visionBonus`, `blocksLineOfSight`, `seesOverBlockers`, `allowsBuilding`, **`allowsRiver`** (plano `true`; colina y montaña `false` hasta ART-T20 en el S5), `forageOverride` | El **enum** `Relief` es fijo (Plano, Colina, Montaña) porque el algoritmo de visión lo usa; los **valores** son datos. Sección creada en US-12 (`allowsBuilding`, `allowsRiver`, `moveMode`, `moveValue`); US-05 agrega caminos, cobertura, mínimo, río y `minOneTileMove` (decisión 22-10) |
| `CoverDefinition` | `Data.Map` | `id` (Ninguna / Bosque), `defense`, `moveCostAdd`, `concealment` (bosque oculta a ambos bandos, §5.8) | `blocksLineOfSight` 🟡 retirado: lo sustituye `concealment` (P-03 §2.3) |
| `ResourceDefinition` | `Data.Economy` | `type` (Comida, Madera, Metal, Pólvora, Textiles), `nameKey`, `icon`, `cap` | 5 assets |
| `ResourceNodeDefinition` | `Data.Map` | `id` (**ids fijos, decisión 17-10 y 22-10:** `maiz`, `papa`, `quinua`, `trigo`, `ovejas`, `vacas`, `llamas_alpacas`, `vizcachas`, `frutales`), `nameKey` (`res.<id>` en toda definición; decisión 22-10), `workKind` (Cosecha: maiz, papa, quinua, trigo · Rebaño: ovejas, vacas, llamas_alpacas · Caza: vizcachas · **Recolección**: frutales), **`stock`** (0 = sin límite; frutales 12). En la casilla, `RemainingStock` es `Fixed4?`: **`null` = sin límite** y `0` = agotado (nunca 0 = sin límite en el estado), `icon`, **`visualProps`** (lista de prefabs visuales, vacía por defecto; los cultivos llevan `PF_Res_<Cultivo>_NN`) y **`visualAnchorCount`** (0…5; cultivos 3 **[D]**, se ajusta con TC-3D-05) (decisión del humano, 26-11, #49) | Fauna andina (DA-51) · **frutales** (capulí y molle, decisión 14-10) |
| `ItemDefinition` / `EquipmentDefinition` | `Data.Items` | costo (recursos), `baseTurns`, `producedAt` (Herrería / Obraje), `slot` (Equipamiento / Montura / Animal), `grantsWork`, `grantsActions` (p. ej. Ocultarse del Equipo de explorador), `attack`, `defense`, `range`, `reloadTurns`, `movementMod`, `carryCapacity` | `EquipmentDefinition : ItemDefinition`. **Desde #32 (decisión 26-11):** existe la base `ItemDefinition` (`id`, costo, `baseTurns`, `producedAt` → `BuildingDefinition` con Fabrication); `EquipmentDefinition : ItemDefinition` añade la ranura y los campos de `03_Balance` §4. `montura` es un `ItemDefinition` sin ranura. `_handProp` (prefab en la mano, opcional; #37, decisión del humano, 28-11); `_handBone` opcional (#38). |
| `ProfessionDefinition` | `Data.Units` | `id`, `associatedTool`, bonos (% de rendimiento, −turnos de fabricación/extracción, +mov.), `factionOnly`. `associatedTool` (03 §4.4) y `craftTurnReduction` desde #32 | Agricultor, Pastor, Artesano, Constructor, Formación militar. **`garmentColor` e `icon` (#39):** color de la prenda de cabeza (ranura 2, la pinta `UnitView` con `GarmentTint`, escritor único de esa ranura) e icono de Z4 |
| `TalentDefinition` 🟡 | `Data.Units` | `id`, bonos | Estructura en el Núcleo, contenido 🟡 |
| `UnitDefinition` | `Data.Units` | base del comunero (o de la tropa realista): `hp`, `attack`, `defense`, `movement`, `vision`, `faction`, `visualPrefab`, `consumesRations` (true solo en el comunero rebelde en el MVP; decisión del humano, 28-11) | Ya no hay "tipos" fijos: la unidad se compone (§6.3) |
| `LeaderDefinition` | `Data.Units` | `unitBase`, lista de `AbilityDefinition` (aura / activa / pasiva: `range`, `cooldownTurns`, `maxUses`, parámetros), `returnTurns` | Túpac Amaru, Micaela, Tomasa, Pumacahua, Avilés |
| `BuildingDefinition` | `Data.Buildings` | `allowedTerrains[]`, `allowedReliefs[]`, `requiredResource?`, `requiredCover?`, `abilities[]`, `slots`, `turnPenalty`, costo y turnos de construcción, `isDestructible`, `visualPrefab` | §6.8 |
| `FactionDefinition` | `Data.Factions` | `id`, `color`, `borderPattern` (Continuo, Punteado, Rayas, Doble), `bannerIcon`, `fillColor?` | Un asset por estado de control (§6.16); colores DA-54 |
| `MapDefinition` | `Data.Map` | `width`, `height` (**sin valor por defecto en código**: 0 × 0; el tamaño real vive en el asset del escenario, D-04), `tiles[]` (capas por casilla, con su `SettlementId?`/`ZoneKind`), `settlements[]`, `plazaDeArmas` (`HexCoord?`: una sola, vacía = sin plaza; decisión 22-10), `patrolRoutes[]`, `spawns[]` como lista única de `SpawnSpec` (lado, tipo, casilla); la guarnición de cada pueblo se deriva (decisión 23-10). `zones[]` ya no se guarda: se deriva de las casillas (§5.4) | Lo escribe el editor de mapa (§6.21). Reparto (17-10): `width`, `height`, `tiles[]`, `plazaDeArmas` y `settlements[]` mínimo en **US-01**; `spawns[]` en **US-12**; `patrolRoutes[]` en **US-20**. `referenceImage` vive en `MapEditorSettings` (solo editor), no en el SO del mapa. `MapLoader` carga sin validar; valida `MapValidator` (US-12) |
| `CalendarEventDefinition` | `Data.Narrative` | `id`, `phaseFraction`, `warningFractions[]`, `warningTextKeys[]` (paralelo a `warningFractions`), `condition?`, `effects[]`, `letterKey`, `illustration?` | T0, T20, T40, T50, T60 (§6.2) |
| `EndingDefinition` | `Data.Narrative` | `id`, `titleKey`, `bodyKey`, `label` (Histórico / Alternativo), `condition`, **`illustration` (obligatoria)**, `cinematic?` (Timeline, opcional), `statsToShow[]` | P-02 §3.1 |
| `ObjectiveDefinition` | `Data.Narrative` | `id`, `phase`, `titleKey`, `briefingKey`, `completion`, `nextObjectiveId` | 🔶 `DA-56` |
| `EventDefinition` | `Data.Narrative` | `id`, `triggerCondition`, `cancelCondition`, `effects[]`, `ficheKey` | Eventos por condición que no son del calendario (p. ej. ficha de la excomunión) |

### 4.2 De Data al Dominio
Cada definición expone `ToRules()` (o un `DefinitionMapper` en Data) que produce un objeto **inmutable** del namespace `TupacAmaru.Domain.Config`. `GameSession` arma un `BalanceConfig` completo al iniciar la partida. Las pruebas del Dominio construyen esos objetos a mano con un `TestConfigBuilder`, y cada valor lleva el comentario de su origen (`// 03_Balance §x`).
- **Recursos de casilla (decisión 17-10, opción A):** `ResourceNodeDefinition.ToRules()` produce `ResourceRules` (`id`, `workKind`, `stock`). La carga es `MapLoader.Load(spec, resourceRules)`: `TileSpec` guarda **solo el id** del recurso y el loader arma el `ResourceNode` con su `WorkKind` y su `RemainingStock` inicial desde `ResourceRules` (stock 0 en la definición → `null`). Un id desconocido hace que `MapLoader` lance una excepción con el id y la casilla; `MapValidator` lo informa antes en el editor. Sin stock por casilla para recursos por ahora (la madera del bosque sí se pinta por casilla, TC-MAP-12). `PlacementValidator` no cambia de firma: lee `tile.Resource.WorkKind` (propiedad `Resource`, tipo `ResourceNode`, como en §5.2).

Un `DefinitionValidator` (EditMode) comprueba los assets: ids únicos, `EndingDefinition` con ilustración, relieve Montaña con `allowsBuilding = false`, etc.

### 4.3 Punto fijo y aleatoriedad
- **`Fixed4`**: `readonly struct` que guarda **cuartos** en un `int` (1,0 = 4). Se usa para raciones (0,25 / 0,5), costos de movimiento (0,5 / 0,75 / 1,5) y recursos. Evita diferencias de `float` entre Unity (Mono/IL2CPP) y `dotnet test`. Porcentajes se aplican con **`Fixed4.ScalePercent(p)`** (decisión 17-10): multiplica por `p/100` (50 = ×0,5; 75 = ×0,75; 150 = +50 %), **redondea hacia abajo al cuarto** y lanza excepción si `p < 0`. Es la única función de porcentajes. Los factores de `03_Balance` se guardan en datos como **porcentaje entero** (`royalRoadFactor = 0.5` → 50, `trailFactor = 0.75` → 75).
- **RNG:** `IRandomSource` con implementación propia `SplitMix64Random` (misma secuencia en cualquier *runtime*); la semilla y el número de extracciones viven en `GameState`. Solo se usa en elementos estéticos (burro o mula) y en talentos 🟡. **Nunca en combate.**

### 4.4 Estado de juego (Dominio)
```csharp
public sealed class GameState {
    public int Turn;                          // empieza en 1
    public TurnStep Step;                     // paso actual (§6.1)
    public CalendarState Calendar;            // hitos disparados, avisos mostrados
    public MapGrid Grid;                      // Tile[] indexado por OffsetCoord (§5.1)
    public SettlementRegistry Settlements;    // cupos, control, guarnición, contadores de refuerzo
    public UnitRegistry Units;                // ordenado por UnitId
    public HorseRegistry Horses;
    public ResourcePool Resources;            // 5 recursos, Fixed4
    public Depot Depot;                       // inventario de objetos (en #10 viven en FactionStockpiles, por facción; GameState la absorberá)
    public List<ProductionOrder> Orders;
    public List<Errand> Errands;
    public AuraRegistry Auras;                // reconstruido en el paso 1b
    public VisibilityMap RebelVisibility, RealistVisibility;   // uno por bando; ya filtrados por Concealment (§5.8)
    public AiState Ai;                        // alerta, rutas, cooldown de Movilización, usos
    public ObjectiveState Objectives;         // DA-56
    public CuscoState Cusco;                  // tomado en el turno X, vía A/B
    public EndingId? Ending;
    public RandomState Rng;                   // semilla + extracciones
    public GameStats Stats;                   // desertores, turnos sin víveres… (para el cierre)
}
```

> **`FactionStockpiles` (decisión 05-11, #10):** hasta que exista `GameState`, la reserva (`ResourcePool`) y el Depósito (`Depot`) viven en `Domain/Economy/FactionStockpiles`, con `Get(Faction)`; `GameState` la absorberá cuando exista. Los objetos del Depósito se identifican con su id de tipo `string`, como en `UnitCatalog` y `UnitLoadout`.

## 5. Rejilla, mapa, movimiento y visión

### 5.1 Coordenadas y almacenamiento
- **Coordenadas axiales** `(q, r)` *pointy-top*; `s = −q − r`. Distancia `max(|dq|, |dr|, |ds|)`. `HexCoord` ya existe (`Scripts/Domain/Grid/HexCoord.cs`, pruebas en `Tests/EditMode/Domain/HexCoordTests.cs`).
- El mapa es un **rectángulo** `width × height` (≈ 30 × 15 ≈ 450 casillas, DA-53; configurable en `MapDefinition`). `MapGrid` guarda `Tile[]` en un arreglo plano indexado por **coordenada offset "odd-r"** (`OffsetCoord ↔ HexCoord` en O(1)); `TryGet(HexCoord, out Tile)` devuelve `false` fuera del rectángulo.

### 5.2 Casilla por capas (DA-48)
El "tipo" de casilla no es una subclase: es la **combinación de capas**.
```text
Tile (HexCoord)
├── Terrain       → TerrainRules (ref. a TerrainDefinition): Valle, Pradera/pajonal, Puna, Laguna, Ciudad
├── RiverEdges    → RiverMask (6 bits, mismo orden que RoadMask): arista con río hacia cada vecino
├── Relief        → enum Relief { Flat, Hill, Mountain }        (plano · colina · montaña)
├── Cover         → CoverType { None, Forest } + WoodStock (Fixed4, finito, DA-47)
├── Resource      → ResourceNode? (maíz, ovejas, vacas, llamas/alpacas, vizcachas, frutales…) + RemainingStock (si el nodo tiene stock)
├── Road          → RoadLevel { None, Trail, RoyalRoad } + RoadMask (6 bits, calculada)
├── Building      → Building? (instancia de BuildingDefinition + estado: lotes restantes, ranuras)
├── Construction  → Construction? (obra en curso: definición, turnos restantes, constructor)
├── Work          → TileWork? (trabajo en bucle, §6.7)
├── Settlement    → SettlementId? + ZoneKind { None, Town, City } (decisión 17-10: el pueblo concreto lo da SettlementId, no el enum)
└── DefenseBonus  → int (fortificación: zona del Cusco +2, Sacsayhuamán +3 — DA-49, valores en MapDefinition/03_Balance §9)
```
- **Destructibilidad:** `IsDestructible` sale del dato `Settlement.isIndestructible` de su pueblo (solo el Cusco = `true` en este escenario): una casilla de la zona del Cusco devuelve `false` siempre (I1). Sin casos especiales en código (decisión 17-10).
- Agregar un terreno nuevo = crear un `TerrainDefinition`; no se toca `Tile`.
- **Ríos en aristas (07-10-2026):** `RiverMask` guarda el bit *i* si la arista hacia el vecino en la dirección *i* (orden de `HexCoord.AllDirections`) tiene río. **Es simétrica:** si la casilla A tiene el bit hacia B, B tiene el bit opuesto hacia A; el editor siempre escribe ambos y `MapValidator` lo comprueba. El río no bloquea la visión (no entra en `HexLine`) y no puede tocar una casilla de agua (decisión 22-10).
- **Casillas de agua (decisión 22-10):** un terreno con `IsWater` solo admite la capa de terreno (relieve plano; sin camino, recurso, cobertura, edificio, obra, pueblo/zona, plaza ni río en sus aristas). El pincel de terreno limpia las capas incompatibles en un solo paso de Undo (recalculando RoadNetwork y RiverNetwork) y `MapValidator` informa "capa no permitida en agua" con casilla y capa.
- **Terreno sin recurso (decisión 26-11, #154):** un terreno con `rejectsResource` (`TerrainDefinition` → `TerrainRules.RejectsResource`; hoy solo Ciudad/pueblo) no admite la capa de recurso. El pincel de recurso lo rechaza con la razón `layer.noResource` (`TerrainLayerRules.CanHold`; texto en `04` §12.3) y la casilla no cambia; borrar el recurso siempre se puede. Pintar ese terreno sobre una casilla con recurso **sí** se puede y el recurso se conserva: `MapValidator` da un error en esa casilla (`ResourceNotAllowedOnTerrain`, capa recurso). Sin ids de terreno en el código: sale del dato. Los edificios de producción tampoco van ahí (Corral sin Ciudad/pueblo en `allowedTerrains`, `03` §7.8).

### 5.3 Caminos (DA-30)
- `RoadMask`: bit *i* encendido si el vecino en la dirección *i* (orden de `HexCoord.AllDirections`: E, NE, NW, W, SW, SE) también tiene camino. `RoadNetwork.Recompute(coord)` actualiza la casilla **y sus 6 vecinas**; lo llaman el editor y el juego (camino construido 🟡).
- La vista dibuja **centro + un rayo por bit** (§6.20). El nivel del camino afecta el costo (§5.6).

### 5.4 Mapa del escenario (`MapData`)
- **Fuente de verdad de las zonas (decisión 17-10):** cada casilla guarda su `SettlementId?` y `ZoneKind` (lo pinta el editor); `Settlement.zone` **no se guarda**: `MapData` la **deriva** al cargar (lista de casillas por pueblo, en orden de índice). Así el editor pinta por casilla y las consultas por pueblo siguen siendo O(1).
- `Settlement`: `id`, `nameKey` (`place.<id>`, p. ej. `place.cusco`; decisión 23-10), `zone` (derivada), `neutralQuota`, `initialControl`, `garrison` (**derivada** de los spawns realistas dentro de la zona; decisión 23-10), `generatesReinforcements` (Oropesa y Paruro = `true`; Chinchero y Cusco = `false`, DA-55), `isAlliedSender`, **`isIndestructible`** (Cusco), **`isSupplyBase`** (Tinta = `true`; decisión 23-10: es el dato del que sale el estado *Abastecido*, §6.4). Reparto por Issue (17-10): `id`, `nameKey`, `isIndestructible` en **US-01**; `neutralQuota`, `initialControl` y `garrison` en **US-12** (pincel Pueblo/zona); `generatesReinforcements` en **US-20**; `isAlliedSender` en **US-19**; `isSupplyBase` en **US-13** (desde el inicio, como dato).
- **Zonas de ciudad**: Tinta (pueblo con `isSupplyBase`: raciones *Abastecido*) y Cusco (Lealtad a la corona, Comandante, Movilización, tomar el Cusco). Tamaños objetivo: Cusco 7–9 casillas, pueblos 3 (P-02 §17).
- **Plaza de Armas**: una sola casilla marcada, dentro de la zona del Cusco (vía A, §6.15).
- `PatrolRoute` (casillas en orden) y `SpawnPoint` (posiciones iniciales de unidades, líderes y caballos). Bando por id provisional en `MapEditorSettings` hasta US-04 (`UnitDefinition.faction`); `caballo` y `animal_carga` solo rebeldes; `aviles` no es posición inicial (llega por evento) (decisión 23-10).
- **`MapValidator`** (Dominio, lo usa el editor): una sola Plaza de Armas y dentro del Cusco; zonas sin solaparse; cada edificio pasa `PlacementValidator`; existe camino transitable Tungasuca → Cusco; **`RiverMask` simétrica entre casillas vecinas** (TC-MAP-15); **río solo en aristas cuyas dos casillas tienen `ReliefRules.allowsRiver` y no son laguna** (decisión 15-10, dato y no código; el pincel de aristas aplica la misma regla y muestra la razón, TC-MAP-17); cada pueblo realista con guarnición tiene casillas de aparición libres.

### 5.5 Validación de colocación
`new PlacementValidator(TerrainRules, ReliefRules).CanPlace(BuildingRules def, Tile tile) → ValidationResult` (instancia con las reglas inyectadas, decisión 17-10). **Orden fijo** de comprobación, con su clave de razón (textos en `04_Guion` §6, TT-03…TT-08):
1. La casilla no tiene edificio ni obra → `placement.tileOccupied`.
2. El terreno no es intransitable (laguna) → `placement.impassableTerrain`.
3. `ReliefRules[tile.Relief].allowsBuilding` (Montaña = `false`: **nada se construye en montaña**) → `placement.reliefForbidsBuilding`. Va antes que 4 y 5 para que la montaña dé siempre su razón propia.
4. `tile.Terrain ∈ def.allowedTerrains` → `placement.terrainNotAllowed`.
5. `tile.Relief ∈ def.allowedReliefs` → `placement.reliefNotAllowed`.
6. Si `def.requiredWorkKind` → la casilla tiene un recurso de ese `workKind` (chacra ⇒ Cosecha; corral ⇒ Rebaño) → `placement.missingResource`.
Ejemplo de datos: Tambo `allowedReliefs = {Plano, Colina}` → en colina gana +1 de visión por la regla general del relieve, sin código extra (P-02 §17).

### 5.6 Costo de movimiento y A*
```text
base  = relief.moveMode == Fijar ? relief.moveValue            // Montaña: 3 (transitable, lenta)
                                 : terrain.moveCost + relief.moveValue   // Colina: +1
base += cover.moveCostAdd                                      // si 03_Balance §6.1 lo define (0 por defecto)
costo = max(minMoveCost, base × roadMultiplier[road])          // camino real ×0,5 · sendero ×0,75 · mín. 0,5
```
- **Costo de arista con río:** después del camino, `costo += riverCrossCost (+1)` si la arista origen→destino tiene río en `RiverMask`, **salvo** que ambas casillas tengan camino real y el bit del `RoadMask` hacia el vecino esté encendido (puente o vado: sin recargo) [D]. La heurística de A* sigue siendo admisible (el recargo solo suma). Previsualización y ejecución usan la misma función.
- `terrain.impassable` (Laguna, agua) ⇒ costo infinito. Valores en `03_Balance` §6.1 (ejemplo: montaña + camino real = 3 × 0,5 = **1,5**).
- **A\***: heurística = distancia hex × `minMoveCost` (admisible). Desempate determinista por (f, h, índice de casilla). `AStarPathfinder` reutiliza su montículo, diccionarios y listas (sin GC por consulta). API (decisión 21-10): `FindPath(from, to, constraints)` (ruta + costo, sin presupuesto) y `Reachable(from, budget, constraints)` (Dijkstra con la misma función de costo); `IPathConstraints` (`CanEnter`/`CanEndAt`) es el punto de extensión de I23, que implementa US-05. `Reachable` incluye las vecinas transitables cuando la unidad tiene el movimiento completo (`minOneTileMove`, decisión 22-10).
- El presupuesto de la unidad es `Fixed4`. La ruta previsualizada es **la misma** que se ejecuta (una sola función).
- **Parada por emboscada** (P-03 §2.2): la ruta se ejecuta **casilla a casilla**; si el siguiente paso entra en una casilla ocupada por una unidad enemiga **no vista** por quien se mueve, la unidad se detiene en la casilla anterior (determinista: la emboscada termina el movimiento del turno, `MovementLeft` = 0; la unidad puede hacer acciones que no cuestan movimiento) (decisión 29-10) y esa adyacencia revela a la oculta (§5.8). Vale para ambos bandos. La previsualización solo usa lo visible: no filtra información. La validación usa solo lo visible; un enemigo no visto en el destino no rechaza la orden, provoca la parada al ejecutar (decisión 26-10).
- **Una unidad por casilla** (decisión 17-10, invariante **I23**): A* trata como **intransitable** la casilla con enemigo visible para quien se mueve, y como **transitable pero no final** la casilla con aliado (el destino de la ruta y las casillas alcanzables excluyen las ocupadas). La ejecución casilla a casilla comprueba lo mismo. La aparición de unidades usa `SpawnPlacement.NearestFree(zona)` (BFS determinista por distancia e índice de casilla).
- *Sin víveres* limita a 1 casilla por turno; la marcha forzada suma +50 % (§6.4). Los reclutados en marcha usan el mismo A* con +2 de movimiento.
- **Prueba de recorrido** (P-02 §17): `RouteProbe.Measure(map, from, to, movement)` devuelve turnos de marcha; objetivo Tungasuca → Cusco **7–10 turnos**. Se recorre la ruta del A* turno a turno; el movimiento sobrante se pierde y se aplica `minOneTileMove` (decisión 22-10).

### 5.7 Visión, línea de visión y niebla (DA-48)
```text
radio = unidad.vision + relief[casillaObservador].visionBonus      // colina +1 · montaña +2
visible(t) = distancia(obs, t) ≤ radio  ∧  LíneaLibre(obs, t)
LíneaLibre: HexLine(obs, t) (interpolación cúbica con desplazamiento fijo ε para los empates);
  para cada casilla intermedia i (sin contar obs ni t):
     si relief[i].blocksLineOfSight ∧ ¬relief[obs].seesOverBlockers → bloqueada
```
- La montaña **bloquea** a quien está más abajo (la propia casilla de montaña sí se ve); quien está **en la cima** ve todo su radio. La colina no bloquea. El bosque **no** bloquea la línea de visión: oculta a las unidades que están en él (§5.8, reemplaza la idea 🟡 anterior).
- `HexLine` es determinista (mismo ε siempre, mismo orden) y se prueba por separado.
- `VisibilityMap` **por bando** (`RebelVisibility`, `RealistVisibility`): `Unexplored → Explored ↔ Visible`. Se recalcula después de **cada paso individual** (una casilla) de cualquier unidad de **ambos bandos** (solo las unidades que cambiaron) y al inicio del turno (paso 1h); tras cada recálculo corre `Concealment` (§5.8). `CountRevealed(region)` alimenta objetivos; las posiciones realistas vistas quedan `discovered = true` para siempre (condición de T20). `VisibilityMap` guarda «visto alguna vez por una unidad»; `CountRevealed` lo usa; la niebla inicial llega por `Reveal()` desde el escenario; evento `VisibilityChanged { Faction, Changed }` (decisión 26-10).
- La IA usa **su propio** `VisibilityMap` con las mismas reglas: no hace trampa.

### 5.8 Ocultación (`Concealment`, DA-59)
Namespace `TupacAmaru.Domain.Concealment`. Se evalúa **después** de la visión: una casilla puede ser `Visible` para un bando y aun así la unidad que la ocupa no aparece en su **conjunto visible** (`VisibleUnits(faction)`).
```text
oculta(u) = ( u.HideActive ∧ TieneVíveres(u) ∧ ¬u.attackedThisTurn ∧ ¬u.foragedThisTurn )     // Ocultarse (explorador)
          ∨ ( tile(u).Cover.concealment ∧ ¬RevealedByRangedAttack(u) )                         // bosque, cualquier bando
revelada(u, enemigo) = ∃ unidad enemiga a distancia ≤ revealAdjacentRange (1)
                     ∨ ∃ vigía realista a distancia ≤ vigiaHiddenDetectRange (2 🔶)          // solo contra rebeldes
visibleUnits(bando) = { u enemiga | tile(u) Visible para bando ∧ (¬oculta(u) ∨ revelada(u, bando)) }
```
- `TieneVíveres`: *Desplegado* con carga > 0 o *Abastecido*. *Sin víveres* ⇒ revelada y Ocultarse deshabilitada con razón (I22).
- **Moverse oculto:** permitido; la marcha forzada se rechaza con razón mientras Ocultarse esté activa.
- **Atacar** u **forrajear** revela solo **ese turno** (incluida la fase del bando contrario de ese mismo turno); al turno siguiente vuelve a ocultarse sola si se cumplen las condiciones, sin nueva orden.
- **Bosque:** un ataque **a distancia** desde bosque fija `rangedRevealUntil` = fin del siguiente turno enemigo (`rangedAttackRevealTurns`, config), para que se le pueda responder.
- **Cuándo se evalúa:** después de cada paso individual de cualquier unidad (ambos bandos, también durante el movimiento de la IA) y al inicio del turno. Publica `UnitRevealed` / `UnitConcealed` con causa (adyacencia, vigía, ataque, forrajeo, sin víveres).
- **La IA no hace trampa (I21):** `RealistAI` solo consulta `VisibleUnits(Realist)`; nunca itera `GameState.Units` para elegir objetivos, rutas o alerta. La única forma de "tropezar" con un oculto es la **parada por emboscada** (§5.6).
- **Presentación:** la propia unidad oculta se ve semitransparente con un icono de ojo cerrado; la enemiga no vista no se renderiza (§6.20).

## 6. Sistemas principales

### 6.1 Turno en 5 pasos (DA-40, P-02 §4)
`TurnPipeline` expone **un método público por paso**; cada sub-paso es un método del sistema correspondiente con su prueba. El orden es fijo y se verifica con una prueba que registra la secuencia (TC-TURN-01).
```text
1. BeginTurn (automático, orden fijo)
   a. Calendar      MilestoneScheduler.Fire(turn)        hitos §6.2 (cartas, avisos, llegada de Avilés)
   b. Auras         AuraRegistry.Rebuild()               qué unidades están en rango de cada líder (vale todo el turno)
   c. Production    ProductionSystem.Tick()              cada orden −1; en 0 entrega al Depósito
   d. Work          WorkSystem.Tick() + ConstructionSystem.Tick()   trabajo en bucle y obras avanzan / entregan
   e. Rations       RationSystem.Consume()               Abastecido de la reserva, Desplegado de su carga
   f. Abandonment   AbandonmentSystem.Apply()            +1 a quien terminó el turno anterior forrajeando o sin víveres;
                                                         toda unidad con abandono ≥ límite (4) se retira
   g. Stable/Errands/Recruits  StableSystem, ErrandSystem, RecruitmentSystem.AdvanceMarching(), AlliedTownSender
   h. Refresh       movimiento = base + auras; mosqueteros rebeldes Recargando → Listo si ya cumplieron; banderas de turno a 0
2. PlayerPhase (libre, estilo Civ VI): Apply(ICommand) en el orden que quiera el jugador
   mover · atacar · ocultarse · equipar · montar/desmontar · iniciar producción · asignar/dejar trabajo · forrajear (queda marcada)
   · usar habilidad · cambiar modo de Micaela · Repartir · encargo · marcha forzada · "Tomar la plaza"
   "Terminar turno" avisa si hay unidades sin órdenes (Core/UI). Toda orden sale de `GetAvailableActions` (§6.22).
   Tras cada paso de una unidad: visión + `Concealment` de ambos bandos (§5.7, §5.8).
3. EndPlayerTurn
   ForageSystem.Resolve() · marca banderas (forrajeó / sin víveres) · ObjectiveSystem.Check()
   · CuscoCaptureRule.Check() · TerritorySystem.UpdateControl()
4. RealistPhase: RealistAI.Run() → patrullas · detección · ataques · Movilización de Pumacahua
   · ReinforcementSystem.Tick() (refuerzos pasivos, DA-55; se agregó después de P-02 §4 y va al final del paso 4)
5. EndingCheck: EndingEvaluator.Evaluate() → EndingId, o Turn + 1
```
- Cada paso devuelve sus `DomainEvent` (`TurnStarted`, `MilestoneFired`, `OrderCompleted`, `UnitRetired`, `CuscoTaken`, `EndingReached`…) con **causa** legible (para explicar al jugador por qué pasó algo). `DomainEvent.Step` (un `TurnStep`, `None` por defecto) dice en qué paso ocurrió el hecho (decisión 29-10).
- El paso 1f usa las **banderas del paso 3 del turno anterior**, no el estado después de 1e: así el orden es claro y probable.
- Recursos insuficientes en 1e: se atiende a las unidades Abastecidas por orden de `UnitId`; las que no alcanzan pasan a *Sin víveres* (la reserva nunca es negativa, I2).

### 6.2 Calendario (DA-01, DA-04 cerradas)
- `Calendar(turnsPerPhase L, phases = 3)`: `EndTurn = 3·L` (60 con L = 20; 45 con L = 15). La partida empieza en **T1**; el hito T0 se muestra en la preparación de la partida, antes del paso 1a del T1.
- Cada `CalendarEventDefinition` declara `phaseFraction`; turno = `floor(phaseFraction × L)`, siempre `floor` (`03` §3). Avisos: `warningFractions` (fracciones de fase), decisión 29-10.
- **Fase de un turno (decisión 31-10):** `fase(t) = min(t ÷ L, fases − 1) + 1`, con división entera; vive en el Dominio (`Calendar.PhaseOf`). Con L = 20: T0–T19 → 1, T20–T39 → 2, T40–T60 → 3 (T60 queda en la fase 3).

| Hito | Fracción | L = 20 | L = 15 | Efecto (valores en `03_Balance` §3) |
|---|---:|---:|---:|---|
| Intimación al Cusco | 0 | T0 | T0 | Solo texto [B verificar fecha y contenido] |
| Cartas de Micaela (avisos 0,8 y 0,9) | 1,0 | T20 (T16, T18) | T15 (T12, T13) | Carta siempre; **efecto solo si no se cumplió la preparación** (ej.: < 3 posiciones realistas descubiertas): +2 abandono a desplegados, −1 cupo en 2 pueblos (lista en el asset) |
| Más tropas se van + rumores | 2,0 | T40 | T30 | Si el Cusco no fue tomado: se retiran las 2 unidades con más abandono (empate: menor `UnitId`) + aviso de refuerzos |
| Llega Avilés | 2,5 | T50 | T37 | Aparecen Avilés y su tropa en el Cusco; *Comandante* activo |
| Fin del calendario | 3,0 | T60 | T45 | Aviso de último turno; el paso 5 de ese turno da el Final 1 si el Cusco no fue tomado |

- Al terminar `EndTurn` la partida queda terminada y se publica `CalendarEnded`; no hay T61. T0 se dispara en `StartGame()` antes del paso 1a de T1 (decisión 29-10).
- `CalendarState.fired` garantiza que **cada hito se dispara exactamente una vez** (I4) y que un efecto condicionado no se aplica si su condición se cumplió (I5).

### 6.3 Unidades (P-01 §5)
`Unidad = Comunero (UnitDefinition) + Equipamiento (0–1) + Montura/animal (0–1) + Profesión (0–1) + Talento (0–1, 🟡)`
```text
Unit
├── Id, Faction, OriginSettlement          (pueblo de origen: cupo −1 al retirarse, I8)
├── BaseDefinitionId | LeaderDefinitionId
├── Equipment: ItemId?     Mount: HorseId? | PackAnimal?     Profession: id?     Talent: id? (🟡)
├── Hp, MovementLeft (Fixed4), Carry (Fixed4, ≤ capacidad), Abandonment (int)
├── Activity: Ready | Busy (Ocupado: trabaja o fabrica) | Reloading (Recargando) | Foraging (Forrajeando)
│            | Away (fuera del mapa: encargo) | Marching (reclutado en marcha, controlado por el sistema) | Retired (se retiró)
├── Supply:   Supplied (Abastecido) | Deployed (Desplegado) | Starving (Sin víveres)   ← calculado, no guardado
├── Hide: HideActive (Ocultarse), RangedRevealUntil (turno; bosque)          ← §5.8
└── Flags del turno: moved, attacked, foragedThisTurn, movedTilesBeforeAttack, foragedLastTurn, starvedLastTurn, didNotMovePrevTurn
```
- `UnitStatsCalculator.Compute(unit, config, auras)` = base + equipamiento + montura + profesión + talento + auras. Único lugar donde se suman. Cada estadística es `(valor fijo ?? base) + suma de bonos` (el Equipo de explorador *fija* la visión en 5 y el caballo suma 1); el rango es el mayor entre el de la base y el del equipamiento (decisión 23-10).
- **US-04 (decisión 23-10):** `Unit` mínima (`UnitId`, definición, `Faction`, casilla, composición, PV y «tiene órdenes») y `UnitRoster` con índice por casilla: rechaza dos unidades en la misma casilla con una clave de razón (I23). El resto de §6.3 (actividad, suministro, ocultación, banderas del turno) llega con US-05 y US-08. La selección (`SelectionState`, `Core/Selection`) es estado de interfaz, no de partida.
- No existe estado "muerto": a 0 PV la unidad **se retira** (§6.11). Los líderes se retiran a Tinta y **vuelven** tras `returnTurns` (3, `03_Balance` §5).
- Equipar / desequipar: solo en el Depósito o a 1 casilla; el objeto vuelve al inventario.
- 🟢 Profesiones fijas en las unidades iniciales; 🟡 adquiridas tras 5 turnos acumulados en el mismo trabajo.

### 6.4 Logística: raciones, abandono, forrajeo, marcha forzada (DA-21)
| Estado | Condición | Consumo (paso 1e) | Movimiento |
|---|---|---|---|
| Abastecido | En la zona de ciudad de **un pueblo con `isSupplyBase` controlado por el bando de la unidad** (Tinta en este escenario; decisión 23-10) (o bajo *Maestra de suministros*) | 0,5 de la reserva | Normal |
| Desplegado | Fuera, con carga > 0 | 1 de su carga | Normal |
| Sin víveres | Carga = 0 fuera de la ciudad | — | **1 casilla por turno** |
- **Carga máxima** 8 (arriero 20): ninguna operación la supera ni la deja negativa (I14).
- **Forrajeo:** orden del paso 2 solo si la unidad no se movió; queda *Forrajeando* y no puede moverse; se resuelve en el paso 3 según `TerrainDefinition.forageWorker` o `BuildingDefinition.forageWorker` (chacra, corral); armado × `armedForageFactor` (montaña: 0; agua: intransitable). **Siempre** marca +1 de abandono para 1f.
- **Abandono:** +1 por turno terminado sin víveres o forrajeando; no sube mientras come de la carga que dio el mando. **Solo se reinicia con abastecimiento del mando**: Depósito (a ≤ 1 casilla), Repartir del arriero, habilidades de Micaela. Cazar o forrajear **no** lo reinicia. Con abandono ≥ 4 (límite en config) la unidad se retira a su pueblo en 1f (−1 cupo permanente).
- **Marcha forzada:** cuesta 2 raciones de la carga → +50 % de movimiento ese turno; se rechaza si la carga < 2.

### 6.5 Economía: recursos y Depósito (DA-23, DA-45)
- `ResourceType { Food, Wood, Metal, Powder, Textiles }`; `ResourcePool` en `Fixed4` con tope por `ResourceDefinition`. **`ResourcePool` y Depósito son por facción, no una bolsa global** (indexados por `Faction`); en el MVP solo la rebelde tiene datos (decisión 24-10, base de DA-62).
- `ResourceCost` multi-recurso: `TrySpend(cost)` es **atómico** (o descuenta todo o nada) y nunca deja negativos (I2).
- `Depot`: inventario `ItemId → cantidad` (objetos: mosquetes, lanzas, huaracas, tacllas, lazos, martillos, monturas, alforjas…). Reserva inicial de Tinta: `03_Balance` §7.4 (ej.: 40 Comida, 10 Madera, 6 Metal, 12 Pólvora, 6 Textiles).
- La pólvora **no se produce**: solo stock inicial y encargos (§6.10).

### 6.6 Producción: `ProductionOrder` (DA-42)
```text
ProductionOrder
├── Item        : ItemRules          (costo, baseTurns, producedAt)
├── Building    : BuildingId + ranura
├── Worker      : UnitId (obligatorio, en la casilla del edificio; comunero, no líder; Artesano con martillo −1 turno; queda Busy hasta la entrega o la cancelación; la exclusión de líderes entra con #62, S4)
├── TotalTurns  : int   ← UNA VEZ al crear: max(1, baseTurns − bonoArtesano − logisticsCraftTurnReduction + penalizaciónImprovisada)
└── Remaining   : int   ← baja 1 en el paso 1c; en 0 entrega al Depósito y libera al trabajador
```
- Recursos **descontados al iniciar**; sin recursos → orden rechazada con razón. Cancelar: sin reembolso (coherente con DA-18, que sigue 🔶 abierta).
- `TotalTurns` es **inmutable** (I12): si Micaela se aleja o llega después, la orden no cambia.
- Ranuras: Herrería 1; 🟡 herrería improvisada = otra ranura con +1 turno. 🟢 Una orden por ranura; cola encadenada 🟡.
- El trabajador comparte con `TileWork` la regla de **un trabajador por casilla** (I11): en el Obraje, trabajo en bucle de Textil o fabricación, nunca las dos cosas (decisión 26-11).
- Una orden creada en T con `TotalTurns = N` entrega al inicio de **T+N** (nunca antes, I7). La previsualización "Listo en N turnos" usa la misma función.
- `ActionQueue` de v1 desaparece como concepto de juego; `ProductionOrder`, `TileWork`, `Construction`, `Errand` y la cría comparten internamente un contador `TurnCountdown`.

### 6.7 Trabajo en bucle: `TileWork` (DA-46, DA-47)
```text
TileWork (vive en la CASILLA, no en la unidad)
├── Worker        : UnitId          (queda Busy: no se mueve ni combate)
├── CycleTurns    : int             ← calculado al iniciar el ciclo (Micaela logística −1, Constructor −1; mín. 1)
├── Progress      : int             ← +1 en el paso 1d
└── YieldSnapshot : ResourceBundle  ← calculado al iniciar el ciclo (profesión +50 %, Micaela recolección +1)
```
- Al llegar `Progress == CycleTurns`: entrega `YieldSnapshot` (a la reserva; la caza de vizcachas y la **recolección de frutales** van a la carga de la unidad, con tope). Si el nodo tiene **stock**, el snapshot se limita al stock restante y se descuenta; con stock 0 el trabajo termina y la unidad queda libre (el nodo sigue en la casilla, agotado). Mismo mecanismo que el stock de madera de la tala: una sola lógica de stock para ambos, `Progress = 0` y **se toma un nuevo snapshot** para el ciclo siguiente. El trabajo sigue en bucle sin nueva orden.
- **Anti-abuso:** (1) snapshot al iniciar el ciclo; (2) si el trabajador se va o se cambia, `Progress = 0`; (3) **un solo trabajador por casilla** (I11); (4) el trabajador puede dejar el trabajo cuando quiera, perdiendo el progreso.
- **Orden (#9, decisión del humano, 26-11):** la casilla 11 del panel es *Trabajar* si la unidad está libre y *Dejar el trabajo* si está trabajando; es la única orden habilitada de una unidad Ocupada por trabajo en bucle. Una unidad Ocupada por una orden de fabricación se libera cancelando la orden (#32).
- **Dónde viven los valores (#9, decisión del humano, 26-11):** un mismo bloque `{cycleTurns, yield, toCarry}` junto a su fuente: la habilidad `Production` o `Extraction` del edificio (chacra, corral, corral de Tinta, obraje, casa del corregidor), el `ResourceNodeDefinition` del recurso que se trabaja sin edificio (frutales, vizcachas, rebaños fuera de la ciudad) y el `CoverDefinition` del bosque (tala). Si la casilla tiene edificio, mandan los valores del edificio. La cosecha solo se trabaja en una Chacra (02 §4.1). Sin ids de contenido en el código.
- **Bonos y dueño (#9, decisión del humano, 26-11):** primero la profesión (`yieldMultiplier`, a todo lo que rinde, redondeo hacia abajo), después Micaela de la recolección (+1 Comida, solo chacras y corrales; el rebaño fuera de la ciudad no lo recibe); Micaela logística −1 turno al ciclo del Obraje y de la Casa del corregidor (mín. 1). Un edificio con dueño (en zona de asentamiento) solo lo trabaja su bando; un edificio sin dueño, el recurso suelto y el bosque, cualquiera. La caza y la recolección entregan a la carga de la unidad (tope `rationCapacity = 8`; consumo y abandono con #30).
- Requisitos: herramienta correcta (`EquipmentDefinition.grantsWork`: taclla → cosecha, lazo → rebaño, hacha → tala, pico/martillo → desmantelar; caza y **recolección**: sin herramienta, cualquier unidad) y la casilla adecuada. Corral fuera de la ciudad: sin textiles. Recolectar frutales **no** suma abandono (a diferencia de forrajear, `03_Balance` §7.3).
- **Stocks finitos:** `Tile.WoodStock` (ej. 30, pintado en el editor): entrega `min(snapshot, stock)`; con 0 ya no se puede asignar tala, pero **el bosque sigue** (defensa, ocultamiento). Casa del corregidor: contador de lotes del `Building` frente a `maxLots` (máx. 6; nombre de 03 §7.5, decisión 26-11). 🟡 Regeneración de madera.
- Rendimientos y ciclos: `03_Balance` §7.5 (ej.: chacra ciclo 3, +8 Comida).

### 6.8 Edificios y obras (DA-27, DA-31, DA-33)
- `BuildingDefinition` = restricciones de colocación (§5.5) + **lista de habilidades** (`Production`, `Fabrication(slots, turnPenalty)`, `Equip`, `Resupply`, `Stable`, `Errand`, `Extraction(maxLots)`, `PackAnimals` (solo `corral_tinta`, sin lógica en #31: tomar un animal para formar el arriero es #35; decisión 26-11), vacía para la iglesia y la base de mando) + prefab. Agregar una habilidad a un edificio = agregar un elemento a la lista.
- `Construction { def, remainingTurns, builder }` avanza en 1d y se convierte en `Building`. 🟢 La estructura existe (los edificios iniciales se cargan como `Building`); construir durante la partida es 🟡 (herrería improvisada, tambos, senderos con el Constructor).
- Edificios 🟢: Chacra, Corral, Depósito, Herrería, Establo, Obraje, Casa del corregidor, Tambo, Iglesia (solo visual), Pueblo, Base de mando. **El Pueblo no es un `BuildingDefinition`: se modela como `Settlement`** (decisión 26-11). Un edificio es **propio** si su bando controla el pueblo de la casilla (`Settlement.Control`); fuera de toda zona no tiene dueño (decisión 26-11).

### 6.9 Caballos (DA-34)
```text
Horse { Id, Location: InStable | Mounted | Loose | Led, Tile?, RiderId?, LeaderArrieroId?, Saddled }
```
- `Led` (en reata) es el caso "suelto pero atado a un arriero"; un caballo está en **exactamente un** lugar (I17).
- **Ensillar:** en el Establo, consume una montura del Depósito; queda ensillado para siempre.
- **Montar:** en el Establo, o en la casilla/adyacente de un caballo suelto **ensillado**; exige `MovementLeft > 0` (`horse.noMovement`) y consume el movimiento restante, dejando `MovementLeft` = `mountMoveBonus` (2; el bonus de la montura en los datos) para el resto del turno (decisión del humano, 29-11); marca `Unit.MountedThisTurn`, que se limpia al empezar el turno del bando, y con ella desmontar se rechaza (`horse.justMounted`) (decisión del humano, 29-11, Q16). **Desmontar:** en cualquier casilla, sin costo de movimiento → `Loose` allí; el movimiento que queda se limita al de a pie, `min(restante, a pie)` (decisión del humano, 29-11); dentro de la zona de un pueblo con Establo propio → `InStable` (se guarda solo; decisión del humano, 29-11). Montar o desmontar no reinicia el límite de un ataque por unidad y turno (I24).
- **Reata (#35, decisión del humano, 29-11):** arriero a ≤ 1 casilla de caballos sueltos lleva hasta 2 (movimiento −1); los suelta o los guarda en el Establo. #34 deja el estado `Led` y `LeaderArrieroId` en el registro, sin reglas.
- **Captura** (`HorseCaptureRule`, paso 4): caballo `Loose` sin unidad rebelde a ≤ 1 casilla en cuya casilla termina de moverse una unidad realista → **sale del mapa** (decisión del humano, 29-11; 03 §7.6). En el Establo nunca se captura.
- **Cría** (paso 1g): +1 caballo cada 4 turnos pagando 3 Comida **al iniciar el ciclo**; tope 6 caballos `InStable` en ese Establo (decisión del humano, 29-11); sin comida o con el Establo lleno el ciclo no empieza ni se paga [D]; con el Establo lleno avisa una vez (`horse.stableFull`) [D]; nace sin ensillar. Los caballos no consumen raciones.
- Realistas: solo caballos; su IA no desmonta.
- **Carga (decisión del humano, 29-11; se implementa en #58):** el +2 de ataque con ≥ `chargeMinTiles` casillas cuenta solo las casillas que la unidad hizo montada en ese turno; con los 2 que deja montar puede cargar en el turno en que monta si los usa. Si hace falta, `Unit` lleva un contador de casillas montadas que se limpia al empezar el turno (#58).
- **Órdenes (#34):** casilla 6 = `MountAction` (Montar ⇄ Desmontar, sin objetivo). Clic derecho sobre un caballo propio suelto y ensillado en la casilla de la unidad o al lado → `MountCommand`, que ejecuta `CommandExecutor` con `HorseRiding.TryMountAt` (TC-CMD-06). Riesgo de captura: `HorseCaptureRule.IsAtRisk` (suelto y sin unidad propia a ≤ `horseGuardRange`).
- **Vista (#34):** `LooseHorseViews` muestra cada caballo `Loose` con un prefab de `UnitVisualSettings.looseHorsePrefabs` (los ensillados `PF_Unit_Caballo_Ensillado_01/_02/_03`, uno por pelaje). El pelaje se elige de forma estable por `HorseId` (`HorseCoat`: id módulo la cantidad), es solo variedad y no lleva ids en el código (decisión del Planificador, 29-11). Aplica `unitVisualScale` al hijo `Visual`; sin prefab, cápsula greybox. Encima lleva la herradura (`horseMarkerSprite`, ART-U14), teñida del color del dueño o de ámbar con riesgo de captura (07 §6.3.3). La lista desplegable de caballos sueltos (13 §256) es de #33.

### 6.10 Arriero y encargos (DA-22, DA-31)
- **Arriero** = comunero + alforjas + animal de carga (burro o mula, estético por RNG). Movimiento 5, carga 20 (`03_Balance` §7.6).
- **Repartir** (1 vez por turno): llena hasta 8 la carga de las unidades adyacentes desde la suya y **reinicia su abandono**. Se recarga en el Depósito desde la reserva.
- **Encargo de pólvora** (`Errand { tambo, arriero, remaining, yieldSnapshot, delayed }`): en el Tambo, el arriero con alforjas pasa a `Away` (sale del mapa); en 1g `remaining−1`; al llegar a 0 vuelve junto al tambo con la pólvora. Si en 1g la alerta realista ≥ umbral y aún no se retrasó → `remaining += 2` (una sola vez). **Un encargo a la vez por tambo** (I18).

### 6.11 Combate (DA-43, DA-49, DA-58)
```text
Daño = max(1, Ataque + Σ bonosAtaque − Defensa − Σ bonosDefensa)
```
- `CombatResolver.Preview(ctx)` devuelve `CombatPreview` (daño, contraataque, **lista de modificadores aplicados** con su clave de texto) **sin tocar el estado**; `Resolve(ctx)` llama a la misma función y aplica. Previsualización = resultado.
- **Tubería de modificadores:** `IReadOnlyList<ICombatModifier>` construida por `ModifierFactory` a partir de `GameBalanceConfig.combatModifiers` (id, valor, activo). Cada modificador: `int Evaluate(CombatContext)` y `Side` (ataque del atacante / defensa del defensor). Desactivar o cambiar uno = editar datos.

| Modificador (id) | Regla | Origen |
|---|---|---|
| `relief_defense` | + defensa del relieve del defensor (colina +1, montaña +2) | P-02 §12.2 |
| `ranged_high_ground` | +1 ataque a distancia desde relieve más alto | P-02 §8.2 |
| `forest_defense` | +1 defensa en bosque | P-02 §8.2 |
| `river_crossing` | −2 al atacante que ataca **a través de** una arista con río: la arista compartida entre atacante y objetivo adyacentes (decisión 07-10-2026, reemplaza la interpretación "desde una casilla `isRiver`"). **Solo ataques entre casillas adyacentes** (cuerpo a cuerpo o a distancia 1): los ataques a distancia ≥ 2 no tienen esta penalización (decisión de planificación 07-10) | P-02 §8.2 |
| `fortified` | +1 defensa si el defensor no se movió el turno anterior | P-02 §8.2 |
| `flanking` | +1 ataque por cada aliado adicional adyacente al objetivo | P-02 §8.2 |
| `cavalry_charge` | +2 ataque si el jinete se movió ≥ 2 casillas antes de atacar | P-02 §8.2 |
| `cavalry_in_forest` | −1 defensa al jinete defensor en bosque | P-02 §8.2 |
| `tile_fortification` | + `Tile.DefenseBonus` (Cusco +2, Sacsayhuamán +3) | DA-49 |
| `military_training` | Realistas: +1 ataque, +1 defensa | P-01 §5.2 |
| `aura_*` | Túpac Amaru a pie, Lealtad a la corona, Comandante del ejército realista (leídos de `AuraRegistry`) | §6.12 |
- **Recarga** (DA-25): el mosquetero rebelde que dispara en T queda *Recargando*; no puede disparar en T+1; en el paso 1h de T+2 vuelve a *Listo* (`reloadTurns` = 1 en datos). El realista no recarga.
- **Contraataque:** si el defensor sigue en pie y tiene al atacante en su rango.
- **Retirada** (`RetreatRule`): a 0 PV la unidad **se retira** (nunca "muere"): rebelde → sale del mapa, −1 cupo de su pueblo (I8); líder → Tinta y vuelve en N turnos; realista → sale del mapa. Estadísticas por equipamiento: `03_Balance` §4 (🔶 `DA-58`).

### 6.12 Líderes, auras y habilidades (DA-28, 32, 35, 36, 50)
- `AbilityDefinition` (aura / activa / pasiva) con `range`, `cooldownTurns`, `maxUses` (0 = sin límite); `AbilityState { cooldownRemaining, usesLeft }`. Una habilidad en recarga o sin usos se muestra deshabilitada con razón.
- **Auras**: `AuraRegistry.Rebuild()` en el paso 1b registra, por líder, qué unidades están en rango **en ese momento**; el bono vale todo el turno aunque la unidad salga, y no lo recibe quien entra después.
- **Túpac Amaru:** la forma la decide el caballo. A pie: *Defensor acérrimo* (+1 ataque/+1 defensa, r1). A caballo: *Líder carismático* (+1 movimiento, r2; se suma en 1h). Habilidad **"Tomar la plaza"** (§6.15).
- **Micaela Bastidas:** un modo activo (`MicaelaMode { Logistics, Harvest, Supplies }`); cambiarlo consume su acción. r2. *Logística*: −1 turno (mín. 1) al **crear** órdenes/ciclos en edificios de procesamiento. *Recolección*: +1 en el **snapshot** del ciclo. *Suministros*: unidades en rango consumen como Abastecidas y su abandono no sube.
- **Tomasa Tito Condemayta** 🟢: visión 4, movimiento 5; **Convocar** (§6.13), recarga 3.
- **Pumacahua** (IA): *Movilización* (§6.14) y *Lealtad a la corona* (+1 defensa en la zona del Cusco).
- **Avilés** (IA, llega en T50): *Comandante del ejército realista*, +3 ataque en la zona del Cusco (valor en config; se puede probar +5).

### 6.13 Reclutamiento (DA-37, DA-50)
- Cada pueblo tiene un `NeutralPool` (cupo del editor); los neutrales se vuelven visibles al explorar el pueblo.
- **Contacto:** cualquier unidad propia que termina su movimiento adyacente a neutrales visibles recluta 1 (cupo −1). El reclutado queda `Marching` y va a Tinta por A* con +2 de movimiento (paso 1g); al llegar, `Ready` sin equipamiento.
- **Convocar** (Tomasa, en un pueblo neutral): recluta 2 de su cupo y el pueblo pasa a **Neutral aliado**.
- **Pueblo aliado:** envía 1 comunero a Tinta cada 5 turnos mientras le quede cupo (contador por pueblo en 1g).

### 6.14 IA realista (P-01 §13.8, DA-55)
Determinista y sin trampas: procesa las unidades en orden de `UnitId`, solo conoce `VisibleUnits(Realist)` (visión + ocultación, §5.8, I21), elige sus órdenes con el mismo `GetAvailableActions` que el jugador (§6.22) y usa el mismo `CombatResolver`. Sus rutas se ejecutan casilla a casilla con parada por emboscada (§5.6). El **vigía** realista detecta ocultos a 2 casillas (🔶, config).
| Modo | Comportamiento |
|---|---|
| `Garrison` | Se queda en la zona de su pueblo; ataca si una unidad rebelde entra en su rango |
| `Patrol` | Sigue su `PatrolRoute` del mapa (caballería del corredor) |
| `Detect/Alert` | Si ve una unidad rebelde y sobrevive el turno → `alertLevel + 1` (afecta encargos y comportamiento) |
| `Attack` | Ataca al objetivo en rango con mejor previsualización (desempate por `UnitId`) |
| `Defend` | En la zona del Cusco, se mantiene en posición fortificada |
- **Movilización** (Pumacahua): si hay ≤ 2 realistas en la zona del Cusco → aparecen 2 auxiliares de Chinchero (lanza) en la ciudad; recarga 8, máx. 3 usos, cupo total 6.
- **Refuerzos pasivos** (DA-55): cada pueblo realista **con guarnición** genera 1 unidad cada N turnos (N = 8), con tope de unidades vivas por pueblo (3); **se corta** cuando el pueblo deja de ser realista. Generan Oropesa y Paruro (desde T8); Chinchero y el Cusco no generan. Guarniciones iniciales en `03_Balance` §10.1; valores en §10.2.
- **Avilés** y su tropa aparecen por el calendario (T50), no por la IA.

### 6.15 Tomar el Cusco y finales (DA-38, 39, 41, 44)
**`CuscoCaptureRule`** (paso 3; es la instancia de `SettlementCaptured { cusco, Plaza | NoDefenders }`, ver §6.17):
- **Vía A — Proclamación en la plaza:** Túpac Amaru en la casilla Plaza de Armas, realistas en la zona del Cusco < 2 (config) y usó "Tomar la plaza" este turno.
- **Vía B — Ciudad despejada:** 0 realistas en la zona del Cusco.
Al cumplirse: `Cusco.TakenTurn = Turn`, `Cusco.Via = A|B`. La ciudad nunca se destruye (I1).

**`EndingEvaluator`** (paso 5), en este orden:
1. Cusco tomado en `t < 2L` → **Final 2** (*Rápido y decidido*).
2. Cusco tomado en `2L ≤ t ≤ 3L` → **Final 3** (*La batalla del Cusco*).
3. `ArmyDissolvedRule`: unidades rebeldes en el mapa (sin líderes) + reclutados en marcha < `minArmySize` (config, ej. 3) → **Final 1, variante "el ejército se disolvió"** (final anticipado; no hay pantalla de derrota).
4. `Turn == 3L` sin tomar el Cusco → **Final 1** (*Pumacahua y Avilés repelen el cerco*).
5. Si no, `Turn + 1`. Se devuelve **exactamente un** final (I19).

`EndingDefinition` (P-02 §3.1): rótulo **"Final histórico"** (1) o **"Final alternativo (contrafactual)"** (2 y 3); ilustración **obligatoria**, cinemática **opcional** (si existe se reproduce antes y se salta con `Esc`); `statsToShow` desde `GameStats`. Luego la pantalla de 2 columnas "Lo que ocurrió" (`04_Guion`).

### 6.16 Control territorial (DA-54)
- `SettlementControl { Rebel, Realist, Neutral, NeutralAllied }` por pueblo; el Cusco es realista hasta tomarse (estilo propio de objetivo).
- Transiciones: Neutral → NeutralAllied (Convocar); Realist → Rebel en el paso 3 cuando hay una unidad rebelde en la zona y ninguna realista (regla técnica [D], a confirmar en `02_LDD`); al pasar a Rebel se cortan sus refuerzos.
- La vista toma color, patrón y estandarte de `FactionDefinition` (colores = datos):

| Estado | Borde | Forma (anti-daltonismo) |
|---|---|---|
| Cusco (objetivo) | Ocre dorado | Doble + estrella; relleno índigo mientras sea realista |
| Realista | Índigo `#2F4B7C` | Continuo + rombo |
| Neutral | Gris | Punteado |
| Neutral aliado | Terracota claro | Rayas + icono de comunero |
| Rebelde | Terracota `#A5533A` | Continuo + círculo |

### 6.17 Objetivos y eventos por condición
- `ObjectiveSystem` (paso 3): lista ordenada `Hidden → Active → Completed`, contadores **monótonos**, nunca se completa dos veces (I3). Contenido por fase 🔶 `DA-56` (`02_LDD`).
- **Condición de captura como dato (decisión 23-10):** `SettlementCaptured { settlementId, mode: Plaza | NoDefenders }`, en `Domain/Endings`. La usan `EndingDefinition` y `ObjectiveDefinition` (DA-56): ningún final ni objetivo compara con el id de un pueblo escrito en el código. En este escenario: `cusco` con `Plaza` (vía A) o `NoDefenders` (vía B). Las implementan US-24 y US-26.
- `EventDefinition` para eventos no calendarizados (p. ej. ficha de la excomunión al visitar la iglesia): se disparan una vez y registran su causa.

### 6.18 Narrativa
Textos por **claves** (`letter_micaela_t20`, `ending_1_title`, `reason_no_tool`…) en un catálogo `TextCatalog` (ScriptableObject en Data), copiado a mano desde `04_Guion` (decisión 31-10). Las razones de validación también son claves. **Textos de interfaz (decisión 22-10):** la fuente es una tabla «clave `ui.*` → texto» en una sección nueva de `04_Guion` (§12 *Textos de interfaz*), que redacta el equipo con el vocabulario de `05` §9 y revisa el Planificador (representación y tono). Formato en tiempo de ejecución: `TextCatalog` (SO), fijado el 31-10. Generarlo automáticamente desde `04_Guion` queda para después del curso. **El agente de código nunca redacta textos.** **Catálogo en runtime (decisión 31-10):** `TextCatalog` (`ScriptableObject` en `Data`), copiado de `04_Guion`; una prueba comprueba que no falten claves. Una clave faltante se muestra como `⟦clave⟧` **también en la build** (decisión 31-10): la prueba impide que llegue a la demo.

### 6.19 Guardado 🔶 DA-15
Serializar `GameState` (incluida la semilla) a JSON. Recomendación: fuera del MVP. Alternativa barata: semilla + `CommandLog` (repetición determinista, útil también para reproducir bugs).

### 6.20 Presentación 3D
| Tema | Decisión |
|---|---|
| **Espacio** | Plano XZ; 1 unidad = 1 m. Hex *pointy-top* de ~2 m (el tamaño final se congela con DA-53 antes de meter arte) |
| **`HexLayout`** | Convierte `HexCoord ↔` punto del plano (centro del hex) con tamaño como parámetro. **Decisión 19-10 (US-02):** `HexLayout`, `TileVisualHash`, `RiverLayout` y `RoadLayout` viven en **`Presentation/Layout/`** en **C# puro** (sin `UnityEngine`, struct propia `PlanePoint`; las vistas la convierten a `Vector3`). Compilan en `tools/DomainTests` igual que `Core/Events` (basta con incluir la carpeta en el `.csproj` existente; si hiciera falta uno nuevo, se crea y se actualiza el CI) y sus pruebas, en `Assets/Tests/EditMode/Presentation/Layout/`, corren con `dotnet test` |
| **Relieve** | `ReliefHeights` (datos de Presentación): altura visual del prisma para plano/colina/montaña (valores de `07` §6.1.2: plano ~0,2 m · colina, cima ~0,4 m · montaña, cima ~0,9 m; borde 0,2 m). **Sin valores por defecto en código** (como `MapDefinition`, 17-10): los pone el humano en el `.asset` desde `07` §6.1.2. Junto a `ReliefVisualSet` va **`GridVisualSettings`** (SO de Presentación: prefabs y parámetros de árboles, caminos, río y rejilla superpuesta, decisión 19-10). Las unidades se apoyan en la altura de su casilla. El relieve es regla del Dominio; la altura es solo vista. **Son 3 mallas** (plano, colina, montaña) |
| **`TileView` con anclajes** | Instancia la malla de relieve y, sobre ella, **detalles**, **árboles** y **unidad/edificio** en los `Empty` exportados en el FBX: `anchor_center` (1), `anchor_decor_01…05` (detalles de `TerrainDefinition.detailProps`; los cultivos se instancian en `anchor_decor` desde `ResourceNodeDefinition`; los frutales, con conteo por especie, cuando existan ART-T18/T19) y `anchor_tree_01…04` (árboles, solo con cobertura bosque; hacia el borde). Así todo sigue la altura y la forma del relieve (`07` §6.1.2b). Con edificio: instancia el `visualPrefab` del `BuildingDefinition` en `anchor_center`, mirando a +Z (no gira con el relieve), y no llena `anchor_decor`. Las plantas del cultivo van en los `anchor_crop_NN` del edificio; sin edificio, en `anchor_decor` (#49, decisión del humano, 26-11); en no explorado oculta el edificio si la casilla no tiene zona de asentamiento (`07` §5.4) |
| **Variantes de malla** | `ReliefVisualSet` (ScriptableObject de Presentación): por relieve, una **lista** de prefabs (hoy 1 elemento). `TileView` elige variante `k = Pick(coord, n)` y rotación `60°·Pick(coord', 6)` con `TileVisualHash`: **hash entero propio** sobre (q, r) (p. ej. SplitMix64 de `q·73856093 ^ r·19349663`), **nunca** `GetHashCode()`/`HashCode` de .NET, que cambia entre ejecuciones. Es solo vista: no entra en `GameState` ni en el guardado. Contrato de las variantes: `07` §6.1.2. Parte de US-02 (la lista y la elección; las variantes de arte llegan en S5) |
| **Tinte de tapa** | Cada forma de relieve tiene **2 ranuras de material** (0 = tapa, 1 = laderas), ambas `mat_palette`. La tapa usa la celda **blanca "Tapa"** de la paleta (`07` §3.3) y `TileView` la tiñe con `renderer.SetPropertyBlock(mpb, 0)` desde `TerrainDefinition.paletteColor`; las laderas (gris piedra) no se tiñen. Con ~450 casillas el costo de MPB (sale del SRP Batcher) es aceptable; si se nota, alternativa: color por vértice o GPU instancing con `_BaseColor` por instancia |
| **Rejilla (overlay)** | `GridOverlayView`: las tapas no tienen bisel (`07` §6.1.2), así que la rejilla no es geometría: se dibujan líneas finas de hexágono siguiendo la altura de cada casilla, **solo** durante la previsualización de movimiento, con una unidad seleccionada y al alternar con `G`. Parte de US-02 |
| **Ríos** | `RiverView` (decisión 15-10): por cada casilla, solo los bits **E, NE y NW** de su `RiverMask` (las otras tres aristas las dibuja la vecina: cada arista **una sola vez**) → una instancia de `riv_segmento_01` en el **punto medio de la arista**, giro Y = 90° / 30° / −30°, a la altura del borde común (~0,2 m). **Sin uniones ni lógica de vértices**: los extremos redondos forman codos y confluencias. El cálculo (posición, giro) va en una función pura `RiverLayout` probada en EditMode. Se redibuja con el evento de cambio de la casilla y sus vecinas (`07` §6.1.8) |
| **Selección (picking)** | Con perspectiva el rayo ya no es vertical y debe respetar la altura de cada casilla. **Opción elegida: rayo contra la altura de la cima de cada casilla** (sin física): intersección con el plano de **cada altura de relieve** (3), de la más alta a la más baja → `HexLayout.WorldToHex()` con redondeo cúbico; se acepta la primera casilla cuya **altura de cima ≥ altura del plano** (si es igual, el rayo tocó su cima; si es mayor, entró por su pared lateral). **Por qué:** 3 intersecciones, sin colliders que reconstruir al pintar el mapa, misma función en juego y editor, fácil de probar (TC-CAM-04). Limitación: un rayo muy rasante que cruza una pared entre dos planos puede dar la casilla vecina; con inclinación ~55° y las alturas de `ReliefHeights` no ocurre. **Alternativa** si TC-CAM-04 falla: un único `MeshCollider` sobre una malla de alturas fusionada de baja resolución (`Physics.Raycast` + `WorldToHex` del punto de impacto desplazado ε hacia dentro de la normal). **Sin colliders por hex** |
| **Cámara** | **Cinemachine 3**, perspectiva con **inclinación fija ~55°** y **FOV ~30–35°** (casi isométrica, conserva la lectura del relieve). Zoom por altura con **curva de inclinación** (más cerca = un poco más baja), límites de zoom y del mapa; WASD, arrastre con botón central, bordes de pantalla opcional. **Q/E**: rotación en **pasos de 60°** alineados al hexágono (P1); WASD y picking relativos a la rotación. Valores en un asset de cámara (datos de Presentación). 🟡 **Siluetas** de unidades tapadas por el relieve (URP *Render Objects*). Alternativa: ortográfica (un solo ajuste de Cinemachine; se compara en T-01; el relieve se ve plano). **Decisión 21-10:** API de Cinemachine 3.x (`Unity.Cinemachine`, `CinemachineCamera`), sea cual sea el número de versión del paquete; lógica pura en `RtsCameraModel` y `HexPicker` (`Presentation/Camera` y `Presentation/Layout`), valores en `CameraSettings` (SO, sin defaults en código). La entrada sale por eventos C# de Presentación: `HexHovered` y `HexClicked(coord, botón)`; no son `DomainEvent`. |
| **Panel de órdenes** | `CommandPanelView` (abajo en el centro, junto al panel de selección; **decisión 22-10**): se **construye desde** `GetAvailableActions(unidad, estado)` (§6.22), un botón por acción, deshabilitado con tooltip de la razón. **12 casillas fijas** (fila 1: **1** Mover · **2** Atacar · **3** Fortificar · **4** Patrullar *reservada*; fila 2: **5** Forrajear ⇄ Abastecerse · **6** Montar/Desmontar · **7** Equipar material · **8** Marcha forzada; fila 3: **9** Ocultarse · **0** Repartir carga · **-** Trabajar · **=** Construir *reservada*) **+ 3 de líder** (**F1 F2 F3**; solo existen para líderes). Cada orden va siempre en el mismo lugar; *Patrullar* y *Construir* **no se dibujan mientras no existan**. **Los atajos se leen de `InputAction`s (nunca de `KeyCode`)**, con esas teclas por defecto, sin conflicto con `WASD`, `Q`/`E`, `G`, `O`, `C`, `Tab`, `Espacio` ni `Esc` (TC-CMD-03); la pantalla de reasignación (`PerformInteractiveRebinding` + JSON) queda en el backlog post-curso (`10` §11). Botón + clic en objetivo = orden explícita; `Esc` cancela. Clic derecho → `DefaultActionResolver` |
| **Vistas** | `TileView`, `RoadView`, `UnitView`, `BuildingView`, `HorseView`, `TerritoryBorderView`: **solo** escuchan eventos del `EventBus`; nunca modifican `GameState`. `BuildingView`: componente del prefab del edificio, que `TileView` instancia (#49); en S3/S4 recibe Activo, alineación y captura. `UnitView` cambia el prop de la mano al recibir `UnitLoadoutChanged`: instancia el `_handProp` del equipamiento como hijo del hueso de la mano, cuyo nombre es un dato de `UnitVisualSettings` (`handBoneName`); sin `_handProp` no muestra nada (#37, decisión del humano, 28-11). **Escala visual:** un solo dato por categoría, `unitVisualScale` en `UnitVisualSettings` (0,5) y `buildingVisualScale` en `GridVisualSettings` (0,24); la vista (`UnitView`, `TileView`) los aplica al hijo `Visual` al instanciar y los prefabs quedan a 1. `Animator.speed` sigue usando `unitVisualScale` (07 §5.3). El arma en la mano compensa solo la escala de importación del rig y hereda la de la unidad. `faunaVisualScale` llega con el Issue de la fauna (G10) (#37, decisión del humano, 28-11) |
| **Caminos** | `RoadView`: una pieza **centro** + un **rayo** por bit de `RoadMask`, rotado 60° × dirección; dos juegos de piezas (sendero, camino real). Se redibuja con el evento **`TileChanged`** de la casilla y sus vecinas. Si `GridVisualSettings` no trae prefabs de camino, genera piezas greybox por código (respaldo hasta ART-T06). **Decisión 19-10:** `GridVisualSettings` guarda una **lista** de prefabs de centro y de rayo por nivel (hoy 1 o vacía) y `RoadView` elige con `TileVisualHash` (sal propia para caminos), igual que `ReliefVisualSet`; las variantes de arte llegan con ART-T22 (S5). Todo prefab referenciado es un **prefab envoltorio** con `mat_palette` (`07` §5.1), nunca un `.fbx` |
| **Evento de cambio de casilla (decisión 19-10)** | Un solo **`TileChanged : DomainEvent`** en `Domain/State`, con `Coord` y banderas `TileLayers` (Terreno, Relieve, Cobertura, Recurso, Camino, Río, Edificio). Sustituye a `RoadChanged`. Lo publican el editor (US-12) y los sistemas que cambien la casilla; en US-02 solo el sandbox |
| **Territorio** | `TerritoryBorderView`: recorre las aristas exteriores de la zona del pueblo y dibuja el borde con el patrón y color de `FactionDefinition` + icono de estandarte; se actualiza con `ControlChanged` |
| **Greybox** | Cada prefab tiene un hijo **`Visual`**: prisma de color de paleta (relieve/terreno), cápsula (unidad), cubo (edificio). En greybox, `TileView` ya expone los anclajes (aunque sean `Transform` vacíos) para que el FBX final los reemplace. El FBX final reemplaza al hijo sin tocar código |
| **Animación** | `UnitView` traduce estados → Animator: `Idle`, `Moving`, `Busy` (`work`), `Attacking`, `Reloading` (opcional), `Retired` (`retreat`). Sin animaciones por terreno (DA-52): velocidad, altura y efectos (salpicadura en río, polvo en puna 🟡). El movimiento visual interpola entre centros; la lógica ya terminó |
| **Unidades como grupo y corral (#179)** | `FlockView` (caballos guardados en el corral del Establo, G10 fase 1) y `UnitGroupView` (cada unidad como grupo de figuras, G9), con `FlockSettings` (Presentation/Config). Solo vista; determinista con paso fijo de 1/30 s y `TileVisualHash` (stream propio) más los ids; sin `System.Random`; la selección en la raíz; un solo escritor de MPB por figura (decisión del Planificador, 29-11). La lógica pura vive en `Presentation/Motion` (`Flock`, `FormationSlots`, `FigureCount`, `StableHerd`) y se prueba con `dotnet test`; los PV de las figuras salen de `UnitHealthSource`, que hoy devuelve el máximo y #58 conectará al daño. **Contrato con `AC_Caballo`:** el estado `walk` no tiene transiciones (reservado para G10 desde #65); `FlockView` pasa el caballo del corral entre `walk` e `idle` con `CrossFade` y deja `Speed` en 0, así no entra en `run` (el movimiento entre casillas). **Escalas (decisión del humano, 30-11):** las figuras del corral miden en el mundo lo mismo que un caballo suelto (`unitVisualScale`); `FlockView` las crea en el mundo, como hijas suyas y no del `Visual` del edificio, y los `anchor_flock_NN` solo dan las posiciones, así ni la escala ni la orientación dependen de la jerarquía importada del edificio; los cultivos (`anchor_crop`) siguen heredando la del edificio. Los líderes usan `leaderVisualScale` (0,35) y se ven con 1 figura, sin grupo; se reconocen por la lista `UnitVisualSettings.leaderUnits` (provisional; #62 (líderes) puede reemplazarla por su tipo de líder). **Límite:** `FlockView` no escucha la destrucción ni la captura de edificios; hoy no ocurre en el MVP. Si se añade, debe escuchar ese cambio para retirar las figuras |
| **Niebla visual** | `TileView` cambia su `MaterialPropertyBlock` según `Unexplored/Explored/Visible` (MVP: multiplicador de color desde un asset de Presentación `FogVisualSettings`; los ríos usan el estado más conocido de las dos casillas de su arista (regla pura en `Presentation/Layout`, probada con `dotnet`); `FogView` actualiza también las aristas de las vecinas de las casillas cambiadas (decisión 29-10)). **S5 (ART-T21, opción B):** `FogTextureWriter` escribe una textura global de niebla (1 texel por casilla) desde `VisibilityMap` cuando cambia, y el shader de terreno la lee por posición XZ; se retira el MPB de niebla. Si no llega al 18 nov: regla de arista en `RiverLayout` (opción A, `07` §5.4). En **no explorado** desactiva los hijos de detalle, árboles, recurso y edificios que no son de asentamiento; quedan relieve, tapa, río, camino y asentamientos (`07` §5.4, decisión 16-10). Unidades enemigas y caballos en casillas no visibles, y unidades enemigas fuera de `VisibleUnits` (ocultas, §5.8), se ocultan (`renderer.enabled = false`); la propia unidad oculta, semitransparente + icono de ojo cerrado |
| **Tinte por `MaterialPropertyBlock` (nota 24-10)** | **Un solo escritor de `MaterialPropertyBlock` por renderer.** Un componente (p. ej. `RendererTint`) compone **tinte × niebla** por ranura (unidades: ranuras 1 y 2; terreno: ranura 0) y escribe `_BaseColor` **una sola vez**. Las vistas le piden "tinte" y "estado de niebla"; **nunca** llaman a `SetPropertyBlock` directamente. `FogStateTest` y `TerrainTintTest` son de Sandbox y se retiran. Aplica a US-05 y US-06. `EquipmentDefinition.showsPoncho` (`bool`, dato) se agrega cuando toque `EquipmentDefinition` |
| **Rendimiento** | ≤ 150 k triángulos; material compartido (GPU instancing / SRP Batcher); sombras de baja resolución (§11) |
| **Finales y cinemáticas** | `EndingView`: si `EndingDefinition.cinematic` existe, `PlayableDirector` y luego ilustración; si no, ilustración + texto. Saltable con `Esc` |

### 6.21 Editor de mapa (🟢 Núcleo, DA-29)
- `MapEditorWindow : EditorWindow` en `Presentation/Editor/` (asmdef **solo Editor**, §7.1). Dibuja la rejilla en la *Scene view* y pinta con **pinceles por capa**: Terreno · Relieve · Cobertura (+ stock de madera) · Recurso · Camino (nivel) · **Ríos (pincel de aristas: se pinta sobre la arista entre dos casillas y escribe el bit en ambas)** · Edificio inicial (validado con `PlacementValidator`, muestra la razón si no se puede) · Pueblo/zona (id, cupo, control inicial, guarnición, `generatesReinforcements`) · Zona de ciudad (Tinta, Cusco) · **Plaza de Armas** · `DefenseBonus` · Posiciones iniciales · Rutas de patrulla.
- Tamaño del pincel (1 casilla / radio 1–2), *Undo* de Unity, imagen de referencia de fondo opcional, y el cartel "Mapa a escala libre".
- Botones **Validar** (`MapValidator`) y **Prueba de recorrido** (`RouteProbe` Tungasuca → Cusco con movimiento 2 y 3, informa turnos).
- La lógica de los pinceles vive en `Domain/Map/Authoring` como funciones puras sobre `MapSpec`, probadas con `dotnet test`; la ventana solo las llama (decisión 22-10).
- Guarda en `MapDefinition` (lista serializable de `TileData`). Los caminos se redibujan al pintar (misma `RoadNetwork` del Dominio).

### 6.22 Acciones disponibles, panel de órdenes y clic derecho (DA-61)
Una sola fuente de reglas para la UI, el clic derecho y la IA (namespace `TupacAmaru.Domain.Actions`).
```csharp
public interface IUnitAction {
    UnitActionId Id { get; }                                   // Move, Attack, MoveAndAttack, Hide, Forage, Resupply, Work, Equip, Distribute, Fortify, Mount, Interact, Ability… (Patrol y Construct reservados, sin implementar)
    ValidationResult CanExecute(Unit unit, ActionContext context);                    // disponible para la unidad (razón si no)
    ValidationResult CanTarget(Unit unit, HexCoord target, ActionContext context);    // válido sobre ese objetivo
    ICommand ToCommand(Unit unit, HexCoord target);                             // lo que se registra en CommandLog
}
IReadOnlyList<AvailableAction> ActionCatalog.GetAvailableActions(Unit unit, ActionContext context);  // (acción, ValidationResult), orden fijo
```
- **`ActionContext` (decisión 31-10):** parámetro mínimo del Dominio con el `UnitRoster`, la grilla, la consulta de visibilidad (`IVisibilityQuery`) y el `MovePlanner`. **Se sustituye por `GameState` cuando exista**; las firmas solo cambian en ese parámetro.
- `ActionCatalog` recorre las acciones registradas en orden fijo (datos: el equipamiento y el líder agregan acciones con `grantsActions` / `AbilityDefinition`). Una acción deshabilitada viaja con su `ValidationResult` (clave de razón) para el tooltip.
- `CommandValidator` usa las **mismas** `CanExecute`/`CanTarget`: lo que el panel muestra deshabilitado es rechazado con la misma razón (TC-CMD-09).
- **`Resupply` (Abastecerse, decisión 22-10):** acción de la unidad que ocupa la **casilla de *Forrajear*** cuando la unidad está a **≤ 1 casilla de un Depósito propio** (`resupplyRange`, `03` §7.1). Llena la carga hasta `rationCapacity` desde la reserva general y reinicia el abandono a 0 (`03` §7.2); **sin costo de movimiento, 1 vez por turno y no termina el turno de la unidad**. La habilidad `Resupply` del Depósito queda como la regla que la habilita.
- **`Forage` en la ciudad (decisión 22-10):** `CanExecute` falla con la razón `forage.inCity` («En la ciudad se come de la reserva») en terreno Ciudad/pueblo o zona de ciudad (`03` §7.3).
- **Casillas reservadas:** `Patrol` (Patrullar del jugador, fuera del MVP, `10` §11) y `Construct` (🟡) no se registran en el `ActionCatalog` mientras no existan, y la vista **no dibuja** su casilla.
- **`DefaultActionResolver.Resolve(unit, target, context)`** (clic derecho) solo mira lo que el bando **ve**: casilla libre (o con enemigo no visto) → `Move` · enemigo visible → `Attack` si está en rango; si no, `MoveAndAttack` si alcanza el movimiento (con previsualización); si no, nada con razón · edificio propio → `Interact` (su habilidad) · caballo suelto ensillado → `Mount`. `Esc` cancela.
- **IA:** `RealistAI` genera candidatos con `GetAvailableActions` y los filtra por `VisibleUnits(Realist)`; nunca crea un `ICommand` que el validador rechazaría.
- **`MoveCommand` y `CommandValidator` mínimos desde US-05; `CommandLog` después** (decisión 25-10): el movimiento pasa por la misma validación que usarán el panel (US-30) y la IA; el `CommandLog` queda para el Issue de determinismo (I15).

### 6.23 Mensajes narrativos y estado del HUD (US-11)
- `MessageLog` (`Core.Messages`) escucha `MilestoneFired` en el `EventBus` y guarda `NarrativeMessage {Turn, TextKey, Args, Kind}`, del más reciente al más antiguo, con el número de no leídos. **Sin tope en el MVP** (decisión 31-10). Es estado de la interfaz, no de `GameState`.
- `Kind`: `Warning` (aviso previo, `IsWarning`), `Milestone` (hito) e `Info` (futuros: `UnitRetired`…).
- Un hito lleva su **clave base** (`E-00`). Un hito con variantes o parámetros se ve como `⟦clave⟧` o con el parámetro literal hasta que su historia aporte la variante y los valores. **De E-00 solo se muestra la clave base:** `E-00.carta` no entra en Z5a (dato [B], `DA-10`).
- `HudState` (`Core.Hud`): turno, fase, próximo hito y unidad seleccionada, actualizado por `TurnStarted`, `SelectionState.Changed` y `UnitMoved`; la vista no calcula nada por fotograma. Las 5 etiquetas de recursos de Z1 llevan «—» en lugar de la cifra hasta que exista la economía (S3).

## 7. Estructura de carpetas

El proyecto Unity vive en `TupacAmaru1780/`; los `.blend`, en `art-source/` (fuera de Unity, con Git LFS).
```text
TupacAmaru1780/Assets/
├── _Project/
│   ├── Scripts/
│   │   ├── Domain/                                   asmdef: TupacAmaru.Domain (noEngineReferences)
│   │   │   ├── Common/ Config/ Grid/ Map/ Pathfinding/ Vision/ Concealment/ Turns/ Commands/ Actions/
│   │   │   ├── Units/ Logistics/ Economy/ Buildings/ Horses/ Errands/ Combat/
│   │   │   └── Leaders/ Recruitment/ AI/ Territory/ Endings/ Objectives/ State/
│   │   ├── Data/                                     asmdef: TupacAmaru.Data
│   │   │   └── Config/ Map/ Economy/ Items/ Units/ Buildings/ Factions/ Narrative/
│   │   ├── Application/                              asmdef: TupacAmaru.Core
│   │   │   └── Game/ Turns/ Events/ Ai/ Narrative/ Endings/ Debugging/ Save/
│   │   └── Presentation/                             asmdef: TupacAmaru.Presentation
│   │       ├── Grid/ Units/ Fog/ Territory/ Camera/ Input/ UI/ Endings/ Audio/
│   │       └── Editor/                               asmdef: TupacAmaru.Presentation.Editor (solo Editor)
│   ├── Data/              (assets: Config/, Terrains/, Items/, Units/, Leaders/, Buildings/, Factions/, Maps/, Calendar/, Endings/)
│   ├── Art/  Models/ (Units/, Buildings/, Terrain/, Roads/, Props/ — solo .fbx) · Animations/ · Materials/ · UI/
│   ├── Cinematics/  Audio/  Text/  Scenes/  Prefabs/
├── Tests/
│   ├── EditMode/Domain/   (Dominio: corren en Unity y con dotnet)   asmdef: TupacAmaru.Tests.EditMode
│   ├── EditMode/          (Data, Core, validadores de assets)
│   └── PlayMode/          (integración)                              asmdef: TupacAmaru.Tests.PlayMode
```

### 7.1 Assembly definitions (dependencias permitidas)
```text
Domain  (noEngineReferences: true → C# puro)
  ▲
Data ── referencia Domain
  ▲
Core (capa Aplicación) ── referencia Domain, Data
  ▲
Presentation ── referencia Domain, Data, Core
Presentation.Editor ── referencia Domain, Data, Presentation   (includePlatforms: ["Editor"])
Tests.EditMode ── referencia Domain, Data, Core
Tests.PlayMode ── referencia todas
```
- La capa Aplicación usa **`TupacAmaru.Core`** para no chocar con `UnityEngine.Application`.
- **Excepción a "namespace = carpeta":** el código de `Presentation/Editor/` usa el namespace `TupacAmaru.Presentation.EditorTools`, porque un namespace terminado en `Editor` tapa la clase `UnityEditor.Editor`.

## 8. Convenciones de código
- Detalle en `docs/agentes/CODING_AGENT.md` §4–§5: identificadores en inglés, comentarios en español; `readonly struct` para valores pequeños; `sealed class` por defecto; un tipo por archivo.
- Sin números mágicos: valores en definiciones o `GameBalanceConfig` (citar `03_Balance`).
- Iterar colecciones del estado siempre en orden de `Id` (nunca depender del orden de un `Dictionary`/`HashSet`).
- Ramas y commits: `CONTRIBUTING.md` (Conventional Commits).

## 9. Invariantes (comprobadas por el sistema y por pruebas)

| # | Invariante | Módulo | Pruebas |
|---|---|---|---|
| I1 | El Cusco (su zona) no puede destruirse ni arrasarse | Grid, Endings | TC-INV-01 |
| I2 | Ningún recurso de la reserva ni la carga de una unidad es negativo | Economy, Logistics | TC-RES-04, TC-RAT-11 |
| I3 | Un objetivo completado no vuelve a activarse ni se completa dos veces | Objectives | TC-OBJ-04 |
| I4 | Cada hito del calendario (y cada evento) se dispara **exactamente una vez** | Turns | TC-TURN-07 |
| I5 | Un efecto condicionado no se aplica si su condición de cancelación se cumplió (T20 con preparación) | Turns | TC-TURN-10 |
| I6 | Una unidad `Busy`, `Away`, `Marching` o `Retired` no recibe órdenes del jugador | Commands | TC-ACT-04, TC-WORK-05 |
| I7 | Nada con duración (orden, ciclo, obra, encargo, cría) entrega antes de su turno | Economy, Errands | TC-ACT-02, TC-PROD-04 |
| I8 | Una unidad rebelde que se retira reduce el cupo de su pueblo de forma permanente (los líderes no) | Units, Recruitment | TC-ACT-07, TC-RAT-07 |
| I9 | Una habilidad en recarga o sin usos no puede usarse | Leaders | TC-LEAD-09 |
| I10 | Toda partida termina: final por el Cusco, final anticipado o Final 1 en `3L` (anti soft-lock) | Endings | TC-END-06, TC-END-07, SIM-01 |
| I11 | Una casilla tiene como máximo **un** trabajador | Economy | TC-WORK-04 |
| I12 | `ProductionOrder.TotalTurns` no cambia después de creada; sus recursos se descontaron al crearla | Economy | TC-PROD-01, TC-PROD-02 |
| I13 | Al terminar el paso 1f no queda ninguna unidad con abandono ≥ límite: se retiró | Logistics | TC-RAT-07 |
| I14 | La carga de una unidad nunca supera su capacidad (8; arriero 20) | Logistics | TC-RAT-10 |
| I15 | Determinismo: misma semilla + mismo `CommandLog` ⇒ mismo `GameStateHasher` | State | TC-INV-04, SIM-11 |
| I16 | Todo edificio del mapa cumple su `BuildingDefinition`; nada se construye en montaña | Buildings | TC-MAP-06, TC-MAP-11 |
| I17 | Cada caballo está en exactamente un lugar (Establo, montado, suelto o en reata) | Horses | TC-HORSE-08 |
| I18 | Un tambo tiene como máximo un encargo activo | Errands | TC-ARR-04 |
| I19 | El paso 5 devuelve como máximo un final y la partida no continúa después | Endings | TC-END-08 |
| I20 | Ninguna unidad "muere": a 0 PV se retira; los líderes siempre vuelven | Combat, Leaders | TC-COMB-13, TC-LEAD-08 |
| I21 | La IA nunca lee, elige como objetivo ni reacciona a una unidad que no esté en `VisibleUnits(Realist)` | AI, Concealment | TC-HIDE-11, TC-HIDE-13, TC-AI-04 |
| I22 | Una unidad oculta sin víveres queda revelada (y no puede volver a ocultarse mientras siga sin víveres) | Concealment | TC-HIDE-06 |
| I23 | Una casilla tiene como máximo **una** unidad (los caballos sueltos y animales no cuentan) | Grid, Movement, Recruitment | TC-MOV-13, TC-MOV-14 |
| I24 | Una unidad ataca como máximo una vez por turno; montar o desmontar no reinicia ese límite (decisión del humano, 29-11) | Combat, Horses | TC-HORSE-12 |

`InvariantChecker.Check(state)` corre al final de cada paso en builds de desarrollo y en todas las simulaciones (`12_QA` §5).

## 10. Anti soft-lock
Ya no hay "derrota narrativa". El calendario garantiza un final en `3L` y `ArmyDissolvedRule` adelanta el **Final 1** cuando el ejército no puede seguir (DA-41), para no obligar a pasar 20–30 turnos vacíos. Se prueba con simulaciones degeneradas (`12_QA` §5).

## 11. Rendimiento y presupuesto técnico
- **~450 casillas, ≤ ~40 unidades, ≤ 150 k triángulos:** sin problemas esperados.
  - A* sobre 450 nodos: < 1 ms, con colecciones reutilizadas.
  - Visión: radio ≤ 7 → ≤ 169 casillas × línea ≤ 7 por unidad; se recalcula solo para las unidades que se movieron (y se cachea la línea por par). Con recálculo por paso y por bando, `Concealment` solo revisa las unidades a ≤ 2 casillas de la que se movió.
  - Niebla visual: se actualizan solo las `TileView` que cambiaron de estado.
- Render: 450 prismas + hasta 7 piezas de camino por casilla con material compartido e instancing; los bordes territoriales se generan una vez por cambio de control.
- Objetivo: 60 FPS estables en PC modesto. Sin GC en `Update()`; un canvas principal por pantalla; atlas de sprites.
- La IA procesa ~15–25 unidades por turno; su animación se reparte en el tiempo (`AiRunner`), la lógica es instantánea.

## 12. Herramientas externas
Unity Test Framework · **`tools/DomainTests`** (compila el Dominio como `netstandard2.1` y corre sus pruebas con `dotnet test`, sin Unity) · GitHub Actions `domain-tests` en cada PR · editor de mapa (§6.21) · Git/GitHub · GitHub Projects · Mermaid · agentes de código regidos por `AGENTS.md`.
> Las pruebas que solo usan el Dominio viven en `Assets/Tests/EditMode/Domain/` para correr en ambos lados. Si el Dominio necesitara `UnityEngine`, la compilación `netstandard2.1` falla.

## 13. Logging y depuración
- Log estructurado del `EventBus` (turno, paso, evento, causa) en desarrollo. **Formato (decisión 17-10):** Core emite un **objeto** `EventLogEntry` (`sealed class` o `readonly struct`: `Turn`, `Step?`, `EventName`, `Cause`) a un sumidero inyectado `Action<EventLogEntry>`; Core no decide cómo se escribe. La Presentación lo formatea y lo manda a `Debug.Log`; las pruebas lo capturan en una lista. Sin `record` (C# 9 sin `IsExternalInit`).
- **Modo depuración:** avanzar turnos, saltar a un hito (T19, T39, T49, T59), cambiar `turnosPorFase`, revelar el mapa, dar recursos, forzar abandono (solo builds de desarrollo).
- Registro de partidas para reproducir bugs: **semilla + `CommandLog`** + hash del estado por turno.

## 14. Build y entrega
Build Windows standalone; versionado `0.x.y` (`v0.1.0` M1 14 oct · `v0.2.0` M2 28 oct · `v0.3.0` M3 11 nov · `v0.9.0` M4 22 nov, congelamiento · `v1.0.0` M5 30 nov); nota de versión por sprint (`CHANGELOG.md`); carpeta de entrega con build, manual mínimo y créditos. Los builds se adjuntan a un *GitHub Release*, no al repositorio.

## 15. Riesgos técnicos

| Riesgo | Mitigación |
|---|---|
| Alcance del Núcleo v2 (+10–12 días-persona, P-01 §11.2) | Sprints S2–S5 por módulos (§3.2); 🟡 solo tras M3 (11 nov); plazo cerrado al 30 nov con congelamiento el 22 nov (`DA-08`) |
| La IA "hace trampa" con los ocultos | `VisibleUnits` por bando + I21 + TC-HIDE-13 (decisiones idénticas con y sin la unidad oculta) |
| Lógica mezclada con UI | Capas §3 + asmdef §7.1; PR revisan que el Dominio sea puro |
| Orden del turno mal secuenciado | `TurnPipeline` con un método por paso + TC-TURN-01 |
| No determinismo (floats, orden de diccionarios, RNG del *runtime*) | `Fixed4`, iteración por `Id`, `SplitMix64Random`, hash por turno (I15) |
| Soft-lock | Calendario + final anticipado (§10) + simulaciones |
| Explotar bonificaciones | Snapshot al iniciar orden/ciclo (DA-42, DA-46) |
| Deriva de balance | Valores en datos (`03_Balance`) + registro de ajustes; `turnosPorFase` y tamaño del mapa son perillas |
| Mapa de 450 casillas pintado a mano | Editor con pinceles por capa + validador + prueba de recorrido antes de meter arte |
| Selección con relieve y cámara en perspectiva | Rayo contra la altura de cima por casilla (§6.20) + TC-3D-01, TC-CAM-04; alternativa `MeshCollider` de baja resolución |
| Conflictos de merge en escenas y `MapDefinition` | Una persona por escena/mapa a la vez; avisar en el tablero |
| Sobrecosto de la presentación 3D | Greybox con hijo `Visual`; material único; sin colliders por hex; sin animaciones por terreno |
| Importación de FBX inconsistente | Ajustes fijos (escala 1, *Bake Axis Conversion*, rig acordado en A1); *AssetPostprocessor* opcional |

## 16. Decisiones abiertas
`DA-15` (guardado) · `DA-17` (versión de Unity y UI) · `DA-18` (cancelar sin reembolso: coherente con `ProductionOrder`) · `DA-56` (objetivos v2 por fase) · `DA-57` (pueblos realistas en 1780 y guarniciones [B]) · `DA-58` (valores de combate por equipamiento).
Cerradas por v2 y reflejadas aquí: `DA-01`, `DA-04` (calendario en fracciones de fase), `DA-21` a `DA-55`; por P-03: `DA-08` (plazo 30 nov, 5 sprints), `DA-59` (ocultación), `DA-60` (cámara), `DA-61` (panel de órdenes).
