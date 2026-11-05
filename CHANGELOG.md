# Changelog

Todos los cambios notables del proyecto se registran aquí.
Formato basado en [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/); versionado según [SemVer](https://semver.org/lang/es/) y el plan de hitos (`docs/diseno/10_Plan_de_Produccion.md` §2).

## [Sin publicar]

## [0.1.0] — 2026-11-04 — Sprint 2: Mapa y movimiento (M1, A1)

> Hito M1 previsto el 14-10; se cierra con arrastres entregados hasta el 4-11 (se registran en `docs/sprints/sprint-02.md`).

### Cambiado — diseño de terreno y recursos (13/14-10-2026, Issue #23)
- Terreno sin bisel con rejilla superpuesta (`G`), ríos en aristas como franja, laguna solo agua, variantes de relieve (ART-T16/T17, P1 S5).
- Bosque: queñual + aliso (sin roble ni eucalipto).
- Nuevo recurso **frutales** (capulí y molle): recolección sin herramienta, a la carga, stock 12, sin abandono; 4 casillas (`03` §7.5, `02` §4; licencia creativa en `05` §3.3). Arte ART-T18/T19 (P1, S5); código dentro de US-09 (S3).

### Cambiado — agentes (07-10-2026)
- `AGENTS.md` pasa a ser **lineamientos comunes** para los tres agentes (roles, Regla 0 con `git add` autorizado y reportado, coordinación, representación). Lo propio de cada rol: `docs/agentes/CODING_AGENT.md` (nuevo, con lo que antes era específico del agente de código), `docs/agentes/PLANIFICADOR.md` (nuevo) y `docs/agentes/DESIGN_MASTER.md`.
- `CLAUDE.md`: el rol por defecto en Claude Code es el agente de código. `.claude/settings.json`: `git add` permitido con rutas; `git add .`/`-A`/`--all`/`-u` denegados.
- Diseño (#23): terreno por capas con anclajes y tapa tintable (2 ranuras de material); ríos en aristas (+1 al cruzar, −2 al atacar a través entre adyacentes).

### Agregado — código (M1)
- Casilla por capas y `MapDefinition`, editor de mapa con pincel por capas y validador, rejilla hexagonal 3D en greybox con relieve y caminos, cámara RTS en perspectiva con selección por rayo.
- A* con costos de terreno, relieve y caminos; mover unidades con previsualización de ruta y costo; unidad compuesta (comunero, equipamiento, montura, profesión) y selección.
- Visión por relieve y niebla, turno en 5 pasos y calendario (T/60).
- Panel de órdenes y clic derecho contextual (marco completo con la acción Mover; las demás entran con la historia de cada una) y HUD con turno y fase, estadísticas de la unidad y registro de mensajes.
- Mapa del escenario `Mapa_Cerco_Cusco` en greybox: 33 × 25 = 825 casillas, 31 pueblos, cupos neutrales 45, y prueba de recorrido (#29). Escena `Sandbox_Escenario`.

### Medido — prueba de recorrido (decisión del Planificador, 04-11-2026)
- TC-MAP-14 (a): Tungasuca → Cusco en **9 turnos** con el comunero (movimiento 3, camino real y sendero con `royalRoadFactor` y `trailFactor` en 0,75); objetivo 7–10. Los casos (b), (c) y (d) esperan la prueba de recorrido ampliada.
- TC-3D-05: 825 casillas, 30 unidades, 195,7 k triángulos y ~196 FPS (≤ 300 k y ≥ 60).

### Agregado — arte (A1)
- Pipeline Blender → Unity validado: textura-paleta, malla base humana con rig (22 huesos), comunero en dos variantes con `idle` y `walk` (`AC_Humano`) en el prefab, kit de terreno v0, iluminación y cámara de juego, placeholders.
- Comunero con el prefab dividido en `PF_Unit_Comunero_01` y `_02`.

### Cambiado — balance (04-11-2026)
- `royalRoadFactor` de 0,5 a **0,75**; cupos neutrales 46 → 45 (Huaro queda fuera del mapa); Saylla, San Sebastián y San Jerónimo vuelven al mapa (`03` §13).

### Conocido
- `v0.1.0` usa `Sandbox_Escenario` como escena del build e incluye las teclas de prueba T/Y/G; `Main` se arma en el Sprint 4.
- `SandboxMapFactory` se mantiene hasta que TC-3D-08/09/12/14 usen el `MapDefinition` real.

### Cambiado — cierre del Sprint 1 (1 oct 2026)
- **Diseño v2**: propuestas P-01, P-02 y P-03 integradas en `docs/diseno/00`–`12` (mapa de ~450 casillas por capas, calendario de 60 turnos en 3 fases, logística y economía, unidad = comunero + equipamiento + profesión, caballos, arriero, líderes, combate v2, control territorial, 2 vías para tomar el Cusco y 3 finales; explorador y ocultación, panel de órdenes, cámara).
- Plan de producción v2.1: **entrega el 30 nov**; el Sprint 1 cierra el 1 oct; 5 sprints (S2 2–14 oct, S3 15–28 oct, S4 29 oct–11 nov, S5 12–30 nov).
- `AGENTS.md`: resumen v2, RNG propio con semilla y punto fijo (`Fixed4`), visibilidad por bando, validación única de órdenes, invariantes I1–I22.

### Agregado
- `docs/guias/actualizar_sprint.sh`: edita milestones e Issues existentes, crea el Sprint 5 y los Issues nuevos, y rellena los campos del Project (con modo simulación).
- `docs/sprints/sprint-03.md`, `sprint-04.md` y `sprint-05.md`; `docs/diseno/propuestas/` (P-01, P-02, P-03).

## [0.0.1] — 2026-09-26 — Sprint 1: Fundamentos (M0)

### Agregado
- Conjunto de documentación de diseño v1.1 (`docs/diseno/00` a `12`).
- Repositorio con `README.md`, `CONTRIBUTING.md` (Conventional Commits), `.gitignore`, `.gitattributes` (Git LFS + UnityYAMLMerge) y plantillas de Issues/PR.
- Proyecto Unity 6 LTS (plantilla Universal 3D) en `TupacAmaru1780/`, con carpetas y *assembly definitions* por capa; carpeta `art-source/` para los `.blend`.
- `HexCoord` (coordenadas axiales, distancia y vecinos) con pruebas EditMode en `Tests/EditMode/Domain/`.
- `tools/DomainTests` y CI `domain-tests`: pruebas del Dominio con `dotnet test`, sin Unity.
- `AGENTS.md`, `CLAUDE.md` y `docs/agentes/PROMPTS.md` para trabajar con agentes de código.

### Cambiado
- Plan de producción v1.2: Sprint 1 extendido; Sprints 2–4 de 12–13 días; entrega prevista entonces el 1 nov (luego 30 nov, plan v2.1); pista de arte 3D con hitos A1–A3; GitHub Projects con un milestone por sprint.
- Dirección de arte: de 2D plano a **3D low-poly** (Biblia de Arte v2.0, Lista de Recursos v2.0).
