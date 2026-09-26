# 11 — Documento de Arquitectura Técnica (TDD)
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 1.2 (borrador) · **Estado:** 🟡 arquitectura propuesta, repositorio inicializado, presentación 3D
**Depende de:** `01_GDD`, `02_LDD`, `03_Balance`, `12_Plan_de_Pruebas_y_QA`

> Audiencia: programadores. Todo es **[D]**. Objetivo: arquitectura simple, **guiada por datos** y **fácil de probar**, adecuada a 2 personas y 8 semanas.
> **v1.2 (25-09-2026):** la presentación pasa a **3D low-poly** (plantilla *Universal 3D*). El dominio no cambia: rejilla, A*, niebla, turnos y reglas siguen siendo C# puro. Cambian la capa de presentación (§6.11) y las carpetas de arte (§7).
> **v1.1 (25-09-2026):** se fija la ubicación del proyecto Unity dentro del repositorio (`TupacAmaru1780/`), los *assembly definitions* por capa (§7.1) y el flujo de ramas con Conventional Commits (§8, ver `CONTRIBUTING.md`).

---

## 1. Motor y plataforma
| Aspecto | Decisión |
|---|---|
| Motor | Unity 6 LTS 🔶 `DA-17`: la versión exacta es la de `TupacAmaru1780/ProjectSettings/ProjectVersion.txt` y **no se cambia sin acuerdo** |
| Lenguaje | C# |
| Plataforma | PC (Windows); build standalone |
| Render | **3D** (plantilla **Universal 3D**, URP) · low-poly con textura-paleta (`07_Biblia_de_Arte` §5) |
| UI | uGUI (Canvas, *Screen Space – Overlay*) + TextMeshPro 🔶 `DA-17` |
| Cámara y cinemáticas | **Cinemachine** (cámara RTS y cinemáticas) + **Timeline** (cinemáticas in-engine, `DA-20`) |
| Animación | Animator (Mecanim); rig humano compartido + rig de caballo |
| Entrada | Input System (paquete) |
| Pruebas | Unity Test Framework (NUnit): EditMode (lógica) y PlayMode (integración) |
| Control de versiones | Git + `.gitignore` de Unity; Git LFS para binarios grandes (`.gitattributes`) |

## 2. Principios de arquitectura
1. **Separar lógica de presentación:** el estado del juego (`GameState`) vive en clases C# puras, sin `MonoBehaviour`, para probarse en EditMode.
2. **Guiado por datos:** unidades, acciones, objetivos, eventos y mapa como `ScriptableObject`/JSON.
3. **Determinismo:** combate sin azar; cualquier aleatoriedad usa un RNG con semilla.
4. **Comunicación por eventos:** los sistemas se hablan por un `EventBus`, no por referencias directas.
5. **Invariantes explícitas:** el sistema comprueba reglas que jamás deben violarse (§9).

## 3. Vista de módulos

```text
GameManager
├── TurnManager            (máquina de estados del turno)
├── HexGridManager         (coordenadas, vecinos, costos)
├── MovementManager        (A* con costos de terreno)
├── FogOfWarManager        (visibilidad, descubrimiento)
├── UnitManager            (unidades, pertenencia a pueblos)
├── InteractionManager     (menú de casillas-edificio)
├── ActionQueueManager     (acciones con duración)
├── ResourceManager        (comida, reclutas, suministros)
├── CombatManager          (fórmula determinista)
├── ObjectiveManager       (cadena de objetivos y contadores)
├── EventScheduler         (eventos con plazo, avisos, cancelaciones)
├── AIManager              (IA realista simple)
├── NarrativeManager       (briefings, cartas, fichas)
├── SaveManager            (opcional, DA-15)
└── UIManager              (HUD, modales, cierre)
```

### Capas

```text
[ Presentación ]  MonoBehaviours, UI, sprites, audio
        ▲   eventos / consultas
[ Aplicación ]    Managers (orquestan) ── EventBus
        ▲
[ Dominio ]       GameState, Rules (combate, costos, objetivos, eventos) — C# puro, testeable
        ▲
[ Datos ]         ScriptableObjects / JSON (definiciones)
```

## 4. Modelo de datos

### 4.1 Definiciones (ScriptableObject)

```csharp
public class UnitDefinition : ScriptableObject {
    public string id; public Faction faction;
    public int hp, attack, defense, movement, vision;
    public bool canWorkBuildings;   // solo Comunero
}

public class InteractionDefinition : ScriptableObject {
    public string id; public string buildingType;
    public UnitType[] allowedUnits;
    public ResourceCost cost;       // comida, suministros, población
    public int durationTurns;       // 1, 2, 3…
    public int cooldownTurns;
    public ActionResult result;     // recurso / unidad / revelación / evento
    public string[] requirements;   // flags de campaña
}

public class ObjectiveDefinition : ScriptableObject {
    public string id; public int act;
    public string titleKey, briefingKey;   // claves de texto
    public ConditionDef completion;        // p. ej. HexesRevealed>=8
    public string nextObjectiveId;
}

public class EventDefinition : ScriptableObject {
    public string id;
    public ConditionDef cancelCondition;   // p. ej. ObjectiveCompleted(5)
    public int deadlineTurn;               // 0 = sin plazo (solo condición)
    public ConditionDef triggerCondition;  // para eventos por condición
    public int[] warningTurns;             // T16, T18…
    public EffectDef[] effects;
    public string ficheKey;
}
```

### 4.2 Estado de juego (dominio)

```csharp
public class GameState {
    public int turn;
    public Dictionary<HexCoord, Tile> tiles;
    public List<Unit> units;
    public ResourcePool resources;
    public ObjectiveState objectives;
    public EventState events;          // pendientes, disparados, cancelados
    public HashSet<string> flags;      // flags de campaña
    public VisibilityMap visibility;
}
```

## 5. Rejilla hexagonal
- **Coordenadas axiales** `(q, r)`; conversión a cúbicas para distancia y vecinos.
- Distancia: `max(|dq|, |dr|, |dq+dr|)`.
- Cada `Tile`: `terrain`, `roadLevel`, `building?`, `isImpassable`, `isCity`.
- **Costo de movimiento:** `cost = terrainCost × (hasRoad ? 0.5 : 1)`, mínimo 0,5 (ver GDD §6.2).
- **Regla del Cusco:** `isCity == true` → `IsDestructible == false` (invariante, §9).

> Semilla incluida en el repositorio: `Scripts/Domain/Grid/HexCoord.cs` (distancia y vecinos) con sus pruebas en `Tests/EditMode/HexCoordTests.cs`.

## 6. Sistemas principales

### 6.1 Turnos (máquina de estados)

```text
TurnStart → ResolveActions → Upkeep(comida/deserción) → PlayerPhase → Exploration → Combat
 → CheckObjectives → CheckEvents → AIPhase → TurnEnd → (siguiente)
```
Cada transición publica un evento (`OnTurnStarted`, `OnObjectiveCompleted`, `OnEventFired`…).

### 6.2 Movimiento
- **A\*** sobre hexágonos con costo variable; heurística = distancia hexagonal.
- Puntos de movimiento por unidad; el camino se previsualiza con costo total antes de confirmar.

### 6.3 Niebla de guerra
- Tres estados por hex: `Unexplored`, `Explored`, `Visible`.
- Visibilidad = unión de los hex dentro de `vision` (con bloqueo opcional por bosque/montaña).
- Objetivos de exploración leen `visibility.CountRevealed(region)`.
- Las posiciones realistas ocultas se marcan `discovered = true` al ser vistas.

### 6.4 Casillas-edificio y `ActionQueue`

```text
Unidad termina movimiento en casilla-edificio → InteractionManager.GetAvailable(unit, tile)
 → menú (acciones deshabilitadas con razón) → confirmar → ActionQueue.Enqueue(action)
 → cada TurnStart: remainingTurns-- → al llegar a 0 → aplicar resultado, liberar unidad
```
- La unidad queda `Busy` durante la acción.
- Cancelar: política a definir (¿reembolsa recursos?) → `DA-18`.

### 6.5 Objetivos (`ObjectiveManager`)
- Lista ordenada con estado: `Hidden → Active → Completed`.
- Evalúa `ConditionDef` cada `CheckObjectives`.
- **Monótonos:** los contadores no bajan; un objetivo no se completa dos veces.

### 6.6 Eventos forzados (`EventScheduler`)

```csharp
foreach (var ev in pendingEvents) {
    if (ev.IsCancelled(state)) { ev.Cancel(); continue; }
    if (state.turn == ev.deadline - warning) RaiseWarning(ev);
    if (state.turn >= ev.deadline || ev.triggerCondition.Met(state))
        Fire(ev);   // aplica efectos, muestra ficha, marca disparado
}
```
- Un evento **se dispara una sola vez**.
- El evento registra *por qué* se disparó (para explicarlo al jugador).

### 6.7 Combate
`Daño = max(1, Ataque + bonos − Defensa − bonoTerreno)`, contraataque, flanqueo. Sin azar. Devuelve un `CombatPreview` sin alterar el estado para mostrarlo antes de confirmar.

### 6.8 IA realista
- Máquina de estados simple por unidad: `Idle`, `Patrol`, `Detect`, `Alert`, `Defend`, `Reinforce`.
- **Vigía:** si ve una unidad rebelde y sobrevive el turno → `alertLevel++` (acelera refuerzos).
- **Caballería:** patrulla el corredor buscando *detectar y avisar*, no batalla campal.
- Sin trampas: la IA respeta la niebla (o se declara como abstracción).

### 6.9 Narrativa
Textos por **claves** (`briefing_obj5`, `letter_micaela_t20`, `ficha_1`) en un archivo de localización (JSON/CSV), para revisar el texto sin tocar el código y permitir traducción.

### 6.10 Guardado 🔶 DA-15
Serializar `GameState` a JSON. Recomendación: **fuera del MVP** salvo guardado al final de cada acto.

### 6.11 Presentación 3D (nuevo en v1.2)

| Tema | Decisión |
|---|---|
| **Espacio** | Plano XZ, y = 0 como suelo. 1 unidad = 1 m. Hex *pointy-top* de ~2 m de ancho |
| **`HexLayout`** (Presentación) | Convierte `HexCoord ↔ Vector3` (centro del hex) con el tamaño del hex como parámetro. Vive en Presentación porque usa `Vector3`; el dominio sigue sin `UnityEngine` |
| **Selección (picking)** | Rayo desde la cámara → intersección con el plano y = 0 → `HexLayout.WorldToHex()` con redondeo cúbico. **Sin colliders por hex**. Para unidades, el hex seleccionado resuelve qué unidad hay |
| **Cámara** | Cinemachine con cámara en perspectiva ~55°, desplazamiento WASD/arrastre, zoom con límites; rotación en pasos de 60° (P1) |
| **Vistas** | `TileView`, `UnitView`, `BuildingView`: MonoBehaviours que **solo** escuchan eventos del `EventBus` y actualizan transformaciones, materiales y Animator. Nunca modifican `GameState` |
| **Animación** | `UnitView` traduce estados de dominio → parámetros del Animator: `Idle`, `Moving`, `Busy` (`work`), `Attacking`, `Removed` (`retreat`). El movimiento visual interpola entre centros de hex; la lógica ya terminó antes |
| **Niebla visual** | Cada `TileView` cambia su material/propiedades según `Unexplored/Explored/Visible` (MaterialPropertyBlock: desaturar, oscurecer, mostrar malla de nube). Las unidades enemigas en hex no visibles se ocultan (`renderer.enabled = false`) |
| **Placeholders** | Cada prefab tiene un hijo `Visual`. Placeholder = primitivo; modelo final = FBX. Cambiar uno por otro no toca código |
| **Rendimiento** | ≤ 150 k triángulos en escena; un material compartido (GPU instancing / SRP Batcher); sombras de baja resolución |
| **Cinemáticas** | Escenas o *PlayableDirector* aparte que reutilizan prefabs; se disparan desde `NarrativeManager` y se pueden saltar con `Esc` |

## 7. Estructura de carpetas

El proyecto Unity vive en la subcarpeta `TupacAmaru1780/` del repositorio (la documentación está en `docs/`). Los archivos fuente de Blender (`.blend`) viven en `art-source/` en la raíz, **fuera** del proyecto Unity, versionados con Git LFS.

```text
TupacAmaru1780/Assets/
├── _Project/
│   ├── Scripts/
│   │   ├── Domain/        (GameState, Rules — sin MonoBehaviour)   asmdef: TupacAmaru.Domain
│   │   ├── Application/   (Managers, EventBus)                       asmdef: TupacAmaru.Core
│   │   ├── Presentation/  (Views, UI)                                asmdef: TupacAmaru.Presentation
│   │   └── Data/          (ScriptableObject classes)                 asmdef: TupacAmaru.Data
│   ├── Data/              (assets de definiciones)
│   ├── Art/
│   │   ├── Models/        (Units/, Buildings/, Terrain/, Props/ — solo .fbx)
│   │   ├── Animations/    (clips y Animator Controllers)
│   │   ├── Materials/     (material compartido + textura-paleta)
│   │   └── UI/            (sprites 2D de interfaz y retratos)
│   ├── Cinematics/        (Timelines, cámaras Cinemachine)
│   ├── Audio/  Text/  Scenes/  Prefabs/
├── Tests/
│   ├── EditMode/          (lógica pura)                              asmdef: TupacAmaru.Tests.EditMode
│   └── PlayMode/          (integración)                              asmdef: TupacAmaru.Tests.PlayMode
```

### 7.1 Assembly definitions (dependencias permitidas)

```text
Domain  (noEngineReferences: true → C# puro, no puede usar UnityEngine)
  ▲
Data ── referencia Domain
  ▲
Core (capa Aplicación) ── referencia Domain, Data
  ▲
Presentation ── referencia Domain, Data, Core
Tests.EditMode ── referencia Domain, Data, Core
Tests.PlayMode ── referencia todas
```
La capa Aplicación usa el nombre/namespace **`TupacAmaru.Core`** para no chocar con `UnityEngine.Application`. El compilador impide que el Dominio dependa de Unity o de la Presentación: la separación de capas se vuelve una regla verificable, no solo una convención.

## 8. Convenciones de código
- C# estándar: `PascalCase` para tipos y métodos, `_camelCase` para campos privados.
- Un tipo por archivo; sin lógica de juego en `Update()` si puede ir en un manager.
- Sin números mágicos: valores en definiciones o `GameConfig`.
- Comentarios en español o inglés (elegir uno y mantenerlo).
- Ramas: `main` (estable), `develop`, `feature/<nombre>`, `fix/<nombre>`, `docs/<nombre>`; PR con revisión del otro miembro.
- Commits con **Conventional Commits** (detalle en `CONTRIBUTING.md`).

## 9. Invariantes (comprobadas por el sistema y por pruebas)

| # | Invariante |
|---|---|
| I1 | El hexágono Cusco no puede destruirse ni arrasarse |
| I2 | Comida y suministros nunca son negativos |
| I3 | Un objetivo completado no vuelve a activarse |
| I4 | Un evento se dispara como máximo una vez |
| I5 | Un evento cancelado por condición no se dispara |
| I6 | Una unidad `Busy` no puede recibir otra acción |
| I7 | Una acción de N turnos no entrega resultado antes de N turnos |
| I8 | Una unidad perdida reduce el cupo de su pueblo de forma permanente |
| I9 | El contador de una casilla-edificio en cooldown no permite reutilizarla |
| I10 | Siempre existe al menos un camino de progreso o una derrota narrativa definida (anti soft-lock) |

## 10. Anti soft-lock
El sistema evalúa `CanStillProgress(state)` al final de cada turno: ¿existen recursos y unidades suficientes para cumplir el objetivo activo? Si no, dispara **derrota narrativa** ("ejército disuelto"). Esto se prueba con simulaciones degeneradas (`12_Plan_de_Pruebas_y_QA`).

## 11. Rendimiento y presupuesto técnico
- 36 hex, ≤ ~30 unidades, ≤ 150 k triángulos: sin problemas esperados.
- Objetivo: 60 FPS estables en PC modesto.
- Sin GC en `Update()`; reutilizar listas en A* y niebla.
- Un solo canvas principal por pantalla; atlas de sprites.

## 12. Herramientas externas
Unity Test Framework · **`tools/DomainTests`** (compila el Dominio como `netstandard2.1` y corre sus pruebas con `dotnet test`, sin Unity) · GitHub Actions `domain-tests` en cada PR · Git/GitHub · GitHub Projects como tablero · Mermaid para diagramas · agentes de código opcionales regidos por `AGENTS.md`.

> Consecuencia de diseño: las pruebas que solo usan el Dominio viven en `Assets/Tests/EditMode/Domain/` para correr en ambos lados. Esto refuerza la regla de §2.1: si el Dominio necesitara `UnityEngine`, la compilación `netstandard2.1` falla.

## 13. Logging y depuración
- Log estructurado del `EventBus` (turno, evento, causa) en modo desarrollo.
- **Modo depuración:** avanzar turnos, forzar eventos, revelar el mapa, dar recursos (solo en builds de desarrollo).
- Registro de partidas para reproducir bugs (semilla + lista de acciones).

## 14. Build y entrega
Build Windows standalone; versionado `0.x.y` (`0.1.0` al terminar M1…); nota de versión por sprint (`CHANGELOG.md`); carpeta de entrega con build, manual mínimo y créditos. Los builds **no** se suben al repositorio: se adjuntan a un *GitHub Release*.

## 15. Riesgos técnicos

| Riesgo | Mitigación |
|---|---|
| Lógica mezclada con UI | Capas §3 + asmdef §7.1; PR revisan que el dominio sea puro |
| Eventos mal secuenciados | Máquina de estados de turno explícita + pruebas |
| Soft-lock | §10 + simulaciones |
| Deriva de balance | Valores en datos + registro de ajustes |
| Curva de aprendizaje de Unity | Prototipos cortos primero (Sprint 1–2) |
| Conflictos de merge en escenas | Una persona por escena a la vez; trabajo en prefabs; avisar en el tablero |
| Sobrecosto de la presentación 3D | Dominio sin cambios; §6.11 fija decisiones simples (picking matemático, material único, sin colliders por hex) |
| Importación de FBX inconsistente | Ajustes de import fijos (escala 1, *Bake Axis Conversion*, rig *Generic* o *Humanoid* acordado en A1); *AssetPostprocessor* opcional |

## 16. Decisiones abiertas
`DA-15` (guardado) · `DA-17` (versión de Unity y UI) · `DA-18` (política de cancelar acciones) · `DA-04` (parámetros de eventos).
