# Changelog

Todos los cambios notables del proyecto se registran aquí.
Formato basado en [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/); versionado según [SemVer](https://semver.org/lang/es/) y el plan de hitos (`docs/diseno/10_Plan_de_Produccion.md` §2).

## [Sin publicar] — Sprint 2 (26 set – 8 oct 2026)

### Por hacer
- Rejilla hexagonal 3D, cámara RTS, movimiento con A*, niebla de guerra, turnos, `ActionQueue`, recursos y HUD básico (M1 → `v0.1.0`).
- Arte: prueba vertical (textura-paleta, malla base con rig, comunero animado, kit de terreno v0) (A1).

## [0.0.1] — 2026-09-25 — Sprint 1: Fundamentos (M0)

### Agregado
- Conjunto de documentación de diseño v1.1 (`docs/diseno/00` a `12`).
- Repositorio con `README.md`, `CONTRIBUTING.md` (Conventional Commits), `.gitignore`, `.gitattributes` (Git LFS + UnityYAMLMerge) y plantillas de Issues/PR.
- Proyecto Unity 6 LTS (plantilla Universal 3D) en `TupacAmaru1780/`, con carpetas y *assembly definitions* por capa; carpeta `art-source/` para los `.blend`.
- `HexCoord` (coordenadas axiales, distancia y vecinos) con pruebas EditMode en `Tests/EditMode/Domain/`.
- `tools/DomainTests` y CI `domain-tests`: pruebas del Dominio con `dotnet test`, sin Unity.
- `AGENTS.md`, `CLAUDE.md` y `docs/agentes/PROMPTS.md` para trabajar con agentes de código.

### Cambiado
- Plan de producción v1.2: Sprint 1 extendido al 25 set; Sprints 2–4 de 12–13 días; entrega el 1 nov; pista de arte 3D con hitos A1–A3; GitHub Projects con un milestone por sprint.
- Dirección de arte: de 2D plano a **3D low-poly** (Biblia de Arte v2.0, Lista de Recursos v2.0).
