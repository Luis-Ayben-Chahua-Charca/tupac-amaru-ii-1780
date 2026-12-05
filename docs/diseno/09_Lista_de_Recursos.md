# 09 — Lista de Recursos (Asset List)
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.2 · **Estado:** 🟡 inventario 3D low-poly actualizado al diseño v2.0 y a P-03 (30-09-2026); ningún recurso producido
**Depende de:** `07_Biblia_de_Arte`, `08_Identidad_Sonora`, `01_GDD`, `03_Balance`

> Este es un **inventario vivo**. Se diseñó para pasarse después a hoja de cálculo (columnas idénticas). Actualizar la columna *Estado* durante cada sprint.
> **Estados:** ⬜ Pendiente · 🟦 En curso · 🟨 En revisión · ✅ Listo · ⛔ Bloqueado · ~~tachado~~ Obsoleto (se conserva el ID para no reutilizarlo)
> **Prioridad:** **P0** imprescindible para el MVP · **P1** deseable (hay placeholder) · **P2** si sobra tiempo · *(v2.2: los antiguos **P1 ⬇** vuelven a P0 con el nuevo plazo, §10.2)*
> **Nivel de alcance:** 🟢 Núcleo (entrega) · 🟡 Extensión (solo si M3 se cumple el 11 nov) · 🔵 Futuro (después del curso)
> **Responsable:** por asignar (`DA-08`).
> **Horas est.:** estimación de producción (modelado + UV + rig/animación + integración en Unity) para planificar la **pista de arte** (`10_Plan_de_Produccion` §3b). Se compara contra las horas reales en cada review de sprint.
> **Sprint:** S2 = A1 (mié 14 oct) · S3 = A2 parte 1 (mié 28 oct) · S4 = A2 (mié 11 nov, elenco completo) · S5 = A3 (dom 22 nov, congelamiento de arte); entrega lun 30 nov. El plan por sprint está en §9.
> **v2.0:** los sprites 2D se reemplazan por modelos 3D low-poly (`07_Biblia_de_Arte` v2.0). La UI sigue siendo 2D.
> **v2.1: integra P-01 y P-02** (diseño v2.0): unidad = comunero + equipamiento + montura + profesión (sin mallas por tipo de unidad), caballos y burro/mula, casilla por capas (relieve y cobertura), fauna andina, edificios nuevos, bordes de asentamiento (DA-54), caminos procedurales, líderes, ilustraciones de final obligatorias y cinemáticas todas P2.
> **(30-09-2026): integra P-03** — equipo de explorador (ART-U27), marcador de oculto/revelado (ART-U28), iconos del panel de órdenes (ART-UI22), SFX de ocultarse/revelado (AUD-S34/S35) y nuevo plan de arte por sprint con entrega el 30 nov (§9–§10; los P1 ⬇ vuelven a P0).

---

## 0. Arte 3D — Pipeline (Sprint 2: prueba vertical)

| ID | Recurso | Descripción | Prio | Nivel | Horas est. | Sprint | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---|---:|---|---|---|---|
| ART-P01 | Textura-paleta + material compartido | `tex_palette_256.png`, material URP, color de bando por MaterialPropertyBlock; **celdas nuevas**: bordes de zona (gris, terracota claro, ocre dorado, DA-54) y fajas de profesión (`07` §3.1–3.2) | P0 | 🟢 | 4 | S2 | ✅ | — | Propio |
| ART-P02 | Iluminación y cámara de juego | Luz direccional, ambiente, sombras suaves; ángulo de cámara validado sobre el relieve | P0 | 🟢 | 3 | S2 | ✅ | — | Propio |

## 1. Arte 3D — Terrenos y mapa (casilla por capas, DA-48)

**Kit de terreno v0 (A1):** formas de relieve con anclajes (plano, colina, montaña), color de tapa + detalles (valle, pradera/puna), laguna, río en aristas, bosque. **(07-10-2026)** El terreno base ya no es una malla: es color de tapa + props de detalle; los `Empty` de anclaje (`anchor_center`, `anchor_decor_01…05`, `anchor_tree_01…04`) viajan en el FBX del relieve (`07` §6.1). Mismas ~12,5 h dentro del Issue #23. **(13-10-2026)** La laguna es solo agua sin orilla (la orilla la forman las laderas de las casillas vecinas): ART-T05 pasa a 2 h (+0,5 h dentro del #23, kit ≈ 13 h).

| ID | Recurso | Descripción | Prio | Nivel | Horas est. | Sprint | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---|---:|---|---|---|---|
| ART-T01 | Forma plano + color de tapa y detalles de valle | **Forma de relieve plano** (prisma ~0,2 m, radio 1 m) con anclajes y tapa en la celda blanca "Tapa" tintable (`paletteColor`), **sin bisel: tapa plana hasta el borde** (decisión 14-10); **props de detalle de valle** (matorral, 2–3 variantes). Surcos de maíz: del recurso/chacra, no del valle. `rel_plano_01` rehecho sin bisel el 14-10 | P0 | 🟢 | 1.5 | S2 | ✅ | — | Propio |
| ART-T02 | Detalles de pradera/puna | Terreno base = color de tapa + **props de detalle**: mata de ichu y piedras (2–3 variantes cada una); valida el tinte (verde puna / pradera). *Antes "puna/altura": la altura ahora es relieve* | P0 | 🟢 | 1.5 | S2 | ✅ | — | Propio |
| ART-T03 | Cobertura bosque | **2 modelos de árbol: queñual y aliso** (decisión 14-10; sin roble ni eucalipto) que `TileView` instancia (3–4 por casilla) en `anchor_tree_01…04`, hacia el borde del hex **[B]**. *Antes "tile bosque": ahora es capa de cobertura* | P0 | 🟢 | 2.5 | S2 | ✅ | — | Propio |
| ART-T04 | Relieve montaña | **Forma de relieve con anclajes**: prisma bajo (borde ~0,2 m) con masa rocosa de **cima ~0,9 m** (rebajada de ~1,2 m en A1, 14-10) y parches de roca en celda propia; tapa en la celda blanca "Tapa" tintable, **sin bisel: tapa llega hasta el borde** (decisión 14-10). *Antes "tile montaña": ahora es relieve* | P0 | 🟢 | 2 | S2 | ✅ | — | Propio |
| ART-T05 | Tile agua/laguna | **Casilla completa, pieza propia**: **solo agua, sin orilla**, superficie ~0,05 m bajo la tapa del plano (~0,15 m); la orilla la forman las laderas de las casillas vecinas y las lagunas adyacentes se funden; intransitable. *El río pasa a ART-T11 (en aristas)* | P0 | 🟢 | 2 | S2 | ✅ | — | Propio |
| ART-T06 | Kit de caminos procedurales | **Centro + rayo × 2 niveles** (sendero, camino real): 4 mallas; máscara de 6 bits; seguir el relieve con malla ajustada o decal (`07` §6.1.4) | P0 | 🟢 | 3 | S5 | ⬜ | — | Propio |
| ART-P03 | Prefabs envoltorio del kit de terreno | `Prefabs/Terrain/PF_*` con `mat_palette` para relieves, laguna, río, árboles y detalles; los assets de Data apuntan a ellos (`07` §5.1, decisión 19-10). Lo hace el humano dentro de los pasos de US-02 (#2) | P0 | 🟢 | 0.5 | S3 | ⬜ | — | Propio |
| ART-T07 | Zona del Cusco | Kit para **7–9 casillas**: bloques de casas (3 variantes) + plaza de armas con catedral simplificada; **no destructible** | P0 | 🟢 | 7 | S5 | ⬜ | — | Propio |
| ART-T08 | Marcadores de ruta/costo | Flechas/decals sobre el terreno (siguen el relieve) | P0 | 🟢 | 1.5 | S5 | ⬜ | — | Propio |
| ART-T09 | Look de niebla de guerra | Material/efecto de nube baja por estado (no explorado / explorado / visible). La desaturación real va en **ART-T21** | P0 | 🟢 | 2 | S5 | ⬜ | — | Propio |
| ART-T10 | Props de ambientación | Rocas, cercas de piedra, pastos (5–8 piezas); dan también el placeholder de Sacsayhuamán | P1 | 🟢 | 3 | S5 | ⬜ | — | Propio |
| ART-T11 | Segmento de río en arista | **Ya no es un terreno base.** **Pieza única** (decisión 15-10): `riv_segmento_01`, franja de 1,3 × 0,3 m con extremos redondos y 2 capas (orilla ocre +0,006 m, agua azul laguna +0,012 m), centrada en la arista; los extremos forman codos y confluencias, **sin pieza de unión**. Laguna: sin pieza de desembocadura en v0 (`07` §6.1.8); `riv_salida_01` (opcional) ya modelada, uso pendiente de aprobación. Reglas: cruzar +1, atacar a través −2 | P0 | 🟢 | 2 | S2 | ✅ | — | Propio |
| ART-T12 | Relieve colina | **Forma de relieve con anclajes**: prisma bajo (borde ~0,2 m, como el plano) con loma redondeada de **cima ~0,4 m** (rebajada de ~0,6 m en A1, 14-10); tapa en la celda blanca "Tapa" tintable (el juego la tiñe con el terreno base), **sin bisel: tapa plana hasta el borde** (decisión 14-10), laderas gris piedra | P0 | 🟢 | 1.5 | S2 | ✅ | — | Propio |
| ART-T13 | Bordes de asentamiento (DA-54) | Línea por aristas exteriores de la zona con 4 patrones (continuo, doble, punteado, rayas) + estandartes (estrella, rombo, círculo, comunero) + relleno índigo del Cusco realista (`07` §6.1.6) | P0 | 🟢 | 3 | S5 | ⬜ | — | Propio |
| ART-T14 | Sacsayhuamán | Muros de piedra sobre colina en el borde norte del Cusco (+3 defensa) | P0 | 🟢 | 2 | S5 | ⬜ | — | Propio |
| ART-T15 | Efectos de terreno | Salpicadura al cruzar el río, polvo en la puna (DA-52) | P1 | 🟢 | 1.5 | S5 | ⬜ | — | Propio |
| ART-T16 | Variantes de colina | 2 mallas extra (`rel_colina_02…03`) con el contrato común de `07` §6.1.2 (mismo perímetro, cima ±0,02 m, 10 anclajes, 2 ranuras) | P1 | 🟢 | 1.5 | S5 | ⬜ | — | Propio |
| ART-T17 | Variantes de montaña | 2 mallas extra (`rel_montana_02…03`), mismo contrato; varían la silueta del pico | P1 | 🟢 | 2 | S5 | ⬜ | — | Propio |
| ART-T18 | Capulí (frutales) + icono del recurso | Árbol frutal (copa redondeada, fruto oscuro), 1–2 por casilla de **frutales** en `anchor_decor` (decisión 14-10: recurso de recolección, `03_Balance` §7.5) + icono del recurso. Introducido en la Colonia **[B]**; el fruto en la campaña es licencia creativa (`05_Lore` §3.3). Placeholder: icono. *Modelo adelantado en A1 (14-10): `det_capuli_01` (220 tris, **excepción [D]** al límite de 200: ~8 instancias en el mapa); falta el icono* | P1 | 🟢 | 2 | S5 | 🟨 | — | Propio |
| ART-T19 | Molle (variante de matorral) | 2–3 por casilla de **frutales** en `anchor_decor`: copa colgante verde claro con racimos rojizos; reutilizable como detalle de valle | P1 | 🟢 | 1 | S5 | ⬜ | — | Propio |
| ART-T20 | Faja plana para ríos en colina y montaña | Rehacer `rel_colina_01` y `rel_montana_01` con una **faja plana de ~0,2 m** en el borde antes de la loma o la masa rocosa (contrato de `07` §6.1.2, punto 6), para que el río pase por colinas y montañas; las variantes de ART-T16/T17 ya nacen con ella. Después: `allowsRiver = true` en sus reglas (dato) | P1 | 🟢 | 1.5 | S5 | ⬜ | — | Propio |
| ART-T21 | Shader de niebla por posición (opción B) | Shader Graph (URP) para terreno, props, ríos y laguna que lee una textura global de niebla por posición XZ: desaturación real, oscurecido, bordes suaves, sin costuras en ríos y sin MPB de niebla (decisión 16-10, `07` §5.4). Código asociado: `FogTextureWriter` (agente de código). Punto de control **mié 18 nov**; si no, opción A en ART-T09. TC-3D-16 | P1 | 🟢 | 6 | S5 | ⬜ | — | Propio |
| ART-T22 | Variantes de piezas de camino | 2–3 variantes de centro y de rayo por nivel (sendero, camino real) que `RoadView` elige por coordenada (opción A, decisión 19-10, `07` §6.1.4); sin cambio de código (lista en `GridVisualSettings`) | P1 | 🟢 | 1.5 | S5 | ⬜ | — | Propio |
| ART-T23 | Props por cultivo (papa, quinua, trigo) | Prop de plantas por cultivo en `anchor_decor`, colocado por `TileView` según el recurso, con o sin chacra (`07` §6.1.5). **Sube de P2/S5 🔵 a P0 y entra en #49** (decisión del humano, 26-11, #49); excepción al congelamiento del 22-11 | P0 | 🟢 | 1.5 | S3 | ✅ | DM | Propio |
| ART-T24 | Prop de maíz | Igual que ART-T23, para el maíz (antes era parte de la chacra). Entra en #49 (decisión del humano, 26-11, #49) | P0 | 🟢 | 0.5 [D] | S3 | ✅ | DM | Propio |

## 2. Arte 3D — Casillas-edificio

| ID | Recurso | Descripción | Prio | Nivel | Horas est. | Sprint | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---|---:|---|---|---|---|
| ART-B01 | Base de mando (Tungasuca) | Casa de adobe mayor + estandarte rebelde + icono. Placeholder: ART-B15 | P0 | 🟢 | 3 | S5 | ⬜ | — | Propio |
| ART-B02 | Chacra | Surcos, cerca pequeña, costales (ranura 1) y choza de guardián; sin plantas (ART-T23/T24, `07` §6.2); **incluye `anchor_crop_NN`** para las plantas del cultivo (#49) | P0 | 🟢 | 2 | S3 | ✅ | DM | Propio |
| ART-B03 | Herrería | Fragua, chimenea, yunque; hijo opcional `Activo` del prefab (la brasa), que el código activa con una orden en curso; el contador de turnos es ART-B08. *Antes "taller/herrería"* | P0 | 🟢 | 3 | S3 | ✅ | — | Propio |
| ART-B04 | Pueblo | Casas de adobe + plaza + capilla simple; hasta 3 casillas (2 variantes de conjunto) | P0 | 🟢 | 3.5 | S3 | ⬜ | — | Propio |
| ART-B05 | Iglesia / capilla | Campanario; **solo visual**, sin fuego jamás. Placeholder: la capilla de ART-B04 | P0 | 🟢 | 2.5 | S5 | ⬜ | — | Propio |
| ART-B06 | Tambo / posta | Piedra junto al camino + corral pequeño; encargos de pólvora (ahora 🟢). Placeholder: ART-B15 | P0 | 🟢 | 2 | S3 | ⬜ | — | Propio |
| ART-B07 | Marcador de posición realista | Destacamento descubierto | P0 | 🟢 | 1 | S5 | ⬜ | — | Propio |
| ART-B08 | Indicador de progreso | Contador de turnos restantes (ProductionOrder, TileWork, obra) | P0 | 🟢 | 1 | S5 | ⬜ | — | Propio |
| ART-B09 | Depósito | Galpón con costales y cajas; equipar y reabastecer a 1 casilla | P0 | 🟢 | 2.5 | S3 | ✅ | — | Propio |
| ART-B10 | Obraje | Casa larga con telares visibles. Placeholder: ART-B15 | P0 | 🟢 | 2.5 | S3 | ✅ | DM | Propio |
| ART-B11 | Casa del corregidor | Casa colonial con portón; 2 estados (intacta / desmantelada por lotes), sin fuego. Placeholder: ART-B15 | P0 | 🟢 | 2.5 | S3 | ⬜ | — | Propio |
| ART-B12 | Establo | Techo de teja sobre corral con pesebre; corral abierto de ≥ 3,5 × 3 m con `anchor_flock_01…06` en el suelo (07 §6.1.2b). Placeholder: ART-B15 | P0 | 🟢 | 2.5 | S4 | ✅ | — | Propio |
| ART-B13 | Corral | Cerco de piedra + fauna de §3 (ART-U23/U25) | P0 | 🟢 | 1.5 | S3 | ✅ | DM | Propio |
| ART-B13b | Corral de Tinta | Variante visual de `corral_tinta` a partir del corral: vellones, tendal o telar de cintura y estaca con alforjas; ≤ 1 k tris; sin animales (G10). En #54 (decisión del humano, 28-11) | P0 | 🟢 | 1 [D] | S3 | ✅ | DM | Propio |
| ART-B14 | Herrería improvisada | Fragua bajo toldo (reusa piezas de ART-B03) | P2 | 🟡 | 1.5 | S5 | ⬜ | — | Propio |
| ART-B15 | Casa colonial genérica | Adobe + teja, 2 variantes; **placeholder** de Base de mando, Obraje, Casa del corregidor, Tambo y Establo (con su icono) | P0 | 🟢 | 2 | S3 | ⬜ | — | Propio |

## 3. Arte 3D — Unidades, props y animales

| ID | Recurso | Descripción | Prio | Nivel | Horas est. | Sprint | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---|---:|---|---|---|---|
| ART-U00 | Malla base humana A/B + rig | Una malla, dos variantes (A comunero, B realista; proporciones de mujer para Micaela y Tomasa); rig ≤ 20 huesos con socket `hand_R` (o Mixamo). **Hecho (21-10):** 3 FBX (A, B y mujer), auto-rig de Mixamo de 22 huesos, `07` §5.1 | P0 | 🟢 | 10 | S2 | ✅ | — | Propio / Mixamo |
| ART-U01 | Comunero | **Poncho** (combatientes, explorador y arriero) **o camisa**; **chullo o sombrero de ala ancha** (variantes fijas por `UnitId`); **cabeza tintada por profesión** (decisión 25-10, `07` §6.3); carcasas sobre la malla base; **~2 300 tris con ropa** y variantes por `UnitVisualSet` (decisión 25-10); optimizado en #179 a **~1 290–1 320 tris** con poncho nuevo compartido (`07` §5.2); sin arma fija (el arma es prop) | P0 | 🟢 | 2 | S2 | ✅ | — | Propio |
| ~~ART-U02~~ | ~~Jinete~~ | **Obsoleto:** el jinete es comunero + caballo ensillado (ART-U12 + ART-U14 + ANI-H09) | — | — | — | — | — | — | — |
| ~~ART-U03~~ | ~~Explorador~~ | **Obsoleto:** ya no hay tipos fijos de unidad; el explorador es comunero + equipo de explorador (ART-U27, P-03) | — | — | — | — | — | — | — |
| ART-U04 | Milicia realista | Humano B, chaqueta; mosquete o lanza como prop | P0 | 🟢 | 2 | S4 | ⬜ | — | Propio |
| ART-U05 | Auxiliar indígena realista | Humano A con distintivo de **curacazgo** | P0 | 🟢 | 2.5 | S4 | ⬜ | — | Propio |
| ART-U06 | Caballería realista | Humano B en pose `ride` + gualdrapa índigo | P0 | 🟢 | 1 | S4 | ⬜ | — | Propio |
| ART-U07 | Tropa regular (Lima) | Uniforme regular; llega con Avilés en T50. Placeholder: ART-U04 con otra celda de uniforme | P0 | 🟢 | 2 | S4 | ⬜ | — | Propio |
| ~~ART-U08~~ | ~~Vigía~~ | **Obsoleto:** las posiciones realistas son milicia/auxiliares + marcador ART-B07 | — | — | — | — | — | — | — |
| ART-U09 | Estandartes/forma de bando | Distinción no solo por color; comparte formas con ART-T13 | P0 | 🟢 | 2 | S3 | ⬜ | — | Propio |
| ART-U10 | Anillos y marcadores de estado | Selección por bando; Ocupado (trabajando), Forrajeando, Sin víveres, nivel de abandono, Recargando, Fortificado | P0 | 🟢 | 2 | S3 | ⬜ | — | Propio |
| ART-U11 | Props de armas | Lanza, huaraca, mosquete. *Se quita el garrote*. **Incluye la integración en la mano** (`EquipmentDefinition._handProp`, #37, decisión del humano, 28-11) | P0 | 🟢 | 2 | S3 | ✅ | DM | Propio |
| ART-U12 | Caballo + rig | Malla y rig propios (el rig lo reutiliza ART-U16); variante sin ensillar. **#65 (29-11):** rig de afk.ai (37 huesos), tres pelajes como prefabs `PF_Unit_Caballo_01…03`, cuerpo 800 tris, ensillado 1 150 (tope ≤ 1 250, `07` §5.2). **Acción condicional:** bajar la cabezada y la rienda de 250 a ~120 tris solo si TC-3D-05 baja de 60 FPS con unidades a caballo (#34 o #35) | P0 | 🟢 | 8 | S4 | ✅ | DM | Propio; rig y clips de afk.ai (CC0) |
| ART-U13 | Props de herramientas | Taclla, lazo, martillo, pico, hacha (+ alforjas). **Incluye el hueso por objeto** (el lazo al hombro, las alforjas en la mano; #38, 28-11) | P0 | 🟢 | 2.5 | S3 | ✅ | DM | Propio |
| ART-U14 | Montura + marcador de caballo suelto | Prop de montura (caballo ensillado); icono de herradura del color del dueño, ámbar si hay riesgo de captura; icono de reata ×1/×2. **#66 (29-11):** montura con la cuerda de la boca, alforjas llena y vacía (apagadas, #35) y `PF_Unit_Caballo_Ensillado_01…03`; herradura `UI_marcador_caballo.png` (blanca, tintable) en el PR 2 | P0 | 🟢 | 1.5 | S4 | ✅ | DM | Propio |
| ART-U15 | Distintivos de profesión | Una **prenda distintiva** por profesión (chaleco, faja, chullo, espuelas…; se elige al modelar cada unidad, decisión 18-10), color por celda de paleta + icono (mazorca, llama, yunque, pico) (`07` §6.3.2). **Incluye el código del tinte (ranura 2) y 5 iconos PNG (con el militar, ámbar)** (#39, 29-11) | P0 | 🟢 | 1.5 | S3 | ✅ | — | Propio |
| ART-U16 | Burro/mula con alforjas | Una malla, dos texturas de paleta; rig del caballo | P0 | 🟢 | 4 | S4 | ⬜ | — | Propio |
| ART-U17 | Líder: Túpac Amaru II | Variante de Humano A + prenda distintiva (`DA-10`) + estandarte de líder; **1 ranura** (excepción de los líderes, `07` §6.3, 30-11) | P0 | 🟢 | 2 | S3 | ✅ | — | Propio |
| ART-U18 | Líder: Micaela Bastidas | Variante de Humano A (mujer) + prenda distintiva; icono de modo; **1 ranura** (excepción de los líderes, `07` §6.3, 30-11) | P0 | 🟢 | 2 | S3 | ✅ | — | Propio |
| ART-U19 | Líder: Tomasa Tito Condemayta | Variante de Humano A (mujer) + prenda de cacica; **1 ranura** (excepción de los líderes, `07` §6.3, 30-11) | P0 | 🟢 | 1.5 | S3 | ✅ | — | Propio |
| ART-U20 | Líder: Mateo Pumacahua | Humano A + distintivo de curacazgo (Chinchero). Placeholder: ART-U05 con estandarte de líder | P0 | 🟢 | 1.5 | S4 | ⬜ | — | Propio |
| ART-U21 | Líder: Gabriel de Avilés | Humano B + uniforme de oficial. Placeholder: ART-U04 con estandarte de líder | P0 | 🟢 | 1.5 | S4 | ⬜ | — | Propio |
| ART-U22 | Marcador de aura de líder | Anillo tenue de alcance (1–2 casillas) al seleccionar al líder | P0 | 🟢 | 1 | S3 | ⬜ | — | Propio |
| ART-U23 | Fauna: ovejas | 3–4 ovejas, prop estático | P0 | 🟢 | 1 | S5 | ⬜ | — | Propio |
| ART-U24 | Fauna: vacas | 2 vacas, prop estático. Placeholder: icono del recurso | P1 | 🟢 | 1 | S5 | ⬜ | — | Propio |
| ART-U25 | Fauna: llamas/alpacas | Una malla, dos texturas de paleta | P0 | 🟢 | 1 | S5 | ⬜ | — | Propio |
| ART-U26 | Fauna: vizcachas | 2 vizcachas junto a rocas. Placeholder: icono del recurso | P1 | 🟢 | 0.5 | S5 | ⬜ | — | Propio |
| ART-U27 | Equipo de explorador | Manta oscura + soga + morral (P-03 §2.1); debe leerse distinto del lazo del Pastor y de las alforjas a distancia de juego (`07` §6.3.1) | P0 | 🟢 | 1 | S4 | ⬜ | — | Propio |
| ART-U28 | Marcador de oculto y revelado | Unidad propia oculta: semitransparente + icono de ojo cerrado; destello breve al ser revelada (`07` §6.3.6) | P0 | 🟢 | 1 | S4 | ⬜ | — | Propio |

## 3b. Animaciones

Sin animaciones por terreno (DA-52). 🔵 Futuro: IK de pies.

| ID | Recurso | Descripción | Prio | Nivel | Horas est. | Sprint | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---|---:|---|---|---|---|
| ANI-H01 | Humano `idle` | Bucle. Dos variantes: `idle` (8,3 s) e `idle_b` (9,9 s) | P0 | 🟢 | 1.5 | S2 | ✅ | — | Mixamo (Adobe), créditos |
| ANI-H02 | Humano `walk` | Bucle *In Place*; ciclo de 1,03 s; walkSpeed de referencia 1,6 m/s a escala 1,0 (07 §5.3) | P0 | 🟢 | 2 | S2 | ✅ | — | Mixamo (Adobe), créditos |
| ANI-H03 | Humano `work` | Un clip para todas las herramientas: cosechar, talar, forjar, desmantelar | P0 | 🟢 | 2 | S3 | ⬜ | — | Propio / Mixamo |
| ANI-H04 | Humano `attack_melee` | Lanza | P0 | 🟢 | 2 | S3 | ⬜ | — | Propio / Mixamo |
| ANI-H05 | Humano `retreat` | Se da la vuelta, se aleja y se desvanece (sin muerte) | P0 | 🟢 | 1.5 | S3 | ⬜ | — | Propio |
| ANI-H06 | Humano `attack_ranged` | Huaraca/mosquete. Sin él: `attack_melee` | P1 | 🟢 | 2 | S4 | ⬜ | — | Propio / Mixamo |
| ANI-H07 | Humano `hit` | Recibir daño. **Destello en código (#58)**: dos pulsos en Carmín apagado (`07` §5.3); el clip pasa al backlog post-curso | P1 | 🟢 | 1 | S4 | ⬜ | — | Propio / Mixamo |
| ANI-H08 | Humano `lookout` | Oteando | P2 | 🟢 | 1 | S5 | ⬜ | — | Propio |
| ANI-H09 | Humano `ride` | Pose sentada sobre el caballo (jinetes y líderes montados) | P0 | 🟢 | 1 | S4 | ⬜ | — | Propio / Mixamo |
| ANI-C01 | Caballo `idle` | Bucle. Clip por defecto, 81 fotogramas (#78) | P0 | 🟢 | 1.5 | S4 | ✅ | DM | afk.ai (CC0) |
| ANI-C02 | Caballo `walk` | Bucle de 30 fotogramas (#79). Reservado para G10 (*flocking*, post-curso); el movimiento entre casillas usa `run` | P0 | 🟢 | 2.5 | S4 | ✅ | DM | afk.ai (CC0) |
| ANI-C03 | Caballo `retreat` | Se retira. **Giro y fundido, sin clip** (#80, 29-11); lo implementa #58 | P0 | 🟢 | 1 | S4 | ✅ | DM | — |
| ANI-C04 | Caballo `hit` | Recibir daño. **Destello en código (#58)**; el clip pasa al backlog post-curso (#86) | P1 | 🟢 | 1 | S4 | ⬜ | — | Propio |
| ANI-C05 | Caballo `gallop` | Carga del jinete. **Cubierto por `run`** (14 fotogramas), que es el movimiento entre casillas (PR 2 de #65) | P2 | 🟢 | 2 | S5 | ✅ | DM | afk.ai (CC0) |
| ANI-M01 | Burro/mula: ajuste de clips | Reutiliza `idle`/`walk` del caballo (mismo rig); ajuste de ritmo | P1 | 🟢 | 1 | S4 | ⬜ | — | Propio |

## 3c. Ilustraciones de final (obligatorias) y cinemáticas (opcionales) 🔶 DA-20

`EndingDefinition`: ilustración **siempre**, cinemática **opcional** (`07` §6.6).

| ID | Recurso | Descripción | Prio | Nivel | Horas est. | Sprint | Estado | Resp. | Origen/Licencia |
|---|---|---|---|---|---:|---|---|---|---|
| ILL-01 | Ilustración Final 1 | "Final histórico": el campamento se levanta, Cusco intacto; sirve también al final anticipado. Composición in-engine + retoque 2D | P0 | 🟢 | 3 | S5 | ⬜ | — | Propio |
| ILL-02 | Ilustración Final 2 | "Final alternativo (contrafactual)": Túpac Amaru en la plaza antes de los refuerzos | P0 | 🟢 | 3 | S5 | ⬜ | — | Propio |
| ILL-03 | Ilustración Final 3 | "Final alternativo (contrafactual)": ciudad tomada tras la lucha, sin destrucción | P0 | 🟢 | 3 | S5 | ⬜ | — | Propio |
| ILL-04 | Ilustración T0 (intimación) | Opcional (P-02 §1): comunero parte con la carta al Cusco | P2 | 🟢 | 2 | S5 | ⬜ | — | Propio |
| CIN-01 | Prólogo | 45–60 s; texto del prólogo. *Antes P1* | P2 | 🟢 | 12 | S5 | ⬜ | — | Propio |
| CIN-02 | Llegada a las alturas | 20–30 s; al llegar al Picchu. *Antes "al ocupar el objetivo 7"* | P2 | 🟢 | 6 | S5 | ⬜ | — | Propio |
| CIN-03 | Cierre | 30–45 s; campo `cinematic` de `EndingDefinition`, antes de la ilustración | P2 | 🟢 | 8 | S5 | ⬜ | — | Propio |

## 4. Arte 2D — UI (la interfaz sigue siendo 2D; wireframes pendientes)

| ID | Recurso | Descripción | Prio | Estado | Resp. | Origen |
|---|---|---|---|---|---|---|
| ART-UI01 | Marco/panel base | Papel/pergamino estilizado | P0 | ⬜ | — | Propio |
| ART-UI02 | Iconos de recursos | **Comida, Madera, Metal, Pólvora, Textiles** (antes: comida, reclutas, suministros) | P0 | ⬜ | — | Propio |
| ART-UI03 | Panel de objetivo | Con contador (objetivos v2 por fase, DA-56) | P0 | ⬜ | — | Propio |
| ART-UI04 | Panel de selección | Unidad/casilla + acciones; equipamiento, profesión, ración y abandono | P0 | ⬜ | — | Propio |
| ART-UI05 | Menú de acciones de casilla | Con estado deshabilitado + razón | P0 | ⬜ | — | Propio |
| ART-UI06 | Modal de ficha histórica | Serif, cerrable | P0 | ⬜ | — | Propio |
| ART-UI07 | Modal de carta | Estilo documento | P0 | ⬜ | — | Propio |
| ART-UI08 | Botón "Terminar turno" | Avisa si hay unidades sin órdenes | P0 | ⬜ | — | Propio |
| ART-UI09 | Menú principal / pausa / opciones | — | P0 | ⬜ | — | Propio |
| ART-UI10 | Pantalla de final (ilustración + 2 columnas) | Rótulo "Final histórico" / "Final alternativo (contrafactual)" | P0 | ⬜ | — | Propio |
| ART-UI11 | Pantalla "Nota de los autores" | — | P0 | ⬜ | — | Propio |
| ~~ART-UI12~~ | ~~Contador de refuerzos~~ | **Obsoleto:** lo reemplaza el calendario (ART-UI20) | — | — | — | — |
| ART-UI13 | Diario (fichas archivadas) | — | P1 | ⬜ | — | Propio |
| ART-UI14 | Retrato de Micaela Bastidas | Ilustración sobria | P0 | ⬜ | — | Propio |
| ART-UI15 | Retrato de Túpac Amaru II | Solo si `DA-05` | P2 | ⬜ | — | Propio |
| ART-UI16 | Logo / título del juego | — | P1 | ⬜ | — | Propio |
| ART-UI17 | Iconos de objetos y profesiones | 10 objetos (taclla, lazo, martillo, pico, hacha, lanza, huaraca, mosquete, alforjas, montura) + caballo + 4 profesiones | P0 | ⬜ | — | Propio |
| ART-UI18 | Panel del Depósito / equipar | Inventario de objetos y equipar a 1 casilla | P0 | ⬜ | — | Propio |
| ART-UI19 | Panel de producción y encargos | Órdenes con "Listo en N turnos", ranuras, encargo del Tambo | P0 | ⬜ | — | Propio |
| ART-UI20 | Calendario de fase/turno | Fase 1–3, turno actual, próximos hitos y avisos (T16/T18) | P0 | ⬜ | — | Propio |
| ART-UI21 | Selector de modo de Micaela | 3 modos con icono | P0 | ⬜ | — | Propio |
| ART-UI22 | Iconos del panel de órdenes | Un icono por orden con su tecla: **1** Mover · **2** Atacar · **3** Fortificar · **4** Forrajear · **5** Trabajar · **6** Equipar · **7** Montar/Desmontar · **8** Ocultarse (explorador) o Repartir (arriero) · **9** habilidad de líder (casillas fijas: cada orden va siempre en el mismo lugar)| P0 | ⬜ | — | Propio |

## 5. Audio — Música

| ID | Recurso | Prio | Estado | Origen/Licencia |
|---|---|---|---|---|
| AUD-M01 | Tema de menú | P1 | ⬜ | Por definir |
| AUD-M02 | Fase 1 — Preparar (antes Acto I) | P0 | ⬜ | Por definir |
| AUD-M03 | Fase 2 — Avanzar (antes Acto II) | P0 | ⬜ | Por definir |
| AUD-M04 | Fase 3 — El cerco (antes Acto III) | P0 | ⬜ | Por definir |
| AUD-M05 | Cartas | P2 | ⬜ | Por definir |
| AUD-M06 | Cierre | P1 | ⬜ | Por definir |

## 6. Audio — SFX y ambiente
IDs alineados con `08_Identidad_Sonora` §4 (AUD-Sxx = S-xx).

| ID | Recurso | Prio | Estado |
|---|---|---|---|
| AUD-S01 | Clic / hover UI | P0 | ⬜ |
| AUD-S02 | Seleccionar unidad | P0 | ⬜ |
| AUD-S03 | Movimiento (pasos/cascos) | P0 | ⬜ |
| AUD-S04 | Cosechar | P0 | ⬜ |
| AUD-S05 | Forja / martilleo | P0 | ⬜ |
| AUD-S06 | Reclutar (contacto, Convocar, pueblo aliado) | P1 | ⬜ |
| AUD-S07 | Acción completada | P0 | ⬜ |
| AUD-S08 | Golpe / honda | P0 | ⬜ |
| AUD-S09 | Disparo de mosquete | P1 | ⬜ |
| AUD-S10 | Unidad se retira | P0 | ⬜ |
| AUD-S11 | Objetivo completado | P0 | ⬜ |
| AUD-S12 | Aviso / rumor | P0 | ⬜ |
| AUD-S13 | Evento (stinger genérico) | P0 | ⬜ |
| AUD-S14 | Carta recibida | P1 | ⬜ |
| AUD-S15 | Posición descubierta | P1 | ⬜ |
| AUD-S16 | Alerta enemiga | P1 | ⬜ |
| AUD-S17 | Terminar turno | P0 | ⬜ |
| AUD-S18 | Campanas del Cusco | P2 | ⬜ |
| AUD-S19 | Viento / ambiente | P1 | ⬜ |
| AUD-S20 | Equipar / desequipar | P1 | ⬜ |
| AUD-S21 | Telar / obraje | P2 | ⬜ |
| AUD-S22 | Hacha (tala) | P1 | ⬜ |
| AUD-S23 | Montar / desmontar | P1 | ⬜ |
| AUD-S24 | Relincho | P2 | ⬜ |
| AUD-S25 | Burro/mula (cascos + cencerro) | P2 | ⬜ |
| AUD-S26 | Encargo del Tambo: salida | P1 | ⬜ |
| AUD-S27 | Encargo del Tambo: llegada | P1 | ⬜ |
| AUD-S28 | Stinger hito T20 (cartas de Micaela) | P0 | ⬜ |
| AUD-S29 | Stinger hito T40 (más tropas se van) | P0 | ⬜ |
| AUD-S30 | Stinger hito T50 (llega Avilés) | P0 | ⬜ |
| AUD-S31 | Stinger Final 1 (histórico / anticipado) | P1 | ⬜ |
| AUD-S32 | Stinger Final 2 | P1 | ⬜ |
| AUD-S33 | Stinger Final 3 | P1 | ⬜ |
| AUD-S34 | Ocultarse (P-03). Respaldo: AUD-S01 | P1 | ⬜ |
| AUD-S35 | Unidad revelada (P-03). Respaldo: AUD-S15 | P1 | ⬜ |

## 7. Datos (ScriptableObjects / JSON)

| ID | Recurso | Fuente de diseño | Prio | Estado |
|---|---|---|---|---|
| DAT-01 | `UnitDefinition` (comunero, milicia, auxiliar, tropa regular) + `EquipmentDefinition` ×10 | `03_Balance` | P0 | ⬜ |
| DAT-02 | `TerrainDefinition` (terreno base, relieve, cobertura) | `01_GDD`, `03_Balance` | P0 | ⬜ |
| DAT-03 | `BuildingDefinition` y recetas de producción (`ItemDefinition`) | `03_Balance` | P0 | ⬜ |
| DAT-04 | `ObjectiveDefinition` (objetivos v2 por fase, DA-56) | `02_LDD` | P0 | ⬜ |
| DAT-05 | `EventDefinition` (calendario: T0, T16/T18, T20, T40, T50, T60) | `03_Balance`, `04_Guion` | P0 | ⬜ |
| DAT-06 | `MapDefinition` (~450 casillas, por capas) | `02_LDD` | P0 | ⬜ |
| DAT-07 | Textos localizables (briefings, cartas, finales) | `04_Guion` | P0 | ⬜ |
| DAT-08 | Fichas históricas | `04_Guion` | P0 | ⬜ |
| DAT-09 | Config de balance global (`GameBalanceConfig`) | `03_Balance` | P0 | ⬜ |
| DAT-10 | `ProfessionDefinition` ×4 + `LeaderDefinition` ×5 | `03_Balance`, `06_Personajes` | P0 | ⬜ |
| DAT-11 | `ResourceDefinition` ×5 + `FactionDefinition` (colores DA-54) | `03_Balance`, `07` §3.1 | P0 | ⬜ |
| DAT-12 | `EndingDefinition` ×3 (+ variante de final anticipado) | `04_Guion` | P0 | ⬜ |

## 8. Tipografías y otros

| ID | Recurso | Prio | Estado | Licencia |
|---|---|---|---|---|
| FNT-01 | Sans UI | P0 | ⬜ | Verificar |
| FNT-02 | Serif fichas/cartas | P0 | ⬜ | Verificar |
| DOC-01 | Manual / tutorial (texto) | P1 | ⬜ | Propio |
| DOC-02 | Créditos | P0 | ⬜ | — |

## 9. Plan de arte por sprint

Cada fila es un Issue de GitHub con la etiqueta `track:arte`, el campo *Horas est.* y el milestone del hito A1–A3 (`10_Plan` §1b). Título: `art(<ámbito>): <nombre>`.
**(30-09-2026): integra P-03.** Plan rehecho para la entrega del **lun 30 nov**: 4 sprints (S2–S5), A2 partido en dos sprints y los antiguos **P1 ⬇** de vuelta a P0 con su modelo propio.

### 9.1 Sprint 2 → A1 (vie 2 – **mié 14 oct**) · ~2,5 h/día
Pipeline validado, malla base + rig, comunero con `idle`/`walk`, kit de terreno v0.

| ID | Título propuesto del issue | Horas | Prio |
|---|---|---:|---|
| ART-P01 | `art(pipeline): textura-paleta y material compartido` | 4 | P0 |
| ART-P02 | `art(pipeline): iluminación y cámara de juego` | 3 | P0 |
| ART-U00 | `art(unidades): malla base humana A/B y rig` | 10 | P0 |
| ART-U01 | `art(unidades): comunero base` | 2 | P0 |
| ANI-H01 | `art(anim): humano idle` | 1.5 | P0 |
| ANI-H02 | `art(anim): humano walk` | 2 | P0 |
| ART-T01 | `art(terreno): relieve plano y detalles de valle` | 1.5 | P0 |
| ART-T02 | `art(terreno): detalles de pradera y puna` | 1.5 | P0 |
| ART-T12 | `art(terreno): relieve colina` | 1.5 | P0 |
| ART-T04 | `art(terreno): relieve montaña` | 2 | P0 |
| ART-T05 | `art(terreno): tile agua/laguna` | 2 | P0 |
| ART-T11 | `art(terreno): río en aristas (segmento único)` | 2 | P0 |
| ART-T03 | `art(terreno): cobertura bosque` | 2.5 | P0 |
| | **Total S2** | **35,5** | P0 35,5 |

> Si se usa el auto-rig de Mixamo, ART-U00 baja a ~6 h y el sprint cierra en ~31 h.

### 9.2 Sprint 3 → A2 parte 1 (jue 15 – **mié 28 oct**) · ~3,1 h/día
Props de mano, distintivos y marcadores, líderes rebeldes, animaciones de trabajo/ataque/retirada, edificios de la economía (con modelo propio para obraje, casa del corregidor y tambo).

| ID | Título propuesto del issue | Horas | Prio |
|---|---|---:|---|
| ART-U11 | `art(props): armas de mano (lanza, huaraca, mosquete)` | 2 | P0 |
| ART-U13 | `art(props): herramientas (taclla, lazo, martillo, pico, hacha, alforjas)` | 2.5 | P0 |
| ART-U15 | `art(unidades): distintivos de profesión` | 1.5 | P0 |
| ART-U09 | `art(unidades): estandartes y forma de bando` | 2 | P0 |
| ART-U10 | `art(unidades): anillos y marcadores de estado` | 2 | P0 |
| ART-U17 | `art(lideres): Túpac Amaru II` | 2 | P0 |
| ART-U18 | `art(lideres): Micaela Bastidas` | 2 | P0 |
| ART-U19 | `art(lideres): Tomasa Tito Condemayta` | 1.5 | P0 |
| ART-U22 | `art(lideres): marcador de aura` | 1 | P0 |
| ANI-H03 | `art(anim): humano work` | 2 | P0 |
| ANI-H04 | `art(anim): humano attack_melee` | 2 | P0 |
| ANI-H05 | `art(anim): humano retreat` | 1.5 | P0 |
| ART-B02 | `art(edificios): chacra` | 2 | P0 |
| ART-B04 | `art(edificios): pueblo` | 3.5 | P0 |
| ART-B15 | `art(edificios): casa colonial genérica (placeholder)` | 2 | P0 |
| ART-B09 | `art(edificios): depósito` | 2.5 | P0 |
| ART-B03 | `art(edificios): herrería` | 3 | P0 |
| ART-B13 | `art(edificios): corral` | 1.5 | P0 |
| ART-B13b | `art(edificios): corral de Tinta` (en #54) | 1 | P0 |
| ART-B10 | `art(edificios): obraje` | 2.5 | P0 |
| ART-B11 | `art(edificios): casa del corregidor` | 2.5 | P0 |
| ART-B06 | `art(edificios): tambo` | 2 | P0 |
| | **Total S3** | **43,5** | P0 43,5 |

### 9.3 Sprint 4 → A2 (jue 29 oct – **mié 11 nov**, elenco completo + ilustraciones de final adelantadas) · ~3,5 h/día
Caballo, montura y burro/mula con sus clips, realistas (milicia, auxiliares, caballería, tropa regular, Pumacahua, Avilés), establo, equipo de explorador y marcador de oculto (P-03).

| ID | Título propuesto del issue | Horas | Prio |
|---|---|---:|---|
| ART-U12 | `art(animales): caballo y rig` | 8 | P0 |
| ART-U14 | `art(animales): montura y marcador de caballo suelto` | 1.5 | P0 |
| ART-U16 | `art(animales): burro/mula con alforjas` | 4 | P0 |
| ART-U04 | `art(unidades): milicia realista` | 2 | P0 |
| ART-U05 | `art(unidades): auxiliar indígena con distintivo de curacazgo` | 2.5 | P0 |
| ART-U06 | `art(unidades): caballería realista` | 1 | P0 |
| ART-U07 | `art(unidades): tropa regular de Lima` | 2 | P0 |
| ART-U20 | `art(lideres): Mateo Pumacahua` | 1.5 | P0 |
| ART-U21 | `art(lideres): Gabriel de Avilés` | 1.5 | P0 |
| ART-B12 | `art(edificios): establo` | 2.5 | P0 |
| ANI-H09 | `art(anim): humano ride (pose montada)` | 1 | P0 |
| ANI-C01 | `art(anim): caballo idle` | 1.5 | P0 |
| ANI-C02 | `art(anim): caballo walk` | 2.5 | P0 |
| ANI-C03 | `art(anim): caballo retreat` | 1 | P0 |
| ANI-H06 | `art(anim): humano attack_ranged` | 2 | P1 |
| ANI-H07 | `art(anim): humano hit` | 1 | P1 |
| ANI-C04 | `art(anim): caballo hit` | 1 | P1 |
| ANI-M01 | `art(anim): ajuste de clips para burro/mula` | 1 | P1 |
| ART-U27 | `art(props): equipo de explorador` | 1 | P0 |
| ART-U28 | `art(unidades): marcador de oculto y revelado` | 1 | P0 |
| ILL-01 | `art(ilustraciones): final 1 histórico` | 3 | P0 |
| ILL-02 | `art(ilustraciones): final 2 rápido y decidido` | 3 | P0 |
| ILL-03 | `art(ilustraciones): final 3 la batalla del Cusco` | 3 | P0 |
| | **Total S4** | **48,5** | P0 43,5 · P1 5 |

### 9.4 Sprint 5 → A3 (jue 12 – **dom 22 nov**, congelamiento de arte) · ~3,1 h/día (P0 + P1)
Cusco, caminos, bordes, niebla, fauna, edificios restantes y las 3 ilustraciones de final. Del 23 al 30 nov no entra arte nuevo (QA y entrega).
**P2 solo si A3 se cierra antes:** ART-B14, ANI-H08, ANI-C05, ILL-04, CIN-01…03.

| ID | Título propuesto del issue | Horas | Prio |
|---|---|---:|---|
| ART-T07 | `art(mapa): zona del Cusco` | 7 | P0 |
| ART-T06 | `art(mapa): caminos procedurales (centro + rayo, 2 niveles)` | 3 | P0 |
| ART-T13 | `art(mapa): bordes de asentamiento` | 3 | P0 |
| ART-T08 | `art(mapa): marcadores de ruta y costo` | 1.5 | P0 |
| ART-T09 | `art(mapa): look de niebla de guerra` | 2 | P0 |
| ART-B07 | `art(edificios): marcador de posición realista` | 1 | P0 |
| ART-B08 | `art(edificios): indicador de progreso` | 1 | P0 |
| ART-U23 | `art(fauna): ovejas` | 1 | P0 |
| ART-U25 | `art(fauna): llamas/alpacas` | 1 | P0 |
| ART-B01 | `art(edificios): base de mando de Tungasuca` | 3 | P0 |
| ART-B05 | `art(edificios): iglesia/capilla` | 2.5 | P0 |
| ART-T14 | `art(mapa): Sacsayhuamán` | 2 | P0 |
| ART-T10 | `art(mapa): props de ambientación` | 3 | P1 |
| ART-T15 | `art(mapa): efectos de río y puna` | 1.5 | P1 |
| ART-U24 | `art(fauna): vacas` | 1 | P1 |
| ART-U26 | `art(fauna): vizcachas` | 0.5 | P1 |
| ART-T16 | `art(terreno): variantes de colina (2)` | 1.5 | P1 |
| ART-T17 | `art(terreno): variantes de montaña (2)` | 2 | P1 |
| ART-T18 | `art(terreno): capulí e icono de frutales` | 2 | P1 |
| ART-T19 | `art(terreno): molle (variante de matorral)` | 1 | P1 |
| ART-T20 | `art(terreno): faja plana para ríos en colina y montaña` | 1.5 | P1 |
| ART-T21 | `art(mapa): shader de niebla por posición` | 6 | P1 |
| ART-T22 | `art(mapa): variantes de piezas de camino` | 1.5 | P1 |
| ART-T23 · ART-T24 | `art(terreno): props de cultivo` (en #49) | 2 | P0 |
| ART-B14 | `art(edificios): herrería improvisada` | 1.5 | P2 |
| ANI-H08 | `art(anim): humano lookout` | 1 | P2 |
| ANI-C05 | `art(anim): caballo gallop` | 2 | P2 |
| ILL-04 | `art(ilustraciones): intimación T0` | 2 | P2 |
| CIN-01 | `art(cinematicas): prólogo` | 12 | P2 |
| CIN-02 | `art(cinematicas): llegada a las alturas` | 6 | P2 |
| CIN-03 | `art(cinematicas): cierre` | 8 | P2 |
| | **Total S5** | **82** | P0 28 · P1 21,5 · P2 32,5 |

> **Opcional P1 del Sprint 5 (fuera de los totales, 13-10-2026):** `art(terreno): orilla de laguna por arista` **[D, ~2,5 h]**: base de agua sin orilla + piezas de orilla que `TileView` coloca solo en las aristas cuyo vecino **no** es laguna (máscara derivada del terreno de las vecinas, sin dato nuevo ni cambio en el editor). Solo si sobra tiempo; hoy la orilla la dan las laderas de las casillas de tierra.

## 10. Resumen de horas

### 10.1 Totales
| Categoría | Total | P0 | P1 | P2 | Obsoletos | Horas est. (P0 / todo) | ✅ listos |
|---|---:|---:|---:|---:|---:|---:|---:|
| Arte 3D (pipeline, terreno, edificios, unidades, animales, animaciones) | 81 | 63 | 15 | 3 | 3 | **142 h / 173 h** | 0 |
| Ilustraciones de final y cinemáticas | 7 | 3 | 0 | 4 | 0 | **9 h / 37 h** | 0 |
| Arte 2D — UI | 21 | 18 | 2 | 1 | 1 | — | 0 |
| Música | 6 | 3 | 2 | 1 | 0 | — | 0 |
| SFX/Ambiente | 35 | 15 | 16 | 4 | 0 | — | 0 |
| Datos | 12 | 12 | 0 | 0 | 0 | — | 0 |
| Fuentes/otros | 4 | 3 | 1 | 0 | 0 | — | 0 |
| **Total** | **166** | **117** | **36** | **13** | **4** | **Arte P0: 151 h · todo: 210 h** | **0** |

*(Totales sin contar los obsoletos. Actualizar al modificar la lista.)*

| Sprint | Días de arte | P0 | P1 | P2 | Total | h/día (P0 + P1) |
|---|---:|---:|---:|---:|---:|---:|
| S2 → A1 (14 oct) | 14 | 35 h | — | — | 35 h | 2,5 |
| S3 → A2 parte 1 (28 oct) | 14 | 44 h | — | — | 44 h | 3,1 |
| S4 → A2 (11 nov) + ILL-01…03 | 14 | 43,5 h | 5 h | — | 48,5 h | 3,5 |
| S5 → A3 (22 nov) | 11 | 28 h | 21,5 h | 32,5 h | 82 h | 4,5 |
| **Total** | **53** | **150,5 h** | **26,5 h** | **32,5 h** | **209,5 h** | **3,3** |

### 10.2 Carga con el nuevo plazo (P-03, DA-08)
- **P0 + P1 = 177 h** en **~8,5 semanas** (1 oct – 30 nov) ≈ **2,9 h/día** de una persona; contando solo hasta el congelamiento de arte (22 nov) son ~3 h/día. El plan anterior (entrega 1 nov) pedía ~4–5 h/día.
- **Recorte 1 revertido:** ART-B01 base de mando, ART-B05 iglesia, ART-B06 tambo, ART-B10 obraje, ART-B11 casa del corregidor, ART-B12 establo, ART-T14 Sacsayhuamán, ART-U07 tropa regular, ART-U20 Pumacahua y ART-U21 Avilés vuelven a **P0** con modelo propio (+22 h). Sus placeholders (ART-B15 casa colonial genérica + icono, capilla de ART-B04, milicia/auxiliar + estandarte de líder) siguen siendo el respaldo mientras no estén.
- **P-03 suma 2 h P0** (ART-U27, ART-U28) en S4.
- **Ilustraciones de final adelantadas al Sprint 4** (ILL-01…03, 9 h) para aliviar el S5: S4 queda en ~3,5 h/día y S5 en ~3,1 h/día (34 h P0 + P1 en 11 días). Si S5 se atrasa, sus P1 quedan con placeholder.
- **Recorte 2 — contingencia: aplicar si A1 se desvía más de un 30 % o si S4/S5 van atrasados a mitad de sprint (−17,5 h → ~132,5 h P0):**

| Ítem | Acción | Ahorro |
|---|---|---:|
| ART-U00 | Auto-rig de **Mixamo** en vez de rig propio | −4 h |
| ART-U12 | Partir de un caballo low-poly **CC0** y adaptarlo a la paleta **[C: buscar y verificar licencia]** | −4 h |
| ART-U16 | Burro/mula → P1; placeholder: caballo escalado ×0,8 con textura gris + alforjas | −3,5 h |
| ART-U23, ART-U25 | Ovejas y llamas → P1; placeholder: icono del recurso | −2 h |
| ART-T08 | Marcadores de ruta → P1; queda la versión de código del Sprint 2 | −1,5 h |
| ART-B13 | Corral → P1; placeholder: cerco de la chacra + icono | −1,5 h |
| ANI-C03 | Caballo `retreat` → P1; `walk` + fundido | −1 h |

- Si Recorte 2 no alcanza, el siguiente paso es volver a aplicar el Recorte 1 (placeholders de arriba, −22 h).
- **Lo que no se recorta:** ilustraciones de final (obligatorias), bordes de asentamiento (anti-daltonismo), anillos y distintivos (legibilidad), marcador de oculto (ART-U28: sin él la ocultación no se entiende), `retreat` humano (línea roja de representación), Cusco no destructible.
- Las cinemáticas (26 h) y todo P2 solo entran si A3 está cerrado antes del 22 nov; nunca después del congelamiento (`10_Plan`, R11).

## 11. Notas
- Conversión a hoja de cálculo pendiente (mismas columnas). Alternativa: cada ID es un Issue con la etiqueta `track:arte` en GitHub Projects (campo *Horas est.*), con el título de §9.
- Los `.blend` fuente van en `art-source/` (fuera de `Assets/`); en Unity solo entran los `.fbx`.
- Cada asset con licencia externa debe quedar registrado en *Origen/Licencia* y en los créditos.
- Los IDs obsoletos (~~ART-U02~~, ~~ART-U03~~, ~~ART-U08~~, ~~ART-UI12~~) no se reutilizan.
