# P-03 — Propuesta: explorador y ocultación, cámara, panel de órdenes y nuevo plazo
**Estado:** ✅ aceptada en lo general (30-09-2026) e integrada en 01–12; los detalles marcados 🔶 se confirman en playtest · **Decide:** el equipo
**Afecta:** `00`, `01_GDD`, `02_LDD`, `03_Balance`, `04_Guion`, `05_Lore`, `07_Arte`, `09_Recursos`, `10_Plan`, `11_TDD`, `12_QA`, sprints
**Decisiones:** DA-08 (plazo), DA-59 (ocultación), DA-60 (cámara), DA-61 (panel de órdenes)

> Marcas: **[A]** documentado · **[B]** discutido/verificar · **[C]** conjetura · **[D]** decisión de diseño. Todos los números viven en datos (`03_Balance`).

---

## 1. Nuevo plazo (DA-08)
- El curso dura hasta diciembre; el equipo fija como **límite el lunes 30 de noviembre de 2026**.
- El **Sprint 1 cierra el jueves 1 oct** (se corrió un día), con la planificación prácticamente completa (diseño v2 + esta propuesta).
- Quedan 61 días → **4 sprints de 14 días** y un **Sprint 5 de 19 días** que incluye QA y entrega.

| Sprint | Fechas | Hitos de código | Hitos de arte |
|---|---|---|---|
| 1 — Fundamentos y diseño | lun 7 set – **jue 1 oct** ✅ | M0 `v0.0.1` (+ `v0.0.2` opcional con el diseño v2) | — |
| 2 — Mapa y movimiento | vie 2 – mié 14 oct | **M1** 14 oct `v0.1.0` | **A1** 14 oct (pipeline) |
| 3 — Economía y logística | jue 15 – mié 28 oct | **M2** 28 oct `v0.2.0` | A2 (1.ª parte: props, líderes rebeldes, edificios de economía) |
| 4 — Combate, IA y reclutamiento | jue 29 oct – mié 11 nov | **M3** 11 nov `v0.3.0` | **A2** 11 nov (elenco completo: caballos, realistas) |
| 5 — Campaña, finales y entrega | jue 12 – lun 30 nov | **M4** dom 22 nov `v0.9.0` (congelamiento) · **M5** 30 nov `v1.0.0` | **A3** 22 nov (mundo; congelamiento de arte) |

Con este plazo la carga baja a ~2,7 h/día de arte y a una carga de código razonable; los recursos de arte que se habían bajado a P1 (edificios propios, Pumacahua, Avilés, tropa regular) **vuelven a P0**. 🟡 Extensión entra si M3 se cumple el 11 nov.

## 2. Explorador y habilidad "Ocultarse" (DA-59)

### 2.1 Qué es un explorador
Hasta ahora "explorador" no estaba definido. Siguiendo la regla *cada trabajo tiene su herramienta*:
- **Explorador = comunero + Equipo de explorador** (manta oscura, soga y morral; 1 Textil, 1 turno en el Obraje).
- Efecto del equipo [D]: **visión 5**, **+1 movimiento**, ataque −1 (no lleva arma), habilidad **Ocultarse**.
- El **Pastor** conserva su bonus de corrales; su antigua "visión 5" pasa al equipo de explorador. Sin bonus apilables con el equipo (evita un explorador a caballo con movimiento 7).

### 2.2 Ocultarse 🟢
| Regla | Detalle [D] |
|---|---|
| Activar | Acción del explorador, sin costo de movimiento; se puede activar antes o después de mover |
| Efecto | La unidad es **invisible** para el enemigo: no se muestra, no se puede atacar y la IA no la conoce |
| Condición | Mientras tenga **víveres en su carga** (estado *Desplegado* con carga > 0, o *Abastecido*). *Sin víveres* → se revela y no puede ocultarse |
| Se revela si… | 1) una unidad enemiga está a **1 casilla** (adyacente), en cualquier momento del turno de cualquiera de los dos bandos; 2) **ataca**; 3) **forrajea** (solo ese turno: vuelve a ocultarse sola al turno siguiente si se cumplen las condiciones) |
| Moverse oculto | Permitido; sin marcha forzada. Si la IA intenta atravesar su casilla, se detiene en la casilla anterior (adyacente → la revela) |
| Contrajuego 🔶 | El **vigía** realista detecta ocultos a **2** casillas (valor en datos; probar con y sin) |
| Visual | El jugador ve a su unidad semitransparente con un icono de ojo cerrado (`07_Arte`) |

### 2.3 Bosque que oculta (cobertura) 🟢
**¿Hubo combates en bosques en esta campaña?** No que conozcamos: los enfrentamientos del cerco del Cusco fueron en valles, laderas, alturas y pueblos (Sangarará en el pueblo y su iglesia, Saylla, las alturas del Picchu) **[B: verificar que no haya ninguno registrado]**. Los bosques de la sierra eran pequeños (queñuales, alisos) y **no había eucaliptos** (llegaron en el siglo XIX) **[B]**.

Aun así, como **abstracción de la cobertura** (bosquecillos, quebradas, matorrales) la mecánica es válida y reutiliza la misma regla:
- Una unidad de **cualquier bando** en una casilla con **Bosque** no es visible para el enemigo, **salvo** que 1) haya una unidad enemiga a **1 casilla**, o 2) haya **atacado** (a distancia) ese turno: queda visible **hasta el final del siguiente turno enemigo** (así se le puede responder).
- El bosque sigue dando +1 de defensa y madera. La IA también lo usa (emboscadas realistas).
- Esto **reemplaza** la idea 🟡 anterior de "el bosque bloquea la visión desde el plano": ocultar unidades es más simple que bloquear la línea de visión y enseña lo mismo.
- 🟡 Idea para Extensión: *emboscada* +1 ataque al atacar desde oculto.

### 2.4 Requisito técnico: la IA no hace trampa
Para que ocultarse tenga sentido, la IA realista usa **su propio mapa de visibilidad** (niebla del bando realista) y solo conoce las unidades rebeldes que ve. Mismo sistema `VisibilityMap` por bando + un filtro de **ocultación** (`Concealment`) que se evalúa después de la visión.

## 3. Cámara (DA-60)
- StarCraft 1 y Age of Empires II son **2D isométricos** (sprites). En 3D el mismo "look" se logra con una cámara en **perspectiva con ángulo fijo**; no hace falta la proyección isométrica (ortográfica).
- **Recomendación:** perspectiva, inclinación fija ~55°, **FOV bajo (~30–35°)**, que se ve casi isométrica pero conserva la profundidad para **leer el relieve** (colinas y montañas importan en reglas). Zoom por altura con la inclinación suavizada (más cerca = un poco más baja). WASD, arrastre con botón central, bordes de pantalla opcional, límites del mapa.
- **Rotación en pasos de 60°** (Q/E, alineada al hexágono) 🟢 P1: sirve para ver detrás de las montañas. Además, **silueta** de unidades tapadas por el relieve (URP *Render Objects*) 🟡.
- La ortográfica queda como alternativa: es un solo ajuste de la cámara (Cinemachine 3), se compara en T-01. Desventaja: el relieve se ve plano.

## 4. Panel de órdenes y clic derecho contextual (DA-61)
- **Panel de órdenes** (estilo StarCraft, abajo a la derecha): un botón por acción disponible de la unidad seleccionada, con atajo de teclado: **1** Mover · **2** Atacar · **3** Fortificar · **4** Forrajear · **5** Trabajar · **6** Equipar · **7** Montar/Desmontar · **8** Ocultarse (explorador) o Repartir (arriero) · **9** habilidad de líder (casillas fijas: cada orden va siempre en el mismo lugar)· habilidades de líder. Botón deshabilitado = tooltip con la razón.
- **Clic derecho = acción por defecto** (comodín): casilla libre → mover; enemigo visible → atacar (si está en rango; si no, acercarse y atacar si alcanza el movimiento, con previsualización); edificio propio → su interacción; caballo suelto → montar. `Esc` cancela.
- Clic izquierdo en un botón y luego en el objetivo = orden explícita (enseña las mecánicas; útil en el tutorial).
- **Arquitectura:** el Dominio expone `GetAvailableActions(unit)` con `ValidationResult` por acción; el panel se construye desde esa lista, y el clic derecho y la IA usan la misma validación. Una sola fuente de reglas.

## 5. ¿Qué más falta? (lista de huecos, con su lugar en el plan)
| Hueco | Propuesta | Dónde |
|---|---|---|
| Wireframes de HUD, panel de órdenes y paneles | D-02, Sprint 2 | `01_GDD` §18 |
| Diseño de la IA realista (con su visibilidad y ocultación) | D-05, Sprint 3 | nuevo doc |
| Objetivos v2 y tutorial de los primeros turnos | DA-56; los objetivos de la fase 1 son el tutorial | `02_LDD` §7 |
| Menú principal, pausa, opciones (volumen, velocidad de la IA), créditos | US-32, Sprint 5 | `01_GDD` §18 |
| Velocidad del turno realista (animaciones rápidas / saltar) | Dentro de US-20 | `01_GDD` |
| Guardado (DA-15) | Autoguardado al inicio de cada turno con semilla + `CommandLog`: 🟡 Extensión (barato gracias al determinismo) | `11_TDD` |
| Verificación histórica [B] y revisión externa | DA-10, DA-14, DA-57 | `05_Lore` |
| Evaluación educativa con escolares | DA-13, Sprint 5 | `12_QA` §11 |
