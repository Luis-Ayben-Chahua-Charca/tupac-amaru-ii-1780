# 01 — GDD: Documento de Diseño de Juego
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.1 (3D low-poly) · **Estado:** 🟡 en revisión · **Fecha:** 30-09-2026
**v2.0:** integra P-01 y P-02 (logística, profesiones, equipamiento, estructura de la partida, turno, economía y combate).
**v2.1 (30-09-2026):** integra P-03 (explorador y ocultación, bosque que oculta, cámara, panel de órdenes y clic derecho contextual, pantallas de menú; nuevo plazo: entrega 30 nov).
**Depende de:** `03_Balance_y_Economia.md` (todos los números), `02_LDD_Diseno_de_Niveles.md` (mapa, pueblos y objetivos), `05_Biblia_de_Lore.md` (hechos históricos), `07_Biblia_de_Arte.md` (colores y representación)

> **Convención de marcas:** **[A]** documentado · **[B]** discutido, verificar · **[C]** tradición/conjetura · **[D]** decisión de diseño. Todo número o regla de este documento es **[D]** salvo que diga otra cosa.
> **Alcance:** 🟢 **Núcleo** (entrega) · 🟡 **Extensión** (solo si M3 se cumple el 11 nov) · 🔵 **Futuro** (después del curso). La estructura de código soporta el Futuro; el contenido se limita al Núcleo.
> **Números:** este documento dice *qué hace* cada mecánica. Los valores viven en `03_Balance` (y en `GameBalanceConfig` y demás assets); aquí solo aparece algún valor de ejemplo. Decisiones abiertas: `🔶 DA-xx`, listadas en `00_INDICE.md`.

## 1. Resumen ejecutivo

| Campo | Valor |
|---|---|
| Título de trabajo | Tupac Amaru II 1780 — *El camino al Cusco* |
| Género | Estrategia por turnos con logística, gestión de recursos y calendario de campaña |
| Plataforma / motor | PC (Windows) · Unity + C# |
| Presentación | **3D low-poly**, cámara en perspectiva con ángulo fijo, casi isométrica (§18.6; `07_Biblia_de_Arte` v2.0) |
| Público | Escolares de secundaria |
| Duración objetivo | **40–60 min** con 60 turnos; **30–45 min** si `turnosPorFase` = 15 (se mide en playtests) |
| Modo | Un jugador, una campaña: 1 mapa (~450 casillas), **60 turnos en 3 fases** |
| Propósito | Juego serio educativo: comprender por qué el ejército rebelde se enfrentó a la logística, la información y el tiempo |
| Episodio histórico | Marcha sobre el Cusco y cerco (13 dic 1780 – ene 1781) |

**Pitch en una frase:** *conduces un ejército campesino hacia el Cusco y descubres, turno a turno, que la comida, la información y el tiempo pesan tanto como las armas.*

## 2. Pilares de diseño

1. **Historia → sistema → decisión → consecuencia → aprendizaje.** Cada mecánica existe porque explica un hecho histórico.
2. **El lugar importa.** Casillas por capas y edificios con habilidades hacen que el jugador decida *dónde* actuar, no solo *qué* hacer.
3. **La logística manda.** Cada unidad es un comunero con una herramienta o un arma; alimentarlo, equiparlo y abastecerlo es la mitad del juego.
4. **Presión de calendario, no de contador de derrota.** 60 turnos con hitos narrativos avisados (estilo Frostpunk); no se impone qué hacer en cada fase y no hay pantalla de derrota.
5. **Guiado, no libre.** Objetivos por fase (propuesta en `02_LDD`, `🔶 DA-56`) orientan sin encerrar.
6. **Respeto.** Los comuneros no son carne de cañón; los auxiliares indígenas del bando realista se identifican por curacazgo y no son "traidores"; nadie "muere" en pantalla: **se retira**; el Cusco no se destruye. Ver `07_Biblia_de_Arte` §8 y `05_Biblia_de_Lore` §9.

## 3. Referencias de diseño
**Civilization VI** (turno libre por unidad, casilla por capas, producción con duración fija, modificadores de combate) · **Frostpunk** (hitos con plazo y aviso previo, consecuencias no letales) · **Warcraft, campañas** (objetivos con verbos concretos, revelados progresivamente) · **Into the Breach** (mostrar qué pasará antes de que pase) · **Ultimate General: Gettysburg** (estrategia histórica acotada) · **Serious games** como Mission US, Attentat 1942 o This War of Mine (aprender por decisiones; fichas contextuales).

## 4. El jugador y su rol 🔶 DA-05

Propuesta: el jugador ocupa el lugar del **mando rebelde** (Túpac Amaru II), con **Micaela Bastidas como voz de la retaguardia** (briefings y cartas) **y como líder jugable** (§12.2). Historiográficamente Micaela fue jefa efectiva de la retaguardia **[A]**. Alternativa: rol abstracto ("el mando"). **Pendiente de decisión.**

## 5. Estructura de la partida 🟢
### 5.1 Calendario de 60 turnos = 3 fases × 20
La partida tiene un **calendario fijo**. Las fases no imponen tareas; el calendario solo dispara hitos y presiones. `turnosPorFase` (L) es configurable (= 20; probar 15): los hitos se expresan en **fracciones de fase** y se mueven solos. La fecha se muestra solo por fase (cierra DA-01).

| Turno | Fórmula | Hito | Efecto (valores en `03_Balance` §3) |
|---|---|---|---|
| **T0** | inicio | **Intimación al Cusco**: un comunero lleva la carta que exige la rendición; no hay respuesta **[B, verificar fecha y contenido]** | Solo texto: "prepárense y consigan información" |
| **T20** | 1 × L | **Cartas de Micaela Bastidas** (avisos en T16 y T18) | Llegan siempre. **Efecto solo si no hubo preparación** (p. ej. pocas posiciones realistas descubiertas): +abandono a los desplegados y −cupo en algunos pueblos |
| **T40** | 2 × L | **Más tropas se van + rumores de refuerzos de Lima** | Si el Cusco no fue tomado: se retiran las unidades con más abandono; aviso de refuerzos |
| **T50** | 2,5 × L | **Llega Avilés** con tropa regular | Aparecen Avilés y sus unidades en el Cusco (§12.3) |
| **T60** | 3 × L | **Fin del calendario** | Si el Cusco no fue tomado → Final 1 (§16) |

### 5.2 Eventos del calendario y de lugar
Estructura común: `condición de cancelación · turno de vencimiento · aviso previo · efecto · ficha histórica`.
**Reglas de justicia:** (1) aviso previo; (2) el efecto se puede evitar o mitigar; (3) consecuencia, no derrota inmediata; (4) se explica por qué ocurrió; (5) incluye una pista para recuperarse.
Además del calendario: **La excomunión** (evento de lugar, al llegar al primer pueblo con iglesia; ficha educativa). Textos en `04_Guion`.

## 6. Estructura del turno (estilo Civ VI) 🟢 — DA-40

Cinco pasos en **orden fijo**; cada uno es un método del Dominio con su prueba. Mismo estado + mismas órdenes = mismo resultado (determinismo).

```text
1. INICIO DE TURNO (automático)
   a. Calendario: hitos y avisos (§5)
   b. Auras: se fija qué unidades están en rango de cada líder (vale todo el turno)
   c. Producción: cada ProductionOrder −1; las que llegan a 0 entregan
   d. Trabajo en bucle y obras: avanzan / entregan (TileWork)
   e. Raciones: consumo según estado (Abastecido de la reserva; Desplegado de su carga)
   f. Abandono: +1 a quien terminó el turno anterior forrajeando o sin víveres; al límite → se retira
   g. Establo (cría), encargos del Tambo, reclutados en marcha, refuerzos de pueblos aliados: avanzan
   h. Se restaura el movimiento; mosqueteros rebeldes "Recargando" → "Listo"
2. FASE DEL JUGADOR (libre)
   Cada unidad, en cualquier orden: mover, atacar, equipar, montar/desmontar, asignar trabajo,
   iniciar producción, forrajear (queda fija), ocultarse, usar habilidades, cambiar modo de Micaela.
   "Terminar turno" avisa si hay unidades sin órdenes.
3. FIN DEL TURNO DEL JUGADOR
   Se resuelven forrajeos · se chequean objetivos · se chequea "Cusco tomado" (§15)
4. FASE REALISTA (IA)
   Patrullas, detección, ataques, Movilización de Pumacahua, refuerzos pasivos (§13)
5. CHEQUEO DE FINAL → si no hay final, turno + 1
```

## 7. Mapa y casillas
### 7.1 Rejilla y escala 🟢 — DA-53
- Rejilla hexagonal (coordenadas axiales), **~450 casillas (≈ 30 × 15)**, tamaño configurable en `MapDefinition`. **20+ casillas** de Tungasuca al Cusco por el camino real; objetivo: **7–10 turnos** de marcha pura (se mide en greybox antes de congelar el mapa; 🔶 con los valores actuales salen ~4, ver `03_Balance` §6.1).
- **Escala abstracta:** comprime el campo vacío y agranda los asentamientos (pueblos ~3 casillas; Cusco 7–9, la zona más grande). Se respetan posiciones relativas, el Vilcanota, el camino real y las lagunas. Cartel en pantalla: *"Mapa a escala libre"*.
- El mapa se **dibuja a mano** con el editor de Unity (pincel por capa), sin datos reales de elevación (DA-29). Distribución de zonas, pueblos y cupos: `02_LDD`.

### 7.2 Casilla por capas 🟢 — DA-48
Una sola clase `Tile`; el "tipo" de casilla es la combinación de capas, no una subclase.

| Capa | Valores | Qué define |
|---|---|---|
| **Terreno base** | Valle (cultivable), Pradera/pajonal, Puna, Laguna, Ciudad | Costo base, forrajeo, qué se puede construir |
| **Relieve** | Plano · Colina · Montaña | Movimiento, defensa, **visión** (§7.4) |
| **Cobertura** | Ninguna · Bosque | Madera (stock finito), +1 defensa, **ocultación** (§7.5) |
| **Recurso** | Maíz, ovejas, vacas, llamas/alpacas, vizcachas, **frutales (capulí y molle)**… (DA-51) | Qué trabajo se puede hacer |
| **Ríos (aristas)** | Máscara de 6 aristas con río por casilla, simétrica entre vecinas | Cruzar la arista cuesta +1; atacar a través de ella da −2 al atacante (decisión 07-10) |
| **Camino** | Ninguno · Sendero · Camino real | Reduce el costo; se dibuja solo (centro + un rayo por conexión) |
| **Edificio** | Instancia de `BuildingDefinition` (§11) | Habilidades disponibles |
| **Obra** | Construcción en curso (estructura 🟢; construir en partida 🟡) | Se convierte en edificio al terminar |
| **Zona de asentamiento** | Casillas marcadas como "dentro" de Tinta, del Cusco o de un pueblo | Estado *Abastecido*, auras de ciudad, control territorial, Tomar el Cusco |
| **Fortificación** | `defenseBonus` de la casilla | Cusco +2, Sacsayhuamán +3 (DA-49) |

- La laguna es intransitable (p. ej. **Laguna de Pomacanchi [A: existe; D: intransitable]**). En montaña no se construye.
- **El río no es un terreno ni una casilla** (decisión 07-10-2026): va sobre las **aristas** entre casillas, y las casillas a ambos lados conservan su terreno. No bloquea la visión y puede terminar en una laguna.
- Cada `BuildingDefinition` declara `allowedTerrains`, `allowedReliefs` y, si aplica, un recurso requerido (el corral requiere rebaño). Un tambo en colina es solo un dato (y gana +1 de visión por la regla de colina).

### 7.3 Movimiento 🟢 — DA-21
- Puntos de movimiento por unidad (según equipamiento, montura y auras); costo por casilla = terreno + relieve (colina +1; montaña lenta pero transitable), reducido por el camino (**camino real −25 %, sendero −25 %, mín. 0,5**; decisión 04-11). Costos en `03_Balance` §6.
- **Cruzar un río:** pasar de una casilla a otra por una arista con río cuesta **+1** [D]. Si el **camino real** cruza esa arista (puente o vado), **no hay recargo**.
- **Previsualización obligatoria:** ruta A*, costo y casillas alcanzables antes de confirmar.
- **Marcha forzada:** gastar raciones de la carga para ganar movimiento extra ese turno (ej.: 2 raciones → +50 %).
- **Sin víveres:** solo 1 casilla por turno.
- **Una unidad por casilla** (decisión 17-10) [D]: cada casilla tiene como máximo **una unidad** (comunero, arriero, líder o realista). Se puede **atravesar** una casilla con una unidad **aliada**, pero no terminar el movimiento en ella; una casilla con enemigo **visible** no se puede atravesar (la emboscada con enemigo no visto sigue la regla de §7.5). Los **caballos sueltos** y los animales del corral son marcadores, no unidades: comparten casilla. Una unidad que aparece (reclutamiento, *Convocar*, pueblo aliado, refuerzo realista) lo hace en la casilla libre más cercana de su pueblo o zona.

### 7.4 Visión y niebla de guerra 🟢
| Relieve | Visión |
|---|---|
| Plano | Radio base de la unidad |
| Colina | **+1** |
| Montaña | **+2 y ve por encima de todo** |

- **La montaña bloquea la visión** de quien está más abajo: se traza la línea hexagonal observador → casilla; se bloquea si una casilla intermedia es montaña y el observador no está en montaña.
- Niebla en 3 estados: no explorada · explorada (último estado conocido) · visible. La información **no es un número**: es visión + alerta realista; en la historia hubo espías, curas, arrieros y centinelas **[A]**.
- **Cada bando tiene su propio mapa de visibilidad** (`VisibilityMap` por bando): la IA realista solo conoce las unidades rebeldes que ve su bando (§13).
- 🟢 Después de la visión se aplica la **ocultación** (bosque y explorador, §7.5). Reemplaza la idea 🟡 anterior de "el bosque bloquea la visión desde el plano": ocultar unidades es más simple que bloquear la línea de visión y enseña lo mismo.

### 7.5 Ocultación 🟢 — 🔶 DA-59
Filtro (`Concealment`) que se evalúa **después** de la visión. Una unidad oculta **no se muestra** al enemigo, **no se puede atacar** y la IA **no la conoce**. Valores en `03_Balance` §6.4.

**Ocultarse** (habilidad del explorador, §10.2):
| Regla | Detalle [D] |
|---|---|
| Activar | Acción del explorador, sin costo de movimiento; antes o después de mover |
| Condición | Mientras tenga **víveres en su carga** (*Desplegado* con carga > 0, o *Abastecido*). *Sin víveres* → se revela y no puede ocultarse |
| Se revela si… | 1) una unidad enemiga está **adyacente**, en cualquier momento del turno de cualquier bando; 2) **ataca**; 3) **forrajea** (solo ese turno: vuelve a ocultarse sola al turno siguiente si cumple la condición) |
| Moverse oculto | Permitido; **sin marcha forzada**. Si la IA intenta atravesar su casilla, se detiene en la casilla anterior (queda adyacente → la revela) |
| Contrajuego 🔶 | El **vigía** realista detecta ocultos a corta distancia (`03_Balance` §6.4; probar con y sin) |
| Visual | El jugador ve su unidad oculta semitransparente con un icono de ojo cerrado (`07_Biblia_de_Arte`) |

**Bosque que oculta** (cobertura, ambos bandos): una unidad en una casilla con **Bosque** no es visible para el enemigo, **salvo** que 1) haya una unidad enemiga **adyacente**, o 2) haya **atacado** a distancia: entonces queda visible hasta el final del **siguiente turno enemigo** (así se le puede responder). El bosque sigue dando +1 de defensa y madera. La IA también lo usa (emboscadas realistas, `02_LDD` §4).
- Nota histórica **[B]**: no conocemos combates en bosques en esta campaña y los bosques de la sierra eran pequeños (queñuales, alisos; sin eucaliptos). El bosque que oculta es una **abstracción de la cobertura** (bosquecillos, quebradas, matorrales) **[D]**.
- 🟡 Extensión: *emboscada*, bono de ataque al atacar desde oculto.

## 8. Raciones, estados, abandono y forrajeo 🟢 — DA-21

| Estado | Dónde | Consumo | Movimiento |
|---|---|---|---|
| **Abastecido** | Dentro de la zona de ciudad rebelde (o bajo *Maestra de suministros*) | Reducido, de la **reserva general** | Normal |
| **Desplegado** | Fuera de la ciudad, con raciones | Completo, de **su carga** (tope por unidad) | Normal |
| **Sin víveres** | Carga = 0 | — | 1 casilla/turno |

- **Recargar raciones:** en el Depósito (a 1 casilla), con el Arriero (*Repartir*) o con habilidades de Micaela.
- **Forrajeo:** la unidad **no se mueve** ese turno y obtiene raciones según la casilla; un trabajador con taclla/lazo obtiene más que una unidad armada. La montaña da 0. Tabla en `03_Balance` §7.3.
- **Abandono:** +1 por cada turno que termina **sin víveres** o **forrajeando**. No sube mientras la unidad come de la carga que le dio el mando. **Solo se reinicia** al recibir raciones **del mando** (Depósito, Arriero, Micaela). Al llegar al límite (ej.: 4) la unidad **se retira a su pueblo** (−1 cupo permanente).
- UI: cada unidad muestra estado de ración, carga y abandono (§18).

## 9. Recursos 🟢 — DA-23

| Recurso | Uso | Fuente |
|---|---|---|
| **Comida** | Raciones y reserva | Chacras, corrales, rebaños, caza, forrajeo |
| **Madera** | Astas, herramientas, monturas, construcción | Tala en bosque (stock finito) |
| **Metal** | Puntas, herramientas, mosquetes, monturas, alforjas | **Casa del corregidor** (lotes limitados) + stock inicial |
| **Pólvora** | Mosquetes | Stock inicial (cajón de Tinta **[B]**) + **encargo** del Tambo. **No se produce** |
| **Textiles** | Huaracas, lazos, alforjas, monturas | **Obraje** y el **Corral de Tinta** (decisión 26-11) |

- **Objetos** (armas, herramientas, monturas, alforjas) se guardan en el **Depósito** como inventario, no como recurso numérico.
- Reserva inicial de Tinta y rendimientos: `03_Balance` §7.4 y §7.5. El metal y la pólvora son escasos a propósito: no alcanzan para armar a todos (el mosquete lo limita la pólvora, cierra DA-02).
- No se usa metal de campanas (línea roja de representación).

## 10. Unidades
### 10.1 Composición 🟢
`Unidad = Comunero + Equipamiento (1) + Montura/animal (0–1) + Profesión (0–1) + Talento (0–1, 🟡)`

No hay tipos de unidad fijos: **lo que lleva define lo que hace**. No se usa "infantería": los comuneros no eran soldados profesionales. Escala: 1 unidad ≈ 1 000 personas **[D]**. Equipar/desequipar: en el **Depósito** o a 1 casilla de él.

### 10.2 Equipamiento → trabajo
| Equipamiento | Trabajo / rol | Nivel |
|---|---|---|
| **Taclla** (chaquitaclla) | Cosechar chacras | 🟢 |
| **Lazo** | Corrales y rebaños (textil solo en el Corral de Tinta) | 🟢 |
| **Martillo** | Fabricar en la herrería | 🟢 |
| **Hacha** | Talar bosque (§11.3) | 🟢 |
| **Pico** | Desmantelar la casa del corregidor; construir 🟡 | 🟢 / 🟡 |
| **Lanza** | Cuerpo a cuerpo (rango 1) | 🟢 |
| **Huaraca** (honda) | A distancia (rango 2, daño bajo); arma rebelde por excelencia **[A]** | 🟢 |
| **Mosquete** | A distancia (rango 2, daño alto); el rebelde **recarga** (§14) | 🟢 |
| **Alforjas** + animal de carga | Arriero (§10.5) | 🟢 |
| **Equipo de explorador** (manta oscura, soga, morral) | Explorador: ver lejos y moverse sin ser visto | 🟢 |

**Explorador** (P-03, 🔶 DA-59) = comunero + equipo de explorador (se fabrica en el Obraje). Da **visión amplia** y **+movimiento**, resta ataque (no lleva arma) y habilita **Ocultarse** (§7.5). Valores: `03_Balance` §4.2.

Sin arco (DA-26). Costos de fabricación: `03_Balance` §7.7. Estadísticas de combate por equipamiento: `03_Balance` §4.2 y §9 (`🔶 DA-58`).

### 10.3 Profesiones — DA-24
| Profesión | Herramienta | Efecto (valores en `03_Balance` §4.4) | Nivel |
|---|---|---|---|
| Agricultor | Taclla | Más cosecha y forrajeo en chacra (también armado) | 🟢 |
| Pastor | Lazo | Más rendimiento en corrales y rebaños (la exploración es del **equipo de explorador**, §10.2) | 🟢 |
| Artesano | Martillo | −1 turno al fabricar (mín. 1) | 🟢 |
| Constructor | Pico | −1 turno al construir y extraer metal; construye caminos, tambos y herrerías improvisadas | 🟡 |
| *Formación militar* | — | Solo realistas: +ataque, +defensa, sin recarga | 🟢 |

- 🟢 Las profesiones vienen **fijas** en las unidades iniciales. 🟡 Se adquieren tras varios turnos en el mismo trabajo.
- 🟡 **Talentos** (Puntería, Buena vista; luego Destreza manual, Equitación): 1 por unidad, azar con semilla.

### 10.4 Caballos como entidad 🟢 — DA-34
El caballo es una **entidad propia** que está **en el Establo**, **montado** o **suelto** en una casilla (ensillado).

| Acción | Dónde | Efecto |
|---|---|---|
| **Ensillar** | Establo, con montura del Depósito | El caballo queda ensillado para siempre |
| **Montar** | Establo o casilla propia/adyacente a un caballo suelto; exige movimiento > 0 (decisión del humano, 29-11) | Movimiento de jinete; consume el movimiento restante y deja `mountMoveBonus` (2) para el resto del turno (decisión del humano, 29-11). En el turno en que montó no puede desmontar; después de desmontar puede volver a montar si le queda movimiento (decisión del humano, 29-11) |
| **Desmontar** | Cualquier casilla; no cuesta movimiento, pero el movimiento que queda se limita al de a pie (decisión del humano, 29-11) | Dentro de la zona de un pueblo con Establo propio, el caballo se guarda solo en el Establo; en otra casilla queda suelto allí |
| **Llevar en reata** (#35) | Arriero a 1 casilla | Hasta 2 caballos (movimiento del arriero −1); los suelta o los guarda en el Establo |

- **Relevo en el frente:** una unidad desmonta y otra monta el mismo caballo.
- **Un ataque por unidad y turno** (decisión del humano, 29-11): montar o desmontar no reinicia ese límite (no se ataca a caballo, se desmonta y se vuelve a atacar). Es de la unidad, no del caballo: en un relevo, la otra unidad sí puede atacar.
- **Captura:** un caballo suelto sin unidad propia a 1 casilla lo captura el realista que entre en su casilla: **sale del mapa** (decisión del humano, 29-11). En el Establo no se captura.
- **Cría** en el Establo (cuesta comida, con tope). Los caballos **no consumen raciones**. Los realistas solo usan caballos y su IA no desmonta.

### 10.5 Arriero y encargos 🟢 — DA-22, DA-31
- **Se forma con** comunero + **alforjas** + **animal de carga** (burro o mula del Corral de Tinta, estético). José Gabriel Condorcanqui era arriero **[A]**; la carga en los Andes iba a lomo de mula y llama **[A: Sica; extrapolación: B]**.
- Mucho movimiento y carga grande. **Repartir:** llena la carga de las unidades adyacentes, 1 vez por turno, y **reinicia su abandono**.
- **Encargo de pólvora (Tambo):** el arriero acepta el encargo → sale del mapa → vuelve N turnos después con pólvora. **Un encargo a la vez por tambo.** Si la alerta realista supera un umbral, el encargo se retrasa (tensión sin azar). Los realistas no tienen arrieros.

## 11. Edificios y trabajo
### 11.1 Edificios con lista de habilidades — DA-27, DA-31
`BuildingDefinition` = terrenos y relieves permitidos + costo/turnos de construcción + **lista de habilidades** (puede estar vacía) + prefab. Agregar una habilidad = agregar un elemento a la lista.

| Edificio | Habilidades | Nivel |
|---|---|---|
| Chacra | Trabajo en bucle (Comida; taclla) | 🟢 |
| Corral | Trabajo en bucle (Comida; + Textil solo en el Corral de Tinta; lazo) · Entregar animal de carga | 🟢 |
| Rebaño / caza (recurso en casilla) | Trabajo en bucle (Comida; vizcachas: cualquier unidad, a su carga) | 🟢 |
| Frutales (recurso en casilla: capulí y molle) | **Recolectar** (decisión 14-10): trabajo en bucle, cualquier unidad sin herramienta, Comida **a su carga**, stock finito por casilla; **no sube el abandono** (es trabajo, no forrajeo): alternativa al forrajeo para unidades desplegadas | 🟢 |
| Bosque (cobertura) | Talar (hacha) | 🟢 |
| **Depósito** (almacén + despensa) | Equipar · Reabastecer (a 1 casilla) · Inventario | 🟢 |
| Herrería | Fabricar (1 ranura) | 🟢 |
| Herrería improvisada | Fabricar (+1 turno; más ranuras en paralelo) | 🟡 |
| Establo | Guardar · Ensillar · Montar · Cría | 🟢 |
| Obraje | Trabajo en bucle (Textil) · Fabricar lazo/huaraca/equipo de explorador | 🟢 |
| Casa del corregidor | Desmantelar (Metal por lotes; pico o martillo) | 🟢 |
| Tambo / posta | Encargo de pólvora (arriero) · Mensajes | 🟢 inicial · 🟡 construir más |
| Pueblo | Neutrales para reclutar; control territorial | 🟢 |
| Base de mando (Tungasuca) | Briefings y cartas | 🟢 |
| Iglesia / capilla | **Solo visual** (lista vacía); dispara el evento de la excomunión | 🟢 |
| Edificios aleatorios por partida | — | 🔵 |

**Regla de justicia:** una habilidad que no puede usarse (faltan recursos, herramienta, ranura) se muestra **deshabilitada con la razón**, nunca oculta.

### 11.2 Trabajo en bucle (`TileWork`) 🟢 — DA-46
- Una unidad con la herramienta adecuada se **asigna** a una casilla de producción y trabaja **en bucle** hasta que el jugador la reasigne.
- El **progreso vive en la casilla**: `TileWork { worker, cycleTurns, progress, yieldSnapshot }`. Ciclos y rendimientos: `03_Balance` §7.5 (ej.: chacra, ciclo de 3 turnos, +8 Comida).
- **Anti-abuso:** (1) el rendimiento se calcula **al iniciar el ciclo** y se guarda en `yieldSnapshot`; (2) si el trabajador se va o se cambia, el progreso **vuelve a 0**; (3) **un trabajador por casilla**; (4) el trabajador queda **Ocupado**: no se mueve ni combate (puede dejar el trabajo cuando quiera, perdiendo el progreso).

### 11.3 Tala 🟢 — DA-47
Requiere **hacha**. Cada bosque tiene un **stock de madera** (definido en el editor). Al agotarse, el bosque **sigue existiendo** (cobertura, defensa, ocultamiento) pero no rinde más. 🟡 Regeneración lenta hasta el tope.

### 11.4 Órdenes de producción (`ProductionOrder`) 🟢 — DA-42
- Al crear la orden: se **descuentan los recursos** y se fija `totalTurns = max(1, base − bonos)` (Artesano, *Maestra logística*…) **una sola vez**. Luego `remaining` baja 1 en cada inicio de turno.
- Los cambios posteriores (Micaela se aleja o llega) **no afectan** a órdenes iniciadas: premia planificar. Sin reembolso al cancelar (DA-18).
- Cada edificio de fabricación tiene **N ranuras** (Herrería 1). 🟢 Una orden por ranura · 🟡 cola encadenada estilo Civ.
- La previsualización muestra "Listo en N turnos" ya con bonos. `ActionQueue` puede seguir como mecanismo interno común de `ProductionOrder` y `TileWork`.

## 12. Reclutamiento y líderes
### 12.1 Reclutamiento: tres fuentes 🟢 — DA-37, DA-50
| Fuente | Cómo | Ritmo |
|---|---|---|
| **Contacto** | Cada pueblo tiene comuneros **neutrales** (su cupo), visibles al explorarlo. Cualquier unidad propia que llega a su lado los recluta | Según exploración |
| **Tomasa Tito Condemayta** | Habilidad **"Convocar"** en un pueblo neutral: recluta varios comuneros de su cupo y lo vuelve **aliado** (con recarga) | Activo |
| **Pueblos aliados** | Envían **1 comunero cada 5 turnos** a Tinta mientras les quede cupo | Pasivo |

Los reclutados marchan solos a Tinta (con movimiento extra) y allí se equipan. Sustituye al "reclutar con comida": recompensa explorar y visitar pueblos. Cupos: `02_LDD` §3 y `03_Balance` §8.1 (cierra DA-11).

### 12.2 Líderes rebeldes 🟢 — DA-28, DA-32
Reglas comunes: unidades únicas; **nunca mueren**: a 0 PV **se retiran** a Tinta y vuelven tras 3 turnos con la mitad de PV (`14` §10); pueden montar como cualquier unidad; las auras se fijan al inicio del turno (§6, paso 1b).

| Líder | Forma / modo | Efecto |
|---|---|---|
| **Túpac Amaru II** | **A pie — Defensor acérrimo** | +ataque y +defensa a unidades en rango corto (1) |
| | **A caballo — Líder carismático** | +movimiento a unidades en rango 2 |
| | Habilidad **"Tomar la plaza"** | Vía A de tomar el Cusco (§15) |
| **Micaela Bastidas** (un modo activo; cambiar consume su acción; alcance 2) | **Maestra logística** | Herrería, obraje y casa del corregidor cercanos: −1 turno (mín. 1) |
| | **Maestra de la recolección** | Chacras y corrales cercanos: +rendimiento por ciclo |
| | **Maestra de suministros** | Unidades cercanas consumen como *Abastecidas* y su abandono no sube |
| | Habilidad **Última defensa** (1 vez por partida) | Si una unidad realista entra en la zona de Tinta o de Tungasuca: cada pueblo aliado y cada pueblo de la base con cupo envía 1 comunero a Tinta (`14_Diseno_de_IA` §9.1). No es un cuarto modo ni consume su acción de cambio de modo |
| **Tomasa Tito Condemayta** | Reclutadora y exploradora (mucha visión y movimiento) | "Convocar" (§12.1). Cacica de Acos con fuerza propia **[A]** |

El caballo es el selector de la forma de Túpac Amaru (no hay modos aparte). Micaela: jefa de la retaguardia, organizaba abasto, reclutamiento y salvoconductos **[A]**.

**Líder a 0 PV** (`14_Diseno_de_IA` §10): se retira a Tinta (si no es rebelde, a Tungasuca; si ninguno lo es, al pueblo rebelde más cercano) y queda 3 turnos fuera de juego, sin acciones ni auras; vuelve con la mitad de sus PV. No hay derrota por perder a Túpac Amaru.

### 12.3 Líderes realistas (IA) 🟢 — DA-35, DA-36
| Líder | Habilidad | Efecto |
|---|---|---|
| **Mateo Pumacahua** | **Movilización** (activa, recarga, máx. 3 usos) | Si quedan pocos realistas en la zona de ciudad del Cusco, aparecen 2 **auxiliares de Chinchero** (lanza) **[A: comandaba auxiliares indígenas]**. Se presenta con su curacazgo y su ficha antes del primer contacto |
| | **Lealtad a la corona** (pasiva) | +1 defensa a sus unidades en la zona de ciudad |
| | **Llamar a los pueblos** (activa, recarga 6) | Saca hasta 2 defensores de los pueblos alineados para formar un contingente o completar una columna (`14_Diseno_de_IA` §8) |
| | **Última defensa** (activa, 1 vez por partida, desde T40) | Cuando una unidad rebelde entra en la zona de ciudad del Cusco, los defensores de los pueblos alineados y los sobrantes de Oropesa y Paruro marchan al Cusco (`14_Diseno_de_IA` §8) |
| **Gabriel de Avilés** | **Comandante del ejército realista** (pasiva, llega en T50) | +3 ataque a realistas en la zona de ciudad (config; probar +5) |

**Líder realista a 0 PV** (`14_Diseno_de_IA` §10): se retira al Cusco y queda 3 turnos fuera de juego; vuelve con la mitad de sus PV.

## 13. IA realista 🟢 (esquema)
Diseño detallado: `14_Diseno_de_IA`. Reglas mínimas del Núcleo:
- **La IA no hace trampa:** usa el mapa de visibilidad de su bando + la ocultación (§7.4–§7.5); solo conoce las unidades rebeldes que ve.
- **Patrullas** en rutas fijas del `02_LDD`; **detección** por visión (sube la alerta, que retrasa encargos y activa respuestas).
- **Defensa** del Cusco y de pueblos realistas; ataque a unidades rebeldes a su alcance; **captura** de caballos sueltos.
- **Habilidades de los líderes realistas:** *Movilización*, *Llamar a los pueblos* y *Última defensa* (§12.3); las demás son pasivas (`14` §8).
- **Refuerzos pasivos (DA-55):** cada pueblo realista **con guarnición** genera 1 unidad cada 8 turnos, tope 3 vivas por pueblo. **Se corta al tomar el pueblo** (objetivo secundario con sentido). Generan **Oropesa y Paruro** (desde T8); **Chinchero no genera** (su aporte es la Movilización) y **el Cusco tampoco** (sus refuerzos son la Movilización y Avilés). Guarniciones iniciales: `03_Balance` §10.1; refuerzos: §10.2. Qué pueblos eran realistas y su guarnición: `🔶 DA-57` **[B]**.
- **Mínimo del Cusco:** en la zona de ciudad quedan siempre ≥ 4 unidades más Pumacahua; nada sale si lo deja por debajo (`14_Diseno_de_IA` §3).
- **Alinear pueblos:** desde T6, cada 5 turnos un contingente de ≥ 2 unidades pasa 2 turnos sin rebeldes en un pueblo neutral y lo vuelve Realista; deja 1 defensor; es reversible (`14_Diseno_de_IA` §5).
- **Columnas a Tungasuca:** salen en T12 y T26 (ninguna desde T40) con 4 unidades por el camino real; el jugador recibe un rumor 1 turno después (`14_Diseno_de_IA` §6).
- **Llamar a los pueblos:** Pumacahua saca hasta 2 defensores de los pueblos alineados; recarga 6 (`14_Diseno_de_IA` §8).
- **Última defensa:** 1 vez por partida; Pumacahua desde T40 con un rebelde en la zona de ciudad, Micaela con un realista en Tinta o Tungasuca (`14_Diseno_de_IA` §8 y §9.1).

## 14. Combate 🟢 — DA-43 (estilo Civ VI, determinista)

`Daño = max(1, Ataque + bonos del atacante − Defensa − bonos del defensor)`. Estadísticas base por **equipamiento** (y *Formación militar*) en `03_Balance` §4.2–§4.6 (`🔶 DA-58`).

| Modificador | Efecto |
|---|---|
| **Relieve** | Defensa: colina +1, montaña +2 para el defensor; +1 al ataque a distancia desde más alto |
| **Bosque** | +1 defensa (el jinete defiende peor en bosque) |
| **Fortificación** | `defenseBonus` de la casilla: Cusco +2, Sacsayhuamán +3 |
| **Río en la arista** | −2 al atacante que ataca **a través de** una arista con río, solo entre casillas adyacentes (a distancia ≥ 2 no aplica) |
| **Fortificado** | +1 defensa si la unidad no se movió el turno anterior |
| **Flanqueo** | +1 ataque por cada aliado adicional adyacente al objetivo |
| **Jinete** | Bono de carga si se movió ≥ 2 casillas antes de atacar |
| **Líderes y auras** | §12 (Defensor acérrimo, Lealtad a la corona, Comandante) |
| **Recarga** | Mosquetero **rebelde**: tras disparar queda "Recargando" y dispara 1 de cada 2 turnos. El realista no recarga (DA-25) |

- Sin azar; la previsualización muestra el daño esperado de ambos lados. A 0 PV la unidad **se retira** (no muere): la rebelde vuelve a su pueblo (−1 cupo); la realista sale del mapa.
- Base: armamento escaso, altura, número y detección decidían los combates **[A/B]** (`05_Lore`).

## 15. Control territorial y Tomar el Cusco 🟢
### 15.1 Control territorial — DA-54
El borde de la zona de asentamiento muestra quién la controla, con **color + forma** (anti-daltonismo). Colores como datos en `FactionDefinition`; paleta en `07_Biblia_de_Arte` §3.

| Estado | Color | Forma |
|---|---|---|
| Cusco (objetivo) | Ocre dorado | Borde doble + estrella (relleno índigo mientras sea realista) |
| Pueblo realista | Índigo `#2F4B7C` | Continuo + rombo |
| Pueblo neutral | Gris | Punteado |
| Pueblo neutral aliado | Terracota claro | Rayas + icono de comunero |
| Pueblo rebelde | Terracota `#A5533A` | Continuo + círculo |

Condición para que un pueblo realista pase a rebelde ("tomar el pueblo", que corta sus refuerzos, §13): propuesta [D] en `02_LDD`, pendiente con `🔶 DA-56`.

### 15.2 Tomar el Cusco — DA-38 (se comprueba al final del turno del jugador)
| Vía | Condición |
|---|---|
| **A. Proclamación en la plaza** | Túpac Amaru en la **Plaza de Armas**, quedan **menos de 2** realistas en la zona de ciudad y usa **"Tomar la plaza"** |
| **B. Ciudad despejada** | **Ninguna** unidad realista en la zona de ciudad (vencidas o retiradas) |

**Regla dura [A→D]:** la ciudad no se destruye ni se arrasa (invariante I1). No hay vía "negociación" (cierra DA-03).

## 16. Finales 🟢 — DA-39, DA-41, DA-44 (cierra DA-12)

| Final | Condición | Rótulo |
|---|---|---|
| **1 — Pumacahua y Avilés repelen el cerco** | Llega T60 sin tomar el Cusco | **"Final histórico"** |
| **2 — Rápido y decidido** | Cusco tomado **antes de T40** | "Final alternativo (contrafactual)" |
| **3 — La batalla del Cusco** | Cusco tomado **de T40 a T60** | "Final alternativo (contrafactual)" |

- **Final anticipado (sin pantalla de derrota):** si el ejército queda por debajo de N unidades (config) o se retira todo lo desplegado sin poder rehacerse, la partida salta al **Final 1** con variante "el ejército se disolvió antes de llegar". Evita el soft-lock de aburrimiento (invariante I10).
- Los finales 2 y 3 celebran la partida ("Lo lograste…") y luego muestran lo que ocurrió. El final 1 no es "perder": "Viviste lo que vivió el ejército rebelde" + qué decisiones pesaron.
- `EndingDefinition`: textos, rótulo, condición, **ilustración** (siempre) y **cinemática opcional** (saltable; `🔶 DA-20`).

**Pantalla de cierre (2 columnas, sin puntaje, sin música épica):** izquierda **Tu partida** (turno de toma o fin, unidades, turnos sin víveres, unidades retiradas por abandono, detección); derecha **Lo que ocurrió** (`04_Guion` §8). Cierre institucional: Tungasuca, Sangarará, Pomacanchi y Acomayo existen hoy y tienen población quechua.

## 17. Objetivos v2 🟢 — 🔶 DA-56
Los 8 objetivos en 3 actos se **reemplazan** por **objetivos por fase** alineados con el calendario (la fase 1 enseña explorar, equipar, cosechar, formar un arriero y reclutar). La propuesta, sus condiciones y los objetivos secundarios (p. ej. tomar pueblos realistas para cortar refuerzos) están en `02_LDD` §7; briefings en `04_Guion`.
Reglas de UI: un objetivo principal y, como máximo, uno secundario visibles; los siguientes se revelan al avanzar. El calendario llega a un final aunque no se cumplan los objetivos.

## 18. Controles, cámara e interfaz
### 18.1 Controles (PC) 🔶 a validar en pruebas
| Acción | Entrada |
|---|---|
| Seleccionar unidad · edificio · casilla con recurso extraíble (**decisión 22-10**) | Clic izquierdo. Solo se seleccionan **unidades, edificios y casillas exploradas con un recurso extraíble** (el bosque cuenta por la madera); el resto de casillas **se consulta con el cursor encima** (tooltip: costo de movimiento y recurso; «No explorado» si no se ha explorado). El picking de la cámara (`HexClicked`) no cambia: solo deja de seleccionar casillas sin nada seleccionable. **Clic izquierdo en algo no seleccionable deselecciona; con una orden pendiente, el clic es su objetivo. `Esc` cancela la orden y, si no hay ninguna, deselecciona (decisión 23-10)** |
| Acción por defecto (mover / atacar / interactuar / montar) | **Clic derecho contextual** (§18.7); ruta, costo o combate previsualizados antes de confirmar |
| Orden explícita | Botón del **panel de órdenes** (o su atajo) y luego clic izquierdo en el objetivo (§18.7) |
| Cancelar orden | `Esc` |
| Terminar turno | Botón · `Espacio` |
| Siguiente unidad sin orden | `Tab`: y centra la cámara en ella; si la unidad está en el borde, la cámara se queda en el límite del mapa. Clic sobre una unidad no mueve la cámara |
| Mostrar/ocultar la rejilla (también aparece sola al previsualizar movimiento) | `G` |
| Cámara | Arrastre con botón central / `WASD` · rueda para zoom · `Q`/`E` rotar 60° (🟢 P1) (§18.6) |
| Objetivos · Correspondencia/diario | `O` · `C` |
| Pausa / menú · Saltar cinemática | `Esc` |

**Atajos de órdenes (DA-61, decisión 22-10):** cada una de las **12 casillas fijas** del panel de órdenes (§18.7) tiene su atajo: **`1` `2` `3` `4` `5` `6` `7` `8` `9` `0` `-` `=`** (teclas físicas, en orden de fila), y las 3 de líder **`F1` `F2` `F3`**. No chocan con la cámara (`WASD`, `Q`/`E`) ni con `G`, `O`, `C`, `Tab`, `Espacio` ni `Esc`, y cada orden está siempre en el mismo lugar. Los atajos se leen de *InputActions* (nunca de teclas fijas en el código). La **pantalla de reasignación de atajos** queda en el backlog post-curso (`10` §11).

**Cámara:** ver §18.6. Sin animaciones distintas por terreno (DA-52): la diferencia se comunica con velocidad, altura del modelo y efectos.

### 18.2 Pantallas
`Menú principal → Nota de los autores → [Cinemática de prólogo 🟡] → Briefing (T0) → Partida → (Ficha / Evento / Carta en modal) → Final (ilustración o cinemática) → Cierre → Créditos`

| Pantalla (P-03, US-32) | Contenido | Nivel |
|---|---|---|
| **Menú principal** | Nueva partida · Opciones · Créditos · Salir | 🟢 |
| **Pausa** (`Esc` en partida) | Continuar · Opciones · Volver al menú | 🟢 |
| **Opciones** | Volumen · **velocidad del turno realista** (animaciones normales / rápidas / saltar) | 🟢 |
| **Créditos** | Equipo, curso, fuentes históricas y recursos de terceros (`09_Lista_de_Recursos`) | 🟢 |

### 18.3 HUD
**HUD (decisión 22-10; wireframes en `13_Wireframes_UI.md`):**
```text
┌──────────────────────────────────────────────────────────────────────┐
│ Comida ▮ Madera ▮ Metal ▮ Pólvora ▮ Textiles ▮        Turno 12/60 [Menú]│
│ ┌────────────┐                                          ┌─────────┐  │
│ │▼ OBJETIVOS │                                          │ ▤ ◁     │  │
│ │ (fase,     │               MAPA 3D HEX                │mensajes │  │
│ │  secund.)  │                                          └─────────┘  │
│ └────────────┘                                                       │
│        ESTADOS ▢▢▢▢▢                                                 │
│        [ Panel de selección (unidad / edificio) ][ Órdenes ] [Terminar turno]│
└──────────────────────────────────────────────────────────────────────┘
```
- **Barra superior:** los 5 recursos (la cifra es la **reserva general**) y **`Turno n/60`**, sin la fase. **La fase aparece al pasar el cursor por el turno (tooltip) y al pulsarlo** (calendario con el próximo hito): es un dato educativo y no debe quedar escondido.
- **Objetivos:** panel **desplegable** a la izquierda. **Mensajes, avisos y rumores:** icono de pergamino desplegable arriba a la derecha.
- **Panel de selección y panel de órdenes (§18.7):** **abajo en el centro**, estilo StarCraft; **Terminar turno**, abajo a la derecha.
- **Minimapa:** **no entra ahora** (decisión 22-10): P2 en el Sprint 5 solo si M4 (22 nov) llega a tiempo; si no, al backlog post-curso (`10` §11). Su espacio queda libre o para los objetivos.

### 18.4 Paneles nuevos requeridos (wireframes, prioridad alta)
| Panel | Contenido | Nivel |
|---|---|---|
| **Calendario T/60** | Turno actual, fase, próximo hito y avisos | 🟢 |
| **Equipamiento de la unidad** | Ranura de equipo, montura, profesión (talento 🟡); equipar/desequipar junto al Depósito | 🟢 |
| **Inventario del Depósito** | Objetos disponibles y reservados | 🟢 |
| **Estado de ración y abandono** | Estado (Abastecido/Desplegado/Sin víveres), carga, abandono con aviso antes del límite. **Decisión 22-10:** barra de **carga** con color por **turnos restantes** (**> 4** amarillo, **3–4** naranja, **1–2** rojo; turnos = carga ÷ consumo actual), acompañada del **número** («3 t») y de un **icono** (accesibilidad, §18.5); el **abandono** se dibuja como **marcas 0–4 pegadas a la barra**, no dentro de ella (son dos magnitudes distintas). Los umbrales son valores de presentación (asset de UI), no de `03` | 🟢 |
| **Modos de Micaela** | Modo activo, alcance resaltado en el mapa, cambio de modo | 🟢 |
| **Encargos del Tambo** | Encargo en curso, turnos restantes, retraso por alerta | 🟢 |
| **Caballos sueltos** | Indicador en el mapa + lista (ubicación, riesgo de captura) | 🟢 |
| **Cola de producción** | Órdenes por edificio y ranura, "Listo en N turnos"; trabajos en bucle con progreso del ciclo | 🟢 |
| **Panel de órdenes** | Un botón por acción de la unidad seleccionada en **12 casillas fijas + 3 de líder**, con atajo; deshabilitado con la razón (§18.7, decisión 22-10) | 🟢 |

### 18.5 Principios de UX
- **Previsualizar antes de confirmar:** ruta y costo, duración y costo de producción, rendimiento del ciclo, resultado esperado de un combate.
- **Explicar las consecuencias y sin sorpresas injustas:** cada hito indica qué condición no se cumplió; avisos previos en mensajes, calendario y diario.
- **Fichas históricas** en modal breve (< 80 palabras), cerrables y archivadas en el Diario.
- **Tutorial integrado** en los objetivos de la fase 1.
- **Accesibilidad mínima:** no depender solo del color (icono + forma), texto ajustable, contraste AA (`07_Biblia_de_Arte` §9).

### 18.6 Cámara — 🔶 DA-60
StarCraft 1 y Age of Empires II son 2D isométricos (sprites); en 3D el mismo aspecto se logra con una **perspectiva de ángulo fijo**, que conserva la profundidad para **leer el relieve** (colinas y montañas importan en las reglas). Valores de presentación **[D]** (no son balance; se ajustan en la prueba T-01):

| Parámetro | Valor [D] | Nivel |
|---|---|---|
| Proyección | **Perspectiva**, inclinación fija **~55°** | 🟢 |
| Campo de visión (FOV) | **Bajo, ~30–35°** (se ve casi isométrica) | 🟢 |
| Zoom | Por altura, con la inclinación suavizada (más cerca = un poco más baja); acotado | 🟢 |
| Desplazamiento | `WASD`, arrastre con botón central, bordes de pantalla (opcional); límites del mapa | 🟢 |
| Rotación | Pasos de **60°** con `Q`/`E` (alineada al hexágono): permite ver detrás de las montañas | 🟢 P1 |
| Siluetas | Unidades tapadas por el relieve se dibujan como silueta (URP *Render Objects*) | 🟡 |
| Alternativa | **Ortográfica**: un solo ajuste de la cámara (Cinemachine 3); se compara en T-01. Desventaja: el relieve se ve plano | 🔶 DA-60 |

### 18.7 Panel de órdenes y clic derecho contextual — 🔶 DA-61
**Panel de órdenes** (abajo en el centro, junto al panel de selección, estilo StarCraft; **decisión 22-10**): **12 casillas fijas + 3 de líder**, agrupadas por tipo de acción, cada una con su atajo de teclado. Cada orden va **siempre en el mismo lugar**:

| Fila | Casillas (atajo) |
|---|---|
| **1 · Movimiento y ataque** | `1` Mover · `2` Atacar (icono distinto si es a distancia o cuerpo a cuerpo) · `3` Fortificar · `4` *Patrullar* (**reservada**, ver abajo) |
| **2 · Acciones de toda unidad** | `5` Forrajear ⇄ **Abastecerse** · `6` Montar / Desmontar · `7` Equipar material (submenú) · `8`: Marcha forzada (decisión 28-11) |
| **3 · Acciones condicionadas** | `9` Ocultarse (explorador) · `0` Repartir carga (arriero) · `-` Trabajar (el **icono cambia según el trabajo**, solo por variedad visual; la regla es la misma) · `=` *Construir* (**reservada**, 🟡) |
| **Líder** (solo los líderes la tienen) | `F1` `F2` `F3`: habilidades activables; si no se activan, el slot cambia de icono según su estado y efectos |

- **Casillas reservadas y ocultas** (decisión 22-10): **Patrullar** (4) y **Construir** (`=`) **no se dibujan mientras no existan**. *Patrullar* del jugador **no entra en el MVP** (🟡 Extensión, backlog post-curso en `10` §11): traería reglas nuevas de ración, abandono e interrupción. *Construir* sigue siendo 🟡 (Constructor, §10).
- **Forrajear ⇄ Abastecerse** (decisión 22-10): **Forrajear** se **deshabilita con la razón «En la ciudad se come de la reserva»** en terreno Ciudad/pueblo y en la zona de ciudad (Tinta, Cusco; regla en `03` §7.3). Cuando la unidad está a **≤ 1 casilla de un Depósito propio** (`resupplyRange`), el slot pasa a ser **Abastecerse** (`UnitActionId.Resupply`): llena la carga hasta 8 desde la **reserva general** y **reinicia el abandono a 0**; **sin costo de movimiento, 1 vez por turno y no termina el turno de la unidad** (`03` §7.1 y §7.2, `11` §6.22).
- **Equipar material** solo está disponible si la unidad está en rango del Depósito; el submenú agrupa Armas, Trabajo y Formas (`13_Wireframes_UI.md`).
- Un botón **deshabilitado** muestra un **tooltip con la razón** (regla de justicia de §11.1). Las acciones de la fila 3 se muestran deshabilitadas con su razón cuando la unidad no cumple la condición.
- **Clic derecho = acción por defecto:** casilla libre → mover; enemigo visible → atacar (si está en rango; si no, acercarse y atacar si alcanza el movimiento, con previsualización); edificio propio → su interacción; caballo suelto → montar. **Clic derecho:** la primera vez previsualiza (ruta, costo o combate) y un segundo clic derecho sobre la misma casilla la ejecuta. Un clic derecho en otra casilla cambia el objetivo; `Esc` o un clic izquierdo lo cancelan.
- **Orden explícita:** clic en un botón y luego clic izquierdo en el objetivo; enseña las mecánicas y sirve para el tutorial.
- **Arquitectura:** el Dominio expone `GetAvailableActions(unit)` con un `ValidationResult` por acción; el panel se construye desde esa lista, y el clic derecho y la IA usan la misma validación: una sola fuente de reglas (`11_TDD`).

## 19. Alcance por niveles

| 🟢 Núcleo (30 nov) | 🟡 Extensión (si M3 el 11 nov) | 🔵 Futuro |
|---|---|---|
| Calendario 60 turnos + hitos; turno en 5 pasos | Cola encadenada de producción | Mapas / escenarios adicionales |
| `Tile` por capas, `MapDefinition`, editor de mapa, caminos existentes | Constructor: senderos, tambos, herrerías improvisadas | Construir cualquier edificio; edificios aleatorios |
| Relieve + visión con bloqueo + niebla por bando + ocultación (bosque, explorador) | Emboscada desde oculto; regeneración del bosque | Más cultivos (papa, trigo) |
| Raciones, estados, abandono, forrajeo, marcha forzada | Profesiones por experiencia; talentos | Guardado de partida (`DA-15`) |
| 5 recursos + Depósito; TileWork; ProductionOrder; tala | Infantería montada; arriero a caballo | Exportar balance a CSV |
| Comunero + equipamiento, profesiones fijas, caballos, arriero y encargos | Separar almacén y despensa | IK de pies y variantes de combate por terreno |
| Reclutamiento (3 fuentes); Túpac Amaru, Micaela, Tomasa, Pumacahua, Avilés | Cinemáticas de prólogo y finales (`DA-20`) | Doblaje |
| IA básica + refuerzos pasivos; combate v2; control territorial | Siluetas de unidades tapadas por el relieve | |
| Tomar el Cusco, 3 finales, final anticipado, objetivos v2, pantalla de cierre | | |
| Cámara en perspectiva (rotación Q/E, P1); panel de órdenes + clic derecho; menú, pausa, opciones, créditos | | |

**No entra:** árbol tecnológico, diplomacia, multijugador, generación procedural, ciudad modular.

## 20. Riesgos

| Riesgo | Mitigación |
|---|---|
| Núcleo mucho mayor que el plan original | Niveles de alcance; cinemáticas 🟡; IA mínima; plazo ampliado al 30 nov (`DA-08`, P-03) |
| Duración de 60 turnos · mapa vacío | `turnosPorFase` configurable (probar 15); tamaño y movimiento como datos; prueba de recorrido en greybox |
| Balance de logística (hambre, abandono) | Valores en assets; simulaciones y playtests (`12_QA`) |
| Soft-lock · representación | Final anticipado + invariantes (`11_TDD` §9) · vocabulario y revisión externa (`DA-14`) |
| Arte 3D | Greybox con hijo `Visual` reemplazable; skins por prop en mano (`10_Plan`) |

## 21. Decisiones abiertas de este documento
`DA-05` rol del jugador · `DA-08` fecha de entrega (P-03 fija el límite en el 30 nov) · `DA-15` guardado · `DA-16` dificultades · `DA-20` cinemáticas · `DA-56` objetivos v2 por fase · `DA-57` pueblos realistas y guarniciones [B] · `DA-58` valores de combate por equipamiento · `DA-59` ocultación (explorador, bosque, vigía; §7.5), **parcial**: colocación de bosques cerrada (26-11); valores en playtest · `DA-60` cámara perspectiva vs. ortográfica (§18.6) · `DA-61` panel de órdenes, clic derecho y atajos (§18.7) · `DA-63` balance de comida con el mapa final (`03` §12). Cerradas por v2: DA-01, 02, 03, 04, 11, 12 y DA-21 a DA-55. Ver `00_INDICE.md`.

**Changelog:** v1.1 → **v2.0 (30-09-2026)**: integra P-01 y P-02; reemplaza mapa de 36 hex, "sin límite de turnos", 3 actos/8 objetivos, tipos de unidad fijos, recursos y victoria/derrota antiguos. · **v2.1 (30-09-2026)**: integra P-03 (§7.4–§7.5 ocultación, §10.2 explorador, §13, §18.1–§18.7 cámara, panel de órdenes y pantallas, §19–§20 fechas).
