# Tupac Amaru II 1780 — *El camino al Cusco*

> Juego serio de estrategia por turnos sobre la marcha rebelde hacia el Cusco (diciembre de 1780 – enero de 1781).
> Proyecto final de curso · **Amaru GameDevs** (Calcina Flores, Chahua Charca) · Universidad Nacional de San Agustín de Arequipa (UNSA).

*Conduces un ejército campesino hacia el Cusco y descubres, turno a turno, que la comida, la información y el tiempo pesan tanto como las armas.*

| | |
|---|---|
| **Género** | Estrategia por turnos · gestión de recursos · campaña por objetivos |
| **Duración** | 40–60 minutos · 1 mapa hexagonal de ~450 casillas · calendario de 60 turnos en 3 fases · 3 finales |
| **Público** | Escolares de secundaria |
| **Motor** | Unity 6 LTS (Universal 3D, URP) · C# |
| **Arte** | 3D low-poly (Blender) con animaciones básicas |
| **Plataforma** | PC (Windows) |
| **Estado** | 🟢 Sprint 2 — *Mapa y movimiento* (2 – 14 oct 2026) · diseño completo (v2 + P-03) · Sprint 1 cerrado el 1 oct · entrega **30 nov** |

---

## Contenido del repositorio

```text
tupac-amaru-ii-1780/
├── README.md                 ← este archivo
├── CONTRIBUTING.md           ← flujo de trabajo, ramas y Conventional Commits
├── CHANGELOG.md              ← notas de versión por sprint
├── AGENTS.md / CLAUDE.md     ← lineamientos comunes para agentes de IA (roles en docs/agentes/)
├── tools/DomainTests/        ← pruebas del Dominio con `dotnet test`, sin abrir Unity
├── .gitignore                ← Unity + SO + secretos
├── .gitattributes            ← finales de línea, UnityYAMLMerge y Git LFS
├── .github/
│   ├── ISSUE_TEMPLATE/       ← historia de usuario, tarea, bug
│   ├── workflows/            ← CI: domain-tests
│   └── pull_request_template.md
├── art-source/               ← archivos .blend (fuente de modelos), por Git LFS
├── docs/
│   ├── diseno/               ← los 13 documentos de diseño (00 al 12)
│   ├── sprints/              ← backlog, review y retro de cada sprint
│   ├── guias/                ← configuración del repositorio y del proyecto Unity
│   ├── agentes/              ← prompts para trabajar con agentes
│   └── archivo/              ← documentos reemplazados (v1, v2, dossier)
└── TupacAmaru1780/           ← proyecto Unity
    ├── Assets/
    │   ├── _Project/         ← todo lo nuestro (Scripts, Data, Art/Models, Art/Animations, Cinematics, Audio, Text, Scenes, Prefabs)
    │   └── Tests/            ← EditMode y PlayMode
    ├── Packages/
    └── ProjectSettings/
```

## Documentación

Empiecen por el **[índice y registro de decisiones](docs/diseno/00_INDICE.md)**.

| # | Documento | Para qué |
|---|---|---|
| 00 | [Índice y decisiones abiertas](docs/diseno/00_INDICE.md) | Mapa del conjunto y `DA-xx` pendientes |
| 01 | [GDD — Diseño de juego](docs/diseno/01_GDD_Diseno_de_Juego.md) | Reglas, bucle, controles, UX |
| 02 | [LDD — Diseño de niveles](docs/diseno/02_LDD_Diseno_de_Niveles.md) | Mapa, objetivos, enemigos, ritmo |
| 03 | [Balance y economía](docs/diseno/03_Balance_y_Economia.md) | **Fuente única de los números** |
| 04 | [Guion narrativo](docs/diseno/04_Guion_Narrativo.md) | Briefings, cartas, fichas, cierre |
| 05 | [Biblia de lore](docs/diseno/05_Biblia_de_Lore.md) | **Fuente única de los hechos históricos** |
| 06 | [Fichas de personajes](docs/diseno/06_Fichas_de_Personajes.md) | Hechos vs. lectura de diseño |
| 07 | [Biblia de arte](docs/diseno/07_Biblia_de_Arte.md) | Estilo, paleta, especificaciones, representación |
| 08 | [Identidad sonora](docs/diseno/08_Identidad_Sonora_Audio_GDD.md) | Música, SFX, mezcla |
| 09 | [Lista de recursos](docs/diseno/09_Lista_de_Recursos.md) | Inventario de assets y su estado |
| 10 | [Plan de producción](docs/diseno/10_Plan_de_Produccion.md) | Sprints, hitos, Gantt, riesgos |
| 11 | [Arquitectura técnica (TDD)](docs/diseno/11_Arquitectura_Tecnica_TDD.md) | Capas, datos, sistemas, invariantes |
| 12 | [Plan de pruebas y QA](docs/diseno/12_Plan_de_Pruebas_y_QA.md) | Casos de prueba, soft-lock, playtests |

## Calendario

| Sprint | Fechas (2026) | Objetivo | Hito |
|---|---|---|---|
| 1 — Fundamentos y diseño | 7 set – 1 oct ✅ | Documentación y diseño v2, repositorio, proyecto Unity | M0 · `v0.0.1` |
| **2 — Mapa y movimiento** | **2 – 14 oct** | Casilla por capas, editor de mapa, mapa del escenario, cámara, A*, panel de órdenes, visión y niebla, turno y calendario · *Arte:* prueba vertical | M1 · `v0.1.0` · A1 |
| 3 — Economía y logística | 15 – 28 oct | Recursos, trabajo en bucle, producción, raciones, edificios, equipar, caballos, arriero · *Arte:* props, líderes, edificios | M2 · `v0.2.0` |
| 4 — Combate, IA y reclutamiento | 29 oct – 11 nov | Combate, IA con visibilidad propia, ocultación, reclutamiento, líderes · *Arte:* caballos, realistas, ilustraciones | M3 · `v0.3.0` · A2 |
| 5 — Campaña, finales y entrega | 12 – 30 nov | Calendario y eventos, tomar el Cusco, finales, objetivos, guion, audio, QA · *Arte:* Cusco y mundo | M4 + A3 (22 nov) · **Entrega 30 nov** · `v1.0.0` |

Detalle en [`10_Plan_de_Produccion.md`](docs/diseno/10_Plan_de_Produccion.md) y backlog del sprint actual en [`docs/sprints/sprint-02.md`](docs/sprints/sprint-02.md). El seguimiento diario se hace en **GitHub Projects** (tablero *Tupac Amaru II 1780*), con un **milestone por sprint** y dos pistas: código y arte 3D.

## Requisitos para desarrollar

| Herramienta | Versión | Notas |
|---|---|---|
| [Git](https://git-scm.com/) | 2.40+ | En Windows, Git for Windows incluye Git Bash |
| [Git LFS](https://git-lfs.com/) | 3.x | `git lfs install` una vez por equipo |
| [Unity Hub](https://unity.com/download) | última | |
| Unity Editor | **exactamente la de** `TupacAmaru1780/ProjectSettings/ProjectVersion.txt` | Unity 6 LTS · módulo *Windows Build Support* |
| IDE | Visual Studio 2022 / Rider / VS Code | Con soporte de Unity |
| [Blender](https://www.blender.org/) | 4.x LTS | Solo quien modela; exporta FBX a `Assets/_Project/Art/Models/` |
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | 8.0 | Para `dotnet test` del Dominio (humanos, agentes y CI) |

## Puesta en marcha (clonar y abrir)

```bash
git lfs install
git clone https://github.com/<usuario-u-org>/tupac-amaru-ii-1780.git
cd tupac-amaru-ii-1780
git switch develop
```

1. Abrir **Unity Hub → Add → Add project from disk** y elegir la carpeta `TupacAmaru1780/`.
2. Si Unity Hub pide instalar la versión del editor, instalar **esa misma versión** (no actualizar el proyecto).
3. La primera apertura tarda unos minutos (Unity genera `Library/`).
4. Verificar: **Window → General → Test Runner → EditMode → Run All** → todo en verde.
5. (Rápido, sin Unity) `dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj`.

La guía completa de cómo se creó y configuró el repositorio está en [`docs/guias/01_Configuracion_Repositorio_y_Unity.md`](docs/guias/01_Configuracion_Repositorio_y_Unity.md).

## Cómo contribuir

Lean **[CONTRIBUTING.md](CONTRIBUTING.md)** antes del primer commit. Resumen:

- Ramas: `main` (entregas) ← `develop` (integración) ← `feature/…`, `fix/…`, `docs/…`
- Commits con **[Conventional Commits](https://www.conventionalcommits.org/es/v1.0.0/)**: `feat(grid): agrega coordenadas axiales`
- Todo entra por **Pull Request** revisado por el otro miembro, con las pruebas EditMode en verde.

## Principios del proyecto

- **Historia → sistema → decisión → consecuencia → aprendizaje.**
- Marcas de certeza histórica: **[A]** documentado · **[B]** discutido · **[C]** tradición · **[D]** decisión de diseño.
- **Líneas rojas:** el Cusco no se arrasa; no se muestra la ejecución; no se quema una iglesia; los comuneros no son carne de cañón; los indígenas realistas no son "traidores genéricos".

## Licencia y créditos

Proyecto académico. Código © 2026 Amaru GameDevs (licencia por definir). Los assets de terceros se registran con su licencia en [`09_Lista_de_Recursos.md`](docs/diseno/09_Lista_de_Recursos.md). Fuentes históricas en [`05_Biblia_de_Lore.md` §10](docs/diseno/05_Biblia_de_Lore.md).
