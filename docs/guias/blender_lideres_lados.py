# Pesos de los líderes, parte 2 (#42-#44): lado derecho y faldas.
# Úsalo DESPUÉS de blender_lideres_pesos.py, con unit_lideres.blend abierto (Text Editor > Run Script). Guarda antes (Ctrl+S).
#
# 1. Lado derecho: el Mirror dejó las dos mitades pesadas a los huesos "Left". Pasa los pesos de la mitad derecha (x > 0)
#    a los huesos "Right"; en la línea central los reparte mitad y mitad. Si la malla ya tiene pesos "Right", no la toca.
# 2. Faldas (Micaela y Tomasa): la cintura queda en Hips y, hacia el ruedo, sigue a los dos muslos, mezclados según x.
#    No usa la rodilla, para que la tela no se doble. Ajusta FUERZA_RUEDO (0 = falda rígida, 1 = sigue del todo la pierna).
import bpy
from mathutils import Vector

FUERZA_RUEDO = 0.75
CINTURA_Z, PLENO_Z = 0.94, 0.45   # de aquí hacia abajo crece la influencia de las piernas
ANCHO_MEZCLA = 0.12               # a cada lado del centro
CENTRO = 0.005
PREFIJO = "mixamorig:"
# celda de la paleta (columna, fila en una rejilla de 8 x 8 de UV) de la tela de cada falda
FALDAS = {"unit_micaela_bastidas": (1, 4), "unit_tomasa_tito": (2, 4)}
MALLAS = ["unit_tupac_amaru", "unit_micaela_bastidas", "unit_tomasa_tito"]


def grupo(o, hueso):
    return o.vertex_groups.get(PREFIJO + hueso) or o.vertex_groups.new(name=PREFIJO + hueso)


def pesos(o, v):
    return {o.vertex_groups[g.group].name[len(PREFIJO):]: g.weight for g in v.groups if g.weight > 1e-4}


def escribir(o, v, nuevos):
    for g in list(v.groups):
        o.vertex_groups[g.group].remove([v.index])
    mejores = sorted(((k, w) for k, w in nuevos.items() if w > 1e-4), key=lambda p: -p[1])[:4]
    total = sum(w for _, w in mejores)
    for k, w in mejores:
        grupo(o, k).add([v.index], w / total, 'REPLACE')


for nombre in MALLAS:
    o = bpy.data.objects[nombre]
    m = o.data
    # peso Left y Right en la mitad derecha, sin contar la línea central
    mitad = [(k, w) for v in m.vertices if v.co.x > 0.03 for k, w in pesos(o, v).items()]
    izq = sum(w for k, w in mitad if k.startswith("Left"))
    der = sum(w for k, w in mitad if k.startswith("Right"))
    if der >= izq:
        print(f"{nombre}: el lado derecho ya está bien, no toco los lados")
    else:
        n = 0
        for v in m.vertices:
            if v.co.x < -CENTRO:
                continue
            nuevos = {}
            for k, w in pesos(o, v).items():
                if not k.startswith("Left"):
                    nuevos[k] = nuevos.get(k, 0) + w
                    continue
                derecho = "Right" + k[4:]
                if v.co.x > CENTRO:
                    nuevos[derecho] = nuevos.get(derecho, 0) + w
                else:
                    nuevos[k] = nuevos.get(k, 0) + w / 2
                    nuevos[derecho] = nuevos.get(derecho, 0) + w / 2
            escribir(o, v, nuevos)
            n += 1
        print(f"{nombre}: lado derecho corregido ({n} vértices)")

    if nombre in FALDAS:
        celda = FALDAS[nombre]
        uv = m.uv_layers.active.data
        falda = set()
        for p in m.polygons:
            c = Vector((0, 0))
            for li in p.loop_indices:
                c += uv[li].uv
            c /= p.loop_total
            zs = [m.vertices[i].co.z for i in p.vertices]
            if (int(c.x * 8), int(c.y * 8)) == celda and min(zs) >= 0.18 and max(zs) <= 1.0:
                falda.update(p.vertices)
        for i in falda:
            v = m.vertices[i]
            t = min(max((CINTURA_Z - v.co.z) / (CINTURA_Z - PLENO_Z), 0.0), 1.0)
            piernas = FUERZA_RUEDO * t
            derecha = min(max(0.5 + v.co.x / (2 * ANCHO_MEZCLA), 0.0), 1.0)
            escribir(o, v, {"Hips": 1 - piernas, "RightUpLeg": piernas * derecha, "LeftUpLeg": piernas * (1 - derecha)})
        zs = [m.vertices[i].co.z for i in falda]
        print(f"{nombre}: falda con {len(falda)} vértices, z {min(zs, default=0):.2f}-{max(zs, default=0):.2f}")
    m.update()
