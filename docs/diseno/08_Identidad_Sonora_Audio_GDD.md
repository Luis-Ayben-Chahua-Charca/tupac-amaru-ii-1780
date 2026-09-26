# 08 — Identidad Sonora (Audio GDD)
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 1.0 (borrador) · **Estado:** 🟡 propuesta
**Depende de:** `01_GDD`, `04_Guion_Narrativo`, `07_Biblia_de_Arte`, `09_Lista_de_Recursos`

> Todo es propuesta **[D]**. Los instrumentos y estilos musicales deben **verificarse históricamente** (`DA-10`) antes de fijarlos; si hay duda, preferir sonido ambiente sobre música "andina genérica".

---

## 1. Principios
1. **Sobriedad:** sin música épica ni fanfarrias de victoria. El cierre es contrafactual.
2. **El sonido informa:** avisos, eventos y peligro se distinguen por audio, no solo por texto.
3. **Respeto:** evitar el cliché "flauta andina genérica" sin sustento.
4. **Ligero:** pocas pistas, bien elegidas; el equipo es pequeño.

## 2. Atmósfera por acto

| Momento | Sensación | Textura sonora |
|---|---|---|
| Menú / Nota de los autores | Serio, contemplativo | Viento de puna; un motivo simple |
| Acto I — Reunir | Trabajo, calma tensa | Ambiente rural, percusión suave, capas ligeras |
| Acto II — Subir el valle | Vigilancia, tensión creciente | Capas que se suman; ritmo lento; silencios |
| Acto III — El cerco | Pesado, decisivo | Grave, sostenido; campanas lejanas del Cusco |
| Eventos forzados | Advertencia | Stinger breve, seco |
| Cierre | Reflexión | Casi silencio; una capa muy suave |

## 3. Música

| ID | Pista | Uso | Loop | Duración aprox. |
|---|---|---|---|---:|
| M-01 | Tema de menú | Menú, Nota | Sí | 1:30 |
| M-02 | Acto I | Partida Acto I | Sí | 2:00 |
| M-03 | Acto II | Partida Acto II | Sí | 2:00 |
| M-04 | Acto III | Partida Acto III | Sí | 2:00 |
| M-05 | Cartas / correspondencia | Lectura de cartas | No | 0:30 |
| M-06 | Cierre | Pantalla final | No | 1:30 |

- **Adaptativa (opcional):** capas por intensidad (base + tensión + peligro). Si no hay tiempo, pistas planas.
- **Instrumentación a explorar 🔶:** percusión (bombo, tinya), vientos (quena, pinkillo, zampoña), cuerdas suaves, campanas de iglesia (contexto colonial). **Verificar** la adecuación de cada instrumento a la época y región; **el charango**, en particular, requiere confirmar su presencia y uso en 1780 antes de emplearlo.
- **Origen:** composición propia, colaboración externa o bibliotecas libres (CC0/CC-BY). Registrar licencia (`DA-06`, aplicable por analogía).

## 4. Efectos de sonido (SFX)

| ID | SFX | Disparo | Prioridad |
|---|---|---|---|
| S-01 | Clic UI / hover | Interfaz | P0 |
| S-02 | Seleccionar unidad | Selección | P0 |
| S-03 | Mover unidad (pasos/caballo) | Movimiento | P0 |
| S-04 | Cosechar | Acción en chacra | P0 |
| S-05 | Fabricar (martilleo) | Acción en taller | P0 |
| S-06 | Reclutar | Acción en pueblo | P1 |
| S-07 | Acción completada | Fin de acción | P0 |
| S-08 | Combate: golpe / honda | Combate | P0 |
| S-09 | Combate: disparo de mosquete | Combate | P1 |
| S-10 | Unidad perdida | Pérdida | P0 |
| S-11 | Objetivo completado | Objetivo | P0 |
| S-12 | Aviso / rumor | Aviso previo de evento | P0 |
| S-13 | Evento forzado (stinger) | Evento | P0 |
| S-14 | Carta recibida | Carta | P1 |
| S-15 | Posición realista descubierta | Descubrimiento | P1 |
| S-16 | Alerta enemiga | Detección | P1 |
| S-17 | Terminar turno | Botón | P0 |
| S-18 | Campanas del Cusco | Acto III | P2 |
| S-19 | Viento / ambiente | Fondo | P1 |

**Restricción:** ningún sonido de incendio de iglesia, gritos ni efectos gráficos de violencia extrema.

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
| Niveles (referencia) | Música ≈ −20 LUFS; SFX ≈ −14 LUFS; stingers de evento ligeramente por encima |
| Buses Unity | `Master` → `Music`, `SFX`, `Ambient`, `UI`, `Voice` |
| Opciones del jugador | Sliders de volumen por bus; mute |
| Peso | Música < 30 MB total |
| Nomenclatura | `mus_acto1_loop.ogg`, `sfx_cosechar_01.ogg`, `amb_viento_01.ogg` |

## 7. Regla de silencio
Tras un evento forzado grave o antes del cierre, **reducir música** para dar espacio a la lectura. El silencio es una herramienta narrativa.

## 8. Estado

| Bloque | Estado |
|---|---|
| Principios y atmósfera | ✅ borrador |
| Lista de música (6) | ⬜ pendiente |
| Lista de SFX (19) | ⬜ pendiente |
| Verificación histórica de instrumentos | ⬜ pendiente |
| Decisión sobre voces | ⬜ pendiente |

## 9. Decisiones abiertas
`DA-07` · `DA-10` (instrumentos y época) · fuente de la música (propia vs. libre).
