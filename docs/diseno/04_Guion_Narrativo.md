# 04 — Guion Narrativo
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.0 (borrador) · **Estado:** 🟡 en revisión · **Fecha:** 30-09-2026
**v2.0:** integra P-01 y P-02 (calendario de 60 turnos en 3 fases, hitos T0/T20/T40/T50/T60, 3 finales, textos de tutorial de las mecánicas nuevas).
**(30-09-2026): integra P-03** — textos de explorador, Ocultarse, bosque que oculta y panel de órdenes (§6: TUT-11…TUT-14, N-04, TT-01, TT-02).
**Depende de:** `01_GDD`, `02_LDD`, `03_Balance` (valores de efectos), `05_Biblia_de_Lore`, `06_Fichas_de_Personajes`

> **Regla de honestidad textual:** todos los diálogos, briefings y cartas de este documento son **adaptaciones de los autores [D]**. **No son citas textuales** de personas históricas, salvo donde se indique expresamente y se haya verificado la fuente. En pantalla, las cartas llevan la marca *"Texto adaptado por los autores"*.
> **Vocabulario prohibido:** ver `05_Biblia_de_Lore.md` §9. No usar quechua decorativo sin revisión de un hablante (`DA-07`). Las unidades y los líderes **se retiran**; nunca "mueren".
> **Tono:** sobrio, sin música épica, sin puntaje. Público de secundaria.
> **Números:** efectos según `03_Balance`; en pantalla se leen del asset (`{n}`).

---

## 0. Convenciones de formato

```text
[ID]  Disparo: <cuándo aparece>
Locación / Voz: <quién habla o cómo se presenta>
Texto: <lo que se ve/oye>
Acotación: <indicación visual/sonora>
Ficha: <ficha histórica asociada, si hay>
```

Longitud máxima: briefings ≤ 60 palabras; fichas ≤ 80 palabras; tutoriales (`TUT-xx`), notificaciones (`N-xx`) y tooltips (`TT-xx`) ≤ 30 palabras. `{pueblo}`, `{lider}`, `{n}` son variables.

---

## 1. Flujo de pantallas y calendario

`Menú → Nota de los autores → Prólogo → E-00 Intimación (T0) → Fase 1 → E-01 Cartas (T20) → Fase 2 → E-03 (T40) → Fase 3 (E-05 en T50) → Final (F-01 / F-01b / F-02 / F-03) → Pantalla "Lo que ocurrió" → X-05 → Créditos`

Calendario (`turnosPorFase` L = 20, configurable; hitos en fracciones de fase: con L = 15 caen en T15, T30, T37/38, T45) **[D]**: **T0** E-00 · **T16/T18** avisos E-01a/b · **T20** E-01c · **T40** E-03 · **T50** E-05 · **T60** F-01. Fecha en pantalla **solo por fase** (`DA-01`):

| Fase | Turnos | Rótulo | Qué se juega |
|---|---|---|---|
| 1 — Reunir | T0–T19 | "Diciembre de 1780" | Explorar, equipar, cosechar, arrieros, reclutar |
| 2 — Subir el valle | T20–T39 | "Fines de 1780" | Detectar posiciones, elegir ruta, llegar a las alturas |
| 3 — El cerco | T40–T60 | "Enero de 1781" | Tomar el Cusco (2 vías) o sostener el cerco |

Los rótulos siguen la ventana del escenario (`05_Lore` §1.3); no se muestran días.

## 2. Nota de los autores (obligatoria, antes de jugar)

> Este juego es una **abstracción** de un episodio histórico. Los hechos —personajes, fechas, lugares y acontecimientos— provienen de fuentes académicas. Los **números, costos, plazos, unidades y reglas** son decisiones de los autores para convertir la historia en un sistema jugable. La campaña dura 60 turnos en tres fases y las fechas en pantalla son aproximadas. El mapa está **a escala libre**: es un esquema, no un mapa histórico. Las cifras de combatientes son discutidas por los historiadores y aquí se simplifican. Los finales que no coinciden con lo ocurrido se rotulan **"contrafactual"**. Tungasuca, Sangarará, Pomacanchi y Acomayo son pueblos que existen hoy.

## 3. Prólogo

**[P-01]** Disparo: primera partida, tras la Nota.
Voz: texto sobre fondo neutro.
Texto:
> Noviembre de 1780. José Gabriel Condorcanqui, curaca de Surimana, Pampamarca y Tungasuca, y arriero, se ha alzado contra el orden colonial. Los tributos, el reparto de mercancías y la mita pesan sobre las comunidades. La rebelión ya tiene muertos, un manifiesto y una victoria en Sangarará. Ahora el Cusco está al norte.

Acotación: mapa esquemático con Tungasuca resaltada.
Nota `DA-09`: si se decide incluir Sangarará como prólogo, esta es su única mención (texto, sin jugar la batalla ni mostrar el incendio del templo).

## 4. Hitos del calendario y eventos

### E-00 — Intimación al Cusco (T0)

**[E-00]** Disparo: T0, tras el prólogo.
Locación: Tungasuca, base de mando. Voz: narrador; la carta aparece como documento con la marca *"Texto adaptado por los autores. No es una cita."*
Texto (narrador): *"Túpac Amaru envía a un comunero al Cusco con una carta para el cabildo: pide la rendición de la ciudad."*
Carta (adaptación **[D]**; base histórica **[B]**, verificar fecha y contenido — `05_Lore` §11):
> *"Al cabildo de la ciudad del Cusco: por medio de este mensajero les pido que entreguen la ciudad. Espero su respuesta."*

Texto (narrador, después): *"No hay respuesta."*
Acotación: ilustración opcional (mensajero en el camino real); sin música.
Regla: si no se verifica antes de la entrega, se muestra solo la línea del narrador, sin carta y con la marca *"Situación del juego"*; si se verifica, la carta se ajusta para no contradecir la fuente.

**[B-00]** Disparo: tras E-00. Voz: Micaela Bastidas *(adaptación)*.
Texto: *"Llegó la hora de tomar el Cusco. Prepárense y consigan información: qué pueblos nos acompañan, dónde están los realistas y cuánta comida tenemos."*

### E-01 — Las cartas de Micaela (T20)

Condición de preparación: la define `03_Balance` §3 (propuesta: ≥ 3 posiciones realistas descubiertas; ligada a los objetivos v2, 🔶 `DA-56`).

**Aviso previo [E-01a]** (T16, solo si no hay preparación): mensajero. Texto: *"Llegan rumores de las chacras: hay quienes hablan de volver."*
**Aviso previo [E-01b]** (T18, ídem): mensajero. Texto: *"Ya son varios los que hablan de volver a sus pueblos. En Tungasuca esperan noticias tuyas."*

**Evento [E-01c]** (T20, llega siempre)
Locación: Base de mando. Voz: Micaela Bastidas *(texto adaptado por los autores; inspirado en la carta del 6-XII-1780 **[A]**, no es cita)*.

- **[E-01c-P] Variante "preparado"** (condición cumplida). Efecto: ninguno.
> *"Me dicen que ya sabes dónde se mueven los realistas. Bien. Pero no te demores: la tropa no tiene mantenimiento para mucho tiempo y los pueblos esperan. Sigue hacia el Cusco."*

- **[E-01c-N] Variante "no preparado"** (condición sin cumplir).
> *"Han pasado los días y no sabemos dónde están los realistas. La tropa no tiene mantenimiento y comienza a volver a sus pueblos. Esa es la verdad, y no puedo callarla."*

  Efecto (valores en `03_Balance` §3): **+2 de abandono** a todas las unidades desplegadas; −1 cupo en 2 pueblos. Línea de efecto: *"Las unidades fuera de la ciudad suman abandono. {pueblo1} y {pueblo2} enviarán menos gente."*

Ficha: **Ficha 1** (en ambas variantes).
Nota de fecha (visible en la ficha): *"En el juego estas noticias llegan en el turno 20; en la historia, Micaela escribió antes de este escenario."*

### E-02 — Una unidad se retira a su pueblo (por abandono)
Reemplaza al evento genérico "comida < 45 %" (el abandono ahora es por unidad).
**[E-02a]** Aviso (abandono en {n} − 1): *"La unidad de {pueblo} habla de volver a su chacra."*
**[E-02b]** Retiro: *"La unidad de {pueblo} se retira a su pueblo. {pueblo} tendrá un comunero menos para enviar."* La primera vez: Ficha 1.

### E-03 — Más tropas se van y llegan rumores (T40)
Disparo: T40, si el Cusco no fue tomado.
Texto: *"Muchos llevan semanas lejos de sus chacras. Las unidades de {pueblo1} y {pueblo2} regresan a sus pueblos."*
Texto (mensajero): *"Dicen que llegan tropas desde Lima. No se sabe cuántas ni cuándo."*
Efecto (`03_Balance` §3): se retiran las 2 unidades con más abandono; aparece el aviso de refuerzos en el HUD.

### E-04 — La excomunión (evento del pueblo)
Disparo: primer pueblo con iglesia visitado. Carta de evento del pueblo; la iglesia es **solo visual** (no se usa, no se daña).
Texto: *"El obispo del Cusco ha excomulgado a Túpac Amaru. En este pueblo la noticia ya se conoce."* Ficha 3.

### E-05 — Llegan los refuerzos de Lima (T50)
Disparo: T50, si el Cusco no fue tomado.
Texto: *"Tropas regulares llegadas de Lima han entrado en el Cusco. Las manda {comandante}."*
Regla: el nombre solo se muestra si se verifica (**[B]**, `DA-10`); si no, la segunda opción.
Efecto: aparecen Avilés y su tropa en la zona de ciudad (*Comandante del ejército realista*, `03_Balance` §5 y §10.4). Ficha 6.

### E-06 — Último turno (fin del calendario, inicio del turno 3·L)
*«Es el último turno del calendario. Si el Cusco no se toma en este turno, el cerco termina.»*
Solo aviso; el final lo decide el chequeo de final de este turno (01 §16).
Sin datos históricos nuevos (decisión 29-10).

## 5. Briefings por fase (voz principal: Micaela Bastidas)

> 🔶 `DA-56`: los objetivos v2 por fase están en propuesta en `02_LDD`. Las claves B-01…B-08 se conservan; sus disparos ("objetivo N completado") se reasignan cuando se cierre.

### Fase 1 — Reunir (T0–T19)

**[B-01] Explora los alrededores de Tungasuca**
Disparo: tras B-00.
Texto: *"El ejército vuelve del sur. Antes de mover a nadie, hay que saber qué hay a nuestro alrededor. Envía a alguien a mirar el valle."*
Acotación: la niebla cubre el mapa.

**[B-02] Asegura la comida de la tropa**
Texto: *"Quien no come, regresa a su chacra. Pon comuneros con taclla en las chacras y guarda reserva antes de pensar en marchar."*
Acotación: resalta casillas de chacra.

**[B-03] Reúne gente de los pueblos**
Texto: *"Los pueblos tienen gente, pero no infinita. Visítalos: quien llega a su lado puede sumarlos. Cada comunero que se pierde es una familia de un pueblo que ya no envía a más."*
Acotación: se muestran los cupos de los pueblos. *(Introduce la pérdida permanente.)*

**[B-04] Visita Pomacanchi y Acomayo**
Texto: *"Nuestros capitanes en Pomacanchi y en Acomayo tienen noticias. Ve a escucharlas."*

**[C-04a] Capitán en Pomacanchi** *(nombre histórico **[B]**: Tomás Guaca — confirmar en Walker antes de usarlo)*
Disparo: entrar en Pomacanchi.
Texto: *"La gente se está yendo por falta de alimento. Si no hay comida, no hay ejército."*

**[C-04b] Capitán en Acomayo** *(nombre histórico **[B]**: Marcos Torre)*
Disparo: entrar en Acomayo.
Texto: *"Faltan armas. Los que tienen fusiles son pocos; los demás pelean con hondas y lanzas."*

🔶 `DA-10`: si no se verifica en la edición del IEP de Walker, **usar "un capitán" sin nombre**.

### Fase 2 — Subir el valle (T20–T39)

**[B-05] Localiza las posiciones realistas**
Texto: *"El Cusco sabe que vamos. Sus vigías y su caballería se mueven por el valle. Encuéntralos antes de que nos encuentren."*
Acotación: contador de posiciones visible (la misma cuenta decide la variante de E-01c).

**[B-06] Elige tu ruta**
Disparo: al llegar a Quiquijana.
Texto: *"El camino real es rápido, pero se ve desde lejos. La puna es lenta, pero esconde. Elige."*

**[B-07] Alcanza las alturas sobre el Cusco**
Texto: *"Desde el Picchu se domina la ciudad. Si llegas ahí con fuerza, el Cusco tendrá que decidir."*

### Fase 3 — El cerco (T40–T60)

**[B-08] Toma el Cusco**
Disparo: ocupar Picchu o entrar en la zona de ciudad.
Texto: *"Hay dos maneras de tomar la ciudad: llegar a la plaza cuando casi no queden realistas, o no dejar ninguno en ella. El tiempo ya no juega a tu favor."*
Acotación: contador de turnos restantes. *(Sin vía de negociación: `DA-03` cerrada.)*

## 6. Tutoriales y notificaciones

Cada ayuda se muestra hasta que el jugador la aprende (`HintTracker`; umbral por ayuda en `HintSettings`). Se guarda como preferencia del jugador, no en la partida. Se desactivan con «Mostrar ayudas» y se reinician con «Volver a mostrar ayudas» (Opciones). Voz: narrador. **[D]**

| Clave | Disparo | Texto |
|---|---|---|
| TUT-01 Equipar | Unidad a ≤ 1 casilla del Depósito | *"Cada comunero lleva una sola herramienta o arma. En el Depósito elige cuál: taclla, lazo, lanza, huaraca… Lo que lleva decide qué puede hacer."* |
| TUT-02 Trabajo en bucle | Unidad con herramienta junto a chacra, corral, bosque u obraje | *"Asígnala a la casilla y trabajará sola, ciclo tras ciclo, hasta que la cambies. Si la mueves, pierde lo avanzado del ciclo."* |
| TUT-03 Arriero | Primeras alforjas y animal de carga disponibles | *"Un comunero con alforjas y una mula o un burro es arriero: lleva raciones a las unidades lejanas y se las reparte."* |
| TUT-03b Tambo | Arriero en un tambo | *"Desde el tambo, un arriero puede ir por pólvora; vuelve en unos turnos. También lleva caballos en reata al Establo."* |
| TUT-04 Reclutar | Primeros comuneros neutrales visibles | *"Hay comuneros en este pueblo. Lleva una unidad a su lado para que se sumen; marcharán solos a Tinta."* |
| TUT-05 Convocar | Tomasa Tito Condemayta en un pueblo neutral | *"Tomasa Tito Condemayta puede convocar al pueblo: se suman comuneros y el pueblo queda aliado, enviando gente a Tinta cada cierto tiempo."* |
| TUT-06 Montar / desmontar | Unidad en el Establo o junto a un caballo ensillado | *"Montar da más movimiento. Al desmontar, el caballo queda en la casilla (en un pueblo con Establo propio, se guarda): otra unidad puede usarlo, o los realistas capturarlo si nadie lo cuida. Túpac Amaru cambia de habilidad."* |
| TUT-07 Raciones | Primera unidad fuera de la zona de ciudad | *"Fuera de la ciudad, cada unidad come de lo que carga. Sin raciones avanza una sola casilla por turno. Vuelve al Depósito o busca a un arriero."* |
| TUT-08 Abandono | Primer forrajeo o primer turno sin víveres | *"Forrajear da algo de comida, pero sube el abandono. Si llega al límite, la unidad regresa a su pueblo. Solo las raciones del mando lo reinician."* |
| TUT-09 Micaela | Primera selección de Micaela | *"Micaela Bastidas apoya a quienes están cerca con un modo a la vez: producción, recolección o suministros. Cambiar de modo usa su turno."* |
| TUT-10 Tomar la plaza | Túpac Amaru en la zona de ciudad del Cusco | *"Con Túpac Amaru en la Plaza de Armas y menos de dos unidades realistas en la ciudad, puedes tomarla. También cae si no queda ninguna."* |
| TUT-11 Explorador | Primer equipo de explorador en el Depósito | *"Con manta oscura, soga y morral, un comunero es explorador: ve más lejos y se mueve más, pero no lleva arma. Puede ocultarse."* |
| TUT-12 Ocultarse | Primera selección de un explorador con víveres | *"Pulsa O para ocultarte: el enemigo no te verá mientras tengas víveres. Te descubren si un enemigo llega a tu lado, si atacas o si forrajeas."* |
| TUT-13 Bosque | Primera unidad propia en una casilla de bosque | *"El bosque esconde a quien está dentro, sea de un bando o del otro, salvo que alguien llegue a su lado o dispare desde él. Los realistas también lo usan."* |
| TUT-14 Panel de órdenes | Primera selección de una unidad | *"Abajo a la derecha están las órdenes de la unidad, cada una con su tecla. Clic derecho: acción por defecto (mover, atacar, montar…). Esc cancela."* |
| N-01 Cusco tomado | Vía A / vía B (`01_GDD`) | A: *"Túpac Amaru está en la Plaza de Armas. La ciudad queda en manos del ejército rebelde."* · B: *"No quedan fuerzas realistas en la ciudad."* |
| N-02 Líder se retira | Líder a 0 PV | *"{lider} se retira a Tinta. Volverá en {n} turnos."* |
| N-03 Movilización | Pumacahua usa la habilidad | *"Mateo Pumacahua, cacique de Chinchero, llama a sus auxiliares a la ciudad."* |
| N-04 Revelado | Una unidad propia oculta es descubierta | *"La unidad de {pueblo} ha sido descubierta."* |
| TT-01 Ocultarse (deshabilitado) | Tooltip del botón **O** sin víveres | *"Sin víveres no puede ocultarse. Vuelve al Depósito o busca a un arriero."* |
| TT-02 Bosque | Tooltip de una casilla de bosque | *"Bosque: +{n} defensa y madera. Oculta a las unidades que están dentro."* |
| TT-03 `placement.tileOccupied` | No se puede colocar: casilla con edificio u obra | *"Aquí ya hay un edificio o una obra."* |
| TT-04 `placement.impassableTerrain` | No se puede colocar: laguna | *"No se puede construir sobre el agua."* |
| TT-05 `placement.reliefForbidsBuilding` | No se puede colocar: montaña | *"En la montaña no se construye: es demasiado empinada."* |
| TT-06 `placement.terrainNotAllowed` | Terreno no permitido para ese edificio | *"Este edificio no se puede levantar en este tipo de terreno."* |
| TT-07 `placement.reliefNotAllowed` | Relieve no permitido para ese edificio | *"Este edificio necesita un terreno más llano."* |
| TT-08 `placement.missingResource` | Falta el recurso requerido | *"Falta lo que este edificio necesita en la casilla: maíz para la chacra, un rebaño para el corral."* |

**Eliminados en v2.0:** reclutar con comida, vía de negociación, "se revela 1 posición" (E-01c), "−3 comuneros" (E-02), avisos T27/T29 y evento T32, X-04 (→ F-01b).

## 7. Fichas históricas (texto base)

Cada ficha muestra: título, texto (< 80 palabras), "Qué enseña" y "Fuente" con su nivel. **Reutilizadas del dossier histórico; revisar antes de publicar.**

**FICHA 1 — "Los soldados se van a sus pueblos"** · Disparo: primera unidad que se retira por abandono (E-02b) o E-01c.
> Micaela Bastidas escribe a Túpac Amaru el 6 de diciembre de 1780 y le reprocha la demora: los soldados carecen de mantenimiento y se vuelven a sus pueblos. No manda un ejército profesional. Manda comuneros que dejaron sus chacras y que, si no comen, regresan a ellas. Alimentar a la tropa no es un detalle logístico: es la condición para que la tropa exista.

Enseña: un ejército campesino tiene un límite de tiempo que no depende del enemigo. Fuente: carta de Micaela Bastidas, 6-XII-1780, en Loayza (1945); Walker (2024). **[A]**

**FICHA 2 — "Hondas contra fusiles"** · Disparo: primer combate contra unidad con arma de fuego.
> Los combatientes indígenas pelearon sobre todo con hondas, piedras, lanzas y garrotes. Las escasas armas de fuego y la artillería estaban en manos de criollos y mestizos. Los historiadores discuten cuánto pesó esa diferencia: Lewin la consideró decisiva; Serulnikov sostiene que la derrota se explica sobre todo por razones políticas. La historia también se discute.

Fuente: Vega (2017), pp. 23–25. **[A]**

**FICHA 3 — "La excomunión"** · Disparo: E-04.
> Después de Sangarará, el obispo del Cusco Juan Manuel Moscoso y Peralta excomulgó a Túpac Amaru. El golpe fue grave: sus proclamas invocaban la fe católica y sus seguidores eran creyentes. Las autoridades difundieron además que los rebeldes quemaban iglesias. La guerra también se libró desde el púlpito.

Fuente: Vega (2017), p. 16; Walker (2015). **[A]**

**FICHA 4 — "Indios en los dos bandos"** · Disparo: primer contacto con auxiliares realistas o primera Movilización (N-03), lo que ocurra antes.
> Muchas comunidades y curacas combatieron del lado del rey. Mateo Pumacahua, cacique de Chinchero, fue uno de los jefes realistas más eficaces. No fue simple traición: para un comunero, el campo de batalla era también su campo de cultivo, y elegir bando era una decisión política y de supervivencia. En buena parte, esta fue una guerra entre indígenas.

Fuente: Vega (2017), pp. 17 y 34. **[A]**

**FICHA 5 — "¿Por qué no atacó antes?"** · Disparo: primera ocupación de altura con vista al Cusco.
> Tras Sangarará el Cusco quedó casi indefenso y Túpac Amaru marchó al sur. Los historiadores no coinciden: Campbell señala la necesidad de neutralizar a los curacas del sur; Cahill, su hostilidad hacia los peninsulares; Walker, el peso simbólico de una ciudad que se quería heredar, no destruir. Lewin admitió que no tenía explicación documental.

Fuente: Vega (2017), pp. 26–28. **[A]**

**FICHA 6 — "Los refuerzos de Lima"** · Disparo: E-05.
> Mientras el ejército rebelde crecía, el virrey Jáuregui y el visitador Areche movilizaban tropas desde Lima. Al Cusco llegaron unos mil trescientos hombres de tropa regular, que se sumaron a cerca de tres mil defensores y a miles de auxiliares indígenas. La demora rebelde le dio tiempo al Estado colonial. En esta guerra, el tiempo jugaba para la ciudad.

Fuente: Campbell (1976), recogido en Vega (2017). **[A]**

**Ficha de reserva — "El cura de Urcos"** (**[B]**): solo si se verifica en Walker. Enlaza con la mecánica de detección.

## 8. Finales y cierre

Secuencia: **pantalla del final** (ilustración o cinemática opcional + rótulo + texto) → **pantalla de 2 columnas**: izquierda *"Tu campaña"* (turnos, unidades que se retiraron, turnos sin víveres, pueblos aliados, unidades finales), derecha *"Lo que ocurrió"* (X-01 + X-02) → X-05 → Créditos. Ningún final muestra muertes ni daño a la ciudad.

**[F-01] Final histórico** · Disparo: T60 sin tomar el Cusco. Rótulo: **"Final histórico"**.
> El calendario se agotó y el Cusco sigue en manos realistas. La ciudad, con sus defensores, sus auxiliares indígenas y las tropas llegadas de Lima, resistió. El cerco se levanta y el ejército rebelde se retira. Viviste lo que vivió el ejército rebelde. Mira qué decisiones pesaron más.

**[F-01b] Final histórico — "El ejército se disolvió antes de llegar"** · Disparo: final anticipado (ejército bajo el mínimo de `03_Balance` §3, `DA-41`). Rótulo: **"Final histórico"**.
> Tu ejército se disolvió antes de llegar. Sin comida y lejos de sus chacras, los comuneros regresaron a sus pueblos. Es, en cierto modo, lo que la historia le pidió a Túpac Amaru que evitara: comer, informarse, llegar a tiempo. Mira qué decisión pesó más.

**[F-02] Final alternativo (contrafactual) — "Rápido y decidido"** · Disparo: Cusco tomado antes de T40. Rótulo: **"Final alternativo (contrafactual)"**.
> Lo lograste: actuaste rápido, como pedía Micaela Bastidas, y la defensa de la ciudad cedió antes de que llegaran los refuerzos de Lima. Las fuerzas realistas se retiran y el Cusco, intacto, queda en manos del ejército rebelde. + X-03.

**[F-03] Final alternativo (contrafactual) — "La batalla del Cusco"** · Disparo: Cusco tomado entre T40 y T60 (`DA-39`). Rótulo: **"Final alternativo (contrafactual)"**.
> Lo lograste: tras una lucha larga, tu logística y tu estrategia sostuvieron al ejército aun con los refuerzos de Lima en camino o ya en la ciudad. Las fuerzas realistas se retiran y el Cusco, intacto, queda en manos del ejército rebelde. + X-03.

**[X-03] Línea común de los finales contrafactuales**
> **Esto no ocurrió.** Mira a la derecha lo que sí pasó, y vuelve atrás a tus turnos de hambre y al momento en que decidiste esperar. Los historiadores llevan doscientos años discutiendo por qué él esperó.

**[X-01] Columna "Lo que ocurrió"** (todos los finales):
> José Gabriel Condorcanqui llegó a las alturas del Cusco a comienzos de enero de 1781, con un ejército mucho mayor que el de la ciudad. No asaltó. El 1 de enero habían entrado los refuerzos llegados de Lima; el 2, su vanguardia fue destruida en Saylla. El 10 u 11 de enero levantó el cerco y se retiró. Nunca volvió a estar tan cerca.

*(Fechas del 1 y 2 de enero: **[B]**, verificar.)*

**[X-02] Párrafo sobrio de consecuencias** (sin imágenes ni detalle del suplicio):
> El 5 y 6 de abril de 1781 fue derrotado en Combapata y Checacupe. El 6 de abril fue entregado a las autoridades en Langui. El 18 de mayo fue ejecutado en la Plaza de Armas del Cusco junto a Micaela Bastidas, Tomasa Tito Condemayta y otros. **La rebelión no terminó ahí:** Diego Cristóbal Túpac Amaru la llevó al Collao y tomó Puno en mayo de 1781; en el altiplano aymara, Túpac Katari cercó La Paz. Los últimos jefes fueron ejecutados en 1783.

**[X-05] Cierre institucional** (obligatorio):
> Tungasuca, Sangarará, Pomacanchi y Acomayo existen hoy y tienen población quechua. Consulta la Base de Datos de Pueblos Indígenas u Originarios del Ministerio de Cultura.

🔶 `DA-10`: verificar la ficha concreta de la BDPI antes de citarla.

## 9. Créditos (plantilla)
Equipo (Amaru GameDevs: Calcina Flores, Chahua Charca) · UNSA · Asesoría histórica (por definir) · Fuentes principales (ver `05_Biblia_de_Lore.md` §10) · Agradecimientos institucionales (por definir, `DA-14`).

## 10. Estado del guion

| Bloque | Estado |
|---|---|
| Nota de los autores, prólogo | ✅ borrador (v2.0) |
| Hitos E-00…E-05 | ✅ borrador (E-00: carta pendiente de verificación [B]) |
| Briefings B-00…B-08 | 🟡 borrador; disparos pendientes de `DA-56` |
| Tutoriales y notificaciones | ✅ borrador (v2.0) |
| Fichas 1–6 | ✅ base (del dossier) |
| Finales F-01/F-01b/F-02/F-03 y cierre | ✅ borrador (v2.0) |
| Revisión histórica externa | ⬜ pendiente |
| Revisión de quechua | ⬜ pendiente / no aplica en MVP |
| §12 Catálogo de textos por clave (§12.1–§12.13) | Vigente (31-10; #138, #28, #11). Fuente de los textos que se copian a mano al `TextCatalog`. Cada subsección nueva se cubre con esta fila; solo se actualizan el rango y los Issues. |

## 11. Decisiones abiertas
`DA-05` (¿el jugador es Túpac Amaru?) · `DA-07` (voces/quechua) · `DA-09` (prólogo Sangarará) · `DA-10` (verificar [B], incluida la intimación de E-00) · `DA-14` (contacto institucional) · `DA-56` (objetivos v2: disparos de briefings y condición de preparación de E-01).
Cerradas por v2.0 y reflejadas aquí: `DA-01`, `DA-03`, `DA-04`, `DA-12`, `DA-39`, `DA-41`, `DA-44`.

## 12. Textos de interfaz

Fuente de autor de los textos que el catálogo `TextCatalog` (ScriptableObject en `Data`) copia a mano (decisión 31-10). El código solo transporta claves; el agente de código nunca redacta textos.

### 12.1 Convenciones de claves

- **Formato:** nombre con puntos, p. ej. `res.maiz`, `placement.tileOccupied`, `tooltip.forest`. Los IDs del documento (`E-00`, `TT-01`…) siguen como referencia de lectura; la clave técnica es la de este apartado.
- **Subclaves `base.variante`:** un hito o aviso con varios textos usa la clave base más una variante: `E-00.carta`, `E-01.preparado`, `E-01.noPreparado`, `E-03.rumor`… El asset guarda **solo la clave base** (`E-00`, `E-01`…); quien muestra el texto elige la variante.
- **Parámetros:** entre llaves y en ASCII, sin tildes: `{lider}`, `{pueblo}`, `{n}`, `{comandante}`. Una clave faltante se muestra como `⟦clave⟧`, también en la build (decisión 31-10): la prueba de claves impide que llegue a la demo.
- **Entidades del mismo tipo:** si un texto nombra dos o más entidades del mismo tipo, los parámetros se numeran (`{pueblo1}`, `{pueblo2}`). Si el texto repite la misma entidad, se usa el nombre sin número.
- **Plural:** si un texto con `{n}` cambia con `n` = 1, se añade la variante `.one`; el código la elige cuando `n` = 1.

### 12.2 Nombres de recursos (`res.*`)

| Clave | Texto |
|---|---|
| `res.maiz` | *"Maíz"* |
| `res.papa` | *"Papa"* |
| `res.quinua` | *"Quinua"* |
| `res.trigo` | *"Trigo"* |
| `res.ovejas` | *"Ovejas"* |
| `res.vacas` | *"Vacas"* |
| `res.llamas_alpacas` | *"Llamas y alpacas"* |
| `res.vizcachas` | *"Vizcachas"* |
| `res.frutales` | *"Frutales (capulí y molle)"* |

### 12.3 Tooltips

| ID | Clave | Texto |
|---|---|---|
| TT-01 | `tooltip.hide.noRations` | el de §6 |
| TT-02 | `tooltip.forest` | el de §6 (parámetro `{n}`) |
| TT-03…TT-08 | `placement.tileOccupied`, `placement.impassableTerrain`, `placement.reliefForbidsBuilding`, `placement.terrainNotAllowed`, `placement.reliefNotAllowed`, `placement.missingResource` | los de §6 |
| — | `layer.noResource` | *"No se pueden poner recursos en terreno de ciudad o pueblo."* (editor de mapa y `MapValidator`, decisión 26-11, #154) |

### 12.4 Lugares (`place.*`)

| Clave | Texto |
|---|---|
| `place.cusco` | *"Cusco"* |
| `place.tungasuca` | *"Tungasuca"* |
| `place.tinta` | *"Tinta"* |
| `place.pampamarca` | *"Pampamarca"* |
| `place.surimana` | *"Surimana"* |
| `place.yanaoca` | *"Yanaoca"* |
| `place.combapata` | *"Combapata"* |
| `place.checacupe` | *"Checacupe"* |
| `place.pitumarca` | *"Pitumarca"* |
| `place.cusipata` | *"Cusipata"* |
| `place.quiquijana` | *"Quiquijana"* |
| `place.urcos` | *"Urcos"* |
| `place.huaro` | *"Huaro"* |
| `place.andahuaylillas` | *"Andahuaylillas"* |
| `place.lucre_oropesa` | *"Lucre y Oropesa"* |
| `place.saylla` | *"Saylla"* |
| `place.san_jeronimo` | *"San Jerónimo"* |
| `place.san_sebastian` | *"San Sebastián"* |
| `place.acopia` | *"Acopía"* |
| `place.pomacanchi` | *"Pomacanchi"* |
| `place.sangarara` | *"Sangarará"* |
| `place.marcaconga` | *"Marcaconga"* |
| `place.acomayo` | *"Acomayo"* |
| `place.acos` | *"Acos"* |
| `place.paruro` | *"Paruro"* |
| `place.paccarectambo` | *"Paccarectambo"* |
| `place.rondocan` | *"Rondocán"* |
| `place.colcha` | *"Colcha"* |
| `place.pampacucho` | *"Pampacucho"* |
| `place.chinchero` | *"Chinchero"* |
| `place.anta` | *"Anta"* |
| `place.sacsayhuaman` | *"Sacsayhuamán"* |
| `place.picchu` | *"Picchu"* |
| `place.pisac` | *"Pisac"* |
| `place.ccatcca` | *"Ccatcca"* |

Cada pueblo nuevo creado con el editor de mapa genera `place.<id>` y **necesita su fila en esta tabla**. Hasta tenerla se verá `⟦place.<id>⟧`.

**Decisión 01-11:** cada `place.<id>` lleva como texto el nombre de la columna *Localidad* de `02_LDD` §3, en la forma normalizada (`DA-07`). El `<id>` del pueblo en el mapa debe coincidir con su clave (en minúsculas y sin tildes, como `place.cusco`). **Ids compuestos (decisión 02-11):** `san_jeronimo`, `san_sebastian` y `lucre_oropesa` (una sola zona, *«Lucre y Oropesa»*); el formato del id es `[a-z0-9_]`.

### 12.5 Movimiento y órdenes (`move.*`, `command.*`)

Ningún texto de `move.*` puede revelar lo que el jugador no ve (decisión 26-10). La ruta se calcula solo con lo que el jugador conoce: una unidad enemiga oculta no la bloquea (eso lo resuelve la emboscada).

| Clave | Cuándo aparece | Texto |
|---|---|---|
| `move.outsideMap` | Destino fuera del mapa | *"Fuera del mapa."* |
| `move.sameTile` | Destino = casilla actual | *"La unidad ya está aquí."* |
| `move.noMovementLeft` | Sin movimiento este turno | *"Esta unidad ya no puede moverse este turno."* |
| `move.impassable` | Terreno intransitable | *"No se puede cruzar este terreno."* |
| `move.occupied` | Casilla ocupada por una unidad visible | *"Otra unidad ocupa esta casilla."* |
| `move.noPath` | No hay ruta | *"No hay camino hasta allí."* |
| `move.outOfRange` | La ruta cuesta más de lo que queda (sin parámetros: el costo ya se ve en la vista previa) | *"Demasiado lejos para este turno."* |
| `command.unknownUnit` | La orden se refiere a una unidad que ya no existe | *"Esa unidad ya no está disponible."* |

### 12.6 Valores de parámetros (`commander.*`)

El texto de E-05 usa `{comandante}`. El código elige la clave según la condición de E-05 (§4) y pasa al parámetro el texto ya resuelto. Ningún nombre de personaje va en el código.

| Clave | Texto |
|---|---|
| `commander.aviles` | *"el coronel Gabriel de Avilés"* |
| `commander.reinforcements` | *"el comandante de los refuerzos"* |

### 12.7 Líneas de efecto con parámetros

| Clave | Texto | Parámetros |
|---|---|---|
| `E-01.efecto` | *"Las unidades fuera de la ciudad suman abandono. {pueblo1} y {pueblo2} enviarán menos gente."* | `{pueblo1}`, `{pueblo2}` |

Cuándo se muestra lo decide E-01 (§4); el catálogo solo guarda el texto.

### 12.8 Panel de órdenes (US-30)

| Clave | Texto | Parámetros |
|---|---|---|
| `action.move` | *"Mover"* | — |
| `ui.action.tooltip` | *"{accion} · {atajo} · {razon}"* | `accion`, `atajo`, `razon` |
| `ui.action.tooltipEnabled` | *"{accion} · {atajo}"* | `accion`, `atajo` |
| `ui.order.pickTarget` | *"Elige el objetivo · Esc cancela"* | — |
| `ui.order.confirmTarget` | *"Clic derecho otra vez para confirmar · Esc cancela"* | — |

Valores de los parámetros: `{accion}` recibe el texto ya resuelto de `action.*`; `{razon}` recibe el texto ya resuelto de la razón (`move.*`, etc.); `{atajo}` es la tecla tal como se muestra y **no** es un texto del catálogo. Hay dos tooltips porque una acción habilitada no tiene razón: con dos claves no queda un «·» colgando al final. `ui.order.pickTarget` dice «objetivo» y no «destino» para que sirva también para Atacar y las acciones con objetivo. `ui.order.confirmTarget` es la pista del clic derecho: se muestra en el mismo lugar que `ui.order.pickTarget` y lo reemplaza mientras hay una previsualización activa.

### 12.9 Opciones (ayudas)

| Clave | Texto |
|---|---|
| `ui.options.showHints` | *"Mostrar ayudas"* |
| `ui.options.resetHints` | *"Volver a mostrar ayudas"* |

### 12.10 Turno y calendario (US-11)

| Clave | Texto | Parámetros |
|---|---|---|
| `ui.hud.turn` | *"Turno {n} / {total}"* | `n`, `total` |
| `ui.hud.turnTooltip` | *"Fase {f}: {fase} · {fecha}"* | `f`, `fase`, `fecha` |
| `ui.phase.1` | *"Reunir"* | — |
| `ui.phase.1.date` | *"Diciembre de 1780"* | — |
| `ui.phase.2` | *"Subir el valle"* | — |
| `ui.phase.2.date` | *"Fines de 1780"* | — |
| `ui.phase.3` | *"El cerco"* | — |
| `ui.phase.3.date` | *"Enero de 1781"* | — |
| `ui.calendar.detail` | *"Fase {f} · T {n}/{total}"* | `f`, `n`, `total` |
| `ui.calendar.nextMilestone` | *"Próximo hito: T{turno} (faltan {n})"* | `turno`, `n` |
| `ui.calendar.nextMilestone.one` | *"Próximo hito: T{turno} (falta 1)"* | `turno` |
| `ui.calendar.noMilestone` | *"No quedan hitos"* | — |

### 12.11 Recursos de la reserva (`resource.*`)

| Clave | Texto |
|---|---|
| `resource.comida` | *"Comida"* |
| `resource.comida.short` | *"Com"* |
| `resource.madera` | *"Madera"* |
| `resource.madera.short` | *"Mad"* |
| `resource.metal` | *"Metal"* |
| `resource.metal.short` | *"Met"* |
| `resource.polvora` | *"Pólvora"* |
| `resource.polvora.short` | *"Pól"* |
| `resource.textiles` | *"Textiles"* |
| `resource.textiles.short` | *"Tex"* |

La barra muestra `.short` y el tooltip muestra el nombre completo. Las claves son `resource.<id>`, con el id del futuro `ResourceDefinition`; no se usa `ui.hud.resource.*` ni `res.*` (que son los recursos de casilla, §12.2).

### 12.12 Estadísticas, bando y HUD

| Clave | Texto |
|---|---|
| `ui.stat.hp` | *"PV"* |
| `ui.stat.attack` | *"Ataque"* |
| `ui.stat.defense` | *"Defensa"* |
| `ui.stat.movement` | *"Movimiento"* |
| `ui.stat.range` | *"Alcance"* |
| `ui.stat.vision` | *"Visión"* |
| `ui.stat.rations` | *"Ración {n}/{max}"* |
| `ui.stat.rationTurns` | *"{n} t"* |
| `ui.stat.rationTurns.tooltip` | *"{n} turnos de víveres"* |
| `ui.stat.abandonment` | *"Abandono"* |
| `status.busy` | *"Ocupada"* |
| `ui.faction.rebel` | *"Ejército rebelde"* |
| `ui.faction.realist` | *"Fuerzas realistas"* |
| `ui.hud.noSelection` | *"Selecciona una unidad"* |
| `ui.hud.messages` | *"Mensajes"* |
| `ui.hud.noMessages` | *"Sin mensajes por ahora."* |

### 12.13 Nombres de unidad (`unit.*`)

| Clave | Texto |
|---|---|
| `unit.comunero` | *"Comunero"* |
| `unit.comunero.f` | *"Comunera"* |
| `unit.auxiliar_lanza` | *"Auxiliar indígena (lanza)"* |
| `unit.dragon` | *"Dragón"* |
| `unit.milicia` | *"Milicia"* |
| `unit.soldado_linea` | *"Soldado de línea"* |
| `unit.vigia` | *"Vigía"* |

`unit.<id>` se forma con el `_id` del `UnitDefinition`; cada unidad nueva necesita su fila. `unit.comunero.f` se usa cuando el `UnitVisualSet` de la unidad es de comunera; si no hay variante, se usa la clave base. `auxiliar_lanza` no lleva «de Chinchero»: `06` marca el origen como [B]; cuando se verifique, el curacazgo llegará por datos con la habilidad de Pumacahua (`05` §9).

### 12.14 Editor de mapa (`settlement.*`)

| Clave | Texto |
|---|---|
| `settlement.idInvalid` | *"Id no válido: usa solo minúsculas sin tildes, dígitos y _."* |
| `settlement.idDuplicated` | *"Ya existe un pueblo con ese id."* |

Razones con las que el editor de mapa rechaza el renombrado de un pueblo (#146). El duplicado usa la clave `settlement.idDuplicated`, que `SettlementEditing` ya tenía.

### 12.15 IA realista, habilidades y líderes (`ai.*`, `ability.*`, `leader.*`)

| Clave | Texto | Parámetros |
|---|---|---|
| `ai.rumor.column` | *"Se dice que una columna salió del Cusco hacia el sur."* | — |
| `ai.townAligned` | *"{pueblo} se ha declarado por la corona."* | `pueblo` |
| `ai.lastStand.realist` | *"Pumacahua llama a los pueblos leales a defender el Cusco."* | — |
| `ai.lastStand.rebel` | *"Los pueblos aliados envían a su gente a defender {pueblo}."* | `pueblo` |
| `ability.callTowns` | *"Llamar a los pueblos"* | — |
| `ability.lastStand` | *"Última defensa"* | — |
| `ability.lastStand.tooltip` | *"Una sola vez: los pueblos aliados y de la base envían de inmediato un comunero cada uno a Tinta."* | — |
| `ability.lastStand.unavailable` | *"Solo cuando el enemigo entra en Tinta o Tungasuca."* | — |
| `leader.retreat` | *"{lider} se retira a {pueblo} para reponerse. Volverá en 3 turnos."* | `lider`, `pueblo` |

Fuente: `14_Diseno_de_IA` §12. Los mensajes de la IA solo llegan a Z5a cuando el jugador puede saberlo: `ai.townAligned` al ver el pueblo; `ai.rumor.column` siempre (es un rumor); `ai.lastStand.realist` cuando el jugador tiene una unidad en la zona de ciudad (ahí lo ve).

### 12.16 Objetos (`item.*`)

| Clave | Texto |
|---|---|
| `item.taclla` | *"Taclla"* |
| `item.lazo` | *"Lazo"* |
| `item.martillo` | *"Martillo"* |
| `item.pico` | *"Pico"* |
| `item.hacha` | *"Hacha"* |
| `item.lanza` | *"Lanza"* |
| `item.huaraca` | *"Huaraca"* |
| `item.mosquete` | *"Mosquete"* |
| `item.alforjas` | *"Alforjas"* |
| `item.montura` | *"Montura"* |
| `item.explorador` | *"Equipo de explorador"* |
| `item.caballo_ensillado` | *"Caballo ensillado"* |
| `item.animal_carga` | *"Animal de carga"* |

`item.<id>` se forma con el `_id` del `ItemDefinition` (`Data/Items`); `montura` es la silla del inventario (decisión 26-11, #32). Se muestran en Z4 (equipamiento y montura o animal de la unidad).

### 12.17 Profesiones (`profession.*`)

| Clave | Texto |
|---|---|
| `profession.agricultor` | *"Agricultor"* |
| `profession.pastor` | *"Pastor"* |
| `profession.artesano` | *"Artesano"* |
| `profession.constructor` | *"Constructor"* |
| `profession.formacion_militar` | *"Formación militar"* |

`profession.<id>` se forma con el `_id` del `ProfessionDefinition` (`Data/Professions`). Se muestran en Z4 (decisión 26-11, #32).

### 12.18 Equipar y fabricar (`action.*`, `equip.*`, `building.*`, `craft.*`, `unit.busy`)

| Clave | Texto | Parámetros |
|---|---|---|
| `craft.noWorker` | *"Hace falta un comunero en la casilla del taller"* | — |
| `craft.tileOccupied` | *"Esa casilla ya tiene a alguien trabajando"* | — |
| `action.equip` | *"Equipar"* | — |
| `action.unequip` | *"Desequipar"* | — |
| `action.craft` | *"Fabricar"* | — |
| `equip.busy` | *"Está trabajando: primero deja el trabajo"* | — |
| `equip.changeLimitReached` | *"Ya cambió de equipo este turno"* | — |
| `equip.notInDepot` | *"No queda ese objeto en el Depósito"* | — |
| `equip.alreadyEquipped` | *"Ya lleva ese objeto"* | — |
| `equip.slotEmpty` | *"No lleva nada que desequipar"* | — |
| `building.outOfRange` | *"Debe estar a 1 casilla del edificio"* | — |
| `building.notOwned` | *"Este edificio no es del ejército rebelde"* | — |
| `craft.notHere` | *"Este edificio no fabrica ese objeto"* | — |
| `craft.unknownItem` | *"Ese objeto no se fabrica"* | — |
| `craft.noResources` | *"Faltan recursos: {recursos}"* | `recursos` |
| `craft.slotBusy` | *"El taller ya tiene una orden en curso"* | — |
| `craft.readyIn` | *"Listo en {n} turnos"* | `n` |
| `craft.cancel` | *"Cancelar orden"* | — |
| `craft.cancelNoRefund` | *"Cancelar no devuelve los recursos"* | — |
| `unit.busy` | *"Está ocupada: primero termina o cancela su trabajo"* | — |

Razones y rótulos de equipar y fabricar (#32, decisiones del humano, 26-11). `unit.busy`: cualquier orden de una unidad Ocupada (parte «Ocupada» de TC-CMD-02). El parámetro `{recursos}` de `craft.noResources` lo rellena la interfaz (#33): el Dominio solo devuelve la clave.

### 12.19 Trabajo en bucle (`action.work`, `action.stopWork`, `work.*`)

| Clave | Texto | Parámetros |
|---|---|---|
| `action.work` | *"Trabajar"* | — |
| `action.stopWork` | *"Dejar el trabajo"* | — |
| `work.noTool` | *"Le falta la herramienta: {herramienta}"* | `herramienta` |
| `work.notWorkable` | *"Aquí no hay nada que trabajar"* | — |
| `work.tileOccupied` | *"Esa casilla ya tiene a alguien trabajando"* | — |
| `work.depleted` | *"Ya no queda nada que recoger aquí"* | — |

Razones y rótulos del trabajo en bucle (#9, decisiones del humano, 26-11). La casilla 11 del panel muestra `action.work` si la unidad está libre y `action.stopWork` si está trabajando (convención `action.<id>` de §12.8). Un edificio de otro bando reutiliza `building.notOwned` (§12.18). `work.tileOccupied` tiene el mismo texto que `craft.tileOccupied`: son claves distintas a propósito. El parámetro `{herramienta}` de `work.noTool` lo rellena la interfaz con el nombre del objeto (`item.*`): el Dominio solo devuelve la clave.

### 12.20 Raciones, forrajeo y marcha (`action.*`, `forage.*`, `resupply.*`, `march.*`, `status.*`)

| Clave | Texto | Parámetros |
|---|---|---|
| `action.forage` | *"Forrajear"* | — |
| `action.resupply` | *"Abastecerse"* | — |
| `action.forcedMarch` | *"Marcha forzada"* | — |
| `forage.inCity` | *"En la ciudad se come de la reserva"* | — |
| `forage.moved` | *"Ya se movió este turno: no puede forrajear"* | — |
| `forage.afterMarch` | *"Hizo marcha forzada este turno: no puede forrajear"* | — |
| `forage.already` | *"Ya está forrajeando este turno"* | — |
| `forage.notNeeded` | *"Esta unidad no lleva raciones"* | — |
| `forage.mountain0` | *"En la montaña no se encuentra comida"* | — |
| `resupply.used` | *"Ya se abasteció este turno"* | — |
| `resupply.full` | *"Ya lleva la carga completa"* | — |
| `resupply.noReserve` | *"No queda Comida en la reserva"* | — |
| `march.noRations` | *"Faltan raciones: la marcha forzada cuesta 2"* | — |
| `march.used` | *"Ya hizo una marcha forzada este turno"* | — |
| `move.foraging` | *"Está forrajeando: no puede moverse este turno"* | — |
| `status.supplied` | *"Abastecida"* | — |
| `status.deployed` | *"Desplegada"* | — |
| `status.starving` | *"Sin víveres"* | — |
| `status.foraging` | *"Forrajeando"* | — |

Razones y rótulos de raciones, forrajeo, Abastecerse y marcha forzada (#30, decisiones del humano, 28-11). La casilla 5 del panel muestra `action.forage`, o `action.resupply` cuando la unidad está a ≤ 1 casilla de un Depósito propio; la casilla 8 es `action.forcedMarch`. `forage.mountain0` es un aviso (en la montaña se puede forrajear, da 0), no una razón de rechazo. `forage.notNeeded` sale en las unidades que no consumen raciones (`consumesRations` falso: líderes y realistas en el MVP). Sin víveres, una casilla a más de 1 de distancia se rechaza con `move.outOfRange`. Los `status.*` son los nombres de la fila de estados de Z4 (`13` §4).

### 12.21 Caballos (`action.mount`, `action.dismount`, `horse.*`, `equip.useStable`, `status.mounted`)

| Clave | Texto | Parámetros |
|---|---|---|
| `action.mount` | *"Montar"* | — |
| `action.dismount` | *"Desmontar"* | — |
| `horse.noneNear` | *"No hay un caballo ensillado cerca"* | — |
| `horse.alreadyMounted` | *"Ya va montada"* | — |
| `horse.notSaddled` | *"El caballo no está ensillado"* | — |
| `horse.noSaddle` | *"No hay monturas en el Depósito"* | — |
| `horse.stableFull` | *"El Establo está al tope"* | — |
| `horse.packAnimal` | *"Lleva un animal de carga"* | — |
| `status.mounted` | *"A caballo"* | — |
| `horse.captured` | *"Los realistas se llevaron un caballo suelto"* | — |
| `horse.bred` | *"El Establo crió un caballo nuevo"* | — |
| `horse.breedNoFood` | *"Falta comida para la cría del Establo"* | — |
| `horse.notMounted` | *"No va montada"* | — |
| `horse.justMounted` | *"Acaba de montar: podrá desmontar el próximo turno"* | — |
| `horse.noMovement` | *"Sin movimiento para montar"* | — |
| `horse.allSaddled` | *"Todos los caballos del Establo ya están ensillados"* | — |
| `equip.useStable` | *"Los caballos se montan, no se equipan"* | — |

Razones, rótulos y avisos de los caballos (#34, decisiones del humano y del Planificador, 29-11). La casilla 6 del panel muestra `action.mount` con la unidad a pie y `action.dismount` con la unidad montada. `horse.captured`, `horse.bred`, `horse.breedNoFood` y `horse.stableFull` (con el Establo lleno, una vez) son avisos [D] del Planificador. `equip.useStable` es la razón con la que el Depósito rechaza equipar o desequipar el caballo (decisión del humano, 29-11).
