# Sprint 2 — Núcleo jugable

| | |
|---|---|
| **Fechas** | **sáb 26 set – jue 8 oct 2026** (13 días) |
| **Objetivo del sprint** | *Una unidad se mueve por un mapa hexagonal 3D de prueba respetando costos de terreno y niebla de guerra, y el jugador puede terminar turnos viendo sus recursos.* **Arte:** *el pipeline Blender → Unity queda validado con un comunero animado.* |
| **Hitos** | M1 — Prototipo del núcleo · `v0.1.0` · **A1 — Pipeline de arte validado** |
| **Planning** | sáb 26 set · **Review + retro** jue 8 oct |
| **Milestone de GitHub** | `Sprint 2 — Núcleo jugable` (vence 8 oct) |

> Estimación: **S** ≤ ½ día · **M** ≈ 1 día · **L** 2–3 días. Capacidad aproximada del equipo: ~16 días-persona.
> Prioridad: **P0** entra sí o sí en M1 · **P1** si hay tiempo · **P2** solo si sobra.
> Las pruebas citan IDs de `12_Plan_de_Pruebas_y_QA.md`; las invariantes, `11_TDD` §9.

## Backlog del sprint

| ID | Título (= título del Issue) | Tipo | Est. | Prio | Criterios / pruebas | Rama sugerida |
|---|---|---|:-:|:-:|---|---|
| US-01 | `feat(grid): mapa de prueba con terrenos y costos de movimiento` *(carry-over)* | Dominio | M | P0 | `Tile` (terreno, camino, intransitable, ciudad); `MapDefinition` de prueba ~15 hex; costo = terreno × (camino ? 0,5 : 1), mín. 0,5 → **TC-MOV-02, TC-MOV-05**; laguna intransitable | `feature/<n>-hex-map` |
| US-02 | `feat(grid): dibuja la rejilla hexagonal 3D con placeholders` | Presentación | M | P0 | Un prisma hex por casilla en el plano XZ (*pointy-top*, ~2 m); `HexLayout` convierte `HexCoord ↔ mundo`; color de terreno desde la paleta | `feature/<n>-grid-view` |
| US-03 | `feat(pathfinding): A* sobre hexágonos con costo variable` | Dominio | L | P0 | Heurística = distancia hex; evita intransitables → **TC-MOV-01, TC-MOV-03, TC-MOV-04**; listas reutilizadas (sin GC) | `feature/<n>-astar` |
| US-04 | `feat(units): unidades del jugador y selección` | Dominio + Datos | M | P0 | `UnitDefinition` (SO) de Comunero, Explorador, Jinete con valores de `03_Balance` §3.1; selección con clic; `Tab` = siguiente unidad sin orden | `feature/<n>-units` |
| US-05 | `feat(movement): mover unidad con previsualización de ruta y costo` | Presentación | M | P0 | Clic derecho muestra ruta + costo antes de confirmar; no supera el presupuesto; ruta previsualizada = ejecutada (`12_QA` §3) | `feature/<n>-move-preview` |
| US-06 | `feat(fog): niebla de guerra con tres estados` | Dominio + Vista | L | P0 | `VisibilityMap` Unexplored/Explored/Visible; visión por unidad → **TC-FOG-01, TC-FOG-02, TC-FOG-03**; `CountRevealed()` listo para el objetivo 1 | `feature/<n>-fog` |
| US-07 | `feat(core): EventBus para comunicar sistemas` | Aplicación | S | P0 | Publicar/suscribir tipado; log en modo desarrollo (TDD §13) | `feature/<n>-event-bus` |
| US-08 | `feat(turn): máquina de estados del turno y botón Terminar turno` | Aplicación | M | P0 | Fases del TDD §6.1 (las no implementadas quedan vacías); publica `OnTurnStarted/Ended`; botón y `Espacio`; restaura movimiento | `feature/<n>-turn-manager` |
| US-09 | `feat(actions): ActionQueue con acciones de duración` | Dominio | M | P0 | Unidad `Busy`; resultado exactamente al turno N → **TC-ACT-02, TC-ACT-04**; invariantes **I6, I7** | `feature/<n>-action-queue` |
| US-10 | `feat(resources): reserva de recursos y consumo de comida` | Dominio | S | P0 | Comida, reclutas, suministros; tope 60; consumo 0,5/unidad/turno → **TC-RES-01, TC-RES-04**; invariante **I2** | `feature/<n>-resources` |
| US-11 | `feat(hud): HUD básico con recursos, turno y objetivo placeholder` | UI | M | P0 | Layout del GDD §12.2 (uGUI); se actualiza por eventos, no en `Update()` | `feature/<n>-hud` |
| T-01 | `feat(camera): cámara RTS en perspectiva y selección por rayo` | Presentación | M | **P0** | Cámara ~55° con WASD, arrastre y zoom (GDD §11), límites del mapa; clic → rayo al plano y=0 → `HexCoord` (sin colliders por hex) | `feature/<n>-camera` |
| T-02 | `chore(github): tablero, etiquetas y milestones` | Proceso | S | P0 | GitHub Projects + labels + milestones S2–S4 (guía §9) | — |
| T-03 | `ci: pruebas EditMode automáticas en cada PR` | Proceso | M | P2 | ✅ Parcial: `.github/workflows/domain-tests.yml` ya corre las pruebas del Dominio con `dotnet test` (sin licencia). Pendiente opcional: GameCI para las pruebas que necesitan Unity | `chore/<n>-ci-tests` |
| D-01 | `docs(plan): confirmar fecha de entrega y roles (DA-08)` | Docs | S | P0 | Fecha confirmada con el docente; tabla de roles de `10_Plan` §1 completa | `docs/da-08-roles` |
| D-02 | `docs(ui): wireframe del HUD y del menú de casilla` | Docs | M | P1 | Documento faltante de prioridad alta (`00_INDICE` §4) | `docs/wireframes-hud` |
| A-00 | `art(repo): placeholders primitivos para unidades y edificios` | Arte | S | P0 | Cápsulas/prismas con color de paleta dentro de los prefabs definitivos (`07_Arte` §7) | `feature/<n>-placeholders` |

**Total P0 de código:** 11 historias + T-01, T-02, A-00, D-01 ≈ 15 días-persona.

## Pista de arte 3D (hito A1, jue 8 oct)

Mismo milestone *Sprint 2*, etiqueta `track:arte`, campo *Pista = Arte 3D* y *Horas est.* en el Project. IDs de `09_Lista_de_Recursos`.

| ID | Título (= título del Issue) | Horas est. | Prio | Hecho cuando |
|---|---|---:|:-:|---|
| ART-P01 | `art(pipeline): textura-paleta y material compartido` | 4 | P0 | `tex_palette_256.png` + material URP; color de bando por MaterialPropertyBlock |
| ART-P02 | `art(pipeline): iluminación y ángulo de cámara de juego` | 3 | P0 | Luz direccional + ambiente; ángulo validado con T-01 |
| ART-U00 | `art(model): malla base humana A/B con rig` | 10 | P0 | ≤ 1 000 tris, ≤ 20 huesos (o Mixamo); exporta a FBX sin errores |
| ART-U01 | `art(model): comunero` | 2 | P0 | Poncho + lanza/honda; se reconoce desde la cámara de juego |
| ANI-H01/H02 | `art(anim): idle y walk humanos` | 3,5 | P0 | Bucles limpios; Animator en el prefab del comunero |
| ART-T01/T02/T04/T05 | `art(terrain): kit de terreno v0 (valle, puna, montaña, agua)` | 7 | P0 | Reemplazan a los prismas de US-02 sin tocar código |
| **Total** | | **~30 h** | | ≈ 2,5 h/día de una persona |

**Registro de horas:** al cerrar cada issue de arte, anotar las horas reales en un comentario. En la review del 8 oct se comparan con las estimadas para recalibrar A2 y A3 (`10_Plan` §3b).

## Trabajo con agente de código (opcional)

Ver `AGENTS.md` y `docs/agentes/PROMPTS.md`. Una sesión del agente = un Issue. El agente solo edita archivos; **las ramas, los commits, los PR y todo lo de GitHub los hace el equipo**.

| Apto para agente | Issues | Qué hace el humano después |
|---|---|---|
| 🟢 Casi completo | US-01, US-03, US-07, US-09, US-10, parte de dominio de US-06 (`VisibilityMap`) | Revisar el PR; abrir Unity para generar `.meta`; correr el Test Runner |
| 🟡 Solo el script | US-04 (definiciones SO), US-08 (TurnManager en Core), `HexLayout` de US-02 | Crear los `.asset`, conectar en escena/prefab |
| 🔴 Humano | US-02 (escena), US-05, US-11, T-01 (sensación de cámara), toda la pista de arte, D-01, D-02 | — |

## Orden sugerido (dependencias)

```text
Código
Día 1–3:  US-01 (dominio mapa) ─┬─► US-03 (A*) ──► US-05 (mover con preview)
          US-07 (EventBus)      │
          US-02 (rejilla 3D) + T-01 (cámara y selección) ┘   US-04 (unidades) ─┘
Día 4–8:  US-06 (niebla)   US-08 (turnos) ──► US-09 (ActionQueue) ──► US-10 (recursos)
Día 9–12: US-11 (HUD)  A-00  D-02
Día 13:   Integración, build v0.1.0, review y retro

Arte (en paralelo)
Día 1–3:  ART-P01 paleta + ART-U00 malla base (blockout → modelo)
Día 4–7:  rig + ANI-H01/H02 + ART-U01 comunero → prefab en Unity (prueba vertical)
Día 8–12: ART-P02 luz/cámara + kit de terreno v0
Día 13:   Revisión de A1 desde la cámara de juego
```

**Reparto sugerido (a confirmar en la planning):** quien modela toma la **pista de arte** (~2,5 h/día) y la línea *dominio* (US-01, 03, 06, 09, 10), que es la más fácil de intercalar porque no toca escenas; la otra persona toma la línea *Unity/presentación* (US-02, T-01, 04, 05, 08, 11). Cada una revisa los PR de la otra.

## Definición de "M1 cumplido" (demo del 8 oct)
1. Abrir la escena principal: se ve el mapa de prueba en 3D con niebla, desde la cámara RTS.
2. Seleccionar el explorador, ver ruta y costo, moverlo: la niebla se levanta.
3. Terminar turno: el contador sube, la comida baja 0,5 por unidad y el movimiento se restaura.
4. Test Runner → EditMode: todas en verde (incluidas las TC citadas arriba).
5. Build de Windows adjunto al Release `v0.1.0`.
6. **A1:** el comunero es el modelo animado (idle/walk) y al menos 4 terrenos usan el kit v0.

## Review (completar el 8 oct)

| Historia | Estado | Nota |
|---|---|---|
| | | |

## Retrospectiva (completar el 8 oct)

| ¿Qué funcionó? | ¿Qué no funcionó? | Acción (dueño) |
|---|---|---|
| | | |

> **Punto de control del plan de recortes:** si M1 **o** A1 no están completos el 8 oct, aplicar los recortes 1–3 de `10_Plan` §7 desde el Sprint 3.
