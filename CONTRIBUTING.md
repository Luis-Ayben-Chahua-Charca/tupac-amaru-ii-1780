# Guía de contribución

Gracias por aportar a **Tupac Amaru II 1780**. Este documento define cómo trabajamos en el repositorio: ramas, commits, Pull Requests, Unity y documentación. Si algo aquí choca con la práctica real del equipo, se cambia este archivo por PR (`docs(contributing): …`).

---

## Índice
1. [Flujo general](#1-flujo-general)
2. [Ramas](#2-ramas)
3. [Conventional Commits](#3-conventional-commits)
4. [Issues y tablero](#4-issues-y-tablero)
5. [Pull Requests](#5-pull-requests)
6. [Reglas específicas de Unity](#6-reglas-específicas-de-unity)
7. [Código C#](#7-código-c)
8. [Pruebas](#8-pruebas)
9. [Documentación](#9-documentación)
10. [Versiones y entregas](#10-versiones-y-entregas)
11. [Chuleta de comandos](#11-chuleta-de-comandos)

---

## 1. Flujo general

```text
Issue (GitHub Projects) → rama desde develop → commits convencionales → PR a develop
→ revisión del otro miembro + pruebas EditMode en verde → squash merge → Issue cerrado
Fin de sprint: develop → main (PR de release) + tag vX.Y.Z + CHANGELOG
```

## 2. Ramas

| Rama | Uso | ¿Se hace push directo? |
|---|---|---|
| `main` | Solo versiones entregables (fin de sprint / hitos). Siempre compila. | ❌ Solo por PR desde `develop` |
| `develop` | Integración del sprint en curso. | ❌ Solo por PR |
| `feature/<issue>-<descripcion>` | Nueva funcionalidad | ✅ |
| `art/<issue>-<descripcion>` | Arte: modelos, animaciones, materiales, UI gráfica (pista de arte) | ✅ |
| `fix/<issue>-<descripcion>` | Corrección de bug | ✅ |
| `docs/<descripcion>` | Cambios solo de documentación | ✅ |
| `chore/<descripcion>` | Configuración, dependencias, mantenimiento | ✅ |
| `hotfix/<descripcion>` | Arreglo urgente sobre `main` (ej. el día de la entrega) | ✅, luego se fusiona en `main` **y** `develop` |

**Nombres:** minúsculas, guiones, sin tildes ni ñ, con el número de Issue cuando exista.
Ejemplos: `feature/12-hex-grid`, `feature/15-astar-movement`, `fix/31-fog-not-updating`, `art/21-comunero-model`, `art/22-anim-idle-walk`, `docs/actualiza-balance-t20`.

**Ramas cortas:** una rama = un Issue = 1–3 días de trabajo. Antes de abrir el PR, actualizar con `develop`:

```bash
git switch develop && git pull
git switch feature/12-hex-grid
git rebase develop        # o: git merge develop
```

## 3. Conventional Commits

Seguimos la especificación **[Conventional Commits 1.0.0](https://www.conventionalcommits.org/es/v1.0.0/)**.

### 3.1 Formato

```text
<tipo>(<ámbito opcional>): <descripción en imperativo, minúscula, sin punto final>

[cuerpo opcional: qué y por qué, no cómo; líneas de ≤ 72 caracteres]

[BREAKING CHANGE: … (solo si rompe datos o escenas)]

Refs #12
```

- **Cada commit termina con `Refs #<issue>` como última línea** (una línea en blanco antes). Vincula el commit con su Issue sin cerrarlo.
- **Los commits nunca llevan `Closes`.** El Issue se cierra solo desde el **Pull Request** (`Closes #<issue>` en su descripción, ver §5).

- **Tipo y ámbito en inglés** (son palabras clave de la convención); **descripción en español**, en imperativo: *agrega*, *corrige*, *elimina* (no *agregado*, *agregando*).
- Encabezado de **máximo 72 caracteres**.
- Un commit = un cambio lógico. Si el mensaje necesita "y", probablemente son dos commits.

### 3.2 Tipos

| Tipo | Cuándo | Ejemplo |
|---|---|---|
| `feat` | Nueva funcionalidad para el jugador o el sistema | `feat(fog): agrega estados Unexplored/Explored/Visible` |
| `fix` | Corrección de un bug | `fix(movement): evita superar el presupuesto de movimiento` |
| `docs` | Solo documentación | `docs(balance): ajusta el vencimiento del evento a T22` |
| `test` | Agrega o corrige pruebas | `test(grid): cubre distancia hexagonal en diagonales` |
| `refactor` | Cambia código sin cambiar comportamiento | `refactor(turn): extrae la máquina de estados a TurnPhase` |
| `perf` | Mejora de rendimiento | `perf(pathfinding): reutiliza la lista abierta de A*` |
| `style` | Formato, espacios, nombres (sin lógica) | `style(core): aplica convención _camelCase` |
| `art` * | Modelos 3D, animaciones, materiales, cinemáticas, UI gráfica | `art(model): agrega comunero low-poly` · `art(anim): agrega walk humano` |
| `audio` * | Música, SFX | `audio(sfx): agrega sonido de cosechar` |
| `data` * | ScriptableObjects, JSON, textos de localización | `data(units): crea UnitDefinition del Comunero` |
| `build` | Configuración de build, paquetes de Unity, versión del editor | `build(unity): agrega paquete Input System` |
| `ci` | GitHub Actions u otra automatización | `ci: ejecuta pruebas EditMode en cada PR` |
| `chore` | Mantenimiento que no encaja arriba | `chore(repo): actualiza .gitignore` |
| `revert` | Revierte un commit | `revert: feat(fog): agrega estados …` |

\* `art`, `audio` y `data` son tipos **propios del equipo** (la especificación permite tipos adicionales). Se usan para que el historial distinga el trabajo de contenido del de código.

### 3.3 Ámbitos (scopes) recomendados

Coinciden con los módulos del TDD (`11_Arquitectura_Tecnica_TDD.md` §3):

`grid` · `pathfinding` · `movement` · `fog` · `units` · `turn` · `actions` · `interaction` · `resources` · `combat` · `objectives` · `events` · `ai` · `narrative` · `ui` · `hud` · `camera` · `save` · `core` · `domain` · `sfx` · `music` · `repo` · `unity` · para arte: `pipeline` · `model` · `anim` · `terrain` · `building` · `material` · `cinematic` · y para documentos: `gdd` · `ldd` · `balance` · `guion` · `lore` · `personajes` · `arte` · `audio-gdd` · `recursos` · `plan` · `tdd` · `qa` · `indice` · `sprint` · `contributing` · `readme`.

### 3.4 Cambios que rompen

Si un cambio rompe datos o escenas existentes (ej. renombrar un campo serializado de un ScriptableObject), marcarlo:

```text
refactor(data)!: renombra durationTurns a turns en InteractionDefinition

BREAKING CHANGE: hay que reasignar la duración en los 10 assets de Data/Interactions.
```

### 3.5 Ejemplos buenos y malos

| ❌ Evitar | ✅ Mejor |
|---|---|
| `cambios` | `feat(grid): agrega vecinos de HexCoord` |
| `Fix bug` | `fix(fog): recalcula visibilidad al terminar el movimiento` |
| `feat: Agregué el HUD.` | `feat(hud): muestra el turno, la fase y los recursos` |
| `update docs` | `docs(plan): replanifica sprints 2-4 tras cerrar el sprint 1` |
| `wip` | (no se sube; usar `git stash` o un commit local que se reescribe antes del PR) |

### 3.6 Plantilla local de mensaje (opcional)

```bash
git config commit.template .gitmessage
```

El archivo `.gitmessage` de la raíz recuerda el formato cada vez que se ejecuta `git commit` sin `-m`.

## 4. Issues y tablero

- Todo trabajo del sprint tiene un **Issue** con plantilla (*Historia de usuario*, *Tarea técnica* o *Bug*).
- Cada Issue pertenece a un **Milestone** (`Sprint 2`, `Sprint 3`, …) y lleva etiquetas:
  - Tipo: `type:feature` · `type:bug` · `type:docs` · `type:art` · `type:audio` · `type:data` · `type:chore`
  - Prioridad: `P0` · `P1` · `P2` (misma escala que `09_Lista_de_Recursos` y `12_Plan_de_Pruebas`)
  - Área: `area:core` · `area:ui` · `area:content` · `area:qa`
  - Pista: `track:codigo` · `track:arte` (el arte 3D va en el **mismo milestone** que el código del sprint)
- Tablero en **GitHub Projects** (`Tupac Amaru II 1780`): `Backlog → Por hacer → En curso → En revisión → Hecho`, con campos **Pista**, **Estimación**, **Horas est.** e **Hito** (M1…M5, A1…A3).
- **Issues de arte:** una pieza (o un grupo pequeño) por issue, con el ID de `09_Lista_de_Recursos` en la descripción. Al cerrarlo, comentar las **horas reales**.
- Los bugs usan la plantilla de `12_Plan_de_Pruebas_y_QA.md` §8 (severidad Crítica/Alta/Media/Baja).

## 5. Pull Requests

- **Destino:** `develop` (salvo releases y hotfixes).
- **Título del PR = mensaje de commit convencional**, porque usamos **Squash and merge** y ese título queda en el historial de `develop`.
  Ej.: `feat(movement): implementa A* con costos de terreno (#15)`
- **Descripción:** completar la plantilla (`.github/pull_request_template.md`): qué cambia, cómo probarlo, capturas si hay UI, checklist de DoD.
- **Enlazar el Issue:** `Closes #15` en la descripción. **Es el único lugar donde se usa `Closes`**: los commits de la rama solo llevan `Refs #15` (§3.1).
- **Revisión:** aprobación del otro miembro. Revisar especialmente: dominio sin `UnityEngine`, datos en ScriptableObjects, pruebas nuevas, escenas tocadas.
- **Tamaño:** idealmente < 400 líneas de código (sin contar `.meta`/escenas). Si es más grande, dividir.
- Tras fusionar: borrar la rama remota.

### Definición de Hecho (DoD) — checklist del PR
- [ ] Cumple los criterios de aceptación del Issue (`12_Plan_de_Pruebas_y_QA` §3).
- [ ] Pruebas automáticas si es lógica de dominio; todas las EditMode en verde.
- [ ] No introduce errores ni *warnings* nuevos en la consola de Unity.
- [ ] Valores de balance en ScriptableObjects, no en el código.
- [ ] Documentación actualizada si cambió el diseño (y el `CHANGELOG.md` si es visible para el jugador).
- [ ] Commits y título siguen Conventional Commits.

## 6. Reglas específicas de Unity

1. **Una sola versión del editor**: la de `TupacAmaru1780/ProjectSettings/ProjectVersion.txt`. **Nunca** aceptar "Upgrade project" sin acordarlo; si hay que cambiarla, es un PR `build(unity): …` separado.
2. **Siempre subir los `.meta`** junto con su asset. Un asset sin `.meta` rompe referencias en el equipo. Mover o renombrar assets **desde el editor de Unity**, no desde el explorador de Windows.
3. **Nada fuera de `Assets/_Project/`** salvo paquetes de terceros y `Assets/Tests/`. No commitear `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `.csproj`, `.sln` (ya están en `.gitignore`).
4. **Escenas:** una persona por escena a la vez. Antes de editar una escena compartida, avisar en el tablero (poner el Issue "En curso" con el nombre de la escena). Preferir **prefabs** pequeños y escenas de prueba personales (`Scenes/Sandbox/<nombre>.unity`, no se referencian en el build).
5. **Conflictos en `.unity` / `.prefab`:** no resolver a mano. Usar UnityYAMLMerge (ver `docs/guias/01_Configuracion_Repositorio_y_Unity.md` §7) o quedarse con una versión y rehacer el cambio.
6. **Binarios** (png, psd, wav, ogg, ttf…) van por **Git LFS** automáticamente gracias a `.gitattributes`. Verificar con `git lfs ls-files`.
7. **Nomenclatura de assets:** `categoria_nombre_variante` en minúsculas (`unit_comunero_a.fbx`, `terr_puna_01.fbx`, `anim_humano_walk.fbx`, `sfx_cosechar_01.ogg`) — ver `07_Biblia_de_Arte` §5 y `08_Identidad_Sonora` §6.
8. **Modelos 3D:** el `.blend` fuente va en `art-source/<categoria>/` (fuera de `Assets/`, por LFS); en `Assets/_Project/Art/Models/` solo el `.fbx` exportado. No commitear los respaldos `*.blend1`. Cada modelo entra por su propio PR `art(model): …`, probado dentro de su prefab desde la cámara de juego.
9. **Prefabs con placeholder:** todo prefab de unidad o edificio tiene un hijo `Visual`; el arte reemplaza ese hijo, el código nunca depende de la malla.
10. **Paquetes:** agregar/quitar paquetes solo por PR `build(unity): …` (cambia `Packages/manifest.json` y `packages-lock.json`).

## 7. Código C#

- Capas y asmdef (TDD §7.1): `TupacAmaru.Domain` (C# puro, **sin UnityEngine**) → `TupacAmaru.Data` → `TupacAmaru.Core` (managers; se llama *Core* para no chocar con `UnityEngine.Application`) → `TupacAmaru.Presentation`.
- Namespaces = carpeta: `TupacAmaru.Domain.Grid`, `TupacAmaru.Core.Turns`, …
- `PascalCase` para tipos, métodos y propiedades; `_camelCase` para campos privados; `camelCase` para parámetros y variables locales.
- Un tipo por archivo; el archivo se llama como el tipo.
- Sin números mágicos: usar definiciones (`ScriptableObject`) o `GameConfig`.
- Sin lógica de juego en `Update()` si puede ir en un manager guiado por eventos.
- **Idioma:** identificadores en inglés; comentarios en **español** (decisión del equipo, no mezclar).

## 8. Pruebas

- **EditMode** (`Assets/Tests/EditMode`, asmdef `TupacAmaru.Tests.EditMode`): reglas de dominio. Toda lógica nueva del dominio llega con su prueba.
- **PlayMode** (`Assets/Tests/PlayMode`): flujo de turno e integración de managers.
- Nombre de las pruebas: `Metodo_Escenario_ResultadoEsperado` y, cuando corresponda, el ID del plan de QA en un atributo o comentario (`// TC-MOV-01`).
- Antes de abrir un PR: **Test Runner → EditMode → Run All**.
- Todo bug Crítico/Alto corregido agrega una prueba de regresión (`12_Plan_de_Pruebas` §13).

## 9. Documentación

- Los documentos de diseño viven en `docs/diseno/` y se editan en Markdown por PR con commits `docs(<ámbito>): …`.
- **Fuentes únicas de verdad:** números → `03_Balance`; hechos históricos → `05_Lore`; mapa y objetivos → `02_LDD`; reglas → `01_GDD`. Si el código contradice un documento, se corrige uno de los dos **en el mismo PR**.
- Decisiones abiertas: al cerrar una `DA-xx`, actualizar `00_INDICE.md` §3 y el documento afectado.
- Al final de cada sprint se completa `docs/sprints/sprint-XX.md` (review y retro).
- **Contenido histórico:** ningún dato **[B]** llega a la interfaz sin verificar (`05_Lore` §11). Respetar el vocabulario de `05_Lore` §9 también en commits, Issues y comentarios.

## 10. Versiones y entregas

- Versionado semántico `MAJOR.MINOR.PATCH` en fase `0.x` hasta la entrega (`TDD` §14):
  `v0.0.1` M0 · `v0.1.0` M1 · `v0.2.0` M2 · `v0.3.0` M3 · `v0.9.0` M4 (congelamiento) · `v1.0.0` entrega.
- **Release de fin de sprint:**
  1. PR `develop → main` titulado `chore(release): v0.1.0`.
  2. Actualizar `CHANGELOG.md` y *Player Settings → Version* en el mismo PR.
  3. Tras fusionar: `git tag -a v0.1.0 -m "Sprint 2 — M1" && git push origin v0.1.0`.
  4. Crear un **GitHub Release** desde el tag y adjuntar el build de Windows en `.zip` (los builds **no** se commitean).

## 10b. Trabajo con agentes de código

Se permite usar agentes (Claude Code, Codex, Copilot, etc.) bajo `AGENTS.md` (lineamientos comunes) y la directiva de su rol en `docs/agentes/` (`PLANIFICADOR.md`, `DESIGN_MASTER.md`, `CODING_AGENT.md`):
- **Los commits, las ramas, los PR y todo lo que pasa en GitHub los hace un humano.** El agente edita archivos en la rama que el humano ya creó, puede hacer `git add` de los archivos de su tarea (rutas explícitas, con reporte) y entrega una *Propuesta para el humano* con los commits y el PR sugeridos (`AGENTS.md` §3). El mensaje del commit pendiente queda en el archivo del rol, `.git/PROPUESTA_COMMIT_<ROL>.txt` (`PLANIFICADOR`, `DESIGN_MASTER` o `CODIGO`; dentro de `.git/`, no se sube; `AGENTS.md` §3.1): antes de commitear, revisar con `git diff --cached` y ejecutar `git commit -F .git/PROPUESTA_COMMIT_<ROL>.txt`.
- Si un humano le ordena explícitamente a un agente hacer un commit o un PR, **no lleva coautoría ni firma de la herramienta** (`Co-Authored-By`, "Generated with…", enlaces de sesión). Si aparece, se corrige con `git commit --amend` antes del push.
- Un agente trabaja **un Issue por sesión**. Quien hace el commit de ese trabajo responde por él como si fuera propio: debe poder explicar el código (es un proyecto de curso).
- Antes de commitear, el humano abre Unity (se generan los `.meta`) y corre el Test Runner; los `.meta` van en el mismo commit o en `chore(unity): agrega .meta de <área>`.
- `.claude/settings.json` (versionado) desactiva la atribución de Claude Code y le pide confirmación antes de cualquier `git commit`, `git push` o comando `gh` que escriba.
- **Skills del proyecto (versionadas):** viven en `.claude/skills/<nombre>/SKILL.md` y cualquier clon las tiene: `work-issue` (de la ficha técnica al PR), `work-issue-arte` (de la ficha de modelado al commit, para Issues de arte), `evaluar-responsabilidad` (de quién es un Issue y cómo se llama su rama) y `git-autorizado` (solo el humano la activa con `/git-autorizado on`: permite `git add`, commit y push en la rama actual, sin `force` ni PR). Para agregar una: crea `.claude/skills/<nombre>/SKILL.md` con `name` y `description` en el frontmatter, sin rutas absolutas, tokens ni datos personales, y súbela en un PR. Los ajustes personales van en `.claude/settings.local.json` (ignorado).
- Prompts de trabajo: `docs/agentes/PROMPTS.md`.

## 11. Chuleta de comandos

```bash
# Empezar una tarea
git switch develop && git pull
git switch -c feature/12-hex-grid

# Trabajar
git add -A
git commit -m "feat(grid): agrega HexCoord con distancia y vecinos"
git push -u origin feature/12-hex-grid     # luego abrir el PR en GitHub

# Actualizar la rama con develop
git fetch origin && git rebase origin/develop
git push --force-with-lease

# Arreglar el último commit (antes de que lo revisen)
git commit --amend -m "feat(grid): agrega HexCoord con distancia y vecinos"

# Ver qué va por LFS
git lfs ls-files

# Pruebas del Dominio sin abrir Unity
dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj
```
