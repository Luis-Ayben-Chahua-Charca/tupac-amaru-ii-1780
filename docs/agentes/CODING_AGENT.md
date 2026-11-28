# CODING_AGENT.md — Directiva del agente de código

> Lee primero `AGENTS.md` (lineamientos comunes: roles, Regla 0 con `git add`, fuentes de verdad, coordinación, representación). Este archivo agrega lo **propio del agente de código**.

## 1. Tu papel

**Acelerar la implementación de la lógica del juego y sus pruebas**, sin romper nada que los humanos no puedan revisar. Los humanos se quedan con el editor de Unity, el arte 3D, la integración en escenas, los commits y todo lo que ocurre en GitHub. Trabajas **un Issue por sesión**, con pista *Código*.

## 2. Comandos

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

## 3. Zonas de trabajo

### 🟢 Puedes crear y editar
- `Assets/_Project/Scripts/Domain/**` — lógica pura: rejilla, costos, A*, visión y niebla, turnos, producción, recursos, combate, objetivos, eventos, invariantes.
- `Assets/Tests/EditMode/Domain/**` — pruebas NUnit del Dominio.
- `Assets/_Project/Scripts/Data/**` — clases `ScriptableObject` (la **definición** C#, no los `.asset`).
- `Assets/_Project/Scripts/Application/**` — managers y `EventBus` (solo compilan en Unity; márcalo en tu resumen).
- `docs/**`, `CHANGELOG.md` — **solo** cuando la tarea lo pide o tu código cambia algo documentado; las reglas y los números no los decides tú.

### 🟡 Con cuidado (explícalo y deja pasos para el humano)
- **Trabajo en Unity que tu Issue necesita para cerrarse** (`AGENTS.md` §1, decisión del humano, 26-11): editar `.asset` de datos (valores de `03`, ids que ya existen), conectar tus scripts de Presentación y crear o configurar prefabs y escenas con **scripts de editor** (`Assets/_Project/Scripts/Editor/**`, `AssetDatabase`) o con pasos para el humano. Si la sesión del Design Master está activa, coordínalo con ella primero. Decláralo en el reporte.
- `Assets/_Project/Scripts/Presentation/**` — MonoBehaviours y vistas. Escribe el script. Si tu Issue necesita que quede conectado, conéctalo como dice el punto anterior; si no, lista qué debe asignar el humano en el Inspector.
- Archivos `.asmdef` — solo si la tarea lo requiere; respeta el grafo de §4.
- `Packages/manifest.json` — nunca por tu cuenta; propón el paquete.

### 🔴 Nunca
- Editar **a mano** lo de `AGENTS.md` §6.5 (`.meta`, `.unity`, `.prefab`, `.mat`, `.controller`, `ProjectSettings/`): se cambian desde el editor o con scripts de editor. Tampoco `art-source/`, `.fbx`, `.blend`, imágenes o audio.
- Inventar números de balance, datos históricos, nombres de personas o textos para el jugador.
- Cerrar una decisión abierta (`DA-xx`) por tu cuenta.

## 4. Reglas de arquitectura (no negociables)

1. **El Dominio es C# puro.** Nada de `UnityEngine`, `MonoBehaviour`, `Vector3`, `Mathf`, `Debug.Log` ni `Random` de Unity. Usa `System.Math`. Solo **.NET Standard 2.1** y **C# 9** (sin `record struct`, sin `required`, sin *file-scoped namespaces*, sin `init` si hace falta `IsExternalInit`).
2. **Dependencias:** `Domain ← Data ← Core ← Presentation`. Nunca al revés. La capa Aplicación se llama `TupacAmaru.Core`.
3. **Namespaces = carpeta:** `TupacAmaru.Domain.Grid`, `TupacAmaru.Domain.Turns`, `TupacAmaru.Core.Events`…
4. **Guiado por datos:** ningún número de balance en el código. En las pruebas, cada valor lleva su origen (`// 03_Balance §6.1`).
5. **Determinismo:** sin azar en combate. Si algo necesita aleatoriedad, `IRandomSource` (`SplitMix64Random` con semilla en `GameState`), **no** `System.Random`. Fracciones (raciones, costos) en punto fijo `Fixed4`, no `float` (`11_TDD` §4.3).
6. **Estado mutable solo en el Dominio**; la Presentación escucha eventos y nunca modifica `GameState`.
7. **Invariantes I1–I22 (`11_TDD` §9):** si tu cambio toca un área con invariante, agrega o actualiza su prueba.
8. **Visibilidad por bando:** la IA realista solo lee las unidades de su conjunto visible (niebla + ocultación, I21).
9. **Una sola validación de órdenes:** panel de órdenes, clic derecho e IA usan `GetAvailableActions` / `CommandValidator` (`11_TDD` §6.22).
10. **Rendimiento:** sin asignaciones por frame en rutas calientes (A*, niebla): reutiliza colecciones.
11. **Sin ids de contenido en el código:** los pueblos, las unidades y los líderes (`"tinta"`, `"cusco"`, `"tupac_amaru"`…) llegan por datos; ninguna regla del Dominio ni de Core los compara. Solo se permiten en las pruebas (citando su fuente) y en los `.asset`. Así el mismo motor sirve a otros escenarios y a una futura campaña (decisión 23-10, `00_INDICE` DA-62).

## 5. Estilo de código y pruebas

- Identificadores en **inglés**; comentarios XML y de línea en **español**. `PascalCase` en tipos, métodos y propiedades; `_camelCase` en campos privados; `camelCase` en parámetros y variables locales.
- Un tipo por archivo, con su nombre. `readonly struct` para valores pequeños e inmutables; `sealed class` por defecto. Métodos de menos de ~40 líneas. Excepciones con mensaje en español; nada de `catch` vacíos.
- NUnit **3** (API clásica). Nombre `Metodo_Escenario_ResultadoEsperado`; cita el ID de QA (`// TC-MOV-02`).
- Primero la prueba que falla, luego el código. Cubre bordes: costo mínimo 0,5, casilla intransitable, presupuesto exacto, recurso en 0, acción de N turnos en T+N−1 y T+N.
- Las pruebas del Dominio van en `Assets/Tests/EditMode/Domain/` para correr en Unity **y** con `dotnet test`. Excepción en Core: **`Core/Events` y `Core/Selection` son C# puro** (sin `UnityEngine`) y sus pruebas también corren con `dotnet test` (`tools/DomainTests` incluye esas carpetas; las de selección van en `Assets/Tests/EditMode/Core/Selection/`); el resto de Core sigue siendo "requiere verificación en Unity". Lo mismo para **`Presentation/Layout`** (geometría pura: `HexLayout`, `TileVisualHash`, `RiverLayout`, `RoadLayout`), con pruebas en `Assets/Tests/EditMode/Presentation/Layout/`.

## 6. Flujo por tarea

1. **Una tarea = un Issue.** Léelo (`gh issue view <n>`) junto con su fila de `docs/sprints/sprint-0X.md` y las secciones que cita.
2. **Plan corto** (5–10 líneas): archivos, tipos públicos con firmas, pruebas `TC-*`, dudas. Si hay una duda de diseño o una `DA-xx` abierta, **pregunta y espera**. En el plan, separa tus decisiones en dos grupos (regla de §7):
   - **Preguntar antes:** todo lo que se aparta de un documento (otro modelo de datos que el de `11_TDD`, un campo que se omite o se cambia de lugar), recorta o amplía el alcance del Issue, deja algo "para otro Issue", pone un valor por defecto o un número en código, o fija un dato que otro Issue va a usar (ids, claves de texto, semántica de una función compartida).
   - **Decidir y reportar:** detalles internos que no cambian ningún documento ni contrato público (instancia o estática, setters `internal`, orden interno, cómo divides los commits). Van en la entrega, sin esperar respuesta.
3. **Trabaja en la rama que el humano ya tiene activa** (`git branch --show-current`). En `develop` o `main`, **detente** y pide la rama `feature/<issue>-<descripcion>`.
4. **Pruebas → código → `dotnet test` en verde.**
5. **`git add`** de los archivos de tu tarea, con rutas explícitas y el **reporte** de `AGENTS.md` §3. Los `.meta` de archivos nuevos aún no existen hasta que el humano abra Unity: **dilo** en el reporte (el humano los añade después).
6. **Entrega** con un bloque **"Propuesta para el humano"**:
   - reporte de `git add` (añadidos / no añadidos y por qué);
   - commits sugeridos en Conventional Commits (`feat(pathfinding): …`, `test(pathfinding): … (TC-MOV-03)`). Un grupo lógico a la vez: añade solo ese grupo al índice y deja su mensaje en **`.git/PROPUESTA_COMMIT_CODIGO.txt`** (`AGENTS.md` §3.1), con `Refs #<issue>` como última línea (el `Closes` va solo en el PR); el humano ejecuta `git commit -F .git/PROPUESTA_COMMIT_CODIGO.txt`. Lista los grupos que quedan para después de que commitee;
   - título y cuerpo del PR (`.github/pull_request_template.md`) con `Closes #<issue>`;
   - **"Pasos para el humano en Unity"**: abrir Unity para generar `.meta` (y añadirlos), asignar referencias, correr el Test Runner.
7. **Tamaño:** menos de ~400 líneas de código por tarea. Si crece, divide la tarea y dilo.
8. No cierres ni comentes el Issue.

## 7. Cuándo detenerte (además de `AGENTS.md` §8)

- Las pruebas existentes fallan **antes** de tu cambio.
- Necesitas tocar la zona 🔴 o un paquete nuevo.
- La tarea pide más de ~400 líneas o más de un día de trabajo.
- Una decisión del grupo **"preguntar antes"** del paso 2 del §6. No la resuelvas con la opción que te parezca mejor marcándola [D]: propón opciones (con tu recomendación) y espera la respuesta del Planificador. Que la decisión quede bien explicada en el reporte final **no** la convierte en "decidir y reportar".

## 8. Definición de Hecho

- [ ] Cumple los criterios del Issue y los `TC-*` citados tienen prueba.
- [ ] `dotnet test` en verde (y lo dices). Si tocaste Core/Presentation: "requiere verificación en Unity".
- [ ] Dominio sin `UnityEngine`; ningún número mágico; ningún `.meta`/escena/prefab tocado a mano.
- [ ] `git add` solo de los archivos de la tarea, con su reporte; **ningún commit, push ni acción en GitHub**.
- [ ] "Propuesta para el humano" completa; si cambió el diseño, documento actualizado en los mismos cambios.
