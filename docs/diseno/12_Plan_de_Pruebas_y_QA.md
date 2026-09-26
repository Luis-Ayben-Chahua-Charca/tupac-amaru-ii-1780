# 12 — Plan de Pruebas y QA
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 1.1 (borrador; casos 3D) · **Estado:** 🟡 plan, aún sin ejecutar
**Depende de:** `01_GDD`, `03_Balance`, `11_Arquitectura_Tecnica_TDD`, `10_Plan_de_Produccion`

---

## 1. Objetivos
1. Garantizar que las reglas del GDD se implementan correctamente.
2. Evitar **soft-locks** y estados imposibles (riesgo principal del diseño sin límite de turnos).
3. Comprobar que el juego es **comprensible, justo y dura 30+ minutos**.
4. Verificar la **exactitud histórica y la representación**.
5. Evaluar de forma exploratoria el **componente educativo**.

## 2. Estrategia por niveles

| Nivel | Qué prueba | Herramienta | Cuándo |
|---|---|---|---|
| Unitarias (EditMode) | Reglas de dominio: costos, combate, objetivos, eventos, cola de acciones | Unity Test Framework / NUnit | Continuo |
| Integración (PlayMode) | Managers y flujo de turno con datos reales | Unity Test Framework | Cada sprint |
| Simulación | Estrategias degeneradas y de fuerza bruta (soft-lock, balance) | Scripts en Unity / modo depuración | Sprint 3–4 |
| Sistema / manuales | Partida completa, UX, flujos | Checklist manual | Sprint 3–4 |
| Playtests | Comprensión y dificultad con usuarios reales | Protocolo §9 | Sprint 4 |
| Revisión histórica | Precisión de textos y fichas | Checklist §10 | Sprint 4 |
| Evaluación educativa | Cambio en conocimientos | Cuestionario pre/post | Sprint 4 |

**Prioridad:** lo que rompe la partida > lo que rompe la comprensión > lo estético.

## 3. Criterios de aceptación por función (Definition of Done funcional)

| Función | Criterio de aceptación |
|---|---|
| Rejilla y costos | Los costos coinciden con el GDD §6.2; camino aplica el −50 % con mínimo 0,5 |
| Movimiento | El camino previsualizado coincide con el ejecutado; no se supera el presupuesto de movimiento |
| Niebla | Tres estados correctos; las posiciones ocultas solo se descubren al ser vistas |
| Casillas-edificio | El menú aparece al terminar movimiento; acciones no disponibles se muestran **con razón** |
| Acciones con duración | Una acción de N turnos entrega su resultado exactamente al turno N; la unidad queda ocupada |
| Recursos | Consumo 0,5/unidad/turno; comida 0 → 1 deserción por turno; nunca valores negativos |
| Objetivos | Se activan en orden; contadores monótonos; completar dos veces es imposible |
| Eventos forzados | Aviso en la ventana esperada; se dispara en el turno indicado; **no se dispara** si se cumplió la cancelación; se dispara una sola vez |
| Combate | Fórmula determinista; previsualización coincide con el resultado |
| IA | Respeta reglas de movimiento y niebla; el vigía activa alerta si sobrevive |
| Cierre | Muestra las dos columnas, datos de la partida y cierre institucional |
| Cusco | Ninguna acción destruye ni arrasa el hexágono ciudad |
| Presentación 3D | El hex seleccionado con el ratón es el correcto en todo el mapa; la animación refleja el estado de la unidad; 60 FPS estables |

## 4. Casos de prueba (muestra inicial)

Formato: **ID · Módulo · Precondición → Acción → Resultado esperado · Prioridad**

### 4.1 Movimiento y mapa
| ID | Caso | Esperado | Prio |
|---|---|---|---|
| TC-MOV-01 | Mover comunero (mov. 3) por valle (costo 1) 3 hex | Llega; consume 3 | P0 |
| TC-MOV-02 | Mover por valle con camino (0,5) | Consume 0,5 por hex | P0 |
| TC-MOV-03 | Intentar entrar a laguna | Rechazado con razón | P0 |
| TC-MOV-04 | Destino con costo > movimiento restante | Se detiene al límite o se rechaza (según GDD) | P0 |
| TC-MOV-05 | Montaña + camino | Costo 1,5 | P1 |

### 4.2 Niebla y exploración
| ID | Caso | Esperado | Prio |
|---|---|---|---|
| TC-FOG-01 | Explorador (vis. 5) revela hex | Pasan de No explorado a Visible | P0 |
| TC-FOG-02 | Se aleja | Los hex pasan a Explorado | P0 |
| TC-FOG-03 | Posición realista oculta a distancia > visión | No se descubre | P0 |
| TC-FOG-04 | Objetivo 1: 8 hex revelados | Se completa exactamente al 8.º | P0 |

### 4.3 Casillas-edificio y acciones
| ID | Caso | Esperado | Prio |
|---|---|---|---|
| TC-ACT-01 | Comunero cosecha en chacra | +8 comida al final del turno 1; chacra en cooldown 3 | P0 |
| TC-ACT-02 | Fabricar mosquete (3 turnos) | No hay mosquete en T+1 ni T+2; sí en T+3 | P0 |
| TC-ACT-03 | Fabricar sin suministros (6) | Acción deshabilitada con razón | P0 |
| TC-ACT-04 | Unidad ocupada recibe otra orden | Rechazada | P0 |
| TC-ACT-05 | Explorador intenta cosechar | No disponible | P0 |
| TC-ACT-06 | Reclutar con cupo del pueblo agotado | Deshabilitado con razón | P0 |
| TC-ACT-07 | Perder un comunero de Pomacanchi | Cupo de Pomacanchi −1, permanente | P0 |

### 4.4 Recursos y hambre
| ID | Caso | Esperado | Prio |
|---|---|---|---|
| TC-RES-01 | 10 unidades, 1 turno | Comida −5 | P0 |
| TC-RES-02 | Comida < 30 % | Aviso; −1 movimiento a comuneros | P0 |
| TC-RES-03 | Comida = 0 | 1 deserción por turno | P0 |
| TC-RES-04 | Recurso tras gasto | Nunca < 0 | P0 |

### 4.5 Objetivos
| ID | Caso | Esperado | Prio |
|---|---|---|---|
| TC-OBJ-01 | Cumplir objetivo 2 antes del 1 | No cuenta hasta que el 1 esté completo, o cuenta según diseño (definir) | P0 |
| TC-OBJ-02 | Completar objetivo | Se revela el siguiente + briefing | P0 |
| TC-OBJ-03 | Contador 5 (posiciones) | 0/3 → 3/3; no baja si la posición sale de la vista | P0 |
| TC-OBJ-04 | Repetir la acción que completa un objetivo | No se completa dos veces | P0 |

### 4.6 Eventos forzados
| ID | Caso | Esperado | Prio |
|---|---|---|---|
| TC-EVT-01 | Objetivo 5 sin cumplir en T20 | Se dispara E-01: −3 comuneros, −1 cupo ×2, 1 posición revelada | P0 |
| TC-EVT-02 | Objetivo 5 cumplido en T18 | E-01 **no** se dispara | P0 |
| TC-EVT-03 | Avisos previos | Aparecen en T16 y T18 | P0 |
| TC-EVT-04 | Evento ya disparado | No se repite | P0 |
| TC-EVT-05 | Comida < 30 % | Dispara "Los soldados se van" | P0 |
| TC-EVT-06 | Vigía sobrevive con vista a la vanguardia | El contador de refuerzos avanza | P0 |
| TC-EVT-07 | T32 sin detección | Refuerzos aparecen | P0 |
| TC-EVT-08 | El evento explica su causa | Texto de causa presente | P1 |

### 4.7 Combate
| ID | Caso | Esperado | Prio |
|---|---|---|---|
| TC-COM-01 | Comunero+lanza vs. tropa regular en ciudad | Daño 2; contraataque 5 (ver Balance §4) | P0 |
| TC-COM-02 | Daño mínimo | Siempre ≥ 1 | P0 |
| TC-COM-03 | Previsualización | Igual al resultado | P0 |
| TC-COM-04 | Explorador atacado | No ataca; puede huir | P1 |

### 4.7b Presentación 3D y arte
| ID | Caso | Esperado | Prio |
|---|---|---|---|
| TC-3D-01 | Clic en el borde entre dos hex (varias posiciones y zoom) | Se selecciona el hex bajo el cursor (redondeo cúbico correcto) | P0 |
| TC-3D-02 | Unidad `Busy` en una casilla-edificio | Reproduce `work`; vuelve a `idle` al terminar la acción | P0 |
| TC-3D-03 | Unidad perdida | Reproduce `retreat` y desaparece; **nunca** animación de muerte | P0 |
| TC-3D-04 | Enemigo en hex no visible | No se renderiza | P0 |
| TC-3D-05 | Mapa completo, 30 unidades, zoom mínimo | ≥ 60 FPS en el PC de referencia; ≤ 150 k triángulos | P1 |
| TC-3D-06 | Captura en escala de grises y simulación de daltonismo | Se distinguen terrenos, bandos y tipos de unidad | P0 |
| TC-3D-07 | Cinemática | Se puede saltar con `Esc`; no muestra violencia explícita ni fuego en iglesias | P1 |

### 4.8 Reglas duras
| ID | Caso | Esperado | Prio |
|---|---|---|---|
| TC-INV-01 | Cualquier acción sobre el hex Cusco | No lo destruye ni arrasa | P0 |
| TC-INV-02 | Pérdida de Tinta | Derrota narrativa | P0 |
| TC-INV-03 | < 4 unidades | Derrota "ejército disuelto" | P0 |

## 5. Pruebas de soft-lock (simulaciones degeneradas)

Cada simulación debe **terminar** (evento, avance o derrota) y **nunca colgarse**.

| ID | Estrategia degenerada | Resultado aceptable |
|---|---|---|
| SIM-01 | No mover ni actuar; terminar turnos indefinidamente | Hambre → deserción → derrota narrativa |
| SIM-02 | Solo cosechar, nunca explorar | Evento T20 → presión → derrota o avance |
| SIM-03 | Gastar todos los suministros en armas simples | Estado recuperable o derrota clara |
| SIM-04 | Perder todos los exploradores antes del objetivo 5 | Evento T20 revela pista; objetivo aún cumplible |
| SIM-05 | Perder Tinta | Derrota narrativa |
| SIM-06 | Reclutar hasta el tope y no avanzar | Hambre y eventos empujan al jugador |
| SIM-07 | Ir solo por la puna | Llega tarde; refuerzos por turno fijo |
| SIM-08 | Asalto inmediato al T1 | Posible pero costoso |

**Automatizar:** un script de estrategia (bot) que ejecute cada una durante N turnos y verifique el estado final.

## 6. Pruebas de balance
Ver Balance §9. Registrar en `03_Balance` §10 todo ajuste. Métricas por partida: turnos totales, tiempo real, comida mínima, desertores, unidades finales, vía elegida.

## 7. Pruebas de UX y comprensión

| ID | Pregunta | Método |
|---|---|---|
| UX-01 | ¿El jugador sabe qué debe hacer ahora? | Observación + pregunta |
| UX-02 | ¿Entiende por qué ocurrió un evento? | Pregunta tras evento |
| UX-03 | ¿Entiende el costo y la duración de las acciones antes de confirmar? | Observación |
| UX-04 | ¿Los avisos previos son suficientes? | Registro de reacciones |
| UX-05 | ¿Puede distinguir bandos sin depender del color? | Simulación de daltonismo |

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
Evidencia (captura/log/semilla + acciones):
Estado: Nuevo | En análisis | En curso | En revisión | Cerrado | No reproducible
Asignado a:
Fecha:
```

> En el repositorio esta plantilla está disponible como *issue template* de GitHub (`.github/ISSUE_TEMPLATE/bug.md`).

### 8.2 Severidades

| Severidad | Definición | Ejemplo |
|---|---|---|
| **Crítica** | Bloquea la partida, corrompe el estado o viola una invariante | Soft-lock; destruir el Cusco |
| **Alta** | Función principal incorrecta | Evento no se dispara |
| **Media** | Función secundaria incorrecta | Tooltip erróneo |
| **Baja** | Cosmético | Texto desalineado |

### 8.3 Tabla de seguimiento

| ID | Título | Sev. | Estado | Asignado | Fecha |
|---|---|---|---|---|---|
| — | (se llena durante las pruebas) | — | — | — | — |

## 9. Playtests

**Protocolo:**
1. Jugadores objetivo: 5–8 personas de secundaria/edad similar; además 2–3 del equipo docente.
2. Sin explicaciones previas (excepto la Nota de los autores).
3. Observador anota dudas y bloqueos; el jugador "piensa en voz alta".
4. Cuestionario breve al terminar: claridad de objetivos, dificultad, duración, comprensión de eventos.
5. Registrar: tiempo real, turnos, vía elegida, resultado.

**Metas de aceptación (a validar):**
- ≥ 80 % entiende cuál es su objetivo activo.
- ≥ 70 % entiende por qué ocurrió el evento forzado.
- Duración media entre 30 y 45 minutos.
- Ninguna partida termina en estado colgado.

## 10. Revisión histórica y de representación (checklist)

- [ ] Cada dato mostrado tiene marca [A] o está declarado [D] en la Nota de los autores.
- [ ] Ningún dato [B] aparece sin verificar (Lore §11).
- [ ] Cartas etiquetadas *"Texto adaptado por los autores"*.
- [ ] Ninguna cita textual sin fuente.
- [ ] Sin fecha exacta de nacimiento de Túpac Amaru II.
- [ ] Mando en Sangarará: no atribuido solo a Cabrera (si se menciona).
- [ ] Vocabulario prohibido ausente (Lore §9).
- [ ] Sin representación de la ejecución ni de fuego en iglesias.
- [ ] Indígenas realistas mostrados por curacazgo.
- [ ] Cierre institucional presente.
- [ ] Topónimos correctos y con glosa; sin quechua decorativo.
- [ ] Mapa marcado como "esquema, no mapa histórico".
- [ ] Modelos y cinemáticas revisados según `07_Biblia_de_Arte` §8 (sin muertes, sin fuego en iglesias, auxiliares por curacazgo).

## 11. Evaluación educativa exploratoria 🔶 DA-13
Cuestionario breve **antes y después** de jugar (5–8 ítems) sobre: causas del alzamiento, papel de la logística, quién era Micaela Bastidas, presencia indígena en el bando realista, por qué se discute la derrota. Comparar puntajes. **Es exploratoria, no concluyente** (muestra pequeña, sin grupo control). Declararlo así al reportarla.

## 12. Criterios de entrada y salida

| Fase | Entrada | Salida |
|---|---|---|
| Pruebas del Sprint | Funcionalidad implementada + pruebas escritas | Todas las P0 pasan; sin bugs Críticos abiertos |
| Candidata a entrega | M4 completo | Sin Críticos/Altos abiertos; simulaciones SIM-01…08 OK; playtests hechos; checklist histórico completo |

## 13. Regresión
Toda corrección de un bug Crítico/Alto agrega un caso de prueba automático. Las pruebas EditMode se ejecutan antes de cada merge a `develop`.

## 14. Métricas de calidad
Cobertura de reglas de dominio (objetivo ≥ 80 %); bugs abiertos por severidad; pruebas P0 aprobadas (%); tasa de partidas completadas en playtest; duración media.

## 15. Decisiones abiertas
`DA-04` (calibración) · `DA-13` (evaluación educativa) · `DA-14` (revisión externa) · política de objetivos fuera de orden (TC-OBJ-01).
