# 08 — Identidad Sonora (Audio GDD)
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 1.1 (borrador) · **Estado:** 🟡 propuesta · actualizado el 30-09-2026
**Depende de:** `01_GDD`, `04_Guion_Narrativo`, `07_Biblia_de_Arte`, `09_Lista_de_Recursos`

> Todo es propuesta **[D]**. Los instrumentos y estilos musicales deben **verificarse históricamente** (`DA-10`) antes de fijarlos; si hay duda, preferir sonido ambiente sobre música "andina genérica".
> **v1.1: integra P-01 y P-02** (diseño v2.0): la música sigue las **3 fases del calendario** (60 turnos = 3 × 20) en lugar de los 3 actos; SFX para las acciones nuevas (equipar, forja, obraje, tala, caballos, mula, encargos del Tambo), stingers de los hitos T20/T40/T50 y de los 3 finales. Alcance deliberadamente pequeño: casi todo reutiliza un sonido base con variaciones.

---

## 1. Principios
1. **Sobriedad:** sin música épica ni fanfarrias de victoria. Los finales alternativos son contrafactuales; el final histórico no es "perder".
2. **El sonido informa:** avisos, hitos del calendario y peligro se distinguen por audio, no solo por texto.
3. **Respeto:** evitar el cliché "flauta andina genérica" sin sustento.
4. **Ligero:** pocas pistas, bien elegidas; el equipo es pequeño. **Un sonido nuevo solo si informa algo que otro no informa**; si no, se reutiliza con variación de tono.

## 2. Atmósfera por fase del calendario
La partida tiene **3 fases de 20 turnos** (`turnosPorFase` configurable; los hitos se mueven solos si L = 15). La música sube de intensidad por fase, no por objetivo.

| Momento | Turnos (L = 20) | Sensación | Textura sonora |
|---|---|---|---|
| Menú / Nota de los autores | — | Serio, contemplativo | Viento de puna; un motivo simple |
| **Fase 1 — Preparar** | T0–T20 | Trabajo, calma tensa | Ambiente rural, percusión suave, capas ligeras |
| **Fase 2 — Avanzar** | T21–T40 | Vigilancia, tensión creciente | Se suma una capa; ritmo lento; silencios |
| **Fase 3 — El cerco** | T41–T60 | Pesado, decisivo; los refuerzos llegan (T50) | Grave, sostenido; campanas lejanas del Cusco |
| Hitos del calendario (T20, T40, T50) | — | Advertencia | Stinger breve, seco, distinto por hito |
| Finales | — | Reflexión | Casi silencio; una capa muy suave; stinger del final |

- **Transición entre fases:** fundido cruzado de ~4 s al inicio del turno del hito, después del stinger.
- **Adaptativa (opcional):** si se hace, las 3 pistas de fase son **capas de la misma pieza** (base → + tensión → + peso) en vez de 3 piezas distintas: menos composición y transiciones más limpias.

## 3. Música

| ID | Pista | Uso | Loop | Duración aprox. |
|---|---|---|---|---:|
| M-01 | Tema de menú | Menú, Nota | Sí | 1:30 |
| M-02 | Fase 1 — Preparar | T0–T20 | Sí | 2:00 |
| M-03 | Fase 2 — Avanzar | T21–T40 | Sí | 2:00 |
| M-04 | Fase 3 — El cerco | T41–T60 | Sí | 2:00 |
| M-05 | Cartas / correspondencia | Lectura de cartas (T20 de Micaela y otras) | No | 0:30 |
| M-06 | Cierre | Pantalla de final (bajo la ilustración y la pantalla de 2 columnas) | No | 1:30 |

- **Instrumentación a explorar 🔶:** percusión (bombo, tinya), vientos (quena, pinkillo, zampoña), cuerdas suaves, campanas de iglesia (contexto colonial). **Verificar** la adecuación de cada instrumento a la época y región; **el charango**, en particular, requiere confirmar su presencia y uso en 1780 antes de emplearlo.
- **Origen:** composición propia, colaboración externa o bibliotecas libres (CC0/CC-BY). Registrar licencia.

## 4. Efectos de sonido (SFX)

| ID | SFX | Disparo | Prioridad |
|---|---|---|---|
| S-01 | Clic UI / hover | Interfaz | P0 |
| S-02 | Seleccionar unidad | Selección | P0 |
| S-03 | Mover unidad (pasos/cascos) | Movimiento | P0 |
| S-04 | Cosechar | Trabajo en chacra (TileWork) | P0 |
| S-05 | Forja / martilleo | Orden de producción en la Herrería (también la improvisada 🟡) | P0 |
| S-06 | Reclutar | Contacto con neutrales; "Convocar" de Tomasa; llega un comunero de un pueblo aliado | P1 |
| S-07 | Acción completada | Fin de ciclo de TileWork u orden de producción | P0 |
| S-08 | Combate: golpe / honda | Combate | P0 |
| S-09 | Combate: disparo de mosquete | Combate | P1 |
| S-10 | Unidad se retira | Una unidad vencida o por abandono **se retira** | P0 |
| S-11 | Objetivo completado | Objetivo | P0 |
| S-12 | Aviso / rumor | Avisos previos (T16/T18 antes de las cartas; rumores de refuerzos) | P0 |
| S-13 | Evento (stinger genérico) | Eventos sin stinger propio; **respaldo** de S-28…S-30 | P0 |
| S-14 | Carta recibida | Carta | P1 |
| S-15 | Posición realista descubierta | Descubrimiento | P1 |
| S-16 | Alerta enemiga | Detección | P1 |
| S-17 | Terminar turno | Botón | P0 |
| S-18 | Campanas del Cusco | Fase 3 / al acercarse al Cusco | P2 |
| S-19 | Viento / ambiente | Fondo | P1 |
| S-20 | Equipar / desequipar | Depósito (cambio de objeto) | P1 |
| S-21 | Telar / obraje | Ciclo del Obraje | P2 |
| S-22 | Hacha (tala) | Trabajo en bosque | P1 |
| S-23 | Montar / desmontar | Montar, desmontar, ensillar en el Establo | P1 |
| S-24 | Relincho | Caballo suelto seleccionado; cría en el Establo | P2 |
| S-25 | Burro/mula (cascos + cencerro) | Mover o seleccionar al arriero | P2 |
| S-26 | Encargo: salida | El arriero acepta el encargo en el Tambo y sale del mapa | P1 |
| S-27 | Encargo: llegada | El arriero vuelve con pólvora | P1 |
| S-28 | Hito T20 — Cartas de Micaela | Inicio del turno del hito | P0 |
| S-29 | Hito T40 — Más tropas se van | Inicio del turno del hito | P0 |
| S-30 | Hito T50 — Llega Avilés | Inicio del turno del hito (redoble lejano, sin fanfarria) | P0 |
| S-31 | Final 1 — "Final histórico" (y final anticipado) | Pantalla de final | P1 |
| S-32 | Final 2 — "Final alternativo (contrafactual)" | Pantalla de final | P1 |
| S-33 | Final 3 — "Final alternativo (contrafactual)" | Pantalla de final | P1 |
| S-34 | Ocultarse (explorador) | Al activar la ocultación (susurro de tela, muy bajo); **respaldo** S-01 | P1 |
| S-35 | Unidad revelada | Una unidad oculta propia o enemiga queda a la vista (golpe seco corto); **respaldo** S-15 | P1 |

- **Reutilización:** S-26/S-27 son la misma base con variación; S-28…S-30 comparten motivo con distinto peso; S-31…S-33 son variaciones de M-06. Si no hay tiempo: S-28…S-30 → S-13; S-31…S-33 → M-06; S-20/S-23/S-27 → S-07.
- **T60 (fin del calendario)** no tiene stinger propio: lleva al Final 1 (S-31).
- **Restricción:** ningún sonido de incendio de iglesia, gritos ni efectos gráficos de violencia extrema; la retirada (S-10) no es un sonido de muerte.

## 5. Voces y doblaje 🔶 DA-07
- **MVP:** sin doblaje; texto en pantalla. Menor riesgo y coste.
- **Opcional:** voz para Micaela en cartas (sonido de lectura o murmullo, sin texto completo).
- **Quechua:** solo con revisión de un hablante o de la DDC Cusco. **No usar quechua decorativo.**
- Si se dobla: voz sobria, sin dramatismo, dicción clara.

## 6. Mezcla y especificaciones técnicas

| Aspecto | Propuesta |
|---|---|
| Formato | OGG Vorbis (música/ambiente), WAV/OGG (SFX cortos) |
| Frecuencia / bits | 44,1 kHz; mono para SFX, estéreo para música |
| Niveles (referencia) | Música ≈ −20 LUFS; SFX ≈ −14 LUFS; stingers de hito ligeramente por encima |
| Buses Unity | `Master` → `Music`, `SFX`, `Ambient`, `UI`, `Voice` |
| Opciones del jugador | Sliders de volumen por bus; mute |
| Peso | Música < 30 MB total |
| Nomenclatura | `mus_fase1_loop.ogg`, `sfx_cosechar_01.ogg`, `sfx_hito_t20.ogg`, `sfx_final_01.ogg`, `amb_viento_01.ogg` |

## 7. Regla de silencio
Tras un hito grave (T20, T40, T50) o antes del final, **reducir música** para dar espacio a la lectura. El silencio es una herramienta narrativa.

## 8. Estado

| Bloque | Estado |
|---|---|
| Principios y atmósfera por fase | ✅ borrador |
| Lista de música (6) | ⬜ pendiente |
| Lista de SFX (33) | ⬜ pendiente |
| Verificación histórica de instrumentos | ⬜ pendiente |
| Decisión sobre voces | ⬜ pendiente |

## 9. Decisiones abiertas
`DA-07` · `DA-10` (instrumentos y época) · fuente de la música (propia vs. libre).
