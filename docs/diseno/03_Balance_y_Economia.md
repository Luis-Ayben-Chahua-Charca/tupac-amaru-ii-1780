# 03 — Balance y Economía
**Proyecto:** Tupac Amaru II 1780 · **Versión:** 1.0 (borrador) · **Estado:** 🟡 valores iniciales, sin probar

> **Todos los valores de este documento son [D]: puntos de partida de diseño, no datos históricos.** Deben ajustarse en pruebas de juego. Este archivo es la **fuente única de verdad** de los números: el GDD y el LDD remiten aquí.
> En Unity, estos valores viven en ScriptableObjects (`11_Arquitectura_Tecnica_TDD.md`), no en el código.

---

## 1. Escala
- 1 unidad ≈ 1 000 combatientes.
- Referencias del dossier: ~30 000 rebeldes (Campbell) **[A]**; ~3 000 defensores + 1 300 de Lima + 7 000–9 000 auxiliares de Paruro **[A]**.
- Abstracción adoptada: **rebeldes hasta ~16 unidades (tope)**, realistas **8 iniciales + 4 de refuerzo**. La desproporción histórica (enorme número, inferior en todo lo demás) se expresa en estadísticas, no en cantidad literal.

## 2. Estado inicial del jugador

| Elemento | Valor |
|---|---:|
| Comuneros | 6 |
| Exploradores | 1 |
| Jinetes | 0 |
| Comida | 30 |
| Suministros | 10 |
| Armas de fuego | 0 |
| Tope de comida almacenada | 60 |
| Tope de unidades | 16 |

## 3. Unidades

### 3.1 Rebeldes

| Unidad | HP | Ataque | Defensa | Mov. | Visión | Notas |
|---|---:|---:|---:|---:|---:|---|
| Comunero | 10 | 3 | 1 | 3 | 2 | +2 ataque en puna/altura; +2 con lanza; mosquete: alcance 2 y +3 ataque |
| Jinete | 8 | 5 | 1 | 5 | 3 | Ignora el primer punto de costo de camino |
| Explorador | 4 | 0 | 0 | 6 | 5 | No ataca; si es atacado debe huir |

### 3.2 Realistas (IA)

| Unidad | HP | Ataque | Defensa | Mov. | Visión | Notas |
|---|---:|---:|---:|---:|---:|---|
| Milicia | 9 | 3 | 1 | 3 | 2 | Defiende ciudad |
| Auxiliar indígena (por curacazgo) | 10 | 3 | 1 | 3 | 2 | Conoce el terreno: sin penalización en puna |
| Caballería | 8 | 5 | 1 | 5 | 3 | Prioriza detectar y avisar |
| Tropa regular (refuerzo Lima) | 12 | 6 | 2 | 3 | 2 | Arma de fuego |
| Vigía | 4 | 0 | 0 | 0 | 4 | Estático; genera alerta |

## 4. Combate (determinista, sin azar)

```text
Daño = max(1, Ataque_atacante + bonos_atacante − Defensa_defensor − bono_terreno_defensor)
```

- El defensor **contraataca** si sobrevive y está adyacente (o dentro de su alcance), con la misma fórmula.
- **Bono de terreno del defensor:** puna/altura +2 · bosque +1 · ciudad/edificio +1 · valle 0.
- **Flanqueo:** +1 ataque por cada aliado adicional adyacente al objetivo.
- **Determinista:** facilita las pruebas y la legibilidad (estilo *Into the Breach*: se muestra el resultado antes de confirmar).

Ejemplo: Comunero (3) con lanza (+2) ataca a Tropa regular (Def 2) en ciudad (+1): 3+2−2−1 = **2 de daño**. Contraataque: 6−1(def comunero)−0 = **5**. → los comuneros pierden en campo abierto contra tropa regular; necesitan **altura, número y flanqueo**.

## 5. Economía

### 5.1 Consumo y hambre

| Concepto | Valor |
|---|---:|
| Consumo de comida | 0,5 por unidad por turno |
| Comida < 30 % del tope (18) | Aviso; −1 de movimiento a comuneros |
| Comida = 0 | 1 unidad deserta por turno |
| Evento "Los soldados se van…" | Se dispara si comida < 30 % **o** 3 turnos sin avanzar |

### 5.2 Producción y acciones

| Acción | Costo | Duración | Resultado | Cooldown |
|---|---|---:|---|---:|
| Cosechar (chacra) | — | 1 | +8 comida | 3 turnos |
| Reunir materiales (taller) | 1 comida | 2 | +4 suministros | — |
| Fabricar arma simple | 2 suministros | 1 | +1 lanza/honda | — |
| **Fabricar mosquete** | **6 suministros** | **3** | **+1 mosquete** | — |
| Reclutar (pueblo) | 4 comida | 1 | +1 comunero | — |
| Pedir información (curato) | 1 comida | 1 | Revela región | 4 turnos |
| Enviar mensajero (tambo) | — | 1 | Correspondencia | 2 turnos |

**Rendimiento de una chacra:** 8 comida cada 4 turnos (1 de acción + 3 de descanso) ≈ **2 comida/turno**. Una tropa de 10 unidades consume 5/turno → **necesita ~2,5 chacras trabajando continuamente**. Ese déficit hace que la logística mande.

### 5.3 Cupos de reclutamiento (por pueblo) 🔶 DA-11

| Pueblo | Cupo inicial |
|---|---:|
| Tungasuca | 2 |
| Tinta | 4 |
| Pomacanchi | 3 |
| Acomayo | 3 |
| **Total** | **12** (+6 iniciales = 18 > tope 16) |

Regla: cada unidad perdida **reduce en 1 el cupo de su pueblo de origen de forma permanente**.

### 5.4 Armas de fuego 🔶 DA-02
Tope propuesto: **3 mosquetes** en toda la campaña. Justificación histórica: escasez de armas de fuego en el bando rebelde **[A]**; reporte de falta de armas desde Acomayo **[B]**. Alternativa: sin tope, pero con costo creciente (+2 suministros por mosquete adicional).

## 6. Eventos: parámetros

| Evento | Aviso | Vencimiento | Efecto numérico |
|---|---|---|---|
| Cartas de Micaela | T16 y T18 (rumores de deserción) | **T20** si objetivo 5 sin cumplir | −3 comuneros (los de pueblos más alejados de la base); −1 cupo en 2 pueblos; se revela 1 posición realista |
| Soldados se van | Al bajar de 45 % de comida | Por condición | −2 unidades; −1 cupo por pueblo afectado |
| Refuerzos de Lima | T27 y T29 | **T32**, o antes si detección: cada turno de alerta sin resolver acelera 1 turno | +4 unidades realistas (tropa regular) en Cusco; contador visible |
| Excomunión | Ninguno | Primera entrada a pueblo con iglesia | Reclutamiento en ese pueblo +1 comida de costo durante 5 turnos |

🔶 **DA-04:** todos los turnos son de partida; calibrar con pruebas de duración (objetivo 30+ min).

## 7. Condiciones de victoria y derrota (numéricas)

| | Condición |
|---|---|
| **Victoria** | Objetivo 8 completado; ≥ 8 unidades vivas; comida > 0 |
| **Derrota — ejército disuelto** | < 4 unidades |
| **Derrota — pérdida de base** | Tinta ocupada por el enemigo |
| **Derrota — soft-lock** | Ningún camino posible al objetivo activo con los recursos actuales (detectado por el sistema) |

## 8. Curva de dificultad esperada

| Fase | Presión principal | Indicador |
|---|---|---|
| Acto I | Comida | Reserva de comida y ritmo de reclutamiento |
| Acto II | Información y tiempo | Posiciones descubiertas vs. turno |
| Acto III | Fuerza y refuerzos | Unidades disponibles vs. contador de refuerzos |

## 9. Preguntas de balance a responder en pruebas

1. ¿Un jugador que ignora el Acto I puede sobrevivir al Acto II? (debería costarle)
2. ¿Con 2,5 chacras se sostiene la tropa sin ser trivial? ¿Se necesita más presión?
3. ¿El tope de mosquetes es suficiente para que importe sin ser obligatorio?
4. ¿El aviso previo de 3–5 turnos alcanza para reaccionar?
5. ¿La partida dura 30+ min sin volverse repetitiva?
6. ¿Es viable el asalto inmediato? (debe ser posible pero costoso)
7. ¿Es el cerco de abasto demasiado seguro?

## 10. Registro de ajustes

| Fecha | Parámetro | De → A | Motivo |
|---|---|---|---|
| — | — | — | (se llena durante las pruebas) |

## 11. Decisiones abiertas de este documento
`DA-02` · `DA-04` · `DA-11` · `DA-16` (dificultades).
