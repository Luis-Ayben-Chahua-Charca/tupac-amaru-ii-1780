# Pesos de los líderes (#42, #43, #44): pégalo en el Text Editor de Blender con
# unit_lideres.blend abierto y pulsa Run Script. Guarda antes (Ctrl+S): el .blend1 queda de respaldo.
#
# Qué hace, en cada líder:
# 1. Aplica el transform del objeto malla (Túpac Amaru tiene escala 0,22 × 0,41 × 1,0 sin aplicar).
# 2. Le pone el modificador Armature hacia su armadura, si no lo tiene.
# 3. A cada vértice SIN peso le copia los pesos del vértice con peso más cercano de la misma malla.
#    Los pesos que ya tenías no cambian; el vecino más cercano está del mismo lado del cuerpo.
# 4. Deja máximo 4 huesos por vértice (Unity) y normaliza.
# Al final imprime, por líder, los vértices arreglados y los que quedan sin peso (debe ser 0).
import bpy
from mathutils import Matrix, kdtree

LIDERES = {
    "unit_tupac_amaru": "armature_tupac_amaru",
    "unit_micaela_bastidas": "armature_micaela_bastidas",
    "unit_tomasa_tito": "armature_tomasa_tito",
}
MAX_HUESOS = 4


def pesos(v):
    return [(g.group, g.weight) for g in v.groups if g.weight > 1e-4]


for nombre, arm_nombre in LIDERES.items():
    o = bpy.data.objects.get(nombre)
    arm = bpy.data.objects.get(arm_nombre)
    if o is None or arm is None:
        print(f"FALTA {nombre} o {arm_nombre}")
        continue
    m = o.data

    # 1. Aplicar el transform propio de la malla (como Ctrl+A > All Transforms).
    if o.matrix_basis != Matrix.Identity(4):
        m.transform(o.matrix_basis)
        o.matrix_basis = Matrix.Identity(4)

    # 2. Modificador Armature.
    mod = next((md for md in o.modifiers if md.type == 'ARMATURE'), None)
    if mod is None:
        mod = o.modifiers.new("Armature", 'ARMATURE')
    mod.object = arm

    # 3. Vértices sin peso <- vecino con peso más cercano.
    con_peso = [v for v in m.vertices if pesos(v)]
    sin_peso = [v for v in m.vertices if not pesos(v)]
    arbol = kdtree.KDTree(len(con_peso))
    for i, v in enumerate(con_peso):
        arbol.insert(v.co, i)
    arbol.balance()
    for v in sin_peso:
        _, i, _ = arbol.find(v.co)
        for grupo, peso in pesos(con_peso[i]):
            o.vertex_groups[grupo].add([v.index], peso, 'REPLACE')

    # 4. Máximo 4 huesos y normalizar.
    for v in m.vertices:
        ps = sorted(pesos(v), key=lambda p: -p[1])
        for grupo, _ in ps[MAX_HUESOS:]:
            o.vertex_groups[grupo].remove([v.index])
        ps = ps[:MAX_HUESOS]
        total = sum(p for _, p in ps)
        if total > 0:
            for grupo, peso in ps:
                o.vertex_groups[grupo].add([v.index], peso / total, 'REPLACE')

    quedan = sum(1 for v in m.vertices if not pesos(v))
    print(f"{nombre}: {len(sin_peso)} vértices arreglados, quedan sin peso: {quedan}")
