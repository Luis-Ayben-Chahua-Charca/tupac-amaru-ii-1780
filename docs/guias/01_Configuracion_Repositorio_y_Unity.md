# Guía 01 — Crear el repositorio e incluir el proyecto Unity

**Para:** Amaru GameDevs · **Sistema:** Windows 10/11 · **Tiempo estimado:** 1–1,5 h la primera vez
**Resultado:** repositorio en GitHub con `main` y `develop`, la documentación en `docs/`, el proyecto Unity **3D** en `TupacAmaru1780/`, los fuentes de Blender en `art-source/`, pruebas en verde, tag `v0.0.1` (cierre del Sprint 1) y GitHub Projects con un milestone por sprint y el Sprint 2 cargado.

> Los comandos están pensados para **Git Bash** (viene con Git for Windows). Donde cambie algo en PowerShell, se indica.
> Lo hace **una sola persona** (pasos 1–9). La otra solo necesita el paso 10.

---

## Resumen

```text
1. Instalar herramientas           6. Copiar la plantilla y generar .meta
2. Crear el repo vacío en GitHub   7. Commits del proyecto Unity (+ 7.3 agentes y CI)
3. Preparar la carpeta local       8. Subir a GitHub + develop + tag v0.0.1
4. Primeros commits (docs)         9. Configurar GitHub (reglas, milestones, Project)
5. Crear el proyecto en Unity Hub  9b. Poner a trabajar al agente (opcional)
                                  10. Segundo miembro: clonar y abrir
```

---

## 1. Instalar herramientas (ambos miembros)

1. **Git for Windows** — https://git-scm.com/download/win (dejar opciones por defecto; incluye Git LFS y Git Bash).
2. **Git LFS** — viene con Git for Windows; comprobar con `git lfs version`.
3. **Unity Hub** — https://unity.com/download
4. **Unity 6 LTS** desde Unity Hub → *Installs* → *Install Editor* → pestaña **LTS**, la versión 6000.x más reciente. Módulos:
   - ✅ *Microsoft Visual Studio Community* (si no tienen IDE)
   - ✅ *Windows Build Support (IL2CPP)*
   - (el soporte Mono para Windows ya viene incluido)
5. **GitHub CLI** (recomendado, para el paso 9) — https://cli.github.com/
6. **Blender 4.x LTS** (quien modele) — https://www.blender.org/download/lts/
7. **.NET SDK 8** — https://dotnet.microsoft.com/download/dotnet/8.0 (para correr las pruebas del Dominio sin Unity; lo usan los humanos, los agentes y la CI)
8. **Agente de código** (opcional) — p. ej. Claude Code o el que prefieran; ver §8b

Configuración de Git, **una vez por computadora**:

```bash
git config --global user.name  "Nombre Apellido"
git config --global user.email "correo-de-github@ejemplo.com"
git config --global init.defaultBranch main
git config --global core.autocrlf true      # Windows: convierte finales de línea al hacer checkout
git config --global pull.rebase true        # historial más limpio al hacer pull
git lfs install                             # activa LFS para el usuario
```

## 2. Crear el repositorio vacío en GitHub

1. GitHub → **New repository**.
2. Nombre: `tupac-amaru-ii-1780` · Privado (recomendado hasta la entrega).
3. **No** marcar *Add README*, *.gitignore* ni *license* (ya los tenemos).
4. *Create repository* y copiar la URL (`https://github.com/<usuario>/tupac-amaru-ii-1780.git`).
5. **Settings → Collaborators → Add people** → invitar al otro miembro con rol *Write*.

> 💡 Si son estudiantes, activen **GitHub Education** (https://education.github.com/): da GitHub Pro gratis, necesario para que las reglas de protección de ramas funcionen en repos **privados**.

## 3. Preparar la carpeta local

1. Crear una carpeta **sin espacios, tildes ni ñ y fuera de OneDrive** (OneDrive bloquea archivos de Unity y corrompe `Library/`):

   ```text
   C:\dev\tupac-amaru-ii-1780\
   ```
2. Descomprimir ahí el contenido del zip `tupac-amaru-ii-1780_base.zip`. Debe quedar así:

   ```text
   C:\dev\tupac-amaru-ii-1780\
   ├── .github\  .gitattributes  .gitignore  .gitmessage
   ├── CHANGELOG.md  CONTRIBUTING.md  README.md
   ├── AGENTS.md  CLAUDE.md
   ├── art-source\ (fuentes .blend)
   ├── tools\DomainTests\ (pruebas del Dominio con dotnet)
   ├── docs\ (diseno, sprints, guias, archivo)
   └── _plantilla_unity\          ← temporal, se borra en el paso 6
   ```
   > En el Explorador de Windows activen *Vista → Mostrar → Elementos ocultos* para ver los archivos que empiezan con punto.
3. Abrir **Git Bash** en esa carpeta (clic derecho → *Open Git Bash here*) e inicializar:

   ```bash
   git init -b main
   git lfs install --local
   git config commit.template .gitmessage
   ```

## 4. Primeros commits: base y documentación

Cada commit sigue **Conventional Commits** (ver `CONTRIBUTING.md` §3). Se agregan rutas concretas para **no** incluir `_plantilla_unity/`.

```bash
git add .gitignore .gitattributes
git commit -m "chore(repo): inicializa repositorio con gitignore y gitattributes para Unity"

git add README.md CONTRIBUTING.md CHANGELOG.md .gitmessage
git commit -m "docs(repo): agrega README, CONTRIBUTING y CHANGELOG"

git add .github/ISSUE_TEMPLATE .github/pull_request_template.md
git commit -m "chore(github): agrega plantillas de issues y pull request"

git add docs/diseno
git commit -m "docs(diseno): agrega documentación de diseño v1.1 (00 a 12)"

git add docs/sprints docs/guias docs/archivo
git commit -m "docs(sprint): agrega cierre del sprint 1, backlog del sprint 2 y guías"

git add art-source
git commit -m "chore(repo): agrega carpeta art-source para los archivos de Blender"
```

Si tienen los documentos anteriores (v1, v2, dossier, PPT), cópienlos a `docs/archivo/` y:

```bash
git add docs/archivo
git commit -m "docs(archivo): agrega documentos previos del diseño"
```

Comprobar: `git log --oneline` debe mostrar 6–7 commits y `git status` solo `_plantilla_unity/`, `tools/`, `.github/workflows/`, `AGENTS.md`, `CLAUDE.md`, `.claude/` y `docs/agentes/` sin seguimiento (se commitean en §7.3).

## 5. Crear el proyecto en Unity Hub

1. Unity Hub → **Projects → New project**.
2. Editor: la versión **Unity 6 LTS** instalada en el paso 1.
3. Plantilla: **Universal 3D** (URP).
4. **Project name:** `TupacAmaru1780` (exactamente así: el `.gitignore` depende de ese nombre).
5. **Location:** `C:\dev\tupac-amaru-ii-1780` (la raíz del repositorio).
6. **Desmarcar** *Connect to Unity Cloud* y *Use Unity Version Control* — usamos Git.
7. *Create project*. Unity crea `C:\dev\tupac-amaru-ii-1780\TupacAmaru1780\` y abre el editor.

### 5.1 Ajustes del proyecto (en el editor)

| Dónde | Ajuste | Valor |
|---|---|---|
| *Edit → Project Settings → Version Control* (en versiones anteriores: *Editor → Version Control*) | Mode | **Visible Meta Files** |
| *Edit → Project Settings → Editor* → **Asset Serialization** | Mode | **Force Text** |
| *Edit → Project Settings → Player* | Company Name | `Amaru GameDevs` |
| | Product Name | `Tupac Amaru II 1780` |
| | Version | `0.0.1` |
| *Edit → Project Settings → Player → Resolution* | Default Screen | 1920×1080, Fullscreen Window |

(En Unity 6 los dos primeros ya vienen así por defecto; solo confirmarlo.)

### 5.1b Paquetes necesarios para 3D

*Window → Package Manager → Unity Registry* e instalar (si no vienen ya en la plantilla):

| Paquete | Para qué |
|---|---|
| **Cinemachine** (3.x) | Cámara RTS y cámaras de cinemáticas |
| **Timeline** | Cinemáticas in-engine (`DA-20`) |
| **Input System** | Controles (WASD, rueda, clics). Si pregunta por activar el nuevo backend, aceptar y dejar *Active Input Handling = Both* |
| **FBX Exporter** (opcional) | Solo si se quiere reexportar desde Unity |

Luego **File → Save Project** y **cerrar Unity** (para que escriba todo en `ProjectSettings/` y `Packages/manifest.json`).

### 5.2 Anotar la versión exacta (cierra `DA-17`)

```bash
cat TupacAmaru1780/ProjectSettings/ProjectVersion.txt
```

Copien la línea `m_EditorVersion: 6000.x.yf1` al `README.md` (tabla de requisitos) — esa es la versión que ambos deben usar.

### 5.3 Verificar que Git ignora lo que debe

```bash
git status
git check-ignore -v TupacAmaru1780/Library TupacAmaru1780/Logs TupacAmaru1780/UserSettings
```

`git status` debe mostrar **solo** `TupacAmaru1780/Assets/`, `TupacAmaru1780/Packages/` y `TupacAmaru1780/ProjectSettings/` (más `_plantilla_unity/`). Si aparece `Library/` o `*.csproj`, **no commitear**: revisar que el proyecto se llame exactamente `TupacAmaru1780`.

### 5.4 Commit del proyecto limpio

```bash
git add TupacAmaru1780
git commit -m "build(unity): crea proyecto Unity 6 LTS con plantilla Universal 3D, Cinemachine e Input System"
```

## 6. Copiar la plantilla y generar los `.meta`

1. Copiar el contenido de `_plantilla_unity/Assets/` dentro de `TupacAmaru1780/Assets/`:

   ```bash
   cp -r _plantilla_unity/Assets/. TupacAmaru1780/Assets/
   ```
   PowerShell: `Copy-Item -Recurse -Force _plantilla_unity\Assets\* TupacAmaru1780\Assets\`
2. Abrir el proyecto en Unity Hub. Unity importa los archivos y **crea los `.meta`**. No debe haber errores en la consola.
3. Mover la escena de la plantilla a nuestra carpeta **desde el editor** (nunca desde el Explorador, para no romper los `.meta`):
   - Arrastrar `Assets/Scenes/SampleScene.unity` a `Assets/_Project/Scenes/` y renombrarla `Main`.
   - Borrar la carpeta vacía `Assets/Scenes`.
   - *File → Build Profiles* (o *Build Settings*) → dejar solo `_Project/Scenes/Main` en la lista de escenas.
4. **Window → General → Test Runner → EditMode → Run All** → deben pasar **13 pruebas** de `HexCoordTests`.
5. *File → Save Project* y cerrar Unity.
6. Borrar la plantilla temporal:

   ```bash
   rm -rf _plantilla_unity
   ```
   PowerShell: `Remove-Item -Recurse -Force _plantilla_unity`

## 7. Commits de la estructura, el código y las pruebas

Tres commits separados para que el historial cuente qué es estructura, qué es funcionalidad y qué es prueba:

```bash
# 7.1 Estructura de carpetas, asmdef y escena (sin HexCoord ni sus pruebas)
git add TupacAmaru1780
git reset -q TupacAmaru1780/Assets/_Project/Scripts/Domain/Grid \
             TupacAmaru1780/Assets/_Project/Scripts/Domain/Grid.meta \
             TupacAmaru1780/Assets/Tests/EditMode/Domain \
             TupacAmaru1780/Assets/Tests/EditMode/Domain.meta
git commit -m "chore(unity): agrega estructura de carpetas y assembly definitions por capa"

# 7.2 Código de dominio
git add TupacAmaru1780/Assets/_Project/Scripts/Domain/Grid TupacAmaru1780/Assets/_Project/Scripts/Domain/Grid.meta
git commit -m "feat(grid): agrega HexCoord con distancia y vecinos"

# 7.3 Pruebas
git add TupacAmaru1780/Assets/Tests/EditMode/Domain TupacAmaru1780/Assets/Tests/EditMode/Domain.meta
git commit -m "test(grid): agrega pruebas EditMode de HexCoord"

# Si en 5.2 anotaron la versión en el README:
git add README.md
git commit -m "docs(readme): fija la versión exacta de Unity (DA-17)"

git status   # debe quedar limpio
```

### 7.0 Exportar modelos desde Blender (quien modela)

Configuración de exportación FBX (*File → Export → FBX*), guardarla como *Operator Preset* `tupac_unity`:

| Opción | Valor |
|---|---|
| Limit to | *Selected Objects* |
| Object Types | Armature, Mesh (y Empty si hay props) |
| Transform → Scale | 1.00 · *Apply Scalings: FBX All* |
| Forward / Up | **-Z Forward**, **Y Up** · ✅ *Apply Transform* |
| Geometry | ✅ *Apply Modifiers* · Smoothing: *Face* |
| Armature | ❌ *Add Leaf Bones* |
| Bake Animation | ✅ solo si el archivo lleva clips; ❌ *NLA Strips*, ✅ *All Actions* |

Destino: `TupacAmaru1780/Assets/_Project/Art/Models/<Categoria>/nombre.fbx`. En Unity, en el *Import Settings* del FBX: *Scale Factor* 1, ✅ *Bake Axis Conversion*, *Rig*: **Humanoid** para humanos (permite compartir animaciones y usar Mixamo) y **Generic** para el caballo; *Materials*: *None* (se asigna el material compartido en el prefab).

Commit típico: `git add art-source/units/comunero.blend TupacAmaru1780/Assets/_Project/Art/Models/Units/unit_comunero_a.fbx*` → `art(model): agrega comunero low-poly`.

### 7.1 (Recomendado) Configurar UnityYAMLMerge

Permite que Git fusione escenas y prefabs de forma inteligente. Cada miembro lo configura en su copia (reemplazar `<version>` por la de `ProjectVersion.txt`):

```bash
git config merge.unityyamlmerge.name "Unity SmartMerge (UnityYAMLMerge)"
git config merge.unityyamlmerge.driver "'C:/Program Files/Unity/Hub/Editor/<version>/Editor/Data/Tools/UnityYAMLMerge.exe' merge -h -p --force %O %B %A %A"
git config merge.unityyamlmerge.recursive binary
```

El `.gitattributes` ya asigna `merge=unityyamlmerge` a `.unity`, `.prefab`, `.asset`, `.meta`, etc. Si no se configura, Git usa su fusión de texto normal.

### 7.3 Entorno para agentes y CI

Con el proyecto Unity ya en su lugar, las pruebas del Dominio pueden correr fuera de Unity:

```bash
dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj    # → 13 pruebas en verde
```

Si pasa, commitear las piezas en este orden:

```bash
git add tools
git commit -m "build(tools): agrega proyectos dotnet para probar el dominio sin Unity"

git add .github/workflows
git commit -m "ci: ejecuta las pruebas del dominio en cada pull request"

git add AGENTS.md CLAUDE.md .claude/settings.json docs/agentes
git commit -m "docs(agentes): agrega directiva AGENTS.md, ajustes de Claude Code y prompts"

git status   # limpio
```

## 8. Subir a GitHub, crear `develop` y etiquetar el cierre del Sprint 1

```bash
git remote add origin https://github.com/<usuario>/tupac-amaru-ii-1780.git
git push -u origin main

# Tag del hito M0 (Sprint 1)
git tag -a v0.0.1 -m "Sprint 1 — M0: documentación, repositorio y proyecto Unity"
git push origin v0.0.1

# Rama de integración para el Sprint 2
git switch -c develop
git push -u origin develop
```

Verificar en GitHub que los `.png`/`.pptx` (si los hay) aparecen como *Stored with Git LFS*: `git lfs ls-files`.

## 9. Configurar GitHub para trabajar por sprints

### 9.1 Ajustes del repositorio (Settings)

| Dónde | Ajuste |
|---|---|
| *General → Default branch* | Cambiar a **`develop`** (los PR apuntarán ahí por defecto) |
| *General → Pull Requests* | Dejar solo **Allow squash merging** · *Default commit message*: **Pull request title** · ✅ *Automatically delete head branches* |
| *Rules → Rulesets → New branch ruleset* | Nombre `protege-main-develop` · Target: `main` y `develop` · ✅ *Require a pull request before merging* (1 aprobación) · ✅ *Require status checks to pass* → agregar `test` (del workflow `domain-tests`; aparece tras su primera ejecución) · ✅ *Block force pushes* · ✅ *Restrict deletions* |

### 9.2 Milestones por sprint, etiquetas, issues y Project (automático)

Con GitHub CLI autenticado **con permiso de projects**, desde la raíz del repo:

```bash
gh auth login
gh auth refresh -s project
bash docs/guias/configurar_github.sh
```

El script crea:

| Qué | Detalle |
|---|---|
| **Milestones (uno por sprint)** | `Sprint 1 — Fundamentos y diseño` (cerrado, 1 oct) · `Sprint 2 — Mapa y movimiento` (14 oct) · `Sprint 3 — Economía y logística` (28 oct) · `Sprint 4 — Combate, IA y reclutamiento` (11 nov) · `Sprint 5 — Campaña, finales y entrega` (30 nov) *(plan v2.1; `actualizar_sprint.sh` los renombra y crea el 5)* |
| **Etiquetas** | `type:*` · `P0–P2` · `area:*` · `track:codigo` / `track:arte` · `carry-over` |
| **Issues del Sprint 2** | 16 de código/docs + 7 de la pista de arte (hito A1), todos en el milestone *Sprint 2* |
| **Project** `Tupac Amaru II 1780` | Vinculado al repo, con los campos **Pista**, **Estimación**, **Horas est.** e **Hito**, y los 23 issues agregados |

Sin GitHub CLI: crear todo a mano desde *Issues → Milestones / Labels / New issue* y *Projects → New project*.

### 9.3 Terminar el Project (a mano, ~10 min)

En *Projects → Tupac Amaru II 1780*:

1. **Campo Sprint (Iteration)** — *Settings → New field → Iteration* → nombre `Sprint`. Crear 4 iteraciones y ajustar sus fechas: `Sprint 2` 2–14 oct · `Sprint 3` 15–28 oct · `Sprint 4` 29 oct–11 nov · `Sprint 5` 12–30 nov. (Sirve para la vista Roadmap; el milestone sigue siendo el oficial.)
2. **Vistas:**
   - *Board — Sprint actual*: layout Board, agrupar por *Status*, filtro `milestone:"Sprint 2 — Mapa y movimiento"`. Columnas `Backlog · Por hacer · En curso · En revisión · Hecho` (editar las opciones del campo *Status*).
   - *Tabla — Pistas*: layout Table, agrupar por **Pista**, mostrar *Horas est.* con suma (*Field sum*).
   - *Roadmap*: layout Roadmap por el campo **Sprint**, marcadores de milestones activados.
3. **Workflows:** activar *Item added to project → Backlog*, *Item closed → Hecho*, *Pull request merged → Hecho*, y *Auto-add to project* (filtro `is:issue,pr`) para que todo issue nuevo del repo entre solo.
4. En la vista *Tabla*, rellenar **Pista**, **Estimación**, **Horas est.** e **Hito** de los 23 issues (se puede copiar y pegar por columna).

**Al cerrar cada sprint:** cerrar su milestone, mover lo pendiente al siguiente milestone (y etiquetarlo `carry-over`), cambiar el filtro del Board al nuevo milestone y crear los issues del sprint siguiente desde `docs/sprints/sprint-0X.md`.

## 9b. Poner a trabajar al agente (opcional)

**Reparto de responsabilidades:** el agente edita archivos (lógica del Dominio, pruebas, documentación) y se detiene ahí. **Tú haces las ramas, los commits, los push, los PR y todo lo de GitHub.** El agente no toca escenas, prefabs, `.meta`, arte ni ajustes de Unity. Detalle: `AGENTS.md`, Regla 0 y §5.

1. **Instalarlo** en la PC donde está el repo (ej. Claude Code: https://docs.claude.com/en/docs/claude-code; otros agentes leen `AGENTS.md`).
2. **Comprobar la configuración compartida:** `.claude/settings.json` (versionado) desactiva la coautoría y hace que Claude Code **pida confirmación** antes de `git commit`, `git push` o cualquier `gh` que escriba. Si ves esa confirmación sin haberlo pedido, respóndele que no.
3. **Crear tú la rama** antes de abrir el agente:
   ```bash
   git switch develop && git pull
   git switch -c feature/<n>-<desc>
   ```
4. **Abrir el agente en la raíz del repo** (`C:\dev\tupac-amaru-ii-1780`). Debe ver `AGENTS.md` y `CLAUDE.md`.
5. **Primera sesión:** prompt **1 — Arranque** de `docs/agentes/PROMPTS.md` (no modifica nada).
6. **Cada tarea:** prompt **2 — Implementar un Issue**. El agente muestra un plan, espera tu confirmación, edita archivos, corre `dotnet test` y termina con la **Propuesta para el humano** (commits y PR sugeridos).
7. **Tú cierras el ciclo:**
   ```bash
   git status && git diff            # revisar lo que hizo
   ```
   Abrir Unity (genera los `.meta`) → Test Runner en verde →
   ```bash
   git add <archivos del primer commit sugerido>
   git commit -m "feat(pathfinding): agrega A* con costo variable"
   git add <archivos del segundo commit sugerido>
   git commit -m "test(pathfinding): cubre casillas intransitables (TC-MOV-03)"
   git push -u origin feature/<n>-<desc>
   ```
   Abrir el PR en GitHub con el texto sugerido, revisar y fusionar con *Squash and merge*.
8. **Si alguna vez le pides que haga un commit o un PR:** revisa con `git log -1` que no tenga `Co-Authored-By` ni firmas; si las tiene, `git commit --amend` y bórralas antes del push.
9. **Al cerrar el sprint:** prompt **4 — Cierre de sprint**; la retrospectiva la escriben ustedes.

## 10. Segundo miembro: clonar y abrir

```bash
git lfs install
cd /c/dev
git clone https://github.com/<usuario>/tupac-amaru-ii-1780.git
cd tupac-amaru-ii-1780
git switch develop
git config commit.template .gitmessage
```

Unity Hub → **Add → Add project from disk** → `C:\dev\tupac-amaru-ii-1780\TupacAmaru1780`. Si pide instalar un editor, instalar **esa versión exacta** (no aceptar *Upgrade*). Ejecutar las pruebas EditMode para confirmar.

## 11. Primer día del Sprint 2 (viernes 2 oct): cómo se ve el flujo

```bash
git switch develop && git pull
git switch -c feature/1-hex-map                 # 1 = número del issue en GitHub

# ...trabajo en Unity/IDE...
git add -A
git commit -m "feat(grid): agrega Tile con terreno, camino y costo de movimiento"
git commit -m "test(grid): cubre costos con camino (TC-MOV-02, TC-MOV-05)"   # tras otro git add
git push -u origin feature/1-hex-map
```

En GitHub: *Compare & pull request* → base `develop` → título `feat(grid): mapa de prueba con terrenos y costos de movimiento (#1)` → completar la plantilla → `Closes #1` → pedir revisión → **Squash and merge**.

Al final del sprint (14 oct): PR `develop → main` titulado `chore(release): v0.1.0`, actualizar `CHANGELOG.md`, tag `v0.1.0` y Release con el build (ver `CONTRIBUTING.md` §10).

## 12. Problemas frecuentes

| Síntoma | Causa | Solución |
|---|---|---|
| `git status` muestra `Library/` | El proyecto no se llama `TupacAmaru1780` o está en otra ruta | Renombrar la carpeta, o ajustar las rutas en `.gitignore` |
| Ya commitearon `Library/` por error | — | `git rm -r --cached TupacAmaru1780/Library && git commit -m "chore(repo): deja de versionar Library"` |
| Imágenes aparecen como archivos de texto pequeños al clonar | Git LFS no instalado al clonar | `git lfs install && git lfs pull` |
| Unity pide *Upgrade project* | Otra versión del editor | Cancelar e instalar la versión de `ProjectVersion.txt` |
| Referencias rotas ("Missing") tras un pull | Un `.meta` no se subió o se movió un archivo fuera de Unity | Pedir al autor que suba el `.meta`; mover siempre desde el editor |
| Conflicto en una escena `.unity` | Dos personas editaron la misma escena | Configurar UnityYAMLMerge (§7.1); si falla, quedarse con una versión (`git checkout --theirs/--ours`) y rehacer el cambio |
| Error al abrir en OneDrive / "Access denied" | Sincronización de OneDrive | Mover el repo a `C:\dev\` |
| Push rechazado en `develop`/`main` | Reglas de protección (correcto) | Trabajar en una rama y abrir PR |
