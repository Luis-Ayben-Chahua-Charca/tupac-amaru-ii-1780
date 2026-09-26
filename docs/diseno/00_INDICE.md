# 00 — Índice y Registro de Decisiones
**Proyecto:** Tupac Amaru II 1780 — *El camino al Cusco*
**Equipo:** Amaru GameDevs (Calcina Flores, Chahua Charca) · UNSA
**Versión del conjunto:** 1.2 · **Fecha de elaboración:** 18 de setiembre de 2026 · **Última actualización:** 25 de setiembre de 2026

> **Cómo usar este conjunto:** cada documento es independiente pero remite a los demás. Las **decisiones abiertas** están marcadas `🔶 DA-xx` dentro de cada archivo y **consolidadas aquí** (§3). Revisen primero §3.
> **Marcas de certeza histórica:** **[A]** documentado · **[B]** discutido, verificar · **[C]** tradición/conjetura · **[D]** decisión de diseño.
> **Estados:** ✅ listo · 🟡 borrador en revisión · ⬜ pendiente.
> **Ubicación:** todos los documentos viven en `docs/diseno/` del repositorio. Los cambios se hacen por Pull Request con commits `docs(<área>): …` (ver `CONTRIBUTING.md`).

---

## 1. Documentos del conjunto

| # | Archivo | Contenido | Estado |
|---|---|---|---|
| 01 | `01_GDD_Diseno_de_Juego.md` | Mecánicas, reglas, bucle, controles, UX | 🟡 |
| 02 | `02_LDD_Diseno_de_Niveles.md` | Mapa, objetivos por acto, enemigos, ritmo | 🟡 |
| 03 | `03_Balance_y_Economia.md` | Estadísticas, fórmulas, recursos, parámetros de eventos | 🟡 (valores sin probar) |
| 04 | `04_Guion_Narrativo.md` | Briefings, cartas, eventos, fichas, cierre | 🟡 |
| 05 | `05_Biblia_de_Lore.md` | Trasfondo histórico verificado, facciones, geografía, glosario, fuentes | 🟡 |
| 06 | `06_Fichas_de_Personajes.md` | Perfiles con hechos vs. lectura de diseño | 🟡 |
| 07 | `07_Biblia_de_Arte.md` | Estilo 3D low-poly, pipeline Blender→Unity, presupuestos, animaciones, cinemáticas, representación | 🟡 v2.0 |
| 08 | `08_Identidad_Sonora_Audio_GDD.md` | Atmósfera, música, SFX, voces, mezcla | 🟡 |
| 09 | `09_Lista_de_Recursos.md` | Inventario de modelos, animaciones, audio, datos, con horas estimadas | 🟡 v2.0 (0 % producido) |
| 10 | `10_Plan_de_Produccion.md` | Sprints, pista de arte, GitHub Projects, hitos, Gantt, riesgos, recortes | ✅ v1.2 (25-09) |
| 11 | `11_Arquitectura_Tecnica_TDD.md` | Arquitectura Unity 3D, datos, sistemas, invariantes | 🟡 v1.2 |
| 12 | `12_Plan_de_Pruebas_y_QA.md` | Casos de prueba, soft-lock, bugs, playtests, checklist histórico | 🟡 |

**Documentos de proceso (fuera de `docs/diseno/`):** `README.md` · `CONTRIBUTING.md` · `CHANGELOG.md` · `docs/sprints/` (backlog y cierre de cada sprint) · `docs/guias/` (instalación y configuración).

## 2. Mapa de dependencias

```text
                 05 Lore ──► 06 Personajes ──► 04 Guion
                    │                            │
                    ▼                            ▼
   01 GDD ◄──► 02 LDD ◄──► 03 Balance ─────► 09 Recursos ◄── 07 Arte / 08 Audio
     │            │            │
     └────────────┴────────────┴──► 11 TDD ──► 12 QA
                                       ▲          │
                                 10 Producción ◄──┘
```

**Fuente única de verdad:** números → `03`; hechos históricos → `05`; mapa y objetivos → `02`; reglas → `01`.

## 3. Registro de decisiones abiertas

| ID | Decisión | Propuesta actual | Documentos | Prioridad |
|---|---|---|---|:-:|
| **DA-01** | Escala de tiempo del turno y calendario mostrado. Con el evento en T20 el calendario del dossier (turnos de 2 días) ya no calza | No mostrar fechas turno a turno; solo fecha aproximada por acto | 01 | Alta |
| **DA-02** | Cantidad máxima de mosquetes | Tope de 3 (o costo creciente sin tope) | 03 | Media |
| **DA-03** | Número de vías del Acto III | Implementar 2 (asalto + cerco de abasto); negociación como texto | 01, 02, 10 | Alta |
| **DA-04** | Calibración de plazos (T20 cartas, T32 refuerzos, avisos) | Valores de partida; ajustar con pruebas de duración | 02, 03, 11, 12 | Alta |
| **DA-05** | Rol del jugador: ¿encarna a Túpac Amaru II o es "el mando" abstracto? | Encarna a Túpac Amaru II con Micaela como voz de la retaguardia | 01, 04, 06 | Media |
| ~~DA-06~~ | Estilo visual final | ✅ **Cerrada 25-09:** 3D low-poly, nivel de detalle tipo *StarCraft* / *AoE II* | 07, 09, 10, 11 | — |
| **DA-07** | Voces y quechua | Sin doblaje; quechua solo con hablante/DDC | 04, 05, 07, 08 | Baja |
| **DA-08** | Fecha real de entrega y roles | **Fechas de sprint fijadas el 25-09** (S1 cerró 25 set; S2 26 set–8 oct; S3 9–20 oct; S4 21 oct–1 nov). Pendiente: confirmar la entrega del 1 nov con el docente y asignar roles | 10 | **Alta** |
| **DA-09** | ¿Sangarará como prólogo en texto? | Sí, solo texto, sin jugar la batalla | 04 | Baja |
| **DA-10** | **Verificar [B]:** Guaca/Torre (Pomacanchi/Acomayo), cura de Urcos, Avilés 1 ene, Saylla 2 ene, texto original de la carta de Micaela, ficha BDPI, altitud de Sangarará, instrumentos musicales de la época | Verificar en Walker/Loayza/BDPI; si no, usar formulaciones sin nombre | 04, 05, 06, 07, 08 | **Alta** |
| **DA-11** | Lista definitiva de pueblos y cupos de reclutamiento | Tungasuca 2, Tinta 4, Pomacanchi 3, Acomayo 3 | 03, 06 | Media |
| **DA-12** | En el Acto III, ¿"rendición" y "control del Cusco" son finales distintos? | Un solo final de victoria | 02 | Media |
| **DA-13** | Diseño de la evaluación educativa (ítems, muestra) y respaldo del "Aprendizaje Basado en Problemas" | Cuestionario pre/post de 5–8 ítems; citar o quitar ABP | 05, 10, 12 | Media |
| **DA-14** | Contacto institucional (municipalidad distrital de Sangarará, DDC Cusco) y revisión histórica externa | Correo antes de publicar | 01, 04, 12 | Media |
| **DA-15** | Guardado de partida | Fuera del MVP (o solo por acto) | 01, 10, 11 | Baja |
| **DA-16** | Niveles de dificultad | Uno solo en el MVP | 01, 03 | Baja |
| **DA-17** | Versión exacta de Unity y sistema de UI | Unity 6 LTS, plantilla **Universal 3D** (versión exacta = `ProjectVersion.txt` del repo) + uGUI | 11 | Media |
| **DA-18** | Política de cancelación de acciones en curso (¿reembolso?) | Sin reembolso, para mantener la decisión con peso | 11 | Baja |
| **DA-19** | Orden de objetivos: ¿un objetivo cumplido "por adelantado" cuenta? (TC-OBJ-01) | Sí, se completa al activarse | 12 | Media |
| **DA-20** | Alcance de las cinemáticas (in-engine con Timeline + Cinemachine) | CIN-01 prólogo (P1); CIN-02 llegada al Picchu y CIN-03 cierre (P2), solo si el arte A3 se cierra el 29 oct | 04, 07, 09, 10 | Media |

**Orden sugerido de revisión:** DA-08 → DA-10 → DA-01 → DA-04 → DA-03 → DA-20 → resto.

## 4. Documentos que faltan (pendientes de generar)

| Documento | Para qué sirve | Prioridad | Relación |
|---|---|---|---|
| **SRS — Especificación de Requisitos** (RF/RNF, trazabilidad) | Formaliza requisitos a partir del GDD; base para pruebas | Alta | 01, 12 |
| **Wireframes y flujos de UI/UX** (pantallas, prototipo) | Diseña HUD, modales y cierre antes de programar | Alta | 01, 07 |
| **Diseño de la IA realista** (árbol de decisiones, parámetros) | Detalla patrullas, detección y refuerzos | Alta | 02, 03, 11 |
| **Registro de verificación histórica** (fuentes por dato [B]) | Cierra las verificaciones de `DA-10` | Alta | 05 |
| **Plan de evaluación educativa** (cuestionario y protocolo) | Da forma a `DA-13` | Media | 12 |
| **Guía de representación y vocabulario** (una página operativa) | Resumen para arte, guion y QA | Media | 05, 07 |
| **Registro de riesgos independiente** | Seguimiento por sprint | Media | 10 |
| **Manual del jugador / tutorial** | Texto del tutorial integrado | Media | 01, 04 |
| ~~Plan de gestión de configuración~~ (ramas, versiones, builds) | ✅ Cubierto por `CONTRIBUTING.md` (25-09) | — | 11 |
| **Licencias y créditos de assets** | Registro legal | Media | 07, 08, 09 |
| **Plan de comunicación institucional** (municipalidad, DDC, docentes) | Cubre `DA-14` | Baja | 05 |
| ~~Notas de versión / changelog~~ | ✅ Iniciado en `CHANGELOG.md` (25-09) | — | 10 |
| **Kit de presentación final** (PPT actualizada, demo, póster) | Entrega y defensa | Media | todos |
| **Localización / glosario de topónimos** | Para textos y posible quechua | Baja | 05, 08 |

## 5. Relación con los documentos anteriores del proyecto

| Documento previo | Qué pasa con él |
|---|---|
| `Proyecto_Estrategia_Historica_Sangarara.md` (v1) | **Reemplazado.** Superado por GDD + LDD + Balance (turno límite, ciudad modular y "infantería" quedan obsoletos) |
| `Proyecto_Tupac_Amaru_II_1780_v2.md` | **Reemplazado.** Su contenido se distribuyó en 01, 02, 03 y 11. Se puede guardar en `docs/archivo/` |
| `dossier-tupac-amaru-escenario.md` | **Absorbido** en 05 (hechos, fuentes, debates), 04 (fichas y cierre) y 06 (actores). Se sugiere conservarlo en `docs/archivo/` como respaldo |
| PPT de 21 diapositivas | **No se toca.** Puede requerir actualización para reflejar la v2 (kit de presentación final) |

## 6. Resumen de la v2 del diseño (una página)

- **Qué es:** campaña corta de estrategia por turnos en **3D low-poly**, 1 mapa hex, 3 actos, 8 objetivos, 30+ min.
- **Qué la distingue:** casillas-edificio con acciones de duración (ej. mosquete = 3 turnos) · cadena de objetivos estilo Warcraft · **sin límite de turnos**, con eventos forzados estilo Frostpunk (ej. T20: si no descubriste las posiciones realistas, llegan las cartas de Micaela y la gente vuelve a sus pueblos).
- **Qué enseña:** que la logística, la información y el tiempo pesaron tanto como las armas; que la historia se discute.
- **Líneas rojas:** el Cusco no se arrasa; no se muestra la ejecución; no se quema una iglesia; los comuneros no son carne de cañón; los indígenas realistas no son "traidores genéricos".

## 7. Historial del conjunto

| Versión | Fecha | Cambios |
|---|---|---|
| 1.0 | 18-09-2026 | Primera generación de los 12 documentos base |
| 1.1 | 25-09-2026 | Documentación migrada al repositorio (`docs/diseno/`); replanificación de sprints (10 v1.1); TDD v1.1 (ubicación del proyecto Unity, asmdef por capas, Conventional Commits); DA-08 y DA-17 actualizadas |
| 1.2 | 25-09-2026 | **Paso a 3D low-poly:** DA-06 cerrada; Biblia de Arte v2.0 y Lista de Recursos v2.0 (modelos, animaciones, cinemáticas, horas); Plan v1.2 (pista de arte A1–A3, GitHub Projects con milestone por sprint); TDD v1.2 (Universal 3D, cámara, selección, niebla y Animator); GDD y QA ajustados; nueva DA-20 |
