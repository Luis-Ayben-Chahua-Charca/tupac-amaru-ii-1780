# 02 — LDD: Documento de Diseño de Niveles
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.1 · **Estado:** 🟡 en revisión · **Fecha:** 30-09-2026
**v2.0:** integra P-01 y P-02 (mapa de ~450 casillas, casilla por capas, pueblos y cupos, calendario de 60 turnos, objetivos v2 por fase, refuerzos realistas y control territorial).
**v2.1 (30-09-2026):** integra P-03 (bosques que ocultan y emboscadas, explorador en el Depósito, IA con visibilidad propia; nuevas fechas de hitos).
**Depende de:** `01_GDD` (reglas), `03_Balance_y_Economia.md` (todos los números), `05_Biblia_de_Lore.md` (hechos históricos), `07_Biblia_de_Arte.md` (paleta), `11_Arquitectura_Tecnica_TDD.md` (`MapDefinition`, `Tile`)

> **Advertencia cartográfica obligatoria:** el mapa es un **esquema de juego**, no un mapa histórico. Respeta posiciones relativas y topología; comprime el campo vacío y agranda los asentamientos. Cartel en pantalla: *"Mapa a escala libre"* **[D]**.
> Marcas: **[A]** documentado · **[B]** discutido, verificar · **[C]** conjetura · **[D]** decisión de diseño. Todo valor nuevo de este documento es **[D]**; los números definitivos viven en `03_Balance` (aquí solo hay valores propuestos o de ejemplo).
> Alcance: 🟢 **Núcleo** · 🟡 **Extensión** (solo si M3 se cumple el 11 nov) · 🔵 **Futuro**.

---

## 1. Visión del nivel

Un único escenario, **un mapa** y un **calendario de 60 turnos = 3 fases × 20** (`turnosPorFase` configurable; probar 15). Las fases no imponen tareas: el calendario dispara hitos y presiones (§6) y los objetivos orientan sin bloquear (§7). Duración objetivo: **40–60 min** (30–45 con L = 15), a medir en playtests.

**Geografía base [A]** (`05_Lore` §3): corredor del Vilcanota con el camino real hacia el Collao: Cusco – San Jerónimo – Saylla – Oropesa – Andahuaylillas – Urcos – Quiquijana – Combapata – Tinta – Tungasuca; punas a ambos lados; laguna de Pomacanchi entre Pomacanchi y Acopía; cerro Picchu que domina el Cusco. Sacsayhuamán como posición realista y Paucartambo como vía de abasto **[B]**.
**Referencia del equipo [D]:** captura satelital con rejilla de ~30 × 15 hexágonos. Las localidades que no figuran en `05_Lore` (Checacupe, Cusipata, Huaro, Lucre, Pitumarca, Marcaconga, Acos, Colcha, Pampacucho, Rondocán, Paccarectambo, Pisac, Ccatcca, Anta, Chinchero, Ausangate, Pachatusan) se usan por su **posición en la referencia**; todo dato histórico sobre ellas es **[B] verificar**.

## 2. Especificación del mapa 🟢 — DA-53

| Parámetro | Valor [D] | Nota |
|---|---|---|
| Rejilla | Hex *pointy-top*, coordenadas axiales (`11_TDD`) | El editor muestra además (columna, fila) para pintar |
| Tamaño | **33 × 25 = 825 casillas** (decisión 04-11; TC-MAP-14 (a) y TC-3D-05; mínimo aceptable 24 × 14) | Configurable en `MapDefinition`; se congela al medir (b)–(d) (§6.3) |
| Escala | Abstracta ("Mapa a escala libre"); hexágono ~2,5–3× más grande que en la rejilla original | Pueblos ~3 casillas; Cusco 7–9 (la zona más grande) |
| Orientación | Norte arriba. Cusco al **noroeste** (arriba-izquierda); Tinta/Tungasuca al **sureste** (abajo-derecha) | El corredor cruza el mapa en diagonal |
| Distancia clave | Tungasuca → Cusco: **20+ casillas** por el camino real | Objetivo 7–10 turnos de marcha (§6.3) |
| Coordenadas | Orientativas, en (columna, fila) con (0,0) en la esquina NO | Se ajustan en el editor sobre la imagen de referencia |

### 2.1 Bordes (recorte al corredor útil)
- **Norte:** Pisac – Pachatusan (el Vilcanota sale del mapa hacia Pisac).
- **Sur:** Acomayo – Acos – Pomacanchi.
- **Oeste:** Cusco – Anta, con **Paruro** como flanco suroeste (ruta 117). Chinchero en el borde noroeste (hacia Urubamba/Maras, fuera del mapa).
- **Este:** Tinta/Tungasuca – Pitumarca; nevados del Ausangate en la esquina NE.
- Las casillas de borde son montaña o puna sin recursos (marco natural); no hay salidas jugables salvo las de la IA (§8).

### 2.2 Zonas A–G [D]

| Zona | Región | Localidades | Función en el juego | Casillas aprox. |
|---|---|---|---|---:|
| **A. Base rebelde** | Sureste (Canas/Tinta) | Tungasuca, Tinta, Pampamarca, Surimana, Yanaoca | Inicio, zona de ciudad de Tinta, producción | ~45 |
| **B. Lagunas y pueblos del sur** | Sur-centro | Acopía, Laguna de Pomacanchi, Pomacanchi, Sangarará, Marcaconga, Acomayo, Acos | Pueblos neutrales, obraje, Tomasa, cupos | ~80 |
| **C. Corredor bajo** | Centro-este | Combapata, Checacupe, Pitumarca, Cusipata, Quiquijana, Urcos | Camino real, chacras, tambo, primer puesto realista | ~70 |
| **D. Corredor alto** | Centro-norte | Huaro, Andahuaylillas, Lucre/Oropesa, Laguna de Huacarpay, Saylla, San Jerónimo, San Sebastián | Aproximación; caballería realista; Saylla | ~70 |
| **E. Cordilleras del norte y este** | N y NE | Pisac, Pachatusan, Ccatcca, Ausangate | Rutas altas, montañas que bloquean visión, llamas/alpacas | ~80 |
| **F. Flanco de Paruro** | Suroeste | Paruro, Paccarectambo, Rondocán, Colcha, Pampacucho | Pueblo realista con refuerzos pasivos; ruta alternativa por punas | ~65 |
| **G. Cusco y alturas** | Noroeste | Cusco (Plaza de Armas), Sacsayhuamán, Picchu, Anta, Chinchero | Objetivo final, fortificaciones, Pumacahua | ~40 |

### 2.3 Esquema de posiciones relativas (no a escala, no exacto)

```text
 N↑   0         5         10        15        20        25      29
  0   Chinchero·          ▲Pisac                                ❄❄
  1   · ■Sacsayhuamán          ▲▲▲Pachatusan                  ❄Ausangate
  2   ⛰Picchu  ◆◆◆                                    ·Ccatcca     ❄
  3 Anta     ◆CUSCO◆═S.Sebastián═S.Jerónimo═Saylla
  4          ◆◆◆                         ~Huacarpay~═Lucre/Oropesa
  5                                              ╲═Andahuaylillas
  6   Paccarectambo·                                ═Huaro═URCOS
  7                   Rondocán·                               ╲═Quiquijana
  8     ·Paruro (ruta 117)                                    Cusipata═╲   Pitumarca
  9                                     Sangarará·                  ═Checacupe
 10   Colcha·  ·Pampacucho       Acos·             ~~~~~~   Acopía     ╲═Combapata
 11                                  Acomayo· Marcaconga ~~Pomacanchi~~    ═TINTA═Tungasuca★
 12                                                 ~~~~~~        Pampamarca·   Surimana·
 13                                               Pomacanchi·
 ═ camino real (ruta 3S)   ~ laguna   ▲ montaña   ❄ nevado   ◆ zona de ciudad del Cusco
 El río Vilcanota acompaña al camino real desde Tinta hasta Huacarpay y gira al norte hacia Pisac [B].
```

### 2.4 Dos ejes, dos filosofías (se conserva de v1)
- **Camino real por el fondo del valle:** costo bajo (−25 %, decisión 04-11), rápido, **expuesto** a vigías y caballería.
- **Senderos y punas** (lado de Acomayo–Paruro o lado de Ccatcca): costo alto, lentos, ocultos tras los cerros (la montaña bloquea la visión) y con ventaja de posición si hay combate.
La elección de ruta es la decisión central de la fase 2.

## 3. Asentamientos 🟢 — cierra DA-11 (valores en `03_Balance` §8.1)

Tamaño = casillas de su **zona de asentamiento**. Cupo = comuneros neutrales reclutables (por contacto o con "Convocar"); la columna **Cupo** repite los valores de `03_Balance` §8.1 (fuente única; si cambian allí, se copian aquí). Control inicial histórico no verificado → **[B] `🔶 DA-57`**.

| Localidad | Zona | Pos. aprox. | Casillas | Control inicial | Papel / edificios [D] | Cupo [D] |
|---|---|---|---:|---|---|---:|
| **Tungasuca** | A | (27,11) | 3 | Rebelde | **Base de mando** (briefings, cartas); plaza de la ejecución de Arriaga **[A]** | 2 |
| **Tinta** | A | (25,11) | 3 | Rebelde | **Zona de ciudad rebelde**: **Depósito**, **Herrería**, **Establo**, Corral, 2 chacras; **Casa del corregidor** **[B: residencia del corregidor Arriaga]** | 4 |
| Pampamarca | A | (24,12) | 2 | Rebelde | Curacazgo de José Gabriel **[A]**; chacra | 2 |
| Surimana | A | (27,12) | 1 | Rebelde | Curacazgo de José Gabriel **[A]**; rebaño | 2 |
| Yanaoca | A | (26,13) | 1 | Rebelde | Base rebelde **[A]** (`05_Lore` §2.1, §3.1); captura del corregidor Arriaga **[A]**; posición a ajustar en el editor [D] | 2 |
| Combapata | C | (24,10) | 3 | Neutral | Chacra, vacas; primer pueblo del camino real | 2 |
| Checacupe | C | (23,9) | 3 | Neutral | Chacra; puente del camino real sobre el río **[B]**; iglesia (visual) | 2 |
| Pitumarca | C | (26,8) | 3 | Neutral | Punas con llamas/alpacas hacia el Ausangate | 2 |
| Cusipata | C | (21,8) | 3 | Neutral | Chacras | 1 |
| **Quiquijana** | C | (20,7) | 3 | Neutral | **Tambo inicial** (encargo de pólvora) | 2 |
| **Urcos** | C | (18,6) | 3 | Neutral **[B]** | Iglesia (visual); **puesto de vigilancia realista P1** en una colina vecina | 2 |
| Huaro | D | — | — | — | **Fuera del mapa (decisión 04-11)**: está demasiado cerca de Andahuaylillas | — |
| Andahuaylillas | D | (14,5) | 3 | Neutral | Iglesia (visual); patrulla de caballería P2 | 1 |
| **Lucre / Oropesa** | D | (12,4) | 3 | **Realista [B]** | Iglesia (visual) en Oropesa; **guarnición P5** (refuerzos pasivos); auxiliares por curacazgo **[B]** | 0 |
| **Saylla** | D | (10,7) | 3 | Neutral **[B]** | **Destacamento realista P3** (choque del 2 de enero **[B]**); sin cupo por la presión realista | 0 |
| San Jerónimo | D | (9,6) y (8,7) | 3 | Neutral **[B]** | Chacras; última parada antes de la ciudad | 0 |
| San Sebastián | D | (8,6) y (7,7) | 3 | Neutral **[B]** | Contiguo a la zona de ciudad del Cusco | 0 |
| Acopía | B | (21,10) | 3 | Neutral | Ovejas; borde este de la laguna | 2 |
| **Pomacanchi** | B | (18,13) | 3 | Neutral | **Obraje [B]**; iglesia (visual); deserciones reportadas **[B]** | 3 |
| **Sangarará** | B | (16,9) | 3 | Neutral | Iglesia (visual, **patrimonio vivo** **[A]**; no se juega combate en el templo); ovejas | 3 |
| Marcaconga | B | (15,11) | 3 | Neutral | Rebaño; paso entre la laguna y Acomayo | 1 |
| **Acomayo** | B | (13,11) | 3 | Neutral | Chacras; falta de armas reportada **[B]** | 3 |
| **Acos** | B | (11,10) | 3 | **Neutral aliado** | Cacicazgo de **Tomasa Tito Condemayta** **[A]**; envía comuneros (DA-50) | 3 |
| **Paruro** | F | (4,8) | 3 | **Realista [B]** | **Guarnición** de auxiliares de Paruro **[A: auxiliares; B: guarnición]**; refuerzos pasivos (DA-55); **guarnición P6** | 0 |
| Paccarectambo | F | (3,6) | 3 | Neutral | Puna; sendero hacia el Cusco | 1 |
| Rondocán | F | (7,7) | 3 | Neutral | Paso entre Acos y Paruro | 1 |
| Colcha · Pampacucho | F | (1,10) · (5,10) | 3 c/u | Neutral | Pueblos de puna; rebaños | 1 c/u |
| **Chinchero** | G | (1,0) | 3 | **Realista** | Curacazgo de **Pumacahua** **[A]**. **Sin refuerzo pasivo**: su aporte es la *Movilización* (DA-55) | 0 |
| Anta | G | (0,3) | 3 | Realista **[B]** | Borde oeste; decorativo, sin guarnición | 0 |
| **Cusco** | G | (4,3) | **7** | **Realista** | Zona de ciudad = **Plaza de Armas** (casilla marcada) + anillo de 6; fortificación **+2** (DA-49); no se destruye (I1) | 0 |
| **Sacsayhuamán** | G | (3,1) | 1 | Realista | **Colina + fortificación +3** (DA-49) **[B]**; **fuera** de la zona de ciudad (no cuenta para "Tomar el Cusco") | — |
| **Picchu** | G | (2,2) | 1 | Libre → Neutral en el modelo (no existe «Libre»; decisión 04-11) | Relieve colina/montaña; campamento rebelde del cerco **[A]**; vista sobre la ciudad | — |
| Pisac · Ccatcca | E | (11,0) · (22,2) | 3 c/u | Neutral | Pueblos de altura; llamas/alpacas | 1 c/u |

- **Totales** (`03_Balance` §8.1): **45** = 12 en la base (Tungasuca, Tinta, Pampamarca, Surimana, Yanaoca) + 33 en el resto de pueblos (Huaro queda fuera del mapa, decisión 04-11). Con el tope de 16 unidades (`03_Balance` §2) y la pérdida de cupo por abandono, sobra gente: **la mano de obra la limita el tiempo y la exploración**, no el cupo. Ajustar en playtests.
- **Pueblos con 3 casillas** (DA-53): una casilla central (plaza, edificio principal) + 2 de chacra o corral. Los de 1–2 casillas (Surimana, Yanaoca, Pampamarca) son deliberadamente menores.
- **Iglesias:** solo visuales (patrimonio vivo). La primera que el jugador ve dispara la ficha 3 (La excomunión) como evento de lugar. Ninguna iglesia se destruye ni se daña.
- **Tomar un pueblo realista [D, 🔶 DA-56]:** al final del turno del jugador, **ninguna unidad realista** en la zona del pueblo y **al menos una rebelde** dentro → pasa a rebelde; su refuerzo pasivo se corta. Neutral → aliado solo con "Convocar" de Tomasa.

## 4. Guía de pintado del terreno 🟢 — DA-48, DA-51

Capas según `01_GDD` §7.2. Costos (`03_Balance` §6), defensa (§9) y forrajeo (§7.3); aquí solo **dónde** se pinta cada cosa.

| Capa | Dónde pintarla | Cantidad orientativa |
|---|---|---|
| **Valle (cultivable)** | Franja de 2–3 casillas a cada lado del Vilcanota, de Tinta a Huacarpay; fondos de Acomayo y Paruro | ~90 |
| **Pradera / pajonal** | Transición valle–puna; alrededores de la laguna de Pomacanchi | ~80 |
| **Puna** | Altiplanos: este (Pitumarca, Ccatcca), sur (Pomacanchi–Acomayo), oeste (Paruro, Colcha) | ~140 |
| **Colina** (relieve) | Laderas del corredor; cerros entre el corredor y la zona B; **Picchu**, **Sacsayhuamán**, colina del vigía de Urcos | ~70 |
| **Montaña** (relieve) | **Pachatusan** (bloque de 3–4 casillas al norte de Oropesa–Saylla), **Ausangate** (esquina NE), cordón entre Urcos y Acos, bordes | ~40 |
| **Bosque** (cobertura) | Manchas pequeñas en quebradas y laderas (queñuales / alisos **[B]**; nada de eucalipto, que es posterior) | **85** casillas (decisión del humano, 26-11; ver abajo), **stock 30** de madera c/u; **ocultan unidades** (ver abajo) |
| **Laguna** (intransitable) | **Pomacanchi** (3–4 casillas); **Huacarpay** (1–2); Acopía y Pampamarca (1 c/u, opcional **[B]**) | 6–8 |
| **Río** (en **aristas**, no en casillas) | Vilcanota: de Tinta al noroeste junto al camino hasta Huacarpay; luego al norte hacia Pisac **[B]**. Pitumarca: afluente corto. Se **pinta en las aristas** entre casillas a lo largo del Vilcanota; las casillas a ambos lados siguen siendo valle, pueblo, etc. **Ambas deben permitir río** (`ReliefRules.allowsRiver`) y no ser laguna (decisión 15-10, `07` §6.1.8): hasta el S5 solo el plano (el cauce va por el fondo del valle); desde ART-T20 también colina y montaña (quebradas) | ≈ 25 aristas [D: recontar al pintar] |
| **Camino real** | Tungasuca – Tinta – Combapata – Checacupe – Cusipata – Quiquijana – Urcos – Huaro – Andahuaylillas – Oropesa – Saylla – San Jerónimo – San Sebastián – Cusco (ruta 3S) | ~22 |
| **Sendero** | Tinta–Pampamarca–Pomacanchi; Acopía–Sangarará–Acomayo–Acos–Rondocán–Paruro–Cusco (ruta 117); Urcos–Ccatcca; Checacupe–Pitumarca; Cusco–Pisac | ~40 |
| **Ciudad** (terreno base) | Las 7 casillas de la zona de ciudad del Cusco (plano) | 7 |

- **Río (en aristas):** cruzar una arista con río cuesta +1 (`03_Balance` §6.1); atacar **a través de** ella da −2 al atacante (DA-43). El camino real cruza en **puentes o vados** (arista con río + camino real, sin recargo); Checacupe como puente principal **[B]**. No bloquea la visión y puede terminar en una laguna (Huacarpay).
- **Montaña:** transitable pero lenta, sin construcción, forrajeo 0; **bloquea la visión** de quien está abajo y da visión +2 a quien está en la cima. Colocar el Pachatusan de modo que **oculte Saylla desde Andahuaylillas**: obliga a explorar.
- **Bosque (P-03, `🔶 DA-59`):** toda unidad en bosque queda **oculta** para el enemigo salvo con un enemigo adyacente o tras atacar (`01_GDD` §7.5; valores en `03_Balance` §6.4). Por eso **dónde** se pinta cada mancha decide las **emboscadas de ambos bandos**: un bosque junto al camino real o a una ruta de patrulla es un escondite rebelde y también un lugar donde la IA realista puede esperar. Evitar bosques pegados a Tinta o a la Plaza de Armas; preferir quebradas y laderas del corredor y de las rutas de senderos (§2.4).
  - **Colocación (decisión 26-11, #154):** 7 bosques. (1) 4–5 junto al camino real y a las rutas de patrulla, en quebradas y laderas (**colina, no montaña**): emboscada para ambos bandos. (2) 2–3 en la ruta alternativa por Acomayo y Paruro: cobertura para los exploradores. (3) Al menos uno a ≤ 2 casillas del vigía P1 (colina de Urcos). (4) Ninguno dentro de una zona de asentamiento ni a menos de 2 casillas del anillo del Cusco (si no, el cerco final se vuelve trivial).
  - **Decisión del humano (26-11, #154):** el mapa queda con **85 bosques** (todos «Bosque»: ocultan, +1 de movimiento, stock 30), no 7. Los del borde se conservan como entorno. El Planificador propuso dejar 7–10 como Bosque y el resto como «Arboleda» visual; el humano prefirió dejarlos todos como Bosque. Es el **primer punto del playtest** (ocultación e IA).
  - **DA-59, parte de colocación: cerrada 26-11 con la captura de #154; valores de ocultación (explorador, vigía) abiertos hasta el playtest.**
  - **Nota histórica [B]:** no conocemos combates en bosques en esta campaña (el cerco se peleó en valles, laderas, alturas y pueblos: Sangarará, Saylla, el Picchu); verificar que no haya ninguno registrado. Los bosques de la sierra eran pequeños (queñuales, alisos) y **no había eucaliptos** (llegaron en el siglo XIX). El bosque que oculta es una **abstracción de la cobertura** (bosquecillos, quebradas, matorrales) [D].
- **Asentamientos** siempre en plano, salvo Sacsayhuamán (colina + fortificación). El tambo admite colina (+1 visión).

### 4.1 Recursos (capa recurso)
| Recurso | Dónde | Cant. |
|---|---|---:|
| **Cultivos (chacra: maíz, papa, quinua, trigo)** | Valle o pradera llana, nunca puna (`03` §7.8, TC-MAP-07): Tinta 2, Pampamarca 1, Combapata 1, Checacupe 1, Cusipata 2, Andahuaylillas 1, San Jerónimo 1, Acomayo 2. **Cultivo:** maíz en el valle bajo (Tinta, Combapata, Checacupe, Cusipata, San Jerónimo, Andahuaylillas); papa y quinua en las zonas altas (Pampamarca, Acomayo); trigo **[B]** en 1–2 chacras. El cultivo es un dato visual y educativo, **sin efecto en el rendimiento** (`03` §7.5, decisión 22-10) | 11 |
| **Corral** | **Corral de Tinta** en (31,21), junto a la zona de ciudad y fuera de ella: variante de datos con Comida + Textil (decisión 26-11; **posición: decisión del humano, 26-11, #31**: pasó de (31,22) a (31,21) para no saturar la ciudad, y en (31,22), ahora dentro de la zona de Tinta, va el Depósito). Un corral más en Marcaconga [D, humano] | 2 |
| **Ovejas** | Acopía, Sangarará, Marcaconga, Surimana y Tinta (bajo el corral) | 5 |
| **Vacas** | Combapata, Andahuaylillas | 2 |
| **Llamas / alpacas** | Punas de Pitumarca, Ccatcca, Pomacanchi y una más (decisión del humano, 26-11) | 5 |
| **Vizcachas** (caza) | Colinas rocosas: laderas de Urcos, Picchu, alrededores de Acos y Paruro | 5 |
| **Frutales** (capulí y molle; recolección) | Valles junto a pueblos del corredor, **fuera** de las zonas de ciudad y pueblo; cerca de Checacupe, Cusipata, Quiquijana y Urcos (decisión 26-11: Huaro quedó fuera del mapa) | 4 |
| **Bosque maderable** | §4, stock 30 c/u (DA-47) | 85 |
- **Mapa final (#154, 26-11; decisión del humano, aceptada por el Planificador):** **40 cultivos** (20 maíz, 10 papa, 6 quinua y 4 trigo **[B]**), **9 chacras construidas** (no 11: alcanzan, 2 chacras y 1 corral sostienen a 10 unidades), 2 corrales, 5 ovejas, 2 vacas, 5 llamas/alpacas, 5 vizcachas, 4 frutales y 85 bosques. **Los cultivos sin chacra son decorativos hasta que exista construir (E2).** La tabla de arriba es el reparto guía; el balance de comida con estas cantidades es `DA-63` (`03` §12).
- **Sin recursos en terreno Ciudad/pueblo (decisión 26-11):** la zona de ciudad es entorno; ni recursos ni edificios de producción (`03` §7.8).
- **Construidos en el editor (decisión 26-11):** las chacras y el Corral de Tinta se colocan **construidos** en el editor sobre su recurso (construir en partida es 🟡, `03` §7.8). Rebaños fuera de la ciudad, vizcachas, frutales y bosques: **solo recurso**. La chacra de Huaro pasó a Andahuaylillas (Huaro quedó fuera del mapa, decisión 04-11).
- **Edificios de asentamiento (#31, decisión del humano, 26-11):** Tinta: Depósito (31,22), Herrería (32,22), Casa del corregidor (32,23) y Establo (31,24); Base de mando en Tungasuca (25,23); Obraje en Pomacanchi (19,20); iglesias (visuales) en Oropesa, Urcos, Andahuaylillas, Sangarará, Checacupe y Pomacanchi. Para no saturar la ciudad, el Corral de Tinta queda fuera de la zona, en (31,21), y la casilla (31,22) pasa a la zona de Tinta.
Rendimientos y ciclos: `03_Balance` §7.5 (ej.: chacra, ciclo 3 turnos, +8 Comida).

## 5. Posiciones iniciales 🟢 [D] (composición en `03_Balance` §7.4 y §10.1; estadísticas en §4–§5)

### 5.1 Rebeldes
| Unidad | Posición | Equipo / nota |
|---|---|---|
| **Túpac Amaru II** | Tungasuca (Base de mando) | A pie; puede montar en el Establo de Tinta |
| **Micaela Bastidas** | Tinta | Modo inicial: *Maestra de la recolección* |
| **Tomasa Tito Condemayta** | Acos | Controlable desde T1 (visión propia en la zona B). Alternativa `🔶 DA-56`: se une al primer contacto con Acos |
| 7 comuneros | Tinta (**una unidad por casilla**: en la zona de ciudad y sus casillas vecinas; las posiciones exactas se fijan en el editor) | 2 Agricultores con taclla, 1 Pastor con lazo, 1 Artesano con martillo; 3 sin profesión ni equipamiento (se equipan en el Depósito, objetivo 1.1) |
| Caballos | Establo de Tinta | 2 (1 ensillado con una montura del stock inicial) |
| Animales de carga | Corral de Tinta | 2 (para formar arrieros) |
| Depósito | Tinta | Reserva inicial y objetos restantes: `03_Balance` §7.4 (3 mosquetes, 4 lanzas, 4 huaracas, 1 montura, 2 alforjas, 1 equipo de explorador) |
Niebla: visibles las zonas de Tinta/Tungasuca y de Acos; explorada la silueta del corredor (camino real) sin unidades.

### 5.2 Realistas (`🔶 DA-57`: guarniciones **[B]**)
| Pos. | Unidad | Lugar | Comportamiento (§8) |
|---|---|---|---|
Composición (tipos y cantidades): **`03_Balance` §10.1** (lista única; aquí se repite solo como referencia y debe coincidir).

| Pos. | Unidad (`03_Balance` §10.1) | Lugar | Comportamiento (§8) |
|---|---|---|---|
| — | **Mateo Pumacahua** + 3 milicias (1 en la Plaza de Armas) + 1 soldado de línea, más el contingente móvil de 2 milicias | Zona de ciudad del Cusco | Defensa; *Lealtad a la corona*; *Movilización*. Al inicio hay **6** unidades en la zona más Pumacahua (4 del mínimo + 2 del contingente móvil, que sale en T6; umbral de Movilización: ≤ 2; `14_Diseno_de_IA` §3.1) |
| P4 | 1 soldado de línea | Sacsayhuamán (**fuera** de la zona de ciudad) | Estático, +3 fortificación |
| P3 | 1 soldado de línea + 1 auxiliar de lanza (destacamento) | Saylla | Patrulla corta Saylla–San Jerónimo |
| P2 | 1 dragón (Laisequilla y Varcárcel **[B]**) | Andahuaylillas | Patrulla Oropesa–Urcos; detectar y avisar |
| P1 | 1 vigía | Colina junto a Urcos | Estático; alerta |
| P5 | 1 auxiliar de lanza (guarnición) | Oropesa | Defiende el pueblo; genera refuerzo pasivo |
| P6 | 2 auxiliares de lanza (guarnición) | Paruro | Defienden; generan refuerzo pasivo |
Total: **11 unidades + Pumacahua** (`03_Balance` §10.1). Los auxiliares se muestran **por su curacazgo** (Paruro, Chinchero, Oropesa **[B]**), nunca como "enemigo genérico".

## 6. Calendario y ritmo 🟢 — DA-01, DA-04 (cerradas)

### 6.1 Hitos (L = 20; fracciones de fase, se mueven si L cambia)
| Turno | Hito | Qué pasa en el mapa [D] |
|---|---|---|
| **T0** | Intimación al Cusco **[B]** | Texto; la cámara recorre el corredor de Tinta al Cusco (ilustración opcional) |
| T1–T15 | Fase 1: preparación | Tutorial en cadena (§7.1); refuerzo pasivo de Paruro/Oropesa desde T8 |
| **T16, T18** | Avisos de las cartas | Rumores de deserción; contador de posiciones descubiertas visible |
| **T20** | **Cartas de Micaela** | Efecto solo si < 3 posiciones realistas descubiertas (`03_Balance` §3) |
| T21–T39 | Fase 2: aproximación | Corredor, tambo, ruta; tomar el Cusco antes de T40 → Final 2 |
| **T40** | Más tropas se van + rumores | Si el Cusco no fue tomado: se retiran las 2 unidades con más abandono |
| **T50** | **Llega Avilés** | Avilés + tropa regular en la zona de ciudad (`03_Balance` §3, §10.4); +3 ataque en la ciudad |
| **T60** | Fin del calendario | Cusco no tomado → Final 1 ("Final histórico") |
Final anticipado (DA-41): ejército por debajo de N unidades → Final 1 con variante de texto.

### 6.2 Curva de tensión
```text
Tensión
  ▲                                            T50 Avilés ╱‾‾‾ T60
  │                             T40 ╱‾‾‾‾╲____╱‾‾‾‾‾‾‾‾‾‾
  │               T20 ╱‾╲______╱‾‾‾‾
  │  T0 ____╱‾‾‾‾‾‾‾‾   (cartas)       (se van + rumores)
  └──────────────────────────────────────────────────────► turnos
      Fase 1 (aprender, preparar)  Fase 2 (acercarse)   Fase 3 (Cusco)
```
Alivios tras cada hito: ficha histórica o carta/briefing (`04_Guion`).

### 6.3 Medición del ritmo (antes de congelar el mapa, Sprint 2)
1. **Prueba de recorrido en greybox** con el mapa pintado solo en terreno + relieve + camino: contar turnos Tungasuca → Plaza de Armas para (a) comunero a pie por camino real, (b) jinete por camino real, (c) comunero por senderos del oeste (Acomayo–Paruro), (d) con marcha forzada.
2. **Objetivo:** (a) **7–10 turnos**; (c) al menos +40 % sobre (a); (b) ~la mitad de (a).
3. **Si (a) < 7:** alargar el corredor (más casillas entre pueblos) o bajar el movimiento base. **Si (a) > 10:** recortar zonas E/F o subir el movimiento. Movimiento (`UnitDefinition`), bono de camino (`royalRoadFactor`, `trailFactor`) y tamaño (`MapDefinition`) son las **perillas de datos**.
   > 🔶 **Aviso:** con los valores actuales de `03_Balance` §6.1 (movimiento 3, camino real −50 % entonces, valle 1) un comunero cruza **~6 casillas por turno** → **~4 turnos** Tungasuca → Cusco con 20+ casillas, por debajo de 7–10. La prueba de recorrido del S2 decide entre: **movimiento base 2**; **bono de camino −25 %** (o −50 % solo en el camino real, sin bono en senderos); o **más casillas** en el corredor (~42–60 con 6 casillas/turno; ~28–40 con 4). Objetivo: **7–10 turnos**. Registrar la elección en `03_Balance` §13.
   > ✅ **Resuelto (decisión 04-11):** movimiento 3, **camino real −25 % (`royalRoadFactor` 0,75)** y sendero −25 % (`trailFactor` 0,75). La prueba del Issue #29 con el mapa de 33 × 25 dio **9 turnos con movimiento 2 y 6 con movimiento 3 y factores 0,5 / 0,75**; el resultado con 0,75 / 0,75 queda en `03_Balance` §13. `trailFactor` 1,0 queda en reserva: se aplica solo si el caso (c) no sale al menos un 40 % más lento que (a).
4. Registrar además decisiones por turno y minutos por fase; con L = 15 repetir 1 partida.
5. El mapa se **congela antes de meter assets** (M1, 14 oct); el resultado va al registro de ajustes de `03_Balance` §13.

## 7. Objetivos v2 por fase — 🔶 DA-56 (propuesta)

**Principios:** cadena estilo *Warcraft* (un objetivo lleva al siguiente y cada uno enseña una mecánica), pero **ninguno es obligatorio ni bloquea**: el jugador puede ignorarlos, completarlos en otro orden o tomar el Cusco cuando pueda. Los finales dependen solo del calendario y de "Tomar el Cusco" (`01_GDD` §15–16). La única condición con efecto es la de T20 (posiciones descubiertas). Recompensa: marca ✓ y un texto breve de Micaela o Túpac Amaru (`04_Guion`); sin recursos extra en el Núcleo.

### 7.1 Fase 1 — Preparación (T1–T20, zonas A, B, C) · tutorial integrado
| # | Objetivo | Cumplimiento [D] | Enseña |
|---|---|---|---|
| 1.1 | Arma a tu gente | Equipar 2 unidades en el Depósito | Equipamiento → trabajo |
| 1.2 | Asegura la comida | Completar 1 ciclo en una chacra | Trabajo en bucle, anti-abuso |
| 1.3 | Suma comuneros | Reclutar 2 neutrales por contacto (Tinta/Tungasuca) | Reclutamiento, cupos |
| 1.4 | Tomasa convoca | Usar "Convocar" en un pueblo neutral de la zona B | Líder reclutadora, pueblo aliado |
| 1.5 | Forma un arriero | Alforjas + animal de carga; usar Repartir o aceptar el encargo del tambo de Quiquijana | Logística, raciones, abandono |
| 1.6 | Consigue información | **Descubrir ≥ 3 posiciones realistas** (P1–P6; contador visible) | Exploración, relieve y visión, detección |
| (opc.) | Madera para la herrería | Fabricar un hacha y talar 1 ciclo | Producción, tala |
Si 1.6 no está cumplido en T20, las cartas tienen efecto (avisos en T16 y T18). P1 (Urcos), P2 (Andahuaylillas) y P6 (Paruro) están al alcance en la fase 1.

### 7.2 Fase 2 — Aproximación (T21–T40, zonas C, D, F)
| # | Objetivo | Cumplimiento [D] | Enseña |
|---|---|---|---|
| 2.1 | Asegura el corredor | Sin unidades realistas en la zona C al final de un turno | Combate, flanqueo, río |
| 2.2 | Pólvora del sur | Completar un encargo de pólvora en el tambo | Tambo, alerta (retraso) |
| 2.3 | Elige tu ruta | Entrar en la zona D por el camino real o por senderos/puna | Costo vs. exposición |
| 2.4 | Alcanza las alturas | Ocupar Picchu (ficha 5) | Relieve, visión sobre la ciudad |
| (opc.) | Corta los refuerzos | Tomar Paruro y/o Oropesa (§3) | Refuerzos pasivos |

### 7.3 Fase 3 — Tomar el Cusco (T41–T60, zona G)
| # | Objetivo | Cumplimiento |
|---|---|---|
| 3.1 | Toma el Cusco | **Vía A:** Túpac Amaru en la Plaza de Armas, < 2 realistas en la zona de ciudad y "Tomar la plaza" · **Vía B:** ninguna unidad realista en la zona de ciudad (DA-38) |
| (opc.) | Silencia Sacsayhuamán | Sin realistas en Sacsayhuamán (deja de disparar sobre la ciudad) |
El objetivo 3.1 está **activo desde T1**: tomar el Cusco antes de T40 da el Final 2; entre T40 y T60, el Final 3. La ciudad no se destruye (I1); los vencidos **se retiran**.

## 8. IA realista: colocación y comportamiento 🟢 (esquema)
Diseño detallado: `14_Diseno_de_IA`; aquí lo que el mapa necesita.

| Rol | Dónde | Comportamiento [D] |
|---|---|---|
| **Guarnición** | Cusco, Sacsayhuamán, Oropesa, Paruro | No sale de su zona salvo para atacar a una unidad adyacente; en el Cusco mantiene ≥ 1 unidad en la Plaza |
| **Patrulla** | P2: Oropesa ↔ Urcos por el camino real · P3: Saylla ↔ San Jerónimo | Ruta fija (puntos en `MapDefinition`); al **ver** una unidad rebelde sube la alerta y vuelve hacia el Cusco; combate solo si tiene ventaja clara |
| **Vigía** | P1, colina de Urcos (visión +1 por colina) | Estático; si ve una unidad rebelde y sobrevive el turno → alerta. Detecta unidades ocultas a corta distancia (`03_Balance` §6.4, `🔶 DA-59`) |
| **Emboscada en bosque** | Bosques junto al camino real y a las rutas de patrulla (§4) | La IA puede esperar oculta en bosque (misma regla que el jugador, `01_GDD` §7.5); se revela al tener un rebelde adyacente o al atacar |
| **Refuerzo pasivo** (DA-55) | Oropesa y Paruro | 1 unidad cada 8 turnos desde T8, tope 3 vivas por pueblo; la nueva unidad refuerza la guarnición y, si está completa, marcha a la zona de ciudad del Cusco. **Se corta al tomar el pueblo.** El Cusco y Chinchero **no** generan pasivo |
| **Movilización** (Pumacahua) | Zona de ciudad | Si hay ≤ 2 realistas en ella: +2 auxiliares de Chinchero en la ciudad; recarga 8, máx. 3 usos (DA-35) |
| **Avilés** (T50) | Zona de ciudad | Llega con tropa regular; *Comandante*: +3 ataque en la zona de ciudad (DA-36) |
| **Captura de caballos** | Cualquier patrulla | Entra en la casilla de un caballo suelto sin rebeldes a 1 casilla → lo captura |
| **Alineación** | Pueblos neutrales (el más cercano al Cusco por costo de ruta) | Desde T6, cada 5 turnos sale un contingente de ≥ 2 unidades; tras 2 turnos en la zona sin rebeldes el pueblo pasa a Realista y deja 1 defensor; es reversible. Detalle en `14_Diseno_de_IA` §5 |
| **Columna** | Camino real hacia Tungasuca | Sale en T12 y T26 con 4 unidades (ninguna desde T40); el jugador recibe un rumor 1 turno después. Detalle en `14_Diseno_de_IA` §6 |

- **Alerta:** sube con cada detección; alta → el encargo del tambo se retrasa +2 turnos y las patrullas acortan su ruta hacia el Cusco. Umbrales en `03_Balance` §7.6.
- **Detección (traduce Saylla [B]):** la información decide; explorar por punas y detrás de montañas, o con exploradores ocultos, evita la alerta.
- **La IA no hace trampa (P-03):** usa el mapa de visibilidad de su bando y solo conoce las unidades rebeldes que ve y que no están ocultas (`01_GDD` §7.5).
- La primera columna sale en T12 y llega en la fase 2 (`14_Diseno_de_IA` §6).

## 9. Control territorial — DA-54 (resumen)
Borde de la zona de asentamiento con **color + forma** (`07_Biblia_de_Arte` §3, regla anti-daltonismo; colores como datos en `FactionDefinition`):
**Cusco** ocre dorado, borde doble + estrella (relleno índigo mientras sea realista) · **Realista** índigo `#2F4B7C`, continuo + rombo · **Neutral** gris, punteado · **Neutral aliado** terracota claro, rayas + icono de comunero · **Rebelde** terracota `#A5533A`, continuo + círculo.
Estado inicial: rebeldes = zona A; aliado = Acos; realistas = Cusco, Sacsayhuamán, Oropesa, Paruro, Chinchero, Anta; el resto neutral.

## 10. Puntos de aprendizaje por lugar
| Lugar | Ficha / contenido | Disparo |
|---|---|---|
| Tungasuca / Tinta | Micaela y la retaguardia | Briefing inicial (T0) |
| Acos | Tomasa Tito Condemayta, cacica con fuerza propia **[A]** | Primer turno / primer "Convocar" |
| Pomacanchi / Acomayo | Deserción por falta de alimento; falta de armas **[B]** | Primera visita |
| Primer pueblo con iglesia | Ficha 3 — La excomunión | Evento de lugar |
| Primer combate con arma de fuego | Ficha 2 — Hondas contra fusiles | Combate |
| Contacto con auxiliares (Paruro, Oropesa, Chinchero) | Ficha 4 — Indios en los dos bandos | Primer contacto |
| Picchu con vista al Cusco | Ficha 5 — ¿Por qué no atacó antes? | Ocupación |
| Llegada de Avilés | Ficha 6 — Los refuerzos de Lima | T50 |
| Abandono (primera unidad que se retira) | Ficha 1 — Los soldados se van | Evento |

## 11. Casos límite de diseño de nivel
- **No explora:** en T20 las cartas tienen efecto; el contador de posiciones sigue visible y útil para la fase 2.
- **Se queda en la base:** la comida y el abandono no lo matan, pero el calendario avanza: T40 y T50 llegan igual; T60 → Final 1.
- **Corre al Cusco por el camino real:** posible (Final 2), pero la patrulla P2 y el vigía P1 lo detectan; sin pólvora ni raciones la vía A es difícil.
- **Solo por punas y senderos:** llega sin alerta pero tarde; los hitos son por turno fijo.
- **Pierde Tinta** (una unidad realista entra en su zona sin rebeldes): pierde *Abastecido* y los edificios hasta recuperarla; si el ejército cae por debajo de N → final anticipado (DA-41). No hay pantalla de derrota.
- **Ignora Paruro/Oropesa:** hasta 6 refuerzos pasivos vivos a la vez; tomar esos pueblos es la contramedida.
- **Caballo suelto** lejos de sus unidades: la patrulla lo captura.

## 12. Decisiones de este documento
- **Cerradas aquí o por v2:** DA-11 (pueblos y cupos: §3, valores en `03_Balance` §8.1), DA-53 (escala), DA-54 (colores), DA-55 (refuerzos), DA-03/DA-12 (reemplazadas por las 2 vías y los 3 finales), DA-04 (hitos en fracciones de fase).
- **Abiertas:** `🔶 DA-56` (objetivos v2, §7; condición de "tomar un pueblo", §3; Tomasa desde T1 o al contacto) · `🔶 DA-57` (control inicial y guarniciones de 1780 **[B]**, `05_Lore`) · `🔶 DA-59` **parcial**: colocación de bosques cerrada (26-11, §4); valores de ocultación y vigía (§8) en playtest · `🔶 DA-63` balance de comida con el mapa final (`03` §12) · `DA-10` (verificaciones [B]: Checacupe, casa del corregidor en Tinta, obraje de Pomacanchi, Saylla, cura de Urcos, vegetación).
