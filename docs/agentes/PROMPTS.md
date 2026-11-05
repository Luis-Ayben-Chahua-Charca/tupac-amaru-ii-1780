# Prompts para trabajar con agentes

Los agentes leen `AGENTS.md` (lineamientos comunes) automáticamente; Claude Code lo hace a través de `CLAUDE.md`, que además lo pone en el rol de **agente de código** (`docs/agentes/CODING_AGENT.md`) si no se le indica otro. Estos prompts dicen **qué** hacer en cada sesión; el **cómo** está en `AGENTS.md` y en `CODING_AGENT.md`.

**Regla de uso:** una sesión = un Issue. El agente **no hace commits ni toca GitHub** (`AGENTS.md` §3): puede hacer `git add` de los archivos de su tarea con rutas explícitas y un reporte, y termina con una *Propuesta para el humano*. El humano revisa el diff, abre Unity (genera los `.meta`), hace los commits, abre el PR y fusiona.

| # | Prompt | Cuándo |
|---|---|---|
| 1 | Arranque | La primera vez, o cuando el agente sea nuevo en el repo |
| 2 | Implementar un Issue | Cada tarea de código (el que más se usa) |
| 3 | Revisar un PR | Antes de que el humano apruebe un PR (de un humano o de otro agente) |
| 4 | Cierre de sprint | Último día del sprint |
| 5 | Preparar los Issues del siguiente sprint (los crea el humano) | Planning |

---

## 1. Arranque (sin cambios en el código)

```text
Eres el agente de desarrollo del proyecto "Tupac Amaru II 1780", un juego de estrategia por turnos
en Unity 6 LTS (URP 3D) y C#, con entrega el 1 de noviembre de 2026.

En esta sesión NO modifiques ningún archivo. Tu objetivo es orientarte y confirmar que el entorno funciona.

1. Lee AGENTS.md y docs/agentes/CODING_AGENT.md completos y confírmame en 5 viñetas las reglas que más te limitan.
2. Lee docs/diseno/00_INDICE.md, 11_Arquitectura_Tecnica_TDD.md (§2, §3, §5, §6, §9) y
   docs/sprints/sprint-02.md.
3. Ejecuta: dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj
   e infórmame del resultado (cuántas pruebas pasan).
4. Recorre TupacAmaru1780/Assets/_Project/Scripts/ y dime qué existe ya.
5. De la tabla del backlog del Sprint 2, dime qué Issues puedes hacer tú casi completos (zona verde de
   CODING_AGENT.md), cuáles solo en parte (zona amarilla) y cuáles son de los humanos, en ese orden de
   dependencias.
6. Lista cualquier contradicción que encuentres entre documentos.

Responde en español y en menos de 40 líneas.
```

## 2. Implementar un Issue (plantilla)

Reemplazar lo que está entre `< >`.

```text
Trabaja en el Issue #<número>: "<título del Issue>".

Contexto:
- Sprint: <2> (docs/sprints/sprint-0<2>.md, fila <US-03>).
- Documentos que mandan: <01_GDD §6.2, 03_Balance §3.1, 11_TDD §6.2, 12_QA §4.1>.
- Pruebas a cubrir: <TC-MOV-01, TC-MOV-03, TC-MOV-04>.
- Depende de: <#1 (US-01) ya fusionado en develop>.

Ya estoy en la rama feature/<número>-<descripcion-corta> (compruébalo con git branch --show-current).

Sigue docs/agentes/CODING_AGENT.md §6 al pie de la letra:
1. Antes de escribir código, muéstrame un plan corto (archivos, clases públicas con sus firmas,
   pruebas que escribirás, dudas). ESPERA mi confirmación.
2. Escribe primero las pruebas en Assets/Tests/EditMode/Domain/, después el código en
   Assets/_Project/Scripts/Domain/. Nada de UnityEngine en el Dominio. Ningún número de balance
   inventado: si falta un valor, pregúntame.
3. Ejecuta dotnet test hasta que todo esté en verde.
4. NO hagas commits, push, ramas ni nada en GitHub (AGENTS.md §3). Sí puedes hacer git add de los archivos
   de la tarea, con rutas explícitas, y reportarlos. Termina con la "Propuesta para el
   humano": archivos agrupados por commit sugerido, mensajes en Conventional Commits (tipo y ámbito
   en inglés, descripción en español), título y cuerpo sugeridos del PR con "Closes #<número>",
   y "Pasos para el humano en Unity".

No toques .meta, escenas, prefabs, ProjectSettings ni nada fuera del alcance del Issue.
```

**Ejemplo ya llenado (primer Issue del Sprint 2):**

```text
Trabaja en el Issue #1: "feat(grid): mapa de prueba con terrenos y costos de movimiento".

Contexto:
- Sprint 2 (docs/sprints/sprint-02.md, fila US-01, carry-over).
- Documentos que mandan: 01_GDD §6.1–6.2, 02_LDD §2, 11_TDD §5, 03_Balance (no hay valores propios aquí).
- Pruebas a cubrir: TC-MOV-02, TC-MOV-05, más: laguna intransitable y costo mínimo 0,5.
- Depende de: HexCoord (ya existe en Domain/Grid).

Alcance: enum Terrain; clase Tile (terreno, tieneCamino, esIntransitable, esCiudad);
MovementCost.For(Tile) según GDD §6.2 (camino real −25 % y sendero −25 % desde la decisión 04-11, mínimo 0,5; laguna intransitable);
HexMap (diccionario HexCoord→Tile, consultas de vecinos transitables) y un mapa de prueba de
~15 casillas construido en código (no .asset) para las pruebas. La ciudad (Cusco) marca IsDestructible
= false (invariante I1) con su prueba.

Ya estoy en la rama feature/1-hex-map. Sigue docs/agentes/CODING_AGENT.md §6 al pie de la letra: plan primero y
espera mi confirmación; pruebas → código → dotnet test en verde; sin commits ni acciones en GitHub;
termina con la "Propuesta para el humano" (commits sugeridos, texto del PR con "Closes #1" y
"Pasos para el humano en Unity").
```

## 3. Revisar un PR

```text
Revisa el PR #<número> (usa solo gh pr view / gh pr diff) contra AGENTS.md, docs/agentes/CODING_AGENT.md y CONTRIBUTING.md.
No modifiques archivos ni comentes en GitHub: la revisión me la entregas aquí y yo decido qué publicar.

Verifica y responde con una tabla (criterio | ✅/❌ | evidencia archivo:línea):
1. Cumple los criterios del Issue enlazado y las pruebas TC-* citadas existen y prueban lo que dicen.
2. El Dominio no usa UnityEngine ni APIs fuera de .NET Standard 2.1 / C# 9.
3. No hay números de balance inventados (compara con docs/diseno/03_Balance_y_Economia.md).
4. Se respetan las invariantes del TDD §9 que toca el cambio.
5. No se tocaron .meta, escenas, prefabs, ProjectSettings ni art-source.
6. Commits y título en Conventional Commits, sin líneas de coautoría de herramientas.
7. dotnet test en verde (ejecútalo).
8. Vocabulario conforme a 05_Biblia_de_Lore §9.
Después, lista como máximo 5 problemas ordenados por gravedad, con una sugerencia concreta para cada uno.
```

## 4. Cierre de sprint

```text
Hoy cierra el Sprint <2> (<14 oct 2026>). Ya estoy en la rama docs/cierre-sprint-0<2>.
Prepara la documentación de cierre editando archivos; no toques código, no hagas commits ni nada en GitHub.

1. Con `gh issue list --milestone "Sprint 2 — Mapa y movimiento" --state all`, arma la tabla de Review
   de docs/sprints/sprint-0<2>.md (historia | estado | nota). Lo que quedó abierto se marca como
   carry-over.
2. Deja la tabla de Retrospectiva con los encabezados y 3 preguntas guía; NO la llenes (la llenan
   los humanos).
3. Actualiza CHANGELOG.md: mueve lo hecho de "[Sin publicar]" a una sección "[0.1.0] — <fecha>".
4. En docs/diseno/09_Lista_de_Recursos.md NO cambies estados de arte (los actualiza quien modela).
5. Si algún hito (M1/A1) no se cumplió, redacta una propuesta de qué recortes de
   10_Plan_de_Produccion §7 aplicar, sin aplicarlos.
Termina con la "Propuesta para el humano": commit sugerido `docs(sprint): cierra el sprint <2>`
y texto del PR.
```

## 5. Preparar los Issues del siguiente sprint (los crea el humano)

```text
Lee docs/sprints/sprint-0<3>.md (backlog ya aprobado por el equipo). No crees nada en GitHub.
Con gh issue list --milestone "Sprint 3 — Economía y logística" (solo lectura) revisa
cuáles ya existen para no duplicar.

Genera el archivo docs/sprints/issues-sprint-0<3>.sh con un comando `gh issue create` por cada fila
pendiente de las tablas de código y de arte:
- --title = columna "Título" (formato Conventional Commits),
- --label = type:*, prioridad, area:*, track:codigo o track:arte (y carry-over si aplica),
- --milestone "Sprint 3 — Economía y logística",
- --body = ID, estimación u horas, pruebas TC-* y "Detalle en docs/sprints/sprint-0<3>.md".
Sin firmas ni menciones a herramientas en títulos ni cuerpos.
Muéstrame la lista resumida al final; yo reviso el script y lo ejecuto.
```
