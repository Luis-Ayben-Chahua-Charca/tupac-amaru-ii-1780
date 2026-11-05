# Sprint 2 — Mapa y movimiento

| | |
|---|---|
| **Fechas** | **vie 2 – mié 14 oct 2026** (13 días) · plan v2.1 (plazo 30 nov) |
| **Objetivo del sprint** | *Las unidades se mueven por el mapa del escenario en greybox (~450 casillas por capas) con el panel de órdenes o el clic derecho, con costos de terreno, relieve y caminos, visión por relieve y niebla, y el jugador termina turnos en un calendario de 60.* **Arte:** *el pipeline Blender → Unity queda validado con un comunero animado y el kit de terreno v0.* |
| **Hitos** | M1 — Prototipo del mapa · `v0.1.0` · **A1 — Pipeline de arte validado** |
| **Planning** | vie 2 oct · **Review + retro** mié 14 oct |
| **Milestone de GitHub** | `Sprint 2 — Mapa y movimiento` (vence 14 oct) |

> Estimación: **S** ≤ ½ día · **M** ≈ 1 día · **L** 2–3 días. Capacidad: 13 días × 2 personas ≈ 26 días-persona, menos ~5 de arte ≈ **21 días-persona de código**.
> Prioridad: **P0** entra sí o sí en M1 · **P1** si hay tiempo · **P2** solo si sobra.
> Pruebas: IDs de `12_Plan_de_Pruebas_y_QA.md` §4 (tabla por sprint en §4.24). Números: `03_Balance`. Arquitectura: `11_TDD`.

## Qué cambió respecto del plan anterior

- El diseño v2 (P-01 + P-02 + P-03) reemplaza al mapa de 36 casillas, los tipos de unidad fijos y los recursos antiguos. Los Issues **se editan, no se borran** (`docs/guias/actualizar_sprint.sh`).
- **US-09** (`ActionQueue`) y **US-10** (recursos) pasan al **Sprint 3** con su nuevo alcance.
- Entran **US-12** (editor de mapa), **US-30** (panel de órdenes y clic derecho) y **D-04** (mapa del escenario y prueba de recorrido). **D-03** (integrar el diseño) queda en el Sprint 1.
- **US-11** (HUD) y **D-02** (wireframes) son P0: con el plazo al 30 nov hay capacidad.

## Backlog del sprint

| ID | Título (= título del Issue) | Tipo | Est. | Prio | Criterios / pruebas | Rama sugerida |
|---|---|---|:-:|:-:|---|---|
| US-01 | `feat(grid): casilla por capas y MapDefinition configurable` *(carry-over)* | Dominio + Datos | L | P0 | `Tile` con terreno, relieve, cobertura, recurso, camino (máscara de 6 bits), edificio, obra, zona, `defenseBonus`; `MapDefinition` ancho × alto; validación de colocación (`allowedTerrains`/`allowedReliefs`/`requiredResource`, tabla en `03_Balance` §7.8); **`Fixed4`** en `Domain/Common` (commit propio, desbloquea US-03 y US-10); **`RiverMask`** con escritura simétrica (decisiones 17-10). **Ajuste antes del PR (17-10):** `ZoneKind { None, Town, City }` + `SettlementId`, `Settlement` mínimo (`id`, `nameKey`, `isIndestructible`) y `IsDestructible` desde ese dato; `MapDefinition` sin 30 × 15 en código; `RemainingStock` como `Fixed4?`; `requiredWorkKind` en lugar de ids de recurso (`11_TDD` §4.1, §5.2, §5.4, §5.5) → **TC-MAP-01…10, TC-MAP-12, TC-MAP-15 (escritura simétrica; la parte del validador va en US-12)** | `feature/<n>-tile-layers` |
| US-12 | `feat(editor): editor de mapa con pincel por capas` | Editor (Presentación) | L | P0 | Ventana de editor: paleta de terrenos, relieve, cobertura, recurso, camino, zonas, Plaza de Armas, pueblos y cupos, posiciones iniciales; imagen de referencia de fondo; `Undo`; `MapValidator`; tres entregas (a validador + `RouteProbe`, b ventana mínima, c pueblos/zonas/posiciones); `BuildingDefinition` y `ResourceNodeDefinition` mínimas; `SettlementControl` (solo enum); TC-MAP-17 incluido; `GameBalanceConfig` solo con reglas de relieve; `TerrainDefinition.impassable`; plaza opcional única; `ResourceNodeDefinition` y `BuildingDefinition` en (b); `moveCost`/`impassable`/`isWater` y reglas de relieve completas en (b); pinceles en `Domain/Map/Authoring` (decisión 22-10) → **TC-MAP-11, TC-MAP-13, TC-MAP-17** | `feature/<n>-map-editor` |
| US-02 | `feat(grid): rejilla hexagonal 3D en greybox con relieve y caminos` | Presentación | M | P0 | **Con el kit `rel_*` del #23, sin prismas procedurales** (decisión 19-10); altura por relieve, tinte de tapa por terreno, props en anclajes; caminos centro + rayo (piezas greybox por código si no hay prefabs); ríos por arista (TC-3D-14); hijo `Visual`; lógica pura en `Presentation/Layout` probada con `dotnet test`; `TerrainDefinition` visual, `GridVisualSettings`, `TileChanged`; mapa de prueba en código (`SandboxMapFactory`, sale con D-04) y escena `Sandbox_Grid`; rejilla con `G` y `SetVisible` (mostrarla al previsualizar movimiento: US-05) · ~650 + 250 líneas en 3 commits → **TC-3D-08, TC-3D-09, TC-3D-10, TC-3D-12, TC-3D-14** · `ReliefVisualSet` con **lista** de mallas por relieve y elección determinista de variante y rotación 60° por coordenada (`11_TDD` §6.20; hoy 1 malla por relieve) · rejilla como overlay (`G`) → **TC-3D-13** | `feature/<n>-grid-view` |
| T-01 | `feat(camera): cámara RTS en perspectiva y selección por rayo` | Presentación | M | P0 | Perspectiva fija ~55°, FOV 30–35°, WASD, arrastre y zoom, **Q/E rotación 60°** (P1), límites; picking por rayo contra la altura de la casilla (`11_TDD` §6.20) → **TC-3D-01, TC-CAM-01…04** (TC-CAM-05/06 son P2, fuera de #12; decisión 21-10) | `feature/<n>-camera` |
| US-03 | `feat(pathfinding): A* con costos de terreno, relieve y caminos` | Dominio | L | P0 | Costo = terreno + relieve, camino real −50 % / sendero −25 %, mínimo 0,5; laguna intransitable; colecciones reutilizadas; `FindPath` + `Reachable` con restricciones de paso (punto de extensión para I23); solo tipos de config del Dominio (decisión 21-10) → **TC-MOV-01…12** (TC-MOV-09: elección de la ruta más barata) | `feature/<n>-astar` |
| US-04 | `feat(units): unidad compuesta (comunero + equipamiento + montura + profesión) y selección` | Dominio + Datos | M | P0 | `UnitDefinition`, `EquipmentDefinition`, `ProfessionDefinition` (SO); estadísticas = base + equipamiento + montura + profesión (`03_Balance` §4); selección con clic y `Tab` · **Unit mínima + `UnitRoster` (I23); `Faction` reemplaza `SpawnSide`; selección con log; 3 commits** (decisiones 23-10) → **TC-UNIT-01, TC-UNIT-02, TC-UNIT-04** | `feature/<n>-units` |
| US-05 | `feat(movement): mover unidad con previsualización de ruta y costo` | Presentación | M | P0 | Ruta + costo antes de confirmar; no supera el presupuesto; ruta previsualizada = ejecutada; restricciones de paso por unidades (I23); **picking de unidades (decisión 24-10):** el picking de T-01 apunta a la altura de la casilla, así que un clic en la cabeza de una unidad alta puede caer en la casilla de atrás; US-05 prueba primero contra los límites de la unidad (*bounds* o un *collider* simple) y después contra la casilla; destino fuera del presupuesto: orden rechazada con razón; campos de movimiento restantes en Data (`GameBalanceConfig`: caminos, cobertura, mínimo, río y `minOneTileMove`; `TerrainDefinition` y las reglas de relieve ya los crea US-12); `ICommand`/`MoveCommand`/`CommandValidator` mínimos; tecla `1` + doble clic para confirmar; `HasOrders` tras el primer movimiento; visibilidad inyectable; «Prueba de recorrido» habilitada; **TC-MOV-16, TC-MOV-17, TC-3D-17** (decisión 25-10) → **TC-MOV-09 (previsualizada = ejecutada), TC-MOV-13** | `feature/<n>-move-preview` |
| US-30 | `feat(ui): panel de órdenes y clic derecho contextual` | Dominio + UI | M | P0 | `GetAvailableActions(unidad)` con razón si está deshabilitada; botones con atajos **1–9** en casillas fijas; clic derecho = acción por defecto (`01_GDD` §18.7) → **TC-CMD-01…09** | `feature/<n>-command-panel` |
| US-06 | `feat(vision): visión por relieve y niebla de guerra` | Dominio + Vista | L | P0 | `HexLine`; la montaña bloquea salvo que el observador esté en montaña; colina +1, montaña +2; `VisibilityMap` de 3 estados; `CountRevealed`; posiciones realistas `discovered` → **TC-VIS-01…06, TC-FOG-01…06, TC-3D-04, TC-3D-11** · **Decisiones 26-10:** parada por emboscada incluida; `VisibilityChanged`; **TODO:** recursos, edificios y caballos usarán el mismo estado de niebla cuando tengan vista (S3); la vista sigue a `playerFaction` (parámetro, no un bando fijo) | `feature/<n>-vision-fog` |
| US-07 | `feat(core): EventBus para comunicar sistemas` | Aplicación | S | P0 | Publicar/suscribir tipado; log en modo desarrollo como objeto `EventLogEntry` a un sumidero inyectado; `Core/Events` en C# puro y probado con `dotnet test`; `DomainEvent` mínimo (`Turn`, `Cause`) (decisiones 17-10) → **TC-BUS-01…03** | `feature/<n>-event-bus` |
| US-08 | `feat(turn): turno en 5 pasos y calendario de 60 turnos` | Dominio + Aplicación | M | P0 | `TurnPipeline` con pasos 1a–1h, 2, 3, 4, 5 en orden fijo (los no implementados, vacíos); `Calendar` con `turnsPerPhase` e hitos en fracciones de fase; botón y `Espacio`; agrega `Step` a `DomainEvent` → **TC-TURN-01…08** (TC-TURN-08 se cierra aquí) · Data de calendario (`GameBalanceConfig`, `CalendarEventDefinition`) incluida; `CalendarEnded`; T0 en `StartGame` (decisión 29-10) | `feature/<n>-turn-pipeline` |
| US-11 | `feat(hud): HUD con turno T/60, fase y unidad seleccionada` | UI | M | P0 | Turno y fase, unidad seleccionada (estadísticas), recursos como placeholder; se actualiza por eventos, no en `Update()` · **Z5a (mensajes):** `MessageLog` en Core + panel; textos desde `TextCatalog` (decisión 31-10) | `feature/<n>-hud` |
| D-04 | `data(map): mapa del escenario en greybox y prueba de recorrido` | Datos | M | P0 | Pintar el mapa de `02_LDD` sobre la imagen de referencia; **medir turnos Tungasuca → Cusco** con movimiento 2 y 3 y decidir las perillas (`02_LDD` §6.3, `03_Balance` §6.1) → **TC-MAP-14, TC-3D-05** | `feature/<n>-scenario-map` |
| A-00 | `art(repo): placeholders primitivos para unidades y edificios` | Arte | S | P0 | Cápsulas/prismas con color de paleta dentro de los prefabs (`07_Arte`, regla del hijo `Visual`) | `feature/<n>-placeholders` |
| D-02 | `docs(ui): wireframes del HUD, panel de órdenes y paneles de unidad, casilla, Depósito y producción` | Docs | M | P0 | Pantallas y flujos (incluye menú principal y pausa) antes de US-11, US-30 y US-22 | `docs/wireframes-ui` |
| D-01 | `docs(plan): confirmar fecha de entrega y roles (DA-08)` | Docs | S | P0 | Límite 30 nov fijado; confirmar con el docente si hay entregas intermedias; roles de `10_Plan` §1 | `docs/da-08-roles` |
| T-02 | `chore(github): tablero, etiquetas y milestones` | Proceso | S | P0 | Hecho con `configurar_github.sh`; cerrar si ya está | — |
| T-03 | `ci: pruebas EditMode automáticas en cada PR` | Proceso | M | P2 | ✅ Parcial: `domain-tests.yml` ya corre `dotnet test`. Pendiente opcional: GameCI | `chore/<n>-ci-tests` |

**Total P0 de código:** ≈ **20 días-persona** frente a ~21 disponibles: hay un pequeño margen. El agente de código acelera el Dominio (tabla de abajo).

## Pista de arte 3D (hito A1, mié 14 oct)

Mismo milestone *Sprint 2*, etiqueta `track:arte`, campo *Pista = Arte 3D* y *Horas est.* en el Project. IDs de `09_Lista_de_Recursos` §9.

| ID | Título (= título del Issue) | Horas est. | Prio | Hecho cuando |
|---|---|---:|:-:|---|
| ART-P01 | `art(pipeline): textura-paleta y material compartido` | 4 | P0 | `tex_palette_256.png` + material URP; incluye los colores de control territorial (DA-54) |
| ART-P02 | `art(pipeline): iluminación y ángulo de cámara de juego` | 3 | P0 | Luz direccional + ambiente; ángulo validado con T-01 |
| ART-U00 | `art(model): malla base humana A/B con rig` | 10 | P0 | ≤ 1 000 tris, ≤ 20 huesos (o auto-rig de Mixamo: ~6 h); FBX sin errores |
| ART-U01 | `art(model): comunero` | 2 | P0 | Poncho; mano preparada para el prop de equipamiento |
| ANI-H01/H02 | `art(anim): idle y walk humanos` | 3,5 | P0 | Bucles limpios; Animator en el prefab del comunero |
| ART-T01/T02/T04/T05 (+T03, T11, T12) | `art(terrain): kit de terreno v0 (valle, puna, colina, montaña, agua, río, bosque)` | 12,5 | P0 | Reemplazan a los prismas de US-02 sin tocar código; relieve con su altura. Incluye decisiones 07-10: terreno por capas con anclajes y ríos en aristas |
| **Total** | | **~35 h** (~31 h con Mixamo) | | ≈ 2,5 h/día de una persona hasta el 14 oct |

**Registro de horas:** al cerrar cada issue de arte, anotar las horas reales en un comentario. En la review del 14 oct se comparan con las estimadas para recalibrar A2 y A3 (`10_Plan` §3b).

## Trabajo con agente de código (recomendado en este sprint)

Ver `AGENTS.md`, `docs/agentes/CODING_AGENT.md` y `docs/agentes/PROMPTS.md`. Una sesión del agente = un Issue. El agente solo edita archivos; **las ramas, los commits, los PR y todo lo de GitHub los hace el equipo**.

| Apto para agente | Issues | Qué hace el humano después |
|---|---|---|
| 🟢 Casi completo | US-01 (dominio), US-03, US-06 (dominio: `HexLine`, `VisibilityMap` por bando), US-07, US-08 (dominio: `TurnPipeline`, `Calendar`), US-30 (dominio: `GetAvailableActions`, `DefaultActionResolver`) | Revisar el PR; abrir Unity para generar `.meta`; Test Runner |
| 🟡 Solo el script | US-04 (definiciones SO), US-12 (`EditorWindow` y `MapValidator`), `HexLayout` de US-02 | Crear los `.asset`, conectar en escena/prefab, probar el editor |
| 🟢🔴 Mixto | US-11 (🟢 agente de código: `MessageLog`, estado del HUD y vista provisional · 🔴 humano y Design Master: escena y vista final) | Conectar la escena; vista final (`ART-UI*`) |
| 🔴 Humano | US-02 (escena), US-05, vista provisional (agente de código, #28) → vista final ART-UI22 (🔴 humano), T-01 (sensación de cámara), D-04 (pintar el mapa), D-02, toda la pista de arte, D-01 | — |

## Orden sugerido (dependencias)

```text
Código
2 – 4 oct:    US-01 (Tile + MapDefinition) ─┬─► US-03 (A*) ──► US-05 (mover) ──► US-30 (panel de órdenes)
              US-07 (EventBus)   D-02 (wireframes)
              US-02 (rejilla) + T-01 (cámara) ◄──┘   US-12 (editor) ──► D-04 (pintar el mapa)
5 – 10 oct:   US-04 (unidades)   US-06 (visión + niebla)   US-08 (turno + calendario)   US-11 (HUD)
11 – 13 oct:  D-04 prueba de recorrido y decisión de perillas · A-00 · integración
14 oct:       Build v0.1.0, review y retro

Arte (en paralelo)
2 – 6 oct:    ART-P01 paleta + ART-U00 malla base (Mixamo si hace falta)
7 – 10 oct:   rig + ANI-H01/H02 + ART-U01 comunero → prefab (prueba vertical)
10 – 14 oct:  ART-P02 luz/cámara + kit de terreno v0
```

**Reparto sugerido:** quien modela toma la pista de arte y la línea *dominio* (US-01, 03, 06, 08, dominio de US-30, con el agente); la otra persona toma *Unity/presentación* (US-12, 02, T-01, 04, 05, 11, vista de US-30, D-02, D-04). Cada una revisa los PR de la otra.

## Definición de "M1 cumplido" (demo del 14 oct)
1. Se abre la escena principal: el mapa del escenario en greybox, con relieve, caminos y niebla, desde la cámara RTS. *(Cumplido con `Sandbox_Escenario` como escena del build; `Main` se arma en S4, #151. Decisión del Planificador, 4-11.)*
2. Seleccionar una unidad, moverla con el botón **Mover** (1) o con clic derecho, viendo ruta y costo: la niebla se levanta y la montaña tapa lo que hay detrás. Los botones deshabilitados explican por qué.
3. Terminar turno: el contador avanza (T/60), el movimiento se restaura y los hitos del calendario se registran en el log.
4. El editor de mapa pinta cada capa y el `MapValidator` no marca errores.
5. **Prueba de recorrido** Tungasuca → Cusco medida y perillas decididas (`03_Balance` §6.1).
6. Test Runner → EditMode en verde (TC citados arriba) y `dotnet test` en verde en CI.
7. Build de Windows adjunto al Release `v0.1.0`.
8. **A1:** el comunero animado (idle/walk) y el kit de terreno v0 reemplazan a los placeholders.

## Review (completar el 14 oct)

| Historia | Estado | Nota |
|---|---|---|
| #23 · Kit de terreno v0 (arte) | ✅ entregado el 15 oct | **Entregado 1 día después de finalizado el Sprint 2** (fin: 14 oct). Incluye plano, colina, montaña, laguna, río en aristas, bosque (queñual y aliso), props de detalle y, como adelanto, el capulí y la salida del río |
| #19 · Iluminación y cámara de juego (ART-P02) | ✅ entregado el 16 oct | **Entregado 2 días después de finalizado el Sprint 2** (fin: 14 oct). Incluye el prefab `PF_LightingRig`, el ambiente de `Sandbox_Terrain`, las sombras de los URP Assets, una cámara de referencia y la tabla de valores propuestos (`07` §5.4) |
| #17 · Placeholders primitivos (A-00) | ✅ entregado el 16 oct | **Entregado 2 días después de finalizado el Sprint 2** (fin: 14 oct). Mallas de cápsula y cubo con celda de paleta y los prefabs `Unit_Rebelde`, `Unit_Realista` y `Building_Generico` con el hijo `Visual` |
| #20 · Malla base humana A/B con rig (ART-U00) | ✅ entregado el 21 oct | **Entregado 7 días después de finalizado el Sprint 2** (fin: 14 oct). Tres FBX con auto-rig de Mixamo (hombre A, realista B y mujer), 22 huesos y avatar Humanoid; excepciones [D]: 22 huesos y ~1 090 tris en la mujer (`07` §5.2) |
| #16 · Wireframes de UI (D-02) | ✅ entregado el 22 oct | **Entregado 8 días después de finalizado el Sprint 2** (fin: 14 oct). `13_Wireframes_UI.md` con el HUD, los paneles de unidad, edificio y casilla, el panel de órdenes (12 + 3 casillas), calendario, Depósito y producción, menús y final; con las decisiones del Planificador del 22-10 transcritas en `01`, `03`, `11`, `12`, `00` y `10` |
| #21 · Comunero (ART-U01) | ✅ entregado el 25 oct | **Entregado 11 días después de finalizado el Sprint 2** (fin: 14 oct). **Horas reales: 8 h (estimado: 2 h)**, incluida la mejora de la malla base masculina (564 tris en la fuente) y el aprendizaje de pesos y rig, por ser el primer personaje vestido del equipo. Dos variantes (sombrero y chullo) con poncho como hijo de una ranura, cabeza tintada por profesión y contrato de 3 ranuras; ~2 200 tris por unidad con poncho (tope [D] ~2 300 aceptado el 25-10). Medición parcial: 30–150 unidades entre ~390 y ~500 FPS en el Editor |
| #22 · Idle y walk humanos (ANI-H01/H02) | ✅ entregado el 25 oct | **Entregado 11 días después de finalizado el Sprint 2** (fin: 14 oct). **Horas reales: 3 h (estimado: 3,5 h)**. Clips de Mixamo sin piel sobre el rig de 22 huesos (`idle` 8,3 s, `idle_b` 9,9 s, `walk` In Place de 1,03 s), Humanoid con avatar propio, `AC_Humano` (Speed, IdleVariant) y prueba en Sandbox. Decisiones del 25-10: `walkSpeed` de referencia 1,6 m/s, `unitVisualScale` provisional 0,5 (se confirma en ART-B15) y `Animator.speed` con tope de 2,0. El Animator en el prefab del comunero queda para US-04/05 (TC-3D-10) |
| A1 · Pipeline de arte validado | ✅ cerrado el 4-11 | Cerrados: paleta, material, kit de terreno, luz/cámara (ART-P02), placeholders (A-00), malla base (ART-U00) y comunero (ART-U01) y animaciones idle y walk (ANI-H01/H02). **Cerrado el 4-11 (con el Planificador):** el Animator con `AC_Humano` y su avatar está en el hijo `Visual` del prefab del comunero y la animación de caminar se reproduce en el escenario; **TC-3D-10** comprobado cambiando el `Visual` por la variante `PF_Unit_Comunero_02` (selección, movimiento y niebla siguen funcionando); escalas confirmadas (`Visual` a 0,5). **Decisión del equipo (15-10): no se aplican recortes; se continúa con el plan.** |
| #28 · Panel de órdenes y clic derecho (US-30) | ✅ cumple M1 (4-11) | Decisiones del Planificador del 31-10: se entrega el marco completo (`ActionCatalog`, `ActionContext`, `DefaultActionResolver`) con solo `MoveAction` registrada; las otras 11 casillas quedan vacías en su posición fija y cada acción entra con el Issue de su historia (`11` §6.22). **TC-CMD-05 y TC-CMD-06** pasan a los Issues de combate e interacción. En **TC-CMD-02** se implementa solo el movimiento 0; la parte *Ocupada/Retirada* (I6) pasa al Issue que introduzca ese estado. No es un recorte: así estaba previsto. **Cumple M1 (Planificador, 4-11).** Lo que salió del alcance, **movido a**: las 11 acciones restantes, TC-CMD-05 y TC-CMD-06 → Issue de la historia de cada acción (combate, equipamiento, logística, Ocultarse…; son MVP); TC-CMD-02, parte Ocupada/Retirada → Issue que introduzca ese estado; pistas que se apagan solas → `HintTracker` (Issue propio, S4); vista final del panel → ART-UI22 (humano); panel plegable y solo teclado → backlog post-curso (D4). Condición: TC-CMD del alcance en verde (EditMode, 1046 pruebas, 4-11) |
| #11 · HUD (US-11) | ✅ cumple M1 (4-11) | Decisiones del Planificador del 31-10: entran Z1 (turno y fase, con «—» en los recursos), Z4 (estadísticas de la unidad) y Z5a (`MessageLog`); Z5b ya existe. Quedan fuera: el **tooltip de casilla** (`13` §5), que va con **US-22 (#33)**; la ración, la fila de estados, el retrato y el equipamiento de Z4 (S3); los objetivos de Z2 (`DA-56`); y el botón Menú (US-32). No es un recorte: así estaba previsto. **El alcance del 31-10 es el definitivo para M1 (Planificador, 4-11).** Lo que quedó fuera, **movido a**: tooltip de casilla con el nombre del pueblo → #33 (US-22); ración, fila de estados, retrato y equipamiento de Z4 → Issues de logística y equipamiento (arrastre de S3); objetivos de Z2 → Issue de objetivos v2 (DA-56); botón Menú → US-32 (#92, S5); minimapa → P2 del S5 o backlog post-curso (D2); transición suave de la cámara con Tab → backlog post-curso (D5) |
| M1 · escena del build `v0.1.0` | ✅ decidido el 4-11 | Cumplido con `Sandbox_Escenario` como escena del build; `Main.unity` hoy está vacía (cámara, luz y Global Volume). `v0.1.0` usa `Sandbox_Escenario` e incluye las teclas de prueba T/Y/G. Es una build interna para comprobar que el mapa, el movimiento, el HUD y el panel funcionan juntos. **`Main` se arma en S4 (#151)**, antes de la build de M4 (22-11) y de que US-32 (#92) conecte el menú: es MVP, no backlog post-curso (Planificador, 4-11) |
| #29 · Mapa del escenario (D-04) | ✅ listo para PR | Decisiones del Planificador del 3-11: se conserva `SandboxMapFactory` (deuda: **sigue hasta que TC-3D-08/09/12/14 usen el `MapDefinition` real**); `GridSandbox` gana un campo opcional `MapDefinition` para la escena `Sandbox_Escenario`; los recursos de `02` §4.1 **no van en #29** (Issues nuevos: pincel de recursos en el editor, y pintado de la capa); la prueba de recorrido ampliada (b, c, d) es un Issue aparte del agente de código. #29 mide ahora el caso (a) con movimiento 2 y 3; el mapa se congela con los cuatro casos. **Decisiones del 4-11:** perilla del ritmo = movimiento 3 con `royalRoadFactor` 0,75 y `trailFactor` 0,75 (con 0,5 / 0,75 el caso (a) dio 9 turnos con movimiento 2 y 6 con movimiento 3); zona D: Saylla vuelve al mapa, San Sebastián y San Jerónimo solo si caben fuera del anillo del Cusco, Huaro fuera (la quita de Saylla, San Jerónimo, San Sebastián y Huaro fue una **desviación de `02` §3 pintada sin consultar**: en adelante se consulta antes); cupos 46 → 45; TC-3D-05 con 196 k tris y 80 FPS mínimo (30 unidades, 825 casillas); repetido con el mapa final (4-11): 195,7 k tris, ~196 FPS. Caso (a) con movimiento 3 y 0,75 / 0,75: **9 turnos** (dentro de 7–10). San Sebastián y San Jerónimo quedaron con 2 casillas cada uno (la decisión decía 1): a confirmar por el Planificador. **Se cierra sin esperar a (b), (c) y (d)**; el mapa se congela con el Issue de la prueba ampliada. **Arrastre del Sprint 2** (fila «#29 D-04 (arrastre de S2)» en `sprint-04.md`); **deuda:** `SandboxMapFactory` sigue hasta que TC-3D-08/09/12/14 usen el `MapDefinition` real; **horas reales: 8 h** |

> **Convención de observaciones:** cuando un Issue se entrega después de terminado su sprint, se anota en esta tabla como *"#N entregado X día(s) después de finalizado el Sprint M"*. Sirve para recalibrar las horas en la siguiente review.

## Retrospectiva (completar el 14 oct)

| ¿Qué funcionó? | ¿Qué no funcionó? | Acción (dueño) |
|---|---|---|
| | | |

> **Punto de control:** si M1 **o** A1 no están completos el 14 oct, aplicar desde el Sprint 3 los recortes de `10_Plan` §7 (primero los de Extensión y cinemáticas, luego la lista "si M2 se atrasa").
