# 14 — Diseño de la IA realista (D-05)
**Proyecto:** Tupac Amaru II 1780 — *El camino al Cusco* · **Versión:** 1.0 · **Estado:** 🟢 **aprobado** (Planificador y equipo, 05-11-2026; Issue #36, `D-05`)
**Depende de:** `01_GDD` §7.4–§7.5, §12, §13, §15 · `02_LDD` §3, §5.2, §8 · `03_Balance` §4.6, §8, §10 · `06_Fichas` (Pumacahua, Avilés, Micaela) · `11_TDD` (EventBus, `VisibilityMap`, `CommandValidator`)
**Lo implementan:** US-20 (#59, núcleo de la IA) · Issue nuevo «alineación de pueblos, columnas y habilidades de Pumacahua» (§14) · US-25 (#62, líderes)

> Este documento es el «documento de IA» que anuncian `01` §13 y `02` §8. Define **qué decide la IA, en qué orden y con qué datos**. Las cifras son **[D]** (diseño, se ajustan en playtest) salvo que se marque otra cosa. Ningún dato aquí es histórico salvo los marcados **[A]**; las mecánicas nuevas (alinear pueblos, columnas) se inspiran en hechos **[A]** pero no se presentan como hechos.

## 0. Base histórica (para el tono, no para las reglas)
- Los dos bandos se disputaron a los curacas y sus pueblos; Campbell lee la campaña del sur de Túpac Amaru como un intento de **neutralizar a los curacas** (`05` §7) **[A]**. Pumacahua comandaba auxiliares indígenas **[A]**.
- Una fuerza salió del Cusco hacia Tinta y fue derrotada en **Sangarará** el 18 nov 1780 (`05` §1) **[A]**. Las **columnas** de §6 recuerdan esa expedición; en la partida son **[D]** y no se presentan como hechos.
- Qué pueblos eran realistas al inicio sigue en `🔶 DA-57` **[B]**. Que un pueblo neutral **se declare por la corona** durante la partida es **[D]**.
- Vocabulario: `05` §9. Los auxiliares indígenas se nombran por su curacazgo, nunca como «enemigo genérico» ni «traidores».

## 1. Principios
1. **Se defiende primero.** El Cusco nunca queda por debajo de su mínimo (§3).
2. **Crece alineando pueblos** (§5) y **presiona la base rebelde por el corredor** (§6). Cuanto más tarda el jugador, más gente tiene el realista; alinear y recuperar pueblos antes de llegar al Cusco tiene sentido.
3. **No hace trampa** (P-03, `01` §7.5): solo conoce las unidades rebeldes que ve su `VisibilityMap` y que no están ocultas. La **geografía y los pueblos** sí los conoce (no dependen de la visibilidad).
4. **Determinista:** sin azar; unidades procesadas por id; mismos datos y órdenes → mismas decisiones (TC-AI-11).
5. **Datos, no código:** todo valor está en `RealistAIConfig` (ScriptableObject en `Data`); las habilidades son `AbilityDefinition` asignadas a un `LeaderDefinition`. **Ninguna regla pregunta «¿es el bando realista?» ni «¿es Pumacahua?»**: lo decide qué líder tiene qué habilidad (§9). Así sirve para un bando realista jugable después del curso (§13).
6. **Usa las mismas reglas que el jugador:** mueve con `GetAvailableActions`/`CommandValidator`, combate con el mismo `CombatResolver`, toma pueblos con la misma regla de control (`01` §15).

## 2. Datos (`RealistAIConfig`) [D]
| Campo | Valor | Sección |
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

Las fracciones de L siguen la misma convención que los avisos del calendario (redondeo hacia abajo).

## 3. Prioridades de cada turno
Cada turno realista recorre esta lista en orden; una unidad asignada en un paso ya no está disponible para los siguientes.

| # | Prioridad | Regla |
|---|---|---|
| 1 | **Mínimo del Cusco** | En la zona de ciudad quedan siempre **≥ 4** unidades más Pumacahua. Si faltan, la primera unidad libre (refuerzo, contingente que vuelve) va al Cusco. Nada sale del Cusco si lo deja por debajo |
| 2 | **Guarniciones** | Cada pueblo realista conserva su guarnición (`03` §10.1; pueblos alineados: §5) |
| 3 | **Vigías** | Mantener ocupados los puestos `MapDefinition.watchPosts` (hoy P1, colina de Urcos; el Design Master puede añadir más). Una unidad vigía nueva o libre ocupa el puesto vacío más cercano |
| 4 | **Contingente de alineación** | §5 |
| 5 | **Columna a Tungasuca** | §6 |
| 6 | **Patrullas** | P2 y P3, como en `02` §8 |
| 7 | **Ataques de oportunidad** | Solo con ventaja clara (daño esperado mayor que el recibido), como en `02` §8 |

Se conservan sin cambios de `02` §8: emboscada en bosque, alerta (sube con cada detección), captura de caballos sueltos y refuerzos pasivos de Oropesa y Paruro.

### 3.1 Fuerzas iniciales (cambia `03` §10.1) [D]
Para que el mínimo de 4 se cumpla desde el turno 0 y la primera alineación tenga con qué salir:

| Lugar | Antes | Ahora |
|---|---|---|
| Cusco (zona de ciudad) | 2 milicias + 1 soldado de línea + Pumacahua | **3 milicias + 1 soldado de línea + Pumacahua** (mínimo 4) |
| Cusco, **contingente móvil** | — | **2 milicias** (salen en T6 a alinear, §5) |
| Resto (P1–P6) | sin cambios | sin cambios |
| **Total** | 11 + Pumacahua | **14 + Pumacahua** |

El contingente móvil empieza **dentro** de la zona de ciudad pero **no cuenta** para el mínimo: al inicio hay 6 unidades + Pumacahua en la zona (4 del mínimo + 2 del contingente, que sale en T6).

El umbral de *Movilización* (≤ 2 realistas en la zona de ciudad) no cambia: es la emergencia por debajo del mínimo.

## 4. Roles que se conservan (`02` §8)
Guarnición, patrulla, vigía, emboscada en bosque, refuerzo pasivo (Oropesa y Paruro: 1 cada 8 turnos desde T8, tope 3 vivas por pueblo; destino: su guarnición y, si está completa, el Cusco) y captura de caballos. Avilés llega en T50 (`03` §10.4).

## 5. Alinear pueblos neutrales (nuevo) [D]
- **Cuándo:** desde **T6**, cada **5** turnos sale un contingente de **≥ 2** unidades (las que estén libres tras las prioridades 1–3).
- **Destino:** el pueblo **neutral** más cercano al Cusco por costo de ruta; empate → id menor. **No** se eligen: pueblos rebeldes, **neutrales aliados** (Acos y los que convoque Tomasa) ni un pueblo que ya sea destino de otro contingente.
- **Condición:** el contingente pasa **2 turnos** dentro de la zona del pueblo **sin ningún rebelde dentro**. Si entra un rebelde, el contador vuelve a 0. Cumplido → el pueblo pasa a **Realista**.
- **Efectos:** su cupo **deja de estar disponible** para los rebeldes (no se pierde); genera **1 defensor** en el pueblo.
- **Defensor:** se queda en el pueblo y no se mueve, salvo por *Llamar a los pueblos* o *Última defensa* (§8). Solo se genera otro si el pueblo pasa **5 turnos seguidos sin defensor**. Tipo: auxiliar de lanza.
- **Reversible:** los rebeldes recuperan el pueblo con la regla de siempre (ningún realista en su zona y al menos un rebelde dentro, `01` §15). Al recuperarlo pasa a **Rebelde**, su cupo restante vuelve a estar disponible y deja de generar defensores.
- **Después:** el contingente vuelve al Cusco o se suma a la siguiente columna (§6).
- **Información al jugador:** solo se entera si **ve** el pueblo (control territorial visible, `01` §15.1) o cuando lo explore; texto `ai.townAligned` (§12) en Z5a cuando lo vea por primera vez como realista.

## 6. Columna a Tungasuca (nuevo) [D]
- **Salidas:** T12 y T26 (0,6·L y cada 0,7·L). **Desde T40 no sale ninguna**: la IA defiende la ciudad.
- **Tamaño:** **4** unidades, tomadas de las libres (contingentes que vuelven, refuerzos que sobran, *Llamar a los pueblos*). **Si no hay 4 sin romper el mínimo del Cusco**, la salida se aplaza y se revisa cada turno (hasta T40).
- **Ruta:** el camino real por el corredor (la misma ruta que mide TC-MAP-14).
- **Objetivo:** **tomar Tungasuca** con la regla de control de `01` §15.
- **Cambio de objetivo:** si la IA **ve** a Túpac Amaru, o lo vio hace **≤ 3 turnos**, la columna va hacia esa casilla (la última vista). Si lo pierde de vista más de 3 turnos, vuelve al objetivo Tungasuca. Nunca usa información que su bando no vio.
- **Se puede detener:** se intercepta y se embosca como cualquier unidad. Si pierde **la mitad** de sus unidades (retiradas), las restantes vuelven al pueblo realista más cercano.
- **Aviso al jugador (rumor):** **1 turno después** de cada salida llega a Z5a `ai.rumor.column` (§12). Es un aviso deliberado de la partida (canal de rumores de `13` §3), no información del mapa: da tiempo para preparar la defensa o una emboscada y enseña por qué importa la información.
- **Si los realistas toman Tungasuca** (o Tinta, que se toma igual): pasa a Realista con las reglas de §5 (genera 1 defensor). Perder Tinta quita a los rebeldes su zona de ciudad (Depósito, abastecimiento). **No hay derrota automática**: los finales siguen siendo los de `01` (§15 y finales).

## 7. Refuerzos y crecimiento: resumen
| Fuente | Qué da | Dónde va |
|---|---|---|
| Oropesa y Paruro (sin cambios) | 1 cada 8 turnos desde T8, tope 3 vivas por pueblo | Su guarnición; si está completa, el Cusco |
| Pueblos alineados (nuevo) | 1 defensor; otro solo tras 5 turnos sin defensor | Se queda en el pueblo |
| *Movilización* (sin cambios) | 2 auxiliares de Chinchero; recarga 8; máx. 3 usos | Zona de ciudad del Cusco |
| *Llamar a los pueblos* (nuevo) | hasta 2 defensores de pueblos alineados | Contingentes y columnas |
| *Última defensa* (nuevo) | todos los defensores de pueblos alineados + sobrantes de Oropesa y Paruro | Cusco |
| Avilés (sin cambios) | Avilés + 4 tropa regular de Lima en T50 | Zona de ciudad |

Todo está limitado por `maxRealistUnits = 20` (§11).

## 8. Habilidades de Pumacahua [D]
| Habilidad | Tipo | Regla |
|---|---|---|
| **Movilización** (se mantiene, DA-35) | Activa | Con ≤ 2 realistas en la zona de ciudad: +2 auxiliares de Chinchero; recarga 8; máx. 3 usos **[A: comandaba auxiliares indígenas]** |
| **Lealtad a la corona** (se mantiene) | Pasiva | +1 defensa a sus unidades en la zona de ciudad |
| **Llamar a los pueblos** (nueva) | Activa | Saca **hasta 2** defensores de los pueblos alineados (los más cercanos al punto de reunión; empate → id) para formar un contingente o completar una columna. **Recarga 6.** Los pueblos que quedan sin defensor regeneran a los 5 turnos (§5): es el motor pasivo que hace crecer al realista con el tiempo |
| **Última defensa** (nueva) | Activa, **1 vez por partida** | Disponible **desde T40** cuando **una unidad rebelde entra en la zona de ciudad del Cusco**. Todos los defensores de los pueblos alineados y los refuerzos de Oropesa y Paruro que sobren de sus guarniciones **marchan al Cusco**. Pensada para resistir hasta Avilés (T50) |

La IA usa *Llamar a los pueblos* cuando una salida (§5 o §6) se aplazaría por falta de unidades, y *Última defensa* en cuanto se cumple su condición.

## 9. Habilidades como datos: qué tiene cada bando
Las habilidades son `AbilityDefinition` con condición, efecto, recarga y usos, asignadas en el `LeaderDefinition`. El código no comprueba el bando: **un líder tiene la habilidad o no la tiene**. Por eso no hay que «desactivarlas por bando»: simplemente no aparecen en el panel de un líder que no las tiene.

| Habilidad | Realista | Rebelde | Por qué |
|---|---|---|---|
| Llamar a los pueblos | Pumacahua | **Nadie** | El rebelde ya tiene su equivalente, gratis y pasivo: el **pueblo aliado envía 1 comunero a Tinta cada 5 turnos** mientras tenga cupo (`03` §8, `alliedTownInterval = 5`), y Tomasa crea aliados con *Convocar*. Dárselo también duplicaría el efecto |
| Última defensa | Pumacahua (Cusco) | **Micaela Bastidas** (Tinta y Tungasuca) | Ver §9.1 |
| Alinear pueblos | La IA, sin líder (§5) | Tomasa, con *Convocar* (ya existe) | Cada bando tiene su forma de ganar pueblos |

### 9.1 Última defensa rebelde (Micaela) [D]
- **Condición:** **una unidad realista entra en la zona de Tinta o de Tungasuca** mientras sean rebeldes. **1 vez por partida.**
- **Efecto:** cada **pueblo aliado** y cada **pueblo de la base** (zona A) con cupo > 0 **envía de inmediato 1 comunero** (consume 1 de su cupo), que aparece en la casilla libre más cercana de Tinta.
- **Por qué Micaela:** jefa de la retaguardia, organizaba abasto y reclutamiento **[A]** (`01` §12.2). No es un cuarto modo: es una habilidad aparte, de un solo uso, que no consume su acción de cambio de modo.
- **Respuesta a la columna (§6):** da al jugador una salida si una columna llega a la base, sin anular la presión.

## 10. Líder a 0 PV [D]
Ningún líder muere. Un líder a 0 PV **se retira** (como las demás unidades, `01` §14), pero en lugar de salir del mapa:
- **Rebelde:** vuelve a **Tinta** (si no es rebelde, a **Tungasuca**; si ninguno lo es, al pueblo rebelde más cercano) y queda **3 turnos fuera de juego** (sin acciones ni auras); vuelve con la mitad de sus PV.
- **Realista:** vuelve al **Cusco** con la misma regla.
- No hay derrota por perder a Túpac Amaru: su captura histórica fue en 1781, fuera de la ventana del escenario **[A]**.
- Texto: `leader.retreat` (§12).

## 11. Límite de unidades y rendimiento
- `maxRealistUnits = 20` es un **límite de juego** (evita que el realista crezca sin fin), no de rendimiento: ninguna fuente genera unidades por encima.
- **Rendimiento:** las unidades que el jugador no ve **existen en el Dominio pero no se dibujan ni se animan** (TC-3D-04 y `13` §L: no consumen tiempo de espera). Los edificios aparecen la primera vez que se ven y luego se conservan. Con eso, el costo depende de lo que está en pantalla, no del total.
- **Peor caso:** el cerco final, con casi todo visible. TC-3D-05 se repite con **40 unidades visibles** (16 rebeldes + 20 realistas + líderes). El LOD de unidades sigue en el backlog post-curso (C2).

## 12. Textos nuevos (`04` §12)
| Clave | Texto | Parámetros |
|---|---|---|
| `ai.rumor.column` | Se dice que una columna salió del Cusco hacia el sur. | — |
| `ai.townAligned` | {pueblo} se ha declarado por la corona. | pueblo |
| `ai.lastStand.realist` | Pumacahua llama a los pueblos leales a defender el Cusco. | — |
| `ai.lastStand.rebel` | Los pueblos aliados envían a su gente a defender {pueblo}. | pueblo |
| `ability.callTowns` | Llamar a los pueblos | — |
| `ability.lastStand` | Última defensa | — |
| `ability.lastStand.tooltip` | Una sola vez: los pueblos aliados y de la base envían de inmediato un comunero cada uno a Tinta. | — |
| `ability.lastStand.unavailable` | Solo cuando el enemigo entra en Tinta o Tungasuca. | — |
| `leader.retreat` | {lider} se retira a {pueblo} para reponerse. Volverá en 3 turnos. | lider, pueblo |

Los mensajes de la IA solo llegan a Z5a cuando el jugador puede saberlo: `ai.townAligned` al ver el pueblo; `ai.rumor.column` siempre (es un rumor); `ai.lastStand.realist` cuando el jugador tiene una unidad en la zona de ciudad (ahí lo ve).

## 13. Bando realista jugable (backlog post-curso, A8)
Lo de este documento ya queda preparado para que el jugador maneje al realista:
- *Alinear pueblos* pasa a ser una **acción del jugador** con **costo en recursos** (por definir) en lugar de una regla de la IA.
- Los defensores de los pueblos alineados quedan **libres** para cualquier orden, y se producen pasivamente.
- *Llamar a los pueblos* y *Última defensa* ya son habilidades por datos.
- La IA rebelde (si se juega como realista) es otro documento.

## 14. Implementación (Issues)
- **#59 (US-20)** conserva su alcance actual: roles de §4, alerta, no hacer trampa, refuerzos pasivos, determinismo → TC-AI-01…11. Añade solo la prioridad 1 con el mínimo de 4 (TC-AI-12).
- **Issue nuevo** `feat(ai): alineación de pueblos, columnas y habilidades de Pumacahua`: §5, §6, §8 (nuevas), §9.1, §10 → TC-AI-13…24 y TC-LEAD-08 (actualizado). Depende de #59, #62 (líderes y habilidades) y del control territorial (US-21).
- `RealistAIConfig` y `AbilityDefinition` en `Data`; las reglas en el Dominio (C# puro, probadas con dotnet).

## 15. Casos de prueba (`12` §4)
| ID | Caso | Esperado | Prio |
|---|---|---|---|
| TC-AI-12 | Cusco con 4 unidades + Pumacahua y una salida pendiente | Ninguna unidad sale del Cusco; la salida se aplaza | P0 |
| TC-AI-13 | T6 y luego cada 5 turnos | Sale un contingente de ≥ 2 hacia el neutral más cercano por costo (empate → id); nunca a Acos, a un aliado ni a un rebelde | P0 |
| TC-AI-14 | Contingente 2 turnos en la zona sin rebeldes / con un rebelde que entra | Pasa a Realista / el contador vuelve a 0 | P0 |
| TC-AI-15 | Pueblo alineado | 1 defensor; otro solo tras 5 turnos seguidos sin defensor | P0 |
| TC-AI-16 | Los rebeldes recuperan un pueblo alineado | Pasa a Rebelde, su cupo restante vuelve y deja de generar | P0 |
| TC-AI-17 | Columnas | Salen en T12 y T26 con 4; se aplazan si no hay 4 sin romper el mínimo; ninguna desde T40 | P0 |
| TC-AI-18 | Túpac Amaru visto hace ≤ 3 turnos / no visto o > 3 | La columna va a su última casilla vista / va a Tungasuca (no hace trampa) | P0 |
| TC-AI-19 | La columna pierde la mitad | Las restantes vuelven al pueblo realista más cercano | P1 |
| TC-AI-20 | Salida de una columna | `ai.rumor.column` en Z5a 1 turno después | P1 |
| TC-AI-21 | *Llamar a los pueblos* | Hasta 2 defensores de pueblos alineados; recarga 6 | P0 |
| TC-AI-22 | *Última defensa* realista | Solo desde T40 y con un rebelde en la zona de ciudad; 1 vez; todos los defensores alineados y los sobrantes marchan al Cusco | P0 |
| TC-AI-23 | *Última defensa* rebelde (Micaela) | Solo con un realista en Tinta o Tungasuca; 1 vez; cada aliado y pueblo de la base con cupo envía 1 comunero a Tinta | P0 |
| TC-AI-24 | `maxRealistUnits = 20` alcanzado | Ninguna fuente genera más | P0 |
| TC-LEAD-08 (actualizado) | Líder a 0 PV | Se retira a Tinta (o Tungasuca, o el más cercano) / al Cusco; 3 turnos sin acciones ni auras; vuelve con la mitad de PV; sin derrota; no reduce cupos | P0 |
| TC-3D-05 (ampliado) | 40 unidades visibles, zoom mínimo | ≥ 60 FPS; ≤ 300 k triángulos | P1 |

## 16. Historial
| Fecha | Versión | Cambio |
|---|---|---|
| 05-11-2026 | 1.0 | Primera versión (D-05, #36): propuesta del equipo (IA que se defiende, alinea pueblos y envía columnas a Tungasuca) con los ajustes del Planificador |
