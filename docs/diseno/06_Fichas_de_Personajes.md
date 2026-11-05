# 06 — Fichas de Personajes
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 1.1 (borrador) · **Estado:** 🟡 en revisión · **Fecha:** 30-09-2026
**v1.1:** integra P-01 y P-02 (rol jugable de los líderes; Tomasa Tito Condemayta pasa a 🟢 Núcleo; Pumacahua y Avilés como líderes realistas de la IA; arcos por fase).
**Depende de:** `05_Biblia_de_Lore`, `04_Guion_Narrativo`, `03_Balance` (valores de habilidades)

> **Sobre "psicología" y "arcos":** los personajes son **personas históricas reales**. Lo que sabemos de sus motivaciones proviene de documentos y de la historiografía; lo demás sería especulación. Cada ficha separa **Hechos [A/B]** de **Lectura de diseño [D]**. Las líneas de diálogo del juego son adaptaciones, no citas (ver `04_Guion_Narrativo.md`).
> Los personajes históricos **no se representan con rasgos caricaturescos**. Ver `07_Biblia_de_Arte.md` §Representación.
> **Rol en el juego [D]:** habilidades y efectos son decisiones de diseño, no hechos. Los valores viven en `03_Balance` (aquí solo se citan como ejemplo). **Reglas comunes de los líderes:** unidades únicas; pueden montar a caballo; sus auras se evalúan al inicio del turno; **nunca mueren en pantalla**: a 0 PV se retiran (los rebeldes vuelven a Tinta en unos turnos).

---

## Plantilla de ficha

```text
Nombre · Bando · Rol en el juego
Hechos documentados [A/B]
Motivaciones documentadas
Lectura de diseño [D] (cómo lo representa el juego)
Rol en el juego [D] (habilidades, nivel 🟢/🟡)
Relaciones
Arco en la partida
Aparece en (objetivos / eventos)
Cuidados de representación
```

---

## A. Personajes con presencia protagónica

### A1. Micaela Bastidas Puyucahua — *voz principal del juego*
- **Bando / rol:** rebelde · **voz de la retaguardia**; emite briefings y cartas.
- **Hechos [A]:** jefa efectiva de la retaguardia: emite edictos y salvoconductos, organiza el reclutamiento, ordena a los curacas y presiona militarmente por escrito. Cartas a Túpac Amaru del 6 y 10 de diciembre de 1780; en la primera reprocha la demora y advierte que los soldados carecen de mantenimiento y se vuelven a sus pueblos. Ejecutada el 18 de mayo de 1781.
- **Motivaciones documentadas:** sostener la logística y la cohesión del movimiento; urgir la acción.
- **Lectura de diseño [D]:** consejera directa y realista; su voz plantea las **consecuencias** (hambre, deserción) en lenguaje sobrio. **No es "la esposa que apoya"** sino quien ve la retaguardia.
- **Rol en el juego [D] 🟢:** unidad líder en el mapa (a pie o a caballo; el caballo solo cambia el movimiento) y **voz de briefings y cartas**. Un **modo activo a la vez**, alcance 2 casillas; cambiar de modo consume su acción:
  - *Maestra logística:* −1 turno a la producción de herrería, obraje y casa del corregidor cercanos (se fija al iniciar la orden).
  - *Maestra de la recolección:* +1 a cosechas y corrales cercanos.
  - *Maestra de suministros:* las unidades militares cercanas consumen como en la ciudad y su abandono no sube.
  - *Última defensa* (habilidad aparte, 1 vez por partida; `14_Diseno_de_IA` §9.1): si una unidad realista entra en la zona de Tinta o de Tungasuca, cada pueblo aliado y cada pueblo de la base con cupo envía 1 comunero a Tinta. No es un cuarto modo y no consume su acción de cambio de modo.
  Refleja lo documentado (abastecimiento y organización de la retaguardia); los modos son abstracción.
- **Relaciones:** Túpac Amaru II (cónyuge y jefe); curacas; capitanes locales.
- **Arco en la partida:** Fase 1 confiada y práctica (B-00…B-04) → avisos T16/T18 si el jugador no se prepara → **cartas de T20** (E-01c: variante "preparado", que igual urge; o "no preparado", que advierte con dureza) → Fase 3, sobria.
- **Aparece en:** B-00…B-08; E-01; TUT-09; F-02.
- **Cuidados:** texto siempre marcado "adaptado por los autores"; no inventar hechos; verificar la carta en Loayza/Walker (`DA-10`).

### A2. José Gabriel Condorcanqui, Túpac Amaru II — *el mando (posible personaje del jugador)* 🔶 DA-05
- **Bando / rol:** rebelde · jugador o figura referenciada.
- **Hechos [A]:** curaca de Surimana, Pampamarca y Tungasuca; arriero; sostuvo descender de Túpac Amaru I; bando de abolición de la esclavitud (16 nov); manifiesto desde Tinta (27 nov); excomulgado por el obispo del Cusco. Tras Sangarará marchó al sur en lugar de atacar el Cusco. Capturado en Langui (6 abr 1781); ejecutado el 18 de mayo. **Nacimiento: fecha y lugar discutidos [B]** → no mostrar fecha exacta.
- **Motivaciones documentadas:** reclamos fiscales y laborales (reparto, mita, alcabalas) **[A]**.
- **Lectura de diseño [D]:** el jugador enfrenta *la misma información* que él tuvo. No se lo idealiza ni se lo trata como símbolo (la lectura de "precursor de la independencia" es **[C]**, interpretación).
- **Rol en el juego [D] 🟢:** unidad líder; **el caballo decide su habilidad** (sin modos):
  - *A pie — Defensor acérrimo:* +1 ataque y +1 defensa a las unidades a 1 casilla.
  - *A caballo — Líder carismático:* +1 movimiento a las unidades a 2 casillas.
  - *Tomar la plaza:* en la Plaza de Armas, con menos de 2 unidades realistas en la ciudad, toma el Cusco (vía A, `DA-38`).
  Lectura: a caballo mueve al ejército; a pie sostiene el combate junto a los suyos. Si se retira, vuelve a Tinta en unos turnos.
- **Arco:** Fase 1 reunir; Fase 2 subir el valle; Fase 3 decidir. El cierre hace la pregunta: *¿por qué él esperó?*
- **Aparece en:** E-00 (envía la intimación), TUT-06, TUT-10, N-01, finales.
- **Cuidados:** no representar la ejecución; solo texto sobrio en el cierre.

### A3. Tomasa Tito Condemayta — *líder de reclutamiento* 🟢 Núcleo
- **Bando / rol:** rebelde · líder jugable (antes NPC 🟡).
- **Hechos [A]:** cacica de Acos, con fuerza propia y correspondencia militar. Ejecutada el 18 de mayo de 1781. Los curacas aliados movilizaban gente de sus pueblos **[A]**.
- **Lectura [D]:** subraya que el liderazgo rebelde incluía mujeres y curacas con **autoridad propia**: actúa en nombre de su curacazgo, no como ayudante de Micaela.
- **Rol en el juego [D] 🟢:** unidad de **reclutamiento y exploración** (visión y movimiento altos; p. ej. visión 4, mov. 5). Habilidad **"Convocar"** en un pueblo neutral: recluta comuneros de su cupo (p. ej. 2) y lo vuelve **pueblo aliado**, que luego envía 1 comunero a Tinta cada cierto número de turnos; con recarga. Posición inicial: mapa de `02_LDD` (zona de Acos).
- **Aparece en:** TUT-05; X-02 (cierre). Sin diálogos con voz propia inventada: sus textos son del narrador.

### A4. Diego Cristóbal Túpac Amaru
- **Hechos [A/B]:** primo; asume el mando tras la captura y lleva la rebelión al Collao; toma Puno en mayo de 1781 **[A]**. Opera hacia Paucartambo con la idea de cortar el abasto del Cusco **[B]**.
- **Lectura [D]:** solo en el cierre (X-02). *(La vía "cerco de abasto" que justificaba se eliminó en v2.0: tomar el Cusco tiene 2 vías, `DA-38`.)*

## B. Capitanes y mandos rebeldes locales

| Nombre | Nivel | Hecho | Uso en el juego |
|---|---|---|---|
| Tomás Guaca (Pomacanchi) | **[B]** | Informa deserciones por falta de alimento | Capitán de Pomacanchi; **si no se verifica, "un capitán"** |
| Marcos Torre (Acomayo) | **[B]** | Informa falta de armas | Capitán de Acomayo; **idem** |
| José Mamani | **[B]** | Capitán rebelde documentado | Opcional |
| Antonio Castelo | **[B]** | Jefe criollo de la vanguardia; destruida en Saylla | NPC de la vanguardia; ficha opcional |

## C. Bando realista / colonial

> Representar **con dignidad y sin caricatura**. El juego explica sus razones (ficha 4) antes del primer combate.

### C1. Mateo Pumacahua — *cacique de Chinchero* (líder realista, IA)
- **Hechos [A]:** cacique de Chinchero; uno de los jefes realistas más eficaces; comandaba auxiliares indígenas. Origen concreto de esas tropas: **[B]**.
- **Motivaciones documentadas:** elegir bando era una decisión política y de supervivencia (Ficha 4) **[A]**. No se le atribuyen motivos personales sin fuente.
- **Lectura de diseño [D]:** se presenta **con su curacazgo** y la Ficha 4 antes del primer contacto. **Nunca se lo llama "traidor"** ni se lo muestra como villano; es el caso más claro de "indios en los dos bandos".
- **Rol en el juego [D] 🟢:** en el Cusco.
  - *Movilización* (activa, IA): si quedan pocas unidades realistas en la zona de ciudad (p. ej. ≤ 2), aparecen **auxiliares de Chinchero** (lanza), con recarga y usos limitados (`DA-35`, p. ej. 2 por uso, recarga 8, máx. 3).
  - *Lealtad a la corona* (pasiva): +1 defensa a sus unidades dentro de la zona de ciudad.
  - *Llamar a los pueblos* (activa, IA; `14_Diseno_de_IA` §8): saca hasta 2 defensores de los pueblos alineados para formar un contingente o completar una columna; recarga 6.
  - *Última defensa* (activa, 1 vez por partida; `14_Diseno_de_IA` §8): desde T40, si una unidad rebelde entra en la zona de ciudad, los defensores de los pueblos alineados y los sobrantes de Oropesa y Paruro marchan al Cusco.
- **Arte:** malla base con distintivo de curacazgo; sin rasgos caricaturescos.
- **Aparece en:** Ficha 4, N-03, F-01 (como "auxiliares indígenas").

### C2. Gabriel de Avilés — *Comandante del ejército realista* (IA)
- **Hechos [B]:** coronel; llega al Cusco con los refuerzos de Lima (1 ene 1781 **[B]**).
- **Lectura de diseño [D]:** encarna la llegada de la tropa regular: el tiempo juega para la ciudad (Ficha 6). Sin diálogos.
- **Rol en el juego [D] 🟢:** aparece en **T50** (E-05) con tropa regular en el Cusco. *Comandante del ejército realista* (pasiva): +3 ataque a las unidades realistas en la zona de ciudad (`DA-36`, valor en `03_Balance`).
- **Cuidados:** el nombre solo se muestra si se verifica (`DA-10`); si no, "el comandante de los refuerzos de Lima". Uniforme sin exageración.

### C3. Otros realistas

| Nombre | Nivel | Rol histórico | Rol en el juego |
|---|---|---|---|
| **Francisco Laisequilla / Joaquín de Varcárcel** | [B] | Mandos de la caballería | Comandan la caballería que detecta y avisa |
| **Juan Manuel Moscoso y Peralta** | [A] | Obispo del Cusco; excomulgó a Túpac Amaru | Carta de evento E-04 (pueblo con iglesia, solo visual); ficha 3 |
| **Agustín de Jáuregui / José A. de Areche** | [A] | Virrey / visitador | Solo mencionados (ficha 6) |
| **José del Valle** | [A] | Mariscal; contraofensiva de 1781 | Solo en el cierre |

**Fuera del escenario (mencionar solo en fichas o cierre):** Antonio de Arriaga (corregidor; capturado y ejecutado); Fernando de Cabrera Peinado, Tiburcio Landa y Pedro Sahuaraura (murieron en Sangarará); Francisco Santa Cruz y Ventura Landaeta (entregaron a Túpac Amaru) **[B]**.

## D. Unidades como personajes: los pueblos

Cada **comunero** lleva el nombre de un pueblo real de la zona (Tungasuca, Tinta, Pomacanchi, Acomayo, Pampamarca, etc.). Unidad = comunero + equipamiento + montura (0–1) + profesión (0–1) **[D]**: el oficio cambia, el pueblo de origen no. Si se retira, el cupo de ese pueblo baja para siempre. **No hay comuneros "genéricos" ni "infinitos".**
Pueblos y cupos: mapa de `02_LDD`, valores en `03_Balance` (`DA-11` cerrada).

## E. Personajes ficticios
**Ninguno en el MVP.** No se inventan personajes con nombre. Los capitanes locales se presentan como "un capitán" si no se verifican los nombres históricos.

## F. Relaciones (esquema)

```text
Túpac Amaru II ─── cónyuge ─── Micaela Bastidas
   │                              │
   ├── primo: Diego Cristóbal      └── ordena a curacas y capitanes
   ├── aliada: Tomasa Tito Condemayta (cacica de Acos)
   └── vanguardia: Antonio Castelo [B]

Realistas: Junta de Guerra del Cusco ─ Avilés [B] ─ Laisequilla/Varcárcel [B] ─ Pumacahua (Chinchero) [A] ─ Moscoso [A]
```

## G. Tabla de aparición

| Personaje | En el mapa | Briefings / tutoriales | Eventos | Cierre |
|---|---|---|---|---|
| Micaela | 🟢 líder | B-00…B-08, TUT-09 | E-01 (T20) | Sí |
| Túpac Amaru II | 🟢 líder | TUT-06, TUT-10 | E-00 (T0), N-01 | Sí |
| Tomasa Tito Condemayta | 🟢 líder | TUT-05 | — | X-02 |
| Capitanes locales | — | C-04a/b | — | — |
| Pumacahua | 🟢 IA | Ficha 4 | N-03 | F-01 |
| Moscoso | — | — | E-04 | — |
| Avilés / refuerzos | 🟢 IA (T50) | — | E-03 (rumor, T40), E-05 (T50) | Sí |

## H. Decisiones abiertas
`DA-05` (¿el jugador encarna a Túpac Amaru? Con v2.0 es una unidad líder que el jugador controla) · `DA-10` · `DA-14` · `DA-57` (pueblos realistas).
