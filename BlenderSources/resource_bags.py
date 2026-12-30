# Torby sportowe z surowcami i male modele rzeczy wyrzuconych na ziemie, razem z ikonkami.
# Uruchomienie: blender -b -P resource_bags.py -- <folder na fbx> [folder na kolorowe ikonki] [folder HUD na biale ikonki]
import os, sys
_h2 = os.path.dirname(os.path.abspath(__file__)); _s2 = open(os.path.join(_h2, 'store_details.py'), encoding='utf-8').read(); __file__ = os.path.join(_h2, 'store_details.py')
exec(_s2[:_s2.index('# ---------- towar')])
random.seed(5)
BAG = dict(BagOlive='66735A', BagOliveB='58654D', BagDark='3B4147', BagDarkB='32383D', BagStrap='25292D', BagLining='191B1E', BagPatch='A8693F', Brass='B8934A', AmmoGreen='4F5B41', Gauze='E2DCCB')
PAL.update(BAG)
# ---------- torba: przod = -y, dlugosc wzdluz x, otwarta od gory
XS = [-.385, -.37, -.32, -.25, -.17, -.06, .06, .17, .25, .32, .37, .385]
SC = [.62, .84, .97, 1., 1.03, 1.05, 1.05, 1.03, 1., .97, .84, .62]      # grubosc
LIP = [0, 0, 0, .012, .088, .122, .122, .088, .012, 0, 0, 0]             # pol szerokosci otworu
def bag(p):
    rows = []
    for i, (x, s, w) in enumerate(zip(XS, SC, LIP)):
        h = .30*(.8+.2*s)+(.012 if .05 < abs(x) < .2 else 0)+random.uniform(-.004, .004)
        side = [(w, h), (.105*s+w*.35, h-.022), (.172*s, .205), (.183*s, .115), (.166*s, .03), (.11*s, 0)]
        rows.append([(x, y, max(0, z if s > .9 else .15+(z-.15)*(.75+.25*s))) for y, z in side] + [(x, -y, max(0, z if s > .9 else .15+(z-.15)*(.75+.25*s))) for y, z in reversed(side)])
    n = len(rows[0])
    for i in range(len(rows)-1):
        for j in range(n-1):
            k = min(j, n-2-j); m = ['BagOlive', 'BagOlive', 'BagDark', 'BagDark', 'BagDarkB', 'BagDarkB'][k]
            if k < 2 and i % 3 == 1: m = 'BagOliveB'
            p.mesh([rows[i][j], rows[i+1][j], rows[i+1][j+1], rows[i][j+1]], [(0, 1, 2, 3)], m)
    for r, o in ((rows[0], 1), (rows[-1], -1)): p.mesh(r, [tuple(range(n))[::o]], 'BagDark')
    # wnetrze i zamek
    for i in range(3, 8):
        for e in (0, n-1):
            a, b = rows[i][e], rows[i+1][e]; q = 1 if e == 0 else -1
            p.mesh([a, b, (b[0]*.92, b[1]*.9, .17), (a[0]*.92, a[1]*.9, .17)], [(0, 1, 2, 3)[::q]], 'BagLining')
            p.beam((a[0], a[1], a[2]+.003), (b[0], b[1], b[2]+.003), .02, .016, 'BagStrap')
            for t in range(4): u = (t+.5)/4; p.box((a[0]+(b[0]-a[0])*u, a[1]+(b[1]-a[1])*u-q*.009, a[2]+(b[2]-a[2])*u+.007), (.011, .012, .011), 'Metal')
    p.box((0, 0, .17), (.46, .2, .01), 'BagLining')
    p.box((.262, 0, .312), (.05, .016, .008), 'Metal', (0, 12, 0))
    # pasy, uchwyty, boki
    for s in (-1, 1):
        for x in (-.13, .13):
            pts = [(x, s*.112, .0), (x, s*.176, .03), (x, s*.196, .115), (x, s*.184, .21), (x, s*.15, .272)]
            for a, b in zip(pts, pts[1:]): p.beam(a, b, .036, .01, 'BagStrap')
        o = .206 if s < 0 else .2; pts = [(-.13, s*.186, .21), (-.115, s*(o+.02), .13), (-.06, s*(o+.03), .085), (.06, s*(o+.03), .085), (.115, s*(o+.02), .13), (.13, s*.186, .21)]
        for a, b in zip(pts, pts[1:]): p.beam(a, b, .014, .026, 'BagStrap')
        p.beam((-.045, s*(o+.03), .085), (.045, s*(o+.03), .085), .026, .036, 'BagDarkB')
    for s in (-1, 1):
        p.box((s*.388, 0, .235), (.012, .06, .02), 'Metal'); pts = [(s*.39, 0, .235), (s*.425, -.02, .16), (s*.42, -.05, .05), (s*.4, -.1, .012)]
        for a, b in zip(pts, pts[1:]): p.beam(a, b, .032, .01, 'BagStrap')
    for x, z, r, w in ((-.27, .245, 12, .05), (.25, .15, -20, .045), (-.3, .07, -8, .04), (.3, .235, 25, .04)):
        d = .1835 if z < .2 else .163; p.box((x, -d, z), (w, .008, w*.7), 'BagPatch', (24 if z > .2 else 0, r, 0))
def put(p, f, c, rot=(0, 0, 0)):   # rzecz zrobiona przy zerze, wstawiona w torbe
    k = len(p.v); f(); p.v[k:] = [(a+c[0], b+c[1], d+c[2]) for a, b, d in p.v[k:]]; tilt(p, k, c, rot)
def can(p, m):
    p.cyl((0, 0, .06), .05, .12, 'Metal', 10); p.cyl((0, 0, .058), .0525, .082, m, 10); p.cyl((0, 0, .121), .04, .004, 'Chrome', 10); p.cyl((0, 0, .062), .0535, .022, 'Paper', 10)
def food(p):
    for i, (x, y, z, m) in enumerate(((-.165, -.02, .245, 'BarnC'), (-.07, -.058, .25, 'Leaf'), (.045, -.06, .24, 'BarnC'), (.15, -.03, .25, 'Amber'), (-.1, .05, .26, 'Amber'), (.01, .05, .272, 'BarnC'), (.11, .06, .258, 'Leaf'))): put(p, lambda: can(p, m), (x, y, z), (U(-9, 9), U(-9, 9), 0))
def jerry(p, w, h, d, m, m2):
    bev(p, (0, 0, h/2), (w, d, h), m, b=.022)
    for s in (-1, 1):
        for a in (-1, 1): p.beam((-w*.32, s*(d/2+.001), h*(.64-a*.2)), (w*.32, s*(d/2+.001), h*(.64+a*.2)), .012, .026, m2)
    for x in (-w*.3, w*.12): p.box((x, 0, h+.018), (.022, d*.5, .04), m2)
    p.box((-w*.09, 0, h+.042), (w*.52, d*.36, .022), m2); p.cyl((w*.36, 0, h+.012), .026, .045, m2, 8, rot=(0, 28, 0)); p.cyl((w*.42, 0, h+.036), .032, .024, 'Iron', 8, rot=(0, 28, 0))
def fuel(p):
    put(p, lambda: jerry(p, .24, .3, .13, 'BarnC', 'BarnB'), (-.075, .0, .18), (4, -9, 3)); put(p, lambda: jerry(p, .15, .22, .105, 'Amber', 'HayB'), (.135, -.005, .185), (-5, 12, -8))
def plank(p, l, w, t, m): p.box((0, 0, 0), (l, w, t), m); [p.box((s*l/2, 0, 0), (.004, w*.9, t*.8), 'WoodNewB') for s in (-1, 1)]; [p.box((s*l*.42, q*w*.25, t/2), (.012, .012, .004), 'Iron') for s in (-1, 1) for q in (-1, 1)]
def wood(p):
    for x, y, z, l, a, r, m in ((.1, -.055, .36, .62, -31, 4, 'WoodNew'), (.12, .0, .4, .7, -36, -3, 'WoodA'), (.07, .055, .37, .6, -28, 3, 'WoodC'), (-.02, -.02, .375, .42, -24, -8, 'WoodGray'), (-.09, .05, .36, .5, 24, 6, 'WoodB')):
        put(p, lambda: plank(p, l, .085, .03, m), (x, y, z), (U(-14, 14), a, r))
def gear(p, r, t, m):
    p.cyl((0, 0, 0), r*.78, t, m, 12); p.cyl((0, 0, 0), r*.32, t+.004, 'Iron', 8)
    for i in range(8): a = i*math.pi/4; p.box((r*.86*math.cos(a), r*.86*math.sin(a), 0), (r*.34, r*.3, t), m, (0, 0, math.degrees(a)))
def bolt(p): p.cyl((0, 0, 0), .014, .13, 'Metal', 7); p.cyl((0, 0, .07), .028, .022, 'Metal', 6)
def scrap(p):
    put(p, lambda: gear(p, .1, .03, 'Rust'), (-.055, -.05, .355), (72, 8, 0)); put(p, lambda: gear(p, .06, .025, 'Metal'), (.17, -.045, .33), (60, 0, -20))
    put(p, lambda: p.box((0, 0, 0), (.2, .01, .25), 'Metal'), (-.13, .05, .36), (-10, -16, 6)); put(p, lambda: p.box((0, 0, 0), (.17, .01, .22), 'RustB'), (.05, .06, .37), (-14, 14, -8)); put(p, lambda: p.box((0, 0, 0), (.12, .008, .18), 'BlueB'), (.135, .03, .35), (8, 30, 12))
    for a, b, r, m in (((-.02, .02, .2), (.12, .05, .52), .022, 'Metal'), ((.02, -.01, .2), (-.19, .0, .46), .016, 'Rust')):
        d = Vector(b)-Vector(a); e = d.to_track_quat('Z', 'Y').to_euler(); q = tuple(math.degrees(v) for v in e); c = (Vector(a)+Vector(b))/2; p.cyl(c, r, d.length, m, 8, rot=q); p.cyl(Vector(b), r*.7, .006, 'BagLining', 8, rot=q)
    put(p, lambda: bolt(p), (.065, -.07, .33), (30, 50, 0)); put(p, lambda: bolt(p), (-.17, -.06, .32), (-20, -60, 0))
def cross(p, y, z, s, m): p.box((0, y, z), (s, .004, s*.34), m); p.box((0, y, z), (s*.34, .0045, s), m)
def kit(p): bev(p, (0, 0, .11), (.25, .12, .22), 'Paper', b=.016); p.box((0, 0, .075), (.254, .124, .008), 'Metal'); cross(p, -.0615, .145, .1, 'BarnC'); cross(p, .0615, .145, .1, 'BarnC'); [p.box((s*.045, 0, .235), (.016, .03, .03), 'Iron') for s in (-1, 1)]; p.box((0, 0, .255), (.106, .034, .016), 'Iron')
def roll(p): p.cyl((0, 0, .04), .042, .08, 'Gauze', 10); p.cyl((0, 0, .081), .026, .004, 'PaperB', 9); p.cyl((0, 0, .083), .01, .004, 'Iron', 7); p.box((.036, -.024, .04), (.03, .006, .078), 'Gauze', (0, 0, 30))
def pills(p, m='Amber'): p.cyl((0, 0, .05), .033, .1, m, 9); p.cyl((0, 0, .112), .036, .028, 'Paper', 9); p.cyl((0, 0, .05), .0345, .05, 'Paper', 9)
def medicine(p):
    put(p, lambda: kit(p), (-.055, .015, .235), (4, -8, 4)); put(p, lambda: roll(p), (.105, -.045, .26), (12, 6, 0)); put(p, lambda: roll(p), (.175, .02, .25), (0, 16, 40)); put(p, lambda: pills(p), (.1, .05, .27), (-8, 4, 0)); put(p, lambda: pills(p, 'Blue'), (-.205, -.005, .25), (0, -10, 0))
def round_(p, s=1.): p.cyl((0, 0, .035*s), .011*s, .07*s, 'Brass', 7); p.cyl((0, 0, .083*s), .0105*s, .028*s, 'Rust', 7, .003*s); p.cyl((0, 0, .002*s), .013*s, .005*s, 'Brass', 7)
def abox(p, w, d, h, t, m, s=.6):   # pudelko naboi
    p.box((0, 0, h/2), (w, d, h), 'Cardboard'); p.box((0, 0, h*.82), (w+.004, d+.004, h*.36), 'CardboardB'); p.box((0, 0, h*.38), (w+.003, d+.003, h*.34), m); q = On(p, (0, -d/2-.002, h*.38), '-y'); q.text(t, 0, 0, .001, h*.36*s/.6, 'Paper'); q = On(p, (0, d/2+.002, h*.38), '+y'); q.text(t, 0, 0, .001, h*.36*s/.6, 'Paper')
def tinbox(p):   # wojskowa skrzynka
    bev(p, (0, 0, .1), (.24, .11, .2), 'AmmoGreen', b=.008); p.box((0, 0, .195), (.252, .122, .03), 'BinGreenB'); p.box((0, 0, .228), (.12, .02, .012), 'Iron'); [p.box((s*.055, 0, .218), (.012, .02, .02), 'Iron') for s in (-1, 1)]; p.box((.128, 0, .16), (.01, .04, .08), 'Iron'); q = On(p, (0, -.056, .1), '-y'); q.text('AMMO', 0, 0, .001, .065, 'HayB')
def ammo(p):
    put(p, lambda: tinbox(p), (-.07, .035, .215), (5, -7, 3)); put(p, lambda: abox(p, .15, .1, .09, '9MM', 'BarnC'), (.13, .02, .27), (0, 10, -12)); put(p, lambda: abox(p, .13, .085, .08, '5.56', 'Blue'), (.115, .025, .36), (3, 8, 10))
    for x, y, a, b in ((-.17, -.06, 20, -20), (-.12, -.07, 30, 5), (-.07, -.08, 14, 16), (-.02, -.075, 35, -10), (.03, -.08, 22, 24), (.085, -.075, 28, 0), (.14, -.055, 10, 25)): put(p, lambda: round_(p, 1.5), (x, y, .27), (a, b, 0))
BAGS = dict(Food=food, Fuel=fuel, Wood=wood, Scrap=scrap, Medicine=medicine, Ammo=ammo)
# ---------- male rzeczy
def d_planks(p):
    for x, y, z, l, r, m in ((0, -.1, .016, .95, 2, 'WoodA'), (.03, .0, .016, .9, -1, 'WoodNew'), (-.02, .1, .016, .98, -3, 'WoodC'), (.01, -.05, .048, .92, -4, 'WoodGray'), (-.03, .055, .048, .88, 3, 'WoodB')): put(p, lambda: plank(p, l, .095, .03, m), (x, y, z), (0, 0, r))
    for x in (-.25, .27): p.box((x, 0, .068), (.022, .22, .008), 'HayB'); [p.beam((x, s*.11, .068), (x, s*.158, .005), .022, .008, 'HayB') for s in (-1, 1)]
def d_scrap(p):
    put(p, lambda: p.box((0, 0, 0), (.3, .22, .01), 'RustB'), (0, 0, .012), (0, 3, 14)); put(p, lambda: p.box((0, 0, 0), (.24, .17, .01), 'Metal'), (-.03, .03, .035), (4, -6, -22)); put(p, lambda: gear(p, .085, .028, 'Rust'), (.05, -.03, .062), (8, 12, 10)); put(p, lambda: gear(p, .05, .024, 'Metal'), (-.1, -.06, .058), (0, -14, 0))
    p.cyl((-.02, .08, .07), .02, .36, 'Metal', 8, rot=(0, 86, 12)); put(p, lambda: bolt(p), (.1, .09, .075), (90, 0, 50)); put(p, lambda: bolt(p), (-.02, -.12, .04), (90, 0, -65)); put(p, lambda: p.box((0, 0, 0), (.13, .1, .008), 'BlueB'), (-.09, .06, .098), (10, 8, 30))
def d_ammo(t, m, w, h, s, ts=.6):
    def f(p):
        put(p, lambda: abox(p, w, w*.68, h, t, m, ts), (0, 0, 0), (0, 0, 0))
        for x, y, a in ((w*.75, -.02, 20), (w*.68, -.075, 75), (-w*.72, -.05, 130)): put(p, lambda: round_(p, s), (x, y, .013*s), (90, 0, a))
    return f
DROPS = dict(Planks=d_planks, Scrap=d_scrap, Ammo9=d_ammo('9MM', 'BarnC', .2, .11, .7), Ammo556=d_ammo('5.56', 'Blue', .22, .12, 1.), Ammo762=d_ammo('7.62', 'BinGreen', .24, .13, 1.15), Ammo50=d_ammo('.50', 'Amber', .28, .16, 1.8))
objs = {}
for n, f in BAGS.items(): p = P('RB_Bag'+n); bag(p); f(p); objs['Bag'+n] = p.obj()
for n, f in DROPS.items(): p = P('RB_Drop'+n); f(p); objs['Drop'+n] = p.obj()
for n, o in objs.items(): export('RB_'+n, [o]); print('tr', n, sum(len(q.vertices)-2 for q in o.data.polygons), [round(v, 2) for v in o.dimensions])
A = sys.argv[sys.argv.index('--')+1:]
# ---------- kolorowe ikonki z modeli, z ciemnym obrysem
if len(A) > 1:
    objs = {n: bpy.data.objects.get('RB_'+n) or o for n, o in objs.items()}; sc = bpy.context.scene; w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.8, .87, 1, 1); w.node_tree.nodes['Background'].inputs[1].default_value = .8
    l = bpy.data.lights.new('s', 'SUN'); l.energy = 2.9; l.color = (1, .93, .8); lo = bpy.data.objects.new('s', l); lo.rotation_euler = (.75, .25, -.5); sc.collection.objects.link(lo)
    c = bpy.data.cameras.new('c'); c.type = 'ORTHO'; co = bpy.data.objects.new('c', c); d = Vector((0, -2, 1.25)); co.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); sc.collection.objects.link(co); sc.camera = co
    sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
    sc.view_settings.view_transform = 'Standard'; sc.render.film_transparent = True; sc.render.resolution_x = sc.render.resolution_y = 1024; sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGBA'
    k = bpy.data.materials.new('obrys'); k.use_nodes = True; k.use_backface_culling = True; nt = k.node_tree; nt.nodes.clear(); e = nt.nodes.new('ShaderNodeEmission'); e.inputs[0].default_value = (.008, .009, .011, 1); q = nt.nodes.new('ShaderNodeOutputMaterial'); nt.links.new(e.outputs[0], q.inputs[0])
    for o in bpy.data.objects:
        if o.type == 'MESH': o.hide_render = True
    for n in ('BagFuel', 'BagWood', 'BagScrap', 'BagMedicine', 'BagAmmo', 'BagFood'):
        o = objs[n]; o.hide_render = False; me = o.data.copy(); h = bpy.data.objects.new('h', me); sc.collection.objects.link(h); h.matrix_world = o.matrix_world; me.materials.clear(); me.materials.append(k)
        bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0004); [setattr(f, 'material_index', 0) for f in bm.faces]; bm.normal_update()
        for v in bm.verts: v.co += v.normal*.0045
        bmesh.ops.reverse_faces(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
        bb = [o.matrix_world @ Vector(v) for v in o.bound_box]; R = co.rotation_euler.to_matrix(); u = [R.transposed() @ v for v in bb]; lo_ = [min(v[i] for v in u) for i in (0, 1)]; hi = [max(v[i] for v in u) for i in (0, 1)]
        c.ortho_scale = max(hi[0]-lo_[0], hi[1]-lo_[1])*1.05; co.location = R @ Vector(((lo_[0]+hi[0])/2, (lo_[1]+hi[1])/2, 5)); sc.render.filepath = os.path.join(A[1], 'bag_'+n[3:].lower()+'.png'); bpy.ops.render.render(write_still=True); o.hide_render = True; bpy.data.objects.remove(h)
# ---------- biale ikonki: worek jak przy jedzeniu, ze znakiem surowca
if len(A) > 2:
    import numpy as np
    def load(n): i = bpy.data.images.load(os.path.join(A[2], n)); a = np.empty(256*256*4, dtype=np.float32); i.pixels.foreach_get(a); return a.reshape(256, 256, 4)[::-1, :, 3]
    sack = load('Item_FoodBag.png').copy(); sack[118:220, 88:168] = 1
    for n, r in dict(Fuel='Res_Fuel', Wood='Res_Wood', Scrap='Res_Scrap', Medicine='Res_Medicine', Ammo='Res_Ammo').items():
        z = 116; a = load(r+'.png'); g = np.linspace(0, 255, z*4); yi = np.clip(np.round(g).astype(int), 0, 255); b = a[yi][:, yi].reshape(z, 4, z, 4).mean((1, 3)); s = sack.copy(); y, x = 165-z//2, 128-z//2; s[y:y+z, x:x+z] *= 1-b
        out = np.ones((256, 256, 4), dtype=np.float32); out[..., 3] = s; im = bpy.data.images.new(n, 256, 256, alpha=True); im.alpha_mode = 'STRAIGHT'; im.pixels.foreach_set(out[::-1].ravel()); im.filepath_raw = os.path.join(A[2], 'Item_'+n+'Bag.png'); im.file_format = 'PNG'; im.save()
print('DONE')
