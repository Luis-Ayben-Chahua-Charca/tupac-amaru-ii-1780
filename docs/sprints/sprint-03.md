# Sprint 3 — Economía y logística

| | |
|---|---|
| **Fechas** | **jue 15 – mié 28 oct 2026** (14 días) |
| **Objetivo del sprint** | *El jugador equipa comuneros, los pone a trabajar en bucle, fabrica, abastece al ejército con raciones y arrieros, y usa caballos.* **Arte:** *props, distintivos, líderes rebeldes y edificios de la economía.* |
| **Hitos** | **M2 — Economía y logística** (mié 28 oct) · `v0.2.0` · A2 (1.ª parte) |
| **Planning** | jue 15 oct · **Review + retro** mié 28 oct |
| **Milestone de GitHub** | `Sprint 3 — Economía y logística` (vence 28 oct) |

> Estado: **planificado**; se ajusta en la planning del 15 oct con la review del Sprint 2.
> Estimación: **S** ≤ ½ día · **M** ≈ 1 día · **L** 2–3 días. Capacidad: ~28 días-persona, menos ~6 de arte ≈ **22 de código**.

## Backlog del sprint

| ID | Título (= título del Issue) | Tipo | Est. | Prio | Criterios / pruebas |
|---|---|---|:-:|:-:|---|
| — | `feat(text): catálogo de textos por clave` | Datos | S | P0 | `TextCatalog`: `ScriptableObject` en `Data` con entradas {clave, texto} y parámetros `{n}`, `{pueblo}`…; el contenido se **copia a mano** desde `04_Guion` (E-*, TT-*, `ui.*`, `res.*`, `place.*`), que sigue siendo la fuente de autor; prueba EditMode: toda `textKey` usada en un `.asset` existe en el catálogo; una clave faltante se muestra como ⟦clave⟧, también en la build (decisión 31-10); generarlo desde `04` queda para después del curso. **Va antes de US-11** (decisión 31-10) |
| US-10 | `feat(resources): 5 recursos, reserva general e inventario del Depósito` | Dominio | M | P0 | Comida, Madera, Metal, Pólvora, Textiles con topes; objetos en el Depósito; nunca negativos; **reserva por facción** (`ResourcePool` indexado por `Faction`; en el MVP solo la rebelde tiene datos, decisión 24-10) → **TC-RES-01, TC-RES-04…08, TC-INV-05** |
| US-09 | `feat(economy): órdenes de producción y trabajo en bucle` | Dominio | L | P0 | `ProductionOrder` (`totalTurns` fijado al iniciar, recursos descontados al iniciar); `TileWork` (progreso en la casilla, `yieldSnapshot`, un trabajador, progreso perdido si se va); tala con hacha y stock finito; **recolección de frutales** (cualquier unidad, a su carga, stock 12, sin abandono; decisión 14-10) → **TC-ACT-02…05, TC-ACT-07, TC-WORK-01…14, TC-PROD-01…05, TC-PROD-07, TC-PROD-08** |
| US-13 | `feat(logistics): raciones, abandono, forrajeo y marcha forzada` | Dominio | L | P0 | Abastecido / Desplegado / Sin víveres; el abandono solo se reinicia con abasto del mando; retiro a 4 → **TC-RAT-01…11** |
| US-14 | `feat(buildings): edificios con lista de habilidades` | Dominio + Datos | L | P0 | Depósito, Herrería, Chacra, Corral, Obraje, Casa del corregidor, Establo, Tambo, Iglesia (visual) → **TC-UNIT-03** |
| US-15 | `feat(items): equipar y fabricar objetos` | Dominio + Datos | M | P0 | Recetas de `03_Balance` §7.7 (incluidos hacha y equipo de explorador); equipar en el Depósito o a 1 casilla |
| US-22 | `feat(ui): paneles de unidad, casilla, Depósito y producción` | UI | L | P0 | Según los wireframes de D-02; órdenes nuevas en el panel de órdenes (Trabajar, Equipar, Forrajear…) |
| US-16 | `feat(horses): caballos como entidad` | Dominio | L | P0 | En establo / montado / suelto; ensillar, montar, desmontar, reata (2), captura, cría → **TC-HORSE-01…09** |
| US-17 | `feat(logistics): arriero, Repartir y encargo de pólvora` | Dominio | M | P0 | Comunero + alforjas + animal de carga; carga 20; Repartir; encargo en el Tambo (1 a la vez) → **TC-ARR-01…07** |
| D-05 | `docs(ai): diseño de la IA realista` | Docs | S | P0 | Árbol de decisiones, parámetros, **visibilidad propia y ocultación** (P-03 §2.4) |

**Total P0 de código:** ≈ **17 días-persona** frente a ~22 disponibles. Si M2 se atrasa: US-16 sin reata, captura ni cría; US-17 sin encargo (stock fijo).

## Pista de arte 3D (A2, 1.ª parte · mié 28 oct)

| ID | Título (= título del Issue) | Horas | Prio |
|---|---|---:|:-:|
| ART-U11 | `art(props): armas de mano (lanza, huaraca, mosquete)` | 2 | P0 |
| ART-U13 | `art(props): herramientas (taclla, lazo, martillo, pico, hacha, alforjas)` | 2,5 | P0 |
| ART-U15 | `art(unidades): distintivos de profesión` | 1,5 | P0 |
| ART-U09 | `art(unidades): estandartes y forma de bando` | 2 | P0 |
| ART-U10 | `art(unidades): anillos y marcadores de estado` | 2 | P0 |
| ART-U17 | `art(lideres): Túpac Amaru II` | 2 | P0 |
| ART-U18 | `art(lideres): Micaela Bastidas` | 2 | P0 |
| ART-U19 | `art(lideres): Tomasa Tito Condemayta` | 1,5 | P0 |
| ART-U22 | `art(lideres): marcador de aura` | 1 | P0 |
| ANI-H03 | `art(anim): humano work` | 2 | P0 |
| ANI-H04 | `art(anim): humano attack_melee` | 2 | P0 |
| ANI-H05 | `art(anim): humano retreat` | 1,5 | P0 |
| ART-B02 | `art(edificios): chacra` | 2 | P0 |
| ART-B04 | `art(edificios): pueblo` | 3,5 | P0 |
| ART-B15 | `art(edificios): casa colonial genérica (placeholder)` | 2 | P0 |
| ART-B09 | `art(edificios): depósito` | 2,5 | P0 |
| ART-B03 | `art(edificios): herrería` | 3 | P0 |
| ART-B13 | `art(edificios): corral` | 1,5 | P0 |
| ART-B10 | `art(edificios): obraje` | 2,5 | P0 |
| ART-B11 | `art(edificios): casa del corregidor` | 2,5 | P0 |
| ART-B06 | `art(edificios): tambo` | 2 | P0 |
| **Total** | | **43,5 h** | ≈ 3,1 h/día |

## Definición de "M2 cumplido" (demo del 28 oct)
1. Equipar un comunero en el Depósito y asignarlo a una chacra: trabaja en bucle y entrega comida cada 3 turnos.
2. Fabricar un objeto en la Herrería: "Listo en N turnos" se cumple exactamente.
3. Una unidad desplegada consume de su carga; sin víveres se mueve 1 casilla; el abandono sube y a 4 se retira.
4. Un arriero reparte raciones y reinicia el abandono; un caballo se monta, se desmonta y queda suelto.
5. Test Runner y `dotnet test` en verde con los TC del sprint; build `v0.2.0` en `main`.

## Review y retrospectiva (completar el 28 oct)

| Historia | Estado | Nota |
|---|---|---|
| | | |

| ¿Qué funcionó? | ¿Qué no funcionó? | Acción (dueño) |
|---|---|---|
| | | |
