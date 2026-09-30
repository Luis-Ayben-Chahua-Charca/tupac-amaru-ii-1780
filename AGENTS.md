# AGENTS.md — Directiva para agentes de código

> Este archivo lo leen los agentes de IA (Claude Code, Codex, Copilot coding agent, Cursor, etc.) antes de trabajar en el repositorio. Los humanos también pueden leerlo: resume cómo se trabaja aquí.
> Si algo de este archivo contradice a `CONTRIBUTING.md` o a `docs/diseno/`, **gana la documentación**. Detente y avisa de la contradicción.

---

## 1. El proyecto en 30 segundos

**Tupac Amaru II 1780 — *El camino al Cusco*.** Juego serio de estrategia por turnos en Unity 6 LTS (URP 3D, low-poly) y C#. Proyecto final de curso universitario (UNSA), equipo de 2 personas, **entrega el 30 de noviembre de 2026** (5 sprints; ver `docs/diseno/10_Plan_de_Produccion.md`). Mapa hexagonal de **~450 casillas** por capas (corredor Tinta–Cusco, a escala libre), **calendario de 60 turnos en 3 fases** con eventos, logística (raciones, abandono, trabajo en bucle, arrieros, caballos), líderes con auras y **3 finales**. Diseño v2: `docs/diseno/` 01–12 (historia de las decisiones en `docs/diseno/propuestas/`). Público: escolares de secundaria.

Tu papel: **acelerar la implementación de la lógica del juego y sus pruebas**, sin romper nada que los humanos no puedan revisar. Los humanos se quedan con el editor de Unity, el arte 3D, la integración en escenas, **todo el control de versiones y todo lo que ocurre en GitHub**.

> ### ⛔ Regla 0 — Git y GitHub son de los humanos
> 1. **No ejecutes operaciones de Git que cambien el historial o el remoto**: `git commit`, `git push`, `git merge`, `git rebase`, `git tag`, `git reset`, `git stash`, `git checkout -b`/`git switch -c`, borrar ramas. Puedes usar comandos de **solo lectura** (`git status`, `git diff`, `git log`, `git show`, `git branch --list`) para orientarte.
> 2. **No actúes sobre GitHub**: nada de crear, editar, comentar o cerrar Issues, PR, milestones, etiquetas, releases ni el Project (`gh` solo en modo lectura: `gh issue view`, `gh issue list`, `gh pr view`, `gh pr diff`).
> 3. Tu trabajo termina con **cambios en el árbol de trabajo** y una **propuesta** para el humano: lista de archivos, mensajes de commit sugeridos en Conventional Commits y, si aplica, texto sugerido para el PR. El humano revisa, hace los commits y abre el PR.
> 4. Tus mecanismos internos de guardado o *checkpoints* sobre los archivos que editas están bien; no son commits del proyecto.
> 5. **Excepción:** solo si el humano te lo ordena de forma **explícita** en ese mismo mensaje (p. ej. *"haz tú el commit"*, *"abre tú el PR"*), puedes hacerlo, limitado exactamente a lo pedido. En ese caso **no te atribuyas autoría ni coautoría**: sin líneas `Co-Authored-By:`, sin `Generated with …`, sin enlaces a sesiones, sin firmas ni emojis de herramienta en commits, PR, Issues o comentarios. El autor es el humano con su configuración de Git.

## 2. Fuentes de verdad (léelas antes de escribir código)

| Tema | Documento | Regla |
|---|---|---|
| Reglas del juego | `docs/diseno/01_GDD_Diseno_de_Juego.md` | Qué hace cada mecánica |
| Mapa, objetivos, enemigos | `docs/diseno/02_LDD_Diseno_de_Niveles.md` | |
| **Todos los números** | `docs/diseno/03_Balance_y_Economia.md` | **Nunca inventes un valor.** Si falta, pregunta |
| **Hechos históricos** | `docs/diseno/05_Biblia_de_Lore.md` | Nunca inventes un dato, nombre o cita |
| Textos que ve el jugador | `docs/diseno/04_Guion_Narrativo.md` | Se copian por clave, no se redactan |
| Arquitectura | `docs/diseno/11_Arquitectura_Tecnica_TDD.md` | Capas, módulos, invariantes (§9) |
| Pruebas | `docs/diseno/12_Plan_de_Pruebas_y_QA.md` | IDs `TC-*`, `SIM-*`, criterios §3 |
| Sprint actual | `docs/sprints/sprint-0X.md` + el Issue de GitHub | Alcance de tu tarea |
| Decisiones abiertas | `docs/diseno/00_INDICE.md` §3 (`DA-xx`) | Si tu tarea depende de una DA abierta, **pregunta** |
| Flujo de Git | `CONTRIBUTING.md` | Ramas, Conventional Commits, PR (**los ejecuta el humano**, ver Regla 0) |

## 3. Mapa del repositorio

```text
AGENTS.md  CLAUDE.md  README.md  CONTRIBUTING.md  CHANGELOG.md
docs/diseno/            documentos 00–12 (fuente de verdad)
docs/sprints/           backlog y cierre de cada sprint
docs/agentes/           prompts para trabajar con agentes
tools/DomainTests/      proyectos dotnet para compilar y probar el Dominio sin Unity
art-source/             archivos .blend (NO tocar)
TupacAmaru1780/         proyecto Unity
  Assets/_Project/Scripts/Domain/        C# puro — asmdef TupacAmaru.Domain (noEngineReferences)
  Assets/_Project/Scripts/Data/          ScriptableObjects — TupacAmaru.Data
  Assets/_Project/Scripts/Application/   managers, EventBus — TupacAmaru.Core
  Assets/_Project/Scripts/Presentation/  MonoBehaviours, vistas, UI — TupacAmaru.Presentation
  Assets/Tests/EditMode/Domain/          pruebas del Dominio (corren en Unity Y con dotnet)
  Assets/Tests/EditMode/                 pruebas que necesitan Unity (Data/Core)
  Assets/Tests/PlayMode/                 integración
```

## 4. Comandos

```bash
# Compilar el Dominio como netstandard2.1 (misma API que Unity) y correr sus pruebas
dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj

# (Solo en la PC del equipo, con Unity instalado) todas las pruebas EditMode en modo batch.
# Windows, Git Bash; reemplazar <version> por la de ProjectSettings/ProjectVersion.txt
"/c/Program Files/Unity/Hub/Editor/<version>/Editor/Unity.exe" -batchmode -nographics \
  -projectPath TupacAmaru1780 -runTests -testPlatform EditMode \
  -testResults TupacAmaru1780/TestResults-EditMode.xml -logFile -
```

`dotnet test` **debe pasar** antes de entregar cualquier cambio que toque el Dominio. Si no tienes Unity, dilo en tu resumen: *"No verificado en el editor de Unity"*.

## 5. Zonas de trabajo

### 🟢 Puedes crear y editar
- `Assets/_Project/Scripts/Domain/**` — lógica pura: rejilla, costos, A*, niebla, turnos (estado), `ActionQueue`, recursos, combate, objetivos, eventos, invariantes.
- `Assets/Tests/EditMode/Domain/**` — pruebas NUnit del Dominio.
- `Assets/_Project/Scripts/Data/**` — clases `ScriptableObject` (la **definición** C#, no los `.asset`).
- `Assets/_Project/Scripts/Application/**` — managers y `EventBus` (solo compilan en Unity; márcalo en tu resumen).
- `docs/**`, `CHANGELOG.md` — **solo** cuando la tarea lo pide o cuando tu código cambia algo documentado.

### 🟡 Con cuidado (explícalo en tu resumen y deja pasos para el humano)
- `Assets/_Project/Scripts/Presentation/**` — MonoBehaviours y vistas. Escribe el script; **no** lo conectes a escenas. Lista en tu resumen qué debe asignar el humano en el Inspector.
- Archivos `.asmdef` — solo si la tarea lo requiere; respeta el grafo de dependencias de §6.
- `Packages/manifest.json` — nunca por tu cuenta; propón el paquete en tu resumen.

### 🔴 Nunca
- Crear, editar o borrar **`.meta`**, **`.unity`**, **`.prefab`**, **`.asset`**, **`.mat`**, **`.controller`** ni nada en `ProjectSettings/`. Unity genera los `.meta`: el humano abre el proyecto y los incluye en su commit.
- Tocar `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `art-source/`, `.fbx`, `.blend`, imágenes o audio.
- Cambiar la versión de Unity (`ProjectVersion.txt`) ni "actualizar" el proyecto.
- Cualquier operación de Git que escriba (commit, push, merge, rebase, tag, crear o borrar ramas) o cualquier acción en GitHub, salvo orden explícita (Regla 0). Aun con orden explícita: nunca `push --force`, nunca a `main`, nunca fusionar PR.
- Inventar números de balance, datos históricos, nombres de personas o textos para el jugador.
- Cerrar una decisión abierta (`DA-xx`) por tu cuenta.

## 6. Reglas de arquitectura (no negociables)

1. **El Dominio es C# puro.** Nada de `UnityEngine`, `MonoBehaviour`, `Vector3`, `Mathf`, `Debug.Log` ni `Random` de Unity. Usa `System.Math`. Solo APIs de **.NET Standard 2.1** y **C# 9** (sin `record struct`, sin `required`, sin *file-scoped namespaces*, sin `init` si hace falta `IsExternalInit`).
2. **Dependencias:** `Domain ← Data ← Core ← Presentation`. Nunca al revés. La capa Aplicación se llama `TupacAmaru.Core` (evita choque con `UnityEngine.Application`).
3. **Namespaces = carpeta:** `TupacAmaru.Domain.Grid`, `TupacAmaru.Domain.Turns`, `TupacAmaru.Core.Events`…
4. **Guiado por datos:** ningún número de balance en el código. El Dominio recibe los valores por parámetros o por estructuras de configuración; en las pruebas, cada valor lleva un comentario con su origen (`// 03_Balance §5.1`).
5. **Determinismo:** sin azar en combate. Si algo necesita aleatoriedad, usa `IRandomSource` (`SplitMix64Random` con semilla en `GameState`), **no** `System.Random`. Cantidades fraccionarias (raciones, costos) en punto fijo `Fixed4` (cuartos), no `float` (`11_TDD` §4.3).
6. **Estado mutable solo en el Dominio**; la Presentación escucha eventos y nunca modifica `GameState`.
7. **Invariantes I1–I22 (TDD §9):** si tu cambio toca un área con invariante, agrega o actualiza una prueba que la verifique.
8. **Visibilidad por bando:** la IA realista solo lee las unidades de su conjunto visible (niebla + ocultación, invariante I21); nunca consulta `GameState` completo para decidir.
9. **Una sola validación de órdenes:** panel de órdenes, clic derecho e IA usan `GetAvailableActions` / `CommandValidator` (`11_TDD` §6.22).
10. **Rendimiento:** sin asignaciones por frame en rutas calientes (A*, niebla): reutiliza colecciones.

## 7. Estilo de código

- Identificadores en **inglés**; comentarios XML y de línea en **español**.
- `PascalCase` para tipos, métodos y propiedades; `_camelCase` para campos privados; `camelCase` para parámetros y variables locales.
- Un tipo por archivo; el archivo se llama como el tipo.
- `readonly struct` para valores pequeños e inmutables (como `HexCoord`); `sealed class` por defecto.
- Métodos cortos. Si una función pasa de ~40 líneas, divídela.
- Excepciones con mensaje en español para argumentos inválidos; nada de `catch` vacíos.

## 8. Pruebas

- NUnit **3** (API clásica: `Assert.AreEqual`, `Assert.That`, `[TestCase]`), la que usa Unity.
- Nombre: `Metodo_Escenario_ResultadoEsperado`.
- Cita el ID del plan de QA cuando exista: `// TC-MOV-02` o en el nombre del caso.
- Primero la prueba que falla, luego el código. Cubre los bordes: costo mínimo 0,5, casilla intransitable, presupuesto exacto, recurso en 0, acción de N turnos en T+N−1 y T+N.
- Las pruebas del Dominio van en `Assets/Tests/EditMode/Domain/` para que corran en Unity **y** con `dotnet test`.

## 9. Flujo de trabajo por tarea

1. **Una tarea = un Issue de GitHub.** Léelo (`gh issue view <n>`, solo lectura) junto con la fila de `docs/sprints/sprint-0X.md` y las secciones de los documentos que cita.
2. **Plan corto** (5–10 líneas) antes de escribir: archivos a crear o modificar, pruebas `TC-*` que cubrirás, dudas. Si hay una duda de diseño o una `DA-xx` abierta, **pregunta y espera**.
3. **Trabaja en la rama que el humano ya tiene activa** (compruébalo con `git branch --show-current`). Si estás en `develop` o `main`, **detente y pide** que el humano cree la rama `feature/<issue>-<descripcion>`.
4. **Pruebas → código → `dotnet test` en verde.**
5. **Entrega** (no hagas commits): termina con un bloque **"Propuesta para el humano"** con:
   - archivos creados/modificados, agrupados por commit sugerido;
   - mensajes de commit en Conventional Commits (`CONTRIBUTING.md` §3), p. ej. `feat(pathfinding): agrega A* con costo variable` · `test(pathfinding): cubre casillas intransitables (TC-MOV-03)`;
   - título y cuerpo sugeridos para el PR según `.github/pull_request_template.md`, con `Closes #<issue>`;
   - **"Pasos para el humano en Unity"**: abrir Unity para generar `.meta`, asignar referencias, correr el Test Runner.
6. **Tamaño:** menos de ~400 líneas de código por tarea. Si crece, divide la tarea y dilo.
7. No cierres ni comentes el Issue; lo gestiona el humano.

## 10. Contenido histórico y representación

El juego trata hechos reales y comunidades que existen hoy. En código, comentarios, mensajes de commit sugeridos y textos:
- Usa el vocabulario de `05_Biblia_de_Lore.md` §9. **Prohibido:** "horda", "salvajes", "masa indígena", "primitivos", "la ola indígena". Preferido: "comuneros", "curacas", "auxiliares indígenas", "ejército rebelde", "fuerzas realistas".
- Líneas rojas del diseño: el Cusco no se destruye (invariante I1), no hay animaciones ni estados de "muerte" (la unidad **se retira**), no se quema ninguna iglesia, los auxiliares indígenas se identifican por curacazgo.
- Ningún dato marcado **[B]** llega a la interfaz sin verificar.

## 11. Cuándo detenerte y preguntar

- La tarea depende de una `DA-xx` abierta o de un número que no está en `03_Balance`.
- Dos documentos se contradicen, o el código existente contradice un documento.
- Necesitas tocar algo de la zona 🔴 o un paquete nuevo.
- Estás en `develop` o `main`, o crees que haría falta un commit, un push o una acción en GitHub.
- Las pruebas existentes fallan **antes** de tu cambio.
- La tarea pide más de ~400 líneas o más de un día de trabajo.

## 12. Definición de Hecho para el agente

- [ ] Cumple los criterios del Issue y los `TC-*` citados tienen prueba.
- [ ] `dotnet test` en verde (y lo dices en tu resumen). Si tocaste Core/Presentation: "requiere verificación en Unity".
- [ ] Dominio sin `UnityEngine`; ningún número mágico; ningún `.meta`/escena/prefab tocado.
- [ ] **Ningún commit, push ni acción en GitHub** (salvo orden explícita, y entonces sin coautoría ni firmas).
- [ ] "Propuesta para el humano" con commits sugeridos en Conventional Commits, texto de PR y "Pasos para el humano en Unity"; si cambió el diseño, documento actualizado en los mismos cambios.
