# Auto-przyneta z otwieranymi drzwiami i bagaznikiem, akumulator, kable i kamien.
# Uruchomienie: blender -b -P horn_car.py -- <folder na fbx> [ikonka kolorowa.png] [ikonka biala.png]
import os, sys
_h3 = os.path.dirname(os.path.abspath(__file__)); _s3 = open(os.path.join(_h3, 'store_details.py'), encoding='utf-8').read(); __file__ = os.path.join(_h3, 'store_details.py')
exec(_s3[:_s3.index('# ---------- towar')])
random.seed(31)
A, B = 'Blue', 'BlueB'      # lakier
def loft(p, sec, m, x0=None):   # (y, z0, z1, pol szerokosci dol, gora)
    vs = []
    for y, z0, z1, w0, w1 in sec: vs += [(-w0, y, z0), (w0, y, z0), (w1, y, z1), (-w1, y, z1)]
    n = len(sec); fs = [(0, 1, 2, 3), tuple(4*(n-1)+i for i in (3, 2, 1, 0))]
    for i in range(n-1):
        for k in range(4): a = 4*i+k; b_ = 4*i+(k+1) % 4; fs.append((a, a+4, b_+4, b_))
    p.mesh(vs, fs, m)
def side(p, s, y0, y1, z0, z1, m, t=.05, w0=.87, w1=.83):   # blacha boku, z0..z1 z lekkim pochyleniem
    W = lambda z: w0+(w1-w0)*(z-.22)/.75
    vs = [(s*(W(z)-q), y, z) for y in (y0, y1) for z in (z0, z1) for q in (0, t)]
    p.mesh(vs, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)][::1], m); p.mesh(vs, [f[::-1] for f in [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]], m)
DY0, DY1 = -.8, .42          # drzwi kierowcy: +x (w Unity lewa strona)
T0, T1 = 1.52, 2.34          # otwor bagaznika
def body(p):
    loft(p, [(-2.1, .34, .72, .76, .74), (-1.95, .25, .84, .84, .8), (-.95, .22, .95, .87, .83), (-.8, .22, .97, .87, .83)], A)
    p.ab(-.85, .85, -.8, 2.3, .22, .3, 'Iron')                                        # podloga
    p.ab(-.8, .8, -.8, 1.2, .3, .315, 'RugB'); side(p, -1, -.8, 2.3, .24, .97, A); side(p, 1, DY1, 2.3, .24, .97, A)
    p.ab(.78, .87, DY0, DY1, .22, .33, B)                                             # prog
    p.ab(-.8, .8, 1.2, 1.26, .3, .97, 'Iron'); p.ab(-.8, .8, 1.26, T0, .93, .97, A)   # sciana za siedzeniem, polka
    p.ab(-.845, .845, 2.24, 2.34, .24, .7, A); p.ab(-.76, .76, 1.26, 2.24, .3, .33, 'Cloth')
    for s in (-1, 1): p.ab(s*.72 if s < 0 else .72, s*.8 if s < 0 else .8, 1.3, 2.24, .33, .62, 'Iron') if s > 0 else p.ab(-.8, -.72, 1.3, 2.24, .33, .62, 'Iron')
    # dach, slupki, szyby
    p.box((0, .36, 1.43), (1.28, 1.42, .05), A); S = [(-.83, .95), (-.34, 1.42), (1.05, 1.42), (1.5, .96)]
    for s in (-1, 1):
        for (y0, z0), (y1, z1) in ((S[0], S[1]), (S[3], S[2])): p.beam((s*.8, y0, z0), (s*.63, y1, z1), .07, .07, B)
        p.beam((s*.81, .47, .95), (s*.64, .44, 1.42), .06, .1, B)
        for y in (-1.32, 1.42):
            p.cyl((s*.8, y, .29), .3, .2, 'Tire', 12, rot=(0, 90, 0)); p.cyl((s*.905, y, .29), .16, .02, 'Metal', 9, rot=(0, 90, 0)); p.cyl((s*.918, y, .29), .05, .02, 'Iron', 7, rot=(0, 90, 0))
            for i in range(9):
                a = math.pi*i/8
                if .29+.355*math.sin(a) > .24: p.box((s*.878, y+.355*math.cos(a), .29+.355*math.sin(a)), (.05, .14, .035), B, (math.degrees(a)+90, 0, 0))
        p.box((s*.58, -2.128, .62), (.29, .012, .18), 'Chrome'); p.box((s*.58, -2.137, .62), (.24, .01, .13), 'Paper'); p.box((s*.74, -2.09, .62), (.05, .06, .13), 'Amber'); p.box((s*.64, 2.35, .56), (.24, .03, .15), 'BarnC')
        p.box((s*.5, -1.5, .915), (.3, .26, .012), 'Rust', (5, 0, 25*s)); p.box((s*.36, .02, 0), (.01, .01, .01), 'Iron')
    p.box((-.872, .06, .62), (.02, .02, .55), 'Iron'); p.box((-.872, .5, .62), (.02, .02, .55), 'Iron'); p.box((-.88, .3, .8), (.02, .14, .03), 'Metal'); p.box((.872, 1.0, .62), (.012, .3, .2), 'RustB'); p.box((-.872, -.4, .4), (.012, .7, .2), 'RustB')
    p.box((0, -2.13, .44), (1.62, .1, .14), 'Metal'); p.box((0, 2.38, .42), (1.72, .1, .14), 'Metal'); p.box((0, -2.1, .62), (.8, .05, .16), 'Iron'); [p.box((0, -2.128, .565+i*.028), (.78, .012, .01), 'Chrome') for i in range(5)]
    p.box((0, -2.187, .44), (.44, .012, .11), 'Paper'); On(p, (0, -2.194, .44), '-y').text('HN 040', 0, 0, .002, .1, 'Iron'); p.box((0, 2.436, .42), (.44, .012, .11), 'Paper'); On(p, (0, 2.443, .42), '+y').text('HN 040', 0, 0, .002, .1, 'Iron')
    p.box((0, -1.42, .955), (1.46, .96, .025), B, (5, 0, 0)); p.cyl((.5, 2.4, .27), .035, .2, 'Rust', 8, rot=(90, 0, 0))
    for g in ([(-.76, -.8, .97), (-.62, -.38, 1.38), (-.2, -.36, 1.4), (-.42, -.65, 1.12)], [(.76, -.8, .97), (.3, -.82, .97), (.55, -.6, 1.15), (.66, -.42, 1.34)]): p.mesh(g, [(0, 1, 2, 3)], 'Glass'); p.mesh(g, [(3, 2, 1, 0)], 'Glass')
    # wnetrze
    bev(p, (0, -.68, .93), (1.5, .3, .22), 'Iron', b=.04); p.box((0, -.52, .88), (1.46, .06, .2), 'Tire', (-14, 0, 0)); p.box((.36, -.6, 1.06), (.42, .16, .06), 'Tire', (-10, 0, 0))
    for x, r in ((.28, .055), (.43, .055)): p.cyl((x, -.512, .985), r, .012, 'Paper', 12, rot=(72, 0, 0)); p.box((x+.01, -.503, .995), (.008, .006, .05), 'BarnC', (-18, 0, 40))
    p.box((-.05, -.485, .9), (.2, .012, .07), 'Screen', (-14, 0, 0)); p.box((-.5, -.482, .88), (.4, .012, .13), 'PlasticB', (-14, 0, 0)); p.box((-.5, -.474, .92), (.1, .012, .02), 'Iron', (-14, 0, 0))
    p.beam((.36, -.62, .92), (.36, -.33, .985), .06, .06, 'Tire')
    for x in (-.36, .36): bev(p, (x, .12, .44), (.52, .52, .18), 'WoodDark', b=.04); q = len(p.v); bev(p, (x, .42, .82), (.5, .13, .66), 'WoodDark', b=.04); bev(p, (x, .43, 1.2), (.26, .09, .14), 'Rug', b=.03); tilt(p, q, (x, .4, .5), (-10, 0, 0)); p.box((x, .1, .533), (.3, .36, .008), 'Rug')
    bev(p, (0, .95, .43), (1.4, .46, .2), 'WoodDark', b=.04); q = len(p.v); bev(p, (0, 1.15, .75), (1.4, .1, .5), 'WoodDark', b=.04)
    p.beam((0, -.12, .32), (0, -.2, .62), .025, .025, 'Iron'); p.cyl((0, -.205, .64), .03, .05, 'Tire', 8); [p.box((x, -.6, .42), (.07, .02, .1), 'Tire', (30, 0, 0)) for x in (.25, .4)]
    for i in range(7): p.box((U(-.6, .6), U(-.45, .8), .325), (U(.06, .14), U(.06, .16), .006), ['Paper', 'PaperB', 'Cardboard'], (0, 0, U(0, 180)))
    # bagaznik: kolo zapasowe, lewarek, szmata
    p.cyl((-.42, 1.8, .4), .27, .13, 'Tire', 12); p.cyl((-.42, 1.8, .47), .14, .015, 'Metal', 9); p.beam((-.06, 1.42, .35), (.3, 1.36, .35), .03, .03, 'Rust'); p.beam((.3, 1.36, .35), (.36, 1.47, .35), .03, .03, 'Rust'); bev(p, (.56, 1.5, .36), (.22, .18, .05), 'Rug', (0, 0, 20))
def door(p):   # zawias przy przednim slupku
    side(p, 1, DY0+.01, DY1-.01, .33, .97, A); p.box((.795, -.2, .62), (.03, 1.05, .52), 'WoodDark'); p.box((.775, -.12, .7), (.05, .42, .05), 'Tire'); p.box((.872, .3, .82), (.03, .14, .03), 'Metal'); p.box((.87, -.2, .45), (.012, .7, .1), 'RustB')
    p.beam((.81, DY0+.03, .97), (.66, -.36, 1.4), .03, .03, B); p.beam((.66, -.36, 1.4), (.65, .38, 1.4), .03, .03, B); p.beam((.65, .38, 1.4), (.81, DY1-.03, .97), .03, .03, B)
    bev(p, (.94, -.66, 1.02), (.16, .09, .11), B, b=.02); p.box((.94, -.612, 1.02), (.13, .006, .08), 'Chrome'); g = [(.8, .3, .98), (.8, -.1, .98), (.74, .1, 1.14), (.7, .32, 1.26)]; p.mesh(g, [(0, 1, 2, 3)], 'Glass'); p.mesh(g, [(3, 2, 1, 0)], 'Glass')
def trunk(p):  # klapa z tylnym pasem, zawias przy szybie
    p.box((0, (T0+T1)/2, .972), (1.63, T1-T0, .03), A, (-2, 0, 0)); p.box((0, T1+.005, .832), (1.66, .03, .27), A); p.box((0, T1+.025, .8), (.24, .02, .03), 'Chrome'); p.box((.3, 1.9, .982), (.4, .3, .01), 'Rust', (-2, 0, 20)); p.box((0, 1.9, .945), (1.3, .6, .02), 'Iron', (-2, 0, 0))
def wheel(p):  # srodek w (0,0,0), os kierownicy = y
    for i in range(16): a, b = 2*math.pi*i/16, 2*math.pi*(i+1)/16; p.beam((.18*math.cos(a), 0, .18*math.sin(a)), (.18*math.cos(b), 0, .18*math.sin(b)), .028, .028, 'Tire')
    p.beam((-.17, 0, 0), (.17, 0, 0), .025, .04, 'Tire'); p.beam((0, 0, 0), (0, 0, -.17), .04, .025, 'Tire'); p.cyl((0, .012, 0), .07, .045, 'Iron', 12, rot=(90, 0, 0)); p.cyl((0, .038, 0), .045, .012, 'BarnC', 10, rot=(90, 0, 0))
def battery(p):
    bev(p, (0, 0, .11), (.34, .2, .22), 'Tire', b=.012); bev(p, (0, 0, .235), (.35, .21, .035), 'Iron', b=.01); p.box((0, -.103, .11), (.24, .006, .11), 'Amber'); On(p, (0, -.107, .11), '-y').text('12 V', 0, 0, .002, .08, 'Iron')
    for x, m in ((-.12, 'BarnC'), (.12, 'Blue')): p.cyl((x, .04, .27), .02, .045, 'Chrome', 8); p.box((x, -.04, .256), (.06, .05, .006), m)
def wire(p, pts, m, r=.011):
    for a, b in zip(pts, pts[1:]): p.beam(a, b, r*2, r*2, m)
def clamp(p, c, m, r=0): k = len(p.v); p.box(c, (.05, .085, .03), m); p.box((c[0], c[1]+.05, c[2]), (.03, .03, .02), 'Metal'); tilt(p, k, c, (0, 0, r))
def cable_on(p): clamp(p, (.12, .04, .275), 'Iron'); wire(p, [(.12, -.0, .28), (.17, -.06, .3), (.24, -.06, .2), (.25, .0, .03), (.24, .15, .01)], 'Iron'); clamp(p, (-.12, .04, .275), 'BarnC'); wire(p, [(-.12, 0, .28), (-.2, -.07, .29), (-.25, -.05, .1), (-.24, .15, .01)], 'BarnC')
def cable_off(p): clamp(p, (.12, .04, .275), 'Iron'); wire(p, [(.12, -.0, .28), (.17, -.06, .3), (.24, -.06, .2), (.25, .0, .03), (.24, .15, .01)], 'Iron'); clamp(p, (-.16, -.24, .02), 'BarnC', 35); wire(p, [(-.19, -.2, .02), (-.27, -.12, .015), (-.3, .0, .012), (-.24, .15, .01)], 'BarnC')
def stone(p, r=.1):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r); random.seed(9)
    for v in bm.verts: v.co = Vector((v.co.x*1.25, v.co.y*.95, v.co.z*.8))*U(.86, 1.1)
    bmesh.ops.convex_hull(bm, input=bm.verts); bmesh.ops.dissolve_limit(bm, angle_limit=.3, verts=bm.verts, edges=bm.edges); bm.normal_update(); bm.verts.index_update(); lo = min(v.co.z for v in bm.verts)
    for f in bm.faces: p.mesh([v.co-Vector((0, 0, lo)) for v in f.verts], [tuple(range(len(f.verts)))], 'Stone' if f.normal.z > .1 or f.index % 3 else 'StoneB')
    bm.free()
for n, f in dict(Body=body, Door=door, Trunk=trunk, Wheel=wheel, Battery=battery, CableOn=cable_on, CableOff=cable_off).items(): p = P('HC_'+n); f(p); export('HC_'+n, [p.obj()])
p = P('AS_Stone'); stone(p); so_ = p.obj(); export('AS_Stone', [so_])
ARG = sys.argv[sys.argv.index('--')+1:]
if len(ARG) > 2:
    import numpy as np
    for o in bpy.data.objects: o.hide_render = o is not so_
    sc = bpy.context.scene; w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.8, .87, 1, 1); w.node_tree.nodes['Background'].inputs[1].default_value = .8
    l = bpy.data.lights.new('s', 'SUN'); l.energy = 2.9; l.color = (1, .93, .8); lo = bpy.data.objects.new('s', l); lo.rotation_euler = (.75, .25, -.5); sc.collection.objects.link(lo)
    c = bpy.data.cameras.new('c'); c.type = 'ORTHO'; c.ortho_scale = .3; co = bpy.data.objects.new('c', c); d = Vector((0, -2, 1.25)); co.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); co.location = Vector((0, 0, .08))+d; sc.collection.objects.link(co); sc.camera = co
    sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
    sc.view_settings.view_transform = 'Standard'; sc.render.film_transparent = True; sc.render.resolution_x = sc.render.resolution_y = 512; sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGBA'; sc.render.filepath = ARG[1]; bpy.ops.render.render(write_still=True)
    # biala: ten sam ksztalt, krawedzie scianek jako szczeliny
    i = bpy.data.images.load(ARG[1]); i.colorspace_settings.name = 'Non-Color'; q = np.empty(512*512*4, dtype=np.float32); i.pixels.foreach_get(q); q = q.reshape(512, 512, 4); g = q[..., :3].mean(-1)*q[..., 3]
    e = np.zeros((512, 512), dtype=np.float32); s = 3; e[s:-s, s:-s] = np.maximum(abs(g[2*s:, s:-s]-g[:-2*s, s:-s]), abs(g[s:-s, 2*s:]-g[s:-s, :-2*s])); a = (q[..., 3] > .5)*(e < .035); o = np.ones((256, 256, 4), dtype=np.float32); o[..., 3] = a.astype(np.float32).reshape(256, 2, 256, 2).mean((1, 3))
    im = bpy.data.images.new('w', 256, 256, alpha=True); im.alpha_mode = 'STRAIGHT'; im.pixels.foreach_set(o.ravel()); im.filepath_raw = ARG[2]; im.file_format = 'PNG'; im.save()
print('DONE')
