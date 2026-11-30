# Sprint 4 — Combate, IA y reclutamiento

| | |
|---|---|
| **Fechas** | **jue 29 oct – mié 11 nov 2026** (14 días) |
| **Objetivo del sprint** | *El ejército rebelde combate contra una IA realista que solo ve lo que su visibilidad le permite, recluta en los pueblos, se oculta con exploradores y en bosques, y usa a sus líderes.* **Arte:** *elenco completo (caballos, realistas, explorador) e ilustraciones de final.* |
| **Hitos** | **M3 — Ejército y enemigo** (mié 11 nov) · `v0.3.0` · **A2 — Elenco completo** |
| **Planning** | jue 29 oct · **Review + retro** mié 11 nov |
| **Milestone de GitHub** | `Sprint 4 — Combate, IA y reclutamiento` (vence 11 nov) |

> Estado: **planificado**; se ajusta en la planning del 29 oct. 🟡 Extensión solo entra si M3 se cumple el 11 nov.

## Backlog del sprint

| ID | Título (= título del Issue) | Tipo | Est. | Prio | Criterios / pruebas |
|---|---|---|:-:|:-:|---|
| US-18 | `feat(combat): combate determinista con modificadores, recarga y retirada` | Dominio | L | P0 | Fórmula y modificadores de `03_Balance` §9 como datos; previsualización; recarga del mosquete rebelde; 0 PV → se retira → **TC-COMB-01…16** |
| US-20 | `feat(ai): IA realista con visibilidad propia y refuerzos pasivos` | Dominio + Aplicación | L | P0 | Guarnición, patrulla, vigía y alerta, ataque; solo conoce lo que ve (I21); refuerzos de Oropesa y Paruro cada 8 turnos, tope 3; velocidad del turno realista → **TC-AI-01…09, TC-AI-11** · #59 añade TC-AI-12 (mínimo 4; `14_Diseno_de_IA` §3 y §14) |
| #157 | `feat(ai): alineación de pueblos, columnas y habilidades de Pumacahua` | Dominio | L | P0 | Alinear pueblos neutrales (§5), columna a Tungasuca (§6), *Llamar a los pueblos* y *Última defensa* de Pumacahua (§8), *Última defensa* de Micaela (§9.1) y líder a 0 PV (§10) de `14_Diseno_de_IA`; depende de #59, #62 y US-21 (#63) → **TC-AI-13…24, TC-LEAD-08 (actualizado)** |
| US-31 | `feat(vision): ocultación del explorador y del bosque` | Dominio + Vista | M | P0 | *Ocultarse* con víveres; se revela a 1 casilla, al atacar o al forrajear (solo ese turno); bosque oculta a ambos bandos; vigía detecta a 2 → **TC-HIDE-01…15** |
| US-19 | `feat(recruitment): reclutamiento por contacto y pueblos aliados` | Dominio | M | P0 | Neutrales visibles al explorar; contacto recluta 1; marcha a Tinta +2; pueblo aliado envía 1 cada 5 turnos → **TC-REC-01…04, TC-ACT-06** |
| US-25 | `feat(leaders): líderes, auras y habilidades` | Dominio | L | P0 | Túpac Amaru a pie / a caballo, Micaela 3 modos, Tomasa "Convocar", Pumacahua, Avilés; auras al inicio del turno → **TC-LEAD-01…12, TC-REC-05, TC-AI-10** |
| US-21 | `feat(territory): control territorial y bordes de asentamiento` | Dominio + Vista | M | P0 | Rebelde / Realista / Neutral / Neutral aliado con color + forma (DA-54) → **TC-CTRL-01, TC-CTRL-02, TC-CTRL-04…07** |
| US-23 | `feat(anim): Animator conectado a los estados de la unidad` | Presentación | M | P0 | `idle`, `walk`, `work`, `attack_melee`, `retreat`, `ride`; nunca animación de muerte → **TC-3D-02, TC-3D-03** |
| #146 | `feat(map-editor): renombrar el id de un pueblo conservando su zona` | Dominio + Editor | S | P1 | Cambiar el id conserva casillas, zona y campos del pueblo y genera `place.<id>`; el nuevo id no puede repetirse; desbloquea D-04 (#29) → **TC-MAP-22** |
| #151 | `chore(scene): armar la escena principal Main con el mapa del escenario` | Escena (Unity) | S | P0 | Copiar a `Main.unity` lo de `Sandbox_Escenario` (mapa, unidades, HUD, panel) sin las teclas de prueba T/Y/G ni los botones de sandbox, y ponerla en Build Settings; el agente de código solo separa por código lo que haga falta. Listo **antes de la build de M4 (22-11)** y de que US-32 (#92) conecte el menú. Arrastre de M1 (el `v0.1.0` salió con `Sandbox_Escenario`) |
| #29 | `data(map): mapa del escenario en greybox y prueba de recorrido` — **D-04 (arrastre de S2)** | Datos | M | P0 | Pintar y medir el caso (a) de TC-MAP-14 con movimiento 2 y 3 y TC-3D-05; (b), (c) y (d) cuando exista la prueba de recorrido ampliada (Issue aparte). Cuenta como capacidad usada del Sprint 4 |

**Total P0 de código:** ≈ **13 días-persona**; el margen se usa para ajustar el balance del combate con el mapa real.

## Pista de arte 3D (A2 — elenco completo, mié 11 nov)

| ID | Título (= título del Issue) | Horas | Prio |
|---|---|---:|:-:|
| ART-U12 | `art(animales): caballo y rig` | 8 | P0 |
| ART-U14 | `art(animales): montura y marcador de caballo suelto` | 1,5 | P0 |
| ART-U16 | `art(animales): burro/mula con alforjas` | 4 | P0 |
| ART-U04 | `art(unidades): milicia realista` | 2 | P0 |
| ART-U05 | `art(unidades): auxiliar indígena con distintivo de curacazgo` | 2,5 | P0 |
| ART-U06 | `art(unidades): caballería realista` | 1 | P0 |
| ART-U07 | `art(unidades): tropa regular de Lima` | 2 | P0 |
| ART-U20 | `art(lideres): Mateo Pumacahua` | 1,5 | P0 |
| ART-U21 | `art(lideres): Gabriel de Avilés` | 1,5 | P0 |
| ART-B12 | `art(edificios): establo` | 2,5 | P0 |
| ART-U27 | `art(props): equipo de explorador` | 1 | P0 |
| ART-U28 | `art(unidades): marcador de oculto y revelado` | 1 | P0 |
| ANI-H09 | `art(anim): humano ride (pose montada)` | 1 | P0 |
| ANI-C01 | `art(anim): caballo idle` | 1,5 | P0 |
| ANI-C02 | `art(anim): caballo walk` | 2,5 | P0 |
| ANI-C03 | `art(anim): caballo retreat` | 1 | P0 |
| ILL-01 | `art(ilustraciones): final 1 histórico` | 3 | P0 |
| ILL-02 | `art(ilustraciones): final 2 rápido y decidido` | 3 | P0 |
| ILL-03 | `art(ilustraciones): final 3 la batalla del Cusco` | 3 | P0 |
| ANI-H06 | `art(anim): humano attack_ranged` | 2 | P1 |
| ANI-H07 | `art(anim): humano hit` | 1 | P1 |
| ANI-C04 | `art(anim): caballo hit` | 1 | P1 |
| ANI-M01 | `art(anim): ajuste de clips para burro/mula` | 1 | P1 |
| **Total** | | **48,5 h** (P0 43,5 · P1 5) | ≈ 3,5 h/día |

## Definición de "M3 cumplido" (demo del 11 nov)
1. Se juegan las fases 1 y 2: explorar, reclutar, abastecer y combatir contra guarniciones y patrullas realistas.
2. Un explorador oculto pasa junto a una posición realista sin ser visto; al forrajear se revela ese turno.
3. La IA no ataca lo que no ve (I21) y recibe refuerzos de Oropesa y Paruro hasta que se toman.
4. Las auras de los líderes se ven y se aplican al inicio del turno.
5. Pruebas del sprint en verde; build `v0.3.0` en `main`.

## Review y retrospectiva (completar el 11 nov)

| Historia | Estado | Nota |
|---|---|---|
| #65 · Caballo y rig (ART-U12) y #66 · Montura (ART-U14), PR 1 | ✅ entregado el 29-11, 18 días después de finalizado el Sprint 4 | **Horas reales: 3 h (estimado: 9,5 h, 8 + 1,5).** Rig de afk.ai (37 huesos, excepción aprobada) en lugar del rig a mano; tres pelajes como prefabs; montura y cuerda; alforjas llena y vacía apagadas para #35. Tris del ensillado: 1 150 (tope ≤ 1 250 y jinete ≤ 3 500, excepción del 29-11). Animaciones idle, walk y run en el sitio. EditMode en verde. **Queda para el PR 2:** el icono de herradura (#66) y los clips (#78, #79, #80 y #86). La vista en el mapa la integra #34 |
| #66 · Herradura y #78, #79, #80, #86 · Clips del caballo, PR 2 | ✅ entregado el 29-11, 18 días después de finalizado el Sprint 4 | **Horas reales: 0,5 h (estimado: 6 h de clips: idle 1,5 + walk 2,5 + retreat 1 + hit 1; más 2 h del gallop P2; la herradura iba dentro de las 1,5 h de ART-U14).** Herradura `UI_marcador_caballo.png`, blanca y tintable. idle (#78) y walk (#79) de afk.ai; run cubre el gallop (ANI-C05) y es el movimiento entre casillas; walk queda reservado para G10. Retirada (#80): giro y fundido, sin clip, en #58. Golpe (#86): **movido al backlog post-curso**; mientras tanto, un destello en código en Carmín apagado, en #58 |
| #74 · Establo (ART-B12) | ✅ entregado el 29-11, 18 días después de finalizado el Sprint 4 | **Horas reales: pendiente de anotar (estimado: 2,5 h).** `PF_Bld_Establo_01`: techo de teja sobre corral con pesebre, ~500 tris, ~5 × 5 m de huella y ~3 m de alto; corral abierto con `anchor_flock_01…06` en el suelo. Mira a +Z, sin errores en consola. Adelantado al Sprint 3 por el flocking de caballos. **Decisión del Planificador (29-11):** los caballos del establo heredan `buildingVisualScale` (07 §6.1.2b) y el corral abierto mínimo pasa de 2 × 2 a 3,5 × 3 m; el establo no lleva hijo `anchor_center` (corrección de redacción del Issue) |

| ¿Qué funcionó? | ¿Qué no funcionó? | Acción (dueño) |
|---|---|---|
| | | |
