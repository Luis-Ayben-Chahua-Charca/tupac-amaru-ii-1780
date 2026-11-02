---
name: evaluar-responsabilidad
description: Evalúa de quién es un Issue del proyecto Tupac Amaru II 1780 (Planificador, Design Master, agente de código o el humano) y propone el nombre de la rama. Úsalo cuando el humano pida "evalúa de quién es el Issue #N", "¿es tuyo o del agente de código?", o quiera saber quién trabaja un Issue y cómo llamar a su rama.
argument-hint: "[número del Issue]"
---

# evaluar-responsabilidad — ¿de quién es el Issue y cómo se llama su rama?

Issue a evaluar: **#$ARGUMENTS**. Si falta el número, pídelo. Responde en **español**, breve y con veredicto primero.

Este skill es **solo lectura**: no edita archivos, no hace `git add`, no crea ramas ni toca GitHub (`AGENTS.md` §3). La evaluación la hace cualquier rol; el veredicto se da **desde la perspectiva de las tres directivas**, no solo la tuya.

## 1. Reunir los datos (solo lectura)

1. `gh issue view <n> --json number,title,body,labels,milestone,state`.
2. La fila del Issue en `docs/sprints/sprint-0X.md` (busca el ID de historia o de recurso: **el número del Issue no es el de la historia**, p. ej. #5 = US-05, #22 = ANI-H01/H02). Anota su columna de tipo (Dominio / Presentación / Data / arte…) y la tabla *Trabajo con agente de código* (🟢 / 🟡 / 🔴).
3. `AGENTS.md` §1 y las zonas de `docs/agentes/PLANIFICADOR.md`, `DESIGN_MASTER.md` y `CODING_AGENT.md`.
4. `git branch --list` y `git log --all --format=%D` para ver los nombres de rama ya usados.

## 2. Criterios de decisión (en este orden)

| Señal | Apunta a |
|---|---|
| Etiqueta `track:arte`, `type:art`, prefijo `art(...)` en el título, IDs `ART-*`, `ANI-*`, `A-0x` | **Design Master** |
| Etiqueta `track:codigo`, título `feat/fix/test/refactor(domain|core|data|movement…)`, lógica C#, Dominio, Data, Core, scripts de Presentación | **Agente de código** |
| Documentos `00–12`, reglas y números, `P-0X`, `DA-xx`, sprints, redacción de Issues, textos de diseño | **Planificador** |
| Escena, prefab, `.asset`, `.mat`, `.controller`, conexión de referencias en Unity, ProjectSettings | **Humano** (en Unity); el rol que escribe el script solo lo prepara |
| Mezcla de varias | **Partir el Issue**: dar el reparto parte por parte |

Reglas adicionales:
- **Decidir una regla, un número o una `DA-xx` nunca es del Design Master ni del agente de código:** es del Planificador con el humano.
- **Editar `.unity`, `.prefab`, `.mat`, `.meta`, `.controller` a mano no lo hace ningún agente** (`AGENTS.md` §6.5): lo hace el humano en Unity.
- Si el título y las etiquetas se contradicen, o el sprint dice una cosa y la directiva otra, **dilo** y no resuelvas por tu cuenta (`AGENTS.md` §8).
- Si el Issue es del rol de otro, **no empieces**: entrega la propuesta para quien corresponde.

## 3. Proponer el nombre de la rama

Base: `CONTRIBUTING.md` §2. Minúsculas, guiones, **sin tildes ni ñ**, con el número del Issue, forma `<prefijo>/<n>-<descripcion-corta>`, ≤ 4 palabras en la descripción.

| Tipo de trabajo | Prefijo |
|---|---|
| Funcionalidad (código, editor, Data) | `feature/` |
| Corrección de un bug | `fix/` |
| Solo documentación | `docs/` (sin número si no hay Issue) |
| Configuración o mantenimiento | `chore/` |
| Arte y animación | `art/` (convención usada por la pista de arte, p. ej. `art/21-comunero-model`, `art/22-anim-idle-walk`; **no figura aún en `CONTRIBUTING.md` §2**: avísalo para que el Planificador la registre) |
| Urgente sobre `main` | `hotfix/` |

Si el sprint trae una columna "Rama sugerida", **úsala tal cual**. Comprueba que no exista ya (`git branch --list`) y que la descripción sea la del Issue, no la de la historia.

Si el Issue se reparte entre roles, propón **una rama por Issue** (regla de `AGENTS.md` §6.2): no se mezclan trabajos de Issues distintos, aunque el reparto interno sea entre roles.

## 4. Formato de respuesta

```text
Veredicto:   <Rol responsable> (o "Mixto: …")
Issue:       #N · <título> · <sprint> · <etiquetas>
Por qué:     <2–4 viñetas con las señales de §2 que decidieron>
Reparto:     <solo si es mixto: tabla parte → rol → cómo se prueba>
Lo que sí me toca (si no es mío): <entradas que el Issue deja a mi rol>
Rama propuesta:  <prefijo>/<n>-<descripcion>
Aviso:       <contradicciones o convenciones sin documentar, si las hay>
Siguiente paso: <quién debe actuar y con qué: ficha, mensaje para el Planificador, work-issue…>
```

Cierra ofreciendo el paso siguiente (redactar el mensaje para el rol que corresponde, o preparar la ficha técnica con `work-issue`). **No entregues comandos de git** salvo que el humano los pida; si los pide, un comando por bloque y recordando que solo él los ejecuta.
