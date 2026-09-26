# art-source — archivos fuente de Blender

Aquí van los `.blend` (fuente). **No** van dentro de `TupacAmaru1780/Assets/` para que Unity no intente importarlos (requeriría Blender instalado en todas las máquinas).

| Carpeta | Contenido |
|---|---|
| `units/` | Malla base humana, variantes, caballo, props de armas |
| `buildings/` | Casillas-edificio y Cusco |
| `terrain/` | Kit de tiles hex, caminos, props de terreno |
| `props/` | Árboles, rocas, cercas |
| `animations/` | Archivos de animación (si se separan del modelo) |

Flujo: editar el `.blend` → exportar FBX (Apply Transform, +Y Up, escala 1) a `TupacAmaru1780/Assets/_Project/Art/Models/<categoria>/` → probar el prefab en Unity → commit `art(model): …` con **ambos** archivos.
Los `.blend` se guardan por Git LFS (ver `.gitattributes`). Los respaldos `*.blend1` están ignorados.
Especificaciones: `docs/diseno/07_Biblia_de_Arte.md` §5.
