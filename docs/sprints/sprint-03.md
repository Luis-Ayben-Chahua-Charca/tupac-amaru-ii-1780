# Sprint 3 — Economía y logística

| | |
|---|---|
| **Fechas** | **jue 15 – mié 28 oct 2026** (14 días) |
| **Objetivo del sprint** | *El jugador equipa comuneros, los pone a trabajar en bucle, fabrica, abastece al ejército con raciones y arrieros, y usa caballos.* **Arte:** *props, distintivos, líderes rebeldes y edificios de la economía.* |
| **Hitos** | **M2 — Economía y logística** (mié 28 oct) · `v0.2.0` · A2 (1.ª parte) |
| **Planning** | jue 15 oct · **Review + retro** mié 28 oct |
| **Milestone de GitHub** | `Sprint 3 — Economía y logística` (vence 28 oct) |

> Estado: **En curso desde el 5-11 (arrastre).** El docente acepta el avance hasta donde se llegue; se prioriza el proceso. Se trabaja en el orden de la tabla «Orden de trabajo y responsables».
> Estimación: **S** ≤ ½ día · **M** ≈ 1 día · **L** 2–3 días. Capacidad: ~28 días-persona, menos ~6 de arte ≈ **22 de código**.

## Backlog del sprint

| ID | Título (= título del Issue) | Tipo | Est. | Prio | Criterios / pruebas |
|---|---|---|:-:|:-:|---|
| — | `feat(text): catálogo de textos por clave` | Datos | S | P0 | `TextCatalog`: `ScriptableObject` en `Data` con entradas {clave, texto} y parámetros `{n}`, `{pueblo}`…; el contenido se **copia a mano** desde `04_Guion` (E-*, TT-*, `ui.*`, `res.*`, `place.*`), que sigue siendo la fuente de autor; prueba EditMode: toda `textKey` usada en un `.asset` existe en el catálogo; una clave faltante se muestra como ⟦clave⟧, también en la build (decisión 31-10); generarlo desde `04` queda para después del curso. **Va antes de US-11** (decisión 31-10) |
| US-10 | `feat(resources): 5 recursos, reserva general e inventario del Depósito` | Dominio | M | P0 | Comida, Madera, Metal, Pólvora, Textiles con topes; objetos en el Depósito; nunca negativos; **reserva por facción** (`ResourcePool` indexado por `Faction`; en el MVP solo la rebelde tiene datos, decisión 24-10) → **TC-RES-01, TC-RES-04…08, TC-INV-05 (parte I2)** |
| US-09 | `feat(economy): órdenes de producción y trabajo en bucle` | Dominio | L | P0 | `ProductionOrder` (`totalTurns` fijado al iniciar, recursos descontados al iniciar); `TileWork` (progreso en la casilla, `yieldSnapshot`, un trabajador, progreso perdido si se va); tala con hacha y stock finito; **recolección de frutales** (cualquier unidad, a su carga, stock 12, sin abandono; decisión 14-10); carga de la unidad (tope 8; consumo y abandono en US-13, decisión del humano, 26-11) → **TC-ACT-02…05, TC-WORK-01…13** |
| US-13 | `feat(logistics): raciones, abandono, forrajeo y marcha forzada` | Dominio | L | P0 | Abastecido / Desplegado / Sin víveres; el abandono solo se reinicia con abasto del mando; retiro a 4 → **TC-RAT-01…11, TC-WORK-14, TC-ACT-07** (movidas de US-09, decisión del humano, 26-11) |
| US-14 | `feat(buildings): edificios con lista de habilidades` | Dominio + Datos | L | P0 | Depósito, Herrería, Chacra, Corral, Obraje, Casa del corregidor, Establo, Tambo, Iglesia (visual) → **TC-BLD-01** |
| US-15 | `feat(items): equipar y fabricar objetos` | Dominio + Datos | L | P0 | Recetas de `03_Balance` §7.7 (incluidos hacha y equipo de explorador); equipar en el Depósito o a 1 casilla · Prueba EditMode: todo id de objeto del Depósito inicial existe como `ItemDefinition` · ProductionOrder (ranuras, recursos al iniciar, totalTurns fijo, entrega al Depósito; movida de US-09, decisión 26-11); base ItemDefinition; 1 cambio de equipo por turno; bloqueo de órdenes de una unidad Ocupada (parte «Ocupada» de TC-CMD-02, movida de #9, decisión 26-11) → **TC-UNIT-03, TC-UNIT-05, TC-PROD-01…05, TC-PROD-07, TC-PROD-08, TC-PROD-09** |
| US-22 | `feat(ui): paneles de unidad, casilla, Depósito y producción` | UI | L | P0 | Según los wireframes de D-02; órdenes nuevas en el panel de órdenes (Trabajar, Equipar, Forrajear…) |
| US-16 | `feat(horses): caballos como entidad` | Dominio | L | P0 | En establo / montado / suelto; ensillar, montar, desmontar, reata (2), captura, cría → **TC-HORSE-01…09** |
| US-17 | `feat(logistics): arriero, Repartir y encargo de pólvora` | Dominio | M | P0 | Comunero + alforjas + animal de carga; carga 20; Repartir; encargo en el Tambo (1 a la vez) → **TC-ARR-01…07** |
| D-05 | `docs(ai): diseño de la IA realista` | Docs | S | P0 | Árbol de decisiones, parámetros, **visibilidad propia y ocultación** (P-03 §2.4) |
| #149 | `feat(map-editor): el pincel de recursos no rompe edificios` *(movido de S4 el 5-11)* | Dominio + Editor | S | P1 | El pincel de recursos ya existe desde #27 (US-12); esto añade la protección de los edificios: no se puede cambiar ni borrar el recurso que un edificio pide (`requiredWorkKind`) y se rechaza con la razón `placement.missingResource` → **TC-MAP-23** |

**Total P0 de código:** ≈ **18–19 días-persona** frente a ~22 disponibles (US-15 pasó de M a L el 26-11 al recibir ProductionOrder). Si M2 se atrasa: US-16 sin reata, captura ni cría; US-17 sin encargo (stock fijo).

## Orden de trabajo y responsables (5-11)

| # | Issue | Quién | Depende de | Por qué en este orden |
|:-:|---|---|---|---|
| 1 | #36 D-05 diseño de la IA realista | Tú + Planificador | — | Es corto y sin dependencias. Hay que tenerlo antes de la IA (#59, S4) |
| 2 | #10 US-10 recursos, reserva e inventario del Depósito | 🤖 Agente | #1 ✅, #4 ✅, #8 ✅ | La base de la economía. Lo usan #31, #32, #9, #30, #34 y #33 |
| 3 | #149 pincel de recursos de casilla | 🤖 Agente | #27 ✅, #29 ✅ | Protege los edificios al pintar recursos; el pincel ya existía desde #27 |
| 4 | #52 ART-B09 depósito · #53 ART-B03 herrería | Design Master | — | Los dos edificios que necesitan #31 y #32 para probar equipar y fabricar |
| 5 | #154 pintar la capa de recursos (02 §4.1) | Design Master | #27 ✅ (el pincel ya existe) | Puede empezar ya; #149 solo añade la protección de los edificios |
| 6 | #31 US-14 edificios | 🤖 Agente → Tú (.asset, colocar en el mapa) | #10, #29 ✅ | Aporta los lugares y las habilidades que usan #32, #9, #30, #34 y #35 |
| 7 | #49 ART-B02 chacra · #54 ART-B13 corral · #55 ART-B10 obraje | Design Master | 4 | Siguen el estilo de depósito y herrería, y acompañan al trabajo en bucle. Incluye los props de cultivo (ART-T23, subido a P0) y su colocación por código en TileView, que la hace el agente de código en la misma rama (decisión del humano, 26-11) |
| 8 | #32 US-15 equipar y fabricar | 🤖 Agente | #10, #31 | La taclla, el hacha y las alforjas tienen que existir antes del trabajo y del arriero |
| 9 | #37 ART-U11 · #38 ART-U13 · #39 ART-U15 | Design Master | #21 ✅ | Las props que se equipan desde #32 |
| 10 | #9 US-09 producción y trabajo en bucle | 🤖 Agente | #10, #31, #32, #154 | Lo más largo del sprint. Usa una aura de Micaela simulada; la integración real llega con #62. Usa el bloqueo de Ocupada de #32. Incluye el rendimiento del corral (03 §7.5): corral de Tinta (variante de datos) +4 Comida y +2 Textil por ciclo; rebaño fuera de la ciudad +4 Comida (decisión 26-11). Usa ProductionOrder de #32 (decisión 26-11) |
| 11 | #46 ANI-H03 work | Design Master | #22 ✅ | La animación del trabajo en bucle |
| 12 | #30 US-13 raciones y logística | 🤖 Agente | #10, #31, #8 ✅ | Necesita el Depósito y las zonas de abastecimiento. TC-RAT-08 usa la aura simulada. Recibe la ración y los estados de Z4 |
| 13 | #40 ART-U09 estandartes · #41 ART-U10 anillos de estado | Design Master | #21 ✅ | Muestran los estados que introduce #30 |
| 14 | #34 US-16 caballos | 🤖 Agente | #10, #31, #32 | Necesita el Establo, la montura como objeto y el inventario del Depósito (TC-HORSE-01) |
| 15 | #35 US-17 arriero | 🤖 Agente | #30, #32, #34, #31 | Reúne alforjas, animal de carga, Repartir y el Tambo |
| 16 | #57 ART-B06 · #56 ART-B11 · #50 ART-B04 · #51 ART-B15 | Design Master | — | Arte sin dependencias, mientras avanza el código. #51 cierra A1 |
| 17 | #33 US-22 paneles de unidad, casilla, Depósito y producción | 🤖 Agente → Tú (vista final) | #10, #31, #32, #9, #30 | Va al final porque muestra todo lo anterior. Incluye el tooltip de casilla y lo que salió de Z4 |
| 18 | #42 ART-U17 · #43 ART-U18 · #44 ART-U19 · #45 ART-U22 | Design Master | #21 ✅ | Las reglas de los líderes son de #62 (S4), así que pueden esperar |
| 19 | #47 ANI-H04 · #48 ANI-H05 | Design Master | #22 ✅ | Las usa el combate (#58, S4) |
| 20 | #155 build v0.2.0 → M2 | Tú | todo lo anterior | Cierra el sprint con EditMode en verde en Unity y dotnet test |

> Aura de Micaela en TC-WORK-02, TC-PROD-01/02 y TC-RAT-08: simulada en S3; integración real en #62. Fuera de esta tabla (S4, sin dependencias abiertas): #148 y #141.

## Pista de arte 3D (A2, 1.ª parte · mié 28 oct)

| ID | Título (= título del Issue) | Horas | Prio |
|---|---|---:|:-:|
| ART-U11 | `art(props): armas de mano (lanza, huaraca, mosquete)` | 2 | P0 |
| ART-U13 | `art(props): herramientas (taclla, lazo, martillo, pico, hacha, alforjas)` | 2,5 | P0 |
| ART-U15 | `art(unidades): distintivos de profesión` | 1,5 | P0 |
| ART-U09 | `art(unidades): estandartes y forma de bando` | 2 | P0 |
| ART-U10 | `art(unidades): anillos y marcadores de estado` | 2 | P0 |
| ART-U17 | `art(lideres): Túpac Amaru II` | 2 | P0 |
| ART-U18 | `art(lideres): Micaela Bastidas` | 2 | P0 |
| ART-U19 | `art(lideres): Tomasa Tito Condemayta` | 1,5 | P0 |
| ART-U22 | `art(lideres): marcador de aura` | 1 | P0 |
| ANI-H03 | `art(anim): humano work` | 2 | P0 |
| ANI-H04 | `art(anim): humano attack_melee` | 2 | P0 |
| ANI-H05 | `art(anim): humano retreat` | 1,5 | P0 |
| ART-B02 | `art(edificios): chacra` | 2 | P0 |
| ART-B04 | `art(edificios): pueblo` | 3,5 | P0 |
| ART-B15 | `art(edificios): casa colonial genérica (placeholder)` | 2 | P0 |
| ART-B09 | `art(edificios): depósito` | 2,5 | P0 |
| ART-B03 | `art(edificios): herrería` | 3 | P0 |
| ART-B13 | `art(edificios): corral` | 1,5 | P0 |
| ART-B10 | `art(edificios): obraje` | 2,5 | P0 |
| ART-B11 | `art(edificios): casa del corregidor` | 2,5 | P0 |
| ART-B06 | `art(edificios): tambo` | 2 | P0 |
| **Total** | | **43,5 h** | ≈ 3,1 h/día |

## Definición de "M2 cumplido" (demo del 28 oct)
1. Equipar un comunero en el Depósito y asignarlo a una chacra: trabaja en bucle y entrega comida cada 3 turnos.
2. Fabricar un objeto en la Herrería: "Listo en N turnos" se cumple exactamente.
3. Una unidad desplegada consume de su carga; sin víveres se mueve 1 casilla; el abandono sube y a 4 se retira.
4. Un arriero reparte raciones y reinicia el abandono; un caballo se monta, se desmonta y queda suelto.
5. Test Runner y `dotnet test` en verde con los TC del sprint; build `v0.2.0` en `main`.

## Review y retrospectiva (completar el 28 oct)

| Historia | Estado | Nota |
|---|---|---|
| #34 · Caballos como entidad (US-16) | 🔄 en curso desde el 29-11 | **La reata pasa a #35** (decisión del humano, 29-11): necesita al arriero; #34 deja el estado `Led` en el registro. No es un recorte: cambia de Issue dentro del S3. **Lista de caballos sueltos (13 §256) → #33** (Planificador, 29-11, Q15); la herradura con riesgo de captura y el clic derecho *Montar* (TC-CMD-06) sí entran en #34. **Bucle montar/desmontar cerrado tras la prueba del humano** (29-11, Q16): montar exige movimiento > 0 y no se desmonta en el turno en que se montó (TC-HORSE-13). **Montar deja `mountMoveBonus` (2)** para alcanzar un caballo y huir (decisión del humano, 29-11); la Carga cuenta solo las casillas hechas a caballo (decisión del humano, 29-11; TC-HORSE-14, se implementa en #58) |
| #179 · Flocking del Establo y unidades como grupo (G10 fase 1 + G9) | 🔄 en curso desde el 29-11 | Solo vista. Decisiones del Planificador (29-11): PV de una fuente que hoy da el máximo (el daño llega con #58) y F9 para forzarlos (TC-3D-22); bool `Work` para el clip de #46; 1 figura a caballo hasta tener el jinete; variantes `PF_Unit_Comunero_01/_02` por hash; las figuras que sobran caminan y se encogen (provisional hasta el fundido de #58); `FlockSettings` con valores [D] para afinar en Unity. Optimización de la figura de grupo y TC-3D-05: del humano. **Escalas (decisión del humano, 30-11):** `unitVisualScale` baja de 0,5 a 0,30; los líderes usan `leaderVisualScale` 0,35 (lista provisional `leaderUnits` hasta #62); todos los caballos (sueltos, montados y del corral) miden lo mismo; los edificios pueden tapar a las unidades (backlog C4). El Design Master optimizó el comunero (~1 290–1 320 tris por figura). Velocidades ajustadas a la escala 0,30: `unitMoveSpeed` 1,2 m/s, `maxAnimatorSpeed` 2,5 y figuras del grupo a 1,38 m/s (decisión del humano, 30-11). Corral del establo ampliado (6,25 × 6,26 m de huella). **Bug abierto BUG-001 (el humano cierra #179 con él anotado, 30-11; causa: `unit_caballo.fbx` solo trae la toma Idle; se corrige en #35; ficha en `docs/bugs/BUG-001_caballos-corral-walk.md`):** los caballos del corral parecen caminar hacia atrás y no se ve `walk`. Descartado: orientación (raíz y modelo miran a +Z) y `AC_Caballo`. Hipótesis: anclajes muy juntos en el mundo (~0,64 × 0,25 m) para un caballo de ~0,66 m, que frena antes del umbral de `walk` (35 % de `maxSpeed`) y se desliza en idle. Para retomarlo: registrar la distancia al objetivo y la velocidad máxima por tramo (`FlockView.Log States`), probar con dos anclajes en esquinas opuestas y mirar la ventana Animator en Play |
| #154 · Capa de recursos del mapa | ✅ entregado el 26-11, entregado 29 días después de finalizado el Sprint 3 | **Horas reales: 1 h (estimado: S).** Recursos pintados con el pincel de #149: 40 cultivos (20 maíz, 10 papa, 6 quinua, 4 trigo [B]), 9 chacras construidas, 2 corrales (Corral de Tinta en (31,22), fuera de la zona de ciudad; movido a (31,21) en #31, decisión del humano del 26-11), 5 ovejas, 2 vacas, 5 llamas/alpacas, 5 vizcachas, 4 frutales y 85 bosques (stock 30; 8 corregidos en el .asset a mano por orden del humano). **Cambios de terreno y relieve (decisión del humano, aceptada por el Planificador el 26-11):** 211 casillas de terreno (97 de pradera a puna, 90 de pradera a valle, 24 de valle a puna) y 21 de relieve (10 de plano a colina, 11 a montaña). Cantidades distintas de las de 02 §4.1: los cultivos sin chacra son decorativos hasta E2, y los 84 bosques son el primer punto del playtest. **Pruebas repetidas:** TC-MAP-14 (a), con movimiento 3 y factores 0,75: **8 turnos** hasta el Cusco ✅ (rango 7–10). TC-3D-05: **126 FPS mínimo y 65 k tris** ✅ (≥ 60 FPS, ≤ 300 k). Validador sin errores y EditMode 1145 en verde. Decisiones del 26-11: sin recursos ni edificios de producción en terreno Ciudad/pueblo; se abre DA-63 (balance de comida). Arreglo del pincel de edificio en zona de pueblo (9e26c12, agente de código) en esta misma rama |
| #39 · Distintivos de profesión (ART-U15) | ✅ entregado 29-11 (después de finalizado el Sprint 3) | **Horas reales: 1,5 h (estimado: 1,5 h).** TC-3D-20 ✅, EditMode en verde, TC-3D-05 ≥ 120 FPS. La formación militar (solo realistas) usa el color ámbar y lleva icono (decisión del humano, 29-11). **Alcance añadido (29-11):** el tinte de la prenda de cabeza en el juego (`ProfessionDefinition.garmentColor`, `GarmentTint`, `UnitView`) y el icono en Z4 (`ProfessionDefinition.icon`). El código lo escribió el Design Master porque el agente de código no estaba activo (AGENTS §1); 4 pruebas EditMode (`GarmentTintTests`). 5 iconos `UI_profesion_*` |
| #38 · Herramientas (ART-U13) | ✅ entregado el 28-11, 31 días después de finalizado el Sprint 3 | **Horas reales: 1 h (estimado: 2,5 h).** Taclla, lazo, martillo, pico, hacha y alforjas con el mecanismo de #37. Tris: hacha 64, taqlla 70, martillo 50, pico 74, alforja 46 y lazo 140. **Alcance añadido (28-11):** hueso opcional por equipamiento (`_handBone`, código del agente de código). El lazo va al hombro (`mixamorig:LeftShoulder`); las alforjas quedaron en la mano por decisión del humano, porque se leen mejor. TC-3D-19 comprobado por el humano. TC-3D-05: pendiente de anotar |
| #37 · Armas de mano (ART-U11) | ✅ entregado el 28-11, 31 días después de finalizado el Sprint 3 | **Horas reales: pendiente de anotar (estimado: 2 h).** Lanza 40 tris, huaraca 140 y mosquete 170 (un poco sobre el límite de 150 de `07` §5.2). Ajuste en la mano en el `Visual` de cada prefab (lanza y huaraca girados 180°). EditMode: 1298 en verde. Las unidades realistas aún usan el placeholder sin rig: la vista avisa una vez («no tiene el hueso») y no muestran arma hasta su modelo (ART-U07). El Issue sumó **mostrar el arma en la mano** (decisión del humano, 28-11): `EquipmentDefinition._handProp`, el hueso de la mano como dato y `UnitView.SetHandProp` con `UnitLoadoutChanged`; la parte C# la hace el agente de código en la misma rama. **Alcance añadido (decisión del humano, 28-11):** las escalas visuales pasan a un dato por categoría (`unitVisualScale`, `buildingVisualScale`; la de fauna va con G10) que la vista aplica al instanciar, con los prefabs a 1; los props heredan la escala de la unidad. TC-3D-05, TC-3D-18 y TC-3D-19: pendientes |
| #54 · Corral (ART-B13) + Corral de Tinta (ART-B13b) | ✅ entregado el 28-11, 31 días después de finalizado el Sprint 3 | **Horas reales: 1 h del corral (estimado: 1,5 h); variante: pendiente de anotar (estimado: 1 h).** Variante `PF_Bld_Corral_Tinta_01`: vellones, tendal y estaca con alforjas; 800 tris; 4,99 × 4,74 m; ranura 1 en las alforjas y las mantas; fuente en `bld_corral.blend`. Se ve en el mapa en (31,21). Corral: pirca, tranquera, cobertizo, abrevadero y fardos; 436 tris; 4,86 × 4,63 m; ranura 1 en las mantas y el nudo de los fardos; sin animales (G10). **Alcance añadido (decisión del humano, 28-11):** variante visual del Corral de Tinta (en (31,21), junto a Tinta; se movió en #31). El Issue incluye el arreglo de la niebla en los edificios (bug de #49). TC-3D-05: pendiente de anotar; TC-3D-18: comprobado por el humano |
| #42, #43, #44 · Líderes Túpac Amaru II, Micaela Bastidas y Tomasa Tito (ART-U17, U18, U19) | ✅ entregados el 04-12, 37 días después de finalizado el Sprint 3 | **Horas reales: 3 h, 1 h por líder (estimado: 5,5 h = 2 + 2 + 1,5).** Un FBX y un prefab por líder (`PF_Unit_Tupac_Amaru`, `PF_Unit_Micaela_Bastidas`, `PF_Unit_Tomasa_Tito`), Humanoid con `AC_Humano`; 990, 1 514 y 1 475 tris; una sola ranura (excepción, decisión del humano, 30-11); disco solar de Túpac Amaru II como [B] (DA-10). Pesos corregidos con `docs/guias/blender_lideres_pesos.py` y `blender_lideres_lados.py` (el Mirror dejaba las dos mitades en los huesos Left). **Pendiente:** en el mapa salen con la escala de líder (0,35) cuando existan sus unidades (`leaderUnits`, #62); los prefabs quedan a escala 1 |
| #55 · Obraje (ART-B10) | ✅ entregado el 26-11, 29 días después de finalizado el Sprint 3 | **Horas reales: 1,5 h (estimado: 2,5 h).** Taller bajo techo de ichu con telar, rueca, tendales, lana y tinas de tinte; pirca baja; 1 350 tris; planta de 4,81 × 4,62 m y 2,73 m de alto. Ranura 1 de alineación en las telas. Las tinas usan celdas ajenas a los colores de bando [D] (se evitó el rojo y el azul, que se confundían con la terracota y el índigo). Prefab `PF_Bld_Obraje_01` con `Visual` a 0,24, asignado en `obraje.asset`. De paso, los prefabs de edificio pasan a mayúscula inicial (`PF_Bld_Chacra_01`, `PF_Bld_Deposito_01`, `PF_Bld_Herreria_01`; los guid no cambian) |
| #49 · Chacra (ART-B02) + props de cultivo (ART-T23/T24) | ✅ entregado el 26-11, 29 días después de finalizado el Sprint 3 | **Horas reales: 6 h (estimado: 2 h + 2 h de props).** Props de cultivo: maíz 156 tris, papa 123, trigo 220 y quinua 200 (bajada desde 500 para entrar en el presupuesto de props de `07`, 20–200; el trigo queda un 10 % por encima). Celda nueva Flor de papa `#660BF0` (decisión del humano). TC-3D-05: **101 FPS mínimo** ✅. EditMode: 1251 en verde. Los edificios conservan el frente de su modelo (decisión del humano); el giro al azar va como propuesta al backlog. El Issue sumó la **vista de edificios en el mapa** (decisión del humano, 26-11): `BuildingDefinition.visualPrefab`, el edificio en `anchor_center` mirando a +Z, las plantas en `anchor_crop_NN` de la chacra y las casillas con edificio sin props en `anchor_decor`. Código del agente de código en la misma rama. TC-3D-05 con todos los edificios visibles: pendiente |
| #53 · Herrería (ART-B03) | ✅ entregado el 13-11 | **Horas reales: 2 h (estimado: 3 h).** Herrería con fragua, yunque, fuelle y chimenea; 1 263 tris; planta de 4,8 × 4,5 m. Ranura 0 estática (yunque, chimenea y moldes en Gris oscuro) y ranura 1 alineación (paño de la mesa y jarrones, decisión del Planificador). Hijo opcional `Activo` (la brasa), desactivado por defecto, que el código activará con una orden en curso; el contador de turnos es ART-B08. Celdas nuevas de paleta: Naranja fuego y Marrón madera (el naranja se avivó a `#F13C14` y el Planificador queda informado). Escala 0,24 en el `Visual` |
| #52 · Depósito (ART-B09) | ✅ entregado el 11-11 | **Horas reales: 8 h (estimado: 2,5 h).** Galpón con colca, cajas, sacos y carretilla; 1 221 tris; planta de 5 × 4,5 m. Ranura 0 estática y ranura 1 alineación (puertas, cajas y sacos, por encima del ~20 % orientativo: criterio visual del humano, aceptado); techo sin tinte. Prefab `PF_Bld_deposito_01` con `Visual` a **0,24**: decisión del Planificador del 11-11 (revisada; sustituye a la de 0,4), con huella ≤ 6,5 m y sin altura mínima. La escala se confirma en ART-B15 |

| ¿Qué funcionó? | ¿Qué no funcionó? | Acción (dueño) |
|---|---|---|
| | | |
