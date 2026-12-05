# 07 — Biblia de Arte (Art Bible)
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.3 · **Estado:** 🟡 dirección 3D low-poly decidida; elenco y mundo ampliados por el diseño v2.0 y P-03 (30-09-2026); pendiente validar con la prueba vertical A1 (mié 14 oct)
**Depende de:** `01_GDD`, `05_Biblia_de_Lore`, `09_Lista_de_Recursos`, `10_Plan_de_Produccion` (pista de arte)

> Todo lo visual es propuesta **[D]**. Las referencias históricas de vestimenta y objetos deben **verificarse con fuentes** antes de modelarse (`DA-10`); hasta entonces, usar formas neutras.
> **v2.0:** se cierra `DA-06` a favor de **3D low-poly** (antes opción C). Referencia de nivel de detalle: estrategia de finales de los 90 (*StarCraft*, *Age of Empires II*): siluetas claras, pocas caras, colores planos, animaciones cortas y legibles.
> **v2.1: integra P-01 y P-02** (diseño v2.0): código de color de control territorial (DA-54), unidad = comunero + equipamiento + montura + profesión (sin mallas por profesión), caballos como entidad, burro/mula, relieve y cobertura por capas (DA-48), fauna andina (DA-51), edificios nuevos, bordes de asentamiento, caminos procedurales, líderes, sin animaciones por terreno (DA-52) y 3 ilustraciones de final obligatorias.
> Niveles de alcance: 🟢 **Núcleo** (entrega) · 🟡 **Extensión** (solo si M3 se cumple el 11 nov) · 🔵 **Futuro** (después del curso).
> **(07-10-2026): terreno por capas con anclajes y ríos en aristas** — el terreno base pasa a ser color de tapa + detalles (props); el relieve son 3 mallas con `Empty` de anclaje (§6.1, §6.1.2b); el río va sobre las aristas (§6.1.8); paleta fijada en `ART-P01` (§3.3).
> **(30-09-2026): integra P-03** — equipo de explorador (§6.3.1), estado oculto/revelado (§6.3.6), bosque que oculta (§6.1.3), cámara en perspectiva de ángulo fijo con rotación Q/E (§5.4), iconos del panel de órdenes (§6.4). Hitos de arte: **A1** mié 14 oct · **A2** mié 11 nov (1.ª parte el 28 oct) · **A3** dom 22 nov (congelamiento) · entrega lun 30 nov.

---

## 1. Dirección artística

### 1.1 Estilo general ✅ DA-06 cerrada
**3D low-poly estilizado, cámara en perspectiva de ángulo fijo (~55°, FOV bajo ~30–35°; §5.4), sombreado plano o suave, colores planos desde una textura-paleta compartida, iluminación simple y cálida.**

| Opción | Estado | Motivo |
|---|---|---|
| A. 2D plano cenital | Descartada | El equipo prefiere 3D y tiene tiempo para modelar |
| B. Isométrica 2.5D | Descartada | Mismo costo de arte que 3D con menos flexibilidad de cámara |
| **C. Low-poly 3D** | ✅ **Elegida** | Reutiliza modelos para juego **y** cinemáticas; animaciones compartidas por rig; estilo tolerante a modelado rápido |

**Qué significa "nivel StarCraft" aquí:** no es realismo; es **lectura a distancia**. Cada unidad se reconoce por silueta y color a 60 px de alto en pantalla. Si un detalle no se ve desde la cámara de juego, no se modela.

### 1.2 Pilares visuales
1. **Legibilidad primero:** terreno, unidad y estado se entienden de un vistazo (*Into the Breach*). Probar siempre desde la cámara de juego, no desde el visor de Blender.
2. **Sobriedad:** paleta terrosa, sin efectos épicos ni pirotecnia.
3. **Respeto:** ni exotización ni caricatura; ver §8.
4. **Lugar reconocible:** altiplano y valle andino: puna, laguna, piedra, adobe, tejas, campanarios.
5. **Economía de producción:** una malla base humana + un rig + **props de mano y distintivos**; una malla de caballo (cuyo rig reutilizan el burro/mula). Todo comparte **una sola textura-paleta**. **Ninguna profesión, equipamiento ni líder justifica una malla nueva completa** [D].

## 2. Referencias estéticas

| Referencia | Qué se toma |
|---|---|
| StarCraft (1998) / Age of Empires II | Nivel de detalle, siluetas por tipo de unidad, animaciones cortas en bucle |
| Civilization VI | Hex legible en 3D, casilla por capas (terreno + colina + bosque + recurso), iconos de recursos sobre el mapa, bordes de territorio |
| Into the Breach | Claridad de información y predicción |
| Ultimate General: Gettysburg | Sobriedad histórica, vista táctica |
| Paisaje andino cusqueño (fotografía propia o libre) | Colores y formas del terreno |
| Pintura y textiles coloniales cusqueños | **Por verificar** con museos/fuentes antes de imitar patrones |

## 3. Paleta de color [D]

Se implementa como **textura-paleta** (`tex_palette_256.png`, 256×256, celdas de color plano). Los modelos se texturizan colocando sus UV sobre la celda del color deseado: cero pintado de texturas, un solo material para casi todo.

| Uso | Nombre | Hex |
|---|---|---|
| Tierra / suelo | Ocre | `#B8843F` |
| Terracota (rebeldes, acento) | Terracota | `#A5533A` |
| Valle / cultivo | Verde valle | `#8FA664` |
| Puna / altura | Verde puna | `#6E8B5B` |
| Laguna / río | Azul laguna | `#4A7C8C` |
| Roca / montaña | Gris piedra | `#8C8A85` |
| Realistas (acento) | Índigo | `#2F4B7C` |
| Papel / UI | Crema | `#F1E7D0` |
| Texto / contorno | Marrón tinta | `#3B2A20` |
| Alerta | Ámbar | `#D9A520` |
| Peligro | Carmín apagado | `#8E2F2F` |
| Adobe / muros | Adobe | `#C9A27A` |
| Teja | Teja | `#9C4A32` |
| Piel clara (Piel 1) | Piel 1 | `#F0C7A1` |
| Piel mestiza (Piel 2) | Piel 2 | `#B9825B` |
| Piel oscura (Piel 3) | Piel 3 | `#704735` |
| Borde de zona neutral (§3.1) | Gris de borde | `#6F6D69` |
| Borde de pueblo aliado (§3.1) | Terracota claro | `#C98A74` |
| Borde del Cusco (§3.1) | Ocre dorado | `#E3C46B` |
| Pieza tintable (prenda, tapa) | Tapa (blanco) | `#FFFFFF` |
| Ichu, pasto seco | Ichu semiseco | `#93884D` |
| Roca parda | Roca parda | `#7A6652` |
| Follaje oscuro | Verde oscuro | `#4B6340` |
| Fruto | Fruto oscuro | `#5B2335` |
| Terreno *pradera* | Verde pradera | `#8DB275` |
| Ojotas, detalles | Negro | `#000000` |
| Pantalón, carbón, metal | Gris oscuro | `#4B4842` |
| Brasa (solo superficies pequeñas) | Naranja fuego | `#F13C14` |
| Madera | Marrón madera | `#8B5A2B` |
| Flor de papa (solo superficies pequeñas) | Flor de papa | `#660BF0` |

Las filas desde *Gris de borde* son las celdas añadidas después de `ART-P01`. Su posición en la textura y su origen están en §3.3. Tabla puesta al día el 29-11 contra `tex_palette_256.png`, que coincide celda por celda con §3.3.

**Regla anti-daltonismo:** no distinguir bandos solo por color. Usar **silueta + estandarte/forma del escudo + color + anillo de selección con forma distinta** (círculo rebelde, rombo realista).
**Bandos sin "bueno/malo":** colores neutros y de saturación equivalente; los realistas no son "el rojo malvado".

### 3.1 Control territorial: código de color y forma (DA-54 ✅) [D]
El **borde de la zona de cada asentamiento** (las casillas marcadas como zona de ciudad o de pueblo en el editor) muestra quién lo controla. Respeta la paleta: rebeldes = terracota, realistas = índigo, sin "rojo malvado", y la regla anti-daltonismo (**color + forma**).

| Estado | Color del borde | Forma / patrón (anti-daltonismo) |
|---|---|---|
| Cusco (objetivo) | Ocre dorado | Borde doble + icono de estrella; relleno interior índigo mientras sea realista |
| Pueblo realista | Índigo `#2F4B7C` | Borde continuo + estandarte rombo |
| Pueblo neutral | Gris | Borde punteado |
| Pueblo neutral aliado (envía comuneros) | Terracota claro | Borde discontinuo (rayas) + icono de comunero |
| Pueblo rebelde | Terracota `#A5533A` | Borde continuo + estandarte círculo |

- Los colores son datos (`FactionDefinition.color`): se cambian sin código.
- **Celdas nuevas de la paleta (fijadas en `ART-P01`, §3.3):** *gris de borde* `#6F6D69`, *terracota claro* `#C98A74` y *ocre dorado* `#E3C46B`. Condición: el ocre dorado debe distinguirse del **Ámbar de alerta** y del **Ocre** del suelo en escala de grises; si no se distingue, manda la forma (borde doble + estrella), nunca solo el color.
- Se descartó la propuesta azul/rojo/verde del equipo: contradice esta paleta y rojo/verde es la combinación que más confunde el daltonismo (P-02 §18.1).

### 3.2 Celdas de la paleta para distintivos de profesión [D]
Los distintivos (§6.3.2) usan celdas **que no sean** terracota ni índigo, para no confundirse con el bando. Reutilizan celdas que ya existen (Verde valle, Crema, Marrón tinta, Gris piedra, Adobe y, para la formación militar realista, Ámbar); `ART-P01` no añadió celdas para ellos.

### 3.3 Disposición de `tex_palette_256.png` (fijada en `ART-P01`) [D]
Cuadrícula de **8 × 8 celdas de 32 px** (se usan 30 de 64; el resto queda libre y en blanco). Fila 0 = arriba. Para las UV, apuntar siempre al **centro** de la celda: `u = (col·32 + 16) / 256`, `v = 1 − (fila·32 + 16) / 256`.

| Fila \ Col | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|---|
| **0** | Ocre | Terracota | Verde valle | Verde puna | Azul laguna | Gris piedra | Índigo | Crema |
| **1** | Marrón tinta | Ámbar | Carmín apagado | Adobe | Teja | Gris de borde | Terracota claro | Ocre dorado |
| **2** | Piel 1 | Piel 2 | Piel 3 | **Tapa (blanco, tintable)** | Ichu semiseco `#93884D` [D] | Roca parda `#7A6652` [D] | Verde oscuro `#4B6340` [D] | Fruto oscuro `#5B2335` [D] |
| **3** | Verde pradera `#8DB275` [D] | Negro `#000000` [D] | Gris oscuro `#4B4842` [D] | Naranja fuego `#F13C14` [D] | Marrón madera `#8B5A2B` [D] | Flor de papa `#660BF0` | *(libre)* | *(libre)* |

**Celdas añadidas en `ART-U01` (24-10)**, sin cambiar ninguna de las 23 anteriores (se comprobó celda por celda contra la paleta de `ART-P01`): **Verde pradera** (fila 3, col 0: u 0,0625 · v 0,5625) es el verde del terreno *pradera*, que hasta ahora no tenía celda propia (había Verde valle y Verde puna); **Negro** (fila 3, col 1: u 0,1875 · v 0,5625) y **Gris oscuro** (fila 3, col 2: u 0,3125 · v 0,5625) los usa el comunero: **Negro** para las **ojotas** y **Gris oscuro** para el **pantalón** (reutilizables en otras unidades y elementos). Los nombres de las dos últimas son **[D]**. **Decisión 25-10:** **Verde pradera** es el `paletteColor` de la pradera, y **Negro** y **Gris oscuro** quedan aprobados.

**Celdas añadidas en `ART-B03` (12-11)**, sin cambiar ninguna de las anteriores (se comprobó celda por celda contra la textura del repositorio: solo cambiaron celdas que estaban en blanco) [D]: **Naranja fuego** (`#F13C14`, fila 3, col 3: u 0,4375 · v 0,5625; se aviva a un tono más rojo que el aprobado `#F16414` porque se mezclaba con el Adobe; el Planificador queda informado) es la brasa del horno de la herrería y el hijo `Activo` de los edificios que producen; **Marrón madera** (fila 3, col 4: u 0,5625 · v 0,5625; ocupa la celda del Gris metal, que no se aprobó, para no dejar un hueco) es la madera de la estructura y del mobiliario. **Regla del Naranja fuego:** solo en superficies pequeñas; no se usa como color de bando ni de alerta. El carbón y las piezas de metal de la herrería usan el **Gris oscuro** que ya existía (fila 3, col 2).

**Celda añadida en `ART-T23` (26-11, #49)**, sin cambiar ninguna de las anteriores (se comprobó celda por celda contra la textura del repositorio: solo cambió la fila 3, col 5): **Flor de papa `#660BF0`** (fila 3, col 5: u 0,6875 · v 0,5625), para la flor del prop de papa. **Decisión del humano (26-11).** Aviso del Design Master: es un violeta azulado cercano al índigo de las fuerzas realistas; se usa solo en la flor (pocas caras) y el humano lo aceptó así. El Planificador queda informado. **Restricción de uso (Planificador, 26-11):** como el Naranja fuego, solo en superficies pequeñas (las flores de la papa), nunca en áreas grandes ni cerca del borde de zona; comprobar con captura en escala de grises y con simulación de daltonismo que no se lea como «realista». Si se confunde, el humano decide entre aclarar el tono o aceptarlo.

La celda "Ichu semiseco" (fila 2, col 4: u 0,5625 · v 0,6875) es la mezcla a partes iguales de Ocre y Verde puna; la usa la variante intermedia del ichu (§6.1.1b, T02).

La celda "Roca parda" (fila 2, col 5: u 0,6875 · v 0,6875) es un marrón grisáceo cálido, distinto del Gris piedra, del Ocre y de la terracota de los rebeldes; la usan los **parches de roca de la montaña** (§6.1.2, T04). Esos parches van en la ranura 1 (laderas): el color lo da el UV, no la ranura.

Las celdas "Verde oscuro" (fila 2, col 6: u 0,8125 · v 0,6875) y "Fruto oscuro" (fila 2, col 7: u 0,9375 · v 0,6875) se añadieron el 14-10 para los árboles (§6.1.3, §6.1.5). **Verde oscuro** es el follaje del **queñual** y del **capulí**; **Fruto oscuro** es un carmesí casi negro para los frutos del capulí.
Asignación propuesta **[D]**: queñual = copa Verde oscuro + tronco **Teja** (corteza rojiza); aliso = copa **Verde puna** (más clara y alta) + tronco **Gris piedra**; capulí = copa Verde oscuro + tronco **Marrón tinta** + frutos Fruto oscuro; molle = copa **Verde valle** + racimos rojizos (**Carmín apagado**). Así queñual y capulí se distinguen por silueta y fruto, y el aliso por el tono.

Archivos: textura y material en `Assets/_Project/Art/Materials/` (`tex_palette_256.png`, `mat_palette.mat`: URP/Lit, *Filter Mode* Point, sin mipmaps, *Smoothness* 0); fuente editable en `art-source/palette/palette_256.xcf`. Si se agrega o mueve una celda, se actualiza esta tabla.

## 4. Tipografía [D]

| Uso | Tipo | Nota |
|---|---|---|
| UI / HUD | Sans legible (p. ej., Noto Sans / Source Sans, licencia abierta) | Tamaño ajustable |
| Cartas / fichas históricas | Serif (p. ej., Noto Serif) | Evoca documento |
| Títulos | Serif en versalitas | Sobrio |

Verificar licencias (`Créditos`). En Unity: TextMeshPro con *font assets* generados.

## 5. Especificaciones técnicas 3D

### 5.1 Herramientas y pipeline

```text
Blender (modelado, UV a paleta, rig, animación)
  → exportar FBX (Apply Transform, +Y Up, escala 1 = 1 m)
  → TupacAmaru1780/Assets/_Project/Art/Models/<categoria>/
  → Unity: se asigna como hijo "Visual" del prefab existente (material compartido + Animator Controller)
  → prueba en escena Sandbox con la cámara de juego
```

- **Prefab envoltorio obligatorio (decisión 19-10):** el código y los assets de Data **nunca** apuntan a un `.fbx`; apuntan a un **prefab** (`Prefabs/<categoria>/PF_<nombre>`) que lleva el FBX con **`mat_palette` asignado** (los FBX se importan con `materialImportMode = None`). Cambiar a un modelo más elaborado = cambiar el prefab, sin tocar código. Vale para el kit de terreno (relieves, laguna, río, árboles, detalles), edificios, unidades y props.
- **Contrato del tinte de tapa:** la tapa es la **ranura 0** y el material usa la propiedad **`_BaseColor`** (URP Lit/Simple Lit con `mat_palette`). Un modelo con otro shader o con textura de tapa propia debe mantener esas dos cosas; si no, se usa la alternativa de `11_TDD` §6.20 (color por vértice o *instancing*).

- **Archivos fuente `.blend`** en `art-source/` en la raíz del repo (**fuera** de `Assets/`, por Git LFS). En `Assets/` solo entra el `.fbx` exportado.
- **Opcional para humanos:** auto-rig y animaciones base de **Mixamo** (gratuito para uso en juegos; registrar en créditos). **El caballo usa el rig de afk.ai (esqueleto *hoofed*), no uno hecho a mano** (decisión del humano y del Planificador, 29-11, #65): se sube solo la malla del cuerpo, afk.ai devuelve el FBX con el rig y los clips (CC0, sin atribución obligatoria; se registra en créditos), y en Blender se quitan los huesos sin peso y la cola queda en un solo hueso (`tail_1`) porque la cadena de afk.ai es más larga que la cola del modelo. Quedan **37 huesos** (excepción aprobada sobre el tope de 35). **El burro/mula reutiliza el rig del caballo** con otras proporciones [D].
- **Rig humano en `ART-U00` (21-10, [D]):** se usó el **auto-rig de Mixamo sin dedos**, **22 huesos** (se quitaron los 3 huesos hoja sin peso: `HeadTop_End` y los dos `Toe_End`), con nombres `mixamorig:` sin renombrar y avatar *Humanoid* en Unity. Hay **tres FBX**, cada uno con su armadura y sin ninguna animación: `unit_base_a` (hombre A, 1,7 m, piel 2), `unit_base_b` (la misma malla para el realista, piel 1) y `unit_base_mujer` (1,6 m, piel 2); la fuente es `art-source/units/unit_humano_base.blend`. El **socket de la mano** es el punto `Prop` del prefab, que se cuelga de la mano derecha al montar el comunero (`ART-U01`, `ANI-H01/H02`). Si en el juego la mujer debe verse igual de alta, se ajusta la escala del `Visual`, sin remodelar.

### 5.2 Presupuestos

| Elemento | Triángulos | Huesos | Notas |
|---|---:|---:|---|
| Unidad humana | 400–1 000 | ≤ 20 | Una malla base + variantes de vestuario (carcasas, §6.3); props de mano aparte. **Excepciones [D] de `ART-U00` (21-10):** el auto-rig de Mixamo usa **22 huesos** y el cuerpo de la mujer tiene **~1 090 tris** sin prendas. **Decisión 25-10:** las unidades humanas **con ropa** pueden llegar a **~2 300 tris [D]** (el comunero mide 1 940–2 008 + poncho de ~230), **sujeto a la medición de TC-3D-05**: ~40 unidades en el peor caso × 2 300 ≈ 92 k; si no se logran ≥ 60 FPS, recorte de ropa a ~1 500; un LOD de unidades queda para después del curso. **Medición parcial (25-10, Editor, i7 de 13.ª gen y RTX 4060, sin el mapa completo):** 30 unidades → ~500 FPS; 40 → ~480; 80 → ~390; 150 → ~400 de media y 90 de mínimo; en todas el mínimo queda entre 90 y 100 FPS. Falta la prueba formal de TC-3D-05 con el mapa completo (D-04). **Optimización para los grupos de figuras (#179, 30-11):** comunero A con sombrero 1 160 tris, con chullo 1 188, y un poncho nuevo de 130 compartido: **~1 290–1 320 tris por figura** con poncho (antes ~2 200). Los dos cuerpos y el poncho comparten una sola armadura (`armature_comunero_a_01`); se exportan en dos FBX, uno por variante, y comparten los clips de `AC_Humano` (Humanoid) |
| Prop de mano (herramienta, arma, alforjas) | 20–150 | — | Se engancha a un *socket* de la mano (hueso `hand_R`) o de la espalda |
| Jinete (caballo + humano) | 1 200–2 000 | ≤ 35 | Caballo con rig propio; el humano va "montado" como hijo (pose `ride`). **Medida de #65 (29-11):** cuerpo 800 tris, cabezada y rienda 250, montura 100, alforja 76 c/u → **ensillado 1 150** (1 226 con alforja); **37 huesos** (rig de afk.ai, excepción aprobada). **Excepción [D] (decisión del humano, 29-11):** caballo ensillado **≤ 1 250 tris** con la alforja incluida y jinete completo (caballo y comunero) **≤ 3 500**, sujetos a TC-3D-05 |
| Burro/mula con alforjas | 600–1 000 | rig del caballo | Una malla, dos texturas de paleta |
| Unidad como grupo (#179) | pendiente de medir | 22 (mismo rig de Mixamo; excepción [D] de ART-U00, 07 §5.1) | Comunero N = 5 figuras; montadas y realistas, 1 figura hasta tener modelo; la figura de grupo optimizada es tarea del humano (presupuesto pendiente de medir) ([D] Planificador, 29-11) |
| Fauna (oveja, vaca, llama/alpaca, vizcacha) | 50–250 c/u | — | Props estáticos en grupos de 2–4 por casilla |
| Casilla-edificio | 300–1 500 | — | Legible dentro de un hex |
| Ciudad del Cusco (por casilla de la zona) | ≤ 2 000 | — | Kit de bloques + plaza con catedral simplificada; **no destructible** |
| Tile de terreno (hex) | 50–400 | — | Prisma hexagonal; altura según relieve |
| Pieza de camino (centro o rayo) | 10–60 | — | Superpuesta o decal (§6.1.4) |
| Prop (árbol, roca, cerca) | 20–200 | — | Para vestir el mapa |
| **Escena completa** | ≤ 300 000 visibles | — | Mapa de **~450 casillas** (DA-53); la cámara ve ~80–120 a la vez. Terreno con *static batching* o *GPU instancing*. **Decisión 25-10:** el tope de escena es **≤ 300 k triángulos** (unificado con `12` TC-3D-05) y el criterio de verdad es **≥ 60 FPS en el PC de referencia** |

| Aspecto | Especificación |
|---|---|
| Textura | Una textura-paleta 256×256 compartida; sin mapas normales ni PBR complejo |
| Material | 1 material URP *Lit* (o *Simple Lit*) compartido; variante con color de bando por *MaterialPropertyBlock* |
| Escala | 1 unidad Unity = 1 m; humano ≈ 1,7 m **de alto y ~0,5 m de ancho** (hombros); hex ≈ 1,73 m de ancho entre lados planos (*pointy-top*, radio 1 m). **Una unidad por casilla** (`01_GDD` §7.3). Se modela a escala real; si en el juego se ve grande, se ajusta un **`unitVisualScale`** en `UnitVisualSettings` (la vista lo aplica al hijo `Visual` al instanciar; el prefab va a 1; **rango 0,5–1,0, provisional 0,5**, decisión 25-10, se confirma en `ART-B15`; **bajada a 0,30 el 30-11, con `leaderVisualScale` = 0,35 para los líderes y la misma escala para todos los caballos (decisión del humano, #179)**), **sin remodelar** (decisión 17-10). En `ART-B15` se comprueba además la **regla de 60 px a zoom máximo**: a 0,5 el humano mide ~0,85 m y puede dejar de leerse; si no se lee, se sube la escala dentro del rango. El anillo de selección (ART-U10) se dimensiona a la casilla (~1,2 m de diámetro), no a la unidad. **Edificios:** escala real con huella ≤ 6,5 m por lado; `buildingVisualScale` = 0,24 en el hijo `Visual` (uniforme; decisión 11-11, revisada). **Dónde viven las escalas (#37, decisión del humano, 28-11):** `unitVisualScale` (0,5) vive en `UnitVisualSettings` y `buildingVisualScale` (0,24) en `GridVisualSettings`; la vista los aplica al `Visual` al instanciar y **los prefabs `PF_Unit_*`, `PF_Bld_*` y `PF_Prop_*` van a escala 1**. Los props de mano **heredan la escala de la unidad** (guardan la proporción con ella; el código solo compensa la escala de importación del rig). La escala de la fauna va con su Issue (G10). Sin altura mínima: el edificio puede ser más bajo que las unidades a 0,5; se identifica por el icono flotante (§6.2), la silueta y el borde de zona. Se confirma en `ART-B15` con la regla de 60 px y el icono visible a zoom máximo |
| Pivote | En los pies (unidades) o en el centro de la base (hex/edificios) |
| Orientación | Mirando a +Z en Unity |
| Nombres | `categoria_nombre_variante` en minúsculas: `unit_comunero_a.fbx`, `prop_taclla.fbx`, `anim_humano_walk.fbx`, `bld_deposito_01.fbx`, `terr_valle_01.fbx`, `relief_colina_01.fbx`, `road_real_rayo.fbx`, `fauna_llama.fbx`, `ill_final_01.png` |
| Peso total de arte | < 150 MB en build |

### 5.3 Animaciones

Se comparten entre todas las unidades humanas (mismo rig). Duración corta, en bucle cuando corresponde, a 24–30 fps. **El prop cambia, el clip no:** un único `work` sirve para taclla, hacha, martillo y pico; un único `attack_ranged` para huaraca y mosquete.

| Clip | Humano | Caballo (y burro/mula) | Uso | Prio |
|---|:-:|:-:|---|:-:|
| `idle` | ✅ | ✅ | Reposo (2 variantes si hay tiempo) | P0 |
| `walk` | ✅ | ✅ | Movimiento entre hex | P0 |
| `work` | ✅ | — | Trabajo en bucle (TileWork) y fabricación: cosechar, talar, forjar, desmantelar | P0 |
| `attack_melee` | ✅ | — | Lanza | P0 |
| `ride` | ✅ | — | Pose sentada sobre el caballo (jinete, líderes montados) | P0 |
| `retreat` | ✅ | ✅ | Unidad vencida: se da la vuelta, se aleja y se desvanece (**sin animación de muerte**) | P0 |
| `attack_ranged` | ✅ | — | Huaraca / mosquete (variante con prop). Sin él: `attack_melee` | P1 |
| `hit` | ✅ | ✅ | Recibir daño | P1 |
| `gallop` | — | ✅ | Carga del jinete | P2 |
| `lookout` | ✅ | — | Oteando (exploración) | P2 |

- **`walkSpeed` de referencia = 1,6 m/s a escala 1,0** (decisión 25-10): `walk` de Mixamo *In Place*, ciclo de 1,03 s (32 fotogramas a 30 fps), zancada ~1,67 m. **Idles:** `idle` (8,3 s) e `idle_b` (9,9 s). Los clips están en `Art/Animations/Humanos/` y se usan con el avatar *Humanoid* del comunero.
- **Ritmo de movimiento (decisión 25-10):** el ritmo del juego no depende de la animación. `unitMoveSpeed` (m/s en el mundo) es un **dato de Presentación** en un asset de unidades, con valor inicial **1,6 m/s** (~1 s por casilla; se afina en playtest). `Animator.speed = unitMoveSpeed ÷ (walkSpeed × unitVisualScale)` (`unitVisualScale` es el dato de `UnitVisualSettings`, no la escala del prefab; #37), con **tope de 2,0** (con 1,6 m/s y escala 0,5 da justo 2,0, sin patinaje). Si se supera el tope, se acepta un leve patinaje; un clip de carrera queda en el backlog post-curso. Lo implementa el agente de código en US-05. **Datos (decisión 25-10):** `unitMoveSpeed` (presentación, único en el MVP) y `humanWalkSpeed` = 1,6 m/s; la escala sale del `Visual` de cada prefab; el picking (`pickRadius`, `pickHeight`) va en la raíz del prefab, no en el `Visual`.
- **Con `unitVisualScale` 0,30:** `unitMoveSpeed` = 1,2 m/s y `maxAnimatorSpeed` = 2,5 (decisión del humano, 30-11; antes 1,6 y 2). Las figuras del grupo (#179) van a `unitMoveSpeed` × 1,15 = 1,38 m/s; el leve patinaje que queda se acepta.
- **Clips del caballo (decisión del humano, 29-11):** `run` = movimiento entre casillas (en lugar de `walk`); `idle` por defecto; `walk` reservado para G10 (fauna ambiental con *flocking*, post-curso; solo decorado, sin reglas). Vienen de afk.ai, en el sitio (*Bake Into Pose*): `idle` 81 fotogramas, `walk` 30 y `run` 14, a 30 fps. `run` cubre `gallop` (ANI-C05). **Retirada del caballo (#80, 29-11):** gira y se desvanece (fundido), sin clip; lo implementa #58. **Golpe (decisión del humano, 29-11):** en lugar de los clips `hit` (ANI-H07, ANI-C04; el clip pasa al backlog post-curso), un **destello en código** para todas las unidades: dos pulsos de ~0,15 s hacia Carmín apagado `#8E2F2F` (celda Peligro), respetando los tintes de las ranuras 1 y 2 (`MaterialPropertyBlock` o emisión); lo implementa #58. La línea roja «sin muerte» sigue vigente en toda la versión del curso (ver backlog post-curso, sección H, versión comercial).
- **Grupo (#179, [D] Planificador, 29-11):** idle con desfase por figura, walk en formación, work con el bool `Work` (#46). Las figuras que sobran por PV se van caminando y se encogen (provisional, #58 pondrá el fundido). Caballos del Establo: walk e idle entre `anchor_flock_NN`, con `unitVisualScale` (decisión del humano, 30-11; ver §6.1.2b).
- **Montar / desmontar / equipar:** sin clip. Cambio instantáneo del hijo `Visual` (o del prop) con un breve fundido + sonido (`08_Identidad_Sonora`).
- **Sin animaciones por terreno (DA-52)** ✅: ni para caminar ni para combatir. El terreno se comunica con **velocidad de desplazamiento**, **altura** del modelo sobre el relieve y **efectos** (salpicadura al cruzar el río, polvo en la puna, P1). En la ciudad se usan las mismas animaciones: la fortificación (+2/+3) es regla, no animación.
- 🔵 Futuro: *IK de pies* para apoyar bien en pendientes y alguna variante de combate. Es pulido, no requisito.
- **Fauna:** sin animaciones (props estáticos); 🔵 Futuro: balanceo simple por shader.

### 5.4 Iluminación y cámara
- Luz direccional cálida (tarde andina) + luz ambiental azulada suave; sombras suaves de baja resolución.
- **Cámara de juego (DA-60, P-03 §3):** *StarCraft* y *Age of Empires II* son 2D isométricos; aquí el mismo "look" se logra con **perspectiva de ángulo fijo**: inclinación **~55°** y **FOV bajo (~30–35°)**, casi isométrica pero con profundidad para **leer el relieve** (colinas y montañas importan en las reglas). Zoom por altura, limitado, con la inclinación suavizada (más cerca = un poco más baja). WASD, arrastre con botón central, bordes de pantalla opcional, límites del mapa. Con el mapa de ~450 casillas: zoom de "vista de región" que oculta props menores.
- **Rotación en pasos de 60°** con **Q/E** (alineada al hexágono) 🟢 **P1**: sirve para ver detrás de las montañas.
- 🟡 **Silueta de unidades tapadas por el relieve** (URP *Render Objects*): contorno plano del color de bando, sin detalle.
- La ortográfica queda como alternativa (un solo ajuste de Cinemachine 3); se compara en la prueba vertical A1. Desventaja: el relieve se ve plano.
- Validar siempre la legibilidad (siluetas a 60 px, §1.1) con **esta** cámara, en los extremos del zoom.
- **Valores de ART-P02 (16-10, [D]; validados en `Sandbox_Terrain` con el prefab `PF_LightingRig`).** El Planificador los pasa a `01` §18.6 y `11`:

  | Ajuste | Valor |
  |---|---|
  | **Sol** (Directional) | Color `#FFE0B8`, intensidad **1,5**, rotación **(45°, 90°, 0°)** fija en el mundo, Soft Shadows con Strength 0,8. Se eligió una luz **lateral** entre 4 azimuts: con la luz en el mismo sentido que la cámara las laderas visibles quedan todas en sombra y el relieve se aplana |
  | **Ambiente** | *Environment Lighting*: Gradient. Cielo `#252A32` · horizonte `#464D58` · suelo `#363532` (frío y oscuro, para dar contraste a las caras iluminadas). Sin skybox ni GI horneado. **Vive en la escena, no en el prefab:** repetirlo en `Main.unity` (o un componente en el rig que lo aplique, propuesta para el agente de código) |
  | **Volume** | `VP_LightingRig`: solo *Tonemapping* (Neutral). En la cámara de pruebas el *Post Processing* estaba **apagado** y las validaciones se hicieron sin él: activarlo en la cámara de `Main` si se quiere usar |
  | **Sombras** (URP Assets) | PC (`PC_RPAsset`): resolución 1024, distancia 40 m, 2 cascadas, suaves. Mobile: 512, 30 m, 1 cascada, suaves |
  | **Cámara** | Perspectiva, inclinación **55°**, FOV **32°** |
  | **Zoom por altura** | Mínimo **7 m**, máximo **16 m**. El foco queda en el suelo con la cámara a una distancia horizontal ≈ 0,70 × altura (p. ej. posición `(0, 7,4, −5,2)`) |
  | **Inclinación según zoom** | 55° validada en los dos extremos. La curva "más cerca = algo más baja" (p. ej. 50° → 55°) **no se probó**: queda para T-01 |
  | **Rotación 60° (Q/E)** | La luz lateral funciona a 0° y a 60° (la montaña no queda a contraluz) |

  - **DA-60, recomendación: perspectiva.** (1) Es la base de estos documentos y, con FOV 32°, la ortográfica no leyó mejor el relieve en las capturas. (2) El zoom por altura y la distancia de sombra funcionan de forma natural; en ortográfica el zoom es un tamaño y esos ajustes dejan de depender de la altura. (3) La leve perspectiva da paralaje al rotar y hace que las montañas se lean más altas. A favor de la ortográfica: el tamaño de la casilla en pantalla es constante, lo que simplifica los iconos. Decide el Planificador.
  - **Resultado de la validación:** plano, colina y montaña se distinguen en color y en escala de grises (adelanto de TC-3D-06); los tintes de tapa (valle, pradera, puna) no derivan con la luz cálida y el blanco no se quema; el agua de río y laguna y los árboles se leen; la niebla se distingue en los 3 estados; al zoom máximo (16 m) se mantiene la lectura del relieve y las sombras llegan. Las capturas se verificaron en la sesión y **no se versionan**.
  - **Observaciones [D] para el Planificador:** (a) en grises la **colina se separa de la pradera solo por un gradiente suave**: se propone subir su cima de 0,4 m a ~0,55 m (`ReliefHeights`, `11` §6.20), a valorar con las variantes del S5 (ART-T16); (b) la cara de la montaña en sombra queda **casi negra**: revisar con las unidades (#17, #21) y, si se pierden, subir el color de suelo del ambiente (p. ej. hacia `#4A4944`); (c) en grises el **agua** y la tapa visible tienen un valor parecido: se lee por forma y borde; si se quiere reforzar, bajar 10–15 % la luminosidad de la celda de agua (§3.3).
  - **Para T-01 (código):** respetar inclinación 55°, FOV 32°, alturas 7–16 m, foco en el suelo (distancia ≈ 0,70 × altura), rotación en pasos de 60° alrededor del foco (eje Y) y la curva de inclinación pendiente. La cámara de pruebas es una `Camera` normal en `Sandbox_Terrain`, sin Cinemachine.
- **Niebla de guerra en 3D:** hex no explorado = oscuro y desaturado con "nube" baja; explorado = desaturado; visible = color pleno (TDD §6.3). La visión la limita el **relieve** (la montaña bloquea, la cima ve por encima): la niebla solo muestra el resultado.
  - **Qué se ve por estado (decisión 16-10, ART-P02):**

    | Estado | Se ve | Se oculta |
    |---|---|---|
    | No explorado | **Geografía**: forma de relieve, color base de la tapa, ríos, caminos y los **asentamientos** (pueblos y Cusco, con su icono: el jugador sabe dónde están) | Detalles (matorral, ichu, piedras), **árboles** (cobertura), **recursos** (fauna, frutales, chacras) y edificios que no son de asentamiento |
    | Explorado | Todo, oscurecido, con el **último estado conocido** (`01_GDD`) | Unidades enemigas y caballos (`11_TDD`, Niebla visual) |
    | Visible | Todo | — |

  - **Color por estado (MVP, [D]):** multiplicador de `_BaseColor` por `MaterialPropertyBlock` en todos los renderers de la casilla: no explorado **(0,16 · 0,17 · 0,21)**, explorado **(0,60 · 0,60 · 0,62)**, visible **blanco**. Los valores viven en un asset de Presentación (no en código). Es una **aproximación**: oscurece y tiñe, no desatura. Es el método del MVP.
  - **Ríos (decisión 29-10, reabre 16-10):** cada arista toma el estado más conocido de sus dos casillas (Visible > Explorado > No explorado) y usa los mismos factores de niebla que la tierra (probado en Sandbox_Grid). Los segmentos que se solapan van separados 1 mm en altura para evitar z-fighting. ART-T21 (S5) puede reemplazarlo sin tocar el Dominio.
  - **Sprint 5 — niebla por posición (ART-T21, P1, opción B):** un **shader propio** (Shader Graph, URP) para terreno, props, ríos y laguna que lee una **textura de niebla** con la posición XZ del mundo (1 texel por casilla; el código la escribe desde `VisibilityMap`). Da desaturación real, oscurecido y bordes suaves, sin costuras en ríos (dos piezas en el mismo punto leen el mismo texel) y sin `MaterialPropertyBlock` de niebla por objeto. La nube baja sigue en ART-T09. **Punto de control: mié 18 nov.** Si T21 no está listo, se aplica la opción A en ART-T09: estado de la arista = el más conocido de sus dos casillas (en `RiverLayout`), factores propios del río en `FogVisualSettings` y 1 mm de separación de altura entre segmentos solapados.
  - Más allá del curso: niebla como *Renderer Feature* de URP con nubes volumétricas (`10_Plan` §11).

## 6. Elementos visuales

### 6.1 Terrenos (casilla por capas con anclajes, DA-48; decisiones del 07-10-2026)
La casilla se dibuja **por capas**, igual que se pinta en el editor de mapa: terreno base → relieve → cobertura → recurso → camino → edificio/obra → borde de zona. Cada capa es un hijo visual independiente: cambiar una capa no rehace las demás. Los **ríos** no son una capa de la casilla: van sobre sus aristas (§6.1.8).

**Cómo se arma una casilla (pipeline por capas):**
1. **Forma de relieve** = la única malla de la casilla: plano, colina o montaña (§6.1.2). Su tapa usa la celda **blanca "Tapa"** de la paleta (§3.3).
2. **Terreno base** = el **color de la tapa** (el juego tiñe la celda blanca "Tapa" con `MaterialPropertyBlock` según `TerrainDefinition.paletteColor`) + un conjunto de **detalles** (props sueltos).
3. **Detalles, árboles y unidad/edificio** se instancian en los **anclajes** (`Empty`) que la forma de relieve exporta dentro de su FBX (§6.1.2b). Así todo sigue la altura y la forma del relieve.

#### 6.1.1 Terreno base (color de la tapa + detalles; ya no es una malla)
| Terreno base | Color de la tapa (`paletteColor`) | Detalles (props, §6.1.1b) | Nota |
|---|---|---|---|
| Valle (cultivable) | Verde valle | Matorral **[D]** | Las **plantas de cultivo son props del recurso** (§6.1.5) y los surcos, de la chacra (§6.2); nada de eso es del valle |
| Pradera / pajonal | **Verde pradera `#8DB275`** (decisión 25-10) | Mata de ichu | Condición: en la captura en grises, **Puna** debe distinguirse de pradera y valle (cuesta 2 de movimiento); valle y pradera pueden parecerse (reglas casi iguales). Comprobado con la luminancia (Rec. 601): pradera 160, valle 152, puna 125 → puna se separa 35 puntos de la pradera |
| Puna | Verde puna | Mata de ichu + piedras | Más piedra que la pradera **[D]** |
| Laguna (agua) | Azul laguna | — | **Casilla completa, pieza propia** (`terr_laguna_01`): **solo agua, sin orilla**, con la superficie ~0,05 m **por debajo de la tapa del plano** (~0,15 m); **intransitable**. La orilla la forman las **laderas** (ranura 1, gris piedra) de las casillas de tierra vecinas. Solo terreno: sin relieve, camino, recurso, bosque ni edificio (decisión 22-10). Decisión de planificación 13-10 |
| Ciudad | Ocre + adobe | — | Suelo de ciudad bajo el kit del Cusco o del pueblo |

- Qué detalles usa cada terreno es un dato **[D]** (no código).
- **Cuántos `anchor_decor` se llenan por terreno** (`TerrainDefinition.detailAnchorCount`, decisión 19-10, valores iniciales [D] que se ajustan con TC-3D-05, ≤ 300 k triángulos, decisión 25-10): Valle **2** · Pradera/pajonal **2** · Puna **3** · Ciudad **0** · Laguna **0**. Con bosque, los árboles van en `anchor_tree` aparte (3–4). **Casilla con recurso de cultivo** (maíz, papa, quinua, trigo): el prop del cultivo ocupa **3** `anchor_decor` (`anchor_decor_01…03`) en lugar de los detalles del terreno **[D]**, valor visual provisional que se ajusta con TC-3D-05 (se baja si cae de 60 FPS o pasa de 300 k tris; Planificador, 26-11, #49).
- **Ciudad sin prefab propio todavía:** la casilla de ciudad usa la forma de relieve con la tapa teñida **Ocre** hasta que exista el kit de pueblo/Cusco (ART-T07).
- **Celda de la tapa [D, revisado por planificación 07-10]:** la tapa apunta a la celda **blanca "Tapa" (fila 2, col 3)**, que ya existe en blanco en la textura de `ART-P01` (§3.3), **no** a Crema: el tinte multiplica el color de la celda, y sobre Crema todos los terrenos saldrían más cálidos y apagados. Así el color final de la tapa es exactamente `TerrainDefinition.paletteColor`.
- **Dos ranuras de material en cada forma de relieve:** ranura 0 = **tapa**, ranura 1 = **laderas** (ambas con `mat_palette`). `TileView` aplica el `MaterialPropertyBlock` **solo a la ranura 0** (`renderer.SetPropertyBlock(mpb, 0)`); las laderas en gris piedra no se tiñen. En Blender: dos *material slots* (`0_Tapa` y `1_Laderas`) y las caras de la tapa asignadas al primero. **Antes de exportar: `Edit Mode → Mesh → Sort Elements → Material`** (las caras de la tapa deben ir **primero** en la malla): Unity numera las ranuras en el orden en que aparecen las caras, no por el índice del material, y sin ordenar la tapa puede quedar como ranura 1 (hallazgo del 14-10 con `TerrainTintTest`). Esto **cierra la duda** del color de la tapa: una sola malla por relieve, tapa tintable.
- La laguna **no** se tiñe: lleva sus propias celdas (Azul laguna en la superficie, Gris piedra en los laterales) y un solo material. Sin bisel ni orilla propia, **las lagunas adyacentes se funden** sin piezas extra. Si más adelante se quiere una orilla por arista derivada de las vecinas, queda como **P1 opcional del Sprint 5** (`09` §9.4); hoy no se hace.

#### 6.1.1b Detalles (props sueltos)
| Prop | Variantes | Presupuesto |
|---|---|---|
| Mata de ichu | 2–3 | 20–200 tris c/u (prop) |
| Piedras | 2–3 | ídem |
| Matorral | 2–3 | ídem |

Se instancian en `anchor_decor_01…05` de la forma de relieve: nunca en el centro (`anchor_center`), para no tapar la unidad.

#### 6.1.2 Relieve (3 mallas con altura y anclajes) [D, ajustar en A1]
| Relieve | Malla | Altura de la tapa | Lectura |
|---|---|---:|---|
| Plano | Prisma bajo | ~0,2 m | Normal |
| Colina | Prisma bajo (igual que el plano, borde a ~0,2 m) con una **loma redondeada** de 3 anillos que sube hasta la cima; laderas con franjas de roca | **cima ~0,4 m** (borde ~0,2 m) **[D, rebajada de ~0,6 m tras probarla en A1, 14-10]** | Se reconoce por la loma y la sombra |
| Montaña | Prisma bajo (borde a ~0,2 m, como el plano) con una **masa rocosa alta** de varios anillos y **parches de roca** (celda propia, §3.3) en las laderas | **cima ~0,9 m** (borde ~0,2 m) **[D, rebajada de ~1,2 m (pico ~2 m) tras probarla en A1, 14-10]** | Silueta dominante, más alta que la colina (cima ~0,4 m); la regla de visión (`01_GDD` §7.4) no depende de la altura visual |

- La **tapa** usa la celda blanca "Tapa", tintable (§6.1.1); las **laderas** van en **gris piedra**. Las unidades y edificios se apoyan a la altura de la tapa.
- **Sin bisel ni marco en la tapa (planificación 14-10) [D]:** la tapa llega **plana hasta el borde** del hexágono. Así dos casillas vecinas de la misma altura se ven como **un solo terreno continuo** (como las lagunas) y los caminos y ríos pasan de una casilla a otra sin escalón. Las divisiones solo se ven donde cambia el relieve (laderas de colina y montaña), que es donde aportan información.
- **La rejilla es un overlay, no geometría:** las líneas del hexágono las dibuja el juego encima del terreno (líneas finas que siguen la altura de cada casilla) y se muestran **durante la previsualización de movimiento, al seleccionar una unidad y con la tecla `G`** (alternar). Fuera de esos momentos el terreno se ve natural.
- 🟡 Variación sutil: `TileView` puede variar ±3 % el tono de cada tapa según su coordenada, para que una llanura no parezca un tablero.
- **Variantes de malla por relieve (planificación 14-10) [D]:** cada relieve admite una **lista** de mallas (hoy 1; **3 para colina y montaña** en el Sprint 5, P1; el plano se varía solo con tono y detalles). `TileView` elige la variante y una **rotación en pasos de 60°** de forma **determinista** a partir de la coordenada de la casilla (sin dato nuevo en el mapa, el editor ni el guardado). Toda variante cumple el **contrato común**:
  1. hex *pointy-top* de radio 1 m, pivote en el centro de la base;
  2. **mismo perímetro**: la tapa llega al borde a la misma altura que las demás piezas de ese relieve (empalme sin costura con cualquier vecina y en cualquier rotación);
  3. **misma cima** ±0,02 m respecto a `ReliefHeights` (no rompe el picking ni la colocación de unidades);
  4. los **10 anclajes** con los mismos nombres (rotan con la malla);
  5. las **2 ranuras de material** (0 tapa tintable, 1 laderas);
  6. **(desde el Sprint 5, ART-T20)** una **faja plana de ~0,2 m** en todo el borde, a la altura del borde (~0,2 m), antes de que empiece la loma o la masa rocosa: ahí se apoya el río sin hundirse ni flotar.
  Nombres: `rel_colina_01…03`, `rel_montana_01…03`. La misma elección determinista sirve para variar qué detalle va en cada `anchor_decor`.
- En montaña **no se construye** (P-02 §17): no hace falta resolver edificios sobre el pico. El pico se modela **desplazado del centro** para dejar `anchor_center` libre sobre la tapa **[D]**.
- Legibilidad: plano, colina y montaña deben distinguirse **en escala de grises** desde la cámara de juego.
- Nombres de archivo **[D]**: `rel_plano_01.fbx`, `rel_colina_01.fbx`, `rel_montana_01.fbx`.

#### 6.1.2b Anclajes (Empties exportados en el FBX)
Cada forma de relieve lleva estos `Empty`, con **estos nombres exactos**:

| Anclaje | Cantidad | Para qué lo instancia `TileView` |
|---|---:|---|
| `anchor_center` | 1 | Unidad o edificio |
| `anchor_decor_01 … 05` | 5 | Detalles del terreno base (§6.1.1b) |
| `anchor_tree_01 … 04` | 4 | Árboles del bosque, **hacia el borde** del hex |
| `anchor_crop_01 … NN` | **[D]** (la chacra trae 30; hasta 31, numerados sin huecos; ajustable con TC-3D-05) | **Solo en el prefab de la chacra:** plantas del cultivo de la casilla. Van en los surcos, sin tapar `anchor_center`; el código compensa la escala 0,24 del `Visual` (#49) |
| `anchor_flock_01 … 06` | 6 | **Solo en el prefab del establo:** puntos en el suelo del corral abierto (≥ 3,5 × 3 m a escala de prefab) entre los que caminan los caballos del establo (#74, decisión del Planificador, 29-11). **Ampliado en #179 (30-11):** con `unitVisualScale` 0,30 el corral quedaba chico; el establo pasa a **6,25 × 6,26 m** de huella (590 tris), dentro del tope de 6,5 m |

- **Escala de las figuras dentro de un edificio:** las plantas de `anchor_crop` son hijas del `Visual` y **heredan `buildingVisualScale`** (0,24) (aplicación de #49, 29-11). Los caballos de `anchor_flock` **no**: todos los caballos (sueltos, montados y del corral) usan `unitVisualScale` (0,30) (decisión del humano, 30-11, #179; reemplaza la del 29-11). `FlockView` los crea **en el mundo**, no como hijos del edificio, con `unitVisualScale` en su `Visual`, igual que un caballo suelto; el `anchor_flock_NN` solo da la posición. En el mundo, un caballo mide ~0,66 m y el corral abierto de 3,5 × 3 m mide ~0,84 × 0,72 m: caben pocos caminando a la vez. Si no se lee bien, se afina `FlockSettings_Establo` (separación, espera) o se amplía el corral en el prefab, dentro de la huella de 6,5 m.

- **Edificios en el mapa (decisión del humano, 26-11, #49):** cada edificio con `BuildingDefinition.visualPrefab` se instancia en `anchor_center` **mirando a +Z del mapa, sin girar con el relieve**. Una casilla **con edificio no llena `anchor_decor`** (ni detalles del terreno ni props del recurso): en la chacra, las plantas van en sus `anchor_crop_NN`. **Orientación (decisión del humano, 26-11):** cada modelo conserva su propio frente; no se exige que todos miren al mismo lado (la herrería, por ejemplo, mira al revés que el depósito y la chacra). El jugador gira la cámara y los edificios girados dan variedad. Que cada edificio gire al azar en una de las 6 direcciones queda como propuesta para el backlog del Planificador.

- Los `Empty` se posan sobre la **superficie de la tapa** (siguen la loma de la colina). `TileView` solo instancia árboles donde la cobertura es bosque (nunca en montaña ni laguna, §6.1.3).
- En Blender: `Add → Empty → Plain Axes`, nombrar exactamente, y en la exportación FBX incluir el tipo de objeto **Empty** además de **Mesh** (`Object Types`). En Unity aparecen como hijos del modelo.
- Verificación: en el Sandbox, un cubo de prueba en cada `anchor_*` debe quedar sobre la tapa, no dentro ni flotando.

#### 6.1.3 Cobertura: bosque
- **Árboles** low-poly (2 modelos), de **3 a 4** por casilla, instanciados en `anchor_tree_01…04` (antes 3–5) sobre cualquier terreno base y relieve (salvo montaña y agua). Especies **(planificación 14-10)**: **queñual** (tronco rojizo, copa baja e irregular) y **aliso** (copa verde, más alto), ambos en `05_Lore` §3.3 **[B]**. **Sin roble** (no es nativo de los Andes peruanos) y **sin eucaliptos** (posteriores a 1780). Paleta: se puede reservar **1 celda libre 'Verde oscuro'** para el follaje (§3.3).
- **Frutales (recurso, decisión 14-10):** la casilla con el recurso *frutales* muestra **1–2 capulíes** (ART-T18: copa redondeada, racimos de fruto oscuro) y **2–3 molles** (ART-T19, variante de matorral: copa colgante verde claro, racimos rojizos) en los `anchor_decor`, en lugar de los detalles de valle. Solo en valles fuera de pueblos y ciudades (`02_LDD` §4). Paleta: 'Verde oscuro' para el follaje del capulí; el fruto usa una celda oscura existente (o 1 celda 'Fruto oscuro' si ninguna sirve). Al agotarse el stock **los árboles se quedan** y solo se oculta el icono del recurso. Nunca como cobertura de bosque.
- Al agotarse el stock de madera **el bosque sigue existiendo** (DA-47): no hay cambio visual obligatorio. 🟡 Extensión: 1–2 tocones como indicador.
- **El bosque oculta (P-03 §2.3):** es abstracción de cobertura (bosquecillos, quebradas, matorrales) **[D]**. Legibilidad:
  - Los árboles **no deben tapar** la unidad propia: se colocan hacia el borde del hex y dejan libre el centro; la unidad propia en bosque se ve normal (o semitransparente si además está *Oculta*, §6.3.6).
  - Unidad enemiga en bosque **no vista**: no se dibuja nada (ni silueta, ni marcador): el jugador solo ve el bosque.
  - Unidad enemiga en bosque **revelada** (adyacente o tras atacar): se dibuja normal + el mismo **destello de "revelado"** de §6.3.6; queda visible hasta el final del siguiente turno enemigo.
  - El tooltip de la casilla de bosque recuerda que oculta a las unidades (`04_Guion` TT-02).

#### 6.1.4 Caminos procedurales (DA-30)
- Piezas: **centro + rayo × 2 niveles** → `road_sendero_centro`, `road_sendero_rayo`, `road_real_centro`, `road_real_rayo` (4 mallas en total).
- Cada casilla con camino calcula su máscara de 6 bits y la vista coloca el centro + un rayo rotado 60°·k por conexión. El **sendero** es tierra estrecha (ocre); el **camino real** es más ancho con bordes de piedra.
- Entre casillas de distinto relieve el rayo debe seguir la pendiente. Dos opciones, se decide en **ART-T06 (S5)**: malla superpuesta con los vértices del extremo ajustados a la altura del vecino, o **URP Decal Projector** proyectado sobre el terreno. Hasta entonces el rayo greybox de US-02 sube en recta del centro al borde y puede quedar cortado bajo la loma (limitación conocida).
- **Variantes de camino (decisión 19-10, ART-T22, P1 S5, opción A):** cada nivel tiene una **lista** de centros y de rayos; `RoadView` elige con `TileVisualHash` (como `ReliefVisualSet`). Piezas por patrón de máscara (curvas y rectas, opción B) y cinta procedural `TerrainDrape` (opción C) quedan en el backlog post-curso (`10_Plan` §11).

#### 6.1.5 Recursos (fauna y cultivos) como props pequeños (DA-51)
| Recurso | Prop | Nota |
|---|---|---|
| Maíz, papa, quinua, trigo | **Prop del cultivo** (plantas), uno por recurso, que `TileView` coloca en los `anchor_decor` de la casilla según su `ResourceNodeDefinition`, como los frutales (§6.1.3). Se ve **con o sin chacra**; no es parte del terreno valle ni de la chacra | (decisión del humano, 26-11, #49). ART-T23 y ART-T24 |
| Ovejas | 3–4 ovejas | Introducidas en la Colonia, presentes en 1780 **[A]** |
| Vacas | 2 vacas | Ídem **[A]** |
| Llamas / alpacas | 2–3 animales; **una malla, dos texturas de paleta** | Identidad andina **[A: fauna; B: uso en 1780]** |
| Vizcachas | 2 vizcachas junto a rocas | Caza; reemplazan a las liebres |

Props estáticos, pequeños y agrupados; nunca tapan la unidad que está en la casilla. El icono del recurso (UI) acompaña al prop en la vista de región.

#### 6.1.6 Bordes de asentamiento (zona de pueblo o de ciudad)
- Línea sobre las **aristas exteriores** del conjunto de casillas de la zona, levemente hacia adentro y por encima del terreno (sigue la altura de cada casilla).
- Patrón por textura de línea (continuo, doble, punteado, rayas) + color de §3.1; el **estandarte** (estrella, rombo, círculo o icono de comunero) va sobre el edificio más alto de la zona.
- Cusco realista: además, relleno interior índigo semitransparente, que desaparece al tomar la ciudad.
- Cambia de estado con un evento (`EventBus`), con una transición breve. En niebla: explorado = desaturado; no explorado = sin borde.

#### 6.1.7 Efectos de terreno (P1)
Salpicadura al cruzar el río y polvo al moverse por la puna: partículas mínimas, sin sonido obligatorio (DA-52).

#### 6.1.8 Ríos en aristas (decisión del 07-10-2026) [D]
El río **no es un terreno base ni una casilla**: va sobre los **bordes entre casillas**. Las casillas a ambos lados conservan su terreno (valle, pueblo…).
- **Datos:** máscara de **6 bits de aristas con río** por casilla, simétrica entre vecinas (`MapValidator` lo comprueba, TC-MAP-15). El editor de mapa pinta aristas (`11_TDD` §6.21).
- **Pieza única (decisión 15-10, reemplaza segmento + unión):** `riv_segmento_01.fbx`, franja de **1,3 × 0,3 m** con **extremos redondos** (semicírculos de radio 0,15 m centrados en los dos vértices de la arista) y **dos capas**: orilla **ocre** a +0,006 m y agua **Azul laguna** a +0,012 m sobre la tapa, centrada en la arista. Eje largo en **X**, origen en el centro.
  - Los extremos redondos de dos segmentos que comparten vértice forman **solos** el codo y la confluencia (como un trazo con uniones redondas); el agua siempre queda por encima de la orilla vecina. **Sin piezas de unión ni lógica de vértices.**
  - Altura: todos los relieves tienen el **borde a ~0,2 m** (§6.1.2), así que la franja se apoya a la altura del borde común, sin depender de qué casilla es más alta.
- La vista dibuja cada arista **una sola vez**: cada casilla recorre solo las direcciones **E, NE y NW** de su máscara (las otras tres las dibuja la vecina) y coloca una instancia en el **punto medio de la arista**, con giro Y = **90°, 30° y −30°** respectivamente (hex *pointy-top*).
- **Laguna:** v0 sin pieza propia; en la desembocadura el extremo redondo asoma ~0,15 m sobre el agua. Pieza de desembocadura (`riv_salida_01`) **opcional**: **ya existe** (adelantada en A1, 19 tris, X de −0,65 a +0,80 m). Es el segmento con el extremo +X convertido en una **rampa que se ensancha hasta ~1,04 m y baja hasta el nivel de la laguna (~0,15 m)**; el extremo −X sigue redondo. Su uso en el juego (elegirla cuando la tercera casilla de un extremo es laguna, con giro 0° o 180°) está **pendiente de aprobación del Planificador** y el código aún no la usa. El río **no bloquea la visión**.
- **Regla de relieve (decisión 15-10, guiada por datos):** el río solo va en aristas cuyas **dos casillas** tienen un relieve con `allowsRiver = true` (`ReliefRules`, `11_TDD` §5) y no son laguna. `MapValidator` lo rechaza y el pincel de aristas no lo pinta (TC-MAP-17). **Hasta el Sprint 5** solo el plano lo permite: la lámina es plana y junto a una colina o montaña se hundiría en la loma o quedaría flotando.
- **Ríos por colinas y montañas (Sprint 5, P1, ART-T20):** el borde de cada arista está siempre a ~0,2 m, así que el cauce nunca sube ni baja; el problema es solo la mitad de la franja (0,15 m) que entra en la casilla vecina. Solución: colinas y montañas llevan una **faja plana de ~0,2 m** en el borde (punto 6 del contrato de §6.1.2) y se pone `allowsRiver = true` en sus reglas: **sin código nuevo** y el mismo `riv_segmento_01`. Entre dos montañas el río se lee como una **quebrada**. Para escenarios futuros basta con cambiar el dato.
- **A futuro (fuera del alcance de la entrega):** malla procedural que se **adapta al relieve** (`TerrainDrape`: muestrea la altura de la malla de relieve y genera una cinta), la misma pieza que puede usar el camino de ART-T06 (§6.1.4). Permitiría ríos con curvas suavizadas (spline) o que crucen casillas por dentro.
- Cruce con camino: si el camino real cruza esa arista (puente o vado) **no hay recargo** de movimiento (`03_Balance` §6.1); el rayo del camino se dibuja por encima del segmento. Un puente con modelo propio queda fuera del kit v0.
- Reglas: cruzar una arista con río cuesta **+1** y atacar **a través** de ella da **−2** al atacante (`03_Balance` §6.1 y §9). Arte y efectos (salpicadura, §6.1.7) no cambian esas reglas.

### 6.2 Casillas-edificio
Todos: **modelo + icono flotante** para no confundirse en la niebla. Las iglesias se modelan como patrimonio vivo (**sin fuego, sin daño**).

| Edificio | Forma clave | Nivel |
|---|---|---|
| Base de mando (Tungasuca) | Casa de adobe mayor + estandarte rebelde | 🟢 |
| Chacra | Surcos, cerca pequeña, costales (ranura 1) y choza de guardián **[D]**. **Sin plantas:** las pone el prop del cultivo (§6.1.5) (decisión del humano, 26-11, #49). Las plantas van en los `anchor_crop_NN` de la propia chacra (§6.1.2b), no en los `anchor_decor` de la casilla; la choza, los costales y la cerca se reparten libremente **[D]**, con el centro libre para la unidad | 🟢 |
| Corral | Cerco de piedra + ovejas/llamas (props de §6.1.5) | 🟢 |
| **Corral de Tinta** | Modelo propio a partir del corral: muestra el **textil** (vellones, tendal o telar de cintura) y la **salida del arriero** (estaca con alforjas); sin animales hasta la fauna (G10). Ranura 1 solo en tela o cerámica (#54, decisión del humano, 28-11) | 🟢 |
| **Depósito** (almacén + despensa) | Galpón con costales y cajas visibles | 🟢 |
| **Herrería** | Fragua con chimenea y yunque; hijo opcional `Activo` del prefab (en la herrería, la brasa), que el código activa con una orden en curso; el contador de turnos es ART-B08 | 🟢 |
| **Herrería improvisada** | Fragua al aire libre bajo toldo (reusa piezas de la herrería) | 🟡 |
| **Establo** | Techo de teja sobre corral con pesebre; caballos visibles si hay | 🟢 |
| **Obraje** | Casa larga con telares visibles por el costado | 🟢 |
| **Casa del corregidor** | Casa colonial con teja y portón; **estado visual por lotes** desmantelados (intacta → a medio desmantelar) | 🟢 |
| **Tambo / posta** | Construcción de piedra junto al camino con corral pequeño | 🟢 inicial · 🟡 construir más |
| **Iglesia / capilla** | Campanario; **solo visual** (lista de habilidades vacía) | 🟢 |
| Pueblo | Casas de adobe + plaza; ocupa hasta **3 casillas** (DA-53) | 🟢 |
| Cusco | Zona de **7–9 casillas**: bloques de casas (3 variantes), plaza de armas con catedral simplificada; **Sacsayhuamán** en colina con muros de piedra | 🟢 |
| Marcador de posición realista | Destacamento descubierto | 🟢 |
| Indicador de progreso | Contador de turnos restantes sobre la casilla (ProductionOrder, TileWork, obra) | 🟢 |

**Contrato de ranuras de edificios (decisión 11-11):** 0 estática · 1 alineación (celda blanca «Tapa», tinte por `MaterialPropertyBlock`, color de `FactionDefinition`; neutral = gris) La ranura 1 va en tela y en piezas pintadas o de cerámica (puertas, paños, sacos, cajas pintadas, jarrones), con un total de ≤ ~20 % de la superficie visible. Nunca en metal, piedra ni techo. La iglesia no lleva ranura 1.

**Placeholder intermedio [D]:** una **casa colonial genérica** (adobe + teja, 2 variantes) con el **icono** del edificio sirve para Obraje, Casa del corregidor, Tambo, Establo y Base de mando mientras no esté su modelo propio (ver `09` §10.2). Con el plazo del 30 nov todos tienen **modelo propio P0**; la casa genérica queda como respaldo.

### 6.3 Unidades: comunero + equipamiento + montura + profesión
`Unidad = Comunero + Equipamiento (1) + Montura/animal (0–1) + Profesión (0–1) + Talento (0–1, 🟡)`. **No hay mallas por tipo de unidad**; la unidad se lee por capas:

| Capa | Qué se ve | Cómo |
|---|---|---|
| Malla base | Comunero (Humano A) · realista (Humano B) · variante de mujer (líderes) | Variantes de la **misma** malla y rig |
| Prendas | Poncho, chullo, chaqueta, chaleco, sombrero… | **Carcasa** (decisión 18-10): malla aparte, algo mayor que el cuerpo, con los pesos del mismo rig, y **una celda de paleta por prenda** (UV colapsada). Lo pegado al cuerpo (pantalón, camisa) puede pintarse por UV en el propio cuerpo, sin tris extra [D]. Cuerpo + prendas ≤ 1 000 tris |
| Equipamiento | **Prop en la mano**: taclla, lazo, martillo, pico, hacha, lanza, huaraca, mosquete, alforjas; o **equipo de explorador** (manta, soga, morral) | Socket `hand_R` (alforjas: al hombro o en el animal; equipo de explorador: sobre el cuerpo) |
| Montura / animal | Caballo ensillado (jinete) · burro/mula con alforjas (arriero) | Humano en pose `ride` / animal al lado |
| Profesión | **Distintivo = prenda de cabeza (chullo o sombrero) tintada** (decisión 25-10); la **faja** es neutra + icono | Ranura 2 (celda blanca, tinte por `MaterialPropertyBlock`) + icono sobre la unidad al seleccionar |
| Bando | Estandarte, anillo (círculo / rombo), **color en la camisa o el poncho** (decisión 24-10) | Ranura 1 (celda blanca, tinte por `MaterialPropertyBlock`); `ART-U09`, `ART-U10` |

**Ropa del comunero y contrato de ranuras (decisión 24-10, `ART-U01`):**
- **Cabeza → variantes:** **chullo** y **sombrero de ala ancha**. Cada unidad recibe **una variante fija según su `UnitId`** (hash determinista, igual que las variantes de relieve, §6.1.2; no es aleatorio en cada partida). Las dos son piezas del **mismo rig** dentro del presupuesto de 1 000 tris. Hasta que `DA-10` las verifique son **formas neutras**: el chullo es **[A]** (prenda andina de uso común) y el sombrero de ala ancha en 1780 es **[B]**; ningún texto del juego afirma nada sobre ellas (`05` §11).
- **El arma equipada se ve en la mano (#37, decisión del humano, 28-11):** el prefab va en `EquipmentDefinition._handProp`, cuelga del hueso de la mano (nombre como dato en `UnitVisualSettings`, `mixamorig:RightHand`) y se cambia al recibir `UnitLoadoutChanged`. Contrato del prefab `PF_Prop_<Nombre>` **[D]**: raíz en el punto de agarre, escala 1 en metros reales (lanza ~2,4 m, mosquete ~1,5 m), una sola ranura (sin alineación); hijo `Visual` con la posición y la rotación que ajustan el prop a la mano. El código compensa la escala del hueso. Las herramientas (taclla, hacha…) usarán el mismo mecanismo cuando tengan modelo. **Hueso por objeto (#38, 28-11):** el hueso de cada prop es un dato opcional del equipamiento (`EquipmentDefinition._handBone`; vacío = la mano de `UnitVisualSettings`). El **lazo** va **al hombro** (`mixamorig:LeftShoulder`); taclla, martillo, pico, hacha y **alforjas**, en la mano. Las alforjas iban al hombro, pero el humano las dejó en la mano porque se leen mejor (decisión del humano, 28-11). Las alforjas sobre el animal de carga quedan para la fauna (G10).
- **Poncho → lo activa el equipamiento, como dato:** `EquipmentDefinition.showsPoncho = true` para las **armas** (lanza, huaraca, mosquete), el **equipo de explorador** y las **alforjas** del arriero (criterio: sale del pueblo, va abrigado); `false` para taclla, lazo, martillo y sin equipo (trabajo en el pueblo o cerca: solo camisa). Al equipar se **activa o desactiva el hijo «poncho»**, sin animación (§5.3).
- **Color de bando en la ropa (estilo «color de equipo»):** **con poncho**, el poncho lleva el color de bando y la **camisa pasa a blanca**; **sin poncho**, la camisa lleva el color de bando. **La forma sigue diciendo el bando sin depender del color** (anillo círculo o rombo y estandarte, daltonismo, §9). Los **auxiliares indígenas realistas** llevan además su distintivo de curacazgo (§8).
- **Ranuras de material de las unidades humanas (contrato):** **0 estática** (UV a celdas de paleta) · **1 bando** (celda blanca «Tapa», tinte por `MaterialPropertyBlock`) · **2 profesión** (celda blanca, tinte por `MaterialPropertyBlock`). Las caras se ordenan por material (*Sort Elements*, §6.1.1). Un solo escritor de `MaterialPropertyBlock` por ranura combina tinte y niebla (§5.4).
- **Poncho (decisión 25-10):** hijo `poncho` **dentro del mismo FBX** (comparte los 22 huesos), **desactivado por defecto**, con **una sola ranura** (bando, celda blanca «Tapa», tinte por `MaterialPropertyBlock`); el cuerpo conserva las 3 ranuras. **Excepción [D] de los líderes (decisión del humano, 30-11, #42–#44):** el cuerpo del líder lleva **una sola ranura** (estática, colores propios por UV), sin tinte de bando ni de profesión; `GarmentTint` no lo pinta (con menos de 3 ranuras no hace nada, sin error). Los distinguen `leaderVisualScale` (0,35), el estandarte de líder (ART-U22) y el anillo de aura. El código escribe el bando en la **ranura 1 del cuerpo** y en la **ranura 0 del poncho**. La tela se acepta como está en el MVP (parte de sus pesos va a los brazos y se estira al levantarlos); su mejora queda para después del curso.
- **`UnitVisualSet` (decisión 25-10):** lista de prefabs «Visual» por tipo de unidad, elegida con un hash del `UnitId` (como `ReliefVisualSet`, §6.1.2). Permite añadir variantes (por ejemplo, de mujer) sin tocar código.
- **Anillo de selección, versión MVP (decisión 29-10, `ART-U10`):** disco transparente sin iluminación, con degradado radial (transparente al centro, opaco hacia el borde) y borde fino y nítido, de ~1,2 m de diámetro. Color por `MaterialPropertyBlock` según el bando (§3.1); las variantes *seleccionado*, *bajo el cursor* y *enemigo* usan el MISMO material (cambia la intensidad o el grosor del borde). Para no cortar el terreno se apoya en la altura de la casilla + 0,02 m con desplazamiento de profundidad (Offset −1, −1); en colina y montaña, el anclaje de la unidad queda sobre la tapa plana del centro. Legible de 7 a 16 m sobre valle, puna, colina y montaña, y en «Explorado» (los enemigos en «No explorado» no se ven). La versión estilo StarCraft II / Dota 2 con *decal* URP queda en el backlog post-curso (C6); pasa a decal si ART-T06 adopta el Decal Projector para los caminos.

#### 6.3.1 Props de mano (equipamiento)
| Prop | Silueta que debe leerse a 60 px | Nota |
|---|---|---|
| Taclla (chaquitaclla) | Palo largo con pisadera y punta | Herramienta agrícola andina **[A]** |
| Lazo | Rollo de soga al hombro | — |
| Martillo | Mango corto, cabeza grande | — |
| Pico | Cabeza en T | — |
| Hacha | Cabeza en cuña | Tala (DA-47) |
| Lanza | Asta larga que sobresale de la silueta | — |
| Huaraca (honda) | Honda colgando de la mano + bolsa de piedras | Arma rebelde por excelencia **[A]** |
| Mosquete | Arma larga al hombro | Rebeldes y realistas |
| Alforjas | Bolsas dobles | En el animal del arriero |
| **Equipo de explorador** (P-03) | **Manta oscura** sobre los hombros + **soga** cruzada + **morral** a la cadera; sin arma en la mano | La manta oscura cambia la silueta y el valor del poncho: debe leerse distinto del **lazo** del Pastor y de las **alforjas** a distancia de juego (`ART-U27`) |

#### 6.3.2 Distintivos de profesión [D]
| Profesión | Prenda distintiva (celda de paleta) | Icono |
|---|---|---|
| Agricultor | Verde valle | Mazorca |
| Pastor | Crema | Cabeza de llama |
| Artesano | Marrón tinta | Yunque |
| Constructor 🟡 | Gris piedra | Pico |
| Sin profesión | Prenda neutra (adobe) | — |
| *Formación militar* (solo realistas) | Ámbar `#D9A520`, celda de la paleta (fila 1, col 1) (decisión del humano, 29-11; antes sin distintivo) | Sí (`UI_profesion_militar`) |

Color **+** icono, nunca solo color. La profesión **no** es el equipamiento: un agricultor con lanza lleva lanza en la mano y su prenda distintiva verde.

**Decisión 18-10:** el distintivo de profesión es el **color de una prenda** (por ejemplo un chaleco, una faja, el chullo o unas espuelas); **qué prenda** concreta se decide al modelar cada unidad (`ART-U01`, `ART-U15`). Lo fijo es el color por profesión de la tabla y el icono. **Decisión 24-10:** la pieza es **tintable** (ranura 2, celda blanca, `MaterialPropertyBlock`), **no una pieza por profesión**. El distintivo es **primero una faja o cinturón**. Si no se lee al zoom máximo (regla de 60 px, §1.1): **(a)** para el problema del pastor (Crema casi no contrasta con el blanco de la camisa), **se cambia su color a otra celda que contraste con el blanco** (§3.2), que es más barato que otra prenda; **(b)** el **chaleco solo si la faja falla para todas las profesiones**.

**Decisión 25-10 (distintivo de profesión):** el distintivo pasa a ser la **prenda de cabeza (chullo o sombrero) tintada** (ranura 2, celda blanca, tinte por `MaterialPropertyBlock`); la **faja es neutra** (ranura 0, color estático). **Lectura:** el color de la cabeza a **zoom cercano y medio**; el **icono del panel de selección** y la **herramienta que porta** siempre. A **zoom máximo y en escala de grises no se exige leer la profesión** (§9: no depender solo del color). Si dos profesiones se confunden entre sí en la captura a zoom medio, se cambia una de las celdas de §3.2.

**En el juego (#39, 29-11):** el color de la prenda vive en `ProfessionDefinition.garmentColor` (celdas de esta tabla) y el neutro (Adobe `#C9A27A`) en `UnitVisualSettings`; `UnitView` pinta **solo la ranura 2** del cuerpo con su propio `MaterialPropertyBlock` por ranura (no pisa el tinte de bando de la ranura 1), al crear la vista y con `UnitLoadoutChanged`. **Iconos [D]:** PNG de 128 × 128, fondo transparente, silueta de un color de la paleta con contorno oscuro, legible a 32 px; `Assets/_Project/Art/UI/UI_profesion_<nombre>.png` (agricultor, pastor, artesano, constructor y militar); el código lo toma de `ProfessionDefinition.icon`. El HUD solo muestra la profesión de las unidades propias, así que el icono militar no se ve con el bando rebelde. Asignar profesiones a las unidades rebeldes durante la partida no es de #39. Por ahora el icono va **solo en Z4**, junto al texto de la profesión; el **icono sobre la unidad** llega con los marcadores de ART-U10 (#41).

#### 6.3.3 Caballos, monturas y animales de carga (DA-34)
| Estado del caballo | Visual |
|---|---|
| En el Establo, **sin ensillar** | Caballo sin montura dentro del establo |
| **Ensillado** (montura puesta, para siempre) | Caballo + prop de montura |
| **Montado** | Jinete en pose `ride` sobre el caballo ensillado |
| **Suelto** en una casilla | Caballo ensillado sin jinete + **marcador de caballo suelto** (icono de herradura con el color del dueño); en **ámbar** si no hay unidad propia a 1 casilla (riesgo de captura) |
| En reata (arriero, hasta 2) | Icono "×1/×2" sobre el arriero; sin modelar los caballos atados |
| Realista | Caballo con gualdrapa índigo; su IA no desmonta |

- **Caballo en el juego (#65 y #66, 29-11):** un solo FBX (`unit_caballo.fbx`) con un rig y estos objetos: tres cuerpos de pelaje (`horse_body_marron`, `_negro` y `_blanco`; negro, blanco y marrón con partes pintadas por UV, **solo cosméticos**), `horse_saddle` (montura), `horse_bridle` (cabezada y rienda: **la cuerda de la boca es parte de la montura** [D]; peso en `head` y en la espalda) y las **alforjas llena y vacía** (decisión del humano, 29-11; amarilla la llena, gris la vacía; **sin la celda Ámbar**). Prefabs: `PF_Unit_Caballo_01…03` (sin ensillar: 01 marrón, 02 negro, 03 blanco) y `PF_Unit_Caballo_Ensillado_01…03` (con montura y cuerda; las dos alforjas apagadas). Qué pelaje lleva cada caballo es solo variedad: lo elige el código de forma estable por `HorseId`, de una lista de prefabs en datos (#34). **El ensillado normal va sin alforjas:** las alforjas solo se encienden en el caballo de suministro (el arriero a caballo); la regla y el estado lleno/vacío son de #35. Animator `AC_Caballo` con `Speed`, como `AC_Humano`. **Icono de herradura** del caballo suelto (PR 2): `Art/UI/UI_marcador_caballo.png`, 128 × 128, silueta **blanca** con contorno negro, para que el código la tiña con el color del dueño o en ámbar si hay riesgo de captura.
- **Burro/mula:** **una malla, dos texturas de paleta** (burro gris, mula marrón), con alforjas; reutiliza el rig y los clips del caballo. Se asigna al azar al formar el arriero (estético).

#### 6.3.4 Unidades por bando
| Unidad | Silueta clave | Base | Notas |
|---|---|---|---|
| Comunero (con cualquier equipamiento) | Camisa (o **poncho** si el equipamiento lo activa, §6.3), **chullo o sombrero** según su `UnitId` **tintado por profesión** (decisión 25-10), faja neutra; prop de mano; **nombre del pueblo** visible al seleccionar | Humano A | Sin uniforme |
| Comunero neutral (en su pueblo) | Igual, sin estandarte, anillo gris | Humano A | Se vuelve visible al explorar |
| Milicia realista | Chaqueta, mosquete o lanza | Humano B | — |
| Auxiliar indígena | Vestimenta andina con distintivo de **curacazgo** (Chinchero, Paruro…) | Humano A | Nunca "enemigo genérico" |
| Caballería realista | Humano B en pose `ride`, gualdrapa índigo | Humano B + caballo | — |
| Tropa regular (Lima, con Avilés en T50) | Uniforme regular | Humano B | Placeholder: milicia con celda de uniforme distinta |

#### 6.3.5 Líderes (variantes de la malla base, sin retratos 3D "realistas")
| Líder | Variante | Nota |
|---|---|---|
| Túpac Amaru II | Humano A + prenda distintiva + estandarte de líder | A pie / a caballo con el sistema de montura (sin modelo extra) |
| Micaela Bastidas | Humano A (proporciones de mujer) + prenda distintiva | Icono de modo activo (logística / recolección / suministros) sobre ella |
| Tomasa Tito Condemayta | Humano A (mujer) + prenda distintiva de cacica | Líder 🟢 (DA-50) |
| Mateo Pumacahua | Humano A + **distintivo de curacazgo** (Chinchero) | Auxiliares indígenas con el mismo distintivo |
| Gabriel de Avilés | Humano B + **uniforme** de oficial | Llega en T50 |

- Todas las prendas se verifican con fuentes (`DA-10`); hasta entonces, formas neutras y el **estandarte de líder** como distintivo. **Excepción:** el **disco solar dorado en el pecho de Túpac Amaru II** se conserva como **[B]** pendiente de `DA-10` (decisión del humano, 30-11); ningún texto del juego lo nombra ni lo explica, y si una fuente lo contradice, se quita del modelo (`05` §11).
- **Modelos (#42–#44, 30-11):** un FBX por líder con su propia armadura de 22 huesos (Humanoid, sin animación propia; usa `AC_Humano`), una sola ranura (excepción de arriba). Túpac Amaru II 990 tris, Micaela Bastidas 1 514, Tomasa Tito 1 475 (tope ~2 300). Prefabs `PF_Unit_Tupac_Amaru`, `PF_Unit_Micaela_Bastidas` y `PF_Unit_Tomasa_Tito`; la vista les aplica `leaderVisualScale`.
- **Marcador de aura:** anillo tenue en el terreno con el alcance del aura (1 o 2 casillas), visible al seleccionar al líder.
- Mujeres líderes con dignidad y agencia (§8).

#### 6.3.6 Estado oculto y revelado (P-03 §2.2, `ART-U28`) [D]
| Situación | Visual |
|---|---|
| Unidad **propia oculta** | Modelo **semitransparente** (~40–50 % de opacidad, *dither* o *fade* sobre el material compartido) + **icono de ojo cerrado** sobre la unidad; el anillo de selección se mantiene opaco |
| Unidad **revelada** (adyacente, ataca o forrajea) | **Destello breve** (~0,5 s: pulso de contorno claro + icono de ojo abierto que se desvanece) y vuelve a opacidad plena + sonido (`09` AUD-S35) |
| No puede ocultarse (sin víveres) | Botón **O** deshabilitado con la razón (§6.4); sin marcador extra (ya lleva el de *Sin víveres*, ART-U10) |
| Unidad **enemiga oculta** | No se dibuja nada |

- El icono de ojo se lee por **forma**, no solo por color (anti-daltonismo). El mismo destello sirve para la unidad del bosque revelada (§6.1.3).

### 6.4 UI
Marco de papel/pergamino estilizado (2D), iconos de los **5 recursos** (Comida, Madera, Metal, Pólvora, Textiles), iconos de objetos y profesiones, panel de objetivos, panel de selección con equipamiento y estado (ración, abandono), inventario del Depósito, calendario de fase/turno, modal de ficha/carta, botón "Terminar turno". Anillos de selección, marcadores de ruta, bordes de zona y marcadores de estado en 3D sobre el terreno. Los wireframes están pendientes (P-01 §13, tema 9).
- **Panel de órdenes** (P-03 §4, `ART-UI22`, abajo a la derecha, estilo *StarCraft*): un botón cuadrado por acción de la unidad seleccionada: **1** Mover · **2** Atacar · **3** Fortificar · **4** Forrajear · **5** Trabajar · **6** Equipar · **7** Montar/Desmontar · **8** Ocultarse (explorador) o Repartir (arriero) · **9** habilidad de líder (casillas fijas: cada orden va siempre en el mismo lugar)

### 6.5 Retratos
Micaela Bastidas (para briefings) como **ilustración 2D** estilizada. Túpac Amaru II solo si `DA-05` lo requiere. **Sin retratos "realistas" inventados**; consultar fuentes iconográficas.

### 6.6 Ilustraciones de final (obligatorias) y cinemáticas (opcionales)
`EndingDefinition` (P-02 §3.1) tiene **ilustración siempre** y **cinemática opcional**: si hay cinemática se reproduce antes (saltable con Esc); si no, se muestra la ilustración con el texto. **El MVP sale con 3 ilustraciones**; las cinemáticas se agregan después sin tocar código.

| ID | Ilustración (P0, 🟢) | Contenido [D] | Rótulo |
|---|---|---|---|
| ILL-01 | Final 1 — Pumacahua y Avilés repelen el cerco | El campamento rebelde se levanta en las alturas; el Cusco intacto al fondo. También sirve al **final anticipado** (cambia solo el texto) | "Final histórico" |
| ILL-02 | Final 2 — Rápido y decidido | Túpac Amaru en la Plaza de Armas antes de los refuerzos; ciudad intacta, sin violencia | "Final alternativo (contrafactual)" |
| ILL-03 | Final 3 — La batalla del Cusco | La ciudad tomada tras la lucha: estandartes rebeldes, gente de pie, sin destrucción ni caídos | "Final alternativo (contrafactual)" |

- **Técnica recomendada:** composición **in-engine** con los modelos del juego (escena montada + cámara + luz) y retoque 2D (encuadre, texto, textura de papel). Mismo estilo que el juego y menos horas que pintar desde cero.
- 🔶 **DA-20 (cinemáticas):** con el Núcleo v2, **todas las cinemáticas pasan a P2** (P-01 §11.2): se hacen solo si A3 está cerrado. Se hacen **dentro de Unity** con **Timeline + Cinemachine**, reutilizando modelos y animaciones.

| ID | Cinemática | Duración | Contenido | Prio |
|---|---|---:|---|:-:|
| CIN-01 | Prólogo | 45–60 s | Paisaje del Vilcanota, Tungasuca, reunión de comuneros; texto del prólogo (`04_Guion` §3) | P2 |
| CIN-02 | Llegada a las alturas | 20–30 s | La cámara revela el Cusco desde el Picchu cuando la primera unidad llega a él | P2 |
| CIN-03 | Cierre | 30–45 s | Plano sobrio previo a la ilustración del final (campo `cinematic` de `EndingDefinition`) | P2 |

**Límites de representación en ilustraciones y cinemáticas:** ninguna muestra la ejecución, violencia explícita ni fuego sobre iglesias; el Cusco nunca se ve destruido. Sin música épica (`08_Identidad_Sonora` §1).

## 7. Flujo de producción de arte

```text
Referencia (verificada) → blockout en Blender (cubos) → prueba de silueta en Unity con la cámara de juego
→ modelado low-poly → UV a textura-paleta → rig/skin (si aplica) → animaciones
→ exportar FBX → hijo "Visual" del prefab + Animator en Unity → revisión de legibilidad (escala de grises + daltonismo)
→ revisión de representación → ✅ en 09_Lista_de_Recursos
```

### 7.1 Regla de greybox (placeholders) — reforzada
- **La programación nunca espera al arte.** Todo prefab tiene un hijo **`Visual`**; el placeholder vive ahí y el modelo final lo reemplaza **sin tocar código**. El código nunca referencia mallas ni nombres de archivos de arte, solo el prefab.
- Placeholders estándar: casilla = **prisma hexagonal** con la celda de paleta del terreno base y la **altura del relieve** (§6.1.2); bosque = 3 cilindros verdes; unidad = **cápsula** con color de bando + un cubo como prop; edificio = **cubo** con su icono flotante; fauna = icono del recurso.
- **El tamaño del mapa y el movimiento se congelan antes de meter assets** (DA-53): la prueba de recorrido Tungasuca → Cusco se hace en greybox.
- Convenciones de pivote, escala y orientación (§5.2) son las que permiten cambiar el `Visual` sin reajustar el prefab.
- Placeholder intermedio de edificios únicos: casa colonial genérica + icono (§6.2).

## 8. Representación (obligatorio)

**Se debe:**
- Mostrar a los comuneros como personas con nombre de pueblo, no como masa.
- Mostrar a las mujeres líderes (Micaela, Tomasa) con dignidad y agencia.
- Tratar los pueblos y templos como **lugares que existen hoy**.
- Presentar el Cusco como ciudad heredable, no destruible.
- Identificar a los auxiliares indígenas por su **curacazgo**.

**No se debe:**
- Mostrar la ejecución del 18 de mayo, cabezas en picas ni sufrimiento explícito (tampoco en cinemáticas ni en las ilustraciones de final).
- Mostrar fuego sobre iglesias ni un botón que "queme" un edificio. Desmantelar la casa del corregidor es sacar lotes del almacén del reparto: sin fuego.
- Animaciones de muerte: una unidad vencida **se retira** (`retreat`), no cae.
- Usar plumas, ropajes o símbolos "genéricos indígenas" ni patrones inventados.
- Colorear a los indígenas realistas como "enemigo genérico".
- Usar quechua decorativo mal escrito en carteles.
- Usar metal de campanas ni mostrar iglesias como fuente de materiales.

## 9. Accesibilidad visual
Contraste AA en textos; iconos + forma; anillos de selección con forma por bando; **bordes de zona con patrón además de color** (§3.1); distintivos de profesión con icono (§6.3.2); tamaño de fuente ajustable; modo alto contraste opcional (si hay tiempo).

## 10. Licencias y origen
Todo asset propio, libre (CC0/CC-BY con atribución) o con licencia verificada (incluye animaciones de Mixamo si se usan). Registrar en `09_Lista_de_Recursos.md` columna *Origen/Licencia*.

**Créditos pendientes de la pantalla de créditos:** **Mixamo (Adobe)**: auto-rig de las mallas base humanas (`ART-U00`) y las animaciones `idle`, `idle_b` y `walk` de `ANI-H01/H02`.

## 11. Decisiones abiertas
~~`DA-06` (estilo)~~ ✅ 3D low-poly · ✅ DA-52 (sin animaciones por terreno) · ✅ DA-54 (código de color territorial, §3.1) · `DA-07` (texto en quechua) · `DA-10` (referencias históricas de vestimenta, prendas de líderes, especies de árboles) · `DA-20` (alcance de cinemáticas: recomendado todas P2).
