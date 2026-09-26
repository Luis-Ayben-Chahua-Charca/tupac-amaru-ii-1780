# 10 — Plan de Producción (Roadmap)
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 1.2 · **Estado:** 🟢 replanificado el 25-09-2026 (Sprint 1 cerrado; paso a 3D low-poly)
**Depende de:** `01_GDD`, `07_Biblia_de_Arte`, `09_Lista_de_Recursos`, `11_Arquitectura_Tecnica_TDD`, `12_Plan_de_Pruebas_y_QA`

> **Supuestos [D]:** equipo de 2 personas (Amaru GameDevs); metodología Scrum; **entrega final el domingo 1 de noviembre de 2026** (🔶 `DA-08`: confirmar con el docente).
> **v1.1:** el Sprint 1 se extendió hasta el viernes 25 de setiembre; los Sprints 2–4 pasan a 12–13 días. Ver §4.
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
| **Milestone por sprint** (repositorio) | `Sprint 1 — Fundamentos` (cerrado, 25 set) · `Sprint 2 — Núcleo jugable` (8 oct) · `Sprint 3 — Casillas, campaña y eventos` (20 oct) · `Sprint 4 — Contenido, pulido y pruebas` (1 nov). **Todo issue pertenece a un milestone.** La barra de progreso del milestone es el *burndown* simplificado del sprint |
| **Issue** | Una historia, tarea, recurso de arte o bug. Título en formato Conventional Commits |
| **Etiquetas** | `type:*` (feature, bug, docs, art, audio, data, chore) · `P0/P1/P2` · `area:*` · `track:codigo` / `track:arte` |
| **Project (tablero)** `Tupac Amaru II 1780` | Vinculado al repositorio. Campos personalizados: **Pista** (Código · Arte 3D · Docs · QA), **Estimación** (S · M · L), **Horas est.** (número, para arte), **Hito** (M1…M5, A1…A3), **Sprint** (iteración, opcional para la vista *Roadmap*) |
| **Vistas del Project** | ① *Board* del sprint actual (filtro `milestone:"Sprint 2 …"`), columnas `Backlog / Por hacer / En curso / En revisión / Hecho` · ② *Tabla* agrupada por **Pista** con suma de *Horas est.* · ③ *Roadmap* por **Sprint** para ver todo el calendario |
| **Automatizaciones** | *Item added → Backlog* · *Item closed → Hecho* · *Pull request merged → Hecho* |
| **Releases** | Un tag por hito de código (`v0.1.0`…`v1.0.0`) con el build de Windows adjunto |

Configuración paso a paso y script: `docs/guias/01_Configuracion_Repositorio_y_Unity.md` §9 y `docs/guias/configurar_github.sh`.

## 2. Hitos (milestones)

### 2.1 Hitos de producto (pista de código)

| Hito | Descripción | Criterio de aceptación | Fecha objetivo | Versión |
|---|---|---|---|---|
| **M0 — Documentación** | Conjunto de documentos + repositorio | 13 documentos en `docs/`; repo con proyecto Unity que compila y pruebas EditMode en verde | **vie 25 set** ✅ | `v0.0.1` |
| **M1 — Prototipo del núcleo** | Mapa hex 3D + movimiento + costos + niebla + turnos | Se puede mover una unidad por un mapa de prueba con costos y niebla, y terminar turno | **jue 8 oct** | `v0.1.0` |
| **M2 — Casillas y economía** | Casillas-edificio, acciones con duración, recursos | Cosechar, reclutar y fabricar funcionan y consumen turnos | **mié 14 oct** | `v0.2.0` |
| **M3 — Campaña jugable** | Objetivos, eventos forzados, IA básica | Un jugador puede completar los 3 actos (con placeholders donde falte arte) | **sáb 24 oct** | `v0.3.0` |
| **M4 — Contenido y pulido** | Guion, fichas, arte y audio integrados, pantalla de cierre | Partida completa con texto final y arte v1; **congelamiento de funcionalidades y de arte** | **jue 29 oct** | `v0.9.0` |
| **M5 — Pruebas y entrega** | QA, ajuste de balance, evaluación educativa | Criterios de salida de QA cumplidos; build final | **dom 1 nov** | `v1.0.0` |

### 2.2 Hitos de arte (pista paralela)

| Hito | Descripción | Criterio de aceptación | Fecha | Coincide con |
|---|---|---|---|---|
| **A1 — Pipeline validado** | Prueba vertical: un modelo recorre todo el flujo Blender → Unity | Comunero con `idle` y `walk` en el prefab de juego, con textura-paleta, luz y cámara definitivas; kit de terreno v0 (valle, puna, montaña, agua) | **jue 8 oct** | Review Sprint 2 (M1) |
| **A2 — Elenco completo** | Todas las unidades jugables y enemigas | 8 unidades + caballo con `idle`, `walk`, `work`, `attack_melee`, `retreat`; chacra y pueblo | **mar 20 oct** | Review Sprint 3 |
| **A3 — Mundo completo** | Congelamiento de arte | Casillas-edificio, Cusco, bosque, caminos y look de niebla; CIN-01 si entra | **jue 29 oct** | M4 |

## 3. Cronograma por sprint

| Sprint | Inicio | Fin | Días | Código | Arte 3D |
|---|---|---|---:|---|---|
| **1 — Fundamentos** | lun 7 set | **vie 25 set** | 19 | Documentación, repositorio, proyecto Unity | Decisión de estilo 3D |
| **2 — Núcleo jugable** | **sáb 26 set** | jue 8 oct | 13 | M1 | A1 |
| **3 — Casillas, campaña y eventos** | vie 9 oct | mar 20 oct | 12 | M2 y M3 parcial | A2 |
| **4 — Contenido, pulido y pruebas** | mié 21 oct | dom 1 nov | 12 | M3, M4, M5 | A3 + cinemáticas (P1/P2) |

### Sprint 1 — Fundamentos (7–25 set) · ✅ cerrado
- ✅ Documentación de diseño (M0): 13 documentos.
- ✅ Repositorio Git + estructura + `README`, `CONTRIBUTING`, `.gitignore`, `.gitattributes`.
- ✅ Proyecto Unity 6 LTS (plantilla **Universal 3D**) dentro del repositorio, con asmdef por capas.
- ✅ Decisión: 3D low-poly (`DA-06`).
- 🟡 Rejilla hex: **solo la semilla** (`HexCoord` + pruebas). **Pasa al Sprint 2** (carry-over).

### Sprint 2 — Núcleo jugable (26 set – 8 oct)
- **Código:** *carry-over* rejilla hex completa (mapa de prueba 3D con prismas, terrenos, costos) · cámara RTS en perspectiva y selección por rayo · A* · niebla · unidades y selección · turnos y `ActionQueue` · recursos y HUD básico → **M1 / `v0.1.0`**.
- **Arte:** prueba vertical → **A1**.
- Backlog: `docs/sprints/sprint-02.md`.

### Sprint 3 — Casillas, campaña y eventos (9–20 oct)
- **Código:** casillas-edificio y acciones (`InteractionDefinition`) → **M2 el 14 oct** · `ObjectiveManager`, `EventScheduler` (T20 y hambre) · combate determinista e IA simple · `Animator` conectado a los estados de unidad (mover, trabajar, atacar, retirarse).
- **Arte:** elenco completo y animaciones → **A2**.

### Sprint 4 — Contenido, pulido y pruebas (21 oct – 1 nov)
- **Código:** cerrar M3 (**24 oct**) · guion, fichas, audio · pantalla de cierre · Nota de los autores · **29 oct: congelamiento (M4)** · QA, simulaciones SIM-01…08, playtests, evaluación educativa → **M5 / `v1.0.0`**.
- **Arte:** mundo completo → **A3 (29 oct)** · cinemáticas CIN-01 (P1), CIN-02/03 (P2) solo si A3 está cerrado.

## 3b. Pista de arte 3D: capacidad y reparto

**¿Hace falta programar tiempo para los modelos?** Sí. Aunque sean simples, el arte 3D P0 suma **~100 horas** (`09_Lista_de_Recursos` §9) y lo hacen las mismas dos personas que programan. Si no se planifica, compite en silencio con el código y el retraso aparece recién en el Sprint 4. Por eso:

1. El arte se hace **en paralelo** al código (no en sprints aparte), **dentro del mismo milestone** del sprint, con la etiqueta `track:arte`.
2. Tiene **hitos propios** (A1–A3) alineados con las reviews, y horas estimadas por recurso.
3. **La programación nunca espera al arte:** cada prefab funciona con un placeholder primitivo y el modelo se reemplaza después (`07_Biblia_de_Arte` §7).
4. En cada review se comparan **horas estimadas vs. reales**; si A1 se desvía más de un 30 %, se recalcula A2/A3 y se aplica §7.

| Sprint | Recursos de arte (IDs de `09_Lista_de_Recursos`) | Horas est. | Ritmo aprox. |
|---|---|---:|---|
| 2 (A1) | ART-P01, P02 · ART-U00 (malla base + rig) · ART-U01 comunero · ANI-H01 `idle`, ANI-H02 `walk` · ART-T01, T02, T04, T05 | ~30 h | ~2,5 h/día |
| 3 (A2) | ART-U02…U08 · ART-U09…U12 (estandartes, anillos, armas, caballo) · ANI-H03…H05 · ANI-C01…C03 · ART-B02 chacra, B04 pueblo | ~44 h | ~3,5 h/día |
| 4 (A3) | ART-B01, B03, B05, B07, B08 · ART-T03, T06, T07, T08, T09 · (P1) CIN-01, ART-T10, ART-B06, ANI-H06/H07 | ~26 h P0 + ~21 h P1 | ~3 h/día hasta el 29 oct |

**Atajos permitidos para ganar tiempo:** auto-rig y animaciones base de Mixamo para humanos; una sola textura-paleta; variantes de una misma malla en lugar de modelos nuevos; cinemáticas con Timeline + Cinemachine usando los mismos modelos.

## 4. Replanificación (registro)

| Fecha | Cambio | Motivo |
|---|---|---|
| 18-09-2026 | Se propone tomar la documentación (M0) como entregable principal del Sprint 1 | El Sprint 1 ya estaba en curso |
| 25-09-2026 | Sprint 1 extendido del 20 al 25 set. Sprint 2 inicia el 26 set. Sprints 2–4 se acortan a 12–13 días para mantener la entrega del 1 nov. La rejilla hex pasa al Sprint 2 | Documentación completa y montaje del repositorio llevaron más tiempo del previsto |
| **25-09-2026** | **Paso a 3D low-poly** (antes 2D plano). Plantilla Unity *Universal 3D*. Pista de arte paralela con hitos A1–A3. Gestión con GitHub Projects y un milestone por sprint | Decisión del equipo; hay disponibilidad para modelar y animar |

**Alternativa (si el docente confirma una fecha posterior, `DA-08`):** mantener sprints de 14 días → S2 26 set–9 oct, S3 10–23 oct, S4 24 oct–6 nov. Solo cambian las fechas; el contenido de cada sprint no varía. Con 3D, esta alternativa es **recomendable** si está disponible.

**Si el plazo real es más corto que el 1 de noviembre:** aplicar los recortes de §7 desde el Sprint 2.

## 5. Diagrama de Gantt

```mermaid
gantt
    title Tupac Amaru II 1780 — Plan de producción v1.2 (código + arte 3D)
    dateFormat  YYYY-MM-DD
    axisFormat  %d/%m
    section Sprint 1
    Documentación de diseño (M0)         :done, s1a, 2026-09-07, 2026-09-25
    Repositorio y proyecto Unity         :done, s1b, 2026-09-21, 2026-09-25
    Hito M0                              :milestone, 2026-09-25, 0d
    section Código S2
    Rejilla hex 3D (carry-over)          :s2a, 2026-09-26, 2026-09-30
    Cámara RTS y selección               :s2f, 2026-09-28, 2026-10-01
    Movimiento A* y niebla               :s2b, 2026-09-29, 2026-10-05
    Turnos y ActionQueue                 :s2c, 2026-09-30, 2026-10-06
    Recursos y HUD                       :s2d, 2026-10-03, 2026-10-08
    Hito M1                              :milestone, 2026-10-08, 0d
    section Código S3
    Casillas-edificio y acciones         :s3a, 2026-10-09, 2026-10-14
    Hito M2                              :milestone, 2026-10-14, 0d
    Objetivos y eventos forzados         :s3b, 2026-10-12, 2026-10-19
    Combate, IA y Animator               :s3c, 2026-10-14, 2026-10-20
    section Código S4
    Campaña completa (M3)                :s4a, 2026-10-21, 2026-10-24
    Hito M3                              :milestone, 2026-10-24, 0d
    Guion, fichas y cierre               :s4b, 2026-10-21, 2026-10-29
    Congelamiento (M4)                   :milestone, 2026-10-29, 0d
    QA y balance                         :s4d, 2026-10-24, 2026-11-01
    Evaluación educativa                 :s4e, 2026-10-27, 2026-11-01
    Entrega (M5)                         :milestone, 2026-11-01, 0d
    section Arte 3D
    Prueba vertical (paleta, rig, comunero) :a1, 2026-09-26, 2026-10-05
    Kit de terreno v0                    :a2, 2026-10-02, 2026-10-08
    Hito A1                              :milestone, 2026-10-08, 0d
    Unidades, caballo y animaciones      :a3, 2026-10-09, 2026-10-20
    Hito A2                              :milestone, 2026-10-20, 0d
    Edificios, Cusco, caminos, niebla    :a4, 2026-10-16, 2026-10-29
    Hito A3 (congelamiento de arte)      :milestone, 2026-10-29, 0d
    Cinemática CIN-01 (P1)               :a5, 2026-10-26, 2026-10-30
```

## 6. Dependencias críticas

```text
Rejilla hex → Movimiento → Niebla → Objetivos de exploración
Turnos → ActionQueue → Casillas-edificio → Economía
Datos (ScriptableObjects) → Objetivos + Eventos + Balance
Objetivos + Eventos + IA → Campaña completa → Cierre → QA
Arte: textura-paleta + malla base + rig (A1) → todas las unidades → animaciones → Animator en juego (S3)
Arte: kit de terreno v0 (A1) → mapa real de 36 hex (S3) → Cusco y caminos (A3)
Placeholders (primitivos) → permiten avanzar el código sin esperar ningún modelo
```

**Regla:** usar **placeholders** (cápsulas y prismas con color de paleta) hasta que el modelo esté ✅; no bloquear la programación por el arte.

## 7. Plan de recortes (si falta tiempo) — en este orden
1. Cinemáticas CIN-02 y CIN-03 → pantallas de texto (`DA-20`).
2. Vía "negociación" del Acto III → solo texto (`DA-03`).
3. Cinemática CIN-01 → texto del prólogo sobre un plano fijo del mapa.
4. Animaciones P1/P2 (`attack_ranged`, `hit`, `gallop`, `lookout`) → se reutiliza `attack_melee`/`walk`.
5. Música adaptativa → pistas planas.
6. Evento de excomunión → solo ficha.
7. Retrato de Túpac Amaru II y diario de fichas.
8. Props de ambientación y tambo → tiles sin decoración.
9. Un solo nivel de dificultad.

**No recortar:** niebla, casillas-edificio, objetivos 1–8, evento T20, evento de hambre, pantalla de cierre, Nota de los autores, y las 8 unidades con `idle`/`walk`/`retreat`.

> Con sprints de 12–13 días, **revisar este plan en la review del Sprint 2 (8 oct)**: si M1 **o** A1 no están completos, aplicar los recortes 1–3 desde el Sprint 3.

## 8. Definición de Hecho (DoD) general
**Código:** (1) cumple sus criterios de aceptación (`12_Plan_de_Pruebas_y_QA`); (2) tiene pruebas automáticas si es lógica; (3) no rompe pruebas existentes; (4) pasa revisión de otro miembro en un PR; (5) su documentación se actualizó si cambió el diseño; (6) datos en ScriptableObjects, no hardcodeados; (7) está fusionado en `develop` con un commit que sigue Conventional Commits.
**Arte:** (1) respeta el presupuesto de `07_Biblia_de_Arte` §5.2; (2) usa la textura-paleta y el material compartido; (3) se ve y se distingue desde la cámara de juego (y en escala de grises); (4) está en su prefab con Animator funcionando; (5) pasó la revisión de representación (§8 de la Biblia de Arte); (6) `.blend` en `art-source/`, `.fbx` + `.meta` en `Assets/`; (7) estado ✅ en `09_Lista_de_Recursos` y horas reales anotadas en el issue.

## 9. Gestión de riesgos

| # | Riesgo | Prob. | Impacto | Mitigación | Dueño |
|---|---|---|---|---|---|
| R1 | Alcance mayor al tiempo | **Muy alta** (sprints cortos + 3D) | Alto | Plan de recortes §7; P0/P1/P2; revisión el 8 oct | — |
| R2 | Soft-lock por ausencia de límite de turnos | Media | Alto | Invariantes + simulaciones degeneradas | — |
| R3 | Mucho contenido de guion | Media | Medio | Reutilizar fichas del dossier; 8 objetivos, 4 eventos | — |
| R4 | Balance sin probar | Alta | Medio | Datos configurables; playtests tempranos | — |
| R5 | Errores históricos o de representación | Media | Alto | Verificación de [B]; revisión externa (`DA-14`) | — |
| R6 | **Arte 3D consume más horas de lo estimado** | Alta | Alto | Prueba vertical A1 mide el ritmo real; paleta única; malla base compartida; Mixamo; placeholders; recortes 1–4 y 8 | — |
| R7 | Dependencia de dos personas | Media | Alto | Documentación al día; rotación de roles | — |
| R8 | Problemas de licencias | Baja | Medio | Registrar origen y licencia de cada asset (incl. Mixamo) | — |
| R9 | Conflictos de merge en escenas/prefabs de Unity | Media | Medio | Una persona por escena; prefabs pequeños; Force Text + UnityYAMLMerge | — |
| R10 | **Sobrecosto técnico del 3D** (cámara, selección por rayo, niebla visual, Animator) | Media | Medio | La lógica sigue en el dominio (sin cambios); solo cambia la presentación; tareas explícitas en el Sprint 2 | — |
| R11 | Cinemáticas se comen el tiempo de QA | Media | Alto | Son P1/P2; solo tras cerrar A3; nunca después del 30 oct | — |
| R12 | Código generado por agente que nadie entiende o que viola la arquitectura | Media | Medio | `AGENTS.md` con zonas verde/amarilla/roja; PR pequeños; CI `domain-tests`; el humano debe poder explicar cada PR que fusiona (es un proyecto de curso) | — |

## 9b. Entregables académicos
Propuesta en PPT (hecha) · documento técnico de planeación (este conjunto, en el repositorio) · build jugable · reporte de pruebas · evaluación educativa exploratoria.

## 10. Decisiones abiertas
`DA-03` · `DA-08` (fecha de entrega confirmada y roles; **las fechas de sprint ya están fijadas**) · `DA-13` (evaluación educativa) · `DA-15` (guardado) · `DA-20` (alcance de cinemáticas).
