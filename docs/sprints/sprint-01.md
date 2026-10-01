# Sprint 1 — Fundamentos y diseño

| | |
|---|---|
| **Fechas** | lun 7 set – **jue 1 oct 2026** (25 días; extendido desde el 20 set) |
| **Objetivo** | Documentación de diseño completa (v1 y diseño v2), repositorio y proyecto Unity listos para implementar por sprints |
| **Hito** | M0 — Documentación · `v0.0.1` |
| **Estado** | ✅ Cerrado el **01-10-2026**, con la planificación prácticamente completa (diseño v2 + P-03) |

## Resultado (review)

| Entregable | Estado | Evidencia |
|---|---|---|
| 13 documentos de diseño (00–12) | ✅ | `docs/diseno/` |
| Propuesta en PPT (21 diapositivas) | ✅ | Presentada en clase |
| Repositorio Git con README, CONTRIBUTING, .gitignore, .gitattributes | ✅ | Raíz del repo |
| Plantillas de Issues y PR | ✅ | `.github/` |
| Proyecto Unity 6 LTS (Universal 3D) con asmdef por capas | ✅ | `TupacAmaru1780/` |
| Decisión de estilo: 3D low-poly (`DA-06` cerrada) | ✅ | `07_Biblia_de_Arte` v2.0 |
| `HexCoord` + 13 pruebas EditMode en verde | ✅ | `Scripts/Domain/Grid/`, `Tests/EditMode/` |
| Rejilla hex navegable (mapa de prueba + costos) | ➡️ **Pasa al Sprint 2** | Issue US-01 de `sprint-02.md` |
| **Diseño v2**: propuestas P-01, P-02 y P-03 integradas en 00–12 (DA-21 a DA-61) | ✅ | `docs/diseno/`, `docs/diseno/propuestas/` · Issue D-03 |
| Replanificación a 5 sprints con entrega el 30 nov | ✅ | `10_Plan` v2.1 · `actualizar_sprint.sh` |

## Replanificación decidida en la review
- 26 set: el Sprint 1 debía cerrar, pero se extendió para cerrar el diseño completo (P-01, P-02).
- 30 set: diseño v2 y P-03 integrados. **1 oct: el Sprint 1 cierra** (la actualización de GitHub se completó ese día). El equipo fija el **límite del proyecto el lun 30 nov** (el curso dura hasta diciembre).
- Plan v2.1: **S2 2–14 oct · S3 15–28 oct · S4 29 oct–11 nov · S5 12–30 nov** (`10_Plan_de_Produccion` §3–§4).
- La rejilla hex se trata como *carry-over* prioritario (P0) del Sprint 2.

## Retrospectiva
> Completar entre ambos (20 min). Máximo 3 acciones concretas.

| ¿Qué funcionó? | ¿Qué no funcionó? | Acción para el Sprint 2 (dueño) |
|---|---|---|
| Documentar antes de programar dio un diseño coherente y trazable | La documentación consumió más tiempo del previsto y no quedó tiempo para el prototipo | Timebox: ningún documento nuevo en el Sprint 2 salvo wireframe del HUD (—) |
| | | Daily asíncrono cada día antes de las 10:00 (—) |
| | | |

## Decisiones abiertas revisadas
- `DA-08`: límite 30 nov fijado por el equipo; falta confirmar con el docente si hay entregas intermedias y asignar roles.
- `DA-17`: versión de Unity fijada en `ProjectVersion.txt` al crear el proyecto.
