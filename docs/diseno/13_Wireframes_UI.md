# 13 — Wireframes de UI (D-02)
**Proyecto:** Tupac Amaru II 1780 — *El camino al Cusco* · **Versión:** 0.4 · **Estado:** 🟡 **borrador con las decisiones del Planificador del 22-10 incorporadas** (Issue #16, `D-02`). **Aprobados por el equipo:** §2 (incluido el *Briefing*), §7, §9 y el submenú de Equipar (§6). **Decididos por el Planificador (decisión 22-10):** HUD, selección, ración, panel de órdenes, atajos, estados, alcance y textos (§11).
**Depende de:** `01_GDD` §18 · `07_Biblia_de_Arte` §4, §6.4, §9 · `11_TDD` §6.22 · `12_Plan_de_Pruebas` §4.26 (TC-CMD) · `03_Balance`
**Lo implementan:** US-11 (#11, HUD) · US-30 (#28, panel de órdenes) · US-22 (#33, paneles) · US-32 (#92, menús). **Lo dibujan:** `ART-UI01`…`ART-UI22` (`09` §4).

> Este documento define **qué pantallas y paneles existen, qué muestran, en qué estados están y qué evento los actualiza**. No define reglas ni números del juego (eso es `01` y `03`) ni el arte final (`07`). Todo lo que no sale de un documento va marcado **[D]** (propuesta del Design Master). Lo que el equipo decidió y se aparta de `01` §18 va marcado **[E]** (decisión del equipo, 22-10) y está en §11 para que el Planificador lo lleve a `01`, `11` y `12`.

## 0. Cómo leer este documento
- **Los wireframes no están a escala:** indican zonas y jerarquía, no píxeles. Referencia: **1920×1080**, *Canvas → Scale With Screen Size*, uGUI + TextMeshPro (`DA-17` 🔶).
- **Símbolos:** `[ Botón ]` botón · `▮` icono · `▢` casilla de icono · `<valor>` dato real del juego (`03_Balance` o el estado; **nunca un número inventado**) · `░` deshabilitado · `⚑` aviso · `▸` desplegable · `☐ / ☑` objetivo pendiente / cumplido.
- **Textos:** los del wireframe son orientativos. Los textos finales son **claves** (`ui.<área>.<clave>` [D]) y los redacta el equipo; las fichas históricas se copian de `04_Guion` y se escriben con el vocabulario de `05_Biblia_de_Lore` §9.
- **Eventos:** los nombres que ya existen en el TDD (`TurnStarted`, `MilestoneFired`, `OrderCompleted`, `UnitRetired`, `TileChanged`) se usan tal cual. Los demás son **[D] nombres propuestos** para el agente de código. La UI **solo escucha** el `EventBus`; nunca modifica el `GameState` ni consulta en `Update()`.
- **Prioridad:** §3–§7 (A–F) detallados, **P0 del Sprint 2**. §8 (G–J) esbozos P0 para el Sprint 3. §9 (K–M) esbozos para el Sprint 5.

## 1. Principios (resumen de `01` §18.5 y `07` §9)
1. **Previsualizar antes de confirmar:** ruta y costo, duración y costo de producción, rendimiento del ciclo, resultado esperado de un combate.
2. **Explicar siempre la razón:** todo botón deshabilitado dice por qué (tooltip con la clave de razón del `ValidationResult`). Sin sorpresas injustas.
3. **Accesibilidad:** nunca solo color (icono y forma), tamaño de texto ajustable, contraste AA.
4. **Una sola fuente de reglas:** el panel de órdenes, el clic derecho y la IA usan `GetAvailableActions` (`11` §6.22).
5. **Representación (`01` §7 y `05` §9):** comuneros como personas con el nombre de su pueblo, no como masa; los auxiliares indígenas se identifican por curacazgo; sin imágenes ni estados de muerte (la unidad **se retira**).

## 2. Flujo de pantallas (`01` §18.2) — ✅ aprobado
```text
Menú principal ─► Nota de los autores ─► [Cinemática de prólogo 🟡] ─► Briefing (T0)
     │  ▲                                                                   │
     │  └───────────── Volver al menú ◄── Pausa (Esc) ◄─────────────────────┤
     ├─► Opciones                                                           ▼
     ├─► Créditos                                              PARTIDA (HUD, §3)
     └─► Salir                                  ├─ Ficha / Evento / Carta (modal, §9)
                                                ├─ Diario (P1)
                                                └─► Final (§9) ─► Cierre ─► Créditos
```
- **Briefing (T0)** ✅: no es la carga del mapa. Es la **pantalla narrativa inicial** del primer turno: Micaela y la retaguardia explican el contexto y los **objetivos de la fase 1** (`01` §18.2, `02` §283 y `04_Guion`). **El mapa se carga mientras se muestra** el briefing, y el botón `[ Comenzar ]` se habilita cuando termina de cargar.
- `Esc` en partida = **Pausa**, salvo que haya una orden en espera de objetivo (entonces cancela la orden, §6) o un modal abierto (entonces lo cierra).

## 3. A · HUD de partida (US-11)
```text
┌──────────────────────────────────────────────────────────────────────────────┐
│ Z1  ▮Com <n>  ▮Mad <n>  ▮Met <n>  ▮Pól <n>  ▮Tex <n>       Turno <n> / 60  [Menú] │
│ ┌──────────────┐                                                ┌──────────┐ │
│ │ Z2 ▼ OBJETIVOS│                                               │ Z5a  ▤  ◁│ │
│ │ ☐ <objetivo> │                                                │ mensajes │ │
│ │ ☐ <objetivo> │                     Z3                         │ avisos   │ │
│ │ ☐ <objetivo> │               MAPA 3D HEX                      │ rumores  │ │
│ └──────────────┘                                                └──────────┘ │
│                                                                              │
│                          Z4 · ESTADOS  ▢ ▢ ▢ ▢ ▢                              │
│                   ┌──────────────────────────────┐┌────────────────┐ ┌─────┐ │
│   (espacio libre) │ Z4  retrato · estadísticas   ││ Z4b ÓRDENES    │ │ Z5b │ │
│                   │     (unidad / edificio)      ││ (§6)           │ │Termi-│ │
│                   └──────────────────────────────┘└────────────────┘ │nar   │ │
│                                                                       │turno│ │
└───────────────────────────────────────────────────────────────────────┴─────┴─┘
```
| Zona | Contenido | Dato de origen | Lo actualiza |
|---|---|---|---|
| **Z1 · barra superior** ✅ | Los **5 recursos** con su icono (`ART-UI02`); **la cifra es la reserva general** (`03` §7.1: 1 ración = 1 Comida de la reserva) · **solo `Turno n/60`** (**[E] sin fase en la barra**). **Decisión 22-10:** la **fase aparece en el tooltip** al pasar el cursor por el turno **y** al pulsarlo (calendario, §7): es un dato educativo y no debe quedar escondido · botón `Menú` (= `Esc`) | `GameState` (reserva general y `Calendar`) | `TurnStarted`, `ResourcesChanged` [D] |
| **Z2 · objetivos** ✅ | Panel **desplegable** (▼/▸) a la izquierda con los objetivos de la fase y los secundarios, `☐/☑`, contador; se abre completo con `O` (`ART-UI03`) | Objetivos v2 (`01` §17, `DA-56` 🔶) | `ObjectiveProgressed` [D] |
| **Z3 · mapa** ✅ | La vista 3D: relieve, unidades, edificios, rejilla (tecla `G`), ruta previsualizada, anillo de selección y el **tooltip de casilla** (§5) | Presentación (Cámara RTS) | `TileChanged` y eventos de unidad |
| **Z4 · selección** | Abajo en el centro: **fila de estados** (hasta 5 iconos), retrato, nombre, estadísticas y ración de la **unidad o el edificio** seleccionado (§4) | `SelectionState` [D] | `SelectionChanged` [D] |
| **Z4b · órdenes** | A la derecha del panel de selección: la cuadrícula de **órdenes y acciones** (§6) | `GetAvailableActions(unit, state)` | `SelectionChanged`, `OrderCompleted` |
| **Z5a · mensajes** | **Icono de pergamino** (arriba a la derecha) que se **despliega** (◁) con los mensajes, avisos y rumores, del más reciente al más antiguo; un punto indica mensajes sin leer [D] | Eventos de turno y narrativa | `MilestoneFired`, `UnitRetired`, `NarrativeMessage` [D] |
| **Z5b · Terminar turno** | Botón abajo a la derecha (§7) | — | — |
| **Z6 · minimapa** | **No entra ahora (decisión 22-10).** P2 en el Sprint 5 solo si M4 (22 nov) llega a tiempo; si no, al backlog post-curso (`10` §11). Su espacio (abajo a la izquierda) queda libre o para los objetivos | — | — |

**Estados del HUD:**
- **Sin selección:** Z4 muestra un aviso breve («Selecciona una unidad») y Z4b queda vacío.
- **Orden en espera de objetivo** (§6): un mensaje junto al cursor dice «Elige el objetivo · Esc cancela» y el cursor cambia.
- **Turno del bando realista en curso:** los botones de orden y `Terminar turno` quedan deshabilitados con la razón «Turno del bando realista» [D]; Z3 muestra las animaciones según las opciones de velocidad (§9, L).
- **Modal abierto:** el HUD queda atenuado y sin entrada hasta cerrar el modal.

## 4. B · Panel de selección: unidad y edificio (US-11, US-22)
**Boceto del equipo (22-10), transcrito:** el panel se divide en **retrato** · **estadísticas** · **órdenes**, con una **fila de estados** arriba y una **caja de equipamiento** a la izquierda.
```text
        ESTADOS  ▢ ▢ ▢ ▢ ▢          ← iconos de estado de la unidad
┌────┐ ┌─────────────────┬────────────────────┬───────────────────────┐
│ ▢  │ │ <nombre>        │ <hp>/<hpMax>       │ ÓRDENES / ACCIONES    │
│ ▢  │ │ ┌─────────────┐ │ ███████░░░ (vida)  │ (§6)                  │
│ ▢  │ │ │   retrato   │ │ ▮Ataque   <n>      │                       │
└────┘ │ │             │ │ ▮Defensa  <n>      │                       │
 equi- │ └─────────────┘ │ ▮Mov (bota) <n>    │                       │
 pa-   │ <tipo> <bando>  │ Rango <n>          │                       │
 miento│                 │ Ración ▓▓▓▓░░ <n>/<n>│                       │
       └─────────────────┴────────────────────┴───────────────────────┘
```
- **Caja de equipamiento** (a la izquierda, fuera del panel): **equipamiento, montura y profesión**, cada uno con un **icono** (`ART-UI17`). Vacía = silueta apagada.
- **Estadísticas:** `hp`, `attack` (espada), `defense` (escudo), `movement` (**bota**), `range` y `vision` = base de `UnitDefinition` + equipo, montura y profesión (`03` §4). El tooltip enseña el desglose y la **visión** (el boceto no la dibuja, [D]). El movimiento se muestra restante/total del turno.
- **Barra de vida [E]:** una sola **barra verde sobre fondo negro** que se **vacía** al perder PV. Ese verde no se usa en ninguna otra barra, para no repetir el código de color.
- **Barra de ración [E] — decisión 22-10:** la barra mide la **carga** (`carga / rationCapacity`) y **su color dice cuánto margen queda**. **Turnos restantes = carga ÷ consumo actual** (1 por turno *Desplegado*, `deployedConsumption`, `03` §7.1), en los umbrales de la tabla:

| Turnos de víveres | Color [E] | Qué dice al jugador |
|---|---|---|
| **> 4** | **Amarillo** | Buen abastecimiento |
| **3 a 4** | **Naranja** | Conviene pensar en reabastecerse |
| **1 a 2** | **Rojo** | Faltan 1 o 2 turnos |
| **0** (*Sin víveres*) | Barra vacía, borde rojo | Sin víveres: movimiento 1 casilla/turno y el abandono sube |

  - **Los umbrales (> 4 / 3–4 / 1–2 turnos) son valores de presentación** en un **asset de UI** (`RationBarSettings` [D], como `FogVisualSettings`); **no van en `03_Balance`**; umbrales y colores de la barra en `RationBarSettings` (#30). Con `rationCapacity = 8`: amarillo 5–8, naranja 3–4, rojo 1–2.
  - **Colores [D]**, de la paleta de `07` §3 (se fijan en `ART-UI04`): amarillo = Ocre dorado, naranja = Ámbar, rojo = Carmín apagado.
  - **No solo color** (decisión 22-10, `01` §18.5): junto al color van el **número de turnos** (p. ej. «3 t») y un **icono**, además de las marcas en los umbrales y el texto del estado (**Abastecido**, **Desplegado**, **Sin víveres**).
  - **Abandono — decisión 22-10:** se dibuja como **marcas 0–4 PEGADAS a la barra, no dentro de ella**, porque son **dos magnitudes distintas** (`<n>` de `desertionLimit`, hoy 4, `03` §7.2). Aparecen cuando el abandono es mayor que 0, con `⚑` un turno antes del límite. Al llegar al límite la unidad **se retira a su pueblo** (`UnitRetired`, sin imagen de muerte). Se reinicia a 0 al recibir raciones del mando (incluida la acción *Abastecerse*, §6).
- **Fila de estados — decisión 22-10** (hasta 5 iconos, con su nombre al pasar el ratón). **Se adopta la fuente** (`09` ART-U10, `07` §6.3.6, `01` §8): **Ocupada**, **Forrajeando**, **Sin víveres**, **Recargando** (mosquete), **Fortificado**, **Oculto** (icono de ojo cerrado) y el **nivel de abandono**. Equivalencias del boceto: **«En guardia» = Fortificado**; **«Recolectando» = Ocupado** (trabajo, incluye frutales); **«Vigilando» no es un estado del jugador** (el vigía es realista). **No se añaden** *Patrullando* ni *Construyendo* (§6).
- **Variantes** [D]:
  - **Líder:** añade su **aura** (alcance 1–2 casillas, resaltado en el mapa) y la fila de habilidades de líder (§6).
  - **Micaela:** añade el **selector de modo** (§8, J).
  - **Arriero:** muestra la **carga transportada** y la orden *Repartir carga*.
  - **Explorador:** muestra el estado oculto/visible y su visión 5.
  - **Unidad enemiga visible ✅:** **solo estadísticas** (tipo, bando, PV, ataque, defensa, movimiento, rango); **sin ración, abandono ni estados internos**.
- **Edificio seleccionado [E]:** usa **el mismo panel**. En la zona de estadísticas muestra lo que corresponde a ese edificio: **alimento que queda**, **turnos que faltan** para que llegue el arriero, etc. Sus acciones aparecen en Z4b. **El Depósito** muestra además el **inventario de materiales** (el mismo componente que el submenú de Equipar, §6 y §8 G).
- **Unidad retirada u ocupada:** sus órdenes quedan deshabilitadas con razón (TC-CMD-02).
- **Se actualiza con:** `SelectionChanged`, `UnitStatsChanged` [D], `RationChanged` [D], `OrderCompleted`, `UnitRetired`.

## 5. C · Información de casilla (US-11, US-22)
**[E] Cambio respecto a `01` §18:** al estilo *Civilization*, **la casilla se consulta pasando el ratón**; no se «selecciona» cualquier casilla.

**Tooltip de casilla (hover)** — para casillas **exploradas o visibles**:
```text
        ┌──────────────────┐
        │ Coste de mov. <n>│
        │ <recurso> ▮      │    ← solo si hay recurso (p. ej. Ovejas)
        └──────────────────┘
```
- Muestra el **costo de movimiento** de la casilla (terreno + relieve + camino, `03`) y el **recurso** con su icono si lo hay.
- Una casilla **no explorada** ✅ muestra solo **«No explorado»**.
- Sobre una casilla de asentamiento ya vista, el tooltip muestra el nombre del pueblo (`place.<id>`). Decisión 01-11. Solo aparece en casillas que el jugador ha visto alguna vez, para no revelar dónde hay un pueblo bajo la niebla.

**Qué se puede seleccionar con clic izquierdo [E]:**
| Se selecciona | Se muestra |
|---|---|
| **Unidades** propias (y las enemigas visibles, solo estadísticas) | Panel de §4 |
| **Edificios** | Panel de §4 (estadísticas del edificio y sus acciones) |
| **Casillas exploradas con un recurso extraíble** (el **bosque cuenta**, por la madera; decisión 22-10) | **Detalle del recurso** (abajo) |
| Casillas no exploradas, o sin recurso extraíble | **No se seleccionan**; el hover sigue funcionando y el **clic derecho** sigue sirviendo como destino de una orden (§6) |

**Detalle del recurso** (al seleccionar una casilla con recurso extraíble):
```text
┌──────────────────────┐
│ <RECURSO>            │   p. ej. OVEJAS
│      ▮ (icono)       │
├──────────────────────┤
│ Restante      <n>    │
├──────────────────────┤
│ Turnos para sacar <n>│
├──────────────────────┤
│ Recurso por           │
│ extracción     <n>   │
└──────────────────────┘
```
- Los números son los reales de `03` (reservas, ciclos y rendimiento); aquí no se fijan.
- **Qué muestra según la niebla** (`07` §5.4 y TC-3D-11): en **explorado**, el **último estado conocido** (con la etiqueta «Visto en el turno <n>»); en **visible**, el actual.
- **Se actualiza con:** `SelectionChanged`, `TileChanged`, `FogChanged` [D].

## 6. D · Panel de órdenes (US-30, `ART-UI22`)
**Decisión 22-10: se acepta la distribución de 12 + 3 casillas fijas** (boceto del equipo y respuestas posteriores). Cada orden va **siempre en el mismo lugar**:
```text
┌─────┬─────┬─────┬─────┐
│  1  │  2  │  3  │  4  │   MOVIMIENTO Y ATAQUE
│Mover│Atac.│Fort.│ (·) │   1 Mover · 2 Atacar (icono: cuerpo a cuerpo / a distancia)
├─────┼─────┼─────┼─────┤   3 Fortificar · 4 Patrullar (RESERVADA, oculta)
│  5  │  6  │  7  │  8  │   ACCIONES DE TODA UNIDAD
│Forr.│Mont.│Equip│  –  │   5 Forrajear (⇄ Abastecerse) · 6 Montar/Desmontar
├─────┼─────┼─────┼─────┤   7 Equipar material (submenú) · 8 Marcha forzada
│  9  │ 10  │ 11  │ 12  │   ACCIONES CONDICIONADAS (según la unidad)
│Ocul.│Repa.│Trab.│ (·) │   9 Ocultarse · 10 Repartir carga · 11 Trabajar
├─────┴──┬──┴──┬──┴─────┤   12 Construir (RESERVADA, oculta)
│   L1   │  L2 │   L3   │   HABILIDADES DE LÍDER (solo la tienen los líderes)
└────────┴─────┴────────┘
```
- **Fila 1 · movimiento y ataque:** Mover, Atacar, Fortificar y, **reservada**, Patrullar. **Atacar** cambia de **icono** si la unidad es a distancia o cuerpo a cuerpo.
- **Casillas reservadas y ocultas (decisión 22-10):** **Patrullar** (4) y **Construir** (12) **no se dibujan mientras no existan** (el diagrama las marca con `(·)`). *Patrullar* del jugador **no entra en el MVP**: 🟡 Extensión, backlog post-curso (`10` §11), porque traería reglas nuevas de ración, abandono e interrupción. *Construir* sigue siendo 🟡 (Constructor, `01` §10).
- **Fila 2 · acciones que cualquier unidad podría hacer:**
  - **Forrajear** se **deshabilita con la razón «En la ciudad se come de la reserva»** en terreno Ciudad/pueblo y en zona de ciudad (Tinta, Cusco; regla en `03` §7.3, decisión 22-10), y con su razón si no se puede por otro motivo. Cuando la unidad está **a ≤ 1 casilla de un Depósito propio** (`resupplyRange`, `03` §7.1), el slot **cambia de icono a «Abastecerse»** (`UnitActionId.Resupply`, `11` §6.22): llena la carga hasta 8 **desde la reserva general** (Z1) y **reinicia el abandono a 0**; **sin costo de movimiento, 1 vez por turno y no termina el turno de la unidad**.
  - **Montar/Desmontar** cambia según la unidad esté a pie o montada.
  - **Equipar material** abre el **submenú de Equipar** (abajo) y **solo** está disponible si la unidad está **en rango del Depósito**.
  - El slot **8** queda **libre** [D], reservado para una acción común futura; se muestra vacío.
- **Fila 3 · acciones condicionadas:** **Ocultarse** (explorador), **Repartir carga** (arriero) y **Trabajar**; **Construir** (Constructor 🟡) está reservada. **[E] *Trabajar* cambia de icono según el trabajo** (p. ej. labrar, pastorear, talar, fabricar), solo para dar **variedad visual**: la regla es la misma (una orden de trabajo, `03` §4.2 y §7.5) y el tooltip nombra el trabajo concreto. **[D]** El icono sale del `workType` del equipamiento de la unidad (`EquipmentDefinition.workType`). **Cada una solo funciona si la unidad cumple su condición**; si no, el botón aparece **deshabilitado con la razón** (p. ej. «Necesita equipo de explorador»), como pide TC-CMD-01.
- **Fila de líder (L1–L3)** ✅: **solo existe para los líderes**; **no se dibuja** para unidades comunes. Si la habilidad se **activa**, el slot la ejecuta; si **no se activa** (efecto pasivo o ya en curso), el slot **cambia de icono** según su estado y sus efectos.
- **Atajos — decisión 22-10:** el panel **lee `InputAction`s, nunca `KeyCode`**, así no queda deuda técnica. **Por defecto** (teclas físicas): las 12 casillas con **`1 2 3 4 5 6 7 8 9 0 - =`** (en orden de fila) y los líderes con **`F1 F2 F3`**. **No hay pantalla de reasignación en el MVP** (backlog post-curso, `10` §11). **Sin conflicto** con `WASD`, `Q`/`E`, `G`, `O`, `C`, `Tab`, `Espacio` ni `Esc`; se comprueba en TC-CMD-03 (`12`). Las casillas reservadas no responden a su atajo.

**Estados de un botón:**
| Estado | Cómo se ve | Al pulsarlo (o su atajo) |
|---|---|---|
| **Disponible** | Icono y atajo a color pleno | Entra en la orden |
| **Deshabilitado** | Icono apagado `░`; **tooltip con la razón** | No hace nada y **muestra la razón** (TC-CMD-03) |
| **Activo** (esperando objetivo) | Borde resaltado y forma distinta (no solo color) | Un segundo clic, o `Esc`, lo cancela |

- **Tooltip** [D]: nombre de la orden · atajo · razón de la deshabilitación (clave del `ValidationResult`).
  Claves `ui.action.tooltip` y `ui.action.tooltipEnabled` (`04` §12).
- **Flujo de una orden explícita** (`01` §18.1): botón → mensaje «Elige el objetivo · Esc cancela» → clic izquierdo en la casilla → la ruta, el costo o el combate se **previsualizan** y se confirman con un segundo clic → se ejecuta. `Esc` cancela sin cambiar el estado (TC-CMD-08).
- **Clic derecho = acción por defecto** (`01` §18.7): casilla libre → mover; enemigo visible → atacar; edificio propio → su habilidad; caballo suelto ensillado → montar. **Clic derecho:** la primera vez previsualiza (ruta, costo o combate) y un segundo clic derecho sobre la misma casilla la ejecuta. Un clic derecho en otra casilla cambia el objetivo; `Esc` o un clic izquierdo lo cancelan. Misma validación que el panel (TC-CMD-04 a 07 y 09).
- **Previsualización de movimiento:** chip junto al cursor con `Costo <n> / Mov <n>`; la rejilla aparece sola (`G` la fuerza).
- **Se construye desde** `ActionCatalog.GetAvailableActions(unit, state)` en el orden fijo del catálogo; **no** contiene reglas (`11` §6.22).

**Submenú de Equipar material (slot 7)** ✅ aprobado — distribución por uso (`03` §4.2):
```text
┌──────── EQUIPAR (Depósito a 1 casilla) ────────┐
│ ARMAS       [ Lanza ]  [ Huaraca ]  [ Mosquete ]                    │
│ TRABAJO     [ Taclla ] [ Lazo ] [ Hacha ] [ Martillo ] [ Pico ]      │
│ FORMAS      [ Alforjas ]  [ Equipo de explorador ]                  │
│ [ Quitar equipamiento ]                                             │
└─────────────────────────────────────────────────────────────────────┘
```
- Cada ítem se dibuja **solo con su icono** y con el indicador de existencias de §8 (G).
- **Alforjas** y **equipo de explorador** convierten la unidad en **Arriero** o **Explorador** (`03` §4.2): un tooltip lo indica. La **montura** no está aquí: se monta con el slot 6.
- **Este mismo componente es el panel de detalle del edificio Depósito** ✅ (§4): al seleccionar el Depósito se ve el inventario completo, solo lectura salvo que haya una unidad propia en rango (entonces equipa).

## 7. E · Calendario y F · Terminar turno (US-11) — ✅ aprobado
**E · Calendario de fase y turno** (`ART-UI20`):
```text
 Fase <f> · T <n>/60        Próximo hito: T20 (faltan <n>)
 ├────────────┼────────────┼──┼────┤        hitos: T20 · T40 · T50 · T60
 T0          T20          T40 T50 T60
 ⚑ <aviso de Micaela, T16 y T18>
```
- **Contenido:** fase actual, turno `n/60`, próximo hito y los **avisos previos** (cartas de Micaela en **T16 y T18**, antes del hito T20). Un hito se escribe con **qué condición no se cumplió** si falló (`01` §18.5).
- **Dónde [E]:** en Z1 solo se ve `Turno n/60`; **al pasar el cursor por el turno** aparece un tooltip con la **fase** (decisión 22-10: es un dato educativo y no debe quedar escondido) y **al pulsarlo** se abre este detalle con la fase y el **próximo hito**. Los avisos de hito también llegan a Z5a.
- **Se actualiza con:** `TurnStarted`, `MilestoneFired`.

**F · Terminar turno** (`ART-UI08`, `Espacio`, Z5b):
```text
 [ Terminar turno ]      →  si hay unidades sin orden:
┌──────────────────────────────────────────┐
│ ⚑ Hay <n> unidades sin órdenes.          │
│ [ Revisar (Tab) ]     [ Terminar turno ] │
└──────────────────────────────────────────┘
```
- **Avisa** si quedan unidades sin órdenes (`11` §6.1, TC-TURN-03: aviso, y se puede confirmar igual). `Tab` salta a la siguiente unidad sin orden. Si el jugador confirma, el turno corre sus pasos en orden fijo (TC-TURN-02).
- **Estados:** deshabilitado durante el turno del bando realista.

## 8. Esbozos del Sprint 3 (US-22, #33)
**G · Inventario del Depósito y equipamiento** (`ART-UI18`) **[E]:** el inventario son **solo iconos**; el **estado de existencias** se dice con el color y un indicador:
```text
 ┌──────┐   ┌──────┐   ┌───────┐
 │ ▮    │   │ ▮    │   │ ▮     │
 │ ROJO │   │  <n> │   │BLANCO │
 │OSCURO│   │en uso│   │<d>/<t>│
 └──────┘   └──────┘   └───────┘
 no hay     hay, pero    disponible:
 ninguno    todos en uso <disponibles>/<totales>
```
| Estado del objeto | Cómo se ve |
|---|---|
| **No hay ninguno** | Icono en **rojo oscuro** |
| **Hay, pero están todos en uso** | Icono con un **número debajo**: cuántos hay en uso |
| **Disponible** | Icono **blanco** con `<disponibles>/<totales>` debajo |
- **[D]** Para no depender solo del color (`07` §9), el «no hay ninguno» lleva además una **marca** (p. ej. una tacha) y el «en uso» una **forma** distinta en el borde.
- **Equipar** funciona en el Depósito o **a 1 casilla**; fuera de eso el slot 7 queda deshabilitado con la razón. «En uso» = el objeto está equipado por alguna unidad.
- Se usa en el **submenú de Equipar** (§6) y en el **panel del edificio Depósito** (§4).

**H · Producción y encargos del Tambo** (`ART-UI19`) **[E]:** **se muestra en el panel de §4** cuando se selecciona el edificio, con el mismo formato: en la zona de estadísticas, **una línea por ranura** con el icono del producto y **«Listo en <n> turnos»** (o el ciclo del trabajo en bucle, `Ciclo <k>/<n>`); el **encargo del Tambo** muestra los turnos restantes y `⚑` si se retrasa por una alerta. Nueva orden y cancelar son **acciones del panel de órdenes** (§6). Siempre se **previsualizan duración y costo** antes de confirmar (`01` §18.5).

**I · Ración y abandono:** son la **barra única** de §4 (con sus umbrales y las marcas de abandono). Un panel ampliable (al pulsarla) detalla dónde recargar (**Depósito** a 1 casilla con *Abastecerse*, **Arriero** con *Repartir carga*, **Micaela**) y la regla del reinicio del abandono (solo con raciones **del mando**).

**J · Modos de Micaela y caballos sueltos:**
- **Modos de Micaela** (`ART-UI21`): 3 modos con icono (**logística**, **recolección**, **suministros**) [D, `01` §18.4]; el modo activo resaltado y su **alcance** pintado en el mapa; se cambia aquí o con un slot de líder.
- **Caballos sueltos:** **indicador en el mapa** (herradura del color del dueño, **ámbar** si hay riesgo de captura, `ART-U14`) y una **lista** (ubicación, riesgo) desplegable [D]. Para ensillar, clic derecho (*Montar*).

## 9. Esbozos del Sprint 5 — ✅ aprobado
**K · Modales** (`ART-UI06`, `ART-UI07`):
```text
┌───────────────────────────────────────────┐
│  <título de la ficha>                     │   FICHA HISTÓRICA: serif, < 80 palabras
│  <texto, < 80 palabras>                   │   CARTA: estilo documento, <remitente>
│                                  [Cerrar] │   EVENTO: título + efectos explicados
└───────────────────────────────────────────┘
```
- Se pueden **cerrar** y quedan **archivadas** en el **Diario** (`ART-UI13`, P1). Cada una cita su fuente. Un evento explica sus **consecuencias** antes y después.

**L · Menú principal, Pausa, Opciones, Créditos, Nota de los autores** (`ART-UI09`, `ART-UI11`):
```text
 MENÚ PRINCIPAL        PAUSA (Esc)         OPCIONES
 [ Nueva partida ]     [ Continuar ]       Volumen   ──●────
 [ Opciones ]          [ Opciones ]        Velocidad del turno realista
 [ Créditos ]          [ Volver al menú ]  ( ) normal  ( ) rápida  ( ) saltar
 [ Salir ]                                 [x] Mostrar ayudas
                                           [ Volver a mostrar ayudas ]
                                           [ Volver ]
```
- **Opciones — decisión 22-10:** **una sola opción** de velocidad del turno realista (`normal / rápida / saltar`). Las velocidades **separadas** de movimiento y de combate **no entran** (backlog post-curso, `10` §11). **Las animaciones de unidades que el jugador no ve no se dibujan** (TC-3D-04: no se renderizan) y además **no consumen tiempo de espera**; es una regla dentro de US-20. La pantalla de **reasignación de atajos** tampoco entra en el MVP (§6).
- Decisión 31-10: ayudas desactivables y reiniciables (`04` §6).
- **Créditos:** equipo, curso, fuentes históricas y recursos de terceros (`09`), con **Mixamo (Adobe)** (`07` §10).
- **Nota de los autores:** pantalla de texto antes del briefing; la redacta el equipo.

**M · Pantalla de final** (`ART-UI10`):
```text
┌───────────────────────────────────────────────────────────┐
│ FINAL HISTÓRICO  /  FINAL ALTERNATIVO (contrafactual)     │
│ ┌──────────────────────────┐  ┌──────────────────────┐    │
│ │      ILUSTRACIÓN         │  │ Qué pasó en el juego │    │
│ │      (o cinemática)      │  │ Qué pasó en la       │    │
│ └──────────────────────────┘  │ historia             │    │
│                                └──────────────────────┘    │
│ [ Continuar ]  (Esc salta la cinemática)                  │
└───────────────────────────────────────────────────────────┘
```
- Rótulo siempre visible: **«Final histórico»** o **«Final alternativo (contrafactual)»**. Sin violencia explícita ni fuego en iglesias. Dos columnas: lo que ocurrió en la partida y lo que ocurrió en la historia.

## 10. Trazabilidad
| Panel | Issue | `ART-UI` | Casos de prueba |
|---|---|---|---|
| A · HUD | US-11 (#11) | UI01, UI02, UI03, UI20 | TC-HUD-01 … TC-HUD-05 |
| B · Unidad y edificio | #11, #33 | UI04, UI17 | TC-UNIT-01 |
| C · Casilla (hover y recurso) | #11, #33 | UI05 | TC-3D-11 (niebla) |
| D · Órdenes | US-30 (#28) | UI22 | TC-CMD-01 a 11 (TC-CMD-03 actualizado; TC-CMD-10 *Abastecerse*; TC-CMD-11 *Forrajear* en la ciudad) |
| E · Calendario | #11 | UI20 | — |
| F · Terminar turno | #11 | UI08 | TC-TURN-02, TC-TURN-03 |
| G · Inventario y equipar | #33 | UI18, UI17 | — |
| H · Producción y encargos | #33 | UI19 | — |
| I · Ración y abandono | #11, #33 | UI04 | — |
| J · Micaela y caballos | #33 y siguientes | UI21 | — |
| K · Modales y Diario | S5 | UI06, UI07, UI13 | — |
| L · Menús, opciones, créditos | US-32 (#92) | UI09, UI11 | — |
| M · Final | S5 | UI10 | TC-3D-07 |
| Z6 · Minimapa | **No entra ahora** (decisión 22-10): P2 en S5 solo si M4 llega a tiempo; si no, backlog post-curso | — | — |

## 11. Decisiones del Planificador (22-10)
El Planificador revisó los wireframes el 22-10. Estas decisiones **ya están transcritas** en `01` §18, `03` §7, `11` §6.22 y §5, `12` §4.26, `00` y `10` §11, cada una marcada «decisión 22-10».

| # | Tema | Decisión |
|---|---|---|
| 1 | HUD | Aceptado tal cual. **La fase también aparece en el tooltip** al pasar el cursor por el turno, además de al pulsarlo (dato educativo) |
| 2 | Selección | Aceptada: unidades, edificios y casillas exploradas con recurso extraíble (**el bosque cuenta por la madera**). Lo demás, por hover. El picking de T-01 no cambia: `HexClicked` solo deja de seleccionar casillas sin nada seleccionable |
| 3 | Enemigo y casilla no explorada | Enemigo visible: solo estadísticas. «No explorado» en el tooltip |
| 4 | Barra de ración | Aceptada. Umbrales **> 4 / 3–4 / 1–2** turnos en un asset de UI, no en `03`. Turnos restantes = carga ÷ consumo actual. Junto al color, el **número** («3 t») y un **icono**. **Abandono**: marcas 0–4 **pegadas** a la barra, no dentro |
| 5 | Reserva | La Comida de Z1 es la **reserva general**; la recarga sale de la reserva |
| 6 | Panel de órdenes | 12 + 3 casillas fijas, aceptadas. *Patrullar* y *Construir* quedan **reservadas y ocultas** mientras no existan |
| 7 | Mecánicas nuevas | **Patrullar** (jugador): **fuera del MVP**, backlog post-curso. **Construir**: sigue 🟡. **Abastecerse**: **sí**, como `UnitActionId.Resupply` (≤ 1 casilla de un Depósito propio; llena hasta 8 desde la reserva; reinicia el abandono; sin costo de movimiento; 1 vez por turno; no termina el turno). **Forrajear en la ciudad**: deshabilitado con «En la ciudad se come de la reserva» (`03` §7.3) |
| 8 | Atajos | Opción B **sin** pantalla de reasignación en el MVP: el panel lee `InputAction`s (nunca `KeyCode`); `1`–`9`, `0`, `-`, `=` y `F1`–`F3`; sin conflictos (TC-CMD-03). La reasignación pasa al backlog |
| 9 | Estados | Se adopta la fuente: «En guardia» = Fortificado; «Recolectando» = Ocupado; «Vigilando» no es estado del jugador; no se añaden Patrullando ni Construyendo |
| 10 | Minimapa | **No entra ahora**: P2 en S5 solo si M4 (22 nov) llega a tiempo; si no, backlog. El espacio queda libre o para los objetivos |
| 11 | Turno realista | **No dibujar** animaciones de unidades que el jugador no ve: **sí** (TC-3D-04, regla en US-20). Velocidades separadas de movimiento y combate: **no** (una sola opción), al backlog |
| 12 | UI | **uGUI + TextMeshPro** confirmado; **DA-17 cerrada** |
| 13 | Textos | Fuente: tabla «clave `ui.*` → texto» en una sección nueva de `04_Guion` (§12 *Textos de interfaz*), que redacta el equipo (vocabulario de `05` §9) y revisa el Planificador. Formato en ejecución: `TextCatalog` (SO), fijado el 31-10. Generarlo automáticamente desde `04_Guion` queda para después del curso. **El agente de código nunca redacta textos** |

**Backlog post-curso** (`10` §11): *Patrullar* del jugador · pantalla de reasignación de atajos · minimapa (si no entra en S5) · velocidades separadas de movimiento y de combate.

**Pendiente:** la sección `04_Guion` §12 *Textos de interfaz* **aún no existe**; la crea quien redacte los textos.

---
**Changelog:** v0.1 (borrador, Issue #16): estructura, HUD, paneles, esbozos. v0.2 (22-10): aprobados §2, §7 y §9; HUD con panel abajo, pergamino y sin fase en Z1; panel de unidad y edificio transcrito del boceto; casilla por hover; panel de órdenes de 13 slots; inventario con 3 estados; producción en el panel de §4. v0.3 (22-10): aprobado el *Briefing* y el submenú de Equipar (que es también el detalle del Depósito); barra de vida verde sobre negro; barra única de ración con umbrales; estados corregidos según la documentación; panel de órdenes reorganizado por tipo con *Forrajear ⇄ Abastecerse*; enemigo visible solo con estadísticas. **v0.4 (22-10):** incorpora las **decisiones del Planificador**: fase en el tooltip del turno; el bosque como casilla seleccionable; abandono pegado a la barra y número e icono junto al color; *Patrullar* y *Construir* reservadas y ocultas; *Abastecerse* y *Forrajear* en la ciudad; atajos por `InputAction` sin reasignación en el MVP; estados según la fuente; **sin minimapa** (P2 en S5 o backlog); una sola opción de velocidad; DA-17 cerrada; textos en `04` §12. §11 pasa a ser el registro de decisiones.
