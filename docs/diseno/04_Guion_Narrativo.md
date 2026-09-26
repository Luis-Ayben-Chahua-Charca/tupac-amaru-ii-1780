# 04 — Guion Narrativo
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 1.0 (borrador) · **Estado:** 🟡 en revisión
**Depende de:** `01_GDD`, `02_LDD`, `05_Biblia_de_Lore`, `06_Fichas_de_Personajes`

> **Regla de honestidad textual:** todos los diálogos, briefings y cartas de este documento son **adaptaciones de los autores [D]**. **No son citas textuales** de personas históricas, salvo donde se indique expresamente y se haya verificado la fuente. En pantalla, las cartas llevan la marca *"Texto adaptado por los autores"*.
> **Vocabulario prohibido:** ver `05_Biblia_de_Lore.md` §Vocabulario. No usar quechua decorativo sin revisión de un hablante (`DA-07`).
> **Tono:** sobrio, sin música épica, sin puntaje. Público de secundaria.

---

## 0. Convenciones de formato

```text
[ID]  Disparo: <cuándo aparece>
Locación / Voz: <quién habla o cómo se presenta>
Texto: <lo que se ve/oye>
Acotación: <indicación visual/sonora>
Ficha: <ficha histórica asociada, si hay>
```

Longitud máxima: briefings ≤ 60 palabras; fichas ≤ 80 palabras.

---

## 1. Flujo de pantallas narrativas

`Menú → NOTA DE LOS AUTORES → Prólogo → Briefing Acto I → [partida con briefings por objetivo, cartas, fichas] → Briefing Acto II → … → Briefing Acto III → Cierre → Créditos`

## 2. Nota de los autores (obligatoria, antes de jugar)

> Este juego es una **abstracción** de un episodio histórico. Los hechos —personajes, fechas, lugares y acontecimientos— provienen de fuentes académicas. Los **números, costos, plazos, unidades y reglas** son decisiones de los autores para convertir la historia en un sistema jugable. El mapa es un **esquema**, no un mapa histórico. Las cifras de combatientes son discutidas por los historiadores y aquí se simplifican. Tungasuca, Sangarará, Pomacanchi y Acomayo son pueblos que existen hoy.

## 3. Prólogo

**[P-01]** Disparo: primera partida, tras la Nota.
Voz: texto sobre fondo neutro.
Texto:
> Noviembre de 1780. José Gabriel Condorcanqui, curaca de Surimana, Pampamarca y Tungasuca, y arriero, se ha alzado contra el orden colonial. Los tributos, el reparto de mercancías y la mita pesan sobre las comunidades. La rebelión ya tiene muertos, un manifiesto y una victoria en Sangarará. Ahora el Cusco está al norte.

Acotación: mapa esquemático con Tungasuca resaltada.
Nota `DA-09`: si se decide incluir Sangarará como prólogo, esta es su única mención (texto, sin jugar la batalla ni mostrar el incendio del templo).

## 4. Briefings por objetivo (voz principal: Micaela Bastidas)

### Acto I — Reunir

**[B-01] Objetivo 1 — Explora los alrededores de Tungasuca**
Disparo: inicio de partida.
Voz: Micaela Bastidas *(adaptación)*.
Texto: *"El ejército vuelve del sur. Antes de mover a nadie, hay que saber qué hay a nuestro alrededor. Envía a tu explorador."*
Acotación: la niebla cubre el mapa; el explorador parpadea.

**[B-02] Objetivo 2 — Asegura la comida de la tropa**
Disparo: objetivo 1 completado.
Texto: *"Quien no come, regresa a su chacra. Trabaja las chacras y guarda reserva antes de pensar en marchar."*
Acotación: resalta casillas de chacra.

**[B-03] Objetivo 3 — Recluta una fuerza inicial**
Disparo: objetivo 2 completado.
Texto: *"Los pueblos tienen gente, pero no infinita. Cada comunero que se pierde es una familia de un pueblo que ya no envía a más."*
Acotación: se muestran los cupos de los pueblos. *(Introduce la regla de pérdida permanente.)*

**[B-04] Objetivo 4 — Visita Pomacanchi y Acomayo**
Disparo: objetivo 3 completado.
Texto: *"Nuestros capitanes en Pomacanchi y en Acomayo tienen noticias. Ve a escucharlas."*

**[C-04a] Capitán en Pomacanchi** *(personaje: capitán local; nombre histórico **[B]**: Tomás Guaca — confirmar en Walker antes de usar el nombre)*
Disparo: entrar en Pomacanchi.
Texto: *"La gente se está yendo por falta de alimento. Si no hay comida, no hay ejército."*

**[C-04b] Capitán en Acomayo** *(nombre histórico **[B]**: Marcos Torre)*
Disparo: entrar en Acomayo.
Texto: *"Faltan armas. Los que tienen fusiles son pocos; los demás pelean con hondas y lanzas."*

🔶 `DA-10`: si no se verifica en la edición del IEP de Walker, **usar "un capitán" sin nombre**.

### Acto II — Subir el valle

**[B-05] Objetivo 5 — Localiza las posiciones realistas**
Disparo: objetivo 4 completado.
Texto: *"El Cusco sabe que vamos. Sus vigías y su caballería se mueven por el valle. Encuéntralos antes de que nos encuentren."*
Acotación: contador 0/3 visible.

**[B-06] Objetivo 6 — Elige tu ruta**
Disparo: objetivo 5 en curso o completado, al llegar a Quiquijana.
Texto: *"El camino real es rápido, pero se ve desde lejos. La puna es lenta, pero esconde. Elige."*

**[B-07] Objetivo 7 — Alcanza las alturas sobre el Cusco**
Disparo: objetivo 6 completado.
Texto: *"Desde el Picchu se domina la ciudad. Si llegas ahí con fuerza, el Cusco tendrá que decidir."*

### Acto III — El cerco

**[B-08] Objetivo 8 — Resuelve el cerco**
Disparo: ocupar Picchu.
Texto: *"Tienes tres caminos: asaltar, cortar el abasto o parlamentar. Cada uno tiene un precio, y el tiempo ya no juega a tu favor."*
Acotación: aparece el contador de refuerzos si ya se disparó el evento.

## 5. Eventos forzados

### E-01 — Las cartas de Micaela (turno 20 si objetivo 5 sin cumplir)

**Aviso previo [E-01a]** (T16): mensajero. Texto: *"Llegan rumores de las chacras: hay quienes hablan de volver."*
**Aviso previo [E-01b]** (T18): mensajero. Texto: *"Ya son varios los que hablan de volver a sus pueblos. En Tungasuca esperan noticias tuyas."*

**Evento [E-01c]** (T20)
Locación: Base de mando. Voz: Micaela Bastidas *(texto adaptado por los autores; inspirado en la carta del 6-XII-1780 **[A]**, no es cita)*.
Texto:
> *"Han pasado los días y no sabemos dónde están los realistas. La tropa no tiene mantenimiento y comienza a volver a sus pueblos. Esa es la verdad, y no puedo callarla. Por si sirve: uno de nuestros mensajeros vio un puesto realista."*

Efecto: −3 comuneros; −1 cupo en 2 pueblos; se revela 1 posición.
Ficha: **Ficha 1**.
Nota de fecha (visible en la ficha): *"En el juego estas noticias llegan cuando el jugador tarda; en la historia, Micaela escribió antes de este escenario."*

### E-02 — Los soldados se van a sus pueblos (por condición)
**Aviso:** comida < 45 %. Texto: *"La reserva baja. Los hombres murmuran."*
**Evento:** pantalla de texto: *"Sin alimento suficiente, parte de la tropa regresa a sus chacras."* Ficha 1.

### E-03 — Los refuerzos de Lima (T32 o por detección)
**Aviso T27:** *"Un mensajero dice que llegan tropas desde Lima. No se sabe cuántas."*
**Aviso T29:** *"Las tropas de Lima están cerca del Cusco."*
**Evento:** *"Tropas regulares han entrado en el Cusco."* Ficha 6.

### E-04 — La excomunión (primer pueblo con iglesia)
Texto: *"El obispo del Cusco ha excomulgado a Túpac Amaru. En este pueblo la noticia ya se conoce."* Ficha 3.

## 6. Fichas históricas (texto base)

Cada ficha muestra: título, texto (< 80 palabras), "Qué enseña" y "Fuente" con su nivel. **Reutilizadas del dossier histórico; revisar antes de publicar.**

**FICHA 1 — "Los soldados se van a sus pueblos"** · Disparo: comida < 30 % o 3 turnos sin avanzar (o evento E-01).
> Micaela Bastidas escribe a Túpac Amaru el 6 de diciembre de 1780 y le reprocha la demora: los soldados carecen de mantenimiento y se vuelven a sus pueblos. No manda un ejército profesional. Manda comuneros que dejaron sus chacras y que, si no comen, regresan a ellas. Alimentar a la tropa no es un detalle logístico: es la condición para que la tropa exista.

Enseña: un ejército campesino tiene un límite de tiempo que no depende del enemigo. Fuente: carta de Micaela Bastidas, 6-XII-1780, en Loayza (1945); Walker (2024). **[A]**

**FICHA 2 — "Hondas contra fusiles"** · Disparo: primer combate contra unidad con arma de fuego.
> Los combatientes indígenas pelearon sobre todo con hondas, piedras, lanzas y garrotes. Las escasas armas de fuego y la artillería estaban en manos de criollos y mestizos. Los historiadores discuten cuánto pesó esa diferencia: Lewin la consideró decisiva; Serulnikov sostiene que la derrota se explica sobre todo por razones políticas. La historia también se discute.

Fuente: Vega (2017), pp. 23–25. **[A]**

**FICHA 3 — "La excomunión"** · Disparo: primer pueblo con iglesia.
> Después de Sangarará, el obispo del Cusco Juan Manuel Moscoso y Peralta excomulgó a Túpac Amaru. El golpe fue grave: sus proclamas invocaban la fe católica y sus seguidores eran creyentes. Las autoridades difundieron además que los rebeldes quemaban iglesias. La guerra también se libró desde el púlpito.

Fuente: Vega (2017), p. 16; Walker (2015). **[A]**

**FICHA 4 — "Indios en los dos bandos"** · Disparo: primer contacto con auxiliares realistas.
> Muchas comunidades y curacas combatieron del lado del rey. Mateo Pumacahua, cacique de Chinchero, fue uno de los jefes realistas más eficaces. No fue simple traición: para un comunero, el campo de batalla era también su campo de cultivo, y elegir bando era una decisión política y de supervivencia. En buena parte, esta fue una guerra entre indígenas.

Fuente: Vega (2017), pp. 17 y 34. **[A]**

**FICHA 5 — "¿Por qué no atacó antes?"** · Disparo: primera ocupación de altura con vista al Cusco.
> Tras Sangarará el Cusco quedó casi indefenso y Túpac Amaru marchó al sur. Los historiadores no coinciden: Campbell señala la necesidad de neutralizar a los curacas del sur; Cahill, su hostilidad hacia los peninsulares; Walker, el peso simbólico de una ciudad que se quería heredar, no destruir. Lewin admitió que no tenía explicación documental.

Fuente: Vega (2017), pp. 26–28. **[A]**

**FICHA 6 — "Los refuerzos de Lima"** · Disparo: evento E-03.
> Mientras el ejército rebelde crecía, el virrey Jáuregui y el visitador Areche movilizaban tropas desde Lima. Al Cusco llegaron unos mil trescientos hombres de tropa regular, que se sumaron a cerca de tres mil defensores y a miles de auxiliares indígenas. La demora rebelde le dio tiempo al Estado colonial. En esta guerra, el tiempo jugaba para la ciudad.

Fuente: Campbell (1976), recogido en Vega (2017). **[A]**

**Ficha de reserva — "El cura de Urcos"** (**[B]**): solo si se verifica en Walker. Enlaza con la mecánica de detección.

## 7. Cierre

**[X-01] Columna "Lo que ocurrió"** (todas las variantes):
> José Gabriel Condorcanqui llegó a las alturas del Cusco a comienzos de enero de 1781, con un ejército mucho mayor que el de la ciudad. No asaltó. El 1 de enero habían entrado los refuerzos llegados de Lima; el 2, su vanguardia fue destruida en Saylla. El 10 u 11 de enero levantó el cerco y se retiró. Nunca volvió a estar tan cerca.

*(Fechas del 1 y 2 de enero: **[B]**, verificar.)*

**[X-02] Párrafo sobrio de consecuencias** (sin imágenes ni detalle del suplicio):
> El 5 y 6 de abril de 1781 fue derrotado en Combapata y Checacupe. El 6 de abril fue entregado a las autoridades en Langui. El 18 de mayo fue ejecutado en la Plaza de Armas del Cusco junto a Micaela Bastidas, Tomasa Tito Condemayta y otros. **La rebelión no terminó ahí:** Diego Cristóbal Túpac Amaru la llevó al Collao y tomó Puno en mayo de 1781; en el altiplano aymara, Túpac Katari cercó La Paz. Los últimos jefes fueron ejecutados en 1783.

**[X-03] Variante — Victoria del jugador**
> **Si ganaste, ganaste algo que no ocurrió.** Vuelve atrás y mira tus turnos de hambre, tus desertores y el momento en que decidiste esperar. Los historiadores llevan doscientos años discutiendo por qué él esperó.

**[X-04] Variante — Derrota del jugador**
> Tu ejército se deshizo antes de llegar. Es, en cierto modo, lo que la historia le pidió a Túpac Amaru que evitara: comer, informarse, llegar a tiempo. Mira qué decisión pesó más.

**[X-05] Cierre institucional** (obligatorio):
> Tungasuca, Sangarará, Pomacanchi y Acomayo existen hoy y tienen población quechua. Consulta la Base de Datos de Pueblos Indígenas u Originarios del Ministerio de Cultura.

🔶 `DA-10`: verificar la ficha concreta de la BDPI antes de citarla.

## 8. Créditos (plantilla)
Equipo (Amaru GameDevs: Calcina Flores, Chahua Charca) · UNSA · Asesoría histórica (por definir) · Fuentes principales (ver `05_Biblia_de_Lore.md` §Fuentes) · Agradecimientos institucionales (por definir, `DA-14`).

## 9. Estado del guion

| Bloque | Estado |
|---|---|
| Nota de los autores | ✅ borrador |
| Prólogo | ✅ borrador |
| Briefings objetivos 1–8 | ✅ borrador |
| Eventos E-01 a E-04 | ✅ borrador |
| Fichas 1–6 | ✅ base (del dossier) |
| Cierre y variantes | ✅ borrador |
| Revisión histórica externa | ⬜ pendiente |
| Revisión de quechua | ⬜ pendiente / no aplica en MVP |

## 10. Decisiones abiertas
`DA-05` (¿el jugador es Túpac Amaru?) · `DA-07` (voces/quechua) · `DA-09` (prólogo Sangarará) · `DA-10` (verificar [B]) · `DA-14` (contacto institucional).
