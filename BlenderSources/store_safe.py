# Sejf i wskazowki w sklepie. Uruchomienie: blender -b -P store_safe.py -- <folder na fbx> <plik zdjecia Emmy>
import os, sys
_here = os.path.dirname(os.path.abspath(__file__))
_src = open(os.path.join(_here, 'starting_base.py'), encoding='utf-8').read()
exec(_src[:_src.index('# ================= DOM')])
PHOTO = sys.argv[sys.argv.index('--')+2]
random.seed(5)
PAL.update(BinGreen='506C4B', BinGreenB='455E41')
def ex(name, objs): export('AS_'+name, objs)

# ===== sejf 0.8 x 0.6 x 0.95, przod = -y, drzwi osobno (zawias z lewej) =====
W, D, H, T = .8, .6, .95, .07
p = P('Safe_Body')
p.ab(-W/2, -W/2+T, -D/2, D/2, .05, H, 'BinGreen'); p.ab(W/2-T, W/2, -D/2, D/2, .05, H, 'BinGreen')
p.ab(-W/2+T, W/2-T, -D/2, D/2, .05, .05+T, 'BinGreen'); p.ab(-W/2+T, W/2-T, -D/2, D/2, H-T, H, 'BinGreen')
p.ab(-W/2+T, W/2-T, D/2-T, D/2, .05+T, H-T, 'Iron'); p.ab(-W/2+T, W/2-T, -D/2+.08, D/2-T, .5, .525, 'Metal')
for x in (-W/2+.08, W/2-.08):
    for y in (-D/2+.08, D/2-.08): p.ab(x-.05, x+.05, y-.05, y+.05, 0, .05, 'Iron')
p.ab(-W/2-.012, W/2+.012, -D/2-.012, D/2+.012, H, H+.025, 'BinGreenB')
body = p.obj()
p = P('Safe_Door'); dw, dh = W-2*T-.012, H-.05-2*T-.012    # uklad: zawias = (0,0), drzwi w strone +x
p.ab(0, dw, 0, .06, -dh/2, dh/2, 'BinGreenB'); p.ab(.05, dw-.05, -.012, 0, -dh/2+.05, dh/2-.05, 'BinGreen')
p.ab(.36, .57, -.03, -.01, .0, .3, 'Iron'); p.ab(.385, .545, -.036, -.03, .235, .28, 'Leaf')
for r in range(4):
    for c in range(3): p.ab(.385+c*.057, .431+c*.057, -.042, -.03, .178-r*.05, .214-r*.05, 'PaperB')
p.cyl((.2, -.045, .1), .035, .07, 'Metal', 10, rot=(90, 0, 0))
for a in (20, 140, 260): p.box((.2+.06*math.cos(math.radians(a)), -.07, .1+.06*math.sin(math.radians(a))), (.13, .022, .026), 'Metal', (0, -a, 0))
p.ab(.12, .5, -.018, -.01, -.27, -.2, 'Metal')
for z in (-.25, .25): p.cyl((-.004, -.004, z), .018, .12, 'Metal', 8)
door = p.obj(); door.location = (-W/2+T+.006, -D/2+.004, .05+T+.006+dh/2)
ex('Safe', [body, door])

# ===== ramka na biurko, zdjecie dochodzi w Unity (0.16 x 0.2) =====
p = P('PhotoFrame')
for s in (-1, 1): p.box((s*.093, 0, .125), (.026, .022, .25), 'WoodDark'); p.box((0, 0, .125+s*.112), (.2, .022, .026), 'WoodDark')
p.box((0, .006, .125), (.17, .008, .21), 'Iron'); ex('PhotoFrame', [p.obj()])

# ===== kartki =====
def paper(name, w, h, bend, torn=False, lines=6):
    p = P(name); n = 6; g = {}
    for i in range(n+1):
        for j in range(n+1): g[i, j] = (-w/2+w*i/n + (random.uniform(-.008, .008) if torn else 0), -h/2+h*j/n + (random.uniform(-.02, .02) if torn and j == n else 0), .004+random.uniform(0, bend))
    for i in range(n):
        for j in range(n): p.mesh([g[i, j], g[i+1, j], g[i+1, j+1], g[i, j+1]], [(0, 1, 2, 3)], ['Paper', 'PaperB']); p.mesh([g[i, j], g[i+1, j], g[i+1, j+1], g[i, j+1]], [(3, 2, 1, 0)], 'PaperB')
    for k in range(lines): y = h*.36-k*h*.12; p.ab(-w*.38, w*random.uniform(.1, .36), y-.004, y+.004, bend+.004, bend+.006, 'Iron')
    return p.obj()
ex('Note', [paper('Note', .2, .27, .004)]); ex('NoteCrumpled', [paper('NoteCrumpled', .2, .24, .035, True, 0)])

# ===== kalendarz scienny 0.7 x 0.52, plecy = +y =====
p = P('WallCalendar'); p.ab(-.36, .36, -.012, 0, -.27, .27, 'WoodDark'); p.ab(-.1, .1, -.03, -.012, .25, .29, 'Metal'); ex('WallCalendar', [p.obj()])
p = P('DrawingTape'); [p.box((x, -.006, z), (.07, .003, .022), 'HayB', (0, a, 0)) for x, z, a in ((-.2, .15, 40), (.2, .15, -40), (-.2, -.15, -38), (.2, -.15, 43))]; ex('DrawingTape', [p.obj()])

# ===== zdjecie Emmy =====
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
def m(name, hexa):
    k = bpy.data.materials.new(name); k.use_nodes = True; b = k.node_tree.nodes['Principled BSDF']
    c = [int(hexa[i:i+2], 16)/255 for i in (0, 2, 4)]; b.inputs['Base Color'].default_value = [*(((v+.055)/1.055)**2.4 if v > .04 else v/12.92 for v in c), 1]; b.inputs['Roughness'].default_value = .9; return k
SK, HA, DR, WH, EY, MO, GR, GB, RB = m('skin', 'E3B08C'), m('hair', '8A5530'), m('dress', 'D9A441'), m('white', 'F2EDE2'), m('eye', '2C2320'), m('mouth', 'A8483F'), m('grass', '7E9A55'), m('leaf', '5F7F48'), m('ribbon', 'B5443B')
def ball(c, s, k, sub=2, rot=(0, 0, 0)): bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=sub, location=c, scale=s, rotation=rot); bpy.context.object.data.materials.append(k); return bpy.context.object
def tube(pts, r, k):
    c = bpy.data.curves.new('t', 'CURVE'); c.dimensions = '3D'; c.bevel_depth = r; s = c.splines.new('NURBS'); s.points.add(len(pts)-1); s.use_endpoint_u = True; s.order_u = 3
    for a, q in zip(s.points, pts): a.co = (*q, 1)
    c.materials.append(k); bpy.context.scene.collection.objects.link(bpy.data.objects.new('t', c))
ball((0, 0, 1.5), (.3, .28, .33), SK, 3); ball((0, .06, 1.58), (.345, .31, .34), HA, 3); 
for s in (-1, 1):
    ball((s*.17, -.2, 1.74), (.19, .1, .1), HA, 2, (0, s*.55, 0)); ball((s*.38, .05, 1.5), (.1, .1, .1), RB, 2); ball((s*.46, .05, 1.36), (.11, .11, .19), HA, 2, (0, -s*.35, 0)); ball((s*.48, .05, 1.17), (.07, .07, .11), HA, 2)
    ball((s*.105, -.262, 1.53), (.034, .02, .045), EY, 3); ball((s*.115, -.28, 1.545), (.01, .008, .012), WH, 2); ball((s*.17, -.225, 1.42), (.05, .02, .03), m('blush', 'DB9078'), 2); tube([(s*.06, -.285, 1.62), (s*.11, -.28, 1.64), (s*.155, -.255, 1.62)], .008, HA)
ball((0, -.29, 1.46), (.025, .03, .022), SK, 2); tube([(-.1, -.262, 1.385), (-.05, -.275, 1.345), (0, -.278, 1.335), (.05, -.275, 1.345), (.1, -.262, 1.385)], .013, MO)
bpy.ops.mesh.primitive_cylinder_add(vertices=10, radius=.09, depth=.2, location=(0, .02, 1.17)); bpy.context.object.data.materials.append(SK)
bpy.ops.mesh.primitive_cone_add(vertices=12, radius1=.5, radius2=.17, depth=.8, location=(0, .02, .74)); bpy.context.object.data.materials.append(DR); ball((0, 0, 1.1), (.21, .17, .06), WH, 2)
for s in (-1, 1): ball((s*.24, .02, 1.0), (.12, .12, .1), DR, 2); tube([(s*.27, .02, .98), (s*.36, -.02, .8), (s*.3, -.12, .62)], .05, SK)
bpy.ops.mesh.primitive_plane_add(size=40, location=(0, 0, 0)); bpy.context.object.data.materials.append(GR)
for i in range(26): ball((random.uniform(-7, 7), random.uniform(5, 9), random.uniform(.6, 2.4)), (random.uniform(.8, 1.6),)*3, GB, 1)
sc = bpy.context.scene; w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.75, .85, 1, 1); w.node_tree.nodes['Background'].inputs[1].default_value = .75
l = bpy.data.lights.new('s', 'SUN'); l.energy = 3.2; l.color = (1, .9, .74); l.angle = .1; lo = bpy.data.objects.new('s', l); lo.rotation_euler = (.85, .1, -.6); sc.collection.objects.link(lo)
c = bpy.data.cameras.new('c'); c.lens = 62; co = bpy.data.objects.new('c', c); co.location = (.12, -3.1, 1.5); co.rotation_euler = (math.radians(87.5), 0, .035); sc.collection.objects.link(co); sc.camera = co
sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
sc.view_settings.view_transform = 'Standard'; sc.render.resolution_x, sc.render.resolution_y = 800, 1000; sc.render.image_settings.file_format = 'JPEG'; sc.render.image_settings.quality = 92; sc.render.filepath = PHOTO; bpy.ops.render.render(write_still=True); print('DONE')
