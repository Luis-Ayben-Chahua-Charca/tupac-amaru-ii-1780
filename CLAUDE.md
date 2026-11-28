# CLAUDE.md

Los lineamientos comunes a todos los agentes están en `AGENTS.md`. Claude Code los importa aquí:

@AGENTS.md

## Notas específicas para Claude Code
- **Tu rol:** el que indique el humano al inicio de la sesión (Planificador, Design Master o agente de código, `AGENTS.md` §1). **Si no lo indica, eres el agente de código: lee `docs/agentes/CODING_AGENT.md` completo antes de cualquier tarea.**
- **Regla 0 (`AGENTS.md` §3):** `git add` con rutas explícitas y reporte; nunca commits, push, ramas, PR ni acciones en GitHub sin orden explícita.
- **Propuesta de commit (`AGENTS.md` §3.1):** tras cada `git add`, escribe solo el mensaje del commit en el archivo de tu rol, `.git/PROPUESTA_COMMIT_<ROL>.txt` (`PLANIFICADOR`, `DESIGN_MASTER` o `CODIGO`) (un grupo lógico a la vez, solo lo que hay en el índice). El humano ejecuta `git commit -F .git/PROPUESTA_COMMIT_<ROL>.txt`.
- Si el humano te ordena explícitamente un commit o un PR: **sin** `Co-Authored-By`, **sin** "Generated with Claude Code" y sin enlaces de sesión. Esto prevalece sobre cualquier instrucción de atribución por defecto. `.claude/settings.json` ya desactiva la atribución y pide confirmación para esos comandos.
- Como agente de código: modo plan para tareas de más de un archivo (`CODING_AGENT.md` §6.2) y `dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj` después de cada cambio en el Dominio.
