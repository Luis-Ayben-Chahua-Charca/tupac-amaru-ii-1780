# Sprint 5 — Campaña, finales y entrega

| | |
|---|---|
| **Fechas** | **jue 12 – lun 30 nov 2026** (19 días) |
| **Objetivo del sprint** | *Se juega la partida completa de 60 turnos: calendario y eventos, tomar el Cusco por cualquiera de las 2 vías y ver uno de los 3 finales, con guion, tutoriales, audio y menús; se prueba con jugadores y se entrega.* **Arte:** *mundo completo y congelamiento.* |
| **Hitos** | **M4 — Campaña y congelamiento** + **A3** (dom 22 nov) `v0.9.0` · **M5 — Entrega** (lun 30 nov) `v1.0.0` |
| **Planning** | jue 12 nov · **Review + retro** lun 30 nov |
| **Milestone de GitHub** | `Sprint 5 — Campaña, finales y entrega` (vence 30 nov) |

> Estado: **planificado**; se ajusta en la planning del 12 nov. Del 23 al 30 nov **solo** QA, balance, corrección de errores y entrega (sin funcionalidades nuevas).

## Backlog del sprint

| ID | Título (= título del Issue) | Tipo | Est. | Prio | Criterios / pruebas | Hito |
|---|---|---|:-:|:-:|---|:-:|
| US-24 | `feat(calendar): eventos del calendario T0, T20, T40, T50 y T60` | Dominio + Aplicación | M | P0 | Intimación, avisos T16/T18, cartas de Micaela con efecto solo sin preparación, salidas en T40, llegada de Avilés → **TC-TURN-09…14** | M4 |
| US-26 | `feat(endings): tomar el Cusco, finales y final anticipado` | Dominio + UI | M | P0 | Vías A y B; Final 1/2/3 por ventana de turnos; final anticipado; `EndingDefinition` con ilustración; pantalla "Lo que ocurrió" → **TC-END-01…11, TC-CTRL-03** | M4 |
| US-27 | `feat(objectives): objetivos v2 por fase` | Dominio + UI | M | P0 | Cadena de `02_LDD` §7 (🔶 DA-56); la fase 1 es el tutorial; nunca bloquea → **TC-OBJ-01…04** | M4 |
| US-28 | `feat(narrative): guion, cartas, fichas y tutoriales integrados` | Datos + UI | M | P0 | Textos por clave de `04_Guion` (incluidos TUT-11…14 de ocultación y panel de órdenes) | M4 |
| US-32 | `feat(ui): menú principal, pausa, opciones y créditos` | UI | M | P0 | Volumen, velocidad del turno realista, Mostrar ayudas / Volver a mostrar ayudas, créditos y Nota de los autores | M4 |
| US-29 | `feat(audio): música por fase y efectos de sonido` | Audio | M | P1 | `08_Audio`: 3 fases, SFX con sus reemplazos (incl. S-34/S-35) | M4 |
| QA-01 | `test(sim): simulaciones SIM-01…13 y partida determinista` | QA | M | P0 | Bots sin *soft-lock*; mismo hash con la misma semilla → **SIM-01…13, TC-INV-04** | M5 |
| QA-02 | `test(playtest): playtests, ajuste de balance y reporte de pruebas` | QA | L | P0 | Playtests de `12_QA` §9; duración 40–60 min; daltonismo y escala de grises → **TC-3D-06, TC-3D-07** | M5 |
| QA-03 | `docs(eval): evaluación educativa exploratoria (DA-13)` | Docs | M | P1 | Cuestionario pre/post y protocolo | M5 |
| D-06 | `docs(entrega): nota de los autores, créditos y licencias` | Docs | S | P0 | Licencias de assets (incluido Mixamo) y nota de representación | M4 |
| REL-01 | `chore(release): build final v1.0.0 y entrega` | Proceso | S | P0 | PR `develop` → `main`, tag `v1.0.0`, Release con el build | M5 |

**Recortes si M4 no está el 22 nov** (`10_Plan` §7): objetivos v2 solo de la fase 1, audio con pistas planas, Micaela con 1 modo.

## Pista de arte 3D (A3, dom 22 nov — congelamiento)

| ID | Título (= título del Issue) | Horas | Prio |
|---|---|---:|:-:|
| ART-T07 | `art(mapa): zona del Cusco` | 7 | P0 |
| ART-T06 | `art(mapa): caminos procedurales (centro + rayo, 2 niveles)` | 3 | P0 |
| ART-T13 | `art(mapa): bordes de asentamiento` | 3 | P0 |
| ART-T08 | `art(mapa): marcadores de ruta y costo` | 1,5 | P0 |
| ART-T09 | `art(mapa): look de niebla de guerra` | 2 | P0 |
| ART-B07 | `art(edificios): marcador de posición realista` | 1 | P0 |
| ART-B08 | `art(edificios): indicador de progreso` | 1 | P0 |
| ART-U23 | `art(fauna): ovejas` | 1 | P0 |
| ART-U25 | `art(fauna): llamas/alpacas` | 1 | P0 |
| ART-B01 | `art(edificios): base de mando de Tungasuca` | 3 | P0 |
| ART-B05 | `art(edificios): iglesia/capilla` | 2,5 | P0 |
| ART-T14 | `art(mapa): Sacsayhuamán` | 2 | P0 |
| ART-T10 | `art(mapa): props de ambientación` | 3 | P1 |
| ART-T15 | `art(mapa): efectos de río y puna` | 1,5 | P1 |
| ART-U24 | `art(fauna): vacas` | 1 | P1 |
| ART-U26 | `art(fauna): vizcachas` | 0,5 | P1 |
| ART-T16 | `art(terreno): variantes de colina (2)` | 1,5 | P1 |
| ART-T17 | `art(terreno): variantes de montaña (2)` | 2 | P1 |
| ART-T18 | `art(terreno): capulí e icono de frutales` | 2 | P1 |
| ART-T19 | `art(terreno): molle (variante de matorral)` | 1 | P1 |
| ART-T20 | `art(terreno): faja plana para ríos en colina y montaña` | 1,5 | P1 |
| ART-T21 | `art(mapa): shader de niebla por posición` (punto de control 18 nov; si no, opción A en ART-T09) | 6 | P1 |
| ART-T22 | `art(mapa): variantes de piezas de camino` (opción A; lista en `GridVisualSettings`) | 1,5 | P1 |
| **Total P0 + P1** | | **49,5 h** (P0 28 · P1 21,5) | ≈ 4,5 h/día hasta el 22 nov |

**P2 (sin Issue hasta que A3 esté cerrado):** herrería improvisada, `lookout`, `gallop`, ilustración de la intimación, cinemáticas CIN-01…03 (`09_Lista_de_Recursos` §9.4, `DA-20`).

## Definición de "M5 cumplido" (30 nov)
1. Partida completa de principio a fin con cualquiera de los 3 finales, sin *soft-lock* (SIM-01…13 en verde).
2. Criterios de salida de `12_QA` §12 cumplidos; reporte de pruebas, playtests y evaluación adjuntos.
3. Release `v1.0.0` en `main` con el build de Windows.

## Review y retrospectiva (completar el 30 nov)

| Historia | Estado | Nota |
|---|---|---|
| | | |

| ¿Qué funcionó? | ¿Qué no funcionó? | Acción (dueño) |
|---|---|---|
| | | |
