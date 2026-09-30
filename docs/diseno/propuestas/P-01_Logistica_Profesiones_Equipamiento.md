# P-01 — Propuesta: mapa, logística, profesiones, equipamiento, edificios y líderes
**Estado:** ✅ cerrada e **integrada en 01–12 el 30-09-2026** · **v5** — queda como registro (donde P-02 la contradice, gana P-02) · **Decide:** el equipo
**Afecta:** `01_GDD`, `02_LDD`, `03_Balance`, `05_Lore`, `06_Personajes`, `07_Arte`, `09_Recursos`, `10_Plan`, `11_TDD`, `12_QA`, `sprint-02/03`
**Decisiones:** DA-21 a DA-33 (§12). Al cerrarlas, el contenido pasa a los documentos 01–12 y este archivo queda como registro.

> Marcas: **[A]** documentado · **[B]** discutido/verificar · **[C]** conjetura · **[D]** decisión de diseño.
> **Niveles de alcance:** 🟢 **Núcleo** (entrega del curso) · 🟡 **Extensión** (solo si M3 llega el 24 oct) · 🔵 **Futuro** (después del curso / publicación). La **estructura de código** se diseña desde ya para soportar el Futuro; el **contenido** se limita al Núcleo.

---

## 1. Principio técnico: todo valor es un dato editable

Ningún número de este documento va "hardcodeado". Cada uno vive en **un solo lugar** editable desde el Inspector de Unity:

| Tipo de dato | Dónde vive | Ejemplo |
|---|---|---|
| Reglas globales | `GameBalanceConfig` (ScriptableObject único) | consumo 0,5 / 1, carga máx. 8, límite de abandono 4, costo de marcha forzada 2 |
| Terrenos | `TerrainDefinition` (un asset por terreno) | costo de movimiento, forrajeo, color, prefab visual |
| Edificios | `BuildingDefinition` | terrenos permitidos, costo y turnos de construcción, habilidades |
| Unidades / equipamiento / profesiones / talentos | `EquipmentDefinition`, `ProfessionDefinition`, `TalentDefinition`, `LeaderDefinition` | bonus, costos, rango |
| Recursos | `ResourceDefinition` | nombre, icono, tope |
| Mapa | `MapDefinition` | lista de casillas con sus capas (§2) |

El Dominio (C# puro) **recibe** estos valores; no los conoce de memoria. Cambiar el consumo de 1 a 0,8 = editar **un campo de un asset**, sin tocar código ni recompilar. `[SerializeField]` se usa en los MonoBehaviours de presentación (referencias, colores, velocidades de animación), no para reglas del juego. 🔵 Futuro: exportar/importar estos assets a CSV para balancear en hoja de cálculo.

## 2. Mapa y casillas (modelo por capas)

### 2.1 La casilla estándar ✅ recomendado
Una sola clase `Tile` con **capas independientes**; el "tipo" de casilla no es una subclase, es la combinación de capas:

```text
Tile (HexCoord)
├── Terrain      → referencia a TerrainDefinition (valle, puna, montaña, bosque, agua, ciudad…)
├── Elevation    → entero (0 fondo de valle … 3 cumbre); afecta visión y bonus de defensa
├── Road         → RoadLevel (Ninguno / Sendero / Camino real) + conexiones (6 bits, calculadas)
├── Feature      → recurso natural opcional (rebaño, bosque maderable, sembrío de maíz…)
├── Building     → instancia opcional de BuildingDefinition (+ su estado)
└── Construction → obra en curso opcional (qué se construye y turnos restantes)
```

- Al **crear un mapa** se elige para cada casilla su terreno, elevación, camino y feature; el resto se deriva. Agregar un terreno nuevo = crear un `TerrainDefinition`, sin tocar `Tile`.
- **Edificio sujeto a terreno:** cada `BuildingDefinition` declara `allowedTerrains` (y, si aplica, un `requiredFeature`: el corral requiere rebaño). Validación en el Dominio.
- **Construcción posterior:** construir = colocar un `Construction` sobre la casilla (costo + N turnos, lo avanza una unidad Constructora, reutiliza `ActionQueue`); al terminar se convierte en `Building`. **Estructura 🟢 en el Núcleo** (los edificios iniciales se cargan así también); **construir durante la partida 🟡 Extensión** (herrería improvisada, §6.3) y **🔵 Futuro** para el resto.

### 2.2 Mapa hecho a mano con editor ✅ (DA-29)
- **Sin datos reales de elevación.** El mapa se **dibuja a mano** casilla por casilla en Unity, usando una **paleta de tipos de casilla** ya preparada (los `TerrainDefinition`). Así se ajusta libremente por balance.
- **Tamaño configurable:** `MapDefinition` tiene `ancho × alto` (en casillas) que se define al crear el mapa. Recomendación inicial: **16 × 12 ≈ 190 casillas** y ajustar tras las primeras partidas; el rendimiento no es problema hasta varios miles de casillas con un material compartido.
- **Herramienta de edición (🟢 Núcleo):** ventana de editor con pincel. Se elige en la paleta y se pinta sobre la rejilla:
  - **Terreno** (paleta de assets), **elevación** (0–3), **camino** (sí/no y nivel), **feature** (rebaño, bosque, sembrío), **edificio inicial**, **zona de ciudad** (qué casillas cuentan como "dentro de la ciudad" para Tinta y para el Cusco), **pueblo** y su cupo de neutrales, **posiciones iniciales** de unidades y líderes.
  - Una imagen de referencia del mapa real puede ponerse de fondo para guiarse, sin obligación de seguirla.
- **Zona de ciudad:** conjunto de casillas marcadas en el editor. La usan las raciones (estado *Abastecido*), *Lealtad a la corona*, *Comandante del ejército realista* y *Movilización* (§8).
- `02_LDD` se reescribe para el nuevo tamaño (zonas A–G, posiciones, pueblos); el cartel *"esquema, no mapa histórico"* se mantiene.

### 2.3 Caminos ✅ (DA-30)
- **Paso 1 — caminos existentes 🟢:** en el editor, marcar `camino = sí` (y su nivel: sendero o camino real) en una casilla hace que **se dibuje solo**: cada casilla calcula a qué vecinos con camino se conecta (máscara de 6 bits) y la vista pone un **centro + un rayo por conexión**. Se actualiza en el editor y en el juego. Camino real: −50 % de costo (mín. 0,5); sendero: −25 %.
- **Paso 2 — caminos construidos 🟡:** el Constructor "abre sendero" (N turnos) → en el Dominio solo cambia el nivel de camino de la casilla → el dibujo ya funciona gracias al paso 1.

## 3. Movimiento y raciones ✅ DECIDIDO (DA-21)

- **Movimiento gratis** cada turno. **Marcha forzada:** 2 raciones → +50 % de movimiento ese turno.
- **Carga máxima:** 8 raciones por unidad.

| Estado | Dónde | Consumo | Movimiento |
|---|---|---|---|
| **Abastecido** | Dentro de los límites de la ciudad (o bajo *Maestra de suministros*, §8) | 0,5/turno de la **reserva general** | Normal |
| **Desplegado** | Fuera de la ciudad, con raciones | 1/turno de **su carga** | Normal |
| **Sin víveres** | Carga = 0 | — | **Solo 1 casilla por turno** |

- **Forrajeo:** si la unidad **no se mueve** ese turno obtiene raciones según la casilla (§10). Todas dan algo **excepto montaña** (y el agua, intransitable).
- **Abandono:** +1 por cada turno que termina **sin víveres** o **forrajeando**; no sube mientras come de la carga que dio el mando; **solo se reinicia** al recibir raciones **del mando** (Depósito, Arriero, habilidades de Micaela). A **4** la unidad **se retira** a su pueblo (sale del mapa por la IA; −1 cupo permanente).

## 4. Recursos ✅ (DA-23)

| Recurso | Uso | Fuente |
|---|---|---|
| **Comida** | Raciones, reserva | Chacras (maíz; papa y trigo como estructura 🔵), corrales, forrajeo |
| **Madera** | Astas, alforjas, monturas, construcción | Bosque (tala) |
| **Metal** | Puntas, herramientas, mosquetes, monturas, alforjas | **Casa del corregidor** (almacén del reparto) + stock inicial |
| **Pólvora** | Mosquetes | **Stock fijo inicial** (cajón de Tinta **[B]**) + **Encargo de pólvora** (§7.2). No se produce |
| **Textiles** (lana/cuero) | Huaracas, alforjas, monturas, equipo de explorador | **Obraje** y corrales de la ciudad |

Base histórica: en Tinta los rebeldes tomaron 75 fusiles, 2 esmeriles, un cajón de pólvora y balas **[B]**; arrasaban obrajes y repartían sus tejidos **[B]**; fundían pequeños cañones y fabricaban pólvora y rejones **[B]** (todo a verificar en Walker 2015 / O'Phelan). No se usa metal de campanas (líneas rojas de representación).

## 5. Unidades: comunero + equipamiento + profesión

`Unidad = Comunero + Equipamiento (1 ranura) + Montura/Animal (0–1) + Profesión (0–1) + Talento (0–1 🟡)`

### 5.1 Equipamiento → trabajo
| Equipamiento | Trabajo | Costo | Nivel |
|---|---|---|---|
| **Taclla** (chaquitaclla) | Agricultor: cosechar chacras | Madera + Metal | 🟢 |
| **Lazo** | Ganadero: corrales (comida + textiles; textiles solo en la ciudad) | Textil | 🟢 |
| **Martillo** | Herrero: fabricar en herrería | Madera + Metal | 🟢 |
| **Pico** | Constructor: caminos, herrería improvisada; extraer metal más rápido | Madera + Metal | 🟡 |
| **Lanza** | Infantería cuerpo a cuerpo (rango 1) | Madera + Metal | 🟢 |
| **Huaraca** (honda) | Hondero (rango 2, daño bajo) — arma rebelde por excelencia **[A]** | Textil | 🟢 |
| **Mosquete** | Mosquetero (rango 2, daño alto; **rebelde recarga 1 turno**, realista no — DA-25 ✅) | Pólvora + Metal + Madera + poco Textil | 🟢 (stock inicial) |
| **Alforjas** + animal de carga | Arriero (§7) | Textil + Metal | 🟢 |
| ~~Arco~~ | Eliminado (sin respaldo histórico en este escenario) — DA-26 ✅ | — | — |

Equipar/desequipar: en el **Depósito** o a 1 casilla de él.

### 5.2 Profesiones ✅ (DA-24)
| Profesión | Herramienta asociada | Bonus [D] |
|---|---|---|
| Agricultor | Taclla | +50 % cosecha y forrajeo en chacra (también armado) |
| Pastor | Lazo | +1 mov. como explorador; +50 % en corrales (comida y textiles) |
| Artesano | Martillo | −1 turno al fabricar (mín. 1) |
| **Constructor** (antes *Minero*) | Pico | −1 turno al construir y al extraer metal (mín. 1). Construye **caminos, tambos y herrerías improvisadas** 🟡 |
| *Formación militar* | — | Solo realistas: +1 ataque, +1 defensa, sin recarga de mosquete |

- 🟢 Núcleo: las profesiones vienen **fijas** en las unidades iniciales.
- 🟡 Extensión: se **adquieren** tras 5 turnos acumulados en el mismo trabajo.
- 🟡 Talentos (Puntería, Buena vista; luego Destreza manual y Equitación), 1 por unidad, RNG con semilla.

**Sobre fusionar Minero con Artesano y reutilizarlo para Constructor:** recomendamos **Artesano = martillo (fabrica)** y **Constructor = pico (construye y extrae)**. El pico es la herramienta natural tanto de mina como de camino, y así cada profesión corresponde a una herramienta: más fácil de entender y de mostrar en el modelo.

### 5.3 Caballos, monturas y animales de carga ✅ (DA-34)

**El caballo es una entidad propia**, no un atributo fijo de la unidad. Puede estar en tres lugares: **en el Establo**, **montado** por una unidad, o **suelto** en una casilla (con su montura puesta: "caballo ensillado").

| Acción | Dónde | Efecto |
|---|---|---|
| **Ensillar** | Establo (con una montura del Depósito) | El caballo queda ensillado para siempre (la montura va con el caballo) |
| **Montar** | Establo, o la casilla / una adyacente a un caballo suelto | La unidad gana movimiento de jinete; consume su acción de movimiento restante |
| **Desmontar** | En cualquier casilla | El caballo queda **suelto** en esa casilla; la unidad sigue a pie |
| **Llevar en reata** | Arriero a 1 casilla de caballos sueltos | El arriero lleva **hasta 2 caballos** atados (movimiento del arriero −1) y los suelta donde quiera o los guarda en el Establo |

- **Relevo en el frente:** el lancero desmonta, el mosquetero que llega monta ese mismo caballo. ✅ Lo que pedías.
- **Volver caballos a la ciudad:** con el **arriero en reata** (recomendado: reutiliza al arriero, no requiere IA nueva, y es histórico: los arrieros llevaban animales en reata). Descartado que el caballo vuelva solo (IA extra y poco creíble).
- **Riesgo:** un caballo suelto sin ninguna unidad propia a 1 casilla puede ser **capturado** por una unidad realista que entre en su casilla. Da peso a dónde se deja.
- **Establo — para qué sirve:**
  - **Guarda** caballos a salvo (no se capturan) y es el único lugar para **ensillar**.
  - **Cría:** +1 caballo cada 4 turnos pagando comida (valores en config), hasta un **tope** de caballos del establo.
  - Los caballos **no consumen raciones** (abstracción para no sumar otro contador).
- **Animal de carga** (burro o mula, del **Corral**, estético): lo usa el Arriero; también se puede soltar y reasignar como el caballo.
- **Realistas:** solo caballos; su IA no desmonta.

## 6. Edificios ✅ (DA-27 y DA-31)

`BuildingDefinition` = terrenos permitidos + costo/turnos de construcción + **lista de habilidades** (puede estar vacía) + prefab visual. Añadir una habilidad a un edificio en el futuro = agregar un elemento a esa lista.

| Edificio | Función | Habilidades | Nivel |
|---|---|---|---|
| Chacra | Cosechar (maíz) | Producción | 🟢 |
| Corral | Comida y textiles; animales de carga (burro/mula) | Producción, entrega de animal | 🟢 |
| Bosque maderable (feature) | Madera | Producción | 🟢 |
| **Depósito** (almacén + despensa) | Guardar objetos, **equipar** y **recargar raciones** a 1 casilla | Equipar, Reabastecer | 🟢 |
| Herrería | Fabricar herramientas, armas, alforjas, monturas | Fabricación (1 cola) | 🟢 |
| **Herrería improvisada** | Igual, **+1 turno** de fabricación; permite **más colas en paralelo** | Fabricación | 🟡 (la construye el Constructor) |
| Establo | Caballos (siempre existe uno, en Tinta) | Montar | 🟢 |
| **Obraje** | Textiles | Producción | 🟢 |
| **Casa del corregidor** | Metal (desmantelar el almacén del reparto) | Extracción (lotes) | 🟢 |
| **Tambo / posta** | Interfaz de **encargos** con arrieros (pólvora del sur) y mensajes. **Un encargo a la vez por tambo**; requiere un Arriero con alforjas | Encargo | 🟢 el inicial (Quiquijana/Tinta) · 🟡 construir más con el Constructor |
| Iglesia / capilla | **Solo visual** por ahora (patrimonio vivo); dispara la ficha de la excomunión como **evento** del pueblo | — (lista vacía) | 🟢 |
| Pueblo | Neutrales para reclutar (§9) | — | 🟢 |
| Base de mando (Tungasuca) | Briefings, cartas | — | 🟢 |
| Tipos de edificio aleatorios por partida | Rejugabilidad | — | 🔵 (la estructura ya lo permite) |

## 7. Arriero y encargos ✅ (DA-22)

### 7.1 Arriero
- **Base histórica:** en los Andes la carga iba a lomo de mula y llama en recuas llevadas por arrieros, muchos indígenas; las carretas no subían a la sierra **[A: Sica, Jujuy; extrapolación: B]**. José Gabriel Condorcanqui era arriero **[A]**.
- **Se forma con:** comunero + **alforjas** (Textil + Metal) + **animal de carga** del Corral (burro o mula al azar, estético). Realistas: no tienen arrieros en el Núcleo.
- **Estadísticas:** movimiento 5 (6 con caballo en vez de mula 🟡), carga **20** raciones, **Repartir** (llena hasta 8 a las unidades adyacentes; 1 vez por turno; **reinicia su abandono**).

### 7.2 Encargo de pólvora (desde el Tambo)
- En el **Tambo**, un Arriero con alforjas acepta el encargo → sale del mapa → vuelve **N turnos** después con pólvora (N y cantidad en `GameBalanceConfig`). **Cada tambo atiende un solo encargo a la vez**: más tambos (construidos por el Constructor 🟡) = más encargos en paralelo.
- Si durante el viaje la **alerta realista** supera un umbral, el encargo se retrasa +2 turnos (tensión sin azar).
- **¿Por qué el Tambo y no la capilla?** El tambo era la posta del camino, el lugar lógico de arrieros y mensajeros, y ya existía en el diseño con "Enviar mensajero". Además deja a la iglesia fuera de la logística de guerra (representación). *(DA-31)*

## 8. Líderes ✅ (DA-28), con ajustes propuestos

Reglas comunes: unidades únicas; **nunca mueren en pantalla** (si caen a 0 PV **se retiran** a Tinta y vuelven en 3 turnos); pueden montar a caballo (Establo + montura) como cualquier unidad; las auras se evalúan **al inicio del turno** con las unidades que están en rango en ese momento.

### 8.1 Túpac Amaru II (rebelde) ✅ (DA-32: depende del caballo)
Con la mecánica de montar/desmontar (§5.3), **el caballo es el selector**: no hacen falta modos. Montar o desmontar ya es una decisión táctica con costo (movimiento del turno, dónde queda el caballo).

| Forma | Habilidad (aura, evaluada al inicio del turno) | Alcance |
|---|---|---|
| **A pie** | **Defensor acérrimo:** +1 ataque y +1 defensa a las unidades en rango | 1 casilla |
| **A caballo** | **Líder carismático:** +1 movimiento a las unidades en rango | 2 casillas |

Lógica: a caballo recorre la línea y **mueve** al ejército; a pie **sostiene** el combate junto a sus hombres. Es la versión que planteaste, ordenada para que cada forma tenga su papel.

### 8.2 Micaela Bastidas (rebelde)
Dos formas (a pie / a caballo, el caballo solo cambia el movimiento). **Un modo activo a la vez**; cambiar de modo consume su acción del turno. Alcance **2 casillas**.

| Modo | Efecto [D] |
|---|---|
| **Maestra logística** | Edificios que procesan materiales (herrería, obraje, casa del corregidor) a ≤ 2: **−1 turno** de producción (mín. 1) |
| **Maestra de la recolección** | Comuneros que cosechan o trabajan corrales a ≤ 2: **+1** de ese recurso por acción |
| **Maestra de suministros** | Unidades militares a ≤ 2 consumen **0,5** como si estuvieran en la ciudad y **su abandono no sube** |

Base histórica: jefa efectiva de la retaguardia, organizaba abastecimiento, reclutamiento y salvoconductos **[A]**. Se mantiene como **voz** de briefings y cartas.

### 8.3 Mateo Pumacahua (realista, IA) ✅ con ajustes (DA-35)
| Habilidad | Efecto | Ajuste recomendado |
|---|---|---|
| **Movilización** (activa, recarga 8 turnos) | Si hay **≤ 2** unidades realistas dentro de la zona de ciudad del Cusco, aparecen **2 unidades** en la ciudad | Que sean **auxiliares de Chinchero** (lanza), no "soldados con espada": Pumacahua comandaba auxiliares indígenas **[A]**. Y que salgan de un **cupo limitado** (p. ej. 6 en total, en config), igual que los cupos de los pueblos rebeldes; así no hay aparición infinita y hay simetría |
| **Lealtad a la corona** (pasiva) | Sus unidades dentro de la zona de ciudad: **+1 defensa** | ✅ Sin cambios |

Se presenta con su curacazgo y la ficha 4 antes del primer contacto.

### 8.4 Gabriel de Avilés (realista, IA) (DA-36)
- **Comandante del ejército realista** (pasiva): todas las unidades realistas **dentro de la zona de ciudad** obtienen **+X de ataque**. Llega con el evento de refuerzos (fase final).
- **Tu valor: +5.** Con la fórmula actual (daño = ataque − defensa − terreno), +5 hace que casi cualquier unidad realista elimine a un comunero en uno o dos golpes: el **asalto** queda prácticamente cerrado y la vía viable pasa a ser el **cerco de abasto**. Eso es coherente con la historia (el asalto no ocurrió) y con tu idea de "ritmo de derrota", pero puede frustrar.
- ✅ **Decidido: +3** (en `GameBalanceConfig`; se puede probar +5 en playtests cambiando un solo número).

### 8.5 Tomasa Tito Condemayta
🟡 Extensión: aparece con una fuerza propia de Acos si se explora su zona **[A]**.

## 9. Reclutamiento de neutrales 🟢 (DA-37)
- Cada pueblo tiene sus comuneros **neutrales** (su cupo, marcado en el editor de mapa) que se vuelven visibles al explorar el pueblo.
- **Cualquier unidad propia** que llegue a su lado los recluta; el **Explorador** tiene ventaja porque los ve antes (visión 5) y llega primero.
- Una vez reclutados marchan solos hacia Tinta con **+2 de movimiento** (IA: A* hasta la zona de ciudad) y allí se les asigna equipamiento.
- Sustituye al "reclutar con comida". Recompensa la exploración.

## 10. Tabla de forrajeo [D] (raciones por turno **sin moverse**; valores en `TerrainDefinition`)

| Casilla | Trabajador (taclla/lazo) | Armado (50 %) |
|---|---:|---:|
| Chacra (sin cooldown) | +3 a su carga | +1,5 |
| Corral | +3 (Pastor +4) | +1,5 |
| Valle / pradera | +1 | +0,5 |
| Bosque | +1 | +0,5 |
| Puna | +0,5 | +0,25 |
| Montaña | 0 | 0 |
| Agua | intransitable | — |

Forrajear **siempre suma +1 al abandono**.

## 11. Impacto en el plan y en el arte

### 11.1 Alcance por niveles
| 🟢 Núcleo (1 nov) | 🟡 Extensión (si M3 el 24 oct) | 🔵 Futuro (publicación) |
|---|---|---|
| `Tile` por capas, `MapDefinition` de tamaño configurable + editor de mapa con paleta y zonas de ciudad | Constructor (pico): senderos, tambos, herrerías improvisadas | Mapas adicionales / escenarios |
| Caminos existentes + dibujo procedural (centro + rayos) | Profesiones por experiencia; talentos | Edificios aleatorios por partida; construir cualquier edificio |
| Raciones, estados, abandono, forrajeo, marcha forzada | Infantería montada; Tomasa Tito Condemayta | Más cultivos (papa, trigo); guardado de partida |
| 5 recursos; Depósito, Herrería, Establo, Corral, Obraje, Casa del corregidor, Tambo | Separar almacén y despensa | Exportar balance a CSV |
| Comunero + equipamiento; profesiones fijas | | |
| Arriero, Repartir, encargo de pólvora | | |
| Líderes: Túpac Amaru (según caballo), Micaela (modos), Pumacahua y Avilés | | |
| Caballos como entidad: ensillar, montar, desmontar, reata, cría | | |
| Neutrales | | |

### 11.2 Honestidad sobre el plazo
El Núcleo ya es **bastante más grande** que el plan original (estimación: **+10–12 días-persona** de código sobre lo planeado, más ~15 h de arte). Para mantener el 1 nov:
1. **Cinemáticas → todas P2** (se hacen solo si sobra tiempo).
2. Vía "negociación" del Acto III → solo texto (ya previsto).
3. IA realista mínima (patrulla, detección, defensa; los líderes realistas solo con pasivas).
4. **Pedir el 6 de noviembre** al docente (`DA-08`): con el Núcleo nuevo, es la opción que recomendamos.

### 11.3 Arte
- **Skins por profesión:** sí, pero como **malla base + prop en la mano** (taclla, lazo, martillo, pico, lanza, huaraca, mosquete) + **distintivo de profesión** (color de faja/chullo + icono). Sin mallas nuevas por profesión.
- **Nuevos modelos:** burro/mula (una malla, dos texturas de paleta) con alforjas, Depósito, Obraje, Casa del corregidor, Tambo, piezas de camino (centro + rayo × 2 niveles), herrería improvisada 🟡.
- **Líderes:** variantes de la malla base con prenda distintiva (Túpac Amaru, Micaela; Pumacahua con distintivo de curacazgo; Avilés con uniforme). Sin retratos 3D "realistas".

## 12. Decisiones

| ID | Tema | Estado |
|---|---|---|
| DA-21 | Raciones, estados, abandono, forrajeo | ✅ Decidida (§3) |
| DA-22 | Arriero con animal de carga (burro/mula al azar, estético; realistas solo caballos), alforjas Textil + Metal, carga 20, Repartir | ✅ Decidida (§7.1) |
| DA-23 | 5 recursos; metal de la casa del corregidor; textiles del obraje | ✅ Decidida (§4) |
| DA-24 | Profesiones fijas / por experiencia; **Artesano = martillo**, **Constructor = pico** (caminos, tambos, herrerías improvisadas) | ✅ Decidida |
| DA-25 | Recarga del mosquete rebelde; realista sin recarga | ✅ Decidida |
| DA-26 | Sin arco | ✅ Decidida |
| DA-27 | Depósito = almacén + despensa | ✅ Decidida |
| DA-28 | Líderes (§8) | ✅ Decidida en lo general; detalles en DA-32, 35, 36 |
| DA-29 | Mapa dibujado a mano con editor y paleta de tipos de casilla; tamaño configurable; sin DEM | ✅ Decidida |
| DA-30 | Caminos existentes (camino = sí en el editor, dibujo automático); construirlos en Extensión | ✅ Decidida |
| DA-31 | Encargos desde el Tambo (1 a la vez por tambo, requiere Arriero); iglesia solo visual | ✅ Decidida |
| DA-32 | Túpac Amaru: habilidad según forma (a pie: Defensor acérrimo r1; a caballo: Líder carismático r2) | ✅ Decidida |
| DA-33 | Constructor (caminos, tambos, herrerías improvisadas) en Extensión; estructuras de construcción listas desde el Núcleo | ✅ Decidida |
| DA-34 | Caballos como entidad: ensillar, montar, desmontar, reata (2), captura, cría | ✅ Decidida |
| DA-35 | Pumacahua: Movilización (2 auxiliares de Chinchero, recarga 8) **máximo 3 usos** por partida; Lealtad a la corona | ✅ Decidida |
| DA-36 | Avilés: +3 ataque a realistas en la zona de ciudad (valor en config) | ✅ Decidida |
| **DA-37** | Reclutamiento de neutrales por contacto de cualquier unidad | ✅ Decidida |

## 13. Qué falta para tener el marco completo del juego

Con P-01 cerrada quedan definidas **las piezas**. Para que el juego esté diseñado de punta a punta falta **encajarlas**. Propuesta: una **P-02** con estos temas, en este orden (los primeros bloquean a los siguientes):

| # | Tema | Por qué falta | Documento destino |
|---|---|---|---|
| 1 | **Estructura del turno** actualizada: orden de raciones, abandono, forrajeo, producción, auras, neutrales, IA | Todas las mecánicas nuevas necesitan un orden fijo para ser deterministas y probables | `01_GDD` §4, `11_TDD` §6.1 |
| 2 | **Combate v2**: tabla de estadísticas por equipamiento, bono de elevación, jinete, recarga, flanqueo | Hoy la tabla es por "tipo de unidad"; ahora es por equipamiento | `03_Balance` §3–4 |
| 3 | **Mapa del escenario** con el nuevo tamaño: zonas, pueblos, cupos, edificios iniciales, caminos, posiciones realistas | Sin mapa no hay balance ni objetivos | `02_LDD` |
| 4 | **Cadena de objetivos v2** (Acto I como tutorial de las mecánicas nuevas: explorar, equipar, cosechar, formar arriero, reclutar) | Los objetivos actuales no enseñan equipamiento ni logística | `02_LDD` §3, `04_Guion` |
| 5 | **Eventos v2**: efecto de las cartas de Micaela (p. ej. +2 de abandono a los desplegados), llegada de Avilés, excomunión | Los efectos actuales hablan de "−3 comuneros" genéricos | `03_Balance` §6, `04_Guion` §5 |
| 6 | **Victoria y derrota v2** con líderes que se retiran y la zona de ciudad | Las condiciones actuales no contemplan líderes ni ciudad como zona | `01_GDD` §10, `03_Balance` §7 |
| 7 | **Economía completa**: costos, turnos y rendimientos de cada edificio y objeto | Hoy solo hay valores sueltos | `03_Balance` §5 |
| 8 | **IA realista v2**: patrullas, detección, uso de Movilización, captura de caballos | Nuevas reglas que la IA debe respetar | Nuevo "Diseño de IA" (ya estaba pendiente) |
| 9 | **Interfaz**: panel de equipamiento, inventario del Depósito, estado de ración/abandono, modos de Micaela, encargos del Tambo, caballos sueltos | Muchas acciones nuevas sin lugar en el HUD actual | Wireframes (ya pendiente, prioridad alta) |
| 10 | **Verificación histórica** de lo nuevo (tambos, obrajes, arriería, armas de Tinta, Pumacahua) | Varias marcas [B] nuevas | `05_Lore` §11 |

## Fuentes
- G. Sica, "Del tráfico caravanero a la arriería colonial indígena en Jujuy. Siglos XVII y XVIII" — https://dialnet.unirioja.es/descarga/articulo/3675858.pdf
- "Rebelión de Túpac Amaru II", Wikipedia (secundaria; los datos **[B]** se verifican en Walker 2015 / O'Phelan) — https://es.wikipedia.org/wiki/Rebeli%C3%B3n_de_T%C3%BApac_Amaru_II
- "Chaquitaclla", Wikipedia — https://es.wikipedia.org/wiki/Chaquitaclla
- Documentos del proyecto: `05_Biblia_de_Lore`, `06_Fichas_de_Personajes`, `03_Balance_y_Economia`, `02_LDD_Diseno_de_Niveles`.
