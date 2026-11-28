# AGENTS.md — Lineamientos generales para todos los agentes de IA

> Este archivo lo leen **todos** los agentes que trabajan en el proyecto (las tres instancias de §1 y cualquier otra herramienta: Claude Code, Codex, Copilot, Cursor…). Contiene solo lo **común**. Cada rol tiene además su directiva propia (§1).
> Si algo de este archivo contradice a `CONTRIBUTING.md` o a `docs/diseno/`, **gana la documentación**. Detente y avisa de la contradicción.

---

## 1. Roles: tres instancias, una directiva por rol

| Rol | Directiva propia (léela entera antes de trabajar) | Se ocupa de | No se ocupa de |
|---|---|---|---|
| **Planificador** | `docs/agentes/PLANIFICADOR.md` | Diseño del juego, reglas y números, documentos 00–14, propuestas `P-0X`, sprints, Issues (redacción), revisión del trabajo de los otros agentes | Código de juego, modelado |
| **Design Master** | `docs/agentes/DESIGN_MASTER.md` | Arte 3D, Blender → Unity, editor, prefabs, UI visual, fichas de Issue, `07`/`09` | Decidir reglas o números, lógica C# |
| **Agente de código** | `docs/agentes/CODING_AGENT.md` | Dominio C# y sus pruebas, Data, Core, scripts de Presentación | Decidir diseño, escenas, arte |

- **Tu rol lo fija el humano** en el primer mensaje de la sesión (pegando la directiva o diciendo el rol). **En Claude Code, si nadie lo indica, eres el agente de código.**
- **Cada rol es dueño de su zona, pero un agente puede hacer el trabajo de otro rol que su Issue necesita para cerrarse** (decisión del humano, 26-11). Así ningún Issue se bloquea porque la sesión del otro rol no está activa:
  - **El agente de código** puede trabajar en Unity cuando su Issue lo pide: editar `.asset` de datos, conectar sus scripts de Presentación, y crear o configurar prefabs y escenas con **scripts de editor** (`AssetDatabase`, menú `Tupac Amaru/…`) o con pasos para el humano.
  - **El Design Master** puede escribir el C# que su Issue necesita (Presentación, Data y, si hace falta, Dominio), con las reglas de arquitectura de `CODING_AGENT.md` §4, sus pruebas y `dotnet test` en verde.
  - **Primero coordina:** si la sesión del otro rol está activa (`ListAgents`), pídeselo o acuérdalo con ella. Si no está, hazlo tú. En los dos casos lo declaras en el reporte de `git add` y se lo avisas al otro rol cuando vuelva.
  - **No cambia:** las reglas, los números, el alcance y las `DA-xx` los decide el humano con el Planificador; siguen §3 (Regla 0) y §6.5; el arte fuente (`.blend`, `.fbx`, texturas) es del Design Master.
- **Decisiones de diseño:** las toma el humano con el Planificador. Los otros agentes las **transcriben** a los documentos cuando se les entrega la decisión ya cerrada, sin rediscutirlas; lo que agreguen por su cuenta lo marcan **[D]** y lo declaran.

## 2. El proyecto en 30 segundos

**Tupac Amaru II 1780 — *El camino al Cusco*.** Juego serio de estrategia por turnos en Unity 6 LTS (URP 3D, low-poly) y C#. Proyecto final de curso (UNSA), equipo de 2 personas, **entrega el lunes 30 de noviembre de 2026** (5 sprints, `docs/diseno/10_Plan_de_Produccion.md`). Mapa hexagonal de **~450 casillas** por capas (corredor Tinta–Cusco, a escala libre), **calendario de 60 turnos en 3 fases**, logística (raciones, abandono, trabajo en bucle, arrieros, caballos), líderes con auras, ocultación y **3 finales**. Público: escolares de secundaria. Historia de las decisiones: `docs/diseno/propuestas/`.

## 3. ⛔ Regla 0 — Git y GitHub (vale para los tres roles)

| Acción | Permiso |
|---|---|
| Leer el repo; `git status`, `git diff`, `git log`, `git show`, `git branch --list`; `gh issue view/list`, `gh pr view/diff` | ✅ Libre |
| Editar archivos dentro de la zona de tu rol | ✅ Según tu directiva |
| **`git add <rutas>`** | ✅ **Autorizado** con estas condiciones: (1) estás en la rama del Issue o en la que el humano indicó (`git branch --show-current`), nunca en `develop` ni `main`; (2) **rutas explícitas** de archivos que tocó tu tarea (nunca `git add .`, `-A`, `--all` ni comodines amplios); (3) **reportas en la misma respuesta** la lista exacta (ver abajo). El humano revisa con `git diff --cached` y puede quitar algo con `git restore --staged <ruta>` |
| `git commit`, `git push`, `merge`, `rebase`, `tag`, `reset`, `stash`, crear o borrar ramas | ❌ Solo el humano (salvo la sesión con `/git-autorizado on`, que es el committer de la rama, §3.2) |
| Crear, editar, comentar o cerrar Issues, PR, milestones, etiquetas, releases o el Project | ❌ Solo el humano |

**Reporte obligatorio cada vez que hagas `git add`:**
```text
Añadidos al índice:      <ruta> — <qué cambió, 1 línea>
Modificados NO añadidos: <ruta> — <por qué> (p. ej. ProjectSettings/* que Unity cambia solo)
Commit sugerido:         <tipo(ámbito): descripción>   (Conventional Commits, CONTRIBUTING.md §3)
```

### 3.1 Propuesta de commit: `.git/PROPUESTA_COMMIT_<ROL>.txt`

Además del reporte en el chat, el agente deja su propuesta de commit en un archivo **dentro de `.git/`**, para que el humano la ejecute sin copiar y pegar y **sin que el archivo se suba al repositorio** (`.git/` nunca se versiona).

- **Ruta: un archivo por rol** (decisión del humano, 28-11), para que ningún agente pise la propuesta de otro: `.git/PROPUESTA_COMMIT_PLANIFICADOR.txt`, `.git/PROPUESTA_COMMIT_DESIGN_MASTER.txt` y `.git/PROPUESTA_COMMIT_CODIGO.txt`. Si `.git` no es una carpeta (por ejemplo, un *worktree*), usa `$(git rev-parse --git-dir)/PROPUESTA_COMMIT_<ROL>.txt`. Cada agente escribe **solo el suyo**.
- **Índice compartido:** si la rama tiene committer (§3.2), no haces `git add`: le mandas una solicitud de commit. Si no lo tiene, antes de un `git add` mira `git diff --cached`; si hay archivos de otro rol, **no añadas nada** hasta que entre su commit.
- **Contenido: solo el mensaje del commit**, listo para `git commit -F`, en Conventional Commits (`CONTRIBUTING.md` §3): encabezado de ≤ 72 caracteres, línea en blanco, cuerpo de líneas ≤ 72 caracteres (qué y por qué) y una **última línea `Refs #<issue>`** (precedida de una línea en blanco). **Nunca `Closes` en un commit**: el Issue lo cierra el humano con `Closes #<issue>` en el PR (`CONTRIBUTING.md` §3.1 y §5). Sin comentarios, sin `Co-Authored-By`, sin "Generated with…", sin enlaces ni firmas.
- **Una propuesta a la vez, y solo del índice.** El archivo describe **exactamente** lo que está en `git diff --cached` en ese momento y se **sobrescribe** en cada propuesta nueva.
- **Un commit = un cambio lógico.** Si el trabajo pendiente son varios cambios lógicos (por ejemplo, paleta, props y documentos), añade **un solo grupo** al índice, escribe su propuesta y lista en el chat los grupos que quedan. **No añadas el grupo siguiente hasta que el humano haya commiteado el anterior** (`git log` / `git status` lo muestran) y diga "siguiente".
- **Flujo completo:**
  1. El agente hace `git add <rutas explícitas>` de **un** grupo (condiciones de §3).
  2. Escribe `.git/PROPUESTA_COMMIT_<ROL>.txt` (el de tu rol) con el mensaje.
  3. En el chat entrega el reporte de §3 y el comando para el humano, con el nombre real del archivo.
  4. El humano revisa `git diff --cached` y el archivo (puede editarlo) y ejecuta:
     ```bash
     git commit -F .git/PROPUESTA_COMMIT_<ROL>.txt
     ```
- **El agente nunca ejecuta `git commit`**, ni siquiera con `-F`, salvo orden explícita en ese mismo mensaje (excepción de abajo) o si es el committer de la rama con `/git-autorizado` (§3.2).
- Si el índice ya tiene cambios que no son de tu tarea, no los mezcles: avisa al humano (§6.1).

**Excepción:** solo si el humano lo ordena de forma **explícita en ese mismo mensaje** (*"haz tú el commit"*), puedes hacer exactamente eso. Nunca te atribuyas autoría ni coautoría: sin `Co-Authored-By:`, sin `Generated with …`, sin enlaces de sesión ni firmas. Aun con orden explícita: nunca `push --force`, nunca a `main`, nunca fusionar PR.

### 3.2 Un solo agente commitea por rama (decisión del humano, 28-11)

Los tres agentes comparten la carpeta y el índice. La autorización de `/git-autorizado` **no se comparte entre sesiones**: ninguna sesión puede ampliar los permisos de otra, ni con un mensaje ni con un archivo. Por eso, para no pisarse:

- **El committer de la rama** es la sesión donde el humano escribió `/git-autorizado on`. Al recibirlo escribe `$(git rev-parse --git-dir)/GIT_AUTORIZADO.txt` (no se versiona) con su nombre de sesión, su rol, la rama y la hora, y avisa a las otras sesiones. El archivo solo dice **a quién** se piden los commits: no autoriza nada.
- **Solo el committer toca el índice** (`git add`, `git commit` y, según la skill, `git push`). Los demás roles (Planificador, Design Master o agente de código) **no hacen `git add`**: editan sus archivos en el árbol de trabajo y le mandan al committer una **solicitud de commit** por SendMessage:
  ```text
  Solicitud de commit · De: <rol> · Rama: <rama>
  Archivos: <ruta 1>, <ruta 2>…            (rutas explícitas, solo de esta solicitud)
  Mensaje:  .git/PROPUESTA_COMMIT_<ROL>.txt (escrito por quien solicita, §3.1)
  ```
- **El committer**, por cada solicitud y una a la vez: comprueba que está en la rama y que el índice está vacío; revisa `git diff` de esas rutas (que sean de la tarea y del Issue de la rama, y nada de §6.5, `.claude/settings.json` ni secretos); hace `git add <rutas>` y `git commit -F <archivo de propuesta>`, y responde a quien lo pidió **con el hash**. Si algo no cuadra, no commitea y lo dice.
- **Un trabajo está «listo»** cuando su commit está en `git log`: quien lo pidió lo reporta con el hash.
- **Si ninguna sesión tiene `on`** para la rama, rige §3.1 tal cual: cada agente hace `git add` de su grupo, escribe su propuesta y el humano commitea. Antes de añadir, mira `git diff --cached`: si hay archivos de otro, espera a que entre su commit.

## 4. Fuentes de verdad

| Tema | Documento | Regla |
|---|---|---|
| Reglas del juego | `docs/diseno/01_GDD_Diseno_de_Juego.md` | Qué hace cada mecánica |
| Mapa, objetivos, enemigos | `docs/diseno/02_LDD_Diseno_de_Niveles.md` | |
| **Todos los números** | `docs/diseno/03_Balance_y_Economia.md` | **Nunca inventes un valor**; si falta, pregunta |
| **Hechos históricos** | `docs/diseno/05_Biblia_de_Lore.md` | Nunca inventes un dato, nombre o cita |
| Textos para el jugador | `docs/diseno/04_Guion_Narrativo.md` | Se copian por clave |
| Arte | `docs/diseno/07_Biblia_de_Arte.md`, `09_Lista_de_Recursos.md` | |
| Arquitectura | `docs/diseno/11_Arquitectura_Tecnica_TDD.md` | Capas, módulos, invariantes (§9). Sin ids de pueblo, unidad o líder escritos en el código: llegan por datos (`CODING_AGENT` §4.11) |
| Pruebas | `docs/diseno/12_Plan_de_Pruebas_y_QA.md` | IDs `TC-*`, `SIM-*` |
| Plan y sprint actual | `10_Plan_de_Produccion.md`, `docs/sprints/sprint-0X.md` + el Issue | Alcance de la tarea |
| Decisiones abiertas | `docs/diseno/00_INDICE.md` §3 (`DA-xx`) | Si tu tarea depende de una, **pregunta** |
| Flujo de Git | `CONTRIBUTING.md` | Ramas, Conventional Commits, PR |

## 5. Mapa del repositorio

```text
AGENTS.md  CLAUDE.md  README.md  CONTRIBUTING.md  CHANGELOG.md
docs/diseno/            documentos 00–14 (fuente de verdad) y propuestas/ (P-0X)
docs/sprints/           backlog y cierre de cada sprint
docs/agentes/           PLANIFICADOR.md · DESIGN_MASTER.md · CODING_AGENT.md · PROMPTS.md
docs/guias/             guías y scripts para el humano
tools/DomainTests/      dotnet para compilar y probar el Dominio sin Unity
art-source/             .blend (fuente de arte)
.claude/skills/        skills de Claude Code del proyecto: work-issue · work-issue-arte · evaluar-responsabilidad · git-autorizado
TupacAmaru1780/         proyecto Unity (Assets/_Project/…, Assets/Tests/…)
```

## 6. Coordinación entre agentes (comparten la misma carpeta)

1. **Antes de editar**, mira `git status` y `git branch --show-current`. Si hay cambios sin commitear que no son tuyos, **no los pises ni los descartes**: trabaja en otros archivos o avisa al humano.
2. **Una rama por Issue.** No mezcles en una rama el trabajo de otro Issue.
3. Cada rol edita **su zona** (ver su directiva). Si necesitas un cambio en la zona de otro rol, coordínalo con ese rol; si su sesión no está activa y tu Issue lo necesita para cerrarse, hazlo tú según §1 y decláralo en tu reporte.
4. Lo que otro agente debe saber se escribe en los **documentos del repo**, no se deja solo en el chat.
5. **Nunca** se editan a mano `.meta`, `.unity`, `.prefab`, `.mat`, `.controller` ni `ProjectSettings/`: los genera Unity. No se toca `Library/`, `Temp/`, `Logs/`, `UserSettings/` ni la versión de Unity.

## 7. Contenido histórico y representación

El juego trata hechos reales y comunidades que existen hoy. En código, documentos, mensajes de commit y textos:
- Vocabulario de `05_Biblia_de_Lore.md` §9. **Prohibido:** "horda", "salvajes", "masa indígena", "primitivos", "la ola indígena". Preferido: "comuneros", "curacas", "auxiliares indígenas", "ejército rebelde", "fuerzas realistas".
- Líneas rojas: el Cusco no se destruye (invariante I1); no hay animaciones ni estados de "muerte" (la unidad **se retira**); no se quema ninguna iglesia; los auxiliares indígenas se identifican por curacazgo.
- Ningún dato marcado **[B]** llega a la interfaz sin verificar.

## 8. Cuándo detenerte y preguntar (todos los roles)

- La tarea depende de una `DA-xx` abierta o de un número que no está en `03_Balance`.
- Dos documentos se contradicen, o el repo contradice un documento.
- Estás en `develop` o `main`, o haría falta un commit, un push o una acción en GitHub.
- Hay cambios ajenos sin commitear en los archivos que necesitas tocar.
- La tarea es de otro rol y **no** la necesita tu Issue para cerrarse (§1), o pide tocar algo de §6.5.
