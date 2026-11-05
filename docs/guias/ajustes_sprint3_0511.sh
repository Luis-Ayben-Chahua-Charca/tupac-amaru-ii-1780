#!/usr/bin/env bash
# =============================================================================
#  Ajustes del Sprint 3 del 5-11-2026 (Planificador)
#   1. Mueve #149 (pincel de recursos) al milestone del Sprint 3
#   2. Crea el Issue A (pintar la capa de recursos) y el Issue B (build v0.2.0)
#   3. Añade a #33, #30, #32, #9, #58, #34, #148 y #62 la sección
#      "### Ajustes del 5-11 (Planificador)" con las líneas indicadas
#
#  No cierra Issues ni toca otros. Usa la API REST de gh (no necesita GraphQL).
#  Modo prueba por defecto: sin --apply solo imprime lo que haría.
#
#  Requisitos:  gh auth status   (permiso repo)
#
#  Uso (raíz del repo, Git Bash):
#     bash docs/guias/ajustes_sprint3_0511.sh            # prueba: no cambia nada
#     bash docs/guias/ajustes_sprint3_0511.sh --apply    # aplica los cambios
#
#  Idempotente: no crea un Issue si ya existe uno con el mismo título y no añade
#  una línea a un cuerpo que ya la contiene.
# =============================================================================
set -euo pipefail

APPLY=0
for a in "$@"; do
  case "$a" in
    --apply) APPLY=1 ;;
    *) echo "Opción desconocida: $a (solo --apply)" >&2; exit 2 ;;
  esac
done

MILESTONE_TITLE="Sprint 3 — Economía y logística"
SECTION="### Ajustes del 5-11 (Planificador)"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

REPO="$(gh repo view --json nameWithOwner -q .nameWithOwner | tr -d '\r')"
echo "Repositorio: $REPO · modo: $([[ $APPLY == 1 ]] && echo APLICAR || echo PRUEBA)"

CREATED=(); EDITED=(); SKIPPED=()

# ---------------------------------------------------------------- 0. Comprobaciones previas
echo "Comprobando etiquetas y milestone..."
LABELS="$(gh label list --limit 200 --json name --jq '.[].name' | tr -d '\r')"
for l in type:chore P0 area:map track:arte; do
  if ! grep -qxF "$l" <<<"$LABELS"; then
    echo "✖ Falta la etiqueta '$l'. Me detengo: no la creo." >&2; exit 1
  fi
done
MS_NUM="$(gh api "repos/$REPO/milestones?state=all&per_page=100" \
  --jq ".[] | select(.title == \"$MILESTONE_TITLE\") | .number" | tr -d '\r' | head -n1)"
if [[ -z "$MS_NUM" ]]; then
  echo "✖ No existe el milestone '$MILESTONE_TITLE'. Me detengo: no lo creo." >&2; exit 1
fi
echo "  etiquetas OK · milestone #$MS_NUM → $MILESTONE_TITLE"

# ---------------------------------------------------------------- utilidades
issue_field() { gh api "repos/$REPO/issues/$1" --jq "$2" | tr -d '\r'; }

# 1. Mover un Issue al milestone del Sprint 3
move_to_milestone() { # n
  local n="$1" cur
  cur="$(issue_field "$n" '.milestone.number // 0')"
  if [[ "$cur" == "$MS_NUM" ]]; then
    echo "  #$n ya está en el milestone → omitido"; SKIPPED+=("#$n milestone (ya estaba)"); return 0
  fi
  if [[ $APPLY == 1 ]]; then
    gh api -X PATCH "repos/$REPO/issues/$n" -F milestone="$MS_NUM" >/dev/null
    echo "  #$n → milestone '$MILESTONE_TITLE'"
  else
    echo "  [prueba] #$n → milestone '$MILESTONE_TITLE' (hoy: $(issue_field "$n" '.milestone.title // "ninguno"'))"
  fi
  EDITED+=("#$n milestone")
}

# 2. Crear un Issue si no existe otro con el mismo título; imprime su número en NEW_NUM
NEW_NUM=""
create_issue() { # título | etiquetas (separadas por coma) | cuerpo
  local title="$1" labels="$2" body="$3" found args=() l
  found="$(gh issue list --state all --limit 500 --json number,title \
    --jq ".[] | select(.title == \"$title\") | .number" | tr -d '\r' | head -n1)"
  if [[ -n "$found" ]]; then
    echo "  ya existe #$found «$title» → omitido"; SKIPPED+=("#$found «$title» (ya existía)")
    NEW_NUM="$found"; return 0
  fi
  if [[ $APPLY == 1 ]]; then
    printf '%s\n' "$body" > "$TMP/new_body.md"
    args=(-f "title=$title" -F "body=@$TMP/new_body.md" -F "milestone=$MS_NUM")
    IFS=',' read -ra arr <<<"$labels"
    for l in "${arr[@]}"; do args+=(-f "labels[]=$l"); done
    NEW_NUM="$(gh api "repos/$REPO/issues" "${args[@]}" --jq .number | tr -d '\r')"
    echo "  creado #$NEW_NUM «$title»"; CREATED+=("#$NEW_NUM «$title»")
  else
    NEW_NUM="<nº nuevo>"
    echo "  [prueba] crearía «$title» · etiquetas: $labels · milestone: $MILESTONE_TITLE"
    printf '%s\n' "$body" | sed 's/^/      | /'
    CREATED+=("«$title» (por crear)")
  fi
}

# 3. Añadir líneas al final del cuerpo, bajo la sección de ajustes; no borra nada
append_lines() { # n | línea1 | línea2 ...
  local n="$1"; shift
  local body missing=() line add="" has_section=0
  body="$(issue_field "$n" '.body // ""')"
  grep -qxF "$SECTION" <<<"$body" && has_section=1
  for line in "$@"; do
    grep -qF -- "$line" <<<"$body" || missing+=("$line")
  done
  if (( ${#missing[@]} == 0 )); then
    echo "  #$n ya contiene las líneas → omitido"; SKIPPED+=("#$n cuerpo (ya tenía las líneas)"); return 0
  fi
  printf '%s' "$body" > "$TMP/body_$n.md"
  if (( has_section == 0 )); then
    printf '\n\n%s\n' "$SECTION" >> "$TMP/body_$n.md"
  else
    printf '\n' >> "$TMP/body_$n.md"
  fi
  for line in "${missing[@]}"; do printf '%s\n' "$line" >> "$TMP/body_$n.md"; done
  if [[ $APPLY == 1 ]]; then
    gh api -X PATCH "repos/$REPO/issues/$n" -F "body=@$TMP/body_$n.md" >/dev/null
    echo "  #$n cuerpo ampliado (${#missing[@]} línea/s)"
  else
    echo "  [prueba] #$n añadiría$([[ $has_section == 0 ]] && echo " la sección '$SECTION' y") ${#missing[@]} línea/s:"
    for line in "${missing[@]}"; do printf '      + %s\n' "$line"; done
  fi
  EDITED+=("#$n cuerpo")
}

# ---------------------------------------------------------------- acciones
echo "1. Mover #149 al Sprint 3..."
move_to_milestone 149

echo "2. Issue A: pintar la capa de recursos..."
create_issue "data(map): pintar la capa de recursos del escenario" \
  "type:chore,P0,area:map,track:arte" \
  "Est. S. Con el pincel de #149, pintar en Mapa_Cerco_Cusco la capa de recursos de 02 §4.1: chacras, corral, ovejas, vacas, llamas/alpacas, vizcachas, frutales y bosque maderable. No cambia el terreno, el relieve ni los pueblos: el mapa congelado se respeta. Criterio: el validador del mapa sin errores, TC-TEXT-04 en verde y EditMode en verde en Unity. Depende de #149. Desbloquea #9."
ISSUE_A="$NEW_NUM"

echo "3. Issue B: build v0.2.0..."
create_issue "chore(release): build v0.2.0 (M2)" \
  "type:chore,P0" \
  "Est. S. Build v0.2.0 con lo cerrado del Sprint 3, según la «Definición de M2 cumplido» de sprint-03.md. Condiciones: EditMode en verde en Unity, dotnet test en verde y notas de la versión con lo que entró y lo que quedó pendiente."
ISSUE_B="$NEW_NUM"

REF_A="Issue A"; [[ "$ISSUE_A" =~ ^[0-9]+$ ]] && REF_A="#$ISSUE_A"

echo "4. Añadir texto a los cuerpos..."
append_lines 33  "- Incluye (movido de #11): tooltip de casilla de 13 §5, con el nombre del pueblo (place.<id>) solo en casillas ya vistas (decisión 01-11)."
append_lines 30  "- Incluye (movido de #11): ración y fila de estados en Z4 del HUD." \
                 "- TC-RAT-08 se prueba con una aura de Micaela simulada (inyectada en la prueba); la integración real llega con #62."
append_lines 32  "- Incluye (movido de #11): retrato y equipamiento en Z4 del HUD."
append_lines 9   "- Incluye (movido de #28): TC-CMD-02, parte «Ocupada» (unidad trabajando una casilla)." \
                 "- Depende también de: $REF_A (capa de recursos pintada)." \
                 "- TC-WORK-02 y TC-PROD-01/02 se prueban con una aura de Micaela simulada; la integración real llega con #62."
append_lines 58  "- Incluye (movido de #28): TC-CMD-02, parte «Retirada» (0 PV)."
append_lines 34  "- Depende también de: #10 (la montura sale del inventario del Depósito, TC-HORSE-01)."
append_lines 148 "- El mapa de #29 se congela al cerrar este Issue (decisión 04-11); #29 no se reabre." \
                 "- Los movimientos del jinete y de la marcha forzada se leen de los datos de 03; no depende de #30 ni de #34."
append_lines 62  "- Añadir el caso de integración del aura real de Micaela en TC-WORK-02, TC-PROD-01/02 y TC-RAT-08 (en S3 se probaron con una aura simulada)."

# ---------------------------------------------------------------- resumen
echo
echo "================ RESUMEN ($([[ $APPLY == 1 ]] && echo APLICADO || echo PRUEBA)) ================"
echo "Issue A: ${ISSUE_A:-—}   ·   Issue B: ${ISSUE_B:-—}"
echo "Creados:"; (( ${#CREATED[@]} )) && printf '  - %s\n' "${CREATED[@]}" || echo "  (ninguno)"
echo "Editados:"; (( ${#EDITED[@]} )) && printf '  - %s\n' "${EDITED[@]}" || echo "  (ninguno)"
echo "Omitidos (ya estaban):"; (( ${#SKIPPED[@]} )) && printf '  - %s\n' "${SKIPPED[@]}" || echo "  (ninguno)"
[[ $APPLY == 1 ]] || echo "Fue una prueba: no se cambió nada. Ejecuta con --apply para aplicar."
