#!/usr/bin/env bash
# =============================================================================
#  Configura GitHub para trabajar por sprints:
#   - etiquetas (tipo, prioridad, área, pista)
#   - un milestone por sprint (Sprint 1 cerrado; 2, 3 y 4 con fecha)
#   - issues del Sprint 2 (código + pista de arte 3D)
#   - un GitHub Project vinculado al repo, con campos Pista, Estimación,
#     Horas est. e Hito, y todos los issues agregados
#
#  Requisitos: GitHub CLI y permisos de project:
#     gh auth login
#     gh auth refresh -s project
#  Uso (raíz del repo, Git Bash):  bash docs/guias/configurar_github.sh
# =============================================================================
set -euo pipefail

REPO="$(gh repo view --json nameWithOwner -q .nameWithOwner)"
OWNER="${REPO%%/*}"
echo "Repositorio: $REPO (owner: $OWNER)"

# ---------------------------------------------------------------- Etiquetas
label() { gh label create "$1" --color "$2" --description "$3" --force >/dev/null && echo "  etiqueta: $1"; }
echo "Etiquetas..."
label "type:feature" "A5533A" "Funcionalidad nueva (feat)"
label "type:bug"     "8E2F2F" "Fallo (fix)"
label "type:docs"    "F1E7D0" "Documentación (docs)"
label "type:art"     "B8843F" "Modelos, animaciones, cinemáticas (art)"
label "type:audio"   "4A7C8C" "Audio (audio)"
label "type:data"    "6E8B5B" "ScriptableObjects, JSON, textos (data)"
label "type:chore"   "8C8A85" "Mantenimiento, build, CI"
label "P0"           "D9A520" "Imprescindible para el hito"
label "P1"           "E8C766" "Deseable"
label "P2"           "F3E3B0" "Solo si sobra tiempo"
label "area:core"    "2F4B7C" "Dominio y managers"
label "area:ui"      "5B78A8" "Interfaz y presentación"
label "area:content" "8FA664" "Guion, arte, audio, datos"
label "area:qa"      "3B2A20" "Pruebas y playtests"
label "track:codigo" "1F6FEB" "Pista de código"
label "track:arte"   "C9A27A" "Pista de arte 3D (paralela)"
label "carry-over"   "C9C9C9" "Viene del sprint anterior"

# ---------------------------------------------------------------- Milestones (uno por sprint)
milestone() { # titulo | vence (UTC) | descripcion | estado
  gh api "repos/$REPO/milestones" -f title="$1" -f due_on="$2" -f description="$3" -f state="$4" >/dev/null \
    && echo "  milestone: $1" || echo "  (ya existía) $1"
}
echo "Milestones..."
milestone "Sprint 1 — Fundamentos"                  "2026-09-25T23:00:00Z" "M0 · v0.0.1 · 7 – 25 set · documentación, repo, proyecto Unity" "closed"
milestone "Sprint 2 — Núcleo jugable"               "2026-10-08T23:00:00Z" "M1 · v0.1.0 · A1 (pipeline de arte) · 26 set – 8 oct" "open"
milestone "Sprint 3 — Casillas, campaña y eventos"  "2026-10-20T23:00:00Z" "M2 (14 oct) · A2 (elenco completo) · 9 – 20 oct" "open"
milestone "Sprint 4 — Contenido, pulido y pruebas"  "2026-11-01T23:00:00Z" "M3 (24 oct) · M4 + A3 (29 oct) · Entrega 1 nov" "open"

# ---------------------------------------------------------------- Issues del Sprint 2
M2="Sprint 2 — Núcleo jugable"
REF="Detalle y criterios en \`docs/sprints/sprint-02.md\`."
URLS=()
issue() { # titulo | etiquetas | cuerpo
  local url
  url=$(gh issue create --title "$1" --label "$2" --milestone "$M2" --body "$3")
  URLS+=("$url"); echo "  issue: $1"
}
echo "Issues del Sprint 2 — código..."
issue "feat(grid): mapa de prueba con terrenos y costos de movimiento"     "type:feature,P0,area:core,track:codigo,carry-over" "US-01 · Est. M. Pruebas: TC-MOV-02, TC-MOV-05. $REF"
issue "feat(grid): dibuja la rejilla hexagonal 3D con placeholders"        "type:feature,P0,area:ui,track:codigo"   "US-02 · Est. M. $REF"
issue "feat(pathfinding): A* sobre hexágonos con costo variable"           "type:feature,P0,area:core,track:codigo" "US-03 · Est. L. Pruebas: TC-MOV-01, TC-MOV-03, TC-MOV-04. $REF"
issue "feat(units): unidades del jugador y selección"                      "type:feature,P0,area:core,track:codigo" "US-04 · Est. M. Valores: 03_Balance §3.1. $REF"
issue "feat(movement): mover unidad con previsualización de ruta y costo"  "type:feature,P0,area:ui,track:codigo"   "US-05 · Est. M. $REF"
issue "feat(fog): niebla de guerra con tres estados"                       "type:feature,P0,area:core,track:codigo" "US-06 · Est. L. Pruebas: TC-FOG-01, TC-FOG-02, TC-FOG-03. $REF"
issue "feat(core): EventBus para comunicar sistemas"                       "type:feature,P0,area:core,track:codigo" "US-07 · Est. S. $REF"
issue "feat(turn): máquina de estados del turno y botón Terminar turno"    "type:feature,P0,area:core,track:codigo" "US-08 · Est. M. $REF"
issue "feat(actions): ActionQueue con acciones de duración"                "type:feature,P0,area:core,track:codigo" "US-09 · Est. M. Pruebas: TC-ACT-02, TC-ACT-04. Invariantes I6, I7. $REF"
issue "feat(resources): reserva de recursos y consumo de comida"           "type:feature,P0,area:core,track:codigo" "US-10 · Est. S. Pruebas: TC-RES-01, TC-RES-04. Invariante I2. $REF"
issue "feat(hud): HUD básico con recursos, turno y objetivo placeholder"   "type:feature,P0,area:ui,track:codigo"   "US-11 · Est. M. $REF"
issue "feat(camera): cámara RTS en perspectiva y selección por rayo"       "type:feature,P0,area:ui,track:codigo"   "T-01 · Est. M. $REF"
issue "chore(github): tablero, etiquetas y milestones"                     "type:chore,P0,track:codigo"             "T-02 · Est. S. $REF"
issue "ci: pruebas EditMode automáticas en cada PR"                        "type:chore,P2,area:qa,track:codigo"     "T-03 · Est. M. $REF"
issue "docs(plan): confirmar fecha de entrega y roles (DA-08)"             "type:docs,P0"                           "D-01 · Est. S. $REF"
issue "docs(ui): wireframe del HUD y del menú de casilla"                  "type:docs,P1,area:ui"                   "D-02 · Est. M. $REF"
echo "Issues del Sprint 2 — pista de arte (hito A1)..."
issue "art(repo): placeholders primitivos para unidades y edificios"       "type:art,P0,area:content,track:arte"    "A-00 · Horas est. 3. $REF"
issue "art(pipeline): textura-paleta y material compartido"                "type:art,P0,area:content,track:arte"    "ART-P01 · Horas est. 4. $REF"
issue "art(pipeline): iluminación y ángulo de cámara de juego"             "type:art,P0,area:content,track:arte"    "ART-P02 · Horas est. 3. $REF"
issue "art(model): malla base humana A/B con rig"                          "type:art,P0,area:content,track:arte"    "ART-U00 · Horas est. 10. $REF"
issue "art(model): comunero"                                               "type:art,P0,area:content,track:arte"    "ART-U01 · Horas est. 2. $REF"
issue "art(anim): idle y walk humanos"                                     "type:art,P0,area:content,track:arte"    "ANI-H01/H02 · Horas est. 3,5. $REF"
issue "art(terrain): kit de terreno v0 (valle, puna, montaña, agua)"       "type:art,P0,area:content,track:arte"    "ART-T01/T02/T04/T05 · Horas est. 7. $REF"

# ---------------------------------------------------------------- Project
echo "Creando el Project..."
PNUM=$(gh project create --owner "$OWNER" --title "Tupac Amaru II 1780" --format json -q .number)
gh project link "$PNUM" --owner "$OWNER" --repo "$REPO" >/dev/null || true
gh project field-create "$PNUM" --owner "$OWNER" --name "Pista"      --data-type SINGLE_SELECT --single-select-options "Código,Arte 3D,Docs,QA" >/dev/null
gh project field-create "$PNUM" --owner "$OWNER" --name "Estimación" --data-type SINGLE_SELECT --single-select-options "S,M,L" >/dev/null
gh project field-create "$PNUM" --owner "$OWNER" --name "Horas est." --data-type NUMBER >/dev/null
gh project field-create "$PNUM" --owner "$OWNER" --name "Hito"       --data-type SINGLE_SELECT --single-select-options "M1,M2,M3,M4,M5,A1,A2,A3" >/dev/null
echo "  campos: Pista, Estimación, Horas est., Hito"
for u in "${URLS[@]}"; do gh project item-add "$PNUM" --owner "$OWNER" --url "$u" >/dev/null; done
echo "  ${#URLS[@]} issues agregados al Project #$PNUM"

cat <<MSG

Listo. Falta (a mano, 5 min) en GitHub → Projects → "Tupac Amaru II 1780":
  1. Campo "Sprint" de tipo Iteration (opcional, para la vista Roadmap):
     26 set–8 oct · 9–20 oct · 21 oct–1 nov  (editar las fechas de cada iteración)
  2. Vistas: Board filtrado por milestone actual · Tabla agrupada por Pista · Roadmap por Sprint
  3. Workflows: Item added → Backlog · Item closed → Hecho · PR merged → Hecho
  4. Rellenar Pista/Estimación/Hito en la vista Tabla (se puede pegar en bloque)
MSG
