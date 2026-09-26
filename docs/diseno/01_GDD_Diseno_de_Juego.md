# 01 — GDD: Documento de Diseño de Juego
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 1.1 (borrador para revisión; 3D low-poly) · **Estado:** 🟡 en revisión
**Depende de:** `03_Balance_y_Economia.md` (valores numéricos), `02_LDD_Diseno_de_Niveles.md` (mapa y objetivos), `05_Biblia_de_Lore.md` (hechos históricos)

> **Convención de marcas** (heredada del dossier histórico): **[A]** documentado · **[B]** discutido, verificar · **[C]** tradición/conjetura · **[D]** decisión de diseño. Todo número o regla de este documento es **[D]** salvo que diga otra cosa.
> **Decisiones abiertas:** marcadas como `🔶 DA-xx` y listadas en `00_INDICE.md`.

---

## 1. Resumen ejecutivo

| Campo | Valor |
|---|---|
| Título de trabajo | Tupac Amaru II 1780 — *El camino al Cusco* |
| Género | Estrategia por turnos con gestión de recursos y campaña por objetivos |
| Plataforma | PC (Windows) |
| Motor | Unity + C# |
| Presentación | **3D low-poly**, cámara cenital en perspectiva (`07_Biblia_de_Arte` v2.0) |
| Público | Escolares de secundaria |
| Duración objetivo | 30+ minutos por partida |
| Modo | Un jugador, una campaña corta (1 mapa, 3 actos) |
| Propósito | Juego serio educativo: que el jugador comprenda por qué el ejército rebelde se enfrentó a la logística, la información y el tiempo |
| Episodio histórico | Marcha sobre el Cusco y cerco (13 dic 1780 – ene 1781) |

**Pitch en una frase:** *conduces un ejército campesino hacia el Cusco y descubres, turno a turno, que la comida, la información y el tiempo pesan tanto como las armas.*

## 2. Pilares de diseño

1. **Historia → sistema → decisión → consecuencia → aprendizaje.** Cada mecánica existe porque explica un hecho histórico.
2. **El lugar importa.** Las casillas-edificio hacen que el jugador decida *dónde* actuar, no solo *qué* hacer.
3. **Guiado, no libre.** Una cadena de objetivos lógicos (estilo Warcraft) evita la parálisis; el jugador siempre sabe qué se le pide, pero decide cómo.
4. **La presión es narrativa, no un contador.** Sin límite de turnos; los eventos forzados (estilo Frostpunk) empujan al jugador cuando tarda.
5. **Respeto.** Los comuneros no son carne de cañón; los indígenas del bando realista no son "traidores"; no se arrasa el Cusco. Ver `07_Biblia_de_Arte.md` §Representación y `05_Biblia_de_Lore.md` §Vocabulario.

## 3. Referencias de diseño

| Referencia | Qué se toma |
|---|---|
| **Warcraft (campañas)** | Cadena de objetivos con briefing; objetivos con verbos concretos; objetivos revelados progresivamente |
| **Frostpunk** | Eventos con plazo: si el jugador no los provoca a tiempo, el juego los fuerza; aviso previo; consecuencias no letales |
| **Civilization VI** | Mapa hexagonal, costos de movimiento, niebla de guerra, cola de producción |
| **Into the Breach** | Claridad de información: mostrar al jugador qué pasará antes de que pase |
| **Ultimate General: Gettysburg** | Estrategia histórica de escala acotada |
| **Serious games** (Mission US, Attentat 1942, This War of Mine) | Aprender por decisiones con consecuencias; fichas contextuales |

## 4. Bucle principal

### 4.1 Bucle de turno

```text
INICIO DE TURNO
  1. Se resuelven acciones en curso (cosecha, fabricación, reclutamiento)
  2. Consumo de comida → chequeo de deserción
  3. El jugador actúa: mover unidades / entrar a casillas-edificio / elegir acciones
  4. Exploración (se actualiza la niebla)
  5. Combate si hay contacto
  6. Chequeo de OBJETIVOS  → se completa / se revela el siguiente
  7. Chequeo de EVENTOS FORZADOS → avisos, cancelaciones, disparos
  8. Turno de la IA realista (patrullas, detección, refuerzos)
FIN DE TURNO
```

### 4.2 Bucle de campaña

```text
Briefing → Objetivo activo → Explorar / Producir / Mover → Decisión → Consecuencia → Ficha histórica → Siguiente objetivo
```

### 4.3 Sin límite de turnos
El número de turno es un **reloj interno** que solo usan los eventos con plazo (§9). No hay "turno máximo" que termine la partida. Ver `DA-01` sobre el calendario mostrado al jugador.

## 5. El jugador y su rol 🔶 DA-05

Propuesta: el jugador ocupa el lugar del **mando rebelde** (Túpac Amaru II), con **Micaela Bastidas como voz de la retaguardia** que envía cartas y briefings. Historiográficamente Micaela fue jefa efectiva de la retaguardia **[A]**, por lo que no aparece como "esposa que apoya".
Alternativa: rol abstracto ("el mando") sin identificarse con un personaje. **Pendiente de decisión.**

## 6. Mapa y casillas

### 6.1 Rejilla
- Rejilla hexagonal (coordenadas axiales). ~36 hexágonos relevantes. Detalle en `02_LDD_Diseno_de_Niveles.md`.
- Cada hexágono: **terreno** + opcionalmente **casilla-edificio** + opcionalmente **camino** + estado de visibilidad.

### 6.2 Terrenos y costos de movimiento

| Terreno | Costo | Notas |
|---|---:|---|
| Valle / llanura | 1 | Producción agrícola |
| Camino sobre cualquier terreno | −50 % (mín. 0,5) | Ej.: valle+camino 0,5; bosque+camino 1; montaña+camino 1,5 |
| Puna / altura | 2 | Ventaja defensiva y de ocultamiento |
| Montaña | 3 | Muy lento |
| Bosque | 2 | Oculta |
| Río / laguna | 3–4 o intransitable | Laguna de Pomacanchi intransitable **[A: existe; D: intransitable]** |
| Ciudad (Cusco) | 1 | **No destructible** |

> Los costos son valores de diseño, no históricos.

### 6.3 Casillas-edificio (mecánica central)
Una unidad que **termina su movimiento** sobre una casilla-edificio abre un menú con las acciones que su tipo puede ejecutar. Cada acción tiene costo, duración en turnos y resultado. Mientras dura, **la unidad queda ocupada** en la casilla.

| Casilla | Unidad | Acción | Duración | Resultado |
|---|---|---|---|---|
| Chacra | Comunero | Cosechar | 1 | + comida; luego descanso |
| Taller / herrería | Comunero | Fabricar arma simple (lanza/honda) | 1 | + 1 arma simple |
| Taller / herrería | Comunero | Fabricar mosquete | **3** | + 1 arma de fuego (escasa) |
| Taller | Comunero | Reunir materiales | 2 | + suministros |
| Pueblo | Cualquiera | Reclutar comunero | 1 | + 1 unidad (cupo por pueblo) |
| Curato / iglesia | Cualquiera | Pedir información | 1 | Revela región o posición |
| Tambo / posta | Explorador, Jinete | Enviar mensajero | 1 | Comunicación con retaguardia; puede disparar cartas |
| Base de mando | — | Leer correspondencia | — | Briefings y cartas |

Valores exactos de costo y rendimiento: `03_Balance_y_Economia.md`.

**Regla de justicia:** si una acción no puede ejecutarse (falta de recursos, cupo, unidad equivocada), el menú la muestra **deshabilitada con la razón**, nunca oculta.

## 7. Unidades

| Unidad | Rol | Notas de representación |
|---|---|---|
| **Comunero** | Unidad base: barato, numeroso, débil en campo abierto, bonificación en altura. Único que trabaja en casillas-edificio | Lleva nombre de un pueblo real de la zona. Si se pierde no se recupera y baja el cupo de ese pueblo |
| **Jinete** | Movilidad y golpe | — |
| **Explorador** | Visión amplia, sin capacidad de combate | — |

No se usa el término "infantería": los comuneros no eran soldados profesionales.
1 unidad ≈ 1 000 combatientes **[D]** (escala del dossier).

**Realistas** (control IA): tropa regular, milicias, caballería, auxiliares indígenas por curacazgo. Detalle en `03_Balance_y_Economia.md` §Unidades.

## 8. Recursos

| Recurso | Función |
|---|---|
| Comida | Sostiene a la tropa; se cosecha en chacras |
| Población / reclutas | Se convierte en unidades vía pueblos con cupo |
| Suministros | Insumo para fabricar armas |
| **Información** | **No es un número.** Es rango de visibilidad + estado de alerta enemiga. En la historia no existió tal recurso: hubo espías, curas, arrieros y centinelas **[A]** |

## 9. Campaña de objetivos y eventos forzados

### 9.1 Cadena de objetivos
Ocho objetivos en tres actos. Ver detalle y condiciones en `02_LDD_Diseno_de_Niveles.md` §3 y texto de briefings en `04_Guion_Narrativo.md`.

| Acto | Objetivos |
|---|---|
| I — Reunir | 1 Explora Tungasuca · 2 Asegura la comida · 3 Recluta una fuerza · 4 Visita Pomacanchi y Acomayo |
| II — Subir el valle | 5 Localiza las posiciones realistas · 6 Elige tu ruta · 7 Alcanza las alturas del Cusco |
| III — El cerco | 8 Resuelve el cerco (asalto / cerco de abasto / negociación) |

Reglas de UI: un objetivo activo y, como máximo, uno secundario visibles; los siguientes permanecen ocultos.

### 9.2 Eventos forzados
Estructura de un evento:

```text
Evento
├── condición de cancelación   (lo que el jugador puede hacer para evitarlo)
├── turno de vencimiento        (cuándo se fuerza)
├── aviso previo                (rumores 3–5 turnos antes)
├── efecto
└── ficha histórica
```

**Reglas de justicia:** (1) aviso previo; (2) siempre evitable; (3) consecuencia, no derrota inmediata; (4) se explica por qué ocurrió; (5) puede incluir una pista para recuperarse.

Eventos del MVP (parámetros en Balance §Eventos):

| Evento | Se evita si… | Si se fuerza |
|---|---|---|
| **Las cartas de Micaela** (turno 20) | Objetivo 5 cumplido | Llegan cartas: la gente regresa a sus pueblos → pérdida de comuneros y de cupo; se revela una posición realista |
| **Los soldados se van a sus pueblos** (por condición) | Comida ≥ 30 % y avance sostenido | Deserción |
| **Los refuerzos de Lima** (turno fijo o por detección) | No ser detectado / eliminar al vigía | Sube el nivel realista; contador visible |
| **La excomunión** (primer pueblo con iglesia) | — | Ficha educativa; puede afectar reclutamiento |

Anti-soft-lock: `12_Plan_de_Pruebas_y_QA.md` §Soft-lock y `11_Arquitectura_Tecnica_TDD.md` §Invariantes.

## 10. Victoria, derrota y cierre

**Victoria:** rendición o control del hexágono Cusco tras completar el objetivo 8, conservando el mínimo de unidades y sin hambruna activa. **Es contrafactual** y la pantalla de cierre lo dice: el resultado histórico fue la retirada.
**Derrota narrativa** (sin límite de turnos): ejército por debajo del umbral mínimo; pérdida de la base de Tinta; imposibilidad de completar el objetivo activo (detección de soft-lock).
**Regla dura [A→D]:** el hexágono del Cusco no puede destruirse ni arrasarse.

### Pantalla de cierre (2 columnas, sin puntaje, sin música épica)
- Izquierda — **Tu partida:** turno de llegada a las alturas, unidades, turnos sin comida, desertores, si fuiste detectado, resultado.
- Derecha — **Lo que ocurrió:** síntesis histórica sobria. Texto en `04_Guion_Narrativo.md` §Cierre.
- Cierre institucional: Tungasuca, Sangarará, Pomacanchi y Acomayo existen hoy y tienen población quechua.

## 11. Controles (PC) 🔶 a validar en pruebas

| Acción | Entrada |
|---|---|
| Seleccionar unidad / casilla | Clic izquierdo |
| Mover / ordenar acción | Clic derecho sobre destino (muestra ruta y costo antes de confirmar) |
| Abrir menú de casilla-edificio | Automático al terminar movimiento; o clic en la casilla con unidad presente |
| Terminar turno | Botón "Terminar turno" · `Espacio` |
| Siguiente unidad sin orden | `Tab` |
| Cámara | Arrastre con botón central / `WASD` · rueda para zoom · `Q`/`E` rotar 60° (P1) |
| Panel de objetivos | `O` |
| Correspondencia / diario | `C` |
| Pausa / menú | `Esc` |
| Saltar cinemática | `Esc` o clic |

## 12. Experiencia de usuario (UX)

### 12.1 Pantallas
`Menú principal → Nota de los autores → [Cinemática de prólogo, P1] → Briefing Acto I → Partida → (Ficha / Evento / Carta en modal) → [Cinemática de cierre, P2] → Cierre → Créditos`

### 12.2 HUD

```text
┌───────────────────────────────────────────────────────────┐
│ Comida ▮ Reclutas ▮ Suministros ▮        Turno N   [Menú]  │
├──────────────┬────────────────────────────┬────────────────┤
│ OBJETIVO     │                            │ Panel de       │
│ activo       │        MAPA HEX            │ selección      │
│ (contador)   │                            │ (unidad/casilla│
│              │                            │  + acciones)   │
├──────────────┴────────────────────────────┴────────────────┤
│ Mensajes / avisos / rumores        [Terminar turno]         │
└───────────────────────────────────────────────────────────┘
```

### 12.3 Principios de UX
- **Previsualizar antes de confirmar:** ruta, costo de movimiento, duración y costo de acciones, resultado esperado de un combate.
- **Explicar las consecuencias:** cada evento indica qué condición no se cumplió.
- **Sin sorpresas injustas:** los avisos previos aparecen en el panel de mensajes y en el diario.
- **Fichas históricas** en modal breve (< 80 palabras), cerrables, y archivadas en un "Diario" para releer.
- **Tutorial integrado** en el Acto I (objetivos 1–4 enseñan mover, cosechar, reclutar, visitar).
- **Accesibilidad mínima:** no depender solo del color (iconos + forma), tamaño de texto ajustable, contraste AA. Ver `07_Biblia_de_Arte.md`.

## 13. Alcance del MVP

**Entra:** 1 campaña / 1 mapa / 3 actos / 8 objetivos; ~36 hex; 3 unidades propias + 4 realistas **en 3D low-poly con animaciones básicas**; 4 recursos; 6 tipos de casilla-edificio; 4 eventos; 6 fichas históricas; IA simple; pantalla de cierre. **Si hay tiempo:** cinemática de prólogo (P1) y de cierre (P2) in-engine (`DA-20`).
**No entra:** ciudad modular de 7 casillas; múltiples campañas; árbol tecnológico; diplomacia; multijugador; generación procedural; doblaje.

## 14. Riesgos

| Riesgo | Mitigación |
|---|---|
| Soft-lock sin límite de turnos | Invariantes + simulaciones degeneradas (QA) |
| Mucho contenido de guion | Priorizar 8 objetivos y 4 eventos; reutilizar fichas del dossier |
| Balance de plazos | Parámetros en datos; pruebas de duración |
| Representación | Guía de vocabulario y revisión externa (`DA-14`) |
| Alcance vs. 8 semanas | Recorte previsto: 2 vías del cerco en vez de 3 (`DA-03`) |
| Arte 3D | Pista de arte con hitos propios, malla base compartida y placeholders (`10_Plan` §3b) |

## 15. Decisiones abiertas de este documento
`DA-01` calendario · `DA-03` vías del cerco · `DA-05` rol del jugador · `DA-15` guardado de partida · `DA-16` dificultades · `DA-20` cinemáticas. Ver `00_INDICE.md`.
