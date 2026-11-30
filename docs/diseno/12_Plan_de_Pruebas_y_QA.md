# 12 — Plan de Pruebas y QA
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.1 · **Estado:** 🟡 plan; casos de S2 en ejecución · **Fecha:** 30-09-2026
**Depende de:** `01_GDD`, `02_LDD`, `03_Balance`, `11_Arquitectura_Tecnica_TDD`, `10_Plan_de_Produccion`

> **v2.1 (30-09-2026): integra P-03 y el nuevo plan de 5 sprints.** Casos nuevos TC-HIDE (ocultación, §4.25), TC-CMD (panel de órdenes y clic derecho, §4.26) y TC-CAM (cámara y picking, §4.27); columna *Sprint* y §4.24 reasignados a S2 1–14 oct · S3 15–28 oct · S4 29 oct–11 nov · S5 12–30 nov; playtests y evaluación en S5; invariantes I21–I22.
>
> **v2.0 (30-09-2026): integra P-01 y P-02.** Casos nuevos por módulo (mapa por capas, visión por relieve, turno en 5 pasos y calendario, raciones, trabajo en bucle, producción, caballos, arriero, combate v2, líderes, reclutamiento, IA con refuerzos, finales, control territorial), simulaciones v2, métricas de playtest con calendario y tabla de casos por sprint (§4.24). Se conservan los IDs que siguen siendo válidos; los obsoletos se retiran con su reemplazo (§4.23).
> Los valores esperados son **ejemplos** tomados de `03_Balance` (fuente única de números). Si `03_Balance` cambia, la prueba lee el valor de la configuración y el comentario del caso se actualiza.

---

## 1. Objetivos
1. Garantizar que las reglas del GDD y la arquitectura del TDD v2 se implementan correctamente, **en el orden del turno** (TDD §6.1).
2. Evitar **soft-locks** y estados imposibles: toda partida termina (Final por el Cusco, final anticipado o Final 1 en T60), sin turnos vacíos obligatorios.
3. Garantizar **determinismo**: misma semilla + mismas órdenes ⇒ mismo estado (I15).
4. Comprobar que el juego es **comprensible, justo** y dura **40–60 min** con L = 20 (30–45 min con L = 15).
5. Verificar la **exactitud histórica y la representación**.
6. Evaluar de forma exploratoria el **componente educativo**.

## 2. Estrategia por niveles

| Nivel | Qué prueba | Herramienta | Cuándo |
|---|---|---|---|
| Unitarias del Dominio | Reglas puras: rejilla, costos, A*, visión, turno, raciones, economía, combate, IA, finales | NUnit 3 con `dotnet test` (`tools/DomainTests`) **y** Unity EditMode | Continuo (CI en cada PR) |
| EditMode con Unity | Definiciones (`ScriptableObject` → configuración), `DefinitionValidator`, `MapValidator` sobre el mapa real, EventBus | Unity Test Framework | Cada sprint |
| Integración (PlayMode) | `GameSession` + `TurnRunner` + vistas con datos reales; picking 3D | Unity Test Framework | Cada sprint |
| Simulación | Bots con estrategias degeneradas sobre el Dominio (60 turnos en milisegundos) | Pruebas NUnit "SIM" + `InvariantChecker` | S4–S5 |
| Sistema / manuales | Partida completa, UX, editor de mapa, finales | Checklist manual | S2–S5 |
| Playtests | Comprensión, duración y dificultad con usuarios reales | Protocolo §9 | S5 (12–30 nov) |
| Revisión histórica | Precisión de textos, fichas, finales y mapa | Checklist §10 | S5 (12–30 nov) |
| Evaluación educativa | Cambio en conocimientos | Cuestionario pre/post | S5 (12–30 nov) |

**Prioridad:** lo que rompe la partida > lo que rompe el determinismo > lo que rompe la comprensión > lo estético.
**Convención en código:** el nombre o un comentario de la prueba cita el ID (`// TC-RAT-07`); cada valor lleva su origen (`// 03_Balance §x`).

## 3. Criterios de aceptación por función (Definition of Done funcional)

| Función | Criterio de aceptación |
|---|---|
| Casilla por capas y mapa | Cada capa se lee y pinta por separado; `MapDefinition` de W × H carga todas las casillas; `MapValidator` sin errores en el mapa del escenario |
| Colocación de edificios | Respeta `allowedTerrains`, `allowedReliefs` y recurso requerido; tambo en colina permitido; nada en montaña; rechazo **con razón** |
| Costos y movimiento | terreno + relieve, camino real ×0,5 / sendero ×0,75, mínimo 0,5; ruta previsualizada = ejecutada; no se supera el presupuesto |
| Visión y niebla | Montaña bloquea desde abajo; desde la cima se ve todo el radio (+2); colina +1; tres estados de niebla; la IA no ve a través de la niebla |
| Turno y calendario | Orden exacto de los 5 pasos y sub-pasos a–h; hitos en T0/T20/T40/T50/T60 (L = 20) y T0/T15/T30/T37/T45 (L = 15); cada hito una sola vez |
| Raciones y abandono | Consumo según estado; sin víveres = 1 casilla; abandono +1 por forrajeo o sin víveres; a 4 se retira; solo el mando lo reinicia |
| Trabajo en bucle | Un trabajador por casilla; rendimiento fijado al iniciar el ciclo; cambiar de trabajador pierde el progreso; stock finito de madera |
| Producción | `totalTurns` calculado una vez; recursos descontados al iniciar; entrega exacta en T+N |
| Recursos | 5 recursos, nunca negativos; gasto atómico; topes respetados |
| Caballos y arriero | Un caballo en un solo lugar; captura solo sin escolta; reata ≤ 2; un encargo por tambo |
| Combate | Fórmula determinista; modificadores desde datos y listados en la previsualización; previsualización = resultado; a 0 PV se retira |
| Líderes | Auras fijadas al inicio del turno; recargas y usos máximos respetados; los líderes vuelven |
| Reclutamiento y control | Contacto, Convocar y pueblo aliado con cupo; control con color **y** forma |
| IA | Respeta movimiento y niebla; refuerzos cada N con tope y corte al tomar el pueblo |
| Finales | 2 vías para tomar el Cusco; Final 2 < T40, Final 3 en T40–T60, Final 1 en T60 o anticipado; exactamente un final; ilustración siempre |
| Cusco | Ninguna acción destruye ni arrasa la ciudad |
| Ocultación | Explorador oculto invisible y no atacable para el enemigo; se revela por adyacencia, vigía (2), ataque, forrajeo (solo ese turno) o sin víveres; bosque oculta a ambos bandos; la IA no ve ni elige lo que no está en su conjunto visible; parada por emboscada determinista |
| Panel de órdenes y clic derecho | Un botón por acción de `GetAvailableActions`, deshabilitado con razón; atajos; clic derecho según el objetivo; misma validación que el validador de órdenes y la IA |
| Cámara | Perspectiva ~55° y FOV 30–35°; zoom y paneo dentro de límites; rotación Q/E de 60°; picking correcto en cimas de colina y montaña |
| Presentación 3D | El hex bajo el cursor es el correcto también sobre colinas y montañas; caminos centro + rayos; la animación refleja el estado; 60 FPS con ~450 casillas |

## 4. Casos de prueba

Formato: **ID · Caso (precondición → acción) · Resultado esperado · Prioridad · Sprint**. Prioridad: P0 obligatoria para el hito · P1 si hay tiempo · P2 solo si sobra. 🟡 = Extensión.

### 4.1 Mapa y casilla por capas (TC-MAP)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-MAP-01 | Casilla Valle + Colina + Bosque + maíz | Cada capa se consulta por separado; cambiar el relieve no cambia terreno, cobertura ni recurso | P0 | S2 |
| TC-MAP-02 | `MapDefinition` de 30 × 15 | Se cargan 450 casillas; `HexCoord ↔ OffsetCoord` ida y vuelta correcta en todas; fuera del rectángulo `TryGet = false` | P0 | S2 |
| TC-MAP-03 | Casilla con camino y vecinas E y W con camino | `RoadMask` = bits 0 y 3; al quitar el camino de la vecina E se actualizan **ambas** casillas | P0 | S2 |
| TC-MAP-04 | Colocar Tambo en plano | Permitido | P0 | S2 |
| TC-MAP-05 | Colocar Tambo en **colina** | Permitido (`allowedReliefs` incluye Colina) | P0 | S2 |
| TC-MAP-06 | Colocar cualquier edificio en **montaña** | Rechazado con razón | P0 | S2 |
| TC-MAP-07 | Colocar Chacra en Puna / en Valle con maíz | Puna: rechazado con razón · Valle: permitido | P0 | S2 |
| TC-MAP-08 | Colocar Corral sin rebaño en la casilla | Rechazado con razón (falta recurso requerido). El corral se acepta en Valle, Pradera y Puna (plano o colina) sobre un rebaño; en Ciudad/pueblo se rechaza (decisión 26-11). | P0 | S2 |
| TC-MAP-09 | Colocar un edificio en casilla con edificio u obra | Rechazado con razón | P1 | S2 |
| TC-MAP-10 | Zonas del mapa | `IsInZone(Cusco)` correcto; hay **una** Plaza de Armas y está dentro de la zona del Cusco | P0 | S2 |
| TC-MAP-11 | `MapValidator` sobre mapas con errores (sin plaza, plaza fuera del Cusco, edificio inválido, sin ruta Tungasuca → Cusco; dos plazas es imposible por modelo, decisión 22-10) | Informa cada error con su casilla; el mapa del escenario pasa sin errores | P0 | S2 |
| TC-MAP-12 | Datos de casilla desde el mapa | Stock de madera (ej. 30) y `DefenseBonus` (Cusco +2, Sacsayhuamán +3) se cargan como se pintaron | P1 | S2 |
| TC-MAP-13 | Editor de mapa (manual): pintar cada capa con su pincel y deshacer | Solo cambia la capa elegida; `Undo` revierte; los caminos se redibujan al pintar | P1 | S2 |
| TC-MAP-14 | **Prueba de recorrido** Tungasuca → Cusco con movimiento 2 y 3 (greybox) | Entre **7 y 10 turnos** de marcha por el camino real; si no, se ajusta mapa o movimiento **antes** de meter arte | P0 | S2 |
| TC-MAP-15 | `RiverMask` (ríos en aristas; escritura simétrica en US-01, validador en US-12): pintar río en la arista A→B; `MapValidator` sobre un mapa con una máscara asimétrica a propósito | Se enciende el bit en **A y en B** (simétrica); quitar el río apaga ambos; el validador informa la arista asimétrica con sus dos casillas; las casillas conservan su terreno | P0 | S2 |
| TC-MAP-16 | Editor de mapa (manual): pincel de aristas | Pinta y borra el río sobre la arista elegida (ambas casillas), `Undo` revierte, la vista dibuja un segmento por arista, sin piezas de unión | P1 | S2 |
| TC-MAP-17 | Río junto a relieve: con colina y montaña en `allowsRiver = false`, pintar río en aristas plano–colina, plano–montaña y plano–laguna; `MapValidator` sobre un mapa con esas aristas; luego `allowsRiver = true` en colina | El pincel no pinta y muestra la razón; el validador informa cada arista inválida con sus dos casillas; plano–plano sí se pinta; con el dato cambiado, plano–colina pasa **sin tocar código**; laguna nunca | P1 | S3 |
| TC-MAP-18 | Pintar camino, recurso, bosque, colina o edificio en una laguna; `MapValidator` sobre un mapa editado a mano con esas capas en agua | El pincel rechaza con razón; el validador informa cada casilla y capa | P1 | S3 |
| TC-MAP-19 | Pintar laguna sobre una casilla con camino, bosque, recurso, colina y ríos en dos aristas; Undo | Quedan solo el terreno y el relieve plano; las RoadMask de las vecinas y los bits de río de ambas casillas se actualizan; un solo Undo restaura todo | P1 | S3 |
| TC-MAP-20 | Posiciones iniciales (`SpawnSpec`), un caso por regla: (a) dos spawns de unidad en la misma casilla; (b) un `caballo` o `animal_carga` junto a una unidad, o junto a otro marcador; (c) un spawn sobre agua; (d) la guarnición derivada de un pueblo realista | (a) `MapValidator` informa error (I23) con la casilla; (b) no es error (los marcadores no cuentan para I23); (c) error con la casilla; (d) la guarnición del pueblo es exactamente la de los spawns realistas dentro de su zona | P1 | S3 |
| TC-MAP-21 | Pueblos y zonas, un caso por regla: (a) dos zonas que se solapan; (b) la Plaza de Armas fuera de la zona del Cusco; (c) pintar `DefenseBonus` sobre una casilla de agua | (a) `MapValidator` informa error; (b) error con la casilla de la plaza; (c) el pincel rechaza con razón y `MapValidator` informa la casilla y la capa | P1 | S3 |
| TC-MAP-22 | Renombrar el id de un pueblo (`SettlementEditing.TryRename`): (a) conserva el conjunto de casillas, su `Zone` y los campos del pueblo (cupo, indestructible, control inicial); (b) genera `place.<nuevoId>`; (c) id nuevo repetido, vacío, de pueblo inexistente o con formato no válido; (d) mismo id; (e) cambio solo de mayúsculas | (a) las mismas casillas pasan al id nuevo y las demás quedan intactas; (b) `NameKey` = `place.<nuevoId>` y la lista de pueblos conserva su orden; (c) se rechaza con `settlement.idDuplicated`, `settlement.idEmpty`, `settlement.unknown` o `settlement.idInvalid` y nada cambia; (d) sin cambios; (e) permitido (comparación ordinal) | P1 | S4 |
| TC-MAP-23 | Pincel de recurso sobre una casilla con edificio: (a) cambiar o borrar el recurso que el edificio pide (`requiredWorkKind`); (b) pintar un recurso compatible; (c) casilla sin edificio | (a) se rechaza con la razón `placement.missingResource` y la casilla no cambia; (b) y (c) se aplica | P1 | S3 |
| TC-MAP-24 | (a) Pincel de recurso sobre terreno Ciudad/pueblo; (b) pintar Ciudad sobre una casilla con recurso | (a) Se rechaza con `layer.noResource`; (b) se pinta y MapValidator da un error en esa casilla | P1 | S3 |

### 4.2 Movimiento y pathfinding (TC-MOV)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-MOV-01 | Mover comunero (mov. 3) por valle plano (costo 1) 3 casillas | Llega; consume 3 | P0 | S2 |
| TC-MOV-02 | Mover por valle con camino real | Consume 0,5 por casilla | P0 | S2 |
| TC-MOV-03 | Intentar entrar a laguna | Rechazado con razón | P0 | S2 |
| TC-MOV-04 | Destino con costo > movimiento restante | No aparece en `Reachable` y la orden se rechaza con razón; sin movimiento parcial ni rutas de varios turnos (decisión 21-10); nunca se supera el presupuesto | P0 | S2 |
| TC-MOV-05 | Montaña + camino real | Costo 1,5 (3 × 0,5) | P1 | S2 |
| TC-MOV-06 | Valle + colina, sin camino | Costo 2 (1 + 1) | P0 | S2 |
| TC-MOV-07 | Valle + sendero | Costo 0,75 (−25 %) | P1 | S2 |
| TC-MOV-08 | Casilla cuyo costo con camino quedaría < 0,5 | Costo = 0,5 (mínimo) | P0 | S2 |
| TC-MOV-09 | A* con desvío por camino más barato | Elige la ruta de menor costo; la ruta previsualizada es idéntica a la ejecutada (mismas casillas, mismo costo) | P0 | S2 |
| TC-MOV-10 | Destino con costo **exactamente** igual al movimiento restante | Llega; movimiento restante 0 | P0 | S2 |
| TC-MOV-11 | Cruzar una arista con río, sin camino (valle plano, costo 1) | Costo 2 (1 + 1 de `riverCrossCost`); el costo se aplica solo al cruzar, no al avanzar por la casilla vecina | P0 | S2 |
| TC-MOV-12 | Cruzar una arista con río por donde pasa el **camino real** (puente o vado) | Sin recargo: costo 0,5 (camino real); con **sendero** o sin camino sí hay +1; la ruta previsualizada es la ejecutada | P0 | S2 |
| TC-MOV-13 | Ruta que pasa por una casilla con unidad aliada y otra que termina en ella; enemigo visible en el camino | Atraviesa la aliada; no puede terminar en una casilla ocupada (no aparece como alcanzable); rodea al enemigo visible (I23) | P0 | S2 |
| TC-MOV-14 | Aparición de unidades con la zona del pueblo llena; reinicio con la misma semilla | Aparece en la casilla libre más cercana, siempre la misma (determinista); nunca dos unidades en una casilla (I23) | P0 | S4 |
| TC-MOV-15 | Unidad con movimiento 2 y el movimiento completo junto a una montaña (costo 3); la misma unidad con movimiento ya gastado | Con el movimiento completo puede entrar y queda en 0; con movimiento gastado, la montaña no aparece en `Reachable` (`minOneTileMove`, decisión 22-10) | P0 | S2 |
| TC-MOV-16 | Picking de unidades: una unidad alta delante de otra casilla; clic sobre la unidad y clic sobre la casilla vecina | El clic sobre la unidad la selecciona a ella (primero sus límites, después la casilla; nota del 24-10); el clic fuera de sus límites cae en la casilla | P0 | S3 |
| TC-MOV-17 | Ruta de punta a punta con un aliado en el camino y un enemigo visible: previsualizar, confirmar, ejecutar | La ruta previsualizada es igual a la ejecutada (mismas casillas, mismo costo); atraviesa al aliado, rodea al enemigo visible y no termina en una casilla ocupada (I23 + TC-MOV-09) | P0 | S3 |

### 4.3 Visión y línea de visión (TC-VIS)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-VIS-01 | Observador en plano, visión r, sin obstáculos | Visibles todas las casillas a distancia ≤ r | P0 | S2 |
| TC-VIS-02 | Montaña entre observador (plano) y objetivo | Objetivo **no** visible; la casilla de montaña sí | P0 | S2 |
| TC-VIS-03 | Observador **en** montaña | Radio +2 y ve por encima de otras montañas | P0 | S2 |
| TC-VIS-04 | Observador en colina; colina intermedia | Radio +1; la colina no bloquea | P0 | S2 |
| TC-VIS-05 | `HexLine` entre dos casillas (incluidos empates en aristas) | Incluye ambos extremos; mismo resultado en cada ejecución y en Unity/dotnet | P1 | S2 |
| TC-VIS-06 | Observador en colina con montaña intermedia | Bloqueado (solo la montaña ve por encima) | P0 | S2 |

### 4.4 Niebla y exploración (TC-FOG)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-FOG-01 | Unidad con visión 5 revela casillas | Pasan de No explorado a Visible | P0 | S2 |
| TC-FOG-02 | Se aleja | Pasan a Explorado | P0 | S2 |
| TC-FOG-03 | Posición realista oculta a distancia > visión (o tras montaña) | No se descubre | P0 | S2 |
| TC-FOG-04 | `CountRevealed(región)` | Cuenta exacta; no baja al alejarse (base de objetivos DA-56) | P0 | S2 |
| TC-FOG-05 | Unidad sube a una colina | La visibilidad se recalcula al terminar el paso de movimiento (radio +1 inmediato) | P1 | S2 |
| TC-FOG-06 | Posición realista vista una vez y luego fuera de vista | Sigue `discovered = true` (cuenta para la condición de T20) | P0 | S2 |

### 4.5 Turno y calendario (TC-TURN)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-TURN-01 | Ejecutar un turno con registro de pasos | Secuencia exacta: 1a Calendario → 1b Auras → 1c Producción → 1d Trabajo/obras → 1e Raciones → 1f Abandono → 1g Establo/encargos/reclutados → 1h Restaurar → 2 Jugador → 3 Fin del turno → 4 Fase realista → 5 Chequeo de final | P0 | S2 |
| TC-TURN-02 | Terminar turno sin final | `Turn + 1`; movimiento restaurado en 1h | P0 | S2 |
| TC-TURN-03 | "Terminar turno" con unidades sin órdenes | Aviso; se puede confirmar igual | P1 | S2 |
| TC-TURN-04 | Calendario con L = 20 | Hitos en T0, T20, T40, T50, T60; último turno 60 | P0 | S2 |
| TC-TURN-05 | Calendario con L = 15 | Hitos en T0, T15, T30, T37 (2,5 × 15 redondeado hacia abajo), T45; último turno 45 | P0 | S2 |
| TC-TURN-06 | Avisos de las cartas (L = 20) | Aviso en T16 y T18; ninguno en otro turno; con L = 15, en T12 y T13 | P0 | S2 |
| TC-TURN-07 | Hito ya disparado; repetir el paso 1a del mismo turno o saltar turnos en depuración | No se vuelve a disparar (exactamente una vez) | P0 | S2 |
| TC-TURN-08 | Cada paso publica sus eventos en el `EventBus` (**se cierra en US-08**; la mecánica del bus es TC-BUS-01…03) | `TurnStarted`, `StepChanged`, `MilestoneFired`… en orden y con causa | P1 | S2 |
| TC-BUS-01 | `EventBus`: publicar un evento con 0, 1 y 2 suscriptores del mismo tipo y de otro tipo | Lo reciben solo los suscritos a ese tipo, en el orden en que se suscribieron; con 0 no falla | P0 | S2 |
| TC-BUS-02 | Desuscribirse (también durante la entrega de un evento) | No recibe los siguientes; la entrega en curso termina sin error ni saltarse a otros suscriptores | P0 | S2 |
| TC-BUS-03 | Log de desarrollo activo / inactivo | Activo: un `EventLogEntry` por evento con turno, evento y causa (y paso cuando exista); inactivo: ninguno | P1 | S2 |
| TC-TURN-09 | T20 **sin** preparación (< 3 posiciones realistas descubiertas) | Carta mostrada; +2 abandono a todas las desplegadas; −1 cupo en los 2 pueblos del asset | P0 | S5 |
| TC-TURN-10 | T20 **con** preparación (3 descubiertas en T19) | Carta mostrada; **ningún** efecto | P0 | S5 |
| TC-TURN-11 | T40 con el Cusco sin tomar | Se retiran las 2 unidades con más abandono (empate: menor id) + aviso de refuerzos | P0 | S5 |
| TC-TURN-12 | T50 | Aparecen Avilés y su tropa en la zona del Cusco; *Comandante* activo desde ese turno | P0 | S5 |
| TC-TURN-13 | Cualquier hito con efecto | El texto explica la causa (qué faltó, qué ocurre) | P1 | S5 |
| TC-TURN-14 | Inicio de partida | Se muestra la intimación (T0) antes del primer turno; solo texto | P1 | S5 |

### 4.6 Unidades (TC-UNIT)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-UNIT-01 | Comunero + lanza + caballo + Pastor | Estadísticas = base + equipamiento + montura + profesión (valores de datos, un solo cálculo) | P0 | S2 |
| TC-UNIT-02 | Equipar un segundo objeto / asignar segunda profesión | Rechazado: 1 ranura de equipamiento, 0–1 montura, 0–1 profesión | P0 | S2 |
| TC-UNIT-03 | Equipar lejos del Depósito (> 1 casilla) / junto a él | Lejos: rechazado con razón · junto: el objeto sale del inventario; al desequipar vuelve | P0 | S3 |
| TC-BLD-01 | Unidad rebelde a 1 y a 2 casillas de un edificio propio con la habilidad pedida (Equipar, Abastecerse), y a 1 de uno de otro bando | A 1 del propio: se acepta · a 2: se rechaza con razón · otro bando: se rechaza con razón | P0 | S3 |
| TC-UNIT-05 | Equipar, desequipar y volver a equipar en el mismo turno; equipar una unidad Ocupada | El 2.º cambio del turno se rechaza con razón; sin gasto de movimiento ni fin de turno · Ocupada: rechazado con razón | P0 | S3 |
| TC-UNIT-04 | Selección con clic y `Tab` | Selecciona la unidad bajo el cursor; `Tab` recorre las unidades sin órdenes | P1 | S2 |

### 4.7 Raciones, abandono y forrajeo (TC-RAT)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-RAT-01 | Unidad en la zona de Tinta (Abastecido) | Consume 0,5 de la reserva; su carga no cambia | P0 | S3 |
| TC-RAT-02 | Unidad fuera con carga (Desplegado) | Consume 1 de su carga | P0 | S3 |
| TC-RAT-03 | Carga 0 fuera de la ciudad (Sin víveres) | Solo puede moverse 1 casilla por turno (si ya estaba Sin víveres al empezar el turno) | P0 | S3 |
| TC-RAT-04 | Terminó el turno Sin víveres | +1 de abandono en el paso 1f del turno siguiente | P0 | S3 |
| TC-RAT-05 | Forrajear en valle (trabajador / armado) y en montaña | Valle: +1 / +0,5 a la carga · montaña: 0; no puede moverse ese turno; +1 abandono en el siguiente 1f | P0 | S3 |
| TC-RAT-06 | Desplegada comiendo de la carga que dio el mando | El abandono **no** sube | P0 | S3 |
| TC-RAT-07 | Abandono llega a 4 | Se retira en 1f; cupo de su pueblo −1 permanente; ninguna unidad queda con abandono ≥ 4 tras 1f | P0 | S3 |
| TC-RAT-08 | Reinicio del abandono | Depósito, Repartir del arriero o Micaela → 0 · forrajear o cazar → no se reinicia | P0 | S3 |
| TC-RAT-09 | Marcha forzada con carga ≥ 2 / con carga < 2 | −2 raciones y +50 % de movimiento ese turno / rechazada con razón · con carga 2: −2, +50 % ese turno, termina Sin víveres · por 2.ª vez: rechazada con razón · tras moverse: permitida, el +50 % se suma a lo que le queda (decisión del humano, 28-11) | P0 | S3 |
| TC-RAT-10 | Forrajeo, caza o Repartir que superaría la capacidad | Carga = 8 (arriero 20), nunca más | P0 | S3 |
| TC-RAT-11 | Reserva insuficiente para todas las unidades Abastecidas | Se atienden por orden de id; las demás pasan a Sin víveres; la reserva nunca es negativa | P1 | S3 |

### 4.8 Recursos y Depósito (TC-RES)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-RES-01 | 10 unidades en la ciudad, 1 turno | Comida −5. **#10: aritmética del gasto; el caso con unidades se prueba en #30 (TC-RAT-01)** | P0 | S3 |
| TC-RES-04 | Cualquier recurso tras un gasto | Nunca < 0 | P0 | S3 |
| TC-RES-05 | Reserva inicial de Tinta | Coincide con `03_Balance` §7.4 (ej.: 40/10/6/12/6 + objetos del Depósito) | P0 | S3 |
| TC-RES-06 | Gasto multi-recurso con un recurso insuficiente | Rechazado; no se descuenta **nada** (atómico) | P0 | S3 |
| TC-RES-07 | Ingreso que supera el tope del recurso | Se aplica el tope de `ResourceDefinition` | P1 | S3 |
| TC-RES-08 | Entrega de producción al Depósito | El objeto aparece en el inventario con la cantidad correcta | P0 | S3 |

### 4.9 Acciones y validación de órdenes (TC-ACT)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-ACT-02 | Fabricar mosquete (3 turnos) creado en T | No hay mosquete en T+1 ni T+2; sí al inicio de T+3 | P0 | S3 |
| TC-ACT-03 | Fabricar sin los recursos de la receta | Acción deshabilitada con razón | P0 | S3 |
| TC-ACT-04 | Unidad Ocupada (o Fuera, En marcha, Retirada) recibe otra orden | Rechazada con razón | P0 | S3 |
| TC-ACT-05 | Unidad sin taclla intenta trabajar una chacra | No disponible, con razón | P0 | S3 |
| TC-ACT-06 | Contacto con un pueblo de cupo agotado | No recluta; se informa | P0 | S4 |
| TC-ACT-07 | Se retira un comunero de Pomacanchi | Cupo de Pomacanchi −1, permanente | P0 | S3 |

### 4.10 Trabajo en bucle (TC-WORK)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-WORK-01 | Asignar comunero con taclla a una chacra en T | Queda Ocupado; +8 Comida al inicio de T+3 y de nuevo en T+6 sin nueva orden | P0 | S3 |
| TC-WORK-02 | Micaela (Recolección) llega a mitad de ciclo | El ciclo en curso entrega el snapshot original; el siguiente incluye +1 | P0 | S3 |
| TC-WORK-03 | Cambiar de trabajador con progreso 2/3 | Progreso 0; el especialista que entra no cobra el ciclo anterior | P0 | S3 |
| TC-WORK-04 | Asignar un segundo trabajador a una casilla ocupada | Rechazado con razón | P0 | S3 |
| TC-WORK-05 | Trabajador intenta moverse o atacar / deja el trabajo | Moverse/atacar: rechazado · dejar: permitido, progreso perdido | P0 | S3 |
| TC-WORK-06 | Agricultor en chacra | Snapshot con +50 % (ej. 12 Comida por ciclo) | P1 | S3 |
| TC-WORK-07 | Talar un bosque con stock 30 (5 por ciclo) | Tras 6 ciclos stock 0; no se puede asignar más tala; el bosque sigue dando +1 defensa | P0 | S3 |
| TC-WORK-08 | Talar sin hacha | No disponible, con razón | P1 | S3 |
| TC-WORK-09 | Casa del corregidor | Máximo 6 lotes; luego no rinde | P1 | S3 |
| TC-WORK-10 | Rebaño fuera de la ciudad | Entrega Comida sin Textiles | P1 | S3 |
| TC-WORK-11 | Caza de vizcachas | El rendimiento va a la carga de la unidad (con tope), no a la reserva | P1 | S3 |
| TC-WORK-12 | Recolección de frutales | Cualquier unidad sin herramienta (también armada); cada 2 turnos +4 Comida a su carga, con tope | P1 | S3 |
| TC-WORK-13 | Stock de frutales | Con stock 12: 3 ciclos de +4; si queda menos que el rendimiento entrega el resto; en 0 el trabajo termina, la unidad queda libre y el nodo sigue en la casilla (agotado) | P1 | S3 |
| TC-WORK-14 | Recolectar no sube el abandono | Unidad desplegada recolectando: abandono sin cambio; la misma unidad forrajeando: +1 | P1 | S3 |

### 4.11 Producción (TC-PROD)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-PROD-01 | Crear orden con Artesano y Micaela (Logística) | `totalTurns = max(1, base − bonos)` calculado al crear; nunca < 1 | P0 | S3 |
| TC-PROD-02 | Micaela se aleja (o llega) después de iniciar la orden | `totalTurns` y `remaining` no cambian | P0 | S3 |
| TC-PROD-03 | Iniciar orden | Recursos descontados en el acto; sin recursos: rechazada y nada descontado | P0 | S3 |
| TC-PROD-04 | Orden de N turnos creada en T | No entrega en T+N−1; entrega en el paso 1c de T+N | P0 | S3 |
| TC-PROD-05 | Segunda orden en la Herrería (1 ranura) | Rechazada con razón mientras la primera esté activa | P0 | S3 |
| TC-PROD-06 | 🟡 Herrería improvisada | +1 turno y una ranura más en paralelo | P2 | S5 |
| TC-PROD-07 | Cancelar una orden | Sin reembolso (DA-18 🔶: confirmar antes de cerrar el caso) | P1 | S3 |
| TC-PROD-08 | Previsualización "Listo en N turnos" | N = `totalTurns` de la orden creada | P1 | S3 |
| TC-PROD-09 | Orden en la Herrería con un comunero en la casilla / con un Artesano con martillo / sin nadie en la casilla / en un edificio de otro bando; en el Obraje, fabricar con su casilla ya en trabajo en bucle | Comunero: turnos base y queda Ocupado hasta la entrega · Artesano: −1 turno (mín. 1) · sin nadie: rechazada con razón · otro bando: rechazada con razón · Obraje ocupado: rechazada con razón | P0 | S3 |

### 4.12 Caballos (TC-HORSE)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-HORSE-01 | Ensillar en el Establo con montura en el Depósito | Montura −1 del inventario; caballo ensillado para siempre | P0 | S3 |
| TC-HORSE-02 | Montar en el Establo o junto a un caballo suelto ensillado | Unidad montada; su movimiento restante se consume; el turno siguiente mueve como jinete | P0 | S3 |
| TC-HORSE-03 | Desmontar | Caballo `Loose` en esa casilla; unidad a pie | P0 | S3 |
| TC-HORSE-04 | Relevo: lancero desmonta, mosquetero monta el mismo caballo | Permitido | P1 | S3 |
| TC-HORSE-05 | Reata con 1, 2 y 3 caballos (#35) | 1–2: permitido, arriero mov. −1 · 3.º: rechazado | P0 | S3 |
| TC-HORSE-06 | Unidad realista entra en la casilla de un caballo suelto | Sin rebelde a ≤ 1: capturado · con rebelde a ≤ 1: no · en el Establo: nunca | P0 | S3 |
| TC-HORSE-07 | Cría en el Establo | +1 caballo cada 4 turnos pagando 3 Comida al iniciar; tope 6; sin comida el ciclo no empieza | P0 | S3 |
| TC-HORSE-08 | Tras cualquier operación | Cada caballo en exactamente un lugar | P0 | S3 |
| TC-HORSE-09 | Paso 1e con caballos | Los caballos no consumen raciones | P1 | S3 |
| TC-HORSE-10 | Desmontar dentro de la zona de un pueblo con Establo propio / fuera | Caballo `InStable` (guardado) / `Loose` en la casilla; sin costo de movimiento; el movimiento que queda se limita al de a pie (5 a caballo, avanza 1 y desmonta → le quedan 3) | P0 | S3 |
| TC-HORSE-11 | Cría con 6 caballos guardados / con 6 caballos fuera del Establo | No empieza el ciclo ni se paga / sigue criando (el tope cuenta solo los guardados en ese Establo) | P0 | S3 |
| TC-HORSE-13 | Montar y desmontar en el mismo turno; desmontar sin movimiento y volver a montar; relevo entre dos unidades en el mismo turno | Desmontar se rechaza (`horse.justMounted`); montar con 0 se rechaza (`horse.noMovement`), también con clic derecho; el relevo se permite y la unidad que montó no desmonta ese turno; 3 a pie, avanza 2 y monta → le quedan 2 (`mountMoveBonus`), mueve 2 y no puede desmontar (decisiones del humano, 29-11) | P0 | S3 |
| TC-HORSE-14 | Carga tras montar: avanza 2 a pie, monta y mueve 2 / avanza 2 a pie y monta sin moverse | La Carga aplica / no aplica: cuenta solo las casillas hechas a caballo (decisión del humano, 29-11; pendiente del combate, #58) | P1 | S4 |
| TC-HORSE-12 | Atacar, desmontar (o montar) y volver a atacar en el mismo turno | El 2.º ataque se rechaza; en un relevo, la otra unidad sí ataca (I24; pendiente del combate, S4) | P0 | S4 |

### 4.13 Arriero y encargos (TC-ARR)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-ARR-01 | Comunero + alforjas + animal de carga | Arriero con movimiento 5 y carga 20 | P0 | S3 |
| TC-ARR-02 | Repartir junto a 3 unidades | Llena hasta 8 a cada una desde su carga; reinicia su abandono; 1 vez por turno (la 2.ª se rechaza) | P0 | S3 |
| TC-ARR-03 | Encargo de pólvora en el Tambo en T | Arriero fuera del mapa; vuelve en T+6 con +6 Pólvora | P0 | S3 |
| TC-ARR-04 | Segundo encargo en el mismo tambo con uno activo | Rechazado con razón | P0 | S3 |
| TC-ARR-05 | Alerta realista ≥ umbral durante el viaje | El encargo se retrasa +2 turnos, una sola vez | P0 | S3 |
| TC-ARR-06 | Encargo con un comunero sin alforjas | Rechazado con razón | P1 | S3 |
| TC-ARR-07 | Arriero junto al Depósito | Recarga su carga desde la reserva hasta 20 | P1 | S3 |

### 4.14 Combate (TC-COMB)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-COMB-01 | Comunero con lanza vs. tropa realista en plano | Daño según la fórmula con valores de `03_Balance` §4 y §9 (🔶 DA-58) | P0 | S4 |
| TC-COMB-02 | Defensa ≥ ataque | Daño = 1 (mínimo) | P0 | S4 |
| TC-COMB-03 | Previsualizar y luego resolver | Previsualización = resultado; previsualizar no cambia el estado | P0 | S4 |
| TC-COMB-04 | Desactivar un modificador en la configuración | El resultado cambia sin tocar código; cada modificador aplicado aparece en el desglose | P0 | S4 |
| TC-COMB-05 | Defensor en colina / montaña; atacante a distancia desde más alto | +1 / +2 defensa; +1 ataque a distancia | P0 | S4 |
| TC-COMB-06 | Defensor en bosque | +1 defensa | P0 | S4 |
| TC-COMB-07 | Atacar **a través de** una arista con río (atacante y objetivo adyacentes, río en la arista que los separa) | −2 al atacante; aparece en el desglose del modificador `river_crossing` | P0 | S4 |
| TC-COMB-08 | Defensor que no se movió el turno anterior / que se movió | +1 defensa (fortificado) / sin bono | P0 | S4 |
| TC-COMB-09 | 1, 2 y 3 aliados adyacentes al objetivo | +0, +1, +2 ataque (flanqueo) | P0 | S4 |
| TC-COMB-10 | Jinete que se movió 2 casillas y ataca; jinete defendiendo en bosque | +2 ataque (carga); −1 defensa | P0 | S4 |
| TC-COMB-11 | Defensor en la zona del Cusco / en Sacsayhuamán | +2 / +3 defensa (`DefenseBonus`) | P0 | S4 |
| TC-COMB-12 | Mosquetero rebelde dispara en T | T+1: Recargando, no puede disparar · T+2: Listo · el realista dispara cada turno | P0 | S4 |
| TC-COMB-13 | Unidad llega a 0 PV | Se retira (nunca "muerte"); rebelde: cupo −1; realista: sale del mapa | P0 | S4 |
| TC-COMB-14 | Contraataque | Cuerpo a cuerpo contraataca; un atacante a distancia 2 no recibe contraataque cuerpo a cuerpo | P1 | S4 |
| TC-COMB-15 | Mismo combate 1 000 veces | Siempre el mismo resultado | P1 | S4 |
| TC-COMB-16 | Unidad realista con *Formación militar* | +1 ataque y +1 defensa | P1 | S4 |
| TC-COMB-17 | Atacante **parado junto a un río** pero sin río en la arista que lo separa del objetivo (el río está en otra arista) | **Sin** penalización: solo cuenta la arista entre atacante y objetivo (reemplaza "atacar desde una casilla río") | P0 | S4 |
| TC-COMB-18 | Hondero a distancia 2 dispara a un objetivo con un río de por medio | **Sin** penalización por río (solo aplica entre casillas adyacentes) | P1 | S4 |

### 4.15 Líderes y auras (TC-LEAD)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-LEAD-01 | Unidad en rango al inicio del turno que luego sale; otra que entra a mitad del turno | La primera conserva el bono todo el turno; la segunda no lo recibe | P0 | S4 |
| TC-LEAD-02 | Túpac Amaru a pie | *Defensor acérrimo*: +1 ataque y +1 defensa a unidades a ≤ 1 | P0 | S4 |
| TC-LEAD-03 | Túpac Amaru a caballo | *Líder carismático*: +1 movimiento a unidades a ≤ 2 (aplicado en 1h) | P0 | S4 |
| TC-LEAD-04 | Micaela cambia de modo | Un solo modo activo; cambiar consume su acción del turno | P0 | S4 |
| TC-LEAD-05 | Micaela en *Logística* a ≤ 2 de la Herrería al crear una orden | −1 turno (mín. 1), fijado en la orden | P0 | S4 |
| TC-LEAD-06 | Micaela en *Recolección* | +1 en el snapshot del ciclo que empieza en su rango | P0 | S4 |
| TC-LEAD-07 | Micaela en *Suministros* | Unidades a ≤ 2 consumen como Abastecidas y su abandono no sube | P0 | S4 |
| TC-LEAD-08 | Líder a 0 PV (`14` §10, §15) | Se retira a Tinta (o Tungasuca, o el pueblo rebelde más cercano) / el realista al Cusco; 3 turnos sin acciones ni auras; vuelve con la mitad de PV; sin derrota; no reduce cupos | P0 | S4 |
| TC-LEAD-09 | Usar una habilidad en recarga o sin usos | Deshabilitada con razón | P0 | S4 |
| TC-LEAD-10 | Realista en la zona del Cusco con Pumacahua | *Lealtad a la corona*: +1 defensa | P0 | S4 |
| TC-LEAD-11 | Realista en la zona del Cusco tras T50 | *Comandante*: +3 ataque; cambiar el valor a +5 en config cambia el resultado | P0 | S4 |
| TC-LEAD-12 | Tomasa Tito Condemayta | Visión 4 y movimiento 5 desde datos | P1 | S4 |

### 4.16 Reclutamiento (TC-REC)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-REC-01 | Pueblo sin explorar / explorado | Neutrales invisibles / visibles | P0 | S4 |
| TC-REC-02 | Unidad propia termina junto a neutrales visibles | Recluta 1; cupo −1 | P0 | S4 |
| TC-REC-03 | Reclutado | Marcha solo a Tinta con +2 de movimiento (A*); al llegar, Listo sin equipamiento | P0 | S4 |
| TC-REC-04 | Pueblo aliado con cupo 2 | Envía 1 comunero cada 5 turnos; al llegar a 0 deja de enviar | P0 | S4 |
| TC-REC-05 | Tomasa usa *Convocar* en un pueblo neutral | Recluta 2 del cupo; el pueblo pasa a Neutral aliado; recarga 3 | P0 | S4 |

### 4.17 IA realista (TC-AI)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-AI-01 | Guarnición sin rebeldes a la vista | Permanece en la zona de su pueblo | P0 | S4 |
| TC-AI-02 | Patrulla | Sigue su ruta del mapa en orden, de forma determinista | P0 | S4 |
| TC-AI-03 | Realista ve a un rebelde y sobrevive el turno | `alertLevel + 1` | P0 | S4 |
| TC-AI-04 | Rebelde fuera de la visión realista (o tras montaña) | La IA no reacciona a él (no hace trampa) | P0 | S4 |
| TC-AI-05 | Rebelde en rango | Ataca con el mismo `CombatResolver` que el jugador | P0 | S4 |
| TC-AI-06 | Pueblo realista con guarnición | Genera 1 unidad cada N = 8 turnos | P0 | S4 |
| TC-AI-07 | Pueblo con 3 unidades de refuerzo vivas | No genera más (tope) | P0 | S4 |
| TC-AI-08 | Los rebeldes toman el pueblo | Los refuerzos de ese pueblo se cortan | P0 | S4 |
| TC-AI-09 | Chinchero / Cusco | No generan refuerzos pasivos (solo Oropesa y Paruro, `03_Balance` §10.2) | P0 | S4 |
| TC-AI-10 | ≤ 2 realistas en la zona del Cusco | *Movilización*: 2 auxiliares de Chinchero; recarga 8; máx. 3 usos; cupo 6 | P0 | S4 |
| TC-AI-11 | Misma semilla y mismas órdenes | La IA hace exactamente lo mismo (orden por id) | P1 | S4 |
| TC-AI-12 | Cusco con 4 unidades + Pumacahua y una salida pendiente (`14` §15) | Ninguna unidad sale del Cusco; la salida se aplaza | P0 | S4 |
| TC-AI-13 | T6 y luego cada 5 turnos (`14` §15) | Sale un contingente de ≥ 2 hacia el neutral más cercano por costo (empate → id); nunca a Acos, a un aliado ni a un rebelde | P0 | S4 |
| TC-AI-14 | Contingente 2 turnos en la zona sin rebeldes / con un rebelde que entra | Pasa a Realista / el contador vuelve a 0 | P0 | S4 |
| TC-AI-15 | Pueblo alineado | 1 defensor; otro solo tras 5 turnos seguidos sin defensor | P0 | S4 |
| TC-AI-16 | Los rebeldes recuperan un pueblo alineado | Pasa a Rebelde, su cupo restante vuelve y deja de generar | P0 | S4 |
| TC-AI-17 | Columnas | Salen en T12 y T26 con 4; se aplazan si no hay 4 sin romper el mínimo; ninguna desde T40 | P0 | S4 |
| TC-AI-18 | Túpac Amaru visto hace ≤ 3 turnos / no visto o > 3 | La columna va a su última casilla vista / va a Tungasuca (no hace trampa) | P0 | S4 |
| TC-AI-19 | La columna pierde la mitad | Las restantes vuelven al pueblo realista más cercano | P1 | S4 |
| TC-AI-20 | Salida de una columna | `ai.rumor.column` en Z5a 1 turno después | P1 | S4 |
| TC-AI-21 | *Llamar a los pueblos* | Hasta 2 defensores de pueblos alineados; recarga 6 | P0 | S4 |
| TC-AI-22 | *Última defensa* realista | Solo desde T40 y con un rebelde en la zona de ciudad; 1 vez; todos los defensores alineados y los sobrantes marchan al Cusco | P0 | S4 |
| TC-AI-23 | *Última defensa* rebelde (Micaela) | Solo con un realista en Tinta o Tungasuca; 1 vez; cada aliado y pueblo de la base con cupo envía 1 comunero a Tinta | P0 | S4 |
| TC-AI-24 | `maxRealistUnits = 20` alcanzado | Ninguna fuente genera más | P0 | S4 |

### 4.18 Tomar el Cusco y finales (TC-END)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-END-01 | Vía A: Túpac Amaru en la Plaza de Armas, 1 realista en la zona, usa "Tomar la plaza" | Cusco tomado (vía A) | P0 | S5 |
| TC-END-02 | Vía A con 2 realistas en la zona, o Túpac fuera de la plaza | Habilidad rechazada con razón | P0 | S5 |
| TC-END-03 | Vía B: 0 realistas en la zona al final del turno del jugador, Túpac lejos | Cusco tomado (vía B) | P0 | S5 |
| TC-END-04 | Cusco tomado en T39 (L = 20) | **Final 2**, rótulo "Final alternativo (contrafactual)" | P0 | S5 |
| TC-END-05 | Cusco tomado en T40 y en T60 | **Final 3** en ambos casos | P0 | S5 |
| TC-END-06 | Llega T60 sin tomar el Cusco (y T45 con L = 15) | **Final 1**, rótulo "Final histórico" | P0 | S5 |
| TC-END-07 | El ejército queda por debajo de N unidades (config, ej. 3) en T25 | **Final 1** anticipado con variante "el ejército se disolvió", en el paso 5 de ese turno | P0 | S5 |
| TC-END-08 | Cualquier final | Exactamente uno; no existe pantalla de derrota; la partida no sigue | P0 | S5 |
| TC-END-09 | `EndingDefinition` sin cinemática / con cinemática / sin ilustración | Ilustración + texto / cinemática saltable con `Esc` y luego ilustración / el validador de assets lo rechaza | P0 | S5 |
| TC-END-10 | Pantalla de cierre | Celebra la partida (finales 2 y 3) y muestra "Lo que ocurrió" en 2 columnas | P0 | S5 |
| TC-END-11 | Estadísticas del cierre | Turnos, desertores, turnos sin víveres y unidades finales coinciden con `GameState` | P1 | S5 |

### 4.19 Control territorial (TC-CTRL)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-CTRL-01 | Inicio de partida | Cada pueblo con el control inicial del mapa (Rebelde / Realista / Neutral / Neutral aliado) | P0 | S4 |
| TC-CTRL-02 | Unidad rebelde en la zona de un pueblo realista sin realistas, fin del turno del jugador | Pasa a Rebelde; evento `ControlChanged` | P0 | S4 |
| TC-CTRL-03 | *Convocar* en un pueblo neutral | Pasa a Neutral aliado | P0 | S5 |
| TC-CTRL-04 | Borde de cada estado | Color, patrón y estandarte según `FactionDefinition` (DA-54); Cusco con borde doble, estrella y relleno índigo mientras sea realista | P0 | S4 |
| TC-CTRL-05 | Cambiar `FactionDefinition.color` | El borde cambia sin tocar código | P1 | S4 |
| TC-CTRL-06 | Captura en escala de grises / simulación de daltonismo | Los 5 estados se distinguen solo por patrón e icono | P0 | S4 |
| TC-CTRL-07 | Cambio de control | El borde se actualiza por evento en el mismo turno (sin sondeo en `Update()`) | P1 | S4 |

### 4.20 Objetivos (TC-OBJ) 🔶 DA-56
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-OBJ-01 | Cumplir el objetivo 2 antes del 1 | No cuenta hasta que el 1 esté completo, o cuenta según diseño (definir con DA-56) | P0 | S5 |
| TC-OBJ-02 | Completar objetivo | Se revela el siguiente + briefing | P0 | S5 |
| TC-OBJ-03 | Contador de posiciones | 0/3 → 3/3; no baja si la posición sale de la vista | P0 | S5 |
| TC-OBJ-04 | Repetir la acción que completa un objetivo | No se completa dos veces | P0 | S5 |

### 4.21 Presentación 3D y arte (TC-3D)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-3D-01 | Clic en el borde entre dos hex, sobre plano, colina y montaña, con varios zooms | Se selecciona el hex bajo el cursor (picking por planos de altura + redondeo cúbico) | P0 | S2 |
| TC-3D-02 | Unidad Ocupada (trabajo o fabricación) | Reproduce `work`; vuelve a `idle` al dejar el trabajo | P0 | S4 |
| TC-3D-03 | Unidad que se retira | Reproduce `retreat` y desaparece; **nunca** animación de muerte | P0 | S4 |
| TC-3D-04 | Enemigo o caballo en hex no visible | No se renderiza | P0 | S2 |
| TC-3D-05 | Mapa completo (~825 casillas), 30 unidades, zoom mínimo | ≥ 60 FPS en el PC de referencia (criterio de verdad); ≤ 300 k triángulos (`07` §5.2, decisión 25-10) (se repite en S5 con arte final); se repite con 40 unidades visibles (`14` §11 y §15) | P1 | S2 |
| TC-3D-06 | Captura en escala de grises y simulación de daltonismo | Se distinguen terrenos, relieves, bandos y equipamientos | P0 | S5 |
| TC-3D-07 | Cinemática de final | Se puede saltar con `Esc`; sin violencia explícita ni fuego en iglesias | P1 | S5 |
| TC-3D-08 | Caminos en el editor y en el juego | Centro + un rayo por conexión; 2 niveles distintos; se redibujan al cambiar una vecina | P0 | S2 |
| TC-3D-09 | Relieve en greybox | Colina y montaña con su altura; las unidades se apoyan sobre la casilla | P0 | S2 |
| TC-3D-10 | Reemplazar el hijo `Visual` de un prefab por otro modelo | Selección, movimiento y niebla siguen funcionando sin tocar código | P1 | S2 |
| TC-3D-11 | Niebla visual | Tres estados distinguibles (MaterialPropertyBlock, valores del asset); se actualizan solo las casillas que cambian; en **no explorado** no se ven detalles, árboles, recursos ni edificios menores, sí relieve, río, camino y asentamientos; al explorar aparecen oscurecidos; los ríos toman el estado más conocido de sus dos casillas, sin agua negra ni z-fighting (`07` §5.4) | P0 | S2 |
| TC-3D-12 | Dos casillas de plano vecinas; rejilla oculta y luego con `G` / previsualización de movimiento | Sin rejilla se ven como un terreno continuo (sin bisel ni costura); con `G` o al previsualizar aparece la rejilla siguiendo la altura de cada casilla | P1 | S2 |
| TC-3D-13 | `ReliefVisualSet` con 3 variantes de colina; mismo mapa cargado dos veces y en dos PCs | Cada casilla muestra la **misma** variante y rotación en cada carga; vecinas empalman sin costura en cualquier rotación; cambiar la lista a 1 elemento no requiere código | P1 | S2 |
| TC-3D-14 | Río recto, con codo de 120° y confluencia de 3 aristas en un vértice | Cada arista con río tiene **una** instancia (E/NE/NW por casilla), giro 90°/30°/−30°; codos y confluencias continuos, sin huecos ni arcos sueltos; el agua no queda bajo la orilla vecina (`RiverLayout` en EditMode + revisión visual) | P0 | S2 |
| TC-3D-15 | Río por colinas y montañas (tras ART-T20): aristas colina–colina, montaña–montaña, plano–montaña, con codo y confluencia | La franja se apoya en la faja plana: no se hunde ni flota en ninguna rotación ni variante; entre dos montañas se lee como quebrada | P1 | S5 |
| TC-3D-16 | Niebla por posición (ART-T21): río y laguna que cruzan casillas con estados distintos; mover y rotar la cámara; Frame Debugger | Sin costuras ni z-fighting en aristas y vértices; transición suave entre estados; los 3 estados desaturan de verdad; el terreno vuelve a agruparse en el SRP Batcher; TC-3D-05 sigue ≥ 60 FPS | P1 | S5 |
| TC-3D-17 | Ritmo de la animación al caminar: `Animator.speed` = `unitMoveSpeed` ÷ (`walkSpeed` × `unitVisualScale`) con tope 2,0; revisión visual a distintas velocidades | Parado: `Speed` = 0 y `Animator.speed` = 1; por debajo del tope no hay patinaje visible; en el tope se acepta un leve patinaje; los valores salen de datos | P1 | S3 |
| TC-3D-18 | Escena con el mapa final: casillas con edificio (Depósito, Herrería, chacra) y casillas de cultivo con y sin chacra | Cada edificio se ve en su casilla, mirando a +Z, sin props en anchor_decor; la chacra muestra la planta de su cultivo en anchor_crop; un cultivo sin chacra la muestra en anchor_decor · en no explorado, un edificio fuera de zona de asentamiento no se ve; uno dentro de zona sí · los edificios se ven igual que antes con buildingVisualScale aplicado por la vista | P0 | S3 |
| TC-3D-19 | Equipar y desequipar lanza, huaraca y mosquete; objeto sin _handProp | El prop aparece en la mano al equipar y desaparece al desequipar; sin _handProp no se muestra nada y no hay error · el arma guarda la misma proporción con la unidad con unitVisualScale 0,5 y con otro valor; cambiar unitVisualScale no exige retocar prefabs · el lazo aparece al hombro; las alforjas y las demás herramientas, en la mano (decisión del humano, 28-11) | P0 | S3 |
| TC-3D-20 | Unidad con cada profesión, sin profesión y al cambiar de profesión; tinte de bando presente | La ranura 2 toma el color de la profesión (adobe sin profesión) y cambia al cambiar de profesión; la ranura 1 conserva el tinte de bando; Z4 muestra el icono | P0 | S3 |
| TC-3D-21 | Unidades como grupo y corral del Establo con la misma semilla, a distintos FPS (#179) | Misma semilla → mismos puestos y recorridos, con independencia de los FPS (paso fijo de 1/30 s) | P1 | S3 |
| TC-3D-22 | Comunero como grupo con PV forzados en F9 (#179; el daño real llega con #58) | 100 % → 5 figuras, ≤ 40 % → 2, 1 PV → 1; las que sobran se retiran caminando y se encogen, sin caer ni morir | P1 | S3 |
| TC-3D-23 | Establo con N caballos guardados; montar uno y criar uno (#179) | N guardados → N figuras en el corral; al montar o criar se actualiza (N − 1, N + 1); un caballo del corral mide lo mismo en el mundo que uno suelto (decisión del humano, 30-11) | P1 | S3 |

### 4.22 Reglas duras e invariantes (TC-INV)
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-INV-01 | Cualquier acción sobre la zona del Cusco (combate, toma, depuración) | No la destruye ni arrasa (`IsDestructible == false`) | P0 | S2 |
| TC-INV-04 | Partida de 60 turnos con semilla fija y `CommandLog`, repetida | Mismo hash de `GameState` en cada turno | P0 | S5 |
| TC-INV-05 | `InvariantChecker` con estados corruptos a propósito (recurso negativo, dos trabajadores, caballo en dos lugares). **Repartido: #10: I2; #9: un trabajador por casilla; #34: caballo en un solo lugar** | Detecta y reporta cada violación con su ID (I1–I22) | P1 | S3 |

### 4.23 IDs retirados en v2.0
No se reutilizan. Si una prueba antigua los cita, se renombra al reemplazo.
| ID retirado | Motivo | Reemplazo |
|---|---|---|
| TC-ACT-01 | La chacra ya no tiene cooldown: es trabajo en bucle | TC-WORK-01 |
| TC-RES-02, TC-RES-03 | "Comida < 30 %" y "1 deserción por turno" sustituidos por raciones y abandono | TC-RAT-03, TC-RAT-04, TC-RAT-07 |
| TC-EVT-01 … TC-EVT-04 | Eventos T20/T32 de v1 sustituidos por el calendario | TC-TURN-06, TC-TURN-07, TC-TURN-09, TC-TURN-10 |
| TC-EVT-05 | Sin evento por comida baja en v2 | TC-RAT-07 |
| TC-EVT-06, TC-EVT-07 | Vigía y refuerzos en T32 sustituidos por detección, refuerzos pasivos y T50 | TC-AI-03, TC-AI-06, TC-TURN-12 |
| TC-EVT-08 | Explicar la causa | TC-TURN-13 |
| TC-COM-01 … TC-COM-04 | Módulo renombrado a combate v2 | TC-COMB-01 … TC-COMB-03, TC-COMB-14 |
| TC-INV-02, TC-INV-03 | Ya no hay derrota narrativa | TC-END-07 |

### 4.24 Casos por sprint
Los Issues de GitHub citan estos IDs. "S3/S4" = el caso se implementa en ese sprint; la regresión corre siempre. Plan de 5 sprints (P-03 §1): hitos **M1** 14 oct · **M2** 28 oct · **M3** 11 nov · **M4** 22 nov (congelamiento) · **M5** 30 nov. Los grupos TC-HIDE, TC-CMD y TC-CAM están en §4.25–§4.27.

| Sprint | Casos |
|---|---|
| **S2 — Mapa y movimiento** (2 – 14 oct) | TC-MAP-01 … TC-MAP-16 · TC-MOV-01 … TC-MOV-13, TC-MOV-15 · TC-VIS-01 … TC-VIS-06 · TC-FOG-01 … TC-FOG-06 · TC-TURN-01 … TC-TURN-08 · TC-BUS-01 … TC-BUS-03 · TC-UNIT-01, TC-UNIT-02, TC-UNIT-04 · TC-3D-01, TC-3D-04, TC-3D-05, TC-3D-08, TC-3D-09, TC-3D-10, TC-3D-11, TC-3D-12, TC-3D-13, TC-3D-14 · TC-INV-01 · TC-CMD-01 … TC-CMD-09 · TC-HUD-01 … TC-HUD-05 · TC-CAM-01 … TC-CAM-07 |
| **S3 — Economía y logística** (15 – 28 oct) | TC-MAP-17 … TC-MAP-21, TC-MAP-23, TC-MAP-24 · TC-MOV-16, TC-MOV-17 · TC-3D-17 … TC-3D-23 · TC-RES-01, TC-RES-04 … TC-RES-08 · TC-ACT-02 … TC-ACT-05, TC-ACT-07 · TC-WORK-01 … TC-WORK-14 · TC-PROD-01 … TC-PROD-05, TC-PROD-07, TC-PROD-08, TC-PROD-09 · TC-RAT-01 … TC-RAT-11 · TC-UNIT-03, TC-UNIT-05 · TC-BLD-01 · TC-HORSE-01 … TC-HORSE-09 · TC-ARR-01 … TC-ARR-07 · TC-INV-05 |
| **S4 — Combate, IA y reclutamiento** (29 oct – 11 nov) | TC-MOV-14 · TC-COMB-01 … TC-COMB-18 · TC-AI-01 … TC-AI-09, TC-AI-11 · TC-REC-01 … TC-REC-04, TC-ACT-06 · TC-CTRL-01, TC-CTRL-02, TC-CTRL-04 … TC-CTRL-07 · TC-HIDE-01 … TC-HIDE-15 · TC-LEAD-01 … TC-LEAD-12 · TC-REC-05 · TC-AI-10 · TC-AI-12 … TC-AI-24 · TC-3D-02, TC-3D-03 · TC-MAP-22 |
| **S5 — Campaña, finales y entrega** (12 – 30 nov) | TC-3D-15, TC-3D-16 · TC-TURN-09 … TC-TURN-14 · TC-END-01 … TC-END-11 · TC-CTRL-03 · TC-OBJ-01 … TC-OBJ-04 · TC-PROD-06 🟡 · TC-3D-06, TC-3D-07 · TC-INV-04 · SIM-01 … SIM-13 |

### 4.25 Ocultación (TC-HIDE) — P-03 §2, TDD §5.8
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-HIDE-01 | Comunero + Equipo de explorador / comunero sin él | Explorador: visión 5, +1 movimiento, ataque −1 y acción *Ocultarse* disponible (valores de datos) · sin equipo: *Ocultarse* no aparece | P0 | S4 |
| TC-HIDE-02 | Explorador con víveres (Desplegado con carga > 0 o Abastecido) activa *Ocultarse* antes y después de mover | Sin costo de movimiento; fuera de `VisibleUnits(Realist)` aunque su casilla sea Visible; no se puede atacar | P0 | S4 |
| TC-HIDE-03 | Explorador oculto se mueve / pide marcha forzada | Moverse: permitido y sigue oculto · marcha forzada: rechazada con razón | P1 | S4 |
| TC-HIDE-04 | Explorador oculto ataca en T | Revelado durante T (incluida la fase realista de T); en T+1 vuelve a ocultarse solo si cumple las condiciones | P0 | S4 |
| TC-HIDE-05 | Explorador oculto forrajea en T | Revelado solo en T (el realista lo ve en el paso 4); al inicio de T+1 vuelve a ocultarse **sin nueva orden** | P0 | S4 |
| TC-HIDE-06 | La carga del explorador oculto llega a 0 (Sin víveres) | Revelado; *Ocultarse* deshabilitada con razón mientras siga sin víveres (I22) | P0 | S4 |
| TC-HIDE-07 | Una unidad realista, durante **su** movimiento, pasa a 1 casilla del oculto (y el caso inverso: el rebelde oculto se mueve junto a un realista) | Revelado en ese mismo paso (re-evaluación tras cada casilla, ambos bandos); evento `UnitRevealed` con causa "adyacencia" | P0 | S4 |
| TC-HIDE-08 | Vigía realista a 2 y a 3 casillas de un oculto (sin línea bloqueada) | A 2: revelado · a 3: sigue oculto · con `vigiaHiddenDetectRange` cambiado en config, el resultado cambia sin tocar código 🔶 | P0 | S4 |
| TC-HIDE-09 | Rebelde en bosque visto por realista / realista en bosque visto por rebelde, a 2+ casillas y a 1 | A 2+: no visible para el enemigo (ambos bandos) · a 1: visible; el bosque sigue dando +1 defensa | P0 | S4 |
| TC-HIDE-10 | Unidad en bosque ataca **a distancia** en T (rebelde en el paso 2; realista en el paso 4) | Visible hasta el final del siguiente turno enemigo (`rangedAttackRevealTurns`): rebelde → toda la fase realista de T; realista → todo el paso 2 de T+1; después vuelve a ocultarse | P0 | S4 |
| TC-HIDE-11 | Ruta de la IA que entra en la casilla de un rebelde oculto | Se detiene en la casilla anterior (parada por emboscada), el rebelde queda revelado; mismo resultado en cada repetición con la misma semilla | P0 | S4 |
| TC-HIDE-12 | Ruta del jugador que entra en la casilla de un realista oculto en bosque | Misma parada en la casilla anterior y revelado; la previsualización no mostraba al enemigo (no filtra información) | P0 | S4 |
| TC-HIDE-13 | Rebelde oculto a 2 casillas de una guarnición; misma partida sin esa unidad | La IA no lo ataca, no sube la alerta ni cambia su ruta; **decisiones de la IA idénticas** en ambas partidas (I21) | P0 | S4 |
| TC-HIDE-14 | Momento de la re-evaluación | `Concealment` corre tras cada paso individual de cualquier unidad y al inicio del turno; publica `UnitRevealed` / `UnitConcealed` con causa | P1 | S4 |
| TC-HIDE-15 | Vista de la unidad oculta | Propia: semitransparente con icono de ojo cerrado · enemiga no vista: no se renderiza | P1 | S4 |

### 4.26 Panel de órdenes y clic derecho (TC-CMD) — P-03 §4, TDD §6.22
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-CMD-01 | Seleccionar una unidad | El panel muestra un botón por acción de `GetAvailableActions`, en su orden; las no válidas aparecen deshabilitadas con tooltip de su razón (clave de texto) | P0 | S2 |
| TC-CMD-02 | Unidad con movimiento 0 / unidad Ocupada o Retirada | *Mover* deshabilitado con razón / todas sus órdenes deshabilitadas con razón (I6) | P0 | S2 |
| TC-CMD-03 | Atajos de las **12 casillas fijas** (`1`–`9`, `0`, `-`, `=`) y de las 3 de líder (`F1`–`F3`) **(decisión 22-10)** | Cada atajo equivale a su botón y se lee de un `InputAction` (no de `KeyCode`); sobre una acción deshabilitada no ejecuta nada y muestra la razón. **Sin conflicto** con `WASD`, `Q`/`E`, `G`, `O`, `C`, `Tab`, `Espacio` ni `Esc`: ninguna de esas teclas dispara una orden. Las casillas reservadas (*Patrullar*, *Construir*) no se dibujan y su atajo no hace nada | P0 | S2 |
| TC-CMD-10 | **Abastecerse** (decisión 22-10): unidad a ≤ 1 casilla de un Depósito propio con carga < 8 / a > 1 casilla / ya usada ese turno | El slot de *Forrajear* pasa a *Abastecerse*; llena la carga hasta 8 **desde la reserva** y reinicia el abandono a 0 · fuera de rango, no aparece · segunda vez en el mismo turno, deshabilitado con razón; no consume movimiento ni termina el turno de la unidad | P0 | S3 |
| TC-CMD-11 | **Forrajear en la ciudad** (decisión 22-10): unidad en terreno Ciudad/pueblo o en zona de ciudad (Tinta, Cusco) | *Forrajear* deshabilitado con la razón «En la ciudad se come de la reserva»; fuera de la ciudad sigue valiendo la tabla de `03` §7.3 | P0 | S3 |
| TC-CMD-04 | Clic derecho en casilla libre alcanzable / inalcanzable | Alcanzable: el primer clic derecho previsualiza la ruta; el segundo, sobre la misma casilla, la ejecuta (ruta previsualizada = ejecutada) · inalcanzable: nada, con razón | P0 | S2 |
| TC-CMD-05 | Clic derecho sobre enemigo visible en rango / fuera de rango pero alcanzable / inalcanzable | *Atacar* · *Mover y atacar* con previsualización · nada, con razón | P0 | S2 |
| TC-CMD-06 | Clic derecho sobre edificio propio / caballo suelto ensillado | Interacción del edificio (su habilidad) / *Montar* | P1 | S2 |
| TC-CMD-07 | Clic derecho sobre una casilla con enemigo **no visto** | Se resuelve como *Mover* (no revela información); al ejecutar, parada por emboscada y la unidad queda con movimiento 0 | P0 | S2 |
| TC-CMD-08 | Botón y luego clic en el objetivo; `Esc` | Orden explícita sobre ese objetivo · `Esc` cancela el modo de objetivo sin cambiar el estado | P1 | S2 |
| TC-CMD-09 | Mismo estado y misma acción/objetivo evaluados por el panel, `DefaultActionResolver`, la IA y `CommandValidator` | Mismo `ValidationResult` (mismo Ok o misma razón) en los cuatro | P0 | S2 |

### 4.27 Cámara y picking (TC-CAM) — P-03 §3, TDD §6.20
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-CAM-01 | Cámara al iniciar la partida | Perspectiva, inclinación ~55° y FOV entre 30° y 35° (valores del asset de cámara) | P0 | S2 |
| TC-CAM-02 | Zoom al mínimo y al máximo; WASD / arrastre hasta los bordes | El zoom no pasa sus límites y la inclinación sigue la curva (más cerca = más baja); la cámara no sale del mapa | P0 | S2 |
| TC-CAM-03 | Q/E: un paso y seis pasos seguidos | Rota exactamente 60° por paso; tras 6 pasos vuelve a la orientación inicial sin deriva; WASD y picking siguen correctos | P1 | S2 |
| TC-CAM-04 | Clic en la cima (centro y borde) y en la pared visible de colinas y montañas, con varios zooms y rotaciones | Se selecciona la casilla cuya cima o pared está bajo el cursor (rayo contra la altura de cima por casilla) | P0 | S2 |
| TC-CAM-05 (fuera de #12) | Cambiar a proyección ortográfica (alternativa, comparación T-01) | Zoom, paneo y picking siguen funcionando sin tocar código | P2 | S2 |
| TC-CAM-06 (fuera de #12) | 🟡 Unidad tapada por una montaña | Se dibuja su silueta (URP *Render Objects*) | P2 | S2 |
| TC-CAM-07 | `Tab` con la cámara lejos de la unidad: una unidad en el centro del mapa y una en la esquina | `Tab` centra la cámara en la unidad; en una unidad de la esquina, el foco se detiene en el borde y no muestra más allá del mapa. Un clic sobre una unidad no mueve la cámara | P1 | S2 |

### 4.28 HUD (TC-HUD) — US-11, `13` §3, §4 y §7
| ID | Caso | Esperado | Prio | Sprint |
|---|---|---|---|---|
| TC-HUD-01 | Turno y fase (Z1): T1, T19, T20, T39, T40 y T60 con L = 20, y los límites de fase con L = 15 | Z1 muestra «Turno n / 60». La fase es `min(t ÷ L, fases − 1) + 1`: **T19 → fase 1, T20 → fase 2, T60 → fase 3**. Al pasar el cursor por el turno, el tooltip dice «Fase f: nombre · fecha» (p. ej. «Fase 2: Subir el valle · Fines de 1780»); al pulsarlo, el detalle muestra «Fase f · T n/60» y el próximo hito | P0 | S2 |
| TC-HUD-02 | Próximo hito del detalle de calendario: tras T0, T19, T20, T40, T50 y T60 (y con L = 15) | «Próximo hito: T20 (faltan n)» → T20, T40, T50, T60; con 1 turno restante, «falta 1» (variante `.one`); tras T60, «No quedan hitos». Los avisos (T16 y T18) no cuentan como hito | P0 | S2 |
| TC-HUD-03 | Z5a, mensajes: avisos e hitos de T0 a T20 (E-00, E-01a, E-01b, E-01) | El panel los lista del más reciente al más antiguo, con su clase (aviso o hito) y el punto de no leídos hasta abrirlo. De E-00 solo se muestra la clave base: **`E-00.carta` no aparece** (dato [B], `DA-10`). Un hito con variante o parámetros sin resolver se ve como `⟦clave⟧` o con el parámetro literal | P0 | S2 |
| TC-HUD-04 | El HUD se actualiza solo con eventos; Z1 de recursos | Turno, fase, próximo hito y movimiento restante cambian solo al llegar `TurnStarted`, un cambio de selección, `UnitMoved` o `VisibilityChanged`; un cambio de estado sin evento no los mueve. Las 5 etiquetas de recursos muestran `.short` (Com · Mad · Met · Pól · Tex), su tooltip el nombre completo, y la cifra es **«—»** mientras no exista la economía | P0 | S2 |
| TC-HUD-05 | Panel de la unidad seleccionada (Z4): unidad propia / enemigo visible / enemigo no visto / sin selección | Propia: nombre (`unit.<id>`), bando, PV, ataque, defensa, movimiento restante y total, alcance y visión. Enemigo visible: **solo estadísticas** (sin movimiento restante ni visión). Enemigo no visto: no se expone. Sin selección: «Selecciona una unidad» | P0 | S2 |

La lógica de estos casos se prueba con `dotnet test` (`CalendarPhaseTests`, `MessageLogTests`, `HudStateTests`); los textos, los tooltips, el «—» de los recursos y el punto de no leídos son prueba manual en Unity.

## 5. Pruebas de soft-lock y simulaciones (bots)

Cada simulación corre sobre el Dominio con semilla fija, ejecuta `InvariantChecker` tras cada paso, debe **terminar en un final** y **nunca colgarse** ni lanzar excepciones. Se corren con L = 20 y, donde se indica, con L = 15.

| ID | Estrategia | Resultado aceptable |
|---|---|---|
| SIM-01 | Pasiva: no mover ni actuar; terminar turnos | Final 1 en T60 (T45 con L = 15) o final anticipado antes; sin soft-lock; hitos disparados una vez cada uno |
| SIM-02 | Solo cosechar en Tinta, nunca explorar | Efecto de T20 aplicado (sin preparación); T40 retira 2 unidades; Final 1 en T60 |
| SIM-03 | Rush: equipar lo inicial y marchar por el camino real desde T1 | Llega al Cusco en 7–10 turnos; toma el Cusco (Final 2) o pierde unidades; resultado idéntico en cada repetición |
| SIM-04 | Hambre: desplegar a todos sin volver a abastecer | Sin víveres → abandono → retiradas → final anticipado (Final 1, variante disuelto) |
| SIM-05 | Gastar todo el metal en lanzas y toda la pólvora en mosquetes | Recursos en 0 sin negativos; la partida sigue (comida por trabajo) o termina en un final |
| SIM-06 | Reclutar hasta agotar cupos y quedarse en la ciudad | Reserva nunca negativa; unidades sin atender pasan a Sin víveres; Final 1 en T60 |
| SIM-07 | Ir solo por la puna | Llega tarde; refuerzos pasivos con su tope; sin cuelgues |
| SIM-08 | Asalto inmediato al Cusco en T1 con el ejército inicial | Posible pero costoso; si fracasa, la partida continúa o termina anticipadamente |
| SIM-09 | Dejar caballos sueltos junto a patrullas realistas | Capturas solo sin escolta; cada caballo en un solo lugar |
| SIM-10 | Tomar todos los pueblos realistas | Los refuerzos pasivos se cortan; *Movilización* se agota tras 3 usos; ninguna aparición infinita |
| SIM-11 | Repetición: grabar semilla + `CommandLog` de una partida completa y reproducirla | Hash de `GameState` idéntico en todos los turnos (I15) |
| SIM-12 | Esperar a T50 y asaltar con Avilés presente | Final 3 posible o Final 1 en T60; sin soft-lock |
| SIM-13 | SIM-01 con L = 15 | Hitos en T15, T30, T37, T45; Final 1 en T45 |

**Automatizar:** un `StrategyBot` por simulación que emite `ICommand`s; se ejecutan como pruebas NUnit (`[Category("Simulation")]`) fuera de la CI rápida o con pocas semillas dentro de ella.

## 6. Pruebas de balance
Ver `03_Balance` §12. Registrar en `03_Balance` §13 todo ajuste (incluidos `turnosPorFase`, tamaño del mapa y movimiento). Métricas por partida (salen de `GameStats` y del log):
- turnos totales y tiempo real; **turnos de marcha Tungasuca → Cusco**;
- comida mínima de la reserva, turnos sin víveres, unidades retiradas por abandono;
- unidades finales, vía de toma del Cusco (A/B) y final obtenido;
- turno en que se descubrieron 3 posiciones realistas (preparación de T20);
- refuerzos realistas generados y usos de *Movilización*.

## 7. Pruebas de UX y comprensión

| ID | Pregunta | Método |
|---|---|---|
| UX-01 | ¿El jugador sabe qué debe hacer ahora? | Observación + pregunta |
| UX-02 | ¿Entiende por qué ocurrió un hito (cartas de Micaela, retiradas de T40)? | Pregunta tras el hito |
| UX-03 | ¿Entiende costo y duración antes de confirmar ("Listo en N turnos", ciclo del trabajo)? | Observación |
| UX-04 | ¿Los avisos previos (T16, T18) son suficientes? | Registro de reacciones |
| UX-05 | ¿Distingue bandos y control territorial sin depender del color? | Simulación de daltonismo |
| UX-06 | ¿Entiende el estado de ración y el abandono de cada unidad? | Pregunta: "¿por qué se fue esa unidad?" |
| UX-07 | ¿Entiende que el Final 1 es el "Final histórico" y no una derrota? | Pregunta tras el cierre |
| UX-08 | ¿Descubre las dos formas de tomar el Cusco? | Observación + pregunta |

## 8. Registro de fallos (bugs)

### 8.1 Plantilla

```text
ID: BUG-###
Título:
Módulo:
Versión / build:
Severidad: Crítica | Alta | Media | Baja
Prioridad: P0 | P1 | P2
Pasos para reproducir:
Resultado esperado:
Resultado obtenido:
Evidencia (captura/log/semilla + CommandLog + turno/paso):
Estado: Nuevo | En análisis | En curso | En revisión | Cerrado | No reproducible
Asignado a:
Fecha:
```

> En el repositorio esta plantilla está disponible como *issue template* de GitHub (`.github/ISSUE_TEMPLATE/bug.md`).

### 8.2 Severidades

| Severidad | Definición | Ejemplo |
|---|---|---|
| **Crítica** | Bloquea la partida, corrompe el estado, viola una invariante o rompe el determinismo | Soft-lock; destruir el Cusco; dos finales; repetición con distinto resultado |
| **Alta** | Función principal incorrecta | Hito no se dispara; abandono no retira a 4 |
| **Media** | Función secundaria incorrecta | Razón de rechazo equivocada |
| **Baja** | Cosmético | Texto desalineado |

### 8.3 Tabla de seguimiento

| ID | Título | Sev. | Estado | Asignado | Fecha |
|---|---|---|---|---|---|
| BUG-001 | Caballos del corral sin `walk` y caminando hacia atrás (#179; ficha en `docs/bugs/BUG-001_caballos-corral-walk.md`) | Baja | Causa encontrada (el FBX no trae Walk ni Run); se corrige en #35 (decisión del humano, 30-11) | Design Master (FBX) + agente de código | 30-11 |

## 9. Playtests

**Cuándo:** Sprint 5 (12–30 nov), sobre la candidata M4 (22 nov).

**Protocolo:**
1. Jugadores objetivo: 5–8 personas de secundaria/edad similar; además 2–3 del equipo docente.
2. Sin explicaciones previas (excepto la Nota de los autores).
3. Observador anota dudas y bloqueos; el jugador "piensa en voz alta".
4. Cuestionario breve al terminar: claridad de objetivos, dificultad, duración, comprensión de hitos y del final.
5. Registrar: tiempo real, turnos, `turnosPorFase` usado, vía de toma del Cusco, final, semilla.
6. Alternar partidas con **L = 20** y **L = 15** para decidir el valor final.

**Metas de aceptación (a validar):**
- Turnos de marcha Tungasuca → Cusco: **7–10**.
- Duración media: **40–60 min con L = 20**; **30–45 min con L = 15**.
- ≥ 80 % entiende cuál es su objetivo activo.
- ≥ 70 % entiende por qué ocurrió el efecto de las cartas de Micaela (o por qué no ocurrió).
- ≥ 70 % entiende por qué una unidad se retiró (abandono).
- ≥ 70 % describe el Final 1 como "lo que ocurrió", no como "perdí".
- Al menos 2 decisiones significativas por turno en promedio (mover, producir, trabajar, abastecer).
- Ninguna partida termina en estado colgado.

## 10. Revisión histórica y de representación (checklist)

- [ ] Cada dato mostrado tiene marca [A] o está declarado [D] en la Nota de los autores.
- [ ] Ningún dato [B] aparece sin verificar (Lore §11): intimación de T0, armas de Tinta, fortificaciones del Cusco, pueblos realistas (`DA-57`).
- [ ] Cartas etiquetadas *"Texto adaptado por los autores"*.
- [ ] Ninguna cita textual sin fuente.
- [ ] Sin fecha exacta de nacimiento de Túpac Amaru II.
- [ ] Mando en Sangarará: no atribuido solo a Cabrera (si se menciona).
- [ ] Vocabulario prohibido ausente (Lore §9); las unidades **se retiran**, nunca "mueren".
- [ ] Sin representación de la ejecución ni de fuego en iglesias; la iglesia no participa en la logística de guerra (encargos en el Tambo).
- [ ] Sin metal de campanas en la economía.
- [ ] Indígenas realistas mostrados por curacazgo (auxiliares de Chinchero con Pumacahua).
- [ ] Tomasa Tito Condemayta presentada como cacica de Acos con fuerza propia, según Lore.
- [ ] Rótulos de finales: **"Final histórico"** (1) y **"Final alternativo (contrafactual)"** (2 y 3); pantalla "Lo que ocurrió".
- [ ] Fauna del mapa andina (ovejas, vacas, llamas/alpacas, vizcachas; sin liebres).
- [ ] Frutales (capulí y molle): ningún texto afirma fruta en dic–ene; se presenta como recolección, no como dato histórico (`05_Lore` §3.3).
- [ ] Colores de control sin "rojo malvado" (terracota/índigo, `07_Biblia_de_Arte`), con forma además de color.
- [ ] Cierre institucional presente.
- [ ] Topónimos correctos y con glosa; sin quechua decorativo.
- [ ] Mapa marcado como **"Mapa a escala libre"** / "esquema, no mapa histórico"; orden de pueblos por el Vilcanota verificado.
- [ ] Modelos y cinemáticas revisados según `07_Biblia_de_Arte` §8 (sin muertes, sin fuego en iglesias, auxiliares por curacazgo).

## 11. Evaluación educativa exploratoria 🔶 DA-13
Cuestionario breve **antes y después** de jugar (5–8 ítems) sobre: causas del alzamiento, papel de la logística (raciones, arrieros), quién era Micaela Bastidas, presencia indígena en el bando realista, por qué se levantó el cerco del Cusco. Comparar puntajes. **Es exploratoria, no concluyente** (muestra pequeña, sin grupo control). Declararlo así al reportarla.

## 12. Criterios de entrada y salida

| Fase | Entrada | Salida |
|---|---|---|
| Pruebas del sprint | Funcionalidad implementada + pruebas escritas con su ID | Todas las P0 del sprint (§4.24) pasan; sin bugs Críticos abiertos |
| M1 (`v0.1.0`) — 14 oct | Casos S2 | P0 de S2 en verde; TC-MAP-14 dentro de 7–10 turnos o ajuste registrado |
| M2 (`v0.2.0`) — 28 oct | Casos S3 | P0 de S3 en verde; `InvariantChecker` sin violaciones en 60 turnos pasivos |
| M3 (`v0.3.0`) — 11 nov | Casos S4 | P0 de S4 en verde (incl. TC-HIDE); la IA no viola I21 en 60 turnos |
| Candidata a entrega (M4 `v0.9.0`) — 22 nov, congelamiento | Todo el Núcleo | Sin Críticos/Altos abiertos; SIM-01 … SIM-13 OK; primera ronda de playtests hecha; checklist histórico completo |
| Entrega (M5 `v1.0.0`) — 30 nov | Correcciones de M4 | Sin Críticos/Altos; evaluación educativa y playtests (S5, 12–30 nov) registrados |

## 13. Regresión
Toda corrección de un bug Crítico/Alto agrega un caso automático (con la semilla y el `CommandLog` que lo reproducen). Las pruebas del Dominio corren en cada PR (`domain-tests`); las EditMode con Unity, antes de cada merge a `develop`.

## 14. Métricas de calidad
Cobertura de reglas del Dominio (objetivo ≥ 80 %); bugs abiertos por severidad; P0 aprobadas por sprint (%); simulaciones que terminan en final (100 %); tasa de partidas completadas en playtest; duración media por valor de L.

## 15. Decisiones abiertas
`DA-13` (evaluación educativa) · `DA-14` (revisión externa) · `DA-18` (cancelar sin reembolso, TC-PROD-07) · `DA-56` (objetivos v2; política de objetivos fuera de orden, TC-OBJ-01) · `DA-57` (pueblos realistas y guarniciones) · `DA-58` (valores de combate, TC-COMB-01). `DA-04` (calibración de eventos) queda cerrada: hitos en fracciones de fase.
