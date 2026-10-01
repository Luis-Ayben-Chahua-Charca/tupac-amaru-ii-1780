#!/usr/bin/env bash
# =============================================================================
#  Replanificación del 30-09-2026 (diseño v2 + P-03, plan v2.1, entrega 30 nov)
#  SIN borrar nada:
#   1. Milestones: Sprint 1 cerrado el 1 oct; nombres y fechas nuevas de los
#      Sprints 2–4 y creación del Sprint 5
#   2. Issues existentes: se buscan por su ID al inicio del cuerpo ("US-01 · …")
#      y se editan (título, cuerpo, etiquetas de prioridad, milestone)
#   3. Issues nuevos de los Sprints 1 a 5: se crean solo si su ID no existe
#   4. Project "Tupac Amaru II 1780": agrega los Issues y rellena
#      Pista, Estimación, Horas est. e Hito
#
#  Requisitos:  gh auth status   (con permisos repo y project)
#               gh auth refresh -s project      (si falta el permiso project)
#
#  Uso (raíz del repo, Git Bash):
#     DRY_RUN=1 bash docs/guias/actualizar_sprint.sh   # simulación: no cambia nada
#     bash docs/guias/actualizar_sprint.sh             # aplica los cambios
#
#  Se puede ejecutar más de una vez: no duplica Issues (usa el ID del cuerpo).
# =============================================================================
set -euo pipefail

DRY_RUN="${DRY_RUN:-0}"
PROJECT_TITLE="Tupac Amaru II 1780"

run() {  # ejecuta un comando de escritura, o solo lo muestra en simulación
  if [[ "$DRY_RUN" == "1" ]]; then printf '  [simulación] %s\n' "$*"; else "$@" >/dev/null; fi
}
warn() { printf '  ⚠ %s\n' "$*" >&2; }

REPO="$(gh repo view --json nameWithOwner -q .nameWithOwner | tr -d '\r')"
OWNER="${REPO%%/*}"
echo "Repositorio: $REPO · modo: $([[ $DRY_RUN == 1 ]] && echo SIMULACIÓN || echo APLICAR)"

# ---------------------------------------------------------------- 0. Etiquetas usadas
echo "Etiquetas..."
for l in "type:feature|A5533A|Funcionalidad nueva (feat)" "type:docs|F1E7D0|Documentación (docs)" \
         "type:art|B8843F|Modelos, animaciones, ilustraciones (art)" "type:audio|4A7C8C|Audio (audio)" \
         "type:data|6E8B5B|ScriptableObjects, mapas, textos (data)" "type:chore|8C8A85|Mantenimiento, build, CI, QA" \
         "P0|D9A520|Imprescindible para el hito" "P1|E8C766|Deseable" "P2|F3E3B0|Solo si sobra tiempo" \
         "area:core|2F4B7C|Dominio y managers" "area:ui|5B78A8|Interfaz y presentación" \
         "area:content|8FA664|Guion, arte, audio, datos" "area:qa|3B2A20|Pruebas y playtests" \
         "track:codigo|1F6FEB|Pista de código" "track:arte|C9A27A|Pista de arte 3D (paralela)" \
         "carry-over|C9C9C9|Viene de un sprint anterior"; do
  IFS='|' read -r ln lc ld <<<"$l"
  run gh label create "$ln" --color "$lc" --description "$ld" --force
done

# ---------------------------------------------------------------- 1. Milestones
declare -A MS
MS[1]="Sprint 1 — Fundamentos y diseño"
MS[2]="Sprint 2 — Mapa y movimiento"
MS[3]="Sprint 3 — Economía y logística"
MS[4]="Sprint 4 — Combate, IA y reclutamiento"
MS[5]="Sprint 5 — Campaña, finales y entrega"

ms_upsert() { # n | vence (UTC) | descripción | estado
  local n="$1" due="$2" desc="$3" state="$4" num
  num=$(gh api "repos/$REPO/milestones?state=all&per_page=100" \
        --jq ".[] | select(.title | startswith(\"Sprint $n \")) | .number" | tr -d '\r' | head -n1)
  if [[ -n "$num" ]]; then
    run gh api -X PATCH "repos/$REPO/milestones/$num" -f title="${MS[$n]}" -f due_on="$due" -f description="$desc" -f state="$state"
    echo "  milestone #$num → ${MS[$n]}"
  else
    run gh api "repos/$REPO/milestones" -f title="${MS[$n]}" -f due_on="$due" -f description="$desc" -f state="$state"
    echo "  milestone nuevo → ${MS[$n]}"
  fi
}
echo "Milestones..."
ms_upsert 1 "2026-10-01T23:00:00Z" "M0 · v0.0.1 · 7 set – 1 oct · documentación y diseño v2 (P-01, P-02, P-03), repositorio, proyecto Unity" "open"   # se cierra al final (tras editar D-03)
ms_upsert 2 "2026-10-14T23:00:00Z" "M1 · v0.1.0 · A1 · 2 – 14 oct · casilla por capas, editor y mapa del escenario, cámara, movimiento, panel de órdenes, visión, turno y calendario" "open"
ms_upsert 3 "2026-10-28T23:00:00Z" "M2 · v0.2.0 · 15 – 28 oct · recursos, trabajo en bucle, producción, raciones, edificios, equipar, caballos, arriero" "open"
ms_upsert 4 "2026-11-11T23:00:00Z" "M3 · v0.3.0 · A2 · 29 oct – 11 nov · combate, IA con visibilidad propia, ocultación, reclutamiento, líderes" "open"
ms_upsert 5 "2026-11-30T23:00:00Z" "M4 + A3 (22 nov, congelamiento) · M5 v1.0.0 (30 nov) · 12 – 30 nov · calendario, finales, objetivos, guion, audio, menús, QA, entrega" "open"

# ---------------------------------------------------------------- 2. Issues existentes (por ID)
echo "Leyendo Issues existentes..."
declare -A NUM LBL
while IFS=$'\t' read -r id n labels; do
  [[ -z "$id" ]] && continue
  NUM["$id"]="$n"; LBL["$id"]="$labels"
done < <(gh issue list --state all --limit 500 --json number,body,labels \
          --jq '.[] | "\((.body // "") | split(" ·")[0])\t\(.number)\t\([.labels[].name] | join(","))"' | tr -d '\r')
echo "  ${#NUM[@]} Issues con ID encontrados"

# ---------------------------------------------------------------- 3. Project y campos
PNUM=$(gh project list --owner "$OWNER" --format json --limit 50 \
       --jq ".projects[] | select(.title == \"$PROJECT_TITLE\") | .number" | tr -d '\r' | head -n1 || true)
PROJECT_ID=""; declare -A FID OID
if [[ -z "$PNUM" ]]; then
  warn "No encontré el Project \"$PROJECT_TITLE\": los Issues se editan/crean, pero no se rellenan sus campos."
else
  PROJECT_ID=$(gh project view "$PNUM" --owner "$OWNER" --format json --jq .id | tr -d '\r')
  while IFS='|' read -r fname oname fid oid; do
    [[ -z "$fname" ]] && continue
    FID["$fname"]="$fid"; [[ -n "$oname" ]] && OID["$fname|$oname"]="$oid"
  done < <(gh project field-list "$PNUM" --owner "$OWNER" --format json --limit 50 \
            --jq '.fields[] | if (.options // null) then (.options[] as $o | "\(.name)|\($o.name)|\(.id)|\($o.id)") else "\(.name)||\(.id)|" end' | tr -d '\r')
  echo "Project #$PNUM encontrado"
fi

set_select() { # item | campo | valor
  [[ -z "$3" ]] && return 0
  local fid="${FID[$2]:-}" oid="${OID[$2|$3]:-}"
  if [[ -z "$fid" || -z "$oid" ]]; then warn "Campo '$2' u opción '$3' no existe en el Project"; return 0; fi
  run gh project item-edit --id "$1" --project-id "$PROJECT_ID" --field-id "$fid" --single-select-option-id "$oid"
}
set_number() { # item | campo | valor
  [[ -z "$3" ]] && return 0
  local fid="${FID[$2]:-}"
  if [[ -z "$fid" ]]; then warn "Campo '$2' no existe en el Project"; return 0; fi
  run gh project item-edit --id "$1" --project-id "$PROJECT_ID" --field-id "$fid" --number "$3"
}
set_fields() { # url | pista | estimación | horas | hito
  [[ -z "$PROJECT_ID" || -z "$1" ]] && return 0
  if [[ "$DRY_RUN" == "1" ]]; then
    printf '  [simulación] Project: Pista=%s Estimación=%s Horas=%s Hito=%s\n' "$2" "$3" "$4" "$5"; return 0
  fi
  local item
  item=$(gh project item-add "$PNUM" --owner "$OWNER" --url "$1" --format json --jq .id | tr -d '\r')
  set_select "$item" "Pista" "$2"
  set_select "$item" "Estimación" "$3"
  set_number "$item" "Horas est." "$4"
  set_select "$item" "Hito" "$5"
}

EDITED=0; CREATED=0
upsert() { # ID | sprint | título | etiquetas | pista | est | horas | hito | pruebas / nota
  local id="$1" sp="$2" title="$3" labels="$4" pista="$5" est="$6" horas="$7" hito="$8" note="$9"
  local ms="${MS[$sp]}" body url n rm=""
  body="$id · ${est:+Est. $est · }${horas:+Horas est. ${horas/./,} · }${note:+$note · }Detalle y criterios en \`docs/sprints/sprint-0$sp.md\`."
  if [[ -n "${NUM[$id]:-}" ]]; then
    n="${NUM[$id]}"
    for p in P0 P1 P2; do   # quita la prioridad anterior si cambió
      if [[ ",${LBL[$id]}," == *",$p,"* && ",$labels," != *",$p,"* ]]; then rm+="${rm:+,}$p"; fi
    done
    echo "  editar #$n  $id → $title"
    if [[ -n "$rm" ]]; then
      run gh issue edit "$n" --title "$title" --body "$body" --milestone "$ms" --add-label "$labels" --remove-label "$rm"
    else
      run gh issue edit "$n" --title "$title" --body "$body" --milestone "$ms" --add-label "$labels"
    fi
    url="https://github.com/$REPO/issues/$n"; EDITED=$((EDITED + 1))
  else
    echo "  crear      $id → $title"
    if [[ "$DRY_RUN" == "1" ]]; then
      printf '  [simulación] gh issue create --milestone "%s" --label "%s"\n' "$ms" "$labels"; url=""
    else
      url=$(gh issue create --title "$title" --label "$labels" --milestone "$ms" --body "$body" | tr -d '\r')
      NUM["$id"]="${url##*/}"
    fi
    CREATED=$((CREATED + 1))
  fi
  set_fields "$url" "$pista" "$est" "$horas" "$hito"
}

C="type:feature,P0,area:core,track:codigo"
U="type:feature,P0,area:ui,track:codigo"
A0="type:art,P0,area:content,track:arte"
A1="type:art,P1,area:content,track:arte"

# ================================================================ Sprint 1 — Fundamentos y diseño
echo "Sprint 1..."
upsert "D-03"  1 "docs(diseno): integrar P-01, P-02 y P-03 en los documentos 00–12" "type:docs,P0" "Docs" "S" "" "" "PR docs/diseno-v2 → develop"

# ================================================================ Sprint 2 — Mapa y movimiento (2–14 oct)
echo "Sprint 2..."
upsert "US-01" 2 "feat(grid): casilla por capas y MapDefinition configurable" "$C,carry-over" "Código" "L" "" "M1" "Pruebas: TC-MAP-01…10, TC-MAP-12"
upsert "US-12" 2 "feat(editor): editor de mapa con pincel por capas" "$U" "Código" "L" "" "M1" "Pruebas: TC-MAP-11, TC-MAP-13"
upsert "US-02" 2 "feat(grid): rejilla hexagonal 3D en greybox con relieve y caminos" "$U" "Código" "M" "" "M1" "Pruebas: TC-3D-08, TC-3D-09, TC-3D-10"
upsert "T-01"  2 "feat(camera): cámara RTS en perspectiva y selección por rayo" "$U" "Código" "M" "" "M1" "Pruebas: TC-3D-01, TC-CAM-01…06"
upsert "US-03" 2 "feat(pathfinding): A* con costos de terreno, relieve y caminos" "$C" "Código" "L" "" "M1" "Pruebas: TC-MOV-01…08, TC-MOV-10"
upsert "US-04" 2 "feat(units): unidad compuesta (comunero + equipamiento + montura + profesión) y selección" "$C" "Código" "M" "" "M1" "Pruebas: TC-UNIT-01, TC-UNIT-02, TC-UNIT-04. Valores: 03_Balance §4"
upsert "US-05" 2 "feat(movement): mover unidad con previsualización de ruta y costo" "$U" "Código" "M" "" "M1" "Pruebas: TC-MOV-09"
upsert "US-30" 2 "feat(ui): panel de órdenes y clic derecho contextual" "$U" "Código" "M" "" "M1" "Pruebas: TC-CMD-01…09. Reglas: 01_GDD §18.7"
upsert "US-06" 2 "feat(vision): visión por relieve y niebla de guerra" "$C" "Código" "L" "" "M1" "Pruebas: TC-VIS-01…06, TC-FOG-01…06, TC-3D-04, TC-3D-11"
upsert "US-07" 2 "feat(core): EventBus para comunicar sistemas" "$C" "Código" "S" "" "M1" "Pruebas: TC-TURN-08"
upsert "US-08" 2 "feat(turn): turno en 5 pasos y calendario de 60 turnos" "$C" "Código" "M" "" "M1" "Pruebas: TC-TURN-01…07"
upsert "US-11" 2 "feat(hud): HUD con turno T/60, fase y unidad seleccionada" "$U" "Código" "M" "" "M1" ""
upsert "D-04"  2 "data(map): mapa del escenario en greybox y prueba de recorrido" "type:data,P0,area:content,track:codigo" "Código" "M" "" "M1" "Pruebas: TC-MAP-14, TC-3D-05. Mapa: 02_LDD §2–§6"
upsert "D-02"  2 "docs(ui): wireframes del HUD, panel de órdenes y paneles de unidad, casilla, Depósito y producción" "type:docs,P0,area:ui" "Docs" "M" "" "M1" "Incluye menú principal y pausa"
upsert "D-01"  2 "docs(plan): confirmar fecha de entrega y roles (DA-08)" "type:docs,P0" "Docs" "S" "" "M1" "Límite 30 nov fijado; confirmar entregas intermedias con el docente"
upsert "T-03"  2 "ci: pruebas EditMode automáticas en cada PR" "type:chore,P2,area:qa,track:codigo" "QA" "M" "" "M1" ""
upsert "A-00"  2 "art(repo): placeholders primitivos para unidades y edificios" "$A0" "Arte 3D" "" "3" "A1" ""
upsert "ART-P01" 2 "art(pipeline): textura-paleta y material compartido" "$A0" "Arte 3D" "" "4" "A1" "Incluye los colores de control territorial (DA-54)"
upsert "ART-P02" 2 "art(pipeline): iluminación y ángulo de cámara de juego" "$A0" "Arte 3D" "" "3" "A1" ""
upsert "ART-U00" 2 "art(model): malla base humana A/B con rig" "$A0" "Arte 3D" "" "10" "A1" "Mixamo si hace falta (~6 h)"
upsert "ART-U01" 2 "art(model): comunero" "$A0" "Arte 3D" "" "2" "A1" ""
upsert "ANI-H01/H02" 2 "art(anim): idle y walk humanos" "$A0" "Arte 3D" "" "3.5" "A1" ""
upsert "ART-T01/T02/T04/T05" 2 "art(terrain): kit de terreno v0 (valle, puna, colina, montaña, agua, río, bosque)" "$A0" "Arte 3D" "" "12.5" "A1" "Incluye ART-T03, ART-T11, ART-T12"

# ================================================================ Sprint 3 — Economía y logística (15–28 oct)
echo "Sprint 3..."
upsert "US-10" 3 "feat(resources): 5 recursos, reserva general e inventario del Depósito" "$C,carry-over" "Código" "M" "" "M2" "Pruebas: TC-RES-01, TC-RES-04…08, TC-INV-05"
upsert "US-09" 3 "feat(economy): órdenes de producción y trabajo en bucle" "$C,carry-over" "Código" "L" "" "M2" "Pruebas: TC-ACT-02…05, TC-ACT-07, TC-WORK-01…11, TC-PROD-01…05, TC-PROD-07, TC-PROD-08"
upsert "US-13" 3 "feat(logistics): raciones, abandono, forrajeo y marcha forzada" "$C" "Código" "L" "" "M2" "Pruebas: TC-RAT-01…11"
upsert "US-14" 3 "feat(buildings): edificios con lista de habilidades" "$C" "Código" "L" "" "M2" "Pruebas: TC-UNIT-03"
upsert "US-15" 3 "feat(items): equipar y fabricar objetos" "$C" "Código" "M" "" "M2" "Recetas: 03_Balance §7.7"
upsert "US-22" 3 "feat(ui): paneles de unidad, casilla, Depósito y producción" "$U" "Código" "L" "" "M2" "Según los wireframes de D-02"
upsert "US-16" 3 "feat(horses): caballos como entidad" "$C" "Código" "L" "" "M2" "Pruebas: TC-HORSE-01…09"
upsert "US-17" 3 "feat(logistics): arriero, Repartir y encargo de pólvora" "$C" "Código" "M" "" "M2" "Pruebas: TC-ARR-01…07"
upsert "D-05"  3 "docs(ai): diseño de la IA realista" "type:docs,P0,area:core" "Docs" "S" "" "M2" "Incluye visibilidad propia y ocultación"
while IFS='|' read -r id title h prio; do
  [[ -z "$id" ]] && continue
  if [[ "$prio" == "P0" ]]; then lab="$A0"; else lab="$A1"; fi
  upsert "$id" 3 "$title" "$lab" "Arte 3D" "" "$h" "A2" ""
done <<'ARTE3'
ART-U11|art(props): armas de mano (lanza, huaraca, mosquete)|2|P0
ART-U13|art(props): herramientas (taclla, lazo, martillo, pico, hacha, alforjas)|2.5|P0
ART-U15|art(unidades): distintivos de profesión|1.5|P0
ART-U09|art(unidades): estandartes y forma de bando|2|P0
ART-U10|art(unidades): anillos y marcadores de estado|2|P0
ART-U17|art(lideres): Túpac Amaru II|2|P0
ART-U18|art(lideres): Micaela Bastidas|2|P0
ART-U19|art(lideres): Tomasa Tito Condemayta|1.5|P0
ART-U22|art(lideres): marcador de aura|1|P0
ANI-H03|art(anim): humano work|2|P0
ANI-H04|art(anim): humano attack_melee|2|P0
ANI-H05|art(anim): humano retreat|1.5|P0
ART-B02|art(edificios): chacra|2|P0
ART-B04|art(edificios): pueblo|3.5|P0
ART-B15|art(edificios): casa colonial genérica (placeholder)|2|P0
ART-B09|art(edificios): depósito|2.5|P0
ART-B03|art(edificios): herrería|3|P0
ART-B13|art(edificios): corral|1.5|P0
ART-B10|art(edificios): obraje|2.5|P0
ART-B11|art(edificios): casa del corregidor|2.5|P0
ART-B06|art(edificios): tambo|2|P0
ARTE3

# ================================================================ Sprint 4 — Combate, IA y reclutamiento (29 oct–11 nov)
echo "Sprint 4..."
upsert "US-18" 4 "feat(combat): combate determinista con modificadores, recarga y retirada" "$C" "Código" "L" "" "M3" "Pruebas: TC-COMB-01…16"
upsert "US-20" 4 "feat(ai): IA realista con visibilidad propia y refuerzos pasivos" "$C" "Código" "L" "" "M3" "Pruebas: TC-AI-01…09, TC-AI-11"
upsert "US-31" 4 "feat(vision): ocultación del explorador y del bosque" "$C" "Código" "M" "" "M3" "Pruebas: TC-HIDE-01…15. Reglas: 01_GDD §7.5, 03_Balance §6.4"
upsert "US-19" 4 "feat(recruitment): reclutamiento por contacto y pueblos aliados" "$C" "Código" "M" "" "M3" "Pruebas: TC-REC-01…04, TC-ACT-06"
upsert "US-25" 4 "feat(leaders): líderes, auras y habilidades" "$C" "Código" "L" "" "M3" "Pruebas: TC-LEAD-01…12, TC-REC-05, TC-AI-10"
upsert "US-21" 4 "feat(territory): control territorial y bordes de asentamiento" "$U" "Código" "M" "" "M3" "Pruebas: TC-CTRL-01, TC-CTRL-02, TC-CTRL-04…07"
upsert "US-23" 4 "feat(anim): Animator conectado a los estados de la unidad" "$U" "Código" "M" "" "M3" "Pruebas: TC-3D-02, TC-3D-03"
while IFS='|' read -r id title h prio; do
  [[ -z "$id" ]] && continue
  if [[ "$prio" == "P0" ]]; then lab="$A0"; else lab="$A1"; fi
  upsert "$id" 4 "$title" "$lab" "Arte 3D" "" "$h" "A2" ""
done <<'ARTE4'
ART-U12|art(animales): caballo y rig|8|P0
ART-U14|art(animales): montura y marcador de caballo suelto|1.5|P0
ART-U16|art(animales): burro/mula con alforjas|4|P0
ART-U04|art(unidades): milicia realista|2|P0
ART-U05|art(unidades): auxiliar indígena con distintivo de curacazgo|2.5|P0
ART-U06|art(unidades): caballería realista|1|P0
ART-U07|art(unidades): tropa regular de Lima|2|P0
ART-U20|art(lideres): Mateo Pumacahua|1.5|P0
ART-U21|art(lideres): Gabriel de Avilés|1.5|P0
ART-B12|art(edificios): establo|2.5|P0
ART-U27|art(props): equipo de explorador|1|P0
ART-U28|art(unidades): marcador de oculto y revelado|1|P0
ANI-H09|art(anim): humano ride (pose montada)|1|P0
ANI-C01|art(anim): caballo idle|1.5|P0
ANI-C02|art(anim): caballo walk|2.5|P0
ANI-C03|art(anim): caballo retreat|1|P0
ILL-01|art(ilustraciones): final 1 histórico|3|P0
ILL-02|art(ilustraciones): final 2 rápido y decidido|3|P0
ILL-03|art(ilustraciones): final 3 la batalla del Cusco|3|P0
ANI-H06|art(anim): humano attack_ranged|2|P1
ANI-H07|art(anim): humano hit|1|P1
ANI-C04|art(anim): caballo hit|1|P1
ANI-M01|art(anim): ajuste de clips para burro/mula|1|P1
ARTE4

# ================================================================ Sprint 5 — Campaña, finales y entrega (12–30 nov)
echo "Sprint 5..."
upsert "US-24" 5 "feat(calendar): eventos del calendario T0, T20, T40, T50 y T60" "$C" "Código" "M" "" "M4" "Pruebas: TC-TURN-09…14"
upsert "US-26" 5 "feat(endings): tomar el Cusco, finales y final anticipado" "$C" "Código" "M" "" "M4" "Pruebas: TC-END-01…11, TC-CTRL-03"
upsert "US-27" 5 "feat(objectives): objetivos v2 por fase" "$C" "Código" "M" "" "M4" "Pruebas: TC-OBJ-01…04. Pendiente DA-56"
upsert "US-28" 5 "feat(narrative): guion, cartas, fichas y tutoriales integrados" "type:feature,P0,area:content,track:codigo" "Código" "M" "" "M4" "Textos: 04_Guion"
upsert "US-32" 5 "feat(ui): menú principal, pausa, opciones y créditos" "$U" "Código" "M" "" "M4" "Volumen, velocidad del turno realista, Nota de los autores"
upsert "US-29" 5 "feat(audio): música por fase y efectos de sonido" "type:audio,P1,area:content,track:codigo" "Código" "M" "" "M4" "08_Audio"
upsert "QA-01" 5 "test(sim): simulaciones SIM-01…13 y partida determinista" "type:chore,P0,area:qa" "QA" "M" "" "M5" "Pruebas: SIM-01…13, TC-INV-04"
upsert "QA-02" 5 "test(playtest): playtests, ajuste de balance y reporte de pruebas" "type:chore,P0,area:qa" "QA" "L" "" "M5" "Pruebas: TC-3D-06, TC-3D-07; 12_QA §9"
upsert "QA-03" 5 "docs(eval): evaluación educativa exploratoria (DA-13)" "type:docs,P1,area:qa" "Docs" "M" "" "M5" ""
upsert "D-06"  5 "docs(entrega): nota de los autores, créditos y licencias" "type:docs,P0" "Docs" "S" "" "M4" ""
upsert "REL-01" 5 "chore(release): build final v1.0.0 y entrega" "type:chore,P0" "Código" "S" "" "M5" "PR develop → main, tag v1.0.0, Release"
while IFS='|' read -r id title h prio; do
  [[ -z "$id" ]] && continue
  if [[ "$prio" == "P0" ]]; then lab="$A0"; else lab="$A1"; fi
  upsert "$id" 5 "$title" "$lab" "Arte 3D" "" "$h" "A3" ""
done <<'ARTE5'
ART-T07|art(mapa): zona del Cusco|7|P0
ART-T06|art(mapa): caminos procedurales (centro + rayo, 2 niveles)|3|P0
ART-T13|art(mapa): bordes de asentamiento|3|P0
ART-T08|art(mapa): marcadores de ruta y costo|1.5|P0
ART-T09|art(mapa): look de niebla de guerra|2|P0
ART-B07|art(edificios): marcador de posición realista|1|P0
ART-B08|art(edificios): indicador de progreso|1|P0
ART-U23|art(fauna): ovejas|1|P0
ART-U25|art(fauna): llamas/alpacas|1|P0
ART-B01|art(edificios): base de mando de Tungasuca|3|P0
ART-B05|art(edificios): iglesia/capilla|2.5|P0
ART-T14|art(mapa): Sacsayhuamán|2|P0
ART-T10|art(mapa): props de ambientación|3|P1
ART-T15|art(mapa): efectos de río y puna|1.5|P1
ART-U24|art(fauna): vacas|1|P1
ART-U26|art(fauna): vizcachas|0.5|P1
ARTE5

# ---------------------------------------------------------------- Cerrar el Sprint 1
M1NUM=$(gh api "repos/$REPO/milestones?state=all&per_page=100" \
        --jq '.[] | select(.title | startswith("Sprint 1 ")) | .number' | tr -d '\r' | head -n1)
[[ -n "$M1NUM" ]] && run gh api -X PATCH "repos/$REPO/milestones/$M1NUM" -f state=closed && echo "Sprint 1 cerrado"

cat <<MSG

Listo: $EDITED Issues editados, $CREATED creados $([[ $DRY_RUN == 1 ]] && echo "(SIMULACIÓN: no se cambió nada)").
No se tocó T-02 (cerrarlo a mano si ya está hecho). No se borró nada.

A mano en GitHub → Projects → "$PROJECT_TITLE" (5 min):
  1. Campo "Sprint" (Iteration), si lo creaste: 4 iteraciones 2–14 oct · 15–28 oct · 29 oct–11 nov · 12–30 nov.
  2. Vista Board: cambiar el filtro a  milestone:"${MS[2]}"
  3. Revisar en la vista Tabla que Pista / Estimación / Horas est. / Hito quedaron rellenos.
MSG
