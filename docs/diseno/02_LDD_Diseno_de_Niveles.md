# 02 — LDD: Documento de Diseño de Niveles
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 1.0 (borrador) · **Estado:** 🟡 en revisión
**Depende de:** `01_GDD`, `03_Balance_y_Economia.md`, `05_Biblia_de_Lore.md`

> **Advertencia cartográfica obligatoria:** el mapa es un **esquema de juego**, no un mapa histórico. Distancias relativas razonables, geometría deliberadamente no cartográfica. Cartel en pantalla: *"esquema, no mapa histórico"* **[D]**.
> Marcas: **[A]/[B]/[C]/[D]** como en el GDD.

---

## 1. Visión del nivel

Un único escenario con tres actos, jugados sobre el mismo mapa. Las unidades pasan de un acto a otro. Duración objetivo: 30+ minutos (≈ 30–45 turnos).

**Geografía base [A]:** corredor del Vilcanota: Cusco – San Jerónimo – Saylla – Oropesa – Andahuaylillas – Urcos – Quiquijana – Combapata – Tinta – Tungasuca; punas a ambos lados; laguna de Pomacanchi (entre Pomacanchi y Acopía, provincia de Acomayo); cerro Picchu que domina el Cusco. Sacsayhuamán como posición realista **[B]**. Vía de Paucartambo como abasto del Cusco **[B]**.

## 2. El mapa

### 2.1 Zonas y cantidad de hexágonos (~36) [D]

| Zona | Contenido | Hex |
|---|---|---:|
| **A. Base rebelde** | Tungasuca (base de mando), Tinta (centro logístico), Pampamarca, Yanaoca/Surimana | 6 |
| **B. Pomacanchi–Acomayo** | Pueblos de Pomacanchi y Acomayo, chacras, laguna (2 hex intransitables) | 6 |
| **C. Corredor bajo** | Combapata, Quiquijana, Urcos (camino real; chacras) | 6 |
| **D. Corredor alto** | Andahuaylillas, Oropesa, San Jerónimo, Saylla | 6 |
| **E. Puna norte** | Rutas de altura al norte del corredor | 4 |
| **F. Puna sur** | Rutas de altura al sur (Paruro, lado realista) | 3 |
| **G. Cusco y alturas** | Ciudad (no destructible), Picchu, Sacsayhuamán, vía de Paucartambo | 5 |
| | **Total** | **36** |

### 2.2 Esquema conceptual (no cartográfico)

```text
                           N ↑
   PUNA NORTE  ·  ·  ·  ·  ·  ·  ·  ·  ·  ·  ·  ·  ·  Paucartambo ·
                                                       ⛰ Picchu
                                                    ┌── Sacsayhuamán
   Tungasuca ─ Tinta ─ Combapata ─ Quiquijana ─ Urcos ─ Andahuaylillas
       │                                          ─ Oropesa ─ S.Jerónimo ─ Saylla ─ CUSCO
   Pampamarca        ~laguna~
   Pomacanchi ─ Acomayo         PUNA SUR (Paruro)  ·  ·  ·  ·  ·  ·  ·  ·
```

### 2.3 Dos ejes, dos filosofías
- **Camino real por el fondo del valle:** costo bajo, rápido, expuesto a detección.
- **Rutas de puna:** costo alto, lentas, ocultas y con ventaja de posición si hay combate.
La decisión "qué ruta" es la decisión central del Acto II (objetivo 6).

### 2.4 Casillas-edificio en el mapa (ubicación propuesta) [D]

| Casilla | Ubicación | Cant. |
|---|---|---:|
| Base de mando | Tungasuca | 1 |
| Chacra | Zona A (2), B (2), C (2), D (1) | 7 |
| Taller / herrería | Tinta (1), Acomayo (1) | 2 |
| Pueblo (reclutamiento) | Tungasuca, Tinta, Pomacanchi, Acomayo | 4 |
| Curato / iglesia | Pomacanchi, Urcos, Oropesa | 3 |
| Tambo / posta | Tinta, Quiquijana | 2 |

Cupos de reclutamiento y rendimientos: `03_Balance_y_Economia.md`.

### 2.5 Posiciones realistas ocultas (objetivo 5) [D, ubicaciones B]

| # | Posición | Zona | Nota |
|---|---|---|---|
| P1 | Puesto de vigilancia | C (Urcos–Quiquijana) | Vigía: activa detección |
| P2 | Destacamento de caballería (Laisequilla/Varcárcel) | D (Oropesa–Andahuaylillas) | Caballería opera al sur de la ciudad **[B]** |
| P3 | Destacamento en Saylla | D | Saylla: choque del 2 de enero **[B]** |
| P4 | Posiciones en Sacsayhuamán | G | **[B]** |

Objetivo 5 se completa al descubrir **3 de 4** (`03_Balance`).

## 3. Cadena de objetivos

### Acto I — Reunir (Zonas A, B)
Función: **tutorial integrado** y construcción de la fuerza inicial. Toda la mitad norte bajo niebla.

| # | Objetivo | Cumplimiento [D] | Mecánica que enseña |
|---|---|---|---|
| 1 | Explora los alrededores de Tungasuca | Revelar 8 hexágonos | Movimiento, niebla, Explorador |
| 2 | Asegura la comida de la tropa | Reserva ≥ 30 | Casilla chacra: cosechar |
| 3 | Recluta una fuerza inicial | 10 unidades | Pueblo: reclutar; cupos |
| 4 | Visita Pomacanchi y Acomayo | Entrar en ambas casillas-pueblo | Capitanes locales informan: deserción y falta de armas (**[B]**, confirmar en Walker) |

**Decisión de la fase:** cuánto esperar. Cada turno extra suma reclutas pero consume comida, sube deserción y acerca los refuerzos.

### Acto II — Subir el valle (Zonas C, D, E, F)

| # | Objetivo | Cumplimiento [D] | Mecánica |
|---|---|---|---|
| 5 | Localiza las posiciones realistas | 3 de 4 descubiertas (contador visible) | Exploración, detección |
| 6 | Elige tu ruta | Entrar en zona D por valle o por puna | Costos, exposición |
| 7 | Alcanza las alturas sobre el Cusco | Ocupar Picchu | Ocupación, combate |

**Regla de detección (traduce Saylla):** si una unidad realista con línea de visión sobre la vanguardia rebelde sobrevive al turno, la ciudad queda avisada y el contador de refuerzos avanza.

### Acto III — El cerco (Zona G)

| # | Objetivo | Cumplimiento [D] |
|---|---|---|
| 8 | Resuelve el cerco | Completar **una** vía: |

| Vía | Cómo se juega | Costo estratégico |
|---|---|---|
| **Asalto** | Atacar posiciones de la ciudad con el ejército disponible | Ejército hambriento y mal armado; refuerzos ya visibles |
| **Cerco de abasto** | Ocupar hexágonos de abasto (vía de Paucartambo) y esperar rendición | Gasta turnos y comida |
| **Intimación y negociación** | Emisarios; cada turno de parlamento es un turno regalado | Gana tiempo el enemigo |

🔶 **DA-03:** si el alcance aprieta, implementar 2 vías (asalto + cerco de abasto) y dejar la negociación como texto.
🔶 **DA-12:** definir si "control del hexágono Cusco" y "rendición" son finales distintos o el mismo.

**Regla dura:** el hexágono Cusco no admite destrucción.

## 4. Enemigos y colocación (IA realista)

Detalle de estadísticas: `03_Balance_y_Economia.md`. Colocación inicial [D]:

| Unidad | Posición inicial | Comportamiento |
|---|---|---|
| Vigía | P1 | Estático; si ve unidad rebelde y sobrevive el turno → alerta |
| Caballería | P2 | Patrulla el corredor D; busca **detectar y avisar**, no batalla campal |
| Milicia / auxiliares | Cusco, Saylla | Defensa |
| Tropa regular | — | **Refuerzo** desde Lima: aparece en Cusco al vencer el evento |
| Guarnición Sacsayhuamán | P4 | Ventaja defensiva de altura |

Los auxiliares indígenas aparecen en la interfaz **por su curacazgo** (Chinchero, Paruro, Oropesa) y **no** como "enemigo genérico"; la ficha 4 se muestra antes del primer contacto.

## 5. Ritmo (pacing)

| Fase | Turnos aprox. | Intensidad | Qué siente el jugador |
|---|---|---|---|
| Acto I | 1–12 | Baja → media | Aprende; administra; presión de comida |
| Acto II inicio | 13–20 | Media | Niebla, dudas de ruta; **aviso previo de las cartas (T16–18)**; evento T20 si no localizó |
| Acto II fin | 21–30 | Media → alta | Detección, escaramuzas, aviso de refuerzos (T27–29) |
| Acto III | 30–45 | Alta | Decisión final con recursos escasos y refuerzos visibles |

```text
Tensión
  ▲                                              ╱‾‾ Acto III
  │                          ╱‾‾‾╲___╱‾‾‾╲___╱
  │              ╱‾‾╲___╱‾‾‾╱   (T20 cartas)   (refuerzos)
  │  ___╱‾‾‾‾‾‾‾‾
  └──────────────────────────────────────────────────► turnos
     Acto I           Acto II                 Acto III
```

Los momentos de alivio se sitúan tras cada fase: ficha histórica y pausa narrativa (carta o briefing).

## 6. Puntos de aprendizaje por lugar

| Lugar | Ficha / contenido | Disparo |
|---|---|---|
| Tungasuca / Tinta | Micaela y la retaguardia | Briefing inicial |
| Pomacanchi / Acomayo | Deserción por falta de alimento; falta de armas | Objetivo 4 |
| Primer pueblo con iglesia | Ficha 3 — La excomunión | Entrada a la casilla |
| Primer combate con arma de fuego | Ficha 2 — Hondas contra fusiles | Combate |
| Contacto con auxiliares | Ficha 4 — Indios en los dos bandos | Primer contacto |
| Picchu con vista al Cusco | Ficha 5 — ¿Por qué no atacó antes? | Ocupación |
| Refuerzos de Lima | Ficha 6 | Evento |

## 7. Casos límite de diseño de nivel
- Jugador que **no explora**: el evento del T20 lo fuerza; objetivo 5 sigue activo.
- Jugador que **se queda** en Acto I: comida baja, ficha 1, deserciones; no puede quedarse indefinidamente.
- Jugador que **pierde Tinta**: derrota narrativa.
- Jugador que va **solo por la puna**: llega tarde; los refuerzos aparecen por turno fijo.
- Jugador que ataca sin explorar: queda sin visibilidad y sufre por detección; consecuencia, no muerte inmediata.

## 8. Decisiones abiertas de este documento
`DA-03` · `DA-11` (pueblos y cupos) · `DA-12` · `DA-04` (calibración de turnos) · `DA-10` (verificar [B]).
