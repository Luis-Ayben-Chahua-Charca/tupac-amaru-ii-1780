# PLANIFICADOR_ESTADO.md — Estado vivo del Planificador

> Lo mantiene el Planificador (`PLANIFICADOR.md`). Se actualiza **al final de cada sesión**: decisiones del día y pendientes. Es memoria de trabajo, no fuente de verdad: si algo de aquí contradice a `docs/diseno/`, gana la documentación y se corrige este archivo.
> Backlog post-curso: `docs/sprints/backlog-post-curso.md` (no `10` §11). Orden de trabajo: `docs/sprints/sprint-03.md`.

**Última actualización:** 26-11-2026 (traspaso del rol desde Cowork al repositorio).

---

## 1. Calendario

- **Entrega: lunes 30-11.** El docente acepta el avance hasta donde se llegue y valora sobre todo el proceso.
- **Arte congelado desde el 22-11.**
- Sprint 3 en curso desde el 5-11 (arrastre), en el orden de la tabla «Orden de trabajo» de `sprint-03.md`.

## 2. Issues en curso

### #154 — Capa de recursos (Design Master)
- Registrado: Corral de Tinta como **variante de datos**; Ciudad/pueblo **sin recursos**; cultivos con solo **9 chacras construidas** (el resto, decorativo hasta E2).
- **84 bosques** por decisión del humano. Es el **primer punto del playtest**. Recomendación del Planificador: 7–10 «Bosque» y el resto «Arboleda», sin ocultar unidades. **No resuelto.**
- TC-MAP-14 (a): **8 turnos** ✅.
- **Falta TC-3D-05 antes del PR.**

### «Ciudad sin recursos» en código (decisión 26-11, la registra el agente de código)
- `TerrainDefinition.rejectsResource`.
- Clave `layer.noResource`.
- Pintar Ciudad sobre un recurso → error del validador.
- TC-MAP-24 nuevo y TC-MAP-08 actualizado.
- El rendimiento del corral va en **#9**.

### IA
- Diseño en `docs/diseno/14_Diseno_de_IA.md` (D-05, #36).
- **#59 (US-20)** es el núcleo, con **TC-AI-12** (mínimo de 4 en el Cusco).
- **#157** trae la alineación de pueblos, las columnas y las habilidades de Pumacahua y Micaela.

### Mapa
- Se congela al cerrar **#148** (prueba de recorrido ampliada: casos b, c y d).

## 3. Decisiones abiertas que vigilar

| DA | Qué | Cuándo |
|---|---|---|
| DA-63 | Balance de comida con el mapa final | Playtest |
| DA-59 | Colocación de bosques (afectada por los 84); los valores | Playtest |
| DA-56 | Objetivos v2 por fase | Alta |
| DA-57 | Guarniciones **[B]** | Alta |

## 4. Arte (vigente)

- `buildingVisualScale` = **0,24**.
- Edificios: ranura 1 de alineación sobre tela, cerámica o piezas pintadas; **nunca metal ni techo**. La iglesia **no lleva ranura 1**.
- Celdas nuevas de paleta: **Naranja fuego** (solo superficies pequeñas) y **Marrón madera**.
- Hijo opcional `Activo` en los edificios que producen.
- Texturas pintadas a mano en la herrería: rama aparte, **sin fusionar antes del 30-11** (backlog G8).

## 5. Pendientes del Planificador

- [ ] Resolver con el humano los 84 bosques (Bosque/Arboleda) antes o durante el playtest.
- [ ] **Contradicción de cifras de #154 a aclarar con el humano:** el traspaso y `backlog-post-curso.md` E2 dicen **36 cultivos / 84 bosques**; `sprint-03.md` (Review de #154) dice **40 cultivos / 85 bosques** y `00_INDICE` DA-63 dice **40 cultivos**. Fijar la cifra real (la del `.asset`) y corregir los documentos.

## 6. Registro de sesiones

| Fecha | Decisiones | Pendientes que deja |
|---|---|---|
| 26-11 | Traspaso del rol de Planificador al repositorio (rama `docs/planificador-traspaso`): este archivo, el backlog post-curso registrado y `PLANIFICADOR.md` actualizado | §5 |
