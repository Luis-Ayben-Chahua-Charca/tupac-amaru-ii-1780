# 00 — Índice y Registro de Decisiones
**Proyecto:** Tupac Amaru II 1780 — *El camino al Cusco*
**Equipo:** Amaru GameDevs (Calcina Flores, Chahua Charca) · UNSA
**Versión del conjunto:** 2.1 · **Fecha de elaboración:** 18 de setiembre de 2026 · **Última actualización:** 30 de setiembre de 2026 (diseño v2: P-01, P-02 y P-03 integradas; plazo 30 nov)

> **Cómo usar este conjunto:** cada documento es independiente pero remite a los demás. Las **decisiones abiertas** están marcadas `🔶 DA-xx` dentro de cada archivo y **consolidadas aquí** (§3). Revisen primero §3.
> **Marcas de certeza histórica:** **[A]** documentado · **[B]** discutido, verificar · **[C]** tradición/conjetura · **[D]** decisión de diseño.
> **Estados:** ✅ listo · 🟡 borrador en revisión · ⬜ pendiente.
> **Ubicación:** todos los documentos viven en `docs/diseno/` del repositorio. Los cambios se hacen por Pull Request con commits `docs(<área>): …` (ver `CONTRIBUTING.md`).

---

## 1. Documentos del conjunto

| # | Archivo | Contenido | Estado |
|---|---|---|---|
| 01 | `01_GDD_Diseno_de_Juego.md` | Reglas: partida de 60 turnos, turno en 5 pasos, casilla por capas, logística, unidades, líderes, combate, finales, UI | 🟡 v2.1 |
| 02 | `02_LDD_Diseno_de_Niveles.md` | Mapa del escenario (~450 casillas), asentamientos, pintado, posiciones, calendario, objetivos v2, IA | 🟡 v2.1 |
| 03 | `03_Balance_y_Economia.md` | **Todos los números** y dónde viven en los datos | 🟡 v2.1 (valores sin probar) |
| 04 | `04_Guion_Narrativo.md` | Calendario narrativo, cartas, eventos, tutoriales, finales | 🟡 v2.0 |
| 05 | `05_Biblia_de_Lore.md` | Trasfondo histórico verificado, facciones, geografía, glosario, fuentes | 🟡 v1.1 |
| 06 | `06_Fichas_de_Personajes.md` | Perfiles con hechos vs. lectura de diseño y rol en el juego | 🟡 v1.1 |
| 07 | `07_Biblia_de_Arte.md` | Estilo 3D low-poly, control territorial, props, animales, pipeline, representación | 🟡 v2.1 |
| 08 | `08_Identidad_Sonora_Audio_GDD.md` | Atmósfera, música por fase, SFX, mezcla | 🟡 v1.1 |
| 09 | `09_Lista_de_Recursos.md` | Inventario con horas y plan de arte por sprint | 🟡 v2.1 (0 % producido) |
| 10 | `10_Plan_de_Produccion.md` | Sprints, pista de arte, GitHub Projects, hitos, Gantt, riesgos, recortes | ✅ v2.1 (30-09, plazo 30 nov) |
| 11 | `11_Arquitectura_Tecnica_TDD.md` | Módulos, datos, sistemas, ocultación, panel de órdenes, invariantes I1–I22 | 🟡 v2.1 |
| 12 | `12_Plan_de_Pruebas_y_QA.md` | Casos por módulo y por sprint, simulaciones, playtests, checklist histórico | 🟡 v2.1 |
| 13 | `13_Wireframes_UI.md` | Wireframes en ASCII del HUD, panel de selección, panel de órdenes, paneles de Depósito y producción, menús y final (D-02, decisión 22-10) | 🟡 borrador v0.4 |
| 14 | `14_Diseno_de_IA.md` | Diseño de la IA realista: prioridades, mínimo del Cusco, alineación de pueblos, columnas a Tungasuca, habilidades de Pumacahua y Micaela, líder a 0 PV (D-05, #36) | 🟢 v1.0 |

**Propuestas (registro de decisiones, `docs/diseno/propuestas/`):** `P-01_Logistica_Profesiones_Equipamiento.md` (✅ cerrada, DA-21…37) · `P-02_Estructura_Partida_Turno_Economia.md` (✅ cerrada, DA-38…55) · `P-03_Ocultacion_Camara_Ordenes_Plazo.md` (✅ aceptada, DA-08 y DA-59…61). Su contenido ya está en 01–12; se conservan como historia de las decisiones. Una idea nueva de diseño se escribe primero como `P-0X` y, al cerrarse, pasa a los documentos.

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

## 3. Registro de decisiones

### 3.1 Abiertas

| ID | Decisión | Propuesta actual | Documentos | Prioridad |
|---|---|---|---|:-:|
| **DA-05** | Rol del jugador: ¿encarna a Túpac Amaru II o es "el mando" rebelde? | El jugador es el mando rebelde; Túpac Amaru II es su unidad líder y Micaela la voz de la retaguardia | 01, 04, 06 | Media |
| **DA-07** | Voces y quechua | Sin doblaje; quechua solo con hablante/DDC | 04, 05, 07, 08 | Baja |
| **DA-08** | Fecha de entrega y roles | **Límite fijado por el equipo: lun 30 nov** (el curso dura hasta diciembre). Sprints: S1 cerró el **1 oct**; S2 2–14 oct; S3 15–28 oct; S4 29 oct–11 nov; S5 12–30 nov. Pendiente: confirmar con el docente si hay entregas intermedias y asignar roles | 10 | Media |
| **DA-09** | ¿Sangarará como prólogo en texto? | Sí, solo texto | 04 | Baja |
| **DA-10** | **Verificar [B]** (lista ampliada en `05_Lore`: armas de Tinta, tambo de Quiquijana, obraje de Pomacanchi, intimación al cabildo, trincheras, Avilés, orden de las localidades…) | Verificar en Walker/O'Phelan/BDPI; si no, formulaciones sin nombre | 04, 05, 06, 07, 08 | **Alta** |
| **DA-13** | Evaluación educativa | Cuestionario pre/post de 5–8 ítems | 05, 10, 12 | Media |
| **DA-14** | Contacto institucional y revisión histórica externa | Correo antes de publicar | 01, 04, 12 | Media |
| **DA-15** | Guardado de partida | Fuera del MVP (🔵 Futuro) | 01, 10, 11 | Baja |
| **DA-16** | Niveles de dificultad | Uno solo en el MVP | 01, 03 | Baja |
| **DA-17** | Versión exacta de Unity y UI | Unity 6 LTS (versión = `ProjectVersion.txt`) + uGUI + TextMeshPro ✅ **cerrada (decisión 22-10)** | 11 | Media |
| **DA-18** | Cancelación de órdenes en curso | Sin reembolso (coherente con `ProductionOrder`) | 01, 11 | Baja |
| **DA-19** | ¿Un objetivo cumplido por adelantado cuenta? | Sí, se completa al activarse | 12 | Media |
| **DA-20** | Alcance de las cinemáticas | Todas P2; los finales salen con ilustración | 04, 07, 09, 10 | Media |
| **DA-56** | Objetivos v2 por fase (y condición de "tomar un pueblo", Tomasa desde T1) | Propuesta en `02_LDD` §7 | 01, 02, 04, 12 | **Alta** |
| **DA-57** | Qué pueblos eran realistas en 1780 y sus guarniciones **[B]** | Mapa con Cusco, Oropesa, Paruro y Chinchero como realistas hasta verificar | 02, 03, 05 | Alta |
| **DA-58** | Valores de combate v2 por equipamiento | Propuesta [D] en `03_Balance` §4 y §9, a validar en playtest | 03, 12 | Media |
| **DA-62** | Escalabilidad a escenarios y campaña (otros mapas, líneas contrafactuales) | **Diferida (post-curso)**: `ScenarioDefinition` y `CampaignDefinition` en `10` §11. Antes del 30 nov, solo lo que evita deuda (decisión 23-10): ningún id de contenido en el código, `isSupplyBase`, `SettlementCaptured` y un validador por datos | 10, 11, 05 | Diferida |
| **DA-63** | Balance de comida con el mapa final (9 chacras, Corral de Tinta, rebaños y 40 cultivos, #154) | Playtest: ¿la comida deja de presionar? Perillas en orden: `deployedConsumption`, `yield` de la chacra (8), reserva inicial (40); `03` §12 (decisión 26-11) | 02, 03, 12 | Media |

**Orden sugerido:** DA-56 → DA-10/DA-57 → DA-58 → resto.

### 3.2 Cerradas

| ID | Decisión | Dónde quedó |
|---|---|---|
| DA-01 | Calendario | 60 turnos en 3 fases; fecha solo por fase (`01` §5, `03` §3) |
| DA-02 | Tope de mosquetes | Lo limita la pólvora (`03` §7) |
| DA-03 | Vías del Acto III | Reemplazada por las 2 vías de tomar el Cusco (`01` §15) |
| DA-04 | Plazos de eventos | Hitos en fracciones de fase, configurables (`03` §3) |
| DA-06 | Estilo visual | 3D low-poly (25-09) |
| DA-11 | Pueblos y cupos | `02_LDD` §3 y `03` §8.1 |
| DA-12 | Finales | 3 finales + final anticipado (`01` §16) |
| DA-21 … DA-37 | Logística, recursos, profesiones, caballos, edificios, líderes, mapa, caminos, reclutamiento | `propuestas/P-01` §12 → 01, 02, 03, 11 |
| DA-38 … DA-55 | Tomar el Cusco, finales, turno, producción, economía, combate, trabajo en bucle, tala, casilla por capas, fortificaciones, Tomasa, fauna, animaciones, escala del mapa, colores de control, refuerzos realistas | `propuestas/P-02` §9 → 01, 02, 03, 07, 11, 12 |
| DA-59 | Explorador y ocultación (habilidad *Ocultarse*, bosque que oculta, IA con visibilidad propia) | `propuestas/P-03` §2 → 01 §7.5, 03 §6.4, 11 §5.8; detalles 🔶 en playtest (vigía a 2) |
| DA-60 | Cámara | Perspectiva fija ~55°, FOV 30–35°, rotación 60° (P-03 §3 → 01 §18.6) |
| DA-61 | Panel de órdenes y clic derecho contextual | **12 casillas fijas + 3 de líder**, atajos `1`–`9`, `0`, `-`, `=` y `F1`–`F3` leídos de `InputAction`s; reasignación al backlog post-curso (P-03 §4 → 01 §18.7, 11 §6.22; **decisión 22-10**) |

## 4. Documentos que faltan (pendientes de generar)

| Documento | Para qué sirve | Prioridad | Relación |
|---|---|---|---|
| **SRS — Especificación de Requisitos** (RF/RNF, trazabilidad) | Formaliza requisitos a partir del GDD; base para pruebas | Alta | 01, 12 |
| **Wireframes y flujos de UI/UX** (pantallas, prototipo) | Diseña HUD, modales y cierre antes de programar. **En curso:** borrador en `13_Wireframes_UI.md` (D-02, #16, decisión 22-10) | Alta | 01, 07 |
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

## 6. Resumen del diseño v2 (una página)

- **Qué es:** estrategia por turnos en **3D low-poly** sobre un mapa de **~450 casillas** del corredor Tinta–Cusco (a escala libre), con un **calendario de 60 turnos en 3 fases**. Partida de 40–60 min.
- **Qué la distingue:** la **logística y la información mandan** (exploradores que se ocultan, bosques, visión por relieve): raciones y abandono, trabajo en bucle, arrieros y encargos, caballos como recurso; unidades que son **comunero + equipamiento + profesión**; visión por relieve; líderes con auras; un calendario con presiones históricas (cartas de Micaela en T20, llegada de Avilés en T50).
- **Cómo termina:** tomar el Cusco por 2 vías lleva a **2 finales alternativos (contrafactuales)**; llegar a T60 o disolverse el ejército lleva al **final histórico**. Siempre sigue la pantalla "Lo que ocurrió".
- **Qué enseña:** que la logística, la información y el tiempo pesaron tanto como las armas; que la historia se discute.
- **Líneas rojas:** el Cusco no se arrasa; no se muestra la ejecución; no se quema una iglesia; nadie "muere" en pantalla (se retira); los indígenas realistas se muestran por su curacazgo, no como "traidores".

## 7. Historial del conjunto

| Versión | Fecha | Cambios |
|---|---|---|
| 1.0 | 18-09-2026 | Primera generación de los 12 documentos base |
| 1.1 | 25-09-2026 | Documentación migrada al repositorio (`docs/diseno/`); replanificación de sprints (10 v1.1); TDD v1.1 (ubicación del proyecto Unity, asmdef por capas, Conventional Commits); DA-08 y DA-17 actualizadas |
| 1.2 | 25-09-2026 | **Paso a 3D low-poly:** DA-06 cerrada; Biblia de Arte v2.0 y Lista de Recursos v2.0 (modelos, animaciones, cinemáticas, horas); Plan v1.2 (pista de arte A1–A3, GitHub Projects con milestone por sprint); TDD v1.2 (Universal 3D, cámara, selección, niebla y Animator); GDD y QA ajustados; nueva DA-20 |
| 2.0 | 30-09-2026 | **Diseño v2:** P-01 y P-02 integradas en 01–12 (mapa ~450 casillas, calendario de 60 turnos, casilla por capas, logística, economía, combate v2, líderes, finales, control territorial). DA-01/02/03/04/11/12 y DA-21…55 cerradas; nuevas DA-56/57/58. Sprint 1 cerró el 26-09; sprints 2–4 replanificados (`10_Plan` v2.0, `docs/sprints/sprint-02…04.md`) |
| 2.1 | 30-09-2026 | **P-03:** explorador y ocultación, cámara, panel de órdenes. **Plazo 30 nov**: Sprint 1 cierra el 30-09; 5 sprints (`10_Plan` v2.1, `docs/sprints/sprint-02…05.md`); arte P1 ⬇ vuelve a P0. DA-59/60/61 cerradas en lo general |
