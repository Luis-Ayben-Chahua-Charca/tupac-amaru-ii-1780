# 10 — Plan de Producción (Roadmap)
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.1 · **Estado:** 🟢 replanificado el 30-09-2026 (plazo 30 nov; Sprint 1 cierra el 30-09 con la planificación completa)
**Depende de:** `01_GDD`, `07_Biblia_de_Arte`, `09_Lista_de_Recursos`, `11_Arquitectura_Tecnica_TDD`, `12_Plan_de_Pruebas_y_QA`

> **Supuestos [D]:** equipo de 2 personas (Amaru GameDevs); metodología Scrum; **entrega final el lunes 30 de noviembre de 2026** (límite fijado por el equipo; el curso dura hasta diciembre — `DA-08`, P-03 §1).
> **v1.1:** el Sprint 1 se extendió hasta el viernes 25 de setiembre; los Sprints 2–4 pasan a 12–13 días. Ver §4.
> **v2.1 (30-09):** el plazo pasa al **30 nov**. El **Sprint 1 cierra el 1 oct** (diseño v2 + P-03). Quedan **4 sprints de 14 días + un Sprint 5 de 19 días** con QA y entrega; los recursos de arte bajados a P1 vuelven a P0. Se suman explorador y ocultación, panel de órdenes y cámara (P-03).
> **v2.0 (30-09, reemplazada por v2.1):** el Sprint 1 cerró el **sábado 26 set** (un día después de lo previsto) y el Sprint 2 empezó el **domingo 27 set**. Se integra el diseño v2 (P-01 + P-02): mapa de ~450 casillas, calendario de 60 turnos, logística y economía nuevas. Los Sprints 2–4 cambian de contenido (§3) y el alcance se ordena en 🟢 Núcleo / 🟡 Extensión / 🔵 Futuro.
> **v1.2:** el juego pasa a **3D low-poly** (`DA-06` cerrada, `07_Biblia_de_Arte` v2.0). Se agrega una **pista de arte paralela** con hitos propios (§3b) y la gestión en **GitHub Projects** con un milestone por sprint (§1b).

---

## 1. Metodología
Scrum ligero: sprints de ~2 semanas; planning al inicio; *daily* corto (asíncrono si no coinciden); review + retrospectiva al final. Dos **pistas** en paralelo dentro de cada sprint: **Código** y **Arte 3D**, con el mismo sprint, el mismo tablero y la misma review.

**Ceremonias por sprint:**

| Ceremonia | Cuándo | Duración | Resultado |
|---|---|---|---|
| Planning | Primer día del sprint | 45 min | Issues del sprint en su milestone, con pista, estimación y responsable |
| Daily asíncrono | Cada día | 5 min | Mensaje: *hice / haré / bloqueos* (y horas de arte del día) |
| Review | Último día | 30 min | Demo del build + revisión de arte desde la cámara de juego + `CHANGELOG.md` |
| Retrospectiva | Último día, tras la review | 20 min | 1–3 mejoras en `docs/sprints/sprint-XX.md`; horas estimadas vs. reales de arte |

**Roles (por asignar, `DA-08`):**

| Rol | Responsabilidades | Persona |
|---|---|---|
| Diseño y narrativa | GDD, LDD, guion, fichas, balance | Por asignar |
| Programación | Core, UI, datos, pruebas | Por asignar |
| **Arte 3D y animación** | Modelos, rig, animaciones, cinemáticas, integración en Unity | Por asignar (quien modela; ver §3b) |
| Audio | Música, SFX, integración | Por asignar |
| QA | Plan de pruebas, playtests | Compartido |
| *Agente de código (apoyo, opcional)* | Lógica de Dominio y sus pruebas, borradores de documentación y de Issues. **No hace commits ni acciones en GitHub**: los hace el equipo, sin coautoría de la herramienta (`AGENTS.md`, Regla 0) | Supervisado por quien programa |

Con solo 2 personas, todos rotan roles; asignar un **responsable principal** por área.

## 1b. Gestión en GitHub Projects

| Elemento de GitHub | Uso en el proyecto |
|---|---|
| **Milestone por sprint** (repositorio) | `Sprint 1 — Fundamentos y diseño` (cerrado, 1 oct) · `Sprint 2 — Mapa y movimiento` (14 oct) · `Sprint 3 — Economía y logística` (28 oct) · `Sprint 4 — Combate, IA y reclutamiento` (11 nov) · `Sprint 5 — Campaña, finales y entrega` (30 nov). **Todo issue pertenece a un milestone.** La barra de progreso del milestone es el *burndown* simplificado del sprint |
| **Issue** | Una historia, tarea, recurso de arte o bug. Título en formato Conventional Commits |
| **Etiquetas** | `type:*` (feature, bug, docs, art, audio, data, chore) · `P0/P1/P2` · `area:*` · `track:codigo` / `track:arte` |
| **Project (tablero)** `Tupac Amaru II 1780` | Vinculado al repositorio. Campos personalizados: **Pista** (Código · Arte 3D · Docs · QA), **Estimación** (S · M · L), **Horas est.** (número, para arte), **Hito** (M1…M5, A1…A3), **Sprint** (iteración, opcional para la vista *Roadmap*) |
| **Vistas del Project** | ① *Board* del sprint actual (filtro `milestone:"Sprint 2 — Mapa y movimiento"`), columnas `Backlog / Por hacer / En curso / En revisión / Hecho` · ② *Tabla* agrupada por **Pista** con suma de *Horas est.* · ③ *Roadmap* por **Sprint** para ver todo el calendario |
| **Automatizaciones** | *Item added → Backlog* · *Item closed → Hecho* · *Pull request merged → Hecho* |
| **Releases** | Un tag por hito de código (`v0.1.0`…`v1.0.0`) con el build de Windows adjunto |

Configuración paso a paso y script: `docs/guias/01_Configuracion_Repositorio_y_Unity.md` §9 y `docs/guias/configurar_github.sh`. Replanificación de Issues existentes (sin borrar el Project): `docs/guias/actualizar_sprint.sh` (§4).

## 2. Hitos (milestones)

### 2.1 Hitos de producto (pista de código)

| Hito | Descripción | Criterio de aceptación | Fecha objetivo | Versión |
|---|---|---|---|---|
| **M0 — Documentación y diseño** | Documentos 00–12 (diseño v2 + P-03), repositorio, proyecto Unity | Diseño completo; proyecto que compila; pruebas EditMode en verde | **jue 1 oct** ✅ | `v0.0.1` (+ `v0.0.2` opcional) |
| **M1 — Prototipo del mapa** | Casilla por capas, editor de mapa, mapa del escenario en greybox, cámara, movimiento, panel de órdenes, visión por relieve, niebla, turno y calendario | Se mueven unidades por el mapa del escenario con costos, órdenes y niebla; se termina turno (T/60); prueba de recorrido medida | **mié 14 oct** | `v0.1.0` |
| **M2 — Economía y logística** | Recursos, trabajo en bucle, producción, raciones y abandono, edificios, equipamiento, caballos, arriero | Equipar, trabajar en bucle, fabricar, abastecer y montar funcionan y respetan sus turnos | **mié 28 oct** | `v0.2.0` |
| **M3 — Ejército y enemigo** | Combate, IA con visibilidad propia y refuerzos, reclutamiento, control territorial, ocultación, líderes, Animator | Se juegan las fases 1 y 2 contra la IA (con placeholders donde falte arte) | **mié 11 nov** | `v0.3.0` |
| **M4 — Campaña y congelamiento** | Calendario y eventos, tomar el Cusco, finales, objetivos v2, guion, tutoriales, audio, menús | Partida completa de T0 a cualquiera de los 3 finales; **congelamiento de funcionalidades y de arte** | **dom 22 nov** | `v0.9.0` |
| **M5 — Pruebas y entrega** | QA, simulaciones, playtests, balance, evaluación educativa | Criterios de salida de QA; build final | **lun 30 nov** | `v1.0.0` |

### 2.2 Hitos de arte (pista paralela)

| Hito | Descripción | Criterio de aceptación | Fecha | Coincide con |
|---|---|---|---|---|
| **A1 — Pipeline validado** | Prueba vertical Blender → Unity | Comunero con `idle` y `walk` en su prefab, textura-paleta, luz y cámara; kit de terreno v0 (valle, puna, colina, montaña, agua, río, bosque) | **mié 14 oct** | M1 |
| **A2 — Elenco completo** | Props, distintivos, líderes, edificios de economía (S3) + caballo, burro/mula, realistas, explorador (S4) + ilustraciones de final | Todas las unidades y animales con `idle`, `walk`, `work`, `attack_melee`, `retreat`, `ride`; edificios con modelo propio | **mié 11 nov** | M3 |
| **A3 — Mundo completo** | Congelamiento de arte | Cusco, Sacsayhuamán, caminos, bordes de asentamiento, niebla, fauna, base de mando, iglesia | **dom 22 nov** | M4 |

## 3. Cronograma por sprint

| Sprint | Inicio | Fin | Días | Código | Arte 3D |
|---|---|---|---:|---|---|
| **1 — Fundamentos y diseño** | lun 7 set | **jue 1 oct** | 25 | Documentación v2, repositorio, proyecto Unity | Decisión de estilo 3D |
| **2 — Mapa y movimiento** | **vie 2 oct** | mié 14 oct | 13 | M1 | A1 |
| **3 — Economía y logística** | jue 15 oct | mié 28 oct | 14 | M2 | A2 (1.ª parte) |
| **4 — Combate, IA y reclutamiento** | jue 29 oct | mié 11 nov | 14 | M3 | A2 |
| **5 — Campaña, finales y entrega** | jue 12 nov | **lun 30 nov** | 19 | M4 (22 nov), M5 | A3 (22 nov) |

### Sprint 1 — Fundamentos y diseño (7 set – 1 oct) · ✅ cerrado
- ✅ Documentación de diseño v1 (M0), repositorio, proyecto Unity 6 LTS (Universal 3D) con asmdef por capas, decisión 3D low-poly (`DA-06`).
- ✅ Diseño v2 completo: propuestas P-01, P-02 y P-03 integradas en 00–12 (DA-21 a DA-61).
- 🟡 Rejilla hex: solo la semilla (`HexCoord` + pruebas) → *carry-over* al Sprint 2.

### Sprint 2 — Mapa y movimiento (2–14 oct)
- **Código:** casilla por capas y `MapDefinition` · editor de mapa · rejilla 3D greybox con relieve y caminos · cámara (perspectiva fija, rotación 60°) · A* · mover con previsualización · **panel de órdenes y clic derecho** · visión por relieve y niebla · unidad compuesta · turno en 5 pasos y calendario · HUD · mapa del escenario y **prueba de recorrido** · wireframes → **M1 / `v0.1.0`**.
- **Arte:** prueba vertical → **A1**. Backlog: `docs/sprints/sprint-02.md`.

### Sprint 3 — Economía y logística (15–28 oct)
- **Código:** recursos y Depósito · producción y trabajo en bucle · raciones, abandono, forrajeo · edificios · equipar y fabricar · paneles de UI · caballos · arriero y encargos · diseño de la IA → **M2 / `v0.2.0`**.
- **Arte:** props, distintivos, líderes rebeldes, animaciones de trabajo y combate, edificios de economía. Backlog: `docs/sprints/sprint-03.md`.

### Sprint 4 — Combate, IA y reclutamiento (29 oct – 11 nov)
- **Código:** combate v2 · IA realista con visibilidad propia y refuerzos · reclutamiento · control territorial · **ocultación** (explorador y bosque) · líderes y auras · Animator → **M3 / `v0.3.0`**.
- **Arte:** caballo, burro/mula, realistas, Pumacahua, Avilés, explorador, marcadores, ilustraciones de final → **A2**. Backlog: `docs/sprints/sprint-04.md`.

### Sprint 5 — Campaña, finales y entrega (12–30 nov)
- **Código:** calendario y eventos · tomar el Cusco y finales · objetivos v2 · guion y tutoriales · audio · menús · **22 nov: congelamiento (M4)** · simulaciones, playtests, balance, evaluación educativa → **M5 / `v1.0.0`**.
- **Arte:** mundo completo → **A3 (22 nov)**; P2 (cinemáticas) solo si A3 cierra antes. Backlog: `docs/sprints/sprint-05.md`.

## 3b. Pista de arte 3D: capacidad y reparto

El arte se hace **en paralelo** al código, dentro del mismo milestone, con la etiqueta `track:arte` y horas por recurso. **La programación nunca espera al arte:** cada prefab funciona con un placeholder en su hijo `Visual`.

| Sprint | Recursos (detalle en `09_Lista_de_Recursos` §9) | P0 | P1 | Ritmo aprox. |
|---|---|---:|---:|---|
| 2 (A1) | Pipeline, malla base + rig, comunero, `idle`/`walk`, kit de terreno v0 | 35 h | — | ~2,5 h/día |
| 3 (A2, 1.ª parte) | Props, distintivos, líderes rebeldes, animaciones, edificios de economía | 43,5 h | — | ~3,1 h/día |
| 4 (A2) | Caballo, burro/mula, realistas, Pumacahua, Avilés, explorador, marcadores, ilustraciones de final | 43,5 h | 5 h | ~3,5 h/día |
| 5 (A3, hasta el 22 nov) | Cusco, caminos, bordes, niebla, fauna, base de mando, iglesia, Sacsayhuamán | 28 h | 6 h | ~3,1 h/día |
| **Total** | | **150 h** | **11 h** | P2 (cinemáticas y otros): 32,5 h, solo si A3 cierra antes |

Contingencia: "Recorte 2" de `09_Lista_de_Recursos` §10.2 (−17,5 h) si A1 se desvía más de un 30 %.

**Atajos permitidos:** auto-rig y animaciones base de Mixamo; una sola textura-paleta; variantes de una misma malla; casa colonial genérica como respaldo; cinemáticas con Timeline + Cinemachine usando los mismos modelos.

## 3c. Carga de código

Con el plazo al 30 nov la carga es razonable: ~17 días-persona P0 en el S2 (capacidad ~23 con el arte), ~16 en el S3, ~12 en el S4 y ~12 en el S5 antes del congelamiento. El **agente de código** sigue tomando el Dominio (`AGENTS.md`). El margen se usa primero para 🟡 Extensión **solo si M3 se cumple el 11 nov**.

## 4. Replanificación (registro)

| Fecha | Cambio | Motivo |
|---|---|---|
| 18-09-2026 | Se propone tomar la documentación (M0) como entregable principal del Sprint 1 | El Sprint 1 ya estaba en curso |
| 25-09-2026 | Sprint 1 extendido al 25 set; Sprints 2–4 de 12–13 días; la rejilla hex pasa al Sprint 2 | Documentación y repositorio llevaron más tiempo |
| 25-09-2026 | Paso a 3D low-poly; pista de arte paralela A1–A3; GitHub Projects con un milestone por sprint | Decisión del equipo |
| 26-09-2026 | Sprint 1 cierra el 26 set (se corrió un día) | — |
| 30-09-2026 | Diseño v2 (P-01 + P-02) integrado; sprints renombrados (plan v2.0, entrega 1 nov) | Cierre del marco completo del juego |
| **30-09-2026** | **Plan v2.1:** plazo **30 nov** (el curso dura hasta diciembre). El **Sprint 1 cierra el 30 set** con la planificación completa. 5 sprints: S2 1–14 oct, S3 15–28 oct, S4 29 oct–11 nov, S5 12–30 nov. Arte P1 ⬇ vuelve a P0. P-03 (explorador y ocultación, panel de órdenes, cámara). Issues editados con `actualizar_sprint.sh` (sin borrar el Project) | Más tiempo disponible; menos riesgo |
| **01-10-2026** | El Sprint 1 cierra el **jue 1 oct** (la actualización de GitHub se completó ese día); el Sprint 2 va del **vie 2 al mié 14 oct** (13 días). El resto del plan no cambia | Se corrió un día |

## 5. Diagrama de Gantt

```mermaid
gantt
    title Tupac Amaru II 1780 — Plan de producción v2.1 (código + arte 3D)
    dateFormat  YYYY-MM-DD
    axisFormat  %d/%m
    section Sprint 1
    Documentación y diseño v1 (M0)       :done, s1a, 2026-09-07, 2026-09-26
    Diseño v2 y P-03                     :done, s1c, 2026-09-27, 2026-09-30
    Hito M0                              :milestone, 2026-10-01, 0d
    section Código S2
    Casilla por capas y MapDefinition    :s2a, 2026-10-02, 2026-10-04
    Editor de mapa y rejilla 3D          :s2b, 2026-10-02, 2026-10-06
    Cámara, A*, mover, panel de órdenes  :s2c, 2026-10-03, 2026-10-09
    Visión, niebla, turno y calendario   :s2d, 2026-10-06, 2026-10-12
    Mapa del escenario y recorrido       :s2e, 2026-10-08, 2026-10-13
    Hito M1                              :milestone, 2026-10-14, 0d
    section Código S3
    Recursos, producción, trabajo en bucle :s3a, 2026-10-15, 2026-10-20
    Raciones, edificios, equipar          :s3b, 2026-10-17, 2026-10-23
    Caballos, arriero, paneles de UI      :s3c, 2026-10-21, 2026-10-28
    Hito M2                              :milestone, 2026-10-28, 0d
    section Código S4
    Combate e IA con visibilidad         :s4a, 2026-10-29, 2026-11-05
    Reclutamiento, ocultación, territorio :s4b, 2026-11-01, 2026-11-08
    Líderes y Animator                   :s4c, 2026-11-04, 2026-11-11
    Hito M3                              :milestone, 2026-11-11, 0d
    section Código S5
    Calendario, finales, objetivos       :s5a, 2026-11-12, 2026-11-18
    Guion, tutoriales, audio, menús      :s5b, 2026-11-14, 2026-11-22
    Congelamiento (M4)                   :milestone, 2026-11-22, 0d
    Simulaciones, playtests y balance    :s5c, 2026-11-19, 2026-11-30
    Evaluación educativa                 :s5d, 2026-11-23, 2026-11-30
    Entrega (M5)                         :milestone, 2026-11-30, 0d
    section Arte 3D
    Prueba vertical y kit de terreno     :a1, 2026-10-02, 2026-10-14
    Hito A1                              :milestone, 2026-10-14, 0d
    Props, líderes, edificios de economía :a2, 2026-10-15, 2026-10-28
    Caballos, realistas, ilustraciones   :a3, 2026-10-29, 2026-11-11
    Hito A2                              :milestone, 2026-11-11, 0d
    Cusco, caminos, bordes, fauna        :a4, 2026-11-12, 2026-11-22
    Hito A3 (congelamiento de arte)      :milestone, 2026-11-22, 0d
```

## 6. Dependencias críticas

```text
Casilla por capas → Editor de mapa → Mapa del escenario → Prueba de recorrido (congela tamaño y movimiento)
Casilla por capas → A* → Mover · Panel de órdenes (GetAvailableActions) → todas las órdenes posteriores
Visión por bando → Niebla → Ocultación → IA sin trampa · Objetivo "descubrir posiciones" (T20)
Turno en 5 pasos → Producción / Trabajo en bucle → Economía → Raciones y abandono → Arriero
Recursos + Depósito → Equipar y fabricar → Unidades armadas → Combate → IA y refuerzos → Líderes
Calendario → Eventos T20/T40/T50 → Tomar el Cusco → Finales → QA
Arte: paleta + malla base + rig (A1) → props y líderes (S3) → caballo y realistas (A2) → Cusco y bordes (A3)
Placeholders (hijo Visual) → permiten avanzar el código sin esperar ningún modelo
```

## 7. Plan de recortes (si falta tiempo) — en este orden
1. Todo lo 🟡 **Extensión** (Constructor, profesiones por experiencia, talentos, regeneración del bosque, emboscada, siluetas, guardado, colas encadenadas).
2. Cinemáticas CIN-01…03 → pantallas con ilustración y texto (`DA-20`).
3. Caballos: sin reata, captura ni cría (solo montar/desmontar).
4. Encargo de pólvora → stock fijo (el Tambo queda visual).
5. Micaela con 1 modo (*Maestra de suministros*); Pumacahua solo con *Lealtad a la corona*.
6. Objetivos v2 solo de la fase 1 (tutorial); fases 2 y 3 guiadas por el calendario.
7. Animaciones P1 (`attack_ranged`, `hit`) → se reutiliza `attack_melee`.
8. Música adaptativa por fase → pistas planas; evento de excomunión → solo ficha.
9. Edificios secundarios con la casa colonial genérica (Recorte 1 de `09`) y un solo nivel de dificultad.

**No recortar:** niebla, visión por relieve y ocultación, raciones y abandono, trabajo en bucle, panel de órdenes, calendario con T20/T40/T50, las 2 vías de tomar el Cusco, los 3 finales con su ilustración y la pantalla "Lo que ocurrió", Nota de los autores, `retreat` (nunca muerte en pantalla).

> Punto de control en cada review (14 oct, 28 oct, 11 nov): si el hito de código **o** el de arte no está completo, aplicar los recortes 1–3 desde el sprint siguiente.

## 8. Definición de Hecho (DoD) general
**Código:** (1) cumple sus criterios de aceptación (`12_Plan_de_Pruebas_y_QA`); (2) tiene pruebas automáticas si es lógica; (3) no rompe pruebas existentes; (4) pasa revisión de otro miembro en un PR; (5) su documentación se actualizó si cambió el diseño; (6) datos en ScriptableObjects, no hardcodeados; (7) está fusionado en `develop` con un commit que sigue Conventional Commits.
**Arte:** (1) respeta el presupuesto de `07_Biblia_de_Arte` §5.2; (2) usa la textura-paleta y el material compartido; (3) se ve y se distingue desde la cámara de juego (y en escala de grises); (4) está en su prefab con Animator funcionando; (5) pasó la revisión de representación (§8 de la Biblia de Arte); (6) `.blend` en `art-source/`, `.fbx` + `.meta` en `Assets/`; (7) estado ✅ en `09_Lista_de_Recursos` y horas reales anotadas en el issue.

## 9. Gestión de riesgos

| # | Riesgo | Prob. | Impacto | Mitigación | Dueño |
|---|---|---|---|---|---|
| R1 | Alcance mayor al tiempo | Media (plazo 30 nov) | Alto | Plan de recortes §7; P0/P1/P2; revisión en cada review | — |
| R2 | Soft-lock o turnos vacíos hasta T60 | Baja (calendario + final anticipado) | Alto | Final anticipado (DA-41); invariantes; SIM-01…13 | — |
| R3 | Mucho contenido de guion (calendario, 3 finales, tutoriales) | Media | Medio | Textos por clave; tutoriales cortos; ilustración antes que cinemática | — |
| R4 | Balance sin probar | Alta | Medio | Datos configurables; playtests tempranos | — |
| R5 | Errores históricos o de representación | Media | Alto | Verificación de [B]; revisión externa (`DA-14`) | — |
| R6 | **Arte 3D consume más horas de lo estimado** | Alta | Alto | Prueba vertical A1 mide el ritmo real; paleta única; malla base compartida; Mixamo; placeholders; recortes 1–4 y 8 | — |
| R7 | Dependencia de dos personas | Media | Alto | Documentación al día; rotación de roles | — |
| R8 | Problemas de licencias | Baja | Medio | Registrar origen y licencia de cada asset (incl. Mixamo) | — |
| R9 | Conflictos de merge en escenas/prefabs de Unity | Media | Medio | Una persona por escena; prefabs pequeños; Force Text + UnityYAMLMerge | — |
| R10 | **Sobrecosto técnico del 3D** (cámara, selección por rayo, niebla visual, Animator) | Media | Medio | La lógica sigue en el dominio (sin cambios); solo cambia la presentación; tareas explícitas en el Sprint 2 | — |
| R11 | Cinemáticas se comen el tiempo de QA | Media | Alto | Son P1/P2; solo tras cerrar A3; nunca después del 30 oct | — |
| R12 | Código generado por agente que nadie entiende o que viola la arquitectura | Media | Medio | `AGENTS.md` con zonas verde/amarilla/roja; PR pequeños; CI `domain-tests`; el humano debe poder explicar cada PR que fusiona (es un proyecto de curso) | — |
| R13 | **Alcance del diseño v2** (logística, caballos, líderes, ocultación, 60 turnos) | Media | Alto | Núcleo/Extensión/Futuro; recortes por sprint; agente de código en el Dominio | — |
| R15 | IA que "hace trampa" o que no entiende la ocultación | Media | Medio | Visibilidad por bando e invariante I21 desde el S2; pruebas TC-HIDE | — |
| R14 | Ritmo del mapa: marcha demasiado corta o larga (~4 turnos con los valores actuales) | Alta | Medio | Prueba de recorrido en el Sprint 2 antes de congelar tamaño y movimiento (`03_Balance` §6.1) | — |

## 9b. Entregables académicos
Propuesta en PPT (hecha) · documento técnico de planeación (este conjunto, en el repositorio) · build jugable · reporte de pruebas · evaluación educativa exploratoria.

## 10. Decisiones abiertas
`DA-08` (plazo 30 nov fijado; confirmar con el docente si hay entregas intermedias y asignar roles) · `DA-13` (evaluación educativa) · `DA-15` (guardado) · `DA-20` (cinemáticas) · `DA-56` (objetivos v2).

## 11. Backlog post-curso (sin fecha, fuera del plan de 5 sprints)
Ideas registradas para seguir el proyecto después del 30 nov (p. ej. para publicarlo). No tienen Issue ni sprint; se revisan solo si el equipo continúa.

| Idea | Origen | Nota |
|---|---|---|
| Niebla como *Renderer Feature* de URP: pase de pantalla con máscara de niebla y nubes volumétricas (opción C) | ART-P02, 16-10 | Parte de la textura de niebla de ART-T21 |
| Revisión de rendimiento y del aspecto general para publicar (Steam u otra plataforma) | ART-P02, 16-10 | Perfilado, LOD, batching, pulido visual |
| Malla procedural `TerrainDrape` para ríos y caminos adaptados al relieve (curvas, ríos dentro de casillas) | 15-10 (`07` §6.1.8) | Compartida con los caminos de ART-T06 |
| Escenarios adicionales con el mismo motor de reglas | 15-10 | `ReliefRules.allowsRiver` y el resto de reglas ya son datos |
| **Escenarios y campaña (C):** `ScenarioDefinition` = mapa + calendario + objetivos + finales + reglas de validación + unidades y líderes disponibles; varios puntos clave en lugar de una sola plaza | Escalabilidad, 23-10 (DA-62) | Ejemplos del equipo, **como hipótesis**: la toma de Lima por los rebeldes, o la derrota de Túpac Amaru en Puno tras años de combates en lugar de su captura. Antes del 30 nov solo se hace lo que evita deuda: validador por datos (Issue propio, S3) e `isSupplyBase` y `SettlementCaptured` (`11` §5.4, §6.4, §6.17) |
| **Escenarios y campaña (D):** `CampaignDefinition` = grafo de escenarios con ramas según el resultado y herencia entre mapas (líderes, recursos, unidades) | Escalabilidad, 23-10 (DA-62) | Depende del guardado (DA-15). Cada línea contrafactual lleva el rótulo «Alternativo (contrafactual)» y su propia revisión de lore (`05` §9) |
| Caminos por patrón de máscara: piezas de curva 60°/120°, recta de 180° y cruces (13 clases por rotación) en lugar de centro + rayo (opción B) | US-02, 19-10 | Arte: más piezas; código: tabla máscara → pieza. La cinta `TerrainDrape` (opción C) es la fila de arriba |
| *Patrullar* del jugador: la unidad camina en bucle entre dos casillas | D-02, decisión 22-10 | 🟡 Extensión. Traería reglas nuevas de ración, abandono e interrupción; casilla reservada y oculta en el panel de órdenes (`01` §18.7) |
| Pantalla de reasignación de atajos de teclado | D-02, decisión 22-10 | `PerformInteractiveRebinding` + JSON. El panel ya lee `InputAction`s, así que no hay deuda al añadirla (`11` §6.22) |
| Minimapa del HUD (si no entra en el Sprint 5) | D-02, decisión 22-10 | Solo entra como P2 en S5 si M4 (22 nov) llega a tiempo (`01` §18.3). Requiere cámara o textura extra y lectura de la niebla |
| Velocidades separadas de movimiento y de combate del turno realista | D-02, decisión 22-10 | Hoy hay una sola opción (normal / rápida / saltar) en Opciones (`01` §18.2) |
