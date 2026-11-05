# P-02 — Propuesta: estructura de la partida, finales, turno, producción, economía y combate
**Estado:** ✅ cerrada e **integrada en 01–12 el 30-09-2026** · **v2.2** — DA-38 a DA-55 decididas (queda como registro) · **Decide:** el equipo
**Depende de:** P-01 (cerrada) · **Afecta:** `01_GDD`, `02_LDD`, `03_Balance`, `04_Guion`, `11_TDD`, `12_QA`
**Decisiones:** DA-38 a DA-55 (§9)

> Marcas: **[A]** documentado · **[B]** discutido/verificar · **[C]** conjetura · **[D]** decisión de diseño.
> Todos los números viven en `GameBalanceConfig` u otros assets (P-01 §1): cambiar uno no toca código.

---

## 1. Estructura de la partida: 3 fases × 20 turnos (= 60) ✅ propuesta del equipo

La partida ya no es "sin límite": tiene un **calendario de 60 turnos** dividido en 3 fases. No se impone qué hacer en cada fase; el calendario solo dispara **hitos narrativos** y presiones.

| Turno (L = 20) | Fórmula | Hito | Efecto [D] |
|---|---|---|---|
| **T0** | inicio | **Intimación al Cusco.** Túpac Amaru envía a un comunero con una carta al Cusco exigiendo la rendición; no hay respuesta. "Llegó la hora de tomar el Cusco: prepárense y consigan información." | Solo texto (ilustración opcional). Base histórica: cartas e intimaciones al cabildo del Cusco durante el cerco **[B, verificar fecha y contenido]** |
| **T20** | 1 × L | **Cartas de Micaela Bastidas** | Llega siempre (narrativa). **Efecto** solo si no se cumplió la condición de preparación (p. ej. < 3 posiciones realistas descubiertas): **+2 de abandono** a todas las unidades desplegadas y −1 cupo en 2 pueblos. Aviso previo en T16 y T18 |
| **T40** | 2 × L | **Más tropas se van + rumores de refuerzos** | Si el Cusco no fue tomado: se retiran las 2 unidades con más abandono y aparece el **aviso** de que llegan refuerzos de Lima |
| **T50** | 2,5 × L | **Llega Avilés** con tropa regular | Aparecen Avilés y sus unidades en el Cusco; *Comandante del ejército realista* (+3 ataque en la zona de ciudad) |
| **T60** | 3 × L | **Fin del calendario** | Si el Cusco no fue tomado → **Final 1** |

- **Configurable:** `turnosPorFase` = **20** (probar **15** en playtests). Todos los hitos se expresan en **fracciones de fase**, así que al cambiar L a 15 los hitos se mueven solos: T15, T30, T37 (o 38), T45.
- La partida dura más que los 30 minutos del plan original. Con 60 turnos, apuntar a **40–60 minutos**; con L = 15, ~30–45 minutos. Se medirá en playtests.

## 2. Tomar el Cusco ✅ (DA-38)
Hay **dos formas** de tomar la ciudad (se comprueban al final del turno del jugador):

| Vía | Condición |
|---|---|
| **A. Proclamación en la plaza** | Túpac Amaru está en la **Plaza de Armas** (casilla marcada en el editor), quedan **menos de 2** unidades realistas en la zona de ciudad y usa su habilidad **"Tomar la plaza"** (acción del turno) |
| **B. Ciudad despejada** | **No queda ninguna** unidad realista en la zona de ciudad (vencidas o retiradas), aunque Túpac Amaru no esté en la plaza |

Líneas rojas: la ciudad **no se destruye** (invariante I1); los realistas vencidos **se retiran**, no mueren en pantalla.

## 3. Finales ✅ propuesta del equipo, con un ajuste de rótulos

| Final | Condición | Contenido | Rótulo en pantalla |
|---|---|---|---|
| **Final 1 — Pumacahua y Avilés repelen el cerco** | Llega T60 sin tomar el Cusco (o el ejército se disuelve, §5) | Lo que ocurrió: el cerco se levanta y el ejército se retira | **"Final histórico"** |
| **Final 2 — Rápido y decidido** | Cusco tomado **antes de T40** | Túpac Amaru, atendiendo la urgencia de Micaela, actúa rápido y doblega a la defensa de Pumacahua antes de que lleguen refuerzos | **"Final alternativo (contrafactual)"** |
| **Final 3 — La batalla del Cusco** | Cusco tomado **entre T40 y T60** (con refuerzos llegando o presentes) | Tras una lucha encarnizada, la logística y la estrategia permiten tomar la ciudad incluso con los refuerzos de Lima | **"Final alternativo (contrafactual)"** |

- **Sobre el rótulo:** recomendamos **"Final histórico"** en vez de "verdadero": todos los finales son "verdaderos" dentro del juego; lo que distingue al primero es que **coincide con lo que ocurrió**. Los alternativos se rotulan **"contrafactual"**, que es lo que enseña (y lo que ya dice `04_Guion` §7).
- **Sentido de logro sin distorsionar:** los finales 2 y 3 celebran la partida del jugador ("Lo lograste: ...") y, a continuación, la pantalla de 2 columnas muestra **"Lo que ocurrió"** (`04_Guion` X-01/X-02). El final 1 no es "perder": se presenta como "Viviste lo que vivió el ejército rebelde" + qué decisiones pesaron.
- ✅ **DA-39:** T40–T60 es todo **Final 3** (entre T40 y T50 los refuerzos "ya están en camino").

### 3.1 Estructura técnica de los finales
```text
EndingDefinition (ScriptableObject)
├── id, titleKey, bodyKey            → textos localizables
├── label                            → Historico | Alternativo
├── condition                        → CuscoTomadoAntesDe(T40) | CuscoTomadoEntre(T40,T60) | FinDeCalendario | EjercitoDisuelto
├── illustration  : Sprite           → SIEMPRE (mínimo viable)
├── cinematic     : TimelineAsset?   → OPCIONAL; si existe, se reproduce antes de la ilustración (saltable con Esc)
└── statsToShow                      → turnos, desertores, turnos sin víveres, unidades finales…
```
La presentación elige: si hay cinemática → la reproduce; si no → muestra la ilustración con el texto. Así el MVP sale con **3 ilustraciones** y las cinemáticas se agregan después sin tocar código.

## 4. Estructura del turno (estilo Civ VI) — DA-40

```text
1. INICIO DE TURNO (automático, orden fijo)
   a. Calendario: hitos de §1 (cartas, avisos, llegada de Avilés)
   b. Auras: se registra qué unidades están en rango de cada líder (vale todo el turno)
   c. Producción: cada orden −1 turno; las que llegan a 0 entregan su resultado
   d. Obras y recolección de varios turnos: avanzan / entregan
   e. Raciones: consumo según estado (Abastecido de la reserva, Desplegado de su carga)
   f. Abandono: +1 a quien terminó el turno anterior forrajeando o sin víveres; a 4 → se retira
   g. Establo (cría), encargos del Tambo, reclutados en marcha: avanzan
   h. Se restaura el movimiento; mosqueteros rebeldes que dispararon pasan de "Recargando" a "Listo"
2. FASE DEL JUGADOR (libre, como Civ VI)
   Cada unidad, en el orden que quiera: mover, atacar, equipar, montar/desmontar, iniciar producción,
   forrajear (queda marcada: no se mueve), usar habilidades, cambiar modo de Micaela.
   "Terminar turno" avisa si hay unidades sin órdenes.
3. FIN DEL TURNO DEL JUGADOR
   Se resuelven los forrajeos · se chequean objetivos · se chequea "Cusco tomado" (§2)
4. FASE REALISTA (IA)
   Patrullas, detección, ataques, Movilización de Pumacahua
5. CHEQUEO DE FINAL → si no hay final, turno + 1
```

Cada paso es un método del Dominio con su prueba; el orden fijo hace el juego **determinista** (misma partida = mismo resultado).

## 5. ¿Existe la derrota? — DA-41
**Recomendación:** no hay pantalla de "derrota", pero sí un **final anticipado**: si el ejército queda por debajo de **N unidades** (config, p. ej. 3) o se retira todo lo desplegado sin poder rehacerse, la partida **salta al Final 1** con una variante de texto ("el ejército se disolvió antes de llegar"). Motivo: sin esto, un jugador sin tropas tendría que pasar 20 o 30 turnos vacíos hasta T60 (soft-lock de aburrimiento). Encaja con la invariante I10 del TDD.

## 6. Producción (estilo Civ, calculada una sola vez) — DA-42

**Problema:** las bonificaciones (Artesano, *Maestra logística* de Micaela) no deben recalcularse cada turno ni cambiar una orden ya iniciada.

**Propuesta: órdenes de producción con duración fijada al iniciarse.**
```text
ProductionOrder
├── item        : ItemDefinition       (qué se produce, costo, turnos base)
├── building    : Building             (dónde)
├── worker      : Unit?                 (quién, si hace falta)
├── totalTurns  : int   ← se calcula UNA VEZ al crear la orden:
│                        max(1, base − bonusArtesano − bonusMicaela − …)
└── remaining   : int   ← baja 1 en cada "Inicio de turno"
```
- Los recursos se **descuentan al iniciar** la orden (como Civ al comprar; evita órdenes sin recursos).
- Si Micaela se aleja o llega después, **no afecta** a órdenes ya iniciadas: premia planificar (colocarla antes de encargar).
- **Colas:** cada edificio de fabricación tiene **N ranuras** (Herrería 1; más herrerías improvisadas = más ranuras en paralelo, P-01). Encadenar varias órdenes en la misma ranura (cola estilo Civ) → 🟡 Extensión; en el Núcleo, una orden por ranura.
- La previsualización muestra "Listo en N turnos" ya con bonificaciones.

## 7. Economía propuesta [D] (valores iniciales, a balancear)

### 7.1 Reserva inicial (Tinta)
| Comida | Madera | Metal | Pólvora | Textiles | Objetos en el Depósito |
|---:|---:|---:|---:|---:|---|
| 40 | 10 | 6 | 12 | 6 | 3 mosquetes, 4 lanzas, 4 huaracas, 2 tacllas, 1 lazo, 1 martillo, 2 monturas, 2 alforjas |
Base: en Tinta se obtuvieron fusiles, un cajón de pólvora y mulas **[B]**. Escala 1 unidad ≈ 1 000 personas: 3 mosquetes representan un armamento de fuego escaso.

### 7.2 Obtención de recursos (trabajo en bucle, §11.1)
| Fuente | Herramienta | Ciclo | Rinde por ciclo | ≈ por turno | Bonus |
|---|---|---:|---|---:|---|
| Chacra (maíz) | Taclla | 3 turnos | +8 Comida | 2,7 | Agricultor +50 % · Micaela recolección +1 |
| Corral (en ciudad) | Lazo | 2 turnos | +4 Comida y +2 Textil | 2 / 1 | Pastor +50 % · Micaela +1 |
| Rebaño fuera de la ciudad (ovejas, vacas, llamas) | Lazo | 2 turnos | +4 Comida (sin textil fuera de la ciudad) | 2 | Pastor +50 % |
| Vizcachas (caza) | — (cualquier unidad) | 2 turnos | +3 Comida a su propia carga | 1,5 | — |
| Bosque (talar) | **Hacha** | 2 turnos | +5 Madera (de un stock finito, §11.2) | 2,5 | — |
| Obraje | — | 2 turnos | +3 Textil | 1,5 | Micaela logística −1 turno |
| Casa del corregidor (desmantelar un lote) | Pico o martillo | 2 turnos | +3 Metal · máx. 6 lotes | 1,5 | Constructor −1 turno |
| Tambo (encargo de pólvora) | Arriero | 6 turnos | +6 Pólvora · 1 a la vez por tambo | 1 | Alerta alta +2 turnos |
| Establo (cría) | — | 4 turnos | +1 Caballo · cuesta 3 Comida · tope 6 | — | — |

### 7.3 Fabricación (Herrería salvo indicación)
| Objeto | Costo | Turnos base | Lógica |
|---|---|---:|---|
| Taclla | 1 Madera + 1 Metal | 1 | Palo con punta |
| Lazo | 1 Textil | 1 (Obraje) | Fibra trenzada |
| Martillo | 1 Madera + 2 Metal | 2 | Mucho metal |
| Pico | 1 Madera + 2 Metal | 2 | Mucho metal |
| Lanza | 2 Madera + 1 Metal | 1 | Asta larga, punta |
| Huaraca | 1 Textil | 1 (Obraje) | Tejida: barata, abundante **[A]** |
| Mosquete | 2 Madera + 3 Metal + 3 Pólvora + 1 Textil | 3 | Caro y lento: escasez histórica **[A]** |
| Alforjas | 2 Textil + 1 Metal | 1 | Bolsas con herrajes |
| Montura | 2 Textil + 1 Metal + 1 Madera | 2 | Cuero, fuste y hebillas |
| **Hacha** | 1 Madera + 1 Metal | 1 | Para talar (§11.2) |
Herrería improvisada: +1 turno a todo (P-01).

### 7.4 Comprobación rápida de equilibrio
- 10 unidades en la ciudad consumen **5 Comida/turno**. Una chacra trabajada rinde 8 cada 4 turnos ≈ **2/turno**; con agricultor ≈ 3. → Hacen falta **2–3 chacras + 1 corral** trabajándose para sostener 10 unidades: la logística manda, como en el diseño original.
- Pólvora inicial 12 = **4 mosquetes nuevos**; cada encargo (+6) = 2 más cada 6 turnos si se dedica un arriero. El mosquete sigue siendo escaso.
- Metal: 6 iniciales + 18 de la casa del corregidor = **24 en toda la partida**: alcanza para armar a ~12 lanceros o ~6 mosqueteros, no para todo. Obliga a elegir.

## 8. Combate — DA-43 ✅

### 8.1 Qué decidía las batallas en este escenario (lo que ya documenta el proyecto)
- **Armamento:** los rebeldes, sobre todo hondas, piedras, lanzas y garrotes; pocas armas de fuego y artillería **[A]**. Lewin lo consideró decisivo; Serulnikov lo relativiza **[A]**.
- **Posición y altura:** las alturas (Picchu, Sacsayhuamán) dominaban la ciudad **[A/B]**.
- **Número y sorpresa:** Sangarará fue una victoria rebelde con gran superioridad numérica **[A]**.
- **Información y detección:** Saylla (vanguardia destruida) se asocia a haber sido avistados **[B]**.
- **Logística y cohesión:** el ejército se disolvía por falta de alimento **[A]** — ya modelado por raciones y abandono.

### 8.2 Propuesta: modificadores estilo Civ VI sobre la fórmula determinista actual
`Daño = max(1, Ataque + bonos − Defensa − bonos del terreno del defensor)`, con estos bonos (valores en `TerrainDefinition` y config):

| Factor | Efecto | Inspiración |
|---|---|---|
| **Elevación** | +1 defensa por nivel de elevación a favor del defensor; +1 ataque a distancia desde más alto | Colinas de Civ VI + alturas del Cusco |
| **Bosque** | +1 defensa | Civ VI |
| **Cruzar río** | −2 al atacante que ataca cruzando | Civ VI |
| **Fortificado** | +1 defensa si la unidad no se movió el turno anterior | Civ VI |
| **Flanqueo** | +1 ataque por cada aliado adicional adyacente al objetivo | Civ VI / ya en `03_Balance` |
| **Jinete** | +2 ataque al cargar (si se movió ≥ 2 casillas antes de atacar); −1 defensa en bosque | Caballería |
| **Líderes y auras** | Según P-01 §8 | — |
| **Recarga** | Mosquetero rebelde: dispara 1 de cada 2 turnos (P-01) | Formación militar |

Si esta propuesta te sirve, se cierra DA-43; si durante el día se te ocurre otra cosa, se ajusta antes de pasarla a `03_Balance`.

## 9. Decisiones

| ID | Tema | Recomendación |
|---|---|---|
| DA-38 | Tomar el Cusco: A) Túpac Amaru en la plaza, < 2 realistas y habilidad; B) ciudad sin realistas | ✅ Decidida |
| DA-39 | T40–T60 = Final 3 | ✅ Decidida |
| DA-40 | Estructura del turno | ✅ Decidida |
| DA-41 | Final anticipado en vez de derrota | ✅ Decidida |
| DA-42 | Producción con duración fijada al iniciar | ✅ Decidida |
| DA-43 | Combate: modificadores estilo Civ VI (§8.2) | ✅ Decidida |
| DA-44 | Rótulos "Final histórico" / "Final alternativo (contrafactual)" | ✅ Decidida |
| DA-45 | Economía inicial como punto de partida | ✅ Decidida (ajustada por §7.5 y §11) |
| DA-46 | Trabajo en bucle con progreso en la casilla y anti-abuso (§11.1) | ✅ Decidida |
| DA-47 | Tala con **hacha**, madera finita por casilla, el bosque no desaparece (§11.2) | ✅ Decidida |
| DA-48 | Casilla = terreno + relieve + cobertura + recurso; montaña bloquea visión y da visión desde la cima (§12) | ✅ Decidida |
| DA-49 | Fortificaciones: ciudad del Cusco +2 defensa, Sacsayhuamán +3 (§12.4) | ✅ Decidida |
| DA-50 | Tomasa Tito Condemayta como reclutadora; pueblos aliados envían comuneros periódicamente (§13) | ✅ Decidida |
| DA-51 | Recursos animales andinos: ovejas, vacas, **llamas/alpacas**, **vizcachas** (en vez de liebres) (§12.3) | ✅ Decidida |
| DA-52 | Sin animaciones por tipo de terreno (§14) | ✅ Decidida |
| DA-53 | Escala del mapa: rejilla recortada ≈ 450 casillas, ~20+ casillas Tungasuca–Cusco, se afina con pruebas de movimiento antes de congelar (§17) | ✅ Decidida |
| DA-54 | Código de color de control territorial respetando la paleta de 07 (§18.1) | ✅ Decidida |
| DA-55 | Refuerzos realistas pasivos desde pueblos realistas (§18.2) | ✅ Decidida |

## 10. Qué queda después de P-02 (del listado de P-01 §13)
3. Mapa del escenario (nuevo tamaño) · 4. Objetivos v2 alineados con las 3 fases · 8. IA realista v2 · 9. Interfaz (wireframes) · 10. Verificación histórica. Con P-02 cerrada, estos pueden trabajarse en paralelo, y los documentos 01–12 ya se pueden actualizar.


## 11. Trabajo en bucle, tala y anti-abuso

### 11.1 Trabajo asignado en bucle — DA-46
- Una unidad con la herramienta adecuada se **asigna** a una casilla de producción y trabaja **en bucle** hasta que el jugador la reasigne. No hay que volver a darle la orden cada ciclo.
- El **progreso vive en la casilla**, no en la unidad: `TileWork { worker, cycleTurns, progress, yieldSnapshot }`.
- **Anti-abuso:**
  1. El rendimiento del ciclo se **calcula al iniciar el ciclo** (con los bonus de ese momento: profesión, Micaela) y se guarda en `yieldSnapshot` (misma regla que la producción, DA-42).
  2. Si el trabajador **se va o se cambia**, el progreso del ciclo **se pierde** (vuelve a 0). No se puede "dejar casi listo" y meter a un especialista al final.
  3. Una casilla admite **un solo trabajador**.
  4. El trabajador queda **Ocupado**: no se mueve ni combate mientras trabaja (puede dejar el trabajo en cualquier momento, perdiendo el progreso).
- El rendimiento por ciclo es mayor que antes porque el ciclo es más largo, así que el promedio por turno se mantiene (§7.2).

### 11.2 Tala — DA-47
- Herramienta **Hacha** (1 Madera + 1 Metal). Mantiene la temática y la regla "cada trabajo tiene su herramienta"; no hace falta una profesión nueva.
- Cada casilla de bosque tiene un **stock de madera** (p. ej. 30, en el editor de mapa). Al agotarse, **el bosque sigue existiendo** (cobertura, defensa, ocultamiento), solo deja de rendir madera.
- 🟡 Extensión: regeneración lenta (+1 cada 5 turnos hasta el tope).

## 12. Casillas: terreno, relieve, cobertura y recurso — DA-48

### 12.1 Cuatro capas (como en Civ VI, adaptado)
Sí: en Civ VI una casilla puede ser *pradera + colina + bosque + ovejas* a la vez. Proponemos lo mismo:

| Capa | Valores | Qué define |
|---|---|---|
| **Terreno base** | Valle (cultivable), Pradera/pajonal, Puna, Río, Laguna, Ciudad | Forrajeo, qué se puede construir (el Valle admite chacra) |
| **Relieve** | Plano · Colina · Montaña | Costo de movimiento, defensa, **visión** |
| **Cobertura** | Ninguna · Bosque | Madera, defensa +1, ocultamiento |
| **Recurso** | Maíz, ovejas, vacas, llamas/alpacas, vizcachas… | Qué trabajo se puede hacer |

Esto **reemplaza** la "elevación 0–3" de P-01 por el **relieve** (más fácil de pintar y de leer). El editor de mapa pinta cada capa por separado.

### 12.2 Relieve y visión
| Relieve | Movimiento | Defensa | Visión |
|---|---|---|---|
| Plano | según terreno | 0 | normal |
| Colina | +1 | +1 | **+1** |
| Montaña | 3 (transitable, lenta) | +2 | **+2 y ve por encima de todo** (sin bloqueo) |

- **La montaña bloquea la visión** de quien está más abajo: un explorador en el valle no ve lo que hay detrás de un cerro. Quien está **en la cima** ve todo lo que alcanza su radio (+2).
- Algoritmo: línea hexagonal entre observador y casilla; se bloquea si una casilla intermedia es montaña y el observador no está en montaña. ~1 día de trabajo; lo vale porque la exploración es central.
- 🟡 Extensión: el bosque también bloquea la visión desde el plano.
- **No es sobrediseño** si se limita a esto: 3 relieves, una regla de bloqueo.

### 12.3 Recursos animales andinos (DA-51)
Ovejas y vacas (introducidas en la Colonia, ya presentes en 1780) y, para más identidad andina y valor educativo, **llamas y alpacas** (lana y carga) y **vizcachas** (caza) en lugar de liebres, que no son de la zona **[A: fauna andina; B: uso específico en 1780]**. Todos son "rebaño" o "caza" en la lógica; cambian el modelo y el icono.

### 12.4 Fortificaciones (DA-49)
| Lugar | Modificador | Base |
|---|---|---|
| Zona de ciudad del Cusco | +2 defensa (trincheras y barricadas de los defensores) | Defensas improvisadas durante el cerco **[B, verificar]** |
| Sacsayhuamán | +3 defensa (muros incas + altura) | Posición realista en las alturas **[B]** |
| Picchu | Colina/montaña (relieve) | Campamento rebelde **[A]** |
Se implementa como un campo `defenseBonus` en la casilla (o en un "edificio" Fortificación), así se puede ajustar o quitar.

## 13. Reclutamiento y mano de obra — DA-50

Con el trabajo en bucle, la mano de obra es el recurso más valioso. Tres fuentes:

| Fuente | Cómo | Ritmo |
|---|---|---|
| **Contacto** | Cualquier unidad que llega junto a comuneros neutrales visibles de un pueblo los recluta (1) | Según exploración |
| **Tomasa Tito Condemayta** (líder) | Unidad de **reclutamiento y exploración** (visión 4, movimiento 5). Habilidad **"Convocar"** en un pueblo neutral: recluta **2** comuneros de su cupo y convierte al pueblo en **aliado**. Recarga 3 turnos | Activo |
| **Pueblos aliados** | Un pueblo aliado envía **1 comunero cada 5 turnos** a Tinta mientras le quede cupo | Pasivo |

- Base histórica: Tomasa Tito Condemayta, cacica de Acos, tenía fuerza propia y correspondencia militar **[A]**; los curacas aliados movilizaban gente de sus pueblos **[A]**.
- Tomasa pasa del 🟡 al 🟢 Núcleo (tiene un papel mecánico claro).
- Sin edificio nuevo: el reclutamiento sigue ligado a **explorar y visitar pueblos**, que es lo que el juego quiere enseñar.

## 14. Animaciones y terreno — DA-52
**No hacen falta animaciones distintas por terreno** (ni para caminar ni para combatir), ni para la entrega ni para una versión publicada modesta:
- La diferencia se comunica con **velocidad de desplazamiento**, la **altura** del modelo sobre el relieve y **efectos** (salpicadura al cruzar el río, polvo en la puna).
- 🔵 Futuro (si se publica): *IK de pies* para que apoyen bien en pendientes y alguna variante de combate. Es pulido, no un requisito.
- En la ciudad: mismas animaciones; el modificador de defensa (§12.4) es regla, no animación.

## 15. Localidades para el mapa (para ir armándolo)

Orden aproximado de sur a norte por el corredor del Vilcanota y los alrededores. **Verificar el orden y las posiciones en un mapa real** antes de pintar; el mapa es un esquema.

| Zona | Localidades | Papel en el juego [D] |
|---|---|---|
| **Base rebelde (sur)** | **Tungasuca** (base de mando), **Tinta** (centro logístico: Depósito, Herrería, Establo), **Pampamarca**, **Surimana**, **Yanaoca** | Inicio; zona de ciudad rebelde |
| **Pueblos del oeste** | **Pomacanchi** (obraje), **Acopía**, **Acomayo**, **Sangarará**, **Acos** (Tomasa Tito Condemayta) · **Laguna de Pomacanchi** | Pueblos neutrales, obraje, cupos |
| **Corredor bajo** | **Combapata**, **Checacupe**, **Cusipata**, **Quiquijana** (tambo), **Urcos** | Camino real; chacras; primeras posiciones realistas |
| **Corredor alto** | **Huaro**, **Andahuaylillas**, **Oropesa**, **Laguna de Huacarpay (Lucre)**, **Saylla**, **San Jerónimo**, **San Sebastián** | Aproximación al Cusco; caballería realista; Saylla |
| **Cusco y alturas** | **Cusco** (Plaza de Armas), **Sacsayhuamán**, cerro **Picchu** | Objetivo final; fortificaciones |
| **Realistas y periferia** | **Paruro** (sur, auxiliares), **Chinchero** (noroeste, Pumacahua), vía de **Paucartambo** (abasto del Cusco, noreste) | Origen de auxiliares y del abasto de la ciudad |
| **Punas** | Punas al este y oeste del corredor (Canas, Paruro) | Rutas lentas y ocultas |
| **Río** | **Vilcanota** a lo largo del corredor | Cruces con penalización (combate) |

## 16. Implementación gradual y "assets grises" (greybox)
Tu percepción es correcta. Se llama **greyboxing** o **blockout**: primero se hace que el juego **funcione y se sienta bien** con formas simples (prismas hexagonales de color plano, cápsulas para unidades, cubos para edificios) y después se **reemplazan** por el arte final. En este proyecto ya está previsto:
- Cada prefab tiene un hijo **`Visual`**; el placeholder vive ahí y el modelo final lo reemplaza sin tocar código (`07_Biblia_de_Arte` §7).
- Los terrenos del editor de mapa empiezan como prismas coloreados con la paleta; el kit de terreno de la pista de arte los reemplaza.
- Orden por módulos: rejilla → mapa editable → movimiento/visión → turnos/raciones → producción → combate → IA → líderes → finales; el arte entra en paralelo cuando cada pieza ya se juega.

## 17. Escala del mapa y ciudades exageradas — DA-53

**Referencia del equipo:** captura satelital de la zona Cusco–Tinta con una rejilla de gridmaker (≈ 50 × 28 ≈ 1 400 hexágonos).

**Exagerar las ciudades es correcto** y es lo habitual en juegos de estrategia (Civ, Total War): el mapa usa una **escala abstracta** que comprime el campo vacío y agranda los asentamientos. Lo que debe respetarse para que siga siendo fiel:
- las **posiciones relativas** y el orden de los pueblos a lo largo del Vilcanota;
- la **topología**: el río, el camino real (hoy ruta 3S), las lagunas de Pomacanchi y los pasos entre valles;
- que el Cusco sea **la zona más grande** del mapa.

Un cartel en la pantalla del mapa ("Mapa a escala libre") basta para el aula.

**Problema de tamaño.** Con 1 400 casillas y movimiento de 2–5 por turno, el mapa se sentiría vacío. Cada casilla hay que pintarla a mano en 4 capas, y además ocupa niebla y arte. La experiencia es de ~30–45 min y el equipo es de 2 personas.

**Propuesta:**
1. **Recortar** al corredor útil. Norte: Pisac–Pachatusan. Sur: Acomayo–Acos–Pomacanchi. Oeste: Cusco–Anta, con Paruro como flanco. Este: Tinta/Tungasuca–Pitumarca.
2. **Agrandar el hexágono ~2,5–3×.** Objetivo: **≈ 28 × 16 (≈ 450 casillas)**; mínimo aceptable 24 × 14. En `MapDefinition` el tamaño sigue siendo configurable.
3. **Distancia objetivo** Tungasuca → Cusco: **≈ 16–20 casillas** por el camino real. Con movimiento 2–3 son 7–9 turnos de marcha pura, y cabe dentro de una fase de 20 turnos, con tiempo para producir, reclutar y combatir.
4. **Tamaños:**
   - Cusco: zona de 7–10 casillas (plaza + anillo + Sacsayhuamán al norte, en colina).
   - Pueblos importantes (Tungasuca, Tinta, Sangarará, Pomacanchi, Urcos, Quiquijana): 2–3 casillas.
   - Pueblos menores: 1 casilla.
5. **Validar antes de pintar:** una prueba de recorrido (greybox) midiendo turnos reales de Tungasuca al Cusco.

**Construir en relieve (respuesta a la duda del tambo en colina):** `BuildingDefinition` declara `allowedTerrains` y `allowedReliefs`, y el validador de colocación revisa las capas de la casilla. Por eso un tambo en colina es solo un dato.
- Propuesta: tambo permitido en plano y colina. En colina gana +1 de visión, por la regla general de colina, sin reglas extra.
- En montaña no se puede construir.
- Las ciudades se pintan en plano, salvo Sacsayhuamán (colina + fortificación).

**Resultado (DA-53):** el equipo rehízo la rejilla (~450 casillas, 20+ entre Tungasuca y el Cusco).
- Pueblos: 3 casillas. Cusco: 7–9 casillas.
- Tamaño de mapa y movimiento son **dos perillas de datos** (`MapDefinition`, `UnitDefinition`). Se afinan con el sistema de rejilla y movimiento en greybox y **se congelan antes de meter assets**.
- Métrica a medir: turnos de marcha Tungasuca → Cusco (objetivo 7–10) y decisiones por turno.

## 18. Control territorial y refuerzos — DA-54, DA-55

### 18.1 Código de color (borde de la zona del asentamiento)
Respeta `07_Biblia_de_Arte` §paleta: rebeldes = terracota, realistas = índigo, sin "rojo malvado", y la regla anti-daltonismo (color + forma).

| Estado | Color del borde | Forma / patrón (anti-daltonismo) |
|---|---|---|
| Cusco (objetivo) | Ocre dorado | Borde doble + icono de estrella; relleno interior índigo mientras sea realista |
| Pueblo realista | Índigo `#2F4B7C` | Borde continuo + estandarte rombo |
| Pueblo neutral | Gris | Borde punteado |
| Pueblo neutral aliado (envía comuneros) | Terracota claro | Borde discontinuo (rayas) + icono de comunero |
| Pueblo rebelde | Terracota `#A5533A` | Borde continuo + estandarte círculo |

Nota: la propuesta del equipo era azul = rebelde, rojo = realista y verde = aliado. Se cambió por dos razones:
- **coherencia con 07**, que ya fija terracota/índigo y prohíbe el "rojo malvado";
- rojo/verde es la combinación que más confunde el daltonismo.

Los colores son datos (`FactionDefinition.color`), así que se pueden cambiar sin código.

### 18.2 Refuerzos realistas pasivos
- Cada pueblo realista con guarnición genera **1 unidad realista cada N turnos** (propuesta N = 8, configurable), con **tope** de unidades vivas por pueblo (propuesta 3).
- Si el rebelde **toma el pueblo**, el refuerzo se corta: tomar Paruro u otros pueblos realistas se vuelve un objetivo secundario con sentido.
- **Chinchero** no genera refuerzo pasivo: su aporte ya es la *Movilización* de Pumacahua (2 auxiliares, espera 8, máx. 3). Así no se cuenta dos veces.
- Se suma a los eventos del calendario (T40 salen más tropas, T50 llega Avilés). Hay que balancear para no ahogar la fase 1.
- Qué pueblos eran realistas en 1780: **[B] verificar** (Paruro, Chinchero, Cusco y alrededores).

