# BUG-001 · Los caballos del corral parecen caminar hacia atrás y no se ve `walk`

> Ficha según la plantilla de `12_Plan_de_Pruebas_y_QA` §8.1 y `.github/ISSUE_TEMPLATE/bug.md`. Sirve de cuerpo para el Issue de GitHub
> (título sugerido: `fix(view): caballos del corral sin walk y caminando hacia atrás`). Se abrió al cerrar #179 (decisión del humano,
> 30-11): el Issue se cierra con este fallo anotado para retomarlo sin empezar de cero.

| Campo | Valor |
|---|---|
| **ID** | BUG-001 |
| **Módulo** | Presentación · `FlockView` + `StableHerd` (G10 fase 1, #179) |
| **Versión / commit** | rama `feat/179-flocking`, después de cc218cd (corral ampliado) |
| **Severidad** | Baja (cosmético: no toca reglas ni estado de juego) |
| **Prioridad** | P2 |
| **Estado** | En análisis · causa encontrada: faltan las tomas Walk y Run en el FBX |
| **Asignado** | Agente de código (código) y Design Master (anclajes del corral) |
| **Fecha** | 30-11-2026 |
| **¿Viola una invariante del TDD §9?** | No |

## Pasos para reproducir
1. Abrir `Sandbox_Escenario` y entrar en Play.
2. Mirar el corral del Establo de Tinta (2 caballos guardados al empezar).
3. Esperar unos 10 s a que un caballo termine su espera y cambie de anclaje.

## Resultado esperado
El caballo camina de frente con `walk` hasta el siguiente `anchor_flock_NN` y espera allí en `idle` (TC-3D-23; 07 §5.3).

## Resultado obtenido
El caballo se desliza en `idle` y parece ir hacia atrás; nunca se ve `walk`. Pasó igual antes y después de ampliar el corral (cc218cd).

## Evidencia
- Log de `FlockView` con **Log States** (componente `FlockView`, casilla *Log States*): `StableHorse_2` con frente de la raíz = frente del
  modelo = (0.06, 0, 1.00), velocidad 0,03 m/s, `applyRootMotion` True (desde entonces el código lo pone en `false`).
- Anclajes del corral ampliado (medidos por el Design Master): ~2,68 m entre sí en X y ~1,06 m en Y a escala de prefab, es decir,
  **~0,64 m y ~0,25 m en el mundo** (×0,24), frente a un caballo de **~0,66 m** de largo (`unitVisualScale` 0,30). Los anclajes heredan una
  escala de (1,22, 1,25, 1,08), que hoy no importa porque solo se usa su posición.

## Ya descartado
- **Orientación:** la raíz y el modelo miran a +Z, hacia donde camina (log de arriba). No se gira el Visual de los prefabs.
- **`AC_Caballo`:** `walk` tiene su clip (internalID 5461325788630428829 = `horse_rig|Armature|Walk`, 30 fotogramas, `loopTime` 1); `idle` es
  el estado por defecto; `walk` no tiene transiciones a propósito (07 §5.3; 11 §6.20).
- **Velocidad del clip casi congelado:** se subió `maxSpeed` del Establo a 0,45 m/s (walk 1,5 × 0,30), el clip no baja de 0,6 de su ritmo y
  `applyRootMotion` va en `false` (30-11). No resolvió el síntoma.
- **Jerarquía del edificio:** los caballos ya no son hijos del `Visual` del establo; `FlockView` los crea en el mundo (30-11).

## Causa encontrada (30-11, revisión del repositorio)
- **`unit_caballo.fbx` solo trae la toma `horse_rig|Armature|Idle`** (81 fotogramas). Su `.meta` pide también `horse_rig|Armature|Walk`
  (línea 36) y `horse_rig|Armature|Run` (línea 65), que **no están en el archivo**: los clips `walk` y `run` de Unity quedan sin animación.
  Por eso `walk` nunca se ve, aunque el estado exista en `AC_Caballo`. **Arreglo (Design Master):** volver a exportar el FBX con las tres
  tomas (Idle, Walk, Run) y comprobar en el Inspector del FBX, pestaña Animation, que las tres tienen fotogramas.
- **Aviso falso de `FlockView` (corregido):** el aviso «no tiene el estado walk» salía siempre que *Log States* estaba apagado. Ahora sale
  solo si el estado no existe.
- **`walk` según la velocidad real (corregido):** antes se bloqueaba mientras el caballo esperaba aunque otro lo empujara; ahora `walk`
  depende solo de que vaya al menos al 35 % de `maxSpeed`.
- **Giro gradual:** la posición sigue al rumbo al momento y el giro va a `turnSpeed` (540°/s): en una media vuelta el caballo retrocede
  ~0,17–0,33 s. Explica un retroceso breve, no uno continuo.

## Hipótesis anterior (sigue siendo útil si, con el FBX completo, `walk` aparece poco)
Los anclajes están más juntos que el largo del caballo. Entre uno y otro el caballo empieza a frenar (`arriveRadius` 0,2) antes de llegar
al umbral con el que `FlockView` pone `walk` (**35 % de `maxSpeed`** = ~0,16 m/s): se queda en `idle` mientras se desliza, y eso se lee
como caminar hacia atrás. La separación entre caballos (0,2 m) también los empuja despacio en `idle`.

## Para retomarlo (en este orden)
1. **Medir:** con *Log States*, registrar por tramo la distancia al anclaje de destino y la velocidad máxima que alcanza cada caballo
   (hoy el log solo sale al cambiar walk/idle; agregar el pico de velocidad del tramo).
2. **Probar dos anclajes en esquinas opuestas** del corral (o forzar en código solo los dos más lejanos) y mirar en la ventana **Animator**,
   en Play, si el estado pasa a `walk`.
3. Según el resultado:
   - si con distancia suficiente sí aparece `walk`: el Design Master separa los `anchor_flock_NN` hacia las esquinas del corral (márgenes
     más chicos en su script de colocación), o `StableHerd` elige solo anclajes a más de ~1 largo de caballo;
   - si tampoco aparece: revisar en `FlockView.Animate` que el `CrossFade` a «Base Layer.walk» se ejecute (el log lo dice) y el
     `Animator.speed` resultante.
4. Si caben pocos caballos caminando a la vez: que camine uno por vez y los demás queden en `idle` (propuesta del Planificador, 30-11).

## Archivos
- `TupacAmaru1780/Assets/_Project/Scripts/Presentation/Views/FlockView.cs` (`WalkSpeedFraction`, `MinWalkAnimatorSpeed`, `LogState`)
- `TupacAmaru1780/Assets/_Project/Scripts/Presentation/Motion/StableHerd.cs` (`HasArrived`, `NextAnchor`)
- `TupacAmaru1780/Assets/_Project/Data/Presentation/FlockSettings_Establo.asset`
- `art-source/buildings/bld_establo.blend` y `bld_establo.fbx` (`anchor_flock_01 … 06`)

## Arreglo previsto: en #35 (arriero) (decisión del humano, 30-11)
El arriero necesita las acciones del caballo, así que **#35 incluye corregir este bug**. #179 se cierra sin él.

- **Por qué no basta con exportar de nuevo:** Blender 5.x exporta solo la **acción activa** aunque se marque *All Actions* (la segunda
  exportación del 30-11 salió solo con Walk). Lo más probable es que Walk y Run no estén ligadas a `horse_rig` igual que Idle.
- **Arreglo (Design Master), como en el humano (`anim_humano_*.fbx`):**
  1. Un FBX por clip: `Art/Animations/Caballo/anim_caballo_idle.fbx`, `anim_caballo_walk.fbx` y `anim_caballo_run.fbx`. Cada uno se exporta
     con su acción activa, solo `horse_rig` (Armature), Bake Animation ON, All Actions OFF, NLA OFF, Simplify 0 y Manual Frame Range
     (Idle 0–80, Walk 0–29, Run 0–13). Las acciones llevan Fake User.
  2. `unit_caballo.fbx` vuelve a exportarse con Bake Animation OFF; en Unity, Import Animation OFF y Rig Generic (Create From This Model).
  3. Cada `anim_caballo_*.fbx`: Rig Generic, *Copy From Other Avatar* (el de `unit_caballo`), clip renombrado a `idle`/`walk`/`run`, con
     Loop Time, Loop Pose y los tres Bake Into Pose.
  4. `AC_Caballo`: en cada estado se cambia solo el campo Motion por el clip nuevo. Las transiciones, `Speed`, el estado por defecto y
     `walk` sin transiciones no cambian.
  5. `art-source/units/unit_caballo.blend` se reemplaza por el `.blend` con rig y acciones (el del repo solo tiene las mallas).
  6. 07 §5.3 registra que los clips del caballo van en FBX separados.
- **Prueba:** walk en el corral, run entre casillas, idle quieto (TC-3D-23). Si con los clips completos `walk` aparece poco, se revisa la
  hipótesis de los anclajes (sección anterior).
- **No se commitea** la exportación del 30-11 de `unit_caballo.fbx` (solo Walk) ni su `.meta` (Unity borró las entradas de idle y run).
