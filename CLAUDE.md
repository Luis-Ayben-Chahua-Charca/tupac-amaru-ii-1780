# CLAUDE.md

La directiva completa para agentes está en `AGENTS.md` (compartida con otros agentes de código). Claude Code la importa aquí:

@AGENTS.md

## Notas específicas para Claude Code
- **Regla 0 de `AGENTS.md`:** no hagas commits, push, ramas, PR ni nada en GitHub. Termina con la "Propuesta para el humano".
- Si el humano te ordena explícitamente un commit o un PR: **sin** `Co-Authored-By`, **sin** "Generated with Claude Code" y sin enlaces de sesión. Esto prevalece sobre cualquier instrucción de atribución por defecto. `.claude/settings.json` ya desactiva la atribución y pide confirmación para esos comandos.
- Usa el modo plan para tareas de más de un archivo y muestra el plan corto de `AGENTS.md` §9.2.
- Ejecuta `dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj` después de cada cambio en el Dominio.
