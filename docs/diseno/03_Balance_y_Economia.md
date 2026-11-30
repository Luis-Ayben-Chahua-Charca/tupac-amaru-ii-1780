# 03 — Balance y Economía
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.1 · **Estado:** 🟡 valores iniciales [D], sin probar en playtest · **Fecha:** 30-09-2026
v2.0: integra P-01 y P-02 (calendario de 60 turnos, unidad por equipamiento, 5 recursos, trabajo en bucle, combate v2, refuerzos realistas).
v2.1 (30-09-2026): integra P-03 (equipo de explorador, ocultación y bosque que oculta; nuevo plazo).

> **Este archivo es la fuente única de verdad de los números.** El GDD, el LDD, el TDD y el plan de QA citan "`03_Balance` §x" en vez de repetir tablas.
> Marcas: **[A]** documentado · **[B]** discutido/verificar · **[C]** conjetura · **[D]** decisión de diseño. Todo valor numérico es **[D] a balancear** salvo que diga otra cosa.
> Alcance: 🟢 **Núcleo** (entrega) · 🟡 **Extensión** (solo si M3 se cumple el 11 nov) · 🔵 **Futuro** (después del curso).

---

## 1. Principio: todo valor es un dato
Ningún número de este documento va en el código. Cada uno vive en **un solo campo** de un asset editable en el Inspector; el Dominio (C# puro) lo recibe por parámetro. En las pruebas, cada valor cita su origen (`// 03_Balance §6`).

| Asset (ScriptableObject) | Qué guarda | Ejemplo |
|---|---|---|
| `GameBalanceConfig` (único) | Reglas globales: calendario, raciones, abandono, combate, arriero, refuerzos | `GameBalanceConfig.rationCapacity = 8` |
| `UnitDefinition` | Estadísticas base (comunero, tipos realistas) | `UnitDefinition[comunero].hp = 10` |
| `EquipmentDefinition` | Armas, herramientas, alforjas; montura/animal (`slot = Mount`) | `EquipmentDefinition[lanza].attackBonus = 2` |
| `ProfessionDefinition` | Bonus de profesión | `ProfessionDefinition[agricultor].yieldMultiplier = 1.5` |
| `LeaderDefinition` | Estadísticas y habilidades de líderes | `LeaderDefinition[aviles].cityAttackAura = 3` |
| `TerrainDefinition` · `ReliefDefinition` · `CoverDefinition` | Capas de la casilla: movimiento, forrajeo, defensa, visión | `ReliefDefinition[colina].moveCostAdd = 1` |
| `BuildingDefinition` | Ciclos, rendimientos, costos, ranuras | `BuildingDefinition[chacra].cycleTurns = 3` |
| `ResourceDefinition` | Nombre, icono, tope | `ResourceDefinition[comida].cap = 100` |
| `MapDefinition` | Tamaño, casillas, pueblos y cupos, guarniciones, puntos de aparición | `MapDefinition.towns[acos].quota = 3` |

Cambiar un valor = editar un campo; sin recompilar. 🔵 Futuro: exportar/importar a CSV.

## 2. Escala y topes
| Concepto | Valor | Dónde | Marca |
|---|---:|---|---|
| Personas por unidad | ≈ 1 000 | (convención de diseño) | [D] |
| Rebeldes en el cerco | ~30 000 (Campbell) | — | [A] |
| Defensores del Cusco | ~3 000 + 1 300 de Lima + 7 000–9 000 auxiliares de Paruro | — | [A] |
| Tope de unidades rebeldes (sin contar líderes) | 16 | `GameBalanceConfig.maxRebelUnits` | [D] |
| Tamaño del mapa | 33 × 25 (825 casillas; decisión 04-11) | `MapDefinition.width/height` | [D] |
| Distancia Tungasuca → Cusco por camino real | 20+ casillas; objetivo 7–10 turnos de marcha | `MapDefinition`; medido 04-11: **9 turnos** con movimiento 3, camino real 0,75 (costo 23,5; 15 turnos con movimiento 2) | [D] |

La desproporción histórica (gran número, inferior en armas y formación) se expresa en **estadísticas y logística**, no en cantidad literal.

## 3. Calendario (DA-01, DA-04 cerradas)
Los hitos se expresan en **fracciones de fase** (`L = turnsPerPhase`); al cambiar L se mueven solos. Redondeo: **hacia abajo** (`floor`).

| Parámetro | Valor | Dónde |
|---|---:|---|
| Turnos por fase (L) | **20** (probar **15**) | `GameBalanceConfig.turnsPerPhase` |
| Fases | 3 (→ 60 turnos; con L = 15, 45) | `GameBalanceConfig.phaseCount` |
| Duración objetivo | 40–60 min (L = 20) · 30–45 min (L = 15) | medir en playtest |

| Hito | Fracción | T (L=20) | T (L=15) | Efecto [D] | Campos |
|---|---:|---:|---:|---|---|
| Intimación al Cusco | 0 | T0 | T0 | Solo texto | — |
| Avisos (rumores de deserción) | 0,8 · 0,9 | T16 · T18 | T12 · T13 | Aviso en HUD y carta breve | `t20WarningFractions = [0.8, 0.9]` |
| **Cartas de Micaela** | 1 | T20 | T15 | Llega siempre. **Efecto solo si** hay **< 3** posiciones realistas descubiertas: **+2 abandono** a todas las unidades desplegadas y **−1 cupo** en **2 pueblos** (los 2 con cupo > 0 más alejados de Tinta) | `t20PrepPositionsRequired = 3` · `t20DesertionPenalty = 2` · `t20QuotaPenalty = 1` · `t20QuotaTownsAffected = 2` |
| **Más tropas se van + rumores** | 2 | T40 | T30 | Si el Cusco no fue tomado: se retiran las **2** unidades con más abandono (empate: la más alejada de Tinta) y aparece el aviso de refuerzos de Lima | `t40RetireCount = 2` |
| **Llega Avilés** | 2,5 | T50 | T37 | Avilés + tropa regular aparecen en el Cusco (§10.4) | `avilesArrivalFraction = 2.5` |
| **Fin del calendario** | 3 | T60 | T45 | Cusco no tomado → **Final 1** | — |

**Finales por turno de toma del Cusco** (condiciones en `01_GDD`): antes de 2·L → Final 2; entre 2·L y 3·L → Final 3 (DA-39).

**Final anticipado (DA-41):** si al final de un turno quedan **< 3** unidades rebeldes no líderes en el mapa (sin contar reclutados en marcha), la partida salta al Final 1 con la variante "el ejército se disolvió". `GameBalanceConfig.earlyEndMinUnits = 3`.

## 4. Unidades v2 por equipamiento (propuesta 🔶 DA-58)
`Unidad = Comunero (UnitDefinition) + Equipamiento (1) + Montura/animal (0–1) + Profesión (0–1) + Talento (0–1 🟡)`.
Estadística final = base + suma de modificadores. Todos **[D] a balancear**.

### 4.1 Comunero base (`UnitDefinition[comunero]`)
| PV (`hp`) | Ataque (`attack`) | Defensa (`defense`) | Movimiento (`movement`) | Visión (`vision`) | Rango |
|---:|---:|---:|---:|---:|---:|
| 10 | 3 | 1 | 3 | 2 | 1 |
El ataque base 3 representa piedras, garrotes y armas improvisadas **[A: armamento rebelde]**.

### 4.2 Equipamiento (`EquipmentDefinition`, 1 ranura)
| Equipamiento | Ataque | Defensa | Rango | Trabajo / regla | Nivel |
|---|---:|---:|---:|---|---|
| Sin equipamiento | +0 | +0 | 1 | Puede cazar vizcachas, recolectar frutos y forrajear | 🟢 |
| Taclla | +0 | +0 | 1 | Chacra (Agricultor) | 🟢 |
| Lazo | +0 | +0 | 1 | Corral / rebaño (Pastor) | 🟢 |
| Martillo | +1 | +0 | 1 | Fabricar en Herrería; desmantelar Casa del corregidor | 🟢 |
| Pico | +1 | +0 | 1 | Desmantelar Casa del corregidor; construir (Constructor 🟡) | 🟢 / 🟡 |
| Hacha | +1 | +0 | 1 | Talar bosque | 🟢 |
| **Lanza** | **+2** | +0 | 1 | Infantería; **+1 defensa contra jinetes** (`antiCavalryDefense = 1`) | 🟢 |
| **Huaraca** | +0 | +0 | **2** | Arma rebelde por excelencia **[A]**; daño bajo a distancia | 🟢 |
| **Mosquete** | **+3** | +0 | **2** | Rebelde: dispara y queda *Recargando* 1 turno (dispara 1 de cada 2) — `musketReloadTurns = 1`; no consume pólvora al disparar (la pólvora se gasta al fabricar, DA-02) | 🟢 |
| Alforjas (+ animal de carga) | −2 | +0 | 1 | Forma **Arriero** (§7.6): movimiento fijo 5, carga 20 | 🟢 |
| **Equipo de explorador** (manta oscura, soga, morral) | **−1** | +0 | 1 | Forma **Explorador** (P-03, DA-59): **visión 5** (fija la base; relieve y montura suman), **+1 movimiento**, habilidad **Ocultarse** (§6.4) — `EquipmentDefinition[explorador].vision = 5`, `.moveBonus = 1`, `.canHide = true` | 🟢 |
Campos: `EquipmentDefinition.attackBonus`, `.defenseBonus`, `.range`, `.workType`, `.cost`, `.craftTurns`, `.craftBuilding`.

**Ataque a distancia:** quien ataca a rango 2 **no recibe contraataque** salvo que el defensor también tenga rango ≥ 2. Equipar/desequipar: en el Depósito o a 1 casilla (`GameBalanceConfig.equipRange = 1`).
Equipar o desequipar no gasta movimiento ni termina el turno de la unidad; 1 cambio por unidad y por turno (`GameBalanceConfig.equipChangesPerTurn = 1`; cambiar un objeto por otro cuenta como 1). Una unidad Ocupada no puede equipar: primero deja el trabajo (decisión del humano, 26-11).

### 4.3 Monturas y animales (`EquipmentDefinition`, `slot = Mount`)
| Montura | Movimiento | Visión | Combate | Notas |
|---|---:|---:|---|---|
| **Caballo ensillado** | +2 | +1 | **Carga:** +2 ataque si se movió ≥ 2 casillas antes de atacar; la Carga cuenta solo las casillas hechas a caballo (decisión del humano, 29-11); −1 defensa en bosque | `mountMoveBonus = 2`, `mountVisionBonus = 1`, `chargeBonus = 2`, `chargeMinTiles = 2`, `cavalryForestDefensePenalty = 1` |
| Animal de carga (burro/mula, estético) | — | — | — | Requisito del Arriero; se suelta y reasigna como el caballo |
| Caballo en vez de mula para el Arriero | Arriero mov. 6 | — | — | 🟡 `arrieroHorseMovement = 6` |
Montar consume el movimiento restante del turno y deja `mountMoveBonus` (2) para el resto del turno, para alcanzar un caballo y huir (decisión del humano, 29-11); exige movimiento > 0 y no se desmonta en el turno en que se montó (decisión del humano, 29-11). Los caballos **no consumen raciones**.

### 4.4 Profesiones (`ProfessionDefinition`, fijas en el Núcleo)
| Profesión | Herramienta | Bonus [D] |
|---|---|---|
| Agricultor | Taclla | ×1,5 cosecha y forrajeo en chacra (también si va armado) — `yieldMultiplier = 1.5` |
| Pastor | Lazo | ×1,5 en corrales y rebaños; sin bonus extra con el equipo de explorador (el explorador es el equipo, §4.2; se evita apilar movimiento). La visión 5 ya no va con el lazo |
| Artesano | Martillo | −1 turno al fabricar (mín. 1) — `craftTurnReduction = 1` |
| Constructor 🟡 | Pico | −1 turno al construir y al desmantelar (mín. 1) — `buildTurnReduction = 1` |
| *Formación militar* | — | **Solo realistas:** +1 ataque, +1 defensa, **sin recarga** de mosquete — `attackBonus = 1`, `defenseBonus = 1`, `ignoresReload = true` |
🟡 Profesión por experiencia: tras **5** turnos acumulados en el mismo trabajo (`professionXpTurns = 5`). 🟡 Talentos (Puntería, Buena vista): valores por definir.

### 4.5 Ejemplos de unidades rebeldes (cálculo)
| Unidad | PV | Atq | Def | Mov | Vis | Rango |
|---|---:|---:|---:|---:|---:|---:|
| Lancero | 10 | 5 | 1 | 3 | 2 | 1 |
| Hondero | 10 | 3 | 1 | 3 | 2 | 2 |
| Mosquetero (rebelde) | 10 | 6 | 1 | 3 | 2 | 2 (recarga) |
| Jinete (lanza + caballo) | 10 | 5 (+2 carga) | 1 | 5 | 3 | 1 |
| Explorador (equipo de explorador) | 10 | 2 | 1 | 4 | 5 | 1 (Ocultarse) |
| Explorador a caballo | 10 | 2 | 1 | 6 | 6 | 1 (Ocultarse) |
| Arriero | 10 | 1 | 1 | 5 | 2 | 1 |

### 4.6 Tipos realistas (`UnitDefinition`, IA; no cambian de equipamiento)
Misma base que el comunero (PV 10, Atq 3, Def 1, Mov 3, Vis 2) + equipamiento + *Formación militar* donde se indica.

| Tipo | Composición | PV | Atq | Def | Mov | Vis | Rango | Notas |
|---|---|---:|---:|---:|---:|---:|---:|---|
| Soldado de línea | base + mosquete + Formación | 10 | 7 | 2 | 3 | 2 | 2 | Sin recarga |
| Dragón (caballería) | base + sable (=lanza, +2) + caballo + Formación | 10 | 6 (+2 carga) | 2 | 5 | 3 | 1 | Patrulla; prioriza **detectar y avisar**; puede capturar caballos |
| Auxiliar indígena de lanza | base + lanza (sin Formación) | 10 | 5 | 1 | 3 | 2 | 1 | Identificado por curacazgo (Chinchero, Paruro, Oropesa); **puna a costo 1** (conoce el terreno) |
| Milicia del Cusco | base, sin equipamiento | 9 | 3 | 1 | 3 | 2 | 1 | Defiende la ciudad (de v1) |
| Vigía | especial | 4 | 0 | 0 | 0 | 4 | — | Estático; si ve una unidad rebelde y sobrevive al turno → alerta (de v1). Detecta ocultos a **2** casillas (§6.4, 🔶 DA-59) |
| Tropa regular de Lima (con Avilés) | soldado de línea veterano | 12 | 7 | 3 | 3 | 2 | 2 | +2 PV y +1 Def por veteranía (`veteranHpBonus = 2`, `veteranDefenseBonus = 1`) |

## 5. Líderes (`LeaderDefinition`)
Reglas comunes: unidades únicas, no cuentan en el tope; las auras se evalúan **al inicio del turno** y valen todo el turno. A 0 PV **se retiran** a Tinta (rebeldes) o al Cusco (realistas) y **vuelven en 3 turnos** (`GameBalanceConfig.leaderReturnTurns = 3`). Pueden montar (+2 mov, +1 vis).

| Líder | PV | Atq | Def | Mov | Vis | Habilidades [D] |
|---|---:|---:|---:|---:|---:|---|
| **Túpac Amaru II** | 12 | 4 | 2 | 3 | 3 | **A pie — Defensor acérrimo:** +1 ataque y +1 defensa a unidades a ≤ 1 (`footAuraAttack = 1`, `footAuraDefense = 1`, `footAuraRange = 1`). **A caballo — Líder carismático:** +1 movimiento a unidades a ≤ 2 (`mountedAuraMove = 1`, `mountedAuraRange = 2`). **Tomar la plaza** (vía A, DA-38): en la Plaza de Armas con < 2 realistas en la zona de ciudad (`plazaMaxRealists = 1`) |
| **Micaela Bastidas** | 10 | 2 | 1 | 3 | 3 | Un modo a la vez, alcance **2** (`modeRange = 2`); cambiar de modo consume su acción. **Maestra logística:** −1 turno en herrería, obraje y casa del corregidor (mín. 1); `logisticsCraftTurnReduction = 1`; en S3 el aura se simula. **Maestra de la recolección:** +1 Comida por ciclo en chacras y corrales; se suma después del bono de profesión (decisión del humano, 26-11). **Maestra de suministros:** unidades militares consumen **0,5** (como en la ciudad) y su abandono **no sube** y vuelve a 0 cada turno que la unidad empieza en su aura (03 §7.2) |
| **Tomasa Tito Condemayta** 🟢 | 10 | 3 | 1 | **5** | **4** | **Convocar** en un pueblo neutral: recluta **2** comuneros de su cupo y lo vuelve **aliado**; recarga **3** turnos (`convokeCount = 2`, `convokeCooldown = 3`). Posición inicial: Acos (`02_LDD`) |
| **Mateo Pumacahua** (IA) | 12 | 5 | 2 | 3 | 3 | **Movilización:** si hay **≤ 2** realistas en la zona de ciudad del Cusco, aparecen **2** auxiliares de Chinchero; recarga **8**; **máx. 3 usos** (`mobilizeCount = 2`, `mobilizeTrigger = 2`, `mobilizeCooldown = 8`, `mobilizeMaxUses = 3`). **Lealtad a la corona:** +1 defensa a realistas en la zona de ciudad (`cityDefenseAura = 1`) |
| **Gabriel de Avilés** (IA) | 12 | 6 | 3 | 3 | 3 | **Comandante del ejército realista:** +3 ataque a realistas en la zona de ciudad (`cityAttackAura = 3`; probar +5). Llega en 2,5·L |

## 6. Movimiento, terreno y visión
### 6.1 Costo por capa
Costo de entrar = **terreno base** (si el relieve es plano) + **relieve** + **cobertura**, luego se aplica el **camino**. Mínimo **0,5**. Después se suma el **cruce de arista con río** si corresponde (tabla de ríos más abajo).

| Terreno base (`TerrainDefinition.moveCost`) | Costo | Forrajeo trabajador / armado | Nota |
|---|---:|---:|---|
| Valle | 1 | +1 / +0,5 | Admite chacra |
| Pradera / pajonal | 1 | +1 / +0,5 | |
| Puna | 2 | +0,5 / +0,25 | Auxiliares realistas: 1 |
| Ciudad / pueblo | 1 | — (se abastece) | |
| Laguna | **intransitable** | — | |

| Río (en la arista, no es terreno; decisión 07-10) | Efecto | Campo |
|---|---|---|
| Cruzar una arista con río | **+1** al costo de entrar en la casilla vecina [D] | `riverCrossCost = 1` |
| …si el **camino real** cruza esa arista (puente o vado) | **sin recargo** | — |
| Atacar a través de la arista (solo entre casillas **adyacentes**; a distancia ≥ 2 no aplica) | −2 al atacante (§9) | `riverAttackPenalty = 2` |
| Visión | el río **no** la bloquea | — |

| Relieve (`ReliefDefinition`) | Movimiento | Defensa | Visión |
|---|---|---:|---|
| Plano | según terreno | 0 | normal |
| Colina | **+1** | +1 | **+1** |
| Montaña | **3 fijo** (reemplaza al terreno) | +2 | **+2 y ve por encima**; bloquea la visión de quien está más abajo |

| Cobertura (`CoverDefinition`) | Movimiento | Defensa | Otro |
|---|---:|---:|---|
| Bosque | +1 | +1 | Madera: stock **30** por casilla (`defaultWoodStock = 30`); al agotarse el bosque sigue (cobertura y defensa). **Oculta** a las unidades de cualquier bando que estén en él (§6.4) — `CoverDefinition[bosque].concealsUnits = true`. 🟡 Regeneración +1 cada 5 turnos |

| Camino (`GameBalanceConfig`) | Efecto |
|---|---|
| Camino real | costo × 0,75 (`royalRoadFactor = 0.75` [D], decisión 04-11; en datos como porcentaje entero 75, `Fixed4.ScalePercent`, redondeo hacia abajo al cuarto) |
| Sendero | costo × 0,75 (`trailFactor = 0.75`) |
| Mínimo por casilla | 0,5 (`minMoveCost = 0.5`) |

> 🔶 **Tiempo de marcha (a decidir en la prueba de recorrido del Sprint 2, `02_LDD` §6.3, TC-MAP-14).** Con estos valores, un comunero a pie (movimiento 3) por camino real en valle paga 0,5 por casilla → **~6 casillas por turno** → con 20+ casillas llega de Tungasuca al Cusco en **~4 turnos**, por debajo del objetivo de **7–10** (§2). No se cambian los valores aquí; la prueba en greybox decide entre estas perillas (una o combinadas):
> 1. **Movimiento base 2** (`UnitDefinition[comunero].movement`): ~4 casillas/turno.
> 2. **Bono de camino menor:** −25 % en lugar de −50 % (`royalRoadFactor = 0.75`), o −50 % **solo** en el camino real y sin bono en senderos (`trailFactor = 1`). **✅ Elegida (decisión 04-11):** `royalRoadFactor = 0.75` con movimiento 3; `trailFactor = 1` queda en reserva.
> 3. **Más casillas** en el corredor (`MapDefinition.width/height`, distancia Tungasuca → Cusco): con 6 casillas/turno harían falta ~42–60; con 4 casillas/turno, ~28–40.
> Objetivo: **7–10 turnos** para el comunero a pie por camino real. El resultado va al registro (§13).

### 6.2 Reglas de movimiento
| Regla | Valor | Campo |
|---|---|---|
| Marcha forzada | cuesta **2 raciones** de la carga → **+50 %** de movimiento ese turno (redondeo abajo). 1 vez por turno y con carga ≥ 2, también después de moverse: el +50 % se suma a lo que le queda (decisión del humano, 28-11, que reemplaza «solo antes de moverse»); si la carga queda en 0, el +50 % vale ese turno y la unidad termina Sin víveres. El límite de Sin víveres (1 casilla) se aplica solo si la unidad ya lo estaba al empezar el turno; no se recalcula a mitad de turno salvo al abastecerse (decisión del humano, 28-11) | `forcedMarchCost = 2`, `forcedMarchBonus = 0.5` |
| Sin víveres | **1 casilla** por turno, cualquiera sea su costo (si es transitable) | `starvingMoveTiles = 1` |
| Movimiento mínimo | con el movimiento completo puede entrar a 1 casilla vecina transitable aunque cueste más; gasta todo (decisión 22-10) | `minOneTileMove = true` |
| Reclutados en marcha | **+2** de movimiento hacia Tinta (IA) | `recruitMarchBonus = 2` |
| Reata del Arriero | −1 movimiento | `reataMovePenalty = 1` |
| Ocupado (trabajo en bucle) | no se mueve ni combate | — |

### 6.3 Visión
Visión base de la unidad + relieve (colina +1, montaña +2). Línea hexagonal: se bloquea si una casilla intermedia es montaña y el observador no está en montaña. La niebla se revela al inicio y tras cada movimiento. Cada bando tiene **su propio** mapa de visibilidad (la IA realista solo conoce lo que ve su bando); después de la visión se aplica la ocultación (§6.4).

### 6.4 Ocultación (DA-59, P-03) 🟢
Filtro que se evalúa **después** de la visión: una unidad oculta dentro del radio de visión enemigo **no se ve**, no se puede atacar y la IA no la conoce.

| Regla | Valor [D] | Campo |
|---|---|---|
| Quién puede *Ocultarse* | Unidad con equipo de explorador; acción sin costo de movimiento, antes o después de mover | `EquipmentDefinition[explorador].canHide = true` |
| Condición para seguir oculto | víveres en su carga (*Desplegado* con carga > 0, o *Abastecido*); *Sin víveres* → se revela y no puede ocultarse | — |
| Moverse oculto | permitido; **sin marcha forzada** | — |
| Bosque | toda unidad (ambos bandos) en una casilla con bosque está oculta, sin activar nada | `CoverDefinition[bosque].concealsUnits = true` |
| Revelación por cercanía | unidad enemiga a ≤ **1** casilla, en cualquier momento del turno de cualquier bando | `GameBalanceConfig.revealAdjacentRange = 1` |
| Revelación por ataque | al atacar; en bosque, tras un ataque a distancia queda visible hasta el final del **siguiente turno enemigo** | `GameBalanceConfig.rangedAttackRevealTurns = 1` |
| Revelación por forrajeo (explorador) | solo ese turno; vuelve a ocultarse solo al turno siguiente si cumple la condición | — |
| Vigía realista 🔶 | detecta ocultos a ≤ **2** casillas (probar con y sin: 0 = desactivado) | `GameBalanceConfig.vigiaHiddenDetectRange = 2` |
| 🟡 Emboscada (Extensión) | +1 ataque al atacar desde oculto | `GameBalanceConfig.ambushAttackBonus = 1` |

## 7. Raciones, abandono y recursos
### 7.1 Raciones (DA-21)
1 ración = 1 Comida de la reserva.

| Parámetro | Valor | Campo |
|---|---:|---|
| Carga máxima por unidad | **8** | `rationCapacity` |
| Consumo *Abastecido* (zona de ciudad o *Maestra de suministros*), de la **reserva** | **0,5**/turno | `suppliedConsumption` |
| Consumo *Desplegado*, de **su carga** | **1**/turno | `deployedConsumption` |
| Recarga en el Depósito | a ≤ 1 casilla, hasta 8, de la reserva. **Es la acción *Abastecerse* de la unidad (decisión 22-10):** sin costo de movimiento, **1 vez por turno**, no termina el turno de la unidad; reinicia el abandono (§7.2) | `resupplyRange = 1` |

### 7.2 Abandono
| Regla | Valor | Campo |
|---|---|---|
| Sube | **+1** por turno terminado **sin víveres** o **forrajeando** | `desertionPerTurn = 1` |
| No sube | mientras come de la carga que dio el mando | — |
| Se reinicia a 0 | solo al recibir raciones del mando (Depósito, Arriero *Repartir*, Micaela) | — |
| Límite | a **4** la unidad **se retira** a su pueblo y ese pueblo pierde **1 cupo** permanente | `desertionLimit = 4`, `retiredQuotaLoss = 1` |

### 7.3 Forrajeo (sin moverse; valores en `TerrainDefinition.forageWorker` y `BuildingDefinition.forageWorker` (chacra, corral); armado = × `armedForageFactor`)
| Casilla | Trabajador (taclla/lazo) | Armado (×0,5) |
|---|---:|---:|
| Chacra (sin cooldown) | +3 (Agricultor +4,5) | +1,5 |
| Corral | +3 (Pastor +4,5) (decisión del humano, 28-11) | +1,5 |
| Valle / pradera | +1 | +0,5 |
| Bosque | +1 | +0,5 |
| Puna | +0,5 | +0,25 |
| **Montaña** (relieve) | **0** | **0** |
| Laguna | intransitable | — |
Forrajear **siempre** suma +1 al abandono. `armedForageFactor = 0.5`.

**Dónde no se forrajea (decisión 22-10):** **no se forrajea en terreno Ciudad/pueblo ni dentro de una zona de ciudad (Tinta, Cusco)**: ahí la unidad está *Abastecida* y come de la reserva (la tabla de §6.1 ya da «—» a Ciudad/pueblo). La orden *Forrajear* queda **deshabilitada con la razón «En la ciudad se come de la reserva»** (`01` §18.7).

### 7.4 Reserva inicial (Tinta) y topes
| Comida | Madera | Metal | Pólvora | Textiles |
|---:|---:|---:|---:|---:|
| 40 | 10 | 6 | 12 | 6 |
Campo: `GameBalanceConfig.initialReserve`. Base: en Tinta se obtuvieron fusiles, un cajón de pólvora y mulas **[B]**.
**Objetos iniciales (stock total):** 3 mosquetes, 4 lanzas, 4 huaracas, 2 tacllas, 1 lazo, 1 martillo, 2 monturas, 2 alforjas, 1 equipo de explorador. De ese stock salen el equipo de los profesionales y la montura del caballo ensillado (abajo); **quedan en el Depósito** (`GameBalanceConfig.initialDepotItems`): **3 mosquetes, 4 lanzas, 4 huaracas, 1 montura (id `montura`; la silla del inventario, distinta de `caballo_ensillado`; ItemDefinition sin ranura: se gasta al ensillar en el Establo (#34)), 2 alforjas, 1 equipo de explorador** [D].
**Unidades iniciales** (`MapDefinition.initialUnits`; posiciones en `02_LDD` §5.1) [D]:
- **7 comuneros en Tinta:** 2 Agricultores **con taclla**, 1 Pastor **con lazo**, 1 Artesano **con martillo** (pueden trabajar desde T1) y **3 sin profesión ni equipamiento** (enseñan a equipar en el Depósito: objetivo 1.1).
- **Líderes** (no cuentan en el tope): Túpac Amaru (Tungasuca), Micaela Bastidas (Tinta), **Tomasa Tito Condemayta (Acos)**.
- **Establo de Tinta:** 2 caballos, **1 ensillado** (usa 1 de las 2 monturas) y 1 sin ensillar. **Corral de Tinta:** 2 animales de carga.
**Topes** (`ResourceDefinition.cap`): Comida 100; Madera, Metal, Pólvora y Textiles 50.

### 7.5 Trabajo en bucle (`TileWork`, DA-46; valores en `BuildingDefinition`)
Rendimiento fijado al iniciar cada ciclo (`yieldSnapshot`); si el trabajador se va, el progreso vuelve a 0; 1 trabajador por casilla.

| Fuente | Herramienta | Ciclo (`cycleTurns`) | Rinde (`yield`) | ≈ /turno | Bonus |
|---|---|---:|---|---:|---|
| Chacra (maíz) | Taclla | 3 | +8 Comida | 2,7 | Agricultor ×1,5 (12 → 4/turno) · Micaela +1 · rinde igual cualquiera sea el cultivo (decisión 22-10) |
| Corral de Tinta (junto a la zona de ciudad; variante de datos, decisión 26-11) | Lazo | 2 | +4 Comida y +2 Textil | 2 / 1 | Pastor ×1,5 · Micaela +1 |
| Rebaño fuera de la ciudad (ovejas, vacas, llamas/alpacas) | Lazo | 2 | +4 Comida (sin textil) | 2 | Pastor ×1,5 |
| Vizcachas (caza) | cualquiera | 2 | +3 Comida **a su carga** | 1,5 | — |
| Frutales (recolección; capulí y molle) | cualquiera, sin herramienta | 2 | +4 Comida **a su carga** · stock **12** por casilla (3 cosechas), sin regeneración; **no sube el abandono** | 2 | Sin bonus de profesión ni de Micaela · `ResourceNodeDefinition[frutales]`: `cycleTurns = 2`, `yield = 4`, `stock = 12` 🔶 |
| Bosque (talar) | Hacha | 2 | +5 Madera del stock (30) | 2,5 | — |
| Obraje | — | 2 | +3 Textil | 1,5 | Micaela logística −1 turno |
| Casa del corregidor | Pico o martillo | 2 | +3 Metal · **máx. 6 lotes** (`maxLots = 6`) → 18 | 1,5 | Constructor −1 turno |

Bonos: primero la profesión (×1,5, a todo lo que rinde, redondeo hacia abajo), después Micaela (+1 Comida). Un edificio con dueño solo lo trabaja su bando; uno sin dueño (fuera de zona), cualquiera (decisión del humano, 26-11).

### 7.6 Tambo, Establo, Arriero y caballos
| Elemento | Valor | Campo |
|---|---|---|
| Encargo de pólvora (Tambo) | **6** turnos → **+6** Pólvora; 1 encargo a la vez por tambo; requiere Arriero con alforjas | `powderOrderTurns = 6`, `powderOrderAmount = 6` |
| Retraso por alerta | +2 turnos si la alerta realista es **Alta** durante el viaje | `powderOrderAlertDelay = 2`, `alertHighThreshold = 3` (detecciones; 🔶 IA v2) |
| Establo — cría | +1 caballo cada **4** turnos, cuesta **3** Comida, tope **6 caballos guardados en ese Establo** (decisión del humano, 29-11); nace sin ensillar | `horseBreedTurns = 4`, `horseBreedFoodCost = 3`, `stableHorseCap = 6` |
| Arriero | carga **20**, movimiento **5** | `arrieroCapacity = 20`, `arrieroMovement = 5` |
| *Repartir* | llena hasta **8** a las unidades adyacentes; 1 vez por turno; reinicia su abandono | `distributeFillTo = 8`, `distributePerTurn = 1` |
| Reata | hasta **2** caballos, −1 movimiento | `reataMaxHorses = 2`, `reataMovePenalty = 1` |
| Caballos iniciales (Establo de la base de abastecimiento) | **2**, **1** ensillado (§7.4) | `initialStableHorses = 2`, `initialSaddledHorses = 1` [D] |
| Animales de carga iniciales (Corral de Tinta) | **2** (§7.4); en los datos de partida, como los caballos del Establo; tomarlos para formar el arriero es #35 | `initialPackAnimals = 2` [D] |
| Captura de caballos | un caballo suelto **sin unidad rebelde a ≤ 1 casilla** es capturado si una unidad realista entra en su casilla: sale del mapa (la IA no lo usa en el Núcleo). En el Establo no se captura | `horseGuardRange = 1` |

### 7.7 Fabricación (`EquipmentDefinition.cost` / `.craftTurns`; Herrería salvo indicación)
| Objeto | Costo | Turnos |
|---|---|---:|
| Taclla | 1 Madera + 1 Metal | 1 |
| Lazo | 1 Textil | 1 (Obraje) |
| Martillo | 1 Madera + 2 Metal | 2 |
| Pico | 1 Madera + 2 Metal | 2 |
| Hacha | 1 Madera + 1 Metal | 1 |
| Lanza | 2 Madera + 1 Metal | 1 |
| Huaraca | 1 Textil | 1 (Obraje) — barata y abundante **[A]** |
| Mosquete | 2 Madera + 3 Metal + 3 Pólvora + 1 Textil | 3 — escasez histórica **[A]** |
| Alforjas | 2 Textil + 1 Metal | 1 |
| Montura | 2 Textil + 1 Metal + 1 Madera | 2 |
| Equipo de explorador | 1 Textil | 1 (Obraje) |
- `ProductionOrder` (DA-42): recursos descontados al iniciar; `totalTurns = max(1, base − Artesano − Micaela)` calculado **una vez**; sin reembolso al cancelar (DA-18).
- Se fabrica solo en un edificio propio (`Settlement.Control` rebelde). Toda orden necesita un trabajador en la casilla del edificio: cualquier comunero rebelde (no un líder); un Artesano con martillo resta 1 turno. El trabajador queda Ocupado hasta la entrega; solo se libera cancelando la orden (sin reembolso). Un trabajador por casilla: en el Obraje, trabajo en bucle o fabricación (decisión del humano, 26-11).
- Ranuras: Herrería **1** (`BuildingDefinition.slots = 1`); Obraje **1** (`slots = 1`, decisión del humano, 26-11); Herrería improvisada 🟡 **+1 turno** a todo (`craftTurnPenalty = 1`).

### 7.8 Colocación de edificios (`BuildingDefinition.allowedTerrains` / `.allowedReliefs` / `.requiredResource`) [D] (decisión 17-10)
La valida `PlacementValidator` (editor de mapa y `MapValidator`; construir en partida es 🟡). Reglas generales: **nada en montaña** (`ReliefRules[montaña].allowsBuilding = false`, I16), **nada en laguna** (intransitable) y **un edificio u obra por casilla** (TC-MAP-09). **Sin recursos ni edificios de producción en terreno Ciudad/pueblo** (decisión 26-11): la zona de ciudad es entorno.

| Edificio | `allowedTerrains` | `allowedReliefs` | `requiredWorkKind` (recurso en la casilla) | Nota |
|---|---|---|---|---|
| **Chacra** | Valle, Pradera/pajonal | Plano | Cosecha (`maiz`, `papa`, `quinua`, `trigo`) | "Valle admite chacra" (§6.1); la papa y la quinua van en valles altos y praderas (decisión 22-10); en Puna sigue rechazada; TC-MAP-07 |
| **Corral** | Valle, Pradera/pajonal, Puna | Plano, Colina | Rebaño (`ovejas`, `vacas` o `llamas_alpacas`) | Sin Ciudad/pueblo (decisión 26-11). Solo el **Corral de Tinta**, una variante de datos junto a la zona de ciudad, da Comida + Textil (§7.5); TC-MAP-08 |
| **Tambo** | Valle, Pradera/pajonal, Puna, Ciudad/pueblo | Plano, Colina | — | En colina gana +1 de visión por la regla general (§6.1); TC-MAP-04, TC-MAP-05 |
| Edificios de asentamiento (Base de mando, Depósito, Herrería, Establo, Obraje, Casa del corregidor, iglesia/capilla) | Ciudad/pueblo, Valle | Plano, Colina | — | Solo se colocan en el editor; se afinan si el mapa lo pide |

## 8. Reclutamiento (DA-37, DA-50)
### 8.1 Cupos por pueblo (`MapDefinition.towns[x].quota`; ubicación y estado en `02_LDD`) [D] 🔶 DA-57
Zonas A–G y estado inicial según `02_LDD` §2.2 y §3 (la columna "Cupo" de `02_LDD` §3 repite estos valores).

| Zona (`02_LDD`) | Pueblo | Cupo | Estado inicial |
|---|---|---:|---|
| A. Base rebelde | Tungasuca | 2 | Rebelde |
| | Tinta | 4 | Rebelde |
| | Pampamarca | 2 | Rebelde |
| | Surimana | 2 | Rebelde |
| | Yanaoca | 2 | Rebelde |
| B. Lagunas y pueblos del sur | Pomacanchi | 3 | Neutral |
| | Acopía | 2 | Neutral |
| | Acomayo | 3 | Neutral |
| | Sangarará | 3 | Neutral |
| | Marcaconga | 1 | Neutral |
| | Acos (Tomasa) | 3 | Neutral aliado |
| C. Corredor bajo | Combapata | 2 | Neutral |
| | Checacupe | 2 | Neutral |
| | Pitumarca | 2 | Neutral |
| | Cusipata | 1 | Neutral |
| | Quiquijana | 2 | Neutral |
| | Urcos | 2 | Neutral **[B]** |
| D. Corredor alto | Andahuaylillas (Huaro fuera del mapa, decisión 04-11) | 1 | Neutral |
| | Saylla, San Jerónimo, San Sebastián | 0 | Neutral **[B]** (bajo presión realista: sin cupo) |
| | Lucre / Oropesa | 0 | Realista **[B]** (guarnición, §10.1) |
| E. Cordilleras | Pisac, Ccatcca | 1 c/u | Neutral |
| F. Flanco de Paruro | Paccarectambo, Rondocán, Colcha, Pampacucho | 1 c/u | Neutral |
| | Paruro | 0 | Realista **[B]** (guarnición, §10.1) |
| G. Cusco y alturas | Chinchero, Anta, Cusco | 0 | Realista **[B]** |
| **Total** | | **45** | 12 en la zona A + 33 en el resto; + 7 comuneros iniciales (§7.4); el tope de 16 manda |

### 8.2 Reglas
| Fuente | Valor | Campo |
|---|---|---|
| Contacto | cualquier unidad adyacente a neutrales visibles recluta **1** por contacto | `contactRecruitCount = 1` |
| Convocar (Tomasa) | 2 comuneros, recarga 3; el pueblo pasa a **aliado** | §5 |
| Pueblo aliado | envía **1** comunero a Tinta cada **5** turnos mientras tenga cupo | `alliedTownInterval = 5` |
| Reclutados en marcha | +2 movimiento, A* hasta la zona de ciudad de Tinta | `recruitMarchBonus = 2` |
| Unidad retirada (abandono o 0 PV) | −1 cupo permanente en su pueblo de origen | `retiredQuotaLoss = 1` |
| Excomunión (evento de v1, adaptado) | al entrar por primera vez en un pueblo con iglesia: sin reclutamiento en ese pueblo durante **5** turnos | `EventDefinition[excomunion].durationTurns = 5` |

## 9. Combate (DA-43, determinista)
```text
Daño = max(1, Ataque + bonos_atacante − Defensa − bonos_defensor − bono_terreno_defensor)
```
- El defensor **contraataca** si sobrevive y el atacante está dentro de su rango, con la misma fórmula. `GameBalanceConfig.minDamage = 1`.
- La vista muestra el resultado antes de confirmar (estilo *Into the Breach*).

| Factor | Efecto | Campo |
|---|---|---|
| Relieve del defensor | colina +1 · montaña +2 defensa | `ReliefDefinition.defenseBonus` |
| Altura del atacante a distancia | +1 ataque si dispara desde relieve más alto | `highGroundRangedBonus = 1` |
| Bosque | +1 defensa | `CoverDefinition.defenseBonus` |
| Pueblo o edificio (fuera del Cusco) | +1 defensa (de v1) | `TerrainDefinition[ciudad].defenseBonus = 1` |
| **Zona de ciudad del Cusco** | **+2** defensa (DA-49) | `Tile.defenseBonus = 2` |
| **Sacsayhuamán** | **+3** total = colina (+1) + `Tile.defenseBonus = 2` | `MapDefinition` |
| Río en la arista | −2 al atacante que ataca **a través de** una arista con río (solo adyacentes; a distancia ≥ 2 no aplica) | `riverAttackPenalty = 2` |
| Fortificado | +1 defensa si no se movió el turno anterior | `fortifiedBonus = 1` |
| Flanqueo | +1 ataque por cada aliado **adicional** adyacente al objetivo | `flankBonus = 1` |
| Carga de jinete | +2 ataque si se movió ≥ 2 casillas; anulada contra lanza (+1 def) | §4.3 |
| Recarga | mosquetero rebelde dispara 1 de cada 2 turnos | `musketReloadTurns = 1` |
| Auras | Túpac Amaru, Pumacahua, Avilés | §5 |

**0 PV:** la unidad **se retira** (nunca "muere"). Rebelde → vuelve a su pueblo (−1 cupo); su **equipamiento se pierde** y su caballo queda **suelto** en la casilla. Líder → §5. Realista → sale del mapa.
**Recuperación de PV:** +2/turno si está *Abastecido* y no combatió; +1 si está fortificado fuera de la ciudad (`healSupplied = 2`, `healFortified = 1`).

**Ejemplos:**
- Lancero (5) ataca a soldado de línea (Def 2) en el Cusco (+2) con *Lealtad* (+1): 5−2−2−1 = 0 → **1**. Contraataque: 7−1 = **6**. El asalto frontal no sirve.
- Mismo ataque con 2 aliados adyacentes (+2 flanqueo) y Túpac Amaru a pie a 1 (+1): 5+2+1−2−2−1 = **3**; contraataque 7−(1+1) = **5**.
- Hondero en colina dispara a un auxiliar en valle: 3+1−1 = **3**, sin contraataque. Posición y distancia valen más que el arma.
- Con Avilés (+3), el soldado de línea hace 10−1 = **9** a un comunero: tras T50 el asalto casi se cierra, coherente con la historia.

## 10. Fuerzas realistas
### 10.1 Guarniciones iniciales (`MapDefinition.spawns`) [D] · pueblos realistas 🔶 DA-57 [B]
Lista única: `02_LDD` §5.2 da las posiciones (P1–P6 y comportamiento) y cita esta tabla para la composición. Tipos de §4.6.

| Pos. (`02_LDD`) | Lugar | Unidades | Papel |
|---|---|---|---|
| — | Cusco (**zona de ciudad**: Plaza de Armas + anillo; **sin** Sacsayhuamán) | **3 milicias** (1 en la Plaza de Armas), 1 soldado de línea + **Pumacahua** (mínimo 4; `14_Diseno_de_IA` §3.1) | Defensa; *Lealtad*; Movilización |
| — | Cusco, **contingente móvil** | 2 milicias | Empiezan dentro de la zona de ciudad pero no cuentan para el mínimo; salen en T6 a alinear pueblos (`14_Diseno_de_IA` §3.1 y §5) |
| P4 | Sacsayhuamán (**fuera** de la zona de ciudad) | 1 soldado de línea | Estático; altura (+3, §9) |
| P3 | Saylla | 1 soldado de línea, 1 auxiliar de lanza | Destacamento **[B]**; patrulla corta Saylla–San Jerónimo |
| P2 | Andahuaylillas | 1 dragón | Patrulla Oropesa–Urcos; detectar y avisar **[B]** |
| P1 | Colina junto a Urcos | 1 vigía | Estático; alerta |
| P5 | Oropesa | 1 auxiliar de lanza (curacazgo de Oropesa **[B]**) | Guarnición; genera refuerzos (§10.2) |
| P6 | Paruro | 2 auxiliares de lanza (auxiliares de Paruro **[A]**) | Guarnición; genera refuerzos (§10.2) |
| | **Total** | **14 + Pumacahua** | Zona de ciudad al inicio: **6** unidades + Pumacahua (4 del mínimo + 2 del contingente móvil, que sale en T6) |

Cambio del 05-11 (D-05): composición del Cusco y contingente móvil según `14_Diseno_de_IA` §3.1.

### 10.2 Refuerzos pasivos (DA-55)
| Regla | Valor | Campo |
|---|---|---|
| Pueblos que generan | **Oropesa** y **Paruro** (desde **T8**) | `MapDefinition.towns[x].generatesReinforcements` |
| Intervalo | 1 unidad cada **8** turnos por pueblo realista con guarnición | `reinforcementInterval = 8` |
| Tope | **3** vivas por pueblo (máx. 6 entre los dos) | `reinforcementCapPerTown = 3` |
| Tipo | el del pueblo (Oropesa y Paruro: auxiliar de lanza) | `MapDefinition.towns[x].reinforcementUnit` |
| Destino | refuerza la guarnición; si está completa, marcha a la zona de ciudad del Cusco (`02_LDD` §8) | — |
| Corte | al tomar el pueblo | — |
| Excepciones | **Chinchero** no genera (su aporte es la Movilización); **Cusco** no genera (sus refuerzos son Movilización y Avilés) | — |

### 10.3 Movilización (Pumacahua)
2 auxiliares de Chinchero, recarga 8, máx. 3 usos (**6** unidades en total), solo con ≤ 2 realistas en la zona de ciudad (§5).

### 10.4 Llegada de Avilés (2,5·L) (`GameBalanceConfig.avilesArrivalUnits`)
Avilés + **4 tropa regular de Lima** (de v1: "+4 unidades realistas"), en el borde norte de la zona de ciudad (`MapDefinition.avilesSpawnPoint`).

### 10.5 Parámetros de la IA realista (`RealistAIConfig`) [D]
Fuente: `14_Diseno_de_IA` §2. Se ajustan en playtest.

| Campo | Valor | Sección de `14` |
|---|---:|---|
| `cityMinDefenders` | **4** (+ Pumacahua) | §3 |
| `maxRealistUnits` | 20 (sin líderes) | §11 |
| `alignStartTurn` | 6 | §5 |
| `alignInterval` | 5 | §5 |
| `alignSize` | 2 (mínimo) | §5 |
| `alignTurns` | 2 | §5 |
| `alignedTownDefenders` | 1 | §5 |
| `alignedTownRegenDelay` | 5 | §5 |
| `columnStartFraction` | 0,6 · L (T12 con L = 20) | §6 |
| `columnIntervalFraction` | 0,7 · L (14) | §6 |
| `columnStopFraction` | 2 · L (T40) | §6 |
| `columnSize` | 4 | §6 |
| `columnRetargetMemory` | 3 turnos | §6 |
| `columnRetreatLossFraction` | 0,5 | §6 |
| `rumorDelay` | 1 turno | §6 |

Las fracciones de L siguen la misma convención que los avisos del calendario (redondeo hacia abajo; `14` §2).

## 11. Comprobación de equilibrio (corregida)
- **Comida.** Chacra: 8 cada 3 turnos ≈ **2,7/turno** (Agricultor ≈ **4**). 10 unidades en la ciudad consumen **5/turno** → **2 chacras + 1 corral** trabajados (2,7 + 2,7 + 2 = 7,4) las sostienen, pero son 3 trabajadores que no combaten.
- **Ejército desplegado.** 4 trabajadores en la ciudad (2/turno) + 8 desplegados (8/turno) = **10/turno** contra ~7,4–9 producidos: la reserva inicial (40) cubre el déficit ~20–30 turnos. El forrajeo ayuda pero sube el abandono. La logística manda.
- **Frutales (14-10).** 4 casillas × 12 = **48** de Comida en toda la partida (≈ 1,2 veces la reserva inicial; ≈ 0,8/turno repartido en 60 turnos): alivian sin anular el déficit. Su valor es que una unidad desplegada come **sin forrajear** (sin +1 de abandono), a cambio de desviarse hacia un stock que se agota.
- **Arriero.** Carga 20 = 2,5 recargas completas: sostiene ~3 unidades desplegadas unos 6–7 turnos por viaje.
- **Pólvora.** 12 iniciales = **4 mosquetes nuevos** (+3 del Depósito = 7). Cada encargo (+6) = 2 más cada 6 turnos si se dedica un Arriero. Sigue escasa.
- **Metal.** 6 iniciales + 18 (6 lotes) = **24 en toda la partida**: 24 lanzas u 8 mosquetes como máximo teórico; en la práctica, con 2–3 herramientas, alforjas y monturas, alcanza para ~10–12 lanzas **o** ~5–6 mosquetes. Obliga a elegir.
- **Madera.** 10 iniciales + 30 por bosque: no es el cuello de botella; el hacha sí (1 metal).
- **Mosquete vs lanza.** Mosquete rebelde: 6 cada 2 turnos (≈ 3/turno) sin contraataque; lanza: 5 cada turno recibiendo contraataque. El mosquete vale por el rango, no por el daño.
- **Marcha.** 🔶 20+ casillas por camino real (costo 0,5) con mov. 3 ≈ **~4 turnos**, no 7–10: el objetivo de 7–10 turnos (que deja la fase 1 para producir y reclutar) no se cumple con los valores actuales. Lo decide la prueba de recorrido del S2 (perillas en §6.1).

## 12. Parámetros a ajustar en playtest (prioridad)
| # | Parámetro | Valor | Pregunta |
|---|---|---:|---|
| 1 | `turnsPerPhase` | 20 / 15 | ¿La partida dura 40–60 min sin volverse repetitiva? |
| 2 | `LeaderDefinition[aviles].cityAttackAura` | 3 (probar 5) | ¿El asalto tras T50 es posible pero costoso? |
| 3 | Estadísticas realistas (§4.6) y bonus de ciudad (+2 / +3) | — | ¿Es viable el asalto antes de T40 (Final 2)? Debe costar |
| 4 | `BuildingDefinition[chacra].yield` / `cycleTurns` | 8 / 3 | ¿2 chacras + 1 corral sostienen sin ser trivial? |
| 5 | `desertionLimit` · `deployedConsumption` | 4 · 1 | ¿El abandono presiona sin frustrar? |
| 6 | Equipamiento (§4.2), sobre todo mosquete y huaraca | — | ¿El mosquete importa sin ser obligatorio? (DA-58) |
| 7 | `reinforcementInterval` · `reinforcementCapPerTown` | 8 · 3 | ¿Ahogan la fase 1? |
| 8 | `t20PrepPositionsRequired` y avisos T16/T18 | 3 | ¿El aviso alcanza para reaccionar? |
| 9 | Cupos (§8.1) y `alliedTownInterval` | 46 · 5 | ¿Se llega al tope de 16 muy pronto o muy tarde? |
| 10 | 🔶 Tamaño del mapa, movimiento y camino (`MapDefinition`, `UnitDefinition[comunero].movement`, `royalRoadFactor`, `trailFactor`) | 825 · 3 · 0,75 · 0,75 (decisión 04-11) | ¿7–10 turnos de marcha Tungasuca → Cusco? Con estos valores salen ~4 (§6.1). La prueba de recorrido del S2 decide: movimiento base 2, bono de camino −25 % (o −50 % solo en camino real) o más casillas |
| 11 | 🔶 `ResourceNodeDefinition[frutales].stock` · casillas de frutales | 12 · 4 | ¿48 de Comida en todo el mapa alivian la logística sin anularla? Si sobra: 3 casillas o stock 8 |
| 11 | `powderOrderTurns` / `powderOrderAmount` | 6 / 6 | ¿Vale la pena dedicar un Arriero? |
| 12 | Cría del Establo | 4 t · 3 C · 6 | ¿Hay jinetes suficientes para el relevo? |
| 13 | `earlyEndMinUnits` | 3 | ¿Evita partidas vacías sin cortar remontadas? |
| 14 | `healSupplied` / `healFortified` | 2 / 1 | ¿Volver a la ciudad a recuperarse es una decisión con peso? |
| 15 | 🔶 `vigiaHiddenDetectRange` · `rangedAttackRevealTurns` · movimiento del explorador (§4.2, §4.4) | 2 · 1 · +1/+1 | ¿Ocultarse y el bosque permiten explorar sin volver invisible al jugador? ¿El vigía es un contrajuego justo? (DA-59) |
| 16 | 🔶 **DA-63** Balance de comida con el mapa final (9 chacras, Corral de Tinta, rebaños y 40 cultivos, decisión 26-11) | `deployedConsumption` · chacra `yield` · reserva inicial | 1 · 8 · 40 | ¿Con este mapa la comida deja de presionar? Perillas en este orden: consumo desplegado, rendimiento de la chacra, reserva inicial |

Otras preguntas: ¿un jugador que no se prepara en la fase 1 sobrevive a la fase 2? (debería costarle) · ¿El cerco sin asalto (esperar a que se vacíe la ciudad) es demasiado seguro?

## 13. Registro de ajustes
| Fecha | Parámetro | De → A | Motivo |
|---|---|---|---|
| 30-09-2026 | Documento completo | v1.0 → v2.0 | Integra P-01 y P-02: reemplaza tipos fijos por equipamiento, "suministros" por 5 recursos, reclutar con comida por contacto/Convocar/aliados, eventos T20/T32 por el calendario de 60 turnos, victoria/derrota por finales y final anticipado; chacra corregida a ciclo 3 (+8) |
| 30-09-2026 | Consistencia con `02_LDD` | — | §7.4 unidades iniciales unificadas (7 comuneros, profesionales con su herramienta, 1 caballo ensillado, Tomasa en Acos); §8.1 cupos alineados por pueblo con `02_LDD` §3 (37 → 46); §10.1 lista única de guarniciones P1–P6 (10 → 11 + Pumacahua; Sacsayhuamán fuera de la zona de ciudad; guarnición de Oropesa); §10.2 Oropesa y Paruro generan; 🔶 tiempo de marcha (§6.1) |
| 30-09-2026 | Integra P-03 | v2.0 → v2.1 | §4.2 equipo de explorador (visión 5, +1 mov, −1 atq, Ocultarse); §4.4 Pastor: la visión 5 pasa del lazo al equipo, conserva +1 mov con el equipo; §4.5 ejemplos; §6.1 el bosque oculta (reemplaza 🟡 "bloquea visión desde el plano"); §6.4 ocultación; §7.4 +1 equipo de explorador en el Depósito; §7.7 fabricación del equipo |
| 14-10-2026 | Frutales (capulí y molle) | — → ciclo 2, +4 a la carga, stock 12, 4 casillas | Nuevo recurso de recolección (licencia creativa, `05_Lore` §3.3): alternativa al forrajeo sin abandono; ≈ 48 de Comida en el mapa (≈ 0,8/turno) frente a un déficit de 1–2,6/turno |
| 17-10-2026 | Colocación de edificios (§7.8) | — → tabla nueva | Pedido del Issue #1 (US-01): Chacra, Corral, Tambo y edificios de asentamiento. Recurso requerido expresado por `workKind`; ids de recurso fijados en `11_TDD` §4.1 |
| 04-11-2026 | `royalRoadFactor` | 0,5 → **0,75** | Decisión del Planificador tras la prueba de recorrido del #29: con 0,5 / 0,75 el caso (a) dio 9 turnos con movimiento 2 y 6 con movimiento 3 (< 7). El comunero conserva movimiento 3; `trailFactor` 1,0 queda en reserva (caso (c)). Medición con 0,75 / 0,75 (herramienta, mapa 33 × 25 con Saylla, San Sebastián y San Jerónimo): **9 turnos con movimiento 3** (costo total 23,5) y 15 con movimiento 2; dentro de 7–10, queda así |
| 04-11-2026 | Cupos totales (§8.1) | 46 → 45 | Huaro queda fuera del mapa (demasiado cerca de Andahuaylillas) |
| 26-11-2026 | Corral (§7.5, §7.8) | Ciudad/pueblo permitido → prohibido | Decisión del Planificador (#154): sin recursos ni edificios de producción en terreno Ciudad/pueblo. El Corral de Tinta pasa a una variante de datos junto a la zona (+4 Comida y +2 Textil); los demás corrales, sin textil. Abre DA-63 (balance de comida) |
| — | — | — | (se llena durante las pruebas) |

## 14. Decisiones abiertas de este documento
- 🔶 **DA-58** valores de combate v2 por equipamiento (§4, §9): propuesta [D], validar en playtest.
- 🔶 **DA-57** qué pueblos eran realistas en 1780 y su guarnición (§8.1, §10.1): [B], `05_Lore`.
- 🔶 **DA-59** ocultación (§6.4): detección del vigía a 2 (probar con y sin), duración de la revelación tras ataque a distancia, movimiento del explorador.
- 🔶 **DA-16** niveles de dificultad (qué parámetros de §12 cambian por dificultad).
- 🔶 Umbral de alerta "Alta" (§7.6): depende de la IA realista v2.
