# 07 — Biblia de Arte (Art Bible)
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 2.0 · **Estado:** 🟡 dirección 3D low-poly decidida (25-09-2026); pendiente validar con la prueba vertical del Sprint 2
**Depende de:** `01_GDD`, `05_Biblia_de_Lore`, `09_Lista_de_Recursos`, `10_Plan_de_Produccion` (pista de arte)

> Todo lo visual es propuesta **[D]**. Las referencias históricas de vestimenta y objetos deben **verificarse con fuentes** antes de modelarse (`DA-10`); hasta entonces, usar formas neutras.
> **v2.0:** se cierra `DA-06` a favor de **3D low-poly** (antes opción C). Referencia de nivel de detalle: estrategia de finales de los 90 (*StarCraft*, *Age of Empires II*): siluetas claras, pocas caras, colores planos, animaciones cortas y legibles.

---

## 1. Dirección artística

### 1.1 Estilo general ✅ DA-06 cerrada
**3D low-poly estilizado, cámara cenital en perspectiva (ángulo ~50–60°), sombreado plano o suave, colores planos desde una textura-paleta compartida, iluminación simple y cálida.**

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
5. **Economía de producción:** una malla base humana + un rig + variaciones de vestuario/props; una malla de caballo. Todo comparte **una sola textura-paleta**.

## 2. Referencias estéticas

| Referencia | Qué se toma |
|---|---|
| StarCraft (1998) / Age of Empires II | Nivel de detalle, siluetas por tipo de unidad, animaciones cortas en bucle |
| Civilization VI | Hex legible en 3D, iconos de recursos sobre el mapa |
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
| Adobe / muros | Adobe | `#C9A27A` *(nuevo)* |
| Teja | Teja | `#9C4A32` *(nuevo)* |
| Piel (3 tonos) | Piel 1–3 | a definir en la prueba vertical |

**Regla anti-daltonismo:** no distinguir bandos solo por color. Usar **silueta + estandarte/forma del escudo + color + anillo de selección con forma distinta** (círculo rebelde, rombo realista).
**Bandos sin "bueno/malo":** colores neutros y de saturación equivalente; los realistas no son "el rojo malvado".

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
  → Unity: prefab con material compartido + Animator Controller
  → prueba en escena Sandbox con la cámara de juego
```

- **Archivos fuente `.blend`** en `art-source/` en la raíz del repo (**fuera** de `Assets/`, por Git LFS). En `Assets/` solo entra el `.fbx` exportado.
- **Opcional para humanos:** auto-rig y animaciones base de **Mixamo** (gratuito para uso en juegos; registrar en créditos). El caballo se rigea a mano.

### 5.2 Presupuestos

| Elemento | Triángulos | Huesos | Notas |
|---|---:|---:|---|
| Unidad humana | 400–1 000 | ≤ 20 | Una malla base + variantes de vestuario/props |
| Jinete (caballo + humano) | 1 200–2 000 | ≤ 35 | Caballo con rig propio; el humano va "montado" como hijo |
| Casilla-edificio | 300–1 500 | — | Legible dentro de un hex |
| Ciudad del Cusco (hex) | ≤ 3 000 | — | Conjunto de casas + catedral simplificada; **no destructible** |
| Tile de terreno (hex) | 50–400 | — | Prisma hexagonal con relieve suave |
| Prop (árbol, roca, cerca) | 20–200 | — | Para vestir el mapa |
| **Escena completa** | ≤ 150 000 | — | 36 hex + ~30 unidades → sobra margen |

| Aspecto | Especificación |
|---|---|
| Textura | Una textura-paleta 256×256 compartida; sin mapas normales ni PBR complejo |
| Material | 1 material URP *Lit* (o *Simple Lit*) compartido; variante con color de bando por *MaterialPropertyBlock* |
| Escala | 1 unidad Unity = 1 m; humano ≈ 1,7 m; hex ≈ 2 m de ancho (*pointy-top*) |
| Pivote | En los pies (unidades) o en el centro de la base (hex/edificios) |
| Orientación | Mirando a +Z en Unity |
| Nombres | `categoria_nombre_variante` en minúsculas: `unit_comunero_a.fbx`, `bld_chacra_01.fbx`, `terr_puna_01.fbx`, `anim_humano_walk.fbx` |
| Peso total de arte | < 150 MB en build |

### 5.3 Animaciones

Se comparten entre todas las unidades humanas (mismo rig). Duración corta, en bucle cuando corresponde, a 24–30 fps.

| Clip | Humano | Caballo | Uso | Prio |
|---|:-:|:-:|---|:-:|
| `idle` | ✅ | ✅ | Reposo (2 variantes si hay tiempo) | P0 |
| `walk` | ✅ | ✅ | Movimiento entre hex | P0 |
| `work` | ✅ | — | Cosechar / fabricar / reclutar (acción en casilla-edificio) | P0 |
| `attack_melee` | ✅ | — | Lanza, garrote | P0 |
| `attack_ranged` | ✅ | — | Honda / mosquete (variante con prop) | P1 |
| `hit` | ✅ | ✅ | Recibir daño | P1 |
| `retreat` | ✅ | ✅ | Unidad perdida: se retira y desaparece (**sin animación de muerte**) | P0 |
| `gallop` | — | ✅ | Jinete / caballería | P2 |
| `lookout` | ✅ | — | Vigía / explorador oteando | P2 |

### 5.4 Iluminación y cámara
- Luz direccional cálida (tarde andina) + luz ambiental azulada suave; sombras suaves de baja resolución.
- Cámara de juego en perspectiva, ~55° de inclinación, zoom limitado; rotación en pasos de 60° (opcional, P1).
- **Niebla de guerra en 3D:** hex no explorado = oscuro y desaturado con "nube" baja; explorado = desaturado; visible = color pleno (TDD §6.3).

## 6. Elementos visuales

### 6.1 Terrenos (kit de tiles hex)
Valle · camino (malla superpuesta, 6 conexiones) · puna · bosque (tile + árboles) · montaña (relieve alto) · río/laguna (agua plana con borde) · ciudad (Cusco). Cada uno con **altura y silueta distintas**, reconocibles incluso en escala de grises.

### 6.2 Casillas-edificio
Base de mando · chacra · taller/herrería · pueblo · curato/iglesia · tambo/posta. **Modelo + icono flotante** para no confundir en niebla. Las iglesias se modelan como patrimonio vivo (**sin fuego, sin daño**).

### 6.3 Unidades
| Unidad | Silueta clave | Base | Notas |
|---|---|---|---|
| Comunero | Poncho, lanza u honda; **nombre del pueblo** visible al seleccionar | Humano A | Sin uniforme |
| Jinete | Figura montada | Humano A + caballo | — |
| Explorador | Figura ligera con capa y bastón | Humano A | — |
| Milicia realista | Chaqueta, mosquete | Humano B | — |
| Auxiliar indígena | Vestimenta andina con distintivo de **curacazgo** | Humano A | Nunca "enemigo genérico" |
| Caballería realista | Montado, con distintivo realista | Humano B + caballo | — |
| Tropa regular (Lima) | Uniforme regular | Humano B | — |
| Vigía | Figura estática con catalejo o en puesto elevado | Humano B | — |

"Humano A/B" = dos variantes de la **misma malla base** (proporciones y vestuario), no dos rigs.

### 6.4 UI
Marco de papel/pergamino estilizado (2D), iconos de recursos, panel de objetivos, panel de selección, modal de ficha/carta, botón "Terminar turno". Anillos de selección y marcadores de ruta en 3D sobre el terreno.

### 6.5 Retratos
Micaela Bastidas (para briefings) como **ilustración 2D** estilizada. Túpac Amaru II solo si `DA-05` lo requiere. **Sin retratos "realistas" inventados**; consultar fuentes iconográficas.

### 6.6 Cinemáticas (in-engine) 🔶 DA-20
Se hacen **dentro de Unity** con **Timeline + Cinemachine**, reutilizando los modelos y animaciones del juego (no se renderiza video aparte).

| ID | Cinemática | Duración | Contenido | Prio |
|---|---|---:|---|:-:|
| CIN-01 | Prólogo | 45–60 s | Paisaje del Vilcanota, Tungasuca, reunión de comuneros; texto del prólogo P-01 (`04_Guion` §3) | P1 |
| CIN-02 | Llegada a las alturas | 20–30 s | La cámara revela el Cusco desde el Picchu al ocupar el objetivo 7 | P2 |
| CIN-03 | Cierre | 30–45 s | Plano sobrio del campamento que se levanta; transición a la pantalla de 2 columnas | P2 |

**Límites de representación en cinemáticas:** ninguna muestra la ejecución, violencia explícita ni fuego sobre iglesias; el Cusco nunca se ve destruido. Sin música épica (`08_Identidad_Sonora` §1).

## 7. Flujo de producción de arte

```text
Referencia (verificada) → blockout en Blender (cubos) → prueba de silueta en Unity con la cámara de juego
→ modelado low-poly → UV a textura-paleta → rig/skin (si aplica) → animaciones
→ exportar FBX → prefab + Animator en Unity → revisión de legibilidad (escala de grises + daltonismo)
→ revisión de representación → ✅ en 09_Lista_de_Recursos
```

**Regla de placeholders:** la programación **nunca espera al arte**. Mientras un modelo no está listo, se usa un primitivo (cápsula/prisma) con el color de la paleta y el mismo *prefab*: cambiar el modelo es reemplazar el hijo visual del prefab.

## 8. Representación (obligatorio)

**Se debe:**
- Mostrar a los comuneros como personas con nombre de pueblo, no como masa.
- Mostrar a las mujeres líderes (Micaela, Tomasa) con dignidad y agencia.
- Tratar los pueblos y templos como **lugares que existen hoy**.
- Presentar el Cusco como ciudad heredable, no destruible.

**No se debe:**
- Mostrar la ejecución del 18 de mayo, cabezas en picas ni sufrimiento explícito (tampoco en cinemáticas).
- Mostrar fuego sobre iglesias ni un botón que "queme" un edificio.
- Animaciones de muerte: una unidad perdida **se retira** (`retreat`), no cae.
- Usar plumas, ropajes o símbolos "genéricos indígenas" ni patrones inventados.
- Colorear a los indígenas realistas como "enemigo genérico".
- Usar quechua decorativo mal escrito en carteles.

## 9. Accesibilidad visual
Contraste AA en textos; iconos + forma; anillos de selección con forma por bando; tamaño de fuente ajustable; modo alto contraste opcional (si hay tiempo).

## 10. Licencias y origen
Todo asset propio, libre (CC0/CC-BY con atribución) o con licencia verificada (incluye animaciones de Mixamo si se usan). Registrar en `09_Lista_de_Recursos.md` columna *Origen/Licencia*.

## 11. Decisiones abiertas
~~`DA-06` (estilo)~~ ✅ 3D low-poly · `DA-07` (texto en quechua) · `DA-10` (referencias históricas de vestimenta) · `DA-20` (alcance de cinemáticas).
