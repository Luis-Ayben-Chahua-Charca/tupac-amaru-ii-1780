# Guía 02 — Resumen: cómo funciona todo (GitHub, Project, workflows y roles)

> Para leer en 10 minutos. Explica **qué es cada pieza**, cómo se conectan y qué haces tú cada día. Los pasos de instalación están en la Guía 01.

---

## 1. Las piezas y cómo se conectan

```text
                         GitHub (la web)
┌──────────────────────────────────────────────────────────────────┐
│  REPOSITORIO  tupac-amaru-ii-1780                                │
│   ├── Código y documentos (ramas: main, develop, feature/…)      │
│   ├── ISSUES ──── cada uno pertenece a 1 MILESTONE (= 1 sprint)  │
│   │     └── tienen ETIQUETAS (tipo, prioridad, área, pista)      │
│   ├── PULL REQUESTS ── "Closes #12" cierra el Issue al fusionar  │
│   ├── ACTIONS ── ejecuta .github/workflows/domain-tests.yml      │
│   └── RELEASES / TAGS ── v0.0.1, v0.1.0 … con el build adjunto   │
│                                                                  │
│  PROJECT  "Tupac Amaru II 1780"  (vive en tu perfil, enlazado)   │
│   ├── muestra los mismos Issues como tarjetas                    │
│   ├── CAMPOS extra: Pista, Estimación, Horas est., Hito, Sprint  │
│   ├── VISTAS: Board (columnas), Tabla, Roadmap                   │
│   └── WORKFLOWS del Project: reglas que mueven tarjetas solas    │
└──────────────────────────────────────────────────────────────────┘
```

**Idea clave:** el **Issue** es la unidad de trabajo. El milestone dice *en qué sprint* va, las etiquetas dicen *qué tipo de trabajo* es, y el Project es solo **una forma de mirar y ordenar** esos mismos Issues. Si borras el Project, los Issues siguen existiendo.

## 2. Glosario rápido

| Término | Qué es | En nuestro proyecto |
|---|---|---|
| **Repositorio** | La carpeta del proyecto en GitHub, con su historial | `tupac-amaru-ii-1780` |
| **Rama** | Una línea de trabajo paralela | `main` = entregas · `develop` = sprint en curso · `feature/12-…` = una tarea |
| **Commit** | Una "foto" de cambios con mensaje | Conventional Commits: `feat(grid): …` — **siempre los haces tú** |
| **Pull Request (PR)** | Propuesta para fusionar una rama en otra, con revisión | `feature/…` → `develop`; al final del sprint `develop` → `main` |
| **Issue** | Una tarea, historia o bug | Título en formato Conventional Commits, con ID (US-01, ART-U00…) |
| **Milestone** | Un grupo de Issues con fecha límite y barra de progreso | **Uno por sprint**: 1 *Fundamentos y diseño* (cerrado 1 oct), 2 *Mapa y movimiento* (14 oct), 3 *Economía y logística* (28 oct), 4 *Combate, IA y reclutamiento* (11 nov), 5 *Campaña, finales y entrega* (30 nov) |
| **Etiqueta (label)** | Una marca de color para filtrar | `type:*`, `P0/P1/P2`, `area:*`, `track:codigo` / `track:arte` |
| **Project** | Tablero tipo Trello/Jira sobre los Issues | Tablero "Tupac Amaru II 1780" |
| **Campo (field)** | Una columna de datos extra que solo existe en el Project | Pista, Estimación, Horas est., Hito, Sprint |
| **Vista (view)** | Una forma guardada de mirar el Project | Board del sprint · Tabla por pista · Roadmap |
| **Iteración** | Tipo de campo con rangos de fechas | Campo "Sprint" para la vista Roadmap |
| **Tag / Release** | Etiqueta fija a un commit + página de descarga | `v0.0.1` (Sprint 1); `v0.1.0` el 14 oct con el build |

## 3. Los dos "workflows" (la parte confusa)

GitHub usa la **misma palabra** para dos cosas que no tienen nada que ver:

| | **Workflow de GitHub Actions** | **Workflow del Project** |
|---|---|---|
| Qué es | Un **programa** que GitHub ejecuta en sus servidores | Una **regla automática** del tablero |
| Dónde vive | Archivo en el repo: `.github/workflows/domain-tests.yml` | Configuración en la web: Project → ⋯ → *Workflows* |
| Qué hace aquí | En cada PR compila el Dominio y corre las 13+ pruebas con `dotnet test`; muestra ✅ o ❌ en el PR | Mueve tarjetas: *Issue cerrado → Hecho*, *PR fusionado → Hecho*, *Issue nuevo → Backlog* |
| Dónde ves el resultado | Pestaña **Actions** del repo y el check `test` en cada PR | Las tarjetas cambian de columna solas |
| Por qué te pidió permiso `workflow` | Subir o cambiar archivos en `.github/workflows/` puede ejecutar código en GitHub, así que exige ese permiso extra en el token | No necesita permisos especiales |
| ¿Se puede romper algo? | Si falla, el PR muestra ❌ y (con la regla del 9.1) no deja fusionar: es el objetivo | No |

**En una frase:** el workflow de *Actions* es el **"profesor que corrige"** cada PR; el workflow del *Project* es el **"asistente que mueve las tarjetas"**.

## 4. Tu día a día en un sprint

```text
PLANNING (1er día del sprint)
  └─ Issues del sprint en su milestone → Board filtrado por ese milestone

CADA TAREA
  1. En el Board, mueves el Issue a "En curso" (y te lo asignas)
  2. git switch develop && git pull && git switch -c feature/<n>-<desc>
  3. Trabajas (tú, o el agente en su zona)  → abres Unity → Test Runner en verde
  4. git add … && git commit -m "feat(…): …"   (tú)
  5. git push -u origin feature/<n>-<desc>     (tú)
  6. En GitHub: abrir PR a develop con "Closes #<n>"  → la tarjeta pasa a "En revisión" (manual)
  7. Actions corre domain-tests → ✅
  8. El otro miembro revisa y aprueba → "Squash and merge"
  9. El Issue se cierra solo (por "Closes #n") → el workflow del Project lo mueve a "Hecho"

CIERRE (último día)
  ├─ Review: demo del build + horas de arte estimadas vs reales
  ├─ Retro en docs/sprints/sprint-0X.md
  ├─ PR develop → main "chore(release): v0.X.0" + tag + Release con el build
  └─ Cerrar el milestone; lo pendiente pasa al siguiente con etiqueta carry-over
```

## 5. Qué creó el script `configurar_github.sh`

| Qué | Cantidad |
|---|---|
| Etiquetas | 17 |
| Milestones | 4 al inicio; el 1 oct `actualizar_sprint.sh` los renombra y crea el Sprint 5 (plan v2.1) |
| Issues del Sprint 2 | 23 (16 de código/docs + 7 de arte) |
| Project | 1, enlazado al repo, con 4 campos y los 23 issues |

Lo que **no** crea y haces a mano (Guía 01 §9.3): el campo *Sprint* (iteración), las 3 vistas y los workflows del Project.

## 5b. Qué hace `actualizar_sprint.sh` (replanificación del 30 set)

El diseño v2 cambió el backlog. En vez de borrar y recrear, el script **edita** lo que existe y **agrega** lo nuevo; el Project y su historial se conservan.

| Qué | Cómo |
|---|---|
| Milestones | Cambia nombre, fecha y descripción (Sprint 1 → 1 oct; Sprints 2–4 con nombres y fechas nuevas) y **crea el Sprint 5** |
| Issues existentes | Los encuentra por su ID al inicio del cuerpo (`US-01 ·`, `ART-P01 ·`…) y cambia título, cuerpo, etiquetas y milestone. US-09 y US-10 pasan al Sprint 3; D-03 queda en el Sprint 1 |
| Issues nuevos | Crea los de los Sprints 2 a 5 que no existen (si ya existe uno con ese ID, no lo duplica) |
| Project | Agrega los Issues nuevos y rellena **Pista, Estimación, Horas est. e Hito** de todos |
| Modo simulación | `DRY_RUN=1 bash docs/guias/actualizar_sprint.sh` muestra lo que haría sin cambiar nada |

**Regla general para el futuro:** los Issues nunca se borran; lo que ya no aplica se **cierra como "not planned"** con un comentario, y lo que cambia de sprint se **mueve de milestone** con la etiqueta `carry-over`.

## 6. Quién hace qué (personas e instancias de IA)

| Rol | Quién | Hace | No hace |
|---|---|---|---|
| **Tú y tu compañero** | Humanos | Deciden; hacen **todos** los commits, push, PR, merges y cambios en GitHub; trabajan en el editor de Unity y Blender | — |
| **Planificador / diseño de juego** | Conversación principal del proyecto (Cowork, con el repo conectado), regida por `docs/agentes/PLANIFICADOR.md` | Mecánicas, balance, documentos 00–14, sprints, Issues, prompts, revisión de los otros agentes | Código, arte |
| **Design Master** | Otra conversación del mismo proyecto, iniciada con `docs/agentes/DESIGN_MASTER.md` | Guía de arte 3D, Blender → Unity, escenas, prefabs, materiales, luz, cámara, UI, Animator; responde a capturas del editor | Decidir mecánicas, escribir lógica de juego, Git |
| **Agente de código** | Claude Code (u otro) en la carpeta del repo, regido por `docs/agentes/CODING_AGENT.md` | Lógica del Dominio y pruebas; borradores de docs | Commits, GitHub, escenas, `.meta`, arte |

**Reglas comunes a los tres** (roles, `git add` con reporte, coordinación): `AGENTS.md`. **Cómo se pasan información entre ellos:** a través de los **documentos del repositorio** (fuente única de verdad), no de la memoria de cada chat. Si el planificador cambia una regla, se actualiza `docs/diseno/…`, tú lo commiteas, y el agente y el Design Master lo leen de ahí.

## 7. Estado del montaje (26-09-2026; replanificación 30-09)

| Paso (Guía 01) | Estado |
|---|---|
| 1–7 Herramientas, repo local, docs, proyecto Unity, plantilla, commits, UnityYAMLMerge, `dotnet test` | ✅ |
| 8 Push a `main`, tag `v0.0.1`, rama `develop` | 🟡 completar tras dar el permiso `workflow` |
| 9.1 Ajustes del repo (rama por defecto `develop`, squash, reglas) | ⬜ |
| 9.2 `configurar_github.sh` | ⬜ |
| 9.3 Campo Sprint, vistas, workflows del Project | ⬜ |
| 9b Agente | ⬜ opcional |
| 10 Compañero clona y abre | ⬜ |
| Replanificación v2 | ⬜ PR `docs/diseno-v2` → `develop` y luego `actualizar_sprint.sh` |
