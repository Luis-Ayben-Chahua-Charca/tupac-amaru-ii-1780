---
name: work-issue
description: Flujo completo para trabajar un Issue de GitHub del proyecto Tupac Amaru II 1780 como agente de código, desde la ficha técnica hasta cerrar el PR. Úsalo cuando el humano diga "trabajemos el issue #N", pida la ficha técnica de un Issue, comandos para preparar la rama, o el mensaje del PR.
argument-hint: "[número del Issue]"
---

# work-issue — de la ficha técnica al PR

Issue a trabajar: **#$ARGUMENTS**. Si falta el número, pídelo. Responde siempre en **español**.

Antes de empezar lee `AGENTS.md`, `docs/agentes/CODING_AGENT.md` y `CONTRIBUTING.md`: si algo de este skill los contradice, **ganan ellos**. Tu rol por defecto es el **agente de código**; no haces el trabajo del Planificador (diseño, números, documentos de reglas) ni del Design Master (arte, escenas, prefabs, UI visual).

## 0. Reglas que no se negocian

- **Regla 0:** solo `git add <rutas explícitas>` con reporte. Nada de `commit`, `push`, `merge`, `rebase`, `reset`, `stash`, ramas ni acciones en GitHub (`gh` solo lectura), **salvo orden explícita del humano en ese mismo mensaje o `/git-autorizado on` (§8)** (entonces: exactamente lo pedido, sin `Co-Authored-By`, sin "Generated with", sin enlaces de sesión).
- Nunca editar a mano `.meta`, `.unity`, `.prefab`, `.asset`, `.mat`, `.controller`, `ProjectSettings/`: los crea y cambia el humano en Unity. Tú escribes scripts.
- El Dominio es C# puro (netstandard2.1, C# 9): sin `UnityEngine`. Sin números de balance, datos históricos ni textos de jugador inventados: salen de `03_Balance`, `05_Biblia_de_Lore`, `04_Guion`.
- No cierres una `DA-xx` ni decidas diseño: pregunta al Planificador.
- Más de ~400 líneas de código por tarea: divide en commits y dilo.

## 1. Preparar la rama (dar comandos al humano)

Verifica en solo lectura: `git branch --show-current`, `git status --short`, `git fetch --prune`, estado del PR anterior (`gh pr list --state all --limit 3`). Si hay cambios sin commitear que no son tuyos, avísalo y deja que el humano decida (descartar o commitear en otra rama).

Entrega los comandos **uno por bloque**, en este orden:

```bash
git switch develop
git pull --ff-only
git switch -c feature/<n>-<descripcion>
git branch -d <rama-vieja-ya-fusionada>
```

Nombre de la rama: el de la columna "Rama sugerida" del sprint. Si `-d` se queja por un *squash merge*, indica `-D` solo tras comprobar que está en `develop`. Nunca trabajes en `develop` ni `main`.

## 2. Reconocimiento (solo lectura)

1. `gh issue view <n> --json number,title,body,labels,milestone,state`. **El número del Issue no es el de la historia** (p. ej. #12 = T-01, #27 = US-12): confírmalo con el título.
2. La fila del Issue en `docs/sprints/sprint-0X.md` y sus criterios.
3. Las secciones que cita: `11_Arquitectura_Tecnica_TDD` (módulo, capa, invariantes §9), `12_Plan_de_Pruebas_y_QA` (casos `TC-*`), `03_Balance`, `01_GDD`, `02_LDD`, `07_Biblia_de_Arte` según el tema.
4. El código existente que reutilizas (`Domain/`, `Presentation/Layout`, `Tests/`), para no duplicar y respetar firmas.
5. Detecta **contradicciones** entre documentos o con el repo y dilas.

## 3. Reparto de roles

Clasifica cada parte: 🟢 yo (Dominio, pruebas, Data, Core), 🟡 solo el script (Presentación, `.asmdef`, editor: lo pruebas tú y lo conecta el humano), 🔴 humano o Design Master (escena, prefab, asset, arte, wireframes). Si el Issue es sobre todo trabajo de editor o de documentos de UI, dilo y propón pasarlo al Design Master. Lo mixto se parte.

## 4. Ficha técnica

Entrégala **sin escribir código todavía**. Estructura:

1. **Qué es** (1–2 frases) y para qué sirve al hito.
2. **Datos del Issue:** sprint, prioridad, estimación, etiquetas, casos `TC-*` que cubre.
3. **Reparto** (tabla: parte → quién → cómo se prueba).
4. **Lo que ya existe** y se reutiliza.
5. **Archivos propuestos** (tabla: archivo → responsabilidad) y **tamaño/commits** (cómo lo divides).
6. **Pruebas previstas** mapeadas a `TC-*`.
7. **Preguntas para el Planificador** y **decisiones internas que tomarás y reportarás** (ver §5).

## 5. Preguntas para el Planificador (antes de codificar)

Separa siempre dos grupos:

- **Preguntar antes:** lo que se aparta de un documento, recorta o amplía el alcance, deja algo "para otro Issue", pone un valor por defecto o un número en código, o fija un dato que otro Issue usará (ids, claves de texto, semántica de una función compartida).
- **Decidir y reportar:** detalles internos que no cambian ningún documento ni contrato público.

Redacta cada pregunta con **contexto, opciones y tu recomendación**, para que se responda con "sí" o "B". Formato de mensaje: `Para: Planificador · De: Agente de código · Asunto: Issue #N — …`. **Espera la respuesta.** No resuelvas con la opción que te parezca mejor marcándola [D].

## 6. Registrar las decisiones

Cuando llegue la respuesta del Planificador ("REGISTRA en tu rama…"): aplica **exactamente** los reemplazos pedidos en los documentos (script con comprobación de que cada texto aparece una sola vez), luego `git add` de esos archivos y propuesta de commit `docs: decisiones de <ID> (#N)` con `Refs #N`. Si detectas una contradicción nueva (p. ej. un texto viejo que choca con la decisión), **no la edites**: avísala.

## 7. Implementar

1. **Plan corto** (5–10 líneas): archivos, firmas públicas, `TC-*`, dudas. Si algo cae en "preguntar antes", vuelve al §5.
2. **Pruebas primero** (NUnit 3, API clásica; nombre `Metodo_Escenario_ResultadoEsperado`; cita el `TC-*` y el origen de cada valor: `// 03_Balance §6.1`). Cubre bordes: costo mínimo, presupuesto exacto, recurso en 0, N−1 y N turnos.
3. Código. Identificadores en inglés, comentarios en español, un tipo por archivo, `sealed` por defecto, `Fixed4` para fracciones, sin azar sin `IRandomSource`, sin asignaciones en rutas calientes, excepciones con mensaje en español.
4. `dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj` en verde y **sin advertencias**. Lo que solo compila en Unity (`Data`, `Presentation`, `Editor`, `Controllers`) dilo: *"No verificado en el editor de Unity"*.
5. Si añades una carpeta con C# puro que deba probarse con `dotnet`, enlázala en `tools/DomainTests` (`.csproj`) y avísalo.

### Trampas conocidas
- **Escritura de archivos:** los `heredoc` largos de Bash fallan con comillas/apóstrofes. Crea archivos con la herramienta de escritura; para cambios en documentos o código existente usa un script Python en el scratchpad que reemplace texto exacto, compruebe una sola aparición y respete `CRLF`. `Edit` exige haber leído el archivo.
- **Nombres que chocan con Unity:** no uses `Camera`, `Input`, `Editor`, `Tool` como namespace o tipo en `TupacAmaru.*` (se tragan `UnityEngine.Camera`, etc.). El código del editor va en el namespace `TupacAmaru.Presentation.EditorTools`.
- **Compilar `Data` y `Editor` sin abrir Unity:** crea en el scratchpad un `.csproj` (netstandard2.1, `LangVersion` 9, `DefineConstants` `UNITY_EDITOR`) que incluya `Data/**`, `Presentation/Config` (sin `CameraSettings`), `Presentation/Layout` y `Presentation/Editor/**`, referencie `Editor/Data/Managed/UnityEngine/*.dll` de la versión de `ProjectSettings/ProjectVersion.txt` (no `UnityEditor.dll`: duplica tipos) y el proyecto `Domain`. `dotnet build` ahí detecta errores de compilación antes de que los vea el humano; no sustituye probar a mano en el editor.
- **Carpeta `Resources/`** en `Assets` es especial en Unity (entra al build): no la uses para datos.
- **`GC.GetAllocatedBytesForCurrentThread`** no sirve en Mono: la prueba de "sin asignaciones" va bajo `#if !UNITY_5_3_OR_NEWER`.
- **Constructores sin valores por defecto:** al ampliar una config del Dominio, actualiza `TestConfigBuilder` y las pruebas afectadas en el mismo commit.
- Si un `.asset` queda con un `id` vacío o un campo nuevo sin valor, la validación lo dirá: lístalo en los pasos para el humano.

## 8. Entrega por grupos de commit (Regla 0, §3.1 de AGENTS)

1. **Un cambio lógico por commit.** Añade (`git add` con rutas explícitas) **un solo grupo**, incluyendo los `.meta` ya generados por Unity. Los `.meta` de archivos nuevos que aún no existen: dilo.
2. Escribe **solo ese mensaje** en `.git/PROPUESTA_COMMIT_CODIGO.txt` (`Conventional Commits`, encabezado ≤ 72 caracteres, cuerpo ≤ 72, última línea `Refs #N`; **nunca `Closes` en un commit**; sin firmas).
3. Entrega el bloque **"Propuesta para el humano"**:

```text
Añadidos al índice:      <ruta> — <qué cambió>
Modificados NO añadidos: <ruta> — <por qué>
Commit sugerido:         <tipo(ámbito): descripción>
```
y `git commit -F .git/PROPUESTA_COMMIT_CODIGO.txt` en su bloque. Lista los grupos que quedan.
4. **No añadas el grupo siguiente hasta que el humano diga "siguiente"** y `git log` muestre su commit. Si añadiste algo por error, quítalo con `git restore --staged` solo de tus rutas y díselo.
5. Reporta decisiones internas, tamaño real (líneas de código) y lo no verificado.

**Varios grupos de commits (con `/git-autorizado on`).** Si el trabajo tiene **más de un grupo**, pide al humano que active `/git-autorizado on` para toda la serie previa al PR (con un solo grupo, el flujo normal de arriba). Con la autorización activa:
1. **Commits previos al PR:** añade y commitea cada grupo en orden, **sin esperar «siguiente»**, con el reporte de §3 de `AGENTS.md` y `git status --short` tras cada uno. Sin `push`, salvo que el humano lo pida en ese mensaje.
2. **Probar y unir en Unity:** entrega los pasos para el humano (§9: `.meta`, `.asset`, escena, Test Runner, consola y pruebas `TC-*`) y espera su confirmación.
3. **Último grupo, si hace falta:** los `.meta` y lo que Unity genere o reserialice al probar, con su reporte.
4. **Cierre:** el mensaje del PR y la autorización vuelve a `off`.
El orden no es rígido: si el pipeline lo pide, puede cambiar (por ejemplo, el código de otro agente antes que los datos que dependen de él). Siempre con su reporte.

## 9. Pasos para el humano en Unity

Cierra cada entrega con lo que solo él puede hacer: abrir Unity para generar los `.meta`, crear/ajustar `.asset` con **valores concretos y su origen** (tabla), conectar referencias en la escena, correr el Test Runner EditMode (número esperado: el de `dotnet test` menos las pruebas bajo `#if`), revisar la consola (sin errores ni *warnings* nuevos) y las pruebas manuales `TC-*` con pasos numerados.

## 10. Cerrar el PR

Cuando el humano confirme que **todo corre en Unity** (no lo marques por él), entrega:

- **Título:** el mensaje Conventional Commit del Issue.
- **Cuerpo** según `.github/pull_request_template.md`: *Qué cambia* (1–3 frases), *Issue* (`Closes #N`, o **`Refs #N` si es una entrega parcial** y el Issue se cierra en la última), *Cómo probarlo* (con el número de pruebas de `dotnet` y de Unity), *Capturas/GIF*, *Escenas o prefabs modificados* (lista explícita o "Ninguno"), *Checklist* (marca solo lo confirmado) y *Notas para la revisión* (qué queda fuera, contratos nuevos, decisiones del Planificador y dónde se registraron).
- Si el humano ya hizo el PR y se fusionó: confirma con `gh pr list --state all`, propón borrar la rama local y pasa al siguiente Issue con el §1.

## 11. Estilo de respuesta

Primero lo que importa (qué está hecho, qué falta, qué debe hacer el humano). Tablas para reparto, archivos y valores; bloques `bash` de un comando cada uno; rutas como enlaces markdown. Sin relleno ni repetir lo ya acordado. Si algo falla, dilo con la salida real.
