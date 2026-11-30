# PLANIFICADOR_ESTADO.md — Estado vivo del Planificador

> Lo mantiene el Planificador (`PLANIFICADOR.md`). Se actualiza **al final de cada sesión**: decisiones del día y pendientes. Es memoria de trabajo, no fuente de verdad: si algo de aquí contradice a `docs/diseno/`, gana la documentación y se corrige este archivo.
> Backlog post-curso: `docs/sprints/backlog-post-curso.md` (no `10` §11). Orden de trabajo: `docs/sprints/sprint-03.md`.

**Última actualización:** 26-11-2026 (traspaso del rol desde Cowork al repositorio).

---

## 1. Calendario

- **Entrega: lunes 30-11.** El docente acepta el avance hasta donde se llegue y valora sobre todo el proceso.
- **Arte congelado desde el 22-11.**
- Sprint 3 en curso desde el 5-11 (arrastre), en el orden de la tabla «Orden de trabajo» de `sprint-03.md`.

## 2. Issues en curso

### #154 — Capa de recursos (Design Master)
- Registrado: Corral de Tinta como **variante de datos**; Ciudad/pueblo **sin recursos**; **40 cultivos** con solo **9 chacras construidas** (los 31 restantes, decorativos hasta E2).
- **85 bosques, todos «Bosque»** (ocultan, +1 de movimiento, stock 30), por decisión del humano (26-11, `02` §4). Es el **primer punto del playtest**. La propuesta de Bosque/Arboleda del Planificador no se adoptó.
- **Regla (humano, 26-11): lo pintado en `Mapa_Cerco_Cusco.asset` manda.** Si un documento no coincide con el mapa, se corrige el documento.
- TC-MAP-14 (a): **8 turnos** ✅.
- **Falta TC-3D-05 antes del PR.**

### «Ciudad sin recursos» en código (decisión 26-11, la registra el agente de código)
- `TerrainDefinition.rejectsResource`.
- Clave `layer.noResource`.
- Pintar Ciudad sobre un recurso → error del validador.
- TC-MAP-24 nuevo y TC-MAP-08 actualizado.
- El rendimiento del corral va en **#9**.

### #31 — Edificios con lista de habilidades (agente de código; decisiones del humano, 26-11)
- **P1:** solo los parámetros de 11 §6.8. Herrería `Fabrication(slots 1, turnPenalty 0)`; Obraje `Fabrication(slots 1)`; Casa del corregidor `Extraction(maxLots 6)`. El rendimiento y el ciclo de Production van en #9; la cría y el encargo, en #34 y #35.
- **P2:** «propio» = el bando que controla el pueblo de la casilla (`Settlement.Control`). Fuera de una zona, el edificio no tiene dueño.
- **P3:** ids `deposito`, `herreria`, `establo`, `obraje`, `casa_corregidor`, `iglesia`, `base_mando` (lista vacía), junto a `chacra`, `corral`, `corral_tinta` y `tambo`. El Pueblo es un `Settlement`, no un edificio.
- **P4:** `equipRange = 1` (03 §4) y `resupplyRange = 1` (03 §7.1) en `GameBalanceConfig`. TC-BLD-01 nuevo para #31; TC-UNIT-03 pasa a #32.
- **P5:** habilidad `PackAnimals` solo en `corral_tinta`, sin lógica en #31. El stock inicial de 2 animales va en los datos de partida y #35 implementa tomarlos.
- Lo registra el agente de código en `feat/31-edificios`: 12 (TC-BLD-01), sprint-03 (filas US-14 y US-15), 11 §6.8 y 03 §7.6/§7.7.

### #32 — Equipar y fabricar objetos (agente de código; decisiones del humano, 26-11)
- **P1:** `ProductionOrder` y TC-PROD-01…05, 07, 08 pasan de #9 a #32 (#32 sube a L); #9 se queda con `TileWork`.
- **P2:** se crea la base `ItemDefinition`; `montura` es `ItemDefinition` sin ranura (cumple F2 del backlog).
- **P3:** `producedAt` apunta a un `BuildingDefinition` con la habilidad `Fabrication`.
- **P4:** #32 hace el Dominio y la casilla 7 con su razón; la lista de objetos va en #33.
- **P5 (regla nueva):** equipar no gasta movimiento ni termina el turno; **1 cambio por unidad y por turno** (`equipChangesPerTurn = 1`); una unidad *Ocupada* no equipa. TC-UNIT-05 nuevo.
- **P6:** claves `item.<id>` y `profession.<id>` nuevas en 04 §12 y `TextCatalog`; retrato = icono del tipo de unidad o vacío.
- **P7:** `grantsWork` y «desmantelar» van en #9.
- Lo registra el agente de código en `feat/32-equipar-fabricar`: sprint-03, 03 §4, 11 §4, 12 y 04 §12.
- **ProductionOrder (26-11):** Q2 `logisticsCraftTurnReduction = 1` (sin id de líder en el código), aura simulada por booleano. Q3 se fabrica solo en un edificio propio (rebelde); otros obrajes → backlog E8. Q4 textos de `equip.*`, `craft.*`, `building.*` aprobados. **Q1 (B):** toda orden necesita un trabajador **en la casilla** del edificio: cualquier comunero rebelde (no líderes); Artesano con martillo −1 turno; queda *Ocupado* hasta la entrega y solo se libera cancelando (sin reembolso); en el Obraje, un trabajador por casilla: trabajo en bucle **o** fabricar. TC-PROD-09 nuevo.
- **Notas del agente (26-11):** hasta S4 vale cualquier unidad rebelde como trabajador (la exclusión de líderes entra con #62); el bloqueo de órdenes de una unidad *Ocupada* (parte «Ocupada» de TC-CMD-02, razón `unit.busy`) pasa de #9 a #32; `ProfessionDefinition` gana `associatedTool` y `craftTurnReduction`.

### #49 — Chacra y props de cultivo (Design Master + agente de código; decisión del humano, 26-11)
- Plantas de cultivo = **prop del recurso** (maíz, papa, quinua, trigo) en `anchor_decor` vía `ResourceNodeDefinition`, como los frutales; se ven con o sin chacra. La chacra: surcos, cerca, costales (ranura 1), choza [D].
- ART-T23 sube de P2 a P0 (excepción al congelamiento de arte del 22-11). Backlog G1 retirado.
- El código va **dentro de #49** (misma rama): lo hace el agente de código; el Design Master no escribe C#.
- Reglas de comunicación dadas al Design Master: coordinación técnica directa con el agente de código; reglas, números, alcance y documentos de diseño pasan por el Planificador; cada rol registra en su zona con bloques REGISTRA.
- Aviso y REGISTRA de 11 (`ResourceNodeDefinition` con prefabs visuales, fila `TileView`) enviados al agente de código el 26-11; el contrato técnico se lo pasó el Design Master. Orden de commits en `art/49-chacra`: Planificador → Design Master → agente de código.
- Frutales fuera de #49: sus props (ART-T18/T19) no existen; cuando lleguen, el mecanismo necesita conteo por especie (07 §6.1.3). Choque de anclajes: los 5 `anchor_decor` de `rel_plano_01` caen bajo la chacra; lo resuelve el Design Master (plantas en la chacra o `anchor_crop`) y vuelve al Planificador si cambia el contrato de relieve.
- **Vista de edificios en el mapa dentro de #49 (decisión del humano, 26-11, opción A):** `BuildingDefinition.visualPrefab`; `TileView` instancia el edificio en `anchor_center` mirando a +Z, con componente `BuildingView` mínimo; plantas en `anchor_crop_NN` de la chacra; casilla con edificio sin props en `anchor_decor`. TC-3D-18 nuevo. Hasta ahora ningún Issue dibujaba edificios. Niebla: en «no explorado» se ocultan los edificios fuera de zona de asentamiento (07 §5.4), también en #49.
- #32: las 38 claves del `TextCatalog` ya están cargadas (05f00c5, en develop con #167); el humano quitó el deny de `.asset` (f3e5830).

### #9 — Producción y trabajo en bucle (agente de código; decisiones del humano, 26-11)
- Carga de la unidad (tope 8) entra en #9; consumo y abandono en #30 (TC-WORK-14 y TC-ACT-07 pasan a #30).
- Ciclos y rendimientos junto a su fuente (edificio, recurso, cobertura; manda el edificio). La cosecha solo en Chacra (02 §4.1).
- Bonos: profesión ×1,5 (redondeo hacia abajo) y después Micaela +1 **solo Comida** (Agricultor 13; Pastor en Corral de Tinta 7 Comida + 3 Textil). Micaela logística −1 turno en Obraje y Casa del corregidor.
- Casilla 11: Trabajar ⇄ Dejar el trabajo. Claves `action.work`, `action.stopWork` (convención `action.<id>`) y razones `work.*`.
- Edificio con dueño: solo su bando; sin dueño (chacras, Corral de Tinta): cualquiera. Contador de lotes `maxLots`.

### #37 — Armas en la mano y escala visual (Design Master + agente de código; decisiones del humano, 28-11)
- El arma equipada se ve en la mano dentro de #37 (`_handProp`, hueso de la mano, `UnitView.SetHandProp`); TC-3D-19.
- Escala visual en un solo dato: `unitVisualScale` (UnitVisualSettings) y `buildingVisualScale` (GridVisualSettings); la vista la aplica al Visual y los prefabs van a 1; las armas heredan la escala de la unidad. `faunaVisualScale` entra con G10.

### Arte y backlog (26–28-11)
- Celda de paleta **Flor de papa `#660BF0`** (decisión del humano, 07 §3.3): se parece al índigo realista; solo en superficies pequeñas (flores), revisar en escala de grises y daltonismo.
- Edificios sin girar (todos a +Z, decisión del humano); el giro al azar va al backlog (G11).
- **Flocking al final del Sprint 3** (decisión del humano, 28-11, a pedido del profesor): primero G10 (fauna), después G9 (unidades en grupo) si queda tiempo. Falta el Issue (lo crea el humano), su alcance y su fila en `sprint-03`.

### #54 — Corral (Design Master; decisión del humano, 28-11)
- Variante visual del **Corral de Tinta** (`PF_Bld_CorralTinta_01`, ART-B13b, ~1 h): vellones y tendal o telar (textil) y estaca con alforjas (salida del arriero); ≤ 6,5 m, ≤ ~1 k tris. Sin burro hasta G10. El corral está en **(31,21)**, no en (31,22).

### #30 — Raciones y abandono (agente de código)
- **Quién come (decisión del humano, 28-11):** solo los comuneros rebeldes consumen y acumulan abandono; líderes y realistas no. Se implementa como dato `UnitDefinition.consumesRations` (true solo en el comunero), sin `if` por bando; A8 solo cambia las definiciones realistas.
- Resueltas por documentos: Q2 origen opcional + `QuotaLedger`; Q4 `forageWorker` en `BuildingDefinition` y armado = ×`armedForageFactor`; Q5 sin arma = trabajador; Q6 come lo que hay; Q7a +50 % redondeo abajo a la unidad, casilla 8; Q8 una vecina y gasta todo; Q9 Micaela reinicia (03 §7.2); Q10 `ResupplyFromCommand`; Q12 HUD Z4 en #30.
- **Decididas por el humano (28-11):** Q3 Pastor forrajea **4,5** en el corral (corrige el +4 de 03 §7.3); Q7b marcha forzada **1 vez por turno y con carga ≥ 2, también después de moverse**: el +50 % se suma a lo que le queda (cambio del humano al probar en Unity, 28-11, 49461bf; sustituye «solo antes de moverse»; `march.alreadyMoved` retirada); Q11 textos aprobados (04 §12.20); Q13 el límite de 1 casilla de *Sin víveres* se aplica solo si la unidad ya lo estaba al empezar el turno (no se recalcula salvo al abastecerse); el abandono sube igual.

### #38 — Herramientas (Design Master; decisión del humano, 28-11)
- Hueso por equipamiento (dato opcional; vacío = la mano). El lazo va al hombro (`mixamorig:LeftShoulder`); las alforjas, en la mano porque se leen mejor (probado en Unity).
- **Para ART-U12/U14/U16 (caballo, S4):** el humano modeló un caballo con montura y alforjas llenas o vacías (`unit_caballo.blend`). Antes de integrarlo, decidir: (1) las alforjas «llenas» rojizas se parecen a la terracota rebelde (07 §2); (2) que el color diga «llena o vacía» es un estado que no está en 07 ni en 03.

### #39 — Distintivos de profesión (Design Master + agente de código, 28-11)
- Aplicación de 07 §6.3 con el criterio de #37 y #49: el código entra en #39 (`ProfessionDefinition` con color de prenda e icono; `UnitView` pinta la ranura 2, adobe sin profesión, con un solo escritor de MaterialPropertyBlock junto al tinte de bando). Icono solo en Z4; sobre la unidad, con #41. Formato de iconos [D]: PNG 128×128 en `Art/UI/Icons/icon_prof_<id>.png`. TC-3D-20.

### #34 — Caballos como entidad (agente de código; decisiones del humano, 29-11)
- **Captura:** en el MVP el caballo sale del mapa (03 §7.6); se corrige 11 §6.9. Llevárselo a un Establo realista pasa al backlog (A9, propuesta abierta).
- **Desmontar:** gratis. Dentro de la zona de un pueblo con Establo propio, el caballo se guarda solo; en cualquier otra casilla queda suelto. **Un ataque por unidad y turno:** montar o desmontar no lo reinicia, así que no se puede atacar a caballo, bajarse y atacar otra vez.
- **Tope de cría:** son los caballos guardados en ese Establo, que pueden ser hasta 6. Los que están fuera no cuentan, así que más avanzada la partida se pueden tener más de 6. El crecimiento lo frena el ritmo: 1 caballo cada 4 turnos por 3 de Comida. El caballo nuevo nace sin ensillar.
- **Reata:** pasa a #35, con el arriero. Hacerla en #34 obligaba a un arriero provisional. #34 deja preparado el estado `Led`. Es un cambio de Issue dentro del S3, no un recorte.
- **Aplicadas por documentos:**
  - Q2: `initialStableHorses = 2` e `initialSaddledHorses = 1`, como `initialPackAnimals`.
  - Q3: el alcance es `equipRange`.
  - Q4: `caballo_ensillado` sale del Depósito (I17).
  - Q8: la captura se comprueba cada vez que una unidad realista termina de moverse.
  - Q9: Presentación A.
  - Q10: claves y textos.
- **Retomado el 29-11 (después de #65):**
  - Al desmontar, el movimiento que queda se limita al de a pie con min(restante, a pie) (decisión del humano, 29-11).
  - `equip.useStable`: «Los caballos se montan, no se equipan» (humano).
  - `horse.notMounted`: «No va montada».
  - `horse.allSaddled`: «Todos los caballos del Establo ya están ensillados».
  - `horse.stableFull` avisa una vez si la cría no puede empezar [D].
  - Para cambiar la cápsula por `PF_Unit_Caballo_Ensillado_01`, hay que traer develop (PR 176/177): lo decide el humano.

### #65/#66 — Caballo, rig y montura (Design Master; decisiones del humano, 29-11)
- **Rig de afk.ai:** se acepta como excepción, con 37 huesos.
- **Triángulos:** caballo ensillado ≤ 1 250 y jinete ≤ 3 500, sujetos a TC-3D-05. La cabezada se aligera solo si bajan los FPS.
- **Pelajes:** tres prefabs, solo cosméticos, elegidos por `HorseId` (el código va en #34). Con un shader va al backlog (G12).
- **Alforjas:**
  - Son una pieza aparte, con versión llena (amarilla, nunca Ámbar) y vacía (gris), las dos apagadas.
  - El caballo ensillado normal no las lleva.
  - Visión del humano: el comunero le pasa sus alforjas al caballo, que hace así de arriero a caballo. La regla es de #35.
- **Clips:**
  - run sirve para moverse entre casillas e idle es el de defecto;
  - walk se reserva para G10 (flocking visual, todavía sin Issue);
  - la retirada (#80) es un giro con fundido;
  - el golpe (#86), un destello Carmín apagado de 2 × 0,15 s; los dos los implementa #58.
- **#86:** se cierra como movido al backlog.
- **Versión comercial PG-13 después del curso:** se levanta la regla de no mostrar muertes. Las demás líneas rojas siguen (backlog H).
- **Commits:**
  - PR 1: 46d5565, 18895c9 y 774d46f;
  - PR 2: a1c59bf, b2677a6 y 69f9e90;
  - backlog: 16b0ce2 y 3d984c3.

### #74 — Establo (Design Master, 29-11; PR #180)
- Las figuras dentro de un edificio (`anchor_crop`, `anchor_flock_NN`) heredan `buildingVisualScale` [D]. El corral abierto mide ≥ 3,5 × 3 m a escala de prefab. El establo mira a +Z, sin hijo `anchor_center`.

### #179 — Flocking: caballos del Establo y unidades como grupo (agente de código + humano, 29-11)
- El humano junta G10 (fase 1: caballos del Establo) y G9 (unidades como grupo) en un solo Issue y se encarga de optimizar los modelos.
- [D] Planificador, Q1–Q7 A:
  - Las figuras salen de los PV con una función pura y una fuente de PV que conecta #58.
  - Bool `Work` (el clip llega con #46).
  - Montadas y realistas, 1 figura hasta tener modelo.
  - `figurePrefabs[]` por bando.
  - Retirada provisional: caminar y encoger.
  - `FlockSettings` con valores de vista para afinar en Unity.
- Pruebas: TC-3D-21 (determinismo), TC-3D-22 (figuras = PV) y TC-3D-23 (caballos del Establo). La figura de grupo usa los 22 huesos del comunero.
- Fuera: máquina de estados por figura, escolta de los líderes, comuneras (G5) y fauna (#106, #107).

### IA
- Diseño en `docs/diseno/14_Diseno_de_IA.md` (D-05, #36).
- **#59 (US-20)** es el núcleo, con **TC-AI-12** (mínimo de 4 en el Cusco).
- **#157** trae la alineación de pueblos, las columnas y las habilidades de Pumacahua y Micaela.

### Mapa
- Se congela al cerrar **#148** (prueba de recorrido ampliada: casos b, c y d).

## 2b. Reglas de trabajo entre roles (decisión del humano, 26-11)
- Un agente puede hacer el trabajo de otro rol que su Issue necesita para cerrarse (`AGENTS.md` §1): el agente de código, trabajo en Unity (`.asset`, conectar Presentación, prefabs y escenas con scripts de editor); el Design Master, el C# de su Issue con las reglas de `CODING_AGENT.md` §4. Primero coordina si la otra sesión está activa; siempre lo declara en el reporte.
- No cambia: reglas, números, alcance y `DA-xx` (humano + Planificador), Regla 0 y `AGENTS.md` §6.5.
- Aplicado en #49: el Design Master puede escribir la colocación de props en `TileView` si el agente de código no está activo.

## 3. Decisiones abiertas que vigilar

| DA | Qué | Cuándo |
|---|---|---|
| DA-63 | Balance de comida con el mapa final | Playtest |
| DA-59 | Colocación cerrada (85 bosques); quedan los valores de ocultación (explorador, vigía) | Playtest |
| DA-56 | Objetivos v2 por fase | Alta |
| DA-57 | Guarniciones **[B]** | Alta |

## 4. Arte (vigente)

- `buildingVisualScale` = **0,24**.
- Edificios: ranura 1 de alineación sobre tela, cerámica o piezas pintadas; **nunca metal ni techo**. La iglesia **no lleva ranura 1**.
- Celdas nuevas de paleta: **Naranja fuego** (solo superficies pequeñas) y **Marrón madera**.
- Celda **Flor de papa** `#660BF0` (decisión del humano, 26-11, #49): parecida al índigo realista; solo en superficies pequeñas (flores de la papa), nunca en áreas grandes ni cerca del borde de zona; revisar en grises y con simulación de daltonismo.
- Hijo opcional `Activo` en los edificios que producen.
- Texturas pintadas a mano en la herrería: rama aparte, **sin fusionar antes del 30-11** (backlog G8).

## 5. Pendientes del Planificador

- [ ] Playtest: ocultación con 85 bosques (DA-59, valores) y balance de comida (DA-63).
- [x] Cifras de #154 (26-11): el `.asset` tiene 40 cultivos (20 maíz, 10 papa, 6 quinua, 4 trigo), 9 chacras, 2 corrales y 85 bosques. `02`, `03`, `00_INDICE` y `sprint-03` ya coincidían; se corrigieron el backlog (E2, G7) y este archivo.

## 6. Registro de sesiones

| Fecha | Decisiones | Pendientes que deja |
|---|---|---|
| 26-11 | Traspaso del rol de Planificador al repositorio (rama `docs/planificador-traspaso`): este archivo, el backlog post-curso registrado y `PLANIFICADOR.md` actualizado. Lo pintado en el mapa manda sobre los documentos; las cifras de #154 se alinearon con el `.asset`. #31: P1–P5 decididas (§2), con Obraje a 1 ranura. #32: P1–P7 decididas (§2), con 1 cambio de equipo por turno. El revert de #164 fue un error: los tres archivos se restauran en `feat/32-equipar-fabricar` | §5 · registro de #31 y #32 por el agente de código |
| 29-11 | #39 resuelto por documentos (07 §6.3). #34: el caballo capturado sale del mapa (A9 al backlog); desmontar es gratis y se guarda solo en la zona de un pueblo con Establo propio; un ataque por unidad y turno; el tope de cría cuenta solo los caballos del Establo; la reata pasa a #35 | REGISTRA de #34 en 01, 03, 04, 11 y 12 (agente de código) |
