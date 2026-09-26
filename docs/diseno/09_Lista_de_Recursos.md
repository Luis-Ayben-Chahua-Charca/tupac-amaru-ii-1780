# 09 — Lista de Recursos (Asset List)
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.0 · **Estado:** 🟡 inventario 3D low-poly (25-09-2026), ningún recurso producido
**Depende de:** `07_Biblia_de_Arte`, `08_Identidad_Sonora`, `01_GDD`, `03_Balance`

> Este es un **inventario vivo**. Se diseñó para pasarse después a hoja de cálculo (columnas idénticas). Actualizar la columna *Estado* durante cada sprint.
> **Estados:** ⬜ Pendiente · 🟦 En curso · 🟨 En revisión · ✅ Listo · ⛔ Bloqueado
> **Prioridad:** **P0** imprescindible para el MVP · **P1** deseable · **P2** si sobra tiempo
> **Responsable:** por asignar (`DA-08`).
> **Horas est.:** estimación de producción (modelado + UV + rig/animación + integración en Unity) para planificar la **pista de arte** (`10_Plan_de_Produccion` §3b). Se compara contra las horas reales en cada review de sprint.
> **v2.0:** los sprites 2D se reemplazan por modelos 3D low-poly (`07_Biblia_de_Arte` v2.0). La UI sigue siendo 2D.

---

## 0. Arte 3D — Pipeline (Sprint 2: prueba vertical)

| ID | Recurso | Descripción | Prio | Horas est. | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---:|---|---|---|
| ART-P01 | Textura-paleta + material compartido | `tex_palette_256.png`, material URP, color de bando por MaterialPropertyBlock | P0 | 4 | ⬜ | — | Propio |
| ART-P02 | Iluminación y cámara de juego | Luz direccional, ambiente, sombras suaves; ángulo de cámara validado | P0 | 3 | ⬜ | — | Propio |

## 1. Arte 3D — Terrenos y mapa (kit de tiles hex)

| ID | Recurso | Descripción | Prio | Horas est. | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---:|---|---|---|
| ART-T01 | Tile valle | Prisma hex con relieve suave, 2 variantes | P0 | 1.5 | ⬜ | — | Propio |
| ART-T02 | Tile puna/altura | Más alto, textura verde puna | P0 | 1.5 | ⬜ | — | Propio |
| ART-T03 | Tile bosque | Tile + 2 modelos de árbol | P0 | 2.5 | ⬜ | — | Propio |
| ART-T04 | Tile montaña | Relieve alto, roca | P0 | 2 | ⬜ | — | Propio |
| ART-T05 | Tile río/laguna | Agua plana con borde (laguna intransitable) | P0 | 2 | ⬜ | — | Propio |
| ART-T06 | Kit de camino | Piezas superpuestas para 6 conexiones | P0 | 3 | ⬜ | — | Propio |
| ART-T07 | Tile ciudad (Cusco) | Casas + catedral simplificada; **no destructible** | P0 | 6 | ⬜ | — | Propio |
| ART-T08 | Marcadores de ruta/costo | Flechas/decals sobre el terreno | P0 | 1.5 | ⬜ | — | Propio |
| ART-T09 | Look de niebla de guerra | Material/efecto de nube baja por estado | P0 | 2 | ⬜ | — | Propio |
| ART-T10 | Props de ambientación | Rocas, cercas de piedra, pastos (5–8 piezas) | P1 | 3 | ⬜ | — | Propio |

## 2. Arte 3D — Casillas-edificio

| ID | Recurso | Descripción | Prio | Horas est. | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---:|---|---|---|
| ART-B01 | Base de mando (Tungasuca) | Modelo + icono flotante | P0 | 3 | ⬜ | — | Propio |
| ART-B02 | Chacra | Campo cultivado con surcos | P0 | 2 | ⬜ | — | Propio |
| ART-B03 | Taller / herrería | Con indicador de acción en curso | P0 | 3 | ⬜ | — | Propio |
| ART-B04 | Pueblo | Casas de adobe + plaza | P0 | 3 | ⬜ | — | Propio |
| ART-B05 | Curato / iglesia | Campanario (sin fuego jamás) | P0 | 3 | ⬜ | — | Propio |
| ART-B06 | Tambo / posta | Posta de camino | P1 | 2 | ⬜ | — | Propio |
| ART-B07 | Marcador de posición realista | Vigía/destacamento descubierto | P0 | 1 | ⬜ | — | Propio |
| ART-B08 | Indicador de acción en curso | Reloj/contador de turnos flotante | P0 | 1 | ⬜ | — | Propio |

## 3. Arte 3D — Unidades

| ID | Recurso | Descripción | Prio | Horas est. | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---:|---|---|---|
| ART-U00 | Malla base humana A/B + rig | Una malla, dos variantes de proporción; rig ≤ 20 huesos (o Mixamo) | P0 | 10 | ⬜ | — | Propio / Mixamo |
| ART-U01 | Comunero | Poncho, lanza/honda | P0 | 2 | ⬜ | — | Propio |
| ART-U02 | Jinete | Humano A montado | P0 | 2 | ⬜ | — | Propio |
| ART-U03 | Explorador | Capa y bastón | P0 | 2 | ⬜ | — | Propio |
| ART-U04 | Milicia realista | Humano B, mosquete | P0 | 2 | ⬜ | — | Propio |
| ART-U05 | Auxiliar indígena realista | Distintivo de curacazgo | P0 | 2.5 | ⬜ | — | Propio |
| ART-U06 | Caballería realista | Humano B montado | P0 | 2 | ⬜ | — | Propio |
| ART-U07 | Tropa regular (refuerzo) | Uniforme regular | P0 | 2 | ⬜ | — | Propio |
| ART-U08 | Vigía | Estático, catalejo/puesto | P0 | 2 | ⬜ | — | Propio |
| ART-U09 | Estandartes/forma de bando | Distinción no solo por color | P0 | 2 | ⬜ | — | Propio |
| ART-U10 | Anillos y marcadores de estado | Selección por bando, ocupado, hambre | P0 | 1.5 | ⬜ | — | Propio |
| ART-U11 | Props de armas | Lanza, honda, garrote, mosquete | P0 | 2 | ⬜ | — | Propio |
| ART-U12 | Caballo + rig | Malla y rig propios | P0 | 8 | ⬜ | — | Propio |

## 3b. Animaciones

| ID | Recurso | Descripción | Prio | Horas est. | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---:|---|---|---|
| ANI-H01 | Humano `idle` | Bucle | P0 | 1.5 | ⬜ | — | Propio / Mixamo |
| ANI-H02 | Humano `walk` | Bucle | P0 | 2 | ⬜ | — | Propio / Mixamo |
| ANI-H03 | Humano `work` | Cosechar/fabricar | P0 | 2 | ⬜ | — | Propio / Mixamo |
| ANI-H04 | Humano `attack_melee` | Lanza/garrote | P0 | 2 | ⬜ | — | Propio / Mixamo |
| ANI-H05 | Humano `retreat` | Unidad perdida: se retira (sin muerte) | P0 | 1.5 | ⬜ | — | Propio |
| ANI-H06 | Humano `attack_ranged` | Honda/mosquete | P1 | 2 | ⬜ | — | Propio / Mixamo |
| ANI-H07 | Humano `hit` | Recibir daño | P1 | 1 | ⬜ | — | Propio / Mixamo |
| ANI-H08 | Humano `lookout` | Vigía/explorador | P2 | 1 | ⬜ | — | Propio |
| ANI-C01 | Caballo `idle` | Bucle | P0 | 1.5 | ⬜ | — | Propio |
| ANI-C02 | Caballo `walk` | Bucle | P0 | 2.5 | ⬜ | — | Propio |
| ANI-C03 | Caballo `retreat` | Se retira | P0 | 1 | ⬜ | — | Propio |
| ANI-C04 | Caballo `hit` | Recibir daño | P1 | 1 | ⬜ | — | Propio |
| ANI-C05 | Caballo `gallop` | Bucle | P2 | 2 | ⬜ | — | Propio |

## 3c. Cinemáticas (Timeline + Cinemachine, in-engine) 🔶 DA-20

| ID | Recurso | Descripción | Prio | Horas est. | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---:|---|---|---|
| CIN-01 | Prólogo | 45–60 s; texto P-01 | P1 | 12 | ⬜ | — | Propio |
| CIN-02 | Llegada a las alturas | 20–30 s; al ocupar Picchu | P2 | 6 | ⬜ | — | Propio |
| CIN-03 | Cierre | 30–45 s; sobrio, sin violencia | P2 | 8 | ⬜ | — | Propio |

## 4. Arte 2D — UI (sin cambios: la interfaz sigue siendo 2D)

| ID | Recurso | Descripción | Prio | Estado | Resp. | Origen |
|---|---|---|---|---|---|---|
| ART-UI01 | Marco/panel base | Papel/pergamino estilizado | P0 | ⬜ | — | Propio |
| ART-UI02 | Iconos de recursos | Comida, reclutas, suministros | P0 | ⬜ | — | Propio |
| ART-UI03 | Panel de objetivo | Con contador | P0 | ⬜ | — | Propio |
| ART-UI04 | Panel de selección | Unidad/casilla + acciones | P0 | ⬜ | — | Propio |
| ART-UI05 | Menú de acciones de casilla | Con estado deshabilitado + razón | P0 | ⬜ | — | Propio |
| ART-UI06 | Modal de ficha histórica | Serif, cerrable | P0 | ⬜ | — | Propio |
| ART-UI07 | Modal de carta | Estilo documento | P0 | ⬜ | — | Propio |
| ART-UI08 | Botón "Terminar turno" | — | P0 | ⬜ | — | Propio |
| ART-UI09 | Menú principal / pausa / opciones | — | P0 | ⬜ | — | Propio |
| ART-UI10 | Pantalla de cierre (2 columnas) | — | P0 | ⬜ | — | Propio |
| ART-UI11 | Pantalla "Nota de los autores" | — | P0 | ⬜ | — | Propio |
| ART-UI12 | Contador de refuerzos | Visible tras el evento | P0 | ⬜ | — | Propio |
| ART-UI13 | Diario (fichas archivadas) | — | P1 | ⬜ | — | Propio |
| ART-UI14 | Retrato de Micaela Bastidas | Ilustración sobria | P0 | ⬜ | — | Propio |
| ART-UI15 | Retrato de Túpac Amaru II | Solo si `DA-05` | P2 | ⬜ | — | Propio |
| ART-UI16 | Logo / título del juego | — | P1 | ⬜ | — | Propio |

## 5. Audio — Música

| ID | Recurso | Prio | Estado | Origen/Licencia |
|---|---|---|---|---|
| AUD-M01 | Tema de menú | P1 | ⬜ | Por definir |
| AUD-M02 | Acto I | P0 | ⬜ | Por definir |
| AUD-M03 | Acto II | P0 | ⬜ | Por definir |
| AUD-M04 | Acto III | P0 | ⬜ | Por definir |
| AUD-M05 | Cartas | P2 | ⬜ | Por definir |
| AUD-M06 | Cierre | P1 | ⬜ | Por definir |

## 6. Audio — SFX y ambiente

| ID | Recurso | Prio | Estado |
|---|---|---|---|
| AUD-S01 | Clic / hover UI | P0 | ⬜ |
| AUD-S02 | Seleccionar unidad | P0 | ⬜ |
| AUD-S03 | Movimiento (pasos/caballo) | P0 | ⬜ |
| AUD-S04 | Cosechar | P0 | ⬜ |
| AUD-S05 | Fabricar (martilleo) | P0 | ⬜ |
| AUD-S06 | Reclutar | P1 | ⬜ |
| AUD-S07 | Acción completada | P0 | ⬜ |
| AUD-S08 | Golpe / honda | P0 | ⬜ |
| AUD-S09 | Disparo de mosquete | P1 | ⬜ |
| AUD-S10 | Unidad perdida | P0 | ⬜ |
| AUD-S11 | Objetivo completado | P0 | ⬜ |
| AUD-S12 | Aviso / rumor | P0 | ⬜ |
| AUD-S13 | Evento forzado (stinger) | P0 | ⬜ |
| AUD-S14 | Carta recibida | P1 | ⬜ |
| AUD-S15 | Posición descubierta | P1 | ⬜ |
| AUD-S16 | Alerta enemiga | P1 | ⬜ |
| AUD-S17 | Terminar turno | P0 | ⬜ |
| AUD-S18 | Campanas del Cusco | P2 | ⬜ |
| AUD-S19 | Viento / ambiente | P1 | ⬜ |

## 7. Datos (ScriptableObjects / JSON)

| ID | Recurso | Fuente de diseño | Prio | Estado |
|---|---|---|---|---|
| DAT-01 | `UnitDefinition` ×8 | `03_Balance` §3 | P0 | ⬜ |
| DAT-02 | `TerrainDefinition` ×7 | `01_GDD` §6.2 | P0 | ⬜ |
| DAT-03 | `InteractionDefinition` ×~10 | `03_Balance` §5.2 | P0 | ⬜ |
| DAT-04 | `ObjectiveDefinition` ×8 | `02_LDD` §3 | P0 | ⬜ |
| DAT-05 | `EventDefinition` ×4 | `03_Balance` §6 | P0 | ⬜ |
| DAT-06 | `MapDefinition` (36 hex) | `02_LDD` §2 | P0 | ⬜ |
| DAT-07 | Textos localizables (briefings, cartas) | `04_Guion` | P0 | ⬜ |
| DAT-08 | Fichas históricas ×6 | `04_Guion` §6 | P0 | ⬜ |
| DAT-09 | Config de balance global | `03_Balance` | P0 | ⬜ |

## 8. Tipografías y otros

| ID | Recurso | Prio | Estado | Licencia |
|---|---|---|---|---|
| FNT-01 | Sans UI | P0 | ⬜ | Verificar |
| FNT-02 | Serif fichas/cartas | P0 | ⬜ | Verificar |
| DOC-01 | Manual / tutorial (texto) | P1 | ⬜ | Propio |
| DOC-02 | Créditos | P0 | ⬜ | — |

## 9. Resumen

| Categoría | Total | P0 | P1 | P2 | Horas est. (P0 / todo) | ✅ listos |
|---|---:|---:|---:|---:|---:|---:|
| Arte 3D (pipeline, terreno, edificios, unidades, animaciones, cinemáticas) | 49 | 39 | 6 | 4 | **99 h / 137 h** | 0 |
| Arte 2D — UI | 16 | 13 | 2 | 1 | — | 0 |
| Música | 6 | 3 | 2 | 1 | — | 0 |
| SFX/Ambiente | 19 | 12 | 6 | 1 | — | 0 |
| Datos | 9 | 9 | 0 | 0 | — | 0 |
| Fuentes/otros | 4 | 3 | 1 | 0 | — | 0 |
| **Total** | **103** | **79** | **17** | **7** | | **0** |

**Lectura:** el arte 3D imprescindible (P0) son ~**100 horas**; con cinemáticas y extras, ~**140 horas**. Repartidas en los Sprints 2–4 (≈ 5 semanas) equivalen a **~20 h/semana de una persona** solo para P0. Por eso la pista de arte se planifica con fechas propias (`10_Plan` §3b) y las cinemáticas son P1/P2: lo primero que se recorta.

*(Actualizar al modificar la lista.)*

## 10. Notas
- Conversión a hoja de cálculo pendiente (mismas columnas). Alternativa: cada ID es un Issue con la etiqueta `track:arte` en GitHub Projects (campo *Horas est.*).
- Los `.blend` fuente van en `art-source/` (fuera de `Assets/`); en Unity solo entran los `.fbx`.
- Cada asset con licencia externa debe quedar registrado en *Origen/Licencia* y en los créditos.
