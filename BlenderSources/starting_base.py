# Modele sceny StartingBase. Uruchomienie: blender -b -P starting_base.py -- <folder na fbx>
import bpy, math, random, sys, os
from mathutils import Vector, Euler, noise
OUT = sys.argv[sys.argv.index('--') + 1]
HERE = os.path.dirname(os.path.abspath(__file__))
random.seed(11)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.scene.unit_settings.system = 'METRIC'

PAL = dict(WoodA='8A6747', WoodB='7A5A3D', WoodC='9A7753', WoodDark='4E3A29', WoodGray='85796A', WoodGrayB='736859',
  WoodNew='C49A64', WoodNewB='B58A55', SidingA='D9D0B8', SidingB='CBC1A7', SidingC='BDB396', Plaster='C9BE9F', PlasterOld='A89C80',
  RoofA='8C4A38', RoofB='7A3F31', RoofC='9B5743', BarnA='8E3B2E', BarnB='7D3328', BarnC='9C4A3A', TrimWhite='E3DDCC',
  Stone='8D8A84', StoneB='7B7873', Brick='A35A45', BrickB='8F4C3A', WhiteWash='D5D0C3', Metal='6E7378', Rust='8A5236', RustB='A0623E',
  Hay='D9B454', HayB='C79F42', Soil='5B4330', Dirt='8B6E4E', DirtB='7E6345', Grass='7C9A4A', GrassB='6F8E43', GrassC='86A353',
  Forest='5B7539', ForestB='526B34', Cloth='8C8F7A', ClothB='6D7A86', Mattress='C4BBA6', Glass='A9C6CC', Leaf='5F8A3A', Paper='E4D9B8', PaperB='F0EAD6', Iron='3B3C3F')
MATS = {}
def mat(n):
    if n not in MATS:
        m = bpy.data.materials.new('SB_' + n); h = PAL[n]
        c = [int(h[i:i+2], 16) / 255 for i in (0, 2, 4)]
        lin = [x / 12.92 if x <= .04045 else ((x + .055) / 1.055) ** 2.4 for x in c]
        m.diffuse_color = (*lin, 1); m.use_nodes = True
        b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (*lin, 1); b.inputs['Roughness'].default_value = .9
        MATS[n] = m
    return MATS[n]
def pick(m): return random.choice(m) if isinstance(m, (list, tuple)) else m
OLD = ['WoodA', 'WoodB', 'WoodC']; GRAY = ['WoodGray', 'WoodGrayB', 'WoodB']; SID = ['SidingA', 'SidingB', 'SidingC']
ROOF = ['RoofA', 'RoofB', 'RoofC']; BARN = ['BarnA', 'BarnB', 'BarnC']; NEW = ['WoodNew', 'WoodNewB']

class P:
    """Zbiera bryly w jeden obiekt."""
    def __init__(s, name): s.n = name; s.v = []; s.f = []; s.m = []; s.mats = []
    def mesh(s, verts, faces, m):
        m = pick(m)
        if m not in s.mats: s.mats.append(m)
        k = len(s.v); s.v += [tuple(v) for v in verts]
        for f in faces: s.f.append([k + i for i in f]); s.m.append(s.mats.index(m))
    def box(s, c, d, m, rot=(0, 0, 0)):
        R = Euler([math.radians(a) for a in rot]).to_matrix(); c = Vector(c)
        vs = [c + R @ Vector((x * d[0] / 2, y * d[1] / 2, z * d[2] / 2)) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
        s.mesh(vs, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], m)
    def ab(s, x0, x1, y0, y1, z0, z1, m): s.box(((x0+x1)/2, (y0+y1)/2, (z0+z1)/2), (x1-x0, y1-y0, z1-z0), m)
    def cyl(s, c, r, h, m, n=8, r2=None, rot=(0, 0, 0), cap=None):
        r2 = r if r2 is None else r2; R = Euler([math.radians(a) for a in rot]).to_matrix(); c = Vector(c); vs = []
        for z, q in ((-h/2, r), (h/2, r2)):
            for i in range(n): a = 2*math.pi*i/n; vs.append(c + R @ Vector((q*math.cos(a), q*math.sin(a), z)))
        s.mesh(vs, [(i, (i+1) % n, n+(i+1) % n, n+i) for i in range(n)], m)
        s.mesh(vs, [tuple(range(n-1, -1, -1)), tuple(range(n, 2*n))], cap or m)
    def beam(s, a, b, w, h, m):
        a = Vector(a); b = Vector(b); d = b - a; q = d.to_track_quat('X', 'Z'); c = (a+b)/2
        vs = [c + q @ Vector((x*d.length/2, y*w/2, z*h/2)) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
        s.mesh(vs, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], m)
    def obj(s):
        me = bpy.data.meshes.new(s.n); me.from_pydata(s.v, [], s.f)
        for m in s.mats: me.materials.append(mat(m))
        for p, i in zip(me.polygons, s.m): p.material_index = i
        me.update(); o = bpy.data.objects.new(s.n, me); bpy.context.scene.collection.objects.link(o); return o

def minus(a, b, cuts):
    """odcinek a..b bez wycietych kawalkow"""
    seg = [(a, b)]
    for c, d in cuts:
        seg = [q for x, y in seg for q in ((x, min(y, c)), (max(x, d), y)) if q[1] - q[0] > .02]
    return seg
class Wall:
    """Sciana wzdluz x albo y. Otwory: (od, do, dol, gora) w osi sciany."""
    def __init__(w, axis, at, a, b, z0, z1, openings=(), thick=.2): w.axis, w.at, w.a, w.b, w.z0, w.z1, w.op, w.t = axis, at, a, b, z0, z1, list(openings), thick
    def _b(w, p, a, b, o0, o1, z0, z1, m):
        if w.axis == 'x': p.ab(a, b, w.at+o0, w.at+o1, z0, z1, m)
        else: p.ab(w.at+o0, w.at+o1, a, b, z0, z1, m)
    def core(w, p, m):
        zs = sorted({w.z0, w.z1, *[z for o in w.op for z in o[2:4] if w.z0 < z < w.z1]})
        for z0, z1 in zip(zs, zs[1:]):
            for a, b in minus(w.a, w.b, [(o[0], o[1]) for o in w.op if o[2] < z1-.01 and o[3] > z0+.01]): w._b(p, a, b, -w.t/2, w.t/2, z0, z1, m)
    def siding(w, p, side, m, h=.21, miss=.05, limit=None, ztop=None, zlow=None):
        z = w.z0 if zlow is None else zlow; top = ztop or w.z1; row = 0
        while z < top - .05:
            z1 = min(z+h, top); a, b = w.a-.03, w.b+.03
            if limit:
                q = limit(z1)
                if q is None: break
                a, b = max(a, q[0]), min(b, q[1])
            for x, y in minus(a, b, [(o[0], o[1]) for o in w.op if o[2] < z1-.02 and o[3] > z+.02]):
                while y - x > .02:
                    e = y if y-x < 3 else x + random.uniform(1.6, 2.8)
                    if random.random() > miss:
                        t = random.uniform(-.5, .5) if random.random() < .9 else random.uniform(-3, 3)
                        o = side*(w.t/2+.02+.008*(row % 2)+(.016 if abs(t) > .5 else 0))
                        c = ((x+e)/2, w.at+o, (z+z1)/2) if w.axis == 'x' else (w.at+o, (x+e)/2, (z+z1)/2)
                        d = (e-x-.012, .045, h-.018) if w.axis == 'x' else (.045, e-x-.012, h-.018)
                        p.box(c, d, m, (0, t, 0) if w.axis == 'x' else (t, 0, 0))
                    x = e
            z = z1; row += 1
    def window(w, name, o, boards=0, broken=.6):
        p = P(name); a, b, z0, z1 = o; f = .09
        def bx(a0, b0, c0, c1, m, dep=.36): w._b(p, a0, b0, -dep/2, dep/2, c0, c1, m)
        for q in ((a-f, a+.015, z0-f, z1+f), (b-.015, b+f, z0-f, z1+f), (a, b, z1-.015, z1+f), (a, b, z0-f, z0+.015)): bx(*q, 'TrimWhite')
        mx, mz = (a+b)/2, (z0+z1)/2; bx(mx-.025, mx+.025, z0, z1, 'TrimWhite', .07); bx(a, b, mz-.025, mz+.025, 'TrimWhite', .07)
        for x0, x1 in ((a, mx-.025), (mx+.025, b)):
            for c0, c1 in ((z0, mz-.025), (mz+.025, z1)):
                pt = lambda x, z: (x, w.at, z) if w.axis == 'x' else (w.at, x, z)
                if random.random() > broken: g = [pt(x0, c0), pt(x1, c0), pt(x1, c1), pt(x0, c1)]
                else: k = random.uniform(.3, .7); g = [pt(x0, c0), pt(x1, c0), pt(x0+(x1-x0)*k, c0+(c1-c0)*random.uniform(.25, .6)), pt(x0, c1-(c1-c0)*k*.6)]
                n = list(range(len(g))); p.mesh(g, [n], 'Glass'); p.mesh(g, [n[::-1]], 'Glass')
        for i in range(boards):
            z = z0 + (z1-z0)*(i+.6)/(boards+.2); off = .2 * (1 if w.at > 0 else -1); t = random.uniform(-9, 9)
            c = (mx, w.at+off, z) if w.axis == 'x' else (w.at+off, mx, z)
            p.box(c, (b-a+.4, .04, .17) if w.axis == 'x' else (.04, b-a+.4, .17), OLD, (0, t, 0) if w.axis == 'x' else (t, 0, 0))
        return p.obj()
    def doorframe(w, p, o, m='TrimWhite'):
        a, b, z0, z1 = o
        for q in ((a-.1, a+.015, z0-.02, z1+.1), (b-.015, b+.1, z0-.02, z1+.1), (a, b, z1-.015, z1+.1)): w._b(p, q[0], q[1], -w.t/2-.06, w.t/2+.06, q[2], q[3], m)

def floor(p, x0, x1, y0, y1, top, m, hole=None, w=.28, t=.06):
    y = y0
    while y < y1-.01:
        e = min(y+w, y1); cuts = [(hole[0], hole[1])] if hole and hole[2] < e-.02 and hole[3] > y+.02 else []
        for a, b in minus(x0, x1, cuts):
            while b-a > .02:
                k = b if b-a < 3 else a+random.uniform(1.8, 2.8); p.ab(a+.004, k-.004, y+.005, e-.005, top-t, top, m); a = k
        y = e

def roof_slope(p, x0, x1, eave, ridge, m, holes, colw=.8, row=.42, axis='x'):
    """eave/ridge: (odleglosc od kalenicy, wysokosc). Dachowki z desek, z dziurami."""
    (d0, z0), (d1, z1) = eave, ridge; L = math.hypot(d1-d0, z1-z0); ang = math.degrees(math.atan2(z1-z0, d1-d0))
    n = round((x1-x0)/colw); k = round(L/row)
    for j in range(k):
        for i in range(n):
            s = (j+.5)/k; u = x0+(i+.5)*(x1-x0)/n; d = d0+(d1-d0)*s; z = z0+(z1-z0)*s
            if any((u-hx)**2/(rx*rx)+(s*L-hs)**2/(rs*rs) < random.uniform(.75, 1.15) for hx, hs, rx, rs in holes): continue
            if random.random() < .012: continue
            lift = .035+.012*(i % 2)+random.uniform(0, .003); off = Vector((-math.sin(math.radians(ang)), math.cos(math.radians(ang))))*lift
            size = ((x1-x0)/n-.01, L/k*1.18, .05); wob = random.uniform(-1.5, 1.5)
            if axis == 'x': p.box((u, d+off.x, z+off.y), size, m, (ang-3, 0, wob))
            else: p.box((d+off.x, u, z+off.y), (size[1], size[0], size[2]), m, (0, -(ang-3), wob))

ALL = []
def export(name, objs):
    ALL.append(objs)
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, name+'.fbx'), use_selection=True, object_types={'MESH'}, apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, axis_forward='-Z', axis_up='Y', use_mesh_modifiers=False, mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False)
    print('EXPORT', name, len(objs), 'obj', sum(len(o.data.polygons) for o in objs), 'faces')

# ================= DOM =================
def house():
    objs = []; F0, F1, ZT, ZR = .3, 3.2, 5.6, 8.5; X, Y = 5., 4.
    sw = [(-3.6, -2.4, 1.2, 2.45), (2.8, 4., 1.2, 2.45)]; door = (-.55, .55, F0, 2.45)
    uw = [(-3.1, -1.9, 4.1, 5.2), (1.9, 3.1, 4.1, 5.2)]
    S = Wall('x', -Y+.1, -X, X, F0, ZT, sw+uw+[door]); N = Wall('x', Y-.1, -X, X, F0, ZT, [(2.6, 3.8, 1.2, 2.45), (2.6, 3.8, 4.1, 5.2)])
    We = Wall('y', -X+.1, -Y+.2, Y-.2, F0, ZT, [(-2.2, -1., 1.2, 2.45), (-2.2, -1., 4.1, 5.2)])
    Ea = Wall('y', X-.1, -Y+.2, Y-.2, F0, ZT, [(-2.6, -1.4, 1.2, 2.45), (1., 2.2, 1.2, 2.45), (-2.2, -1., 4.1, 5.2)])
    core = P('House_Walls')
    for w in (S, N, We, Ea): w.core(core, 'Plaster')
    for x in (-X+.1, X-.1):   # szczyty
        a, b = x-.1, x+.1; v = [(a, -Y, ZT), (a, Y, ZT), (a, 0, ZR-.1), (b, -Y, ZT), (b, Y, ZT), (b, 0, ZR-.1)]
        core.mesh(v, [(0, 2, 1), (3, 4, 5), (0, 1, 4, 3), (1, 2, 5, 4), (2, 0, 3, 5)], 'PlasterOld')
    in1 = Wall('y', 1.4, -Y+.2, Y-.2, F0, F1-.2, [(-1.5, -.3, F0, 2.5)], .14); in1.core(core, 'PlasterOld')
    u1 = Wall('x', 1.0, -X+.2, X-.2, F1, ZT, [(-3., -1.9, F1, 5.3), (1.9, 3., F1, 5.3)], .14); u1.core(core, 'PlasterOld')
    u2 = Wall('y', 0., -Y+.2, .93, F1, ZT, [], .14); u2.core(core, 'PlasterOld')
    objs.append(core.obj())
    sid = P('House_Siding')
    lim = lambda z: None if z > ZR-.15 else ((-Y, Y) if z < ZT else (-Y*(ZR-z)/(ZR-ZT), Y*(ZR-z)/(ZR-ZT)))
    S.siding(sid, -1, SID, miss=.06); N.siding(sid, 1, SID, miss=.07)
    We.siding(sid, -1, SID, limit=lim, ztop=ZR, miss=.06); Ea.siding(sid, 1, SID, limit=lim, ztop=ZR, miss=.1)
    for x in (-X, X):
        for y in (-Y, Y): sid.ab(x-.09, x+.09, y-.09, y+.09, F0-.1, ZT, 'TrimWhite')
    S.doorframe(sid, door); in1.doorframe(sid, in1.op[0], 'WoodB'); u1.doorframe(sid, u1.op[0], 'WoodB'); u1.doorframe(sid, u1.op[1], 'WoodB')
    objs.append(sid.obj())
    fl = P('House_Floor')
    floor(fl, -X+.2, X-.2, -Y+.2, Y-.2, F0, OLD)
    hole = (-3., 1.2, 2.68, Y); floor(fl, -X+.2, X-.2, -Y+.2, Y-.2, F1, OLD, hole)
    for x0, x1, y0, y1 in ((-X+.2, X-.2, -Y+.2, 2.68), (-X+.2, -3., 2.68, Y-.2), (1.2, X-.2, 2.68, Y-.2)): fl.ab(x0, x1, y0, y1, F1-.2, F1-.065, 'PlasterOld')
    for i in range(6): fl.ab(-X+.2, X-.2, -3.4+i*1.15, -3.26+i*1.15, F1-.32, F1-.2, 'WoodDark')
    objs.append(fl.obj())
    fo = P('House_Foundation'); fo.ab(-X-.06, X+.06, -Y-.06, Y+.06, -.3, F0-.06, 'Stone')
    done = []
    for i in range(120):
        sd = random.choice('nsew'); a = random.uniform(-.93, .93); w0 = a*(X if sd in 'ns' else Y)
        if any(s == sd and abs(q-w0) < .68 for s, q in done): continue
        done.append((sd, w0))
        c = {'n': (a*X, Y+.07), 's': (a*X, -Y-.07), 'e': (X+.07, a*Y), 'w': (-X-.07, a*Y)}[sd]; l = random.uniform(.3, .6)
        fo.box((*c, random.uniform(.02, .14)), (l, .1, .16) if sd in 'ns' else (.1, l, .16), ['Stone', 'StoneB'])
    objs.append(fo.obj())
    st = P('House_Stairs'); n = 14; rise = (F1-F0)/n; run = 4.2/n
    for i in range(n):
        x = -3+i*run; st.ab(x, x+run, 2.72, Y-.2, F0, F0+(i+1)*rise-.04, 'PlasterOld'); st.ab(x-.03, x+run, 2.7, Y-.2, F0+(i+1)*rise-.04, F0+(i+1)*rise, OLD)
    objs.append(st.obj())
    ra = P('House_Railing')
    for i in range(8):
        if i in (3, 4): continue
        ra.ab(-3.+i*.6, -2.94+i*.6, 2.6, 2.66, F1, F1+.92, OLD)
    ra.ab(-3.05, -1.75, 2.59, 2.67, F1+.9, F1+.97, 'WoodB'); ra.ab(-.65, 1.25, 2.59, 2.67, F1+.9, F1+.97, 'WoodB')
    ra.ab(-3.05, -2.97, 2.6, 3.8, F1+.9, F1+.97, 'WoodB')
    for y in (2.65, 3.2, 3.76): ra.ab(-3.04, -2.98, y, y+.06, F1, F1+.92, OLD)
    objs.append(ra.obj())
    ro = P('House_Roof'); L = math.hypot(4.6, 3.33); sl = (ZR-ZT)/Y; ev = ZT-.6*sl
    roof_slope(ro, -X-.55, X+.55, (-4.6, ev), (0, ZR), ROOF, [(2.6, 3.0, 1.3, .95), (-3.9, 1.1, .6, .5)])
    n0 = len(ro.v); q = P('q'); roof_slope(q, -X-.55, X+.55, (-4.6, ev), (0, ZR), ROOF, [(1.4, 1.9, 1.5, 1.1), (3.6, 4.4, .7, .5)])
    for f, m in zip(q.f, q.m): ro.mesh([(-q.v[i][0], -q.v[i][1], q.v[i][2]) for i in f], [tuple(range(len(f)))], q.mats[m])
    ro.box((0, 0, ZR+.08), (2*X+1.1, .3, .09), 'RoofB'); objs.append(ro.obj())
    rf = P('House_Rafters')
    for i in range(10):
        x = -X+.25+i*(2*X-.5)/9
        for s in (-1, 1): rf.beam((x, s*4.55, ev-.08), (x, 0, ZR-.1), .09, .15, 'WoodDark')
    for s in (-1, 1): rf.ab(-X-.5, X+.5, s*4.55-.05, s*4.55+.05, ev-.16, ev+.02, 'TrimWhite')
    for y in (-2.2, 2.2): rf.ab(-X, X, y-.06, y+.06, ZR-2.2*sl-.28, ZR-2.2*sl-.16, 'WoodDark')
    objs.append(rf.obj())
    rc = P('House_Roof_Col')
    for s in (-1, 1): rc.beam((0, s*4.6, ev), (0, 0, ZR), 2*X+1.1, .06, 'WoodDark')
    objs.append(rc.obj())
    ch = P('House_Chimney')
    z = F0
    while z < 9.4:
        ch.box((4.35, 0, z+.12), (.66+random.uniform(-.02, .02), .8+random.uniform(-.02, .02), .235), ['Brick', 'BrickB']); z += .24
    ch.box((4.35, 0, 9.5), (.82, .96, .14), 'StoneB'); objs.append(ch.obj())
    po = P('House_Porch'); floor(po, -2.4, 2.4, -5.9, -4.05, F0-.02, GRAY, None, .22, .08); po.ab(-2.35, 2.35, -5.85, -4.1, 0, F0-.1, 'WoodDark')
    po.ab(-.9, .9, -6.25, -5.9, 0, .15, GRAY)
    for x in (-2.3, -1., 1.): po.box((x, -5.8, 1.45), (.13, .13, 2.4), 'TrimWhite')
    po.box((2.25, -5.75, 1.35), (.13, .13, 2.5), 'TrimWhite', (0, 7, 0))
    for x0, x1 in ((-2.3, -1.),): po.ab(x0, x1, -5.84, -5.76, 1.05, 1.13, 'TrimWhite'); [po.ab(x0+.2+i*.26, x0+.25+i*.26, -5.82, -5.78, .3, 1.05, 'TrimWhite') for i in range(5)]
    po.box((1.75, -5.6, .42), (1.5, .08, .08), 'TrimWhite', (0, 9, 24))
    objs.append(po.obj())
    pr = P('House_PorchRoof'); q = P('q'); roof_slope(pr, -2.7, 2.7, (-6.2, 2.62), (-4.0, 3.35), ROOF, [(1.9, .5, .9, .6)], .75, .38)
    for x in (-2.5, -1.2, 0, 1.2, 2.5): pr.beam((x, -6.1, 2.56), (x, -4.05, 3.24), .08, .1, 'WoodDark')
    pr.ab(-2.6, 2.6, -5.86, -5.74, 2.52, 2.64, 'TrimWhite'); objs.append(pr.obj())
    c = P('House_PorchRoof_Col'); c.beam((0, -6.2, 2.62), (0, -4, 3.35), 5.4, .06, 'WoodDark'); objs.append(c.obj())
    d = P('House_Door_Fallen'); d.box((1.6, -4.85, .345), (1.05, 2.05, .05), 'BarnB', (0, 0, 62)); d.box((1.6, -4.85, .375), (.8, .12, .03), 'BarnC', (0, 0, 62)); objs.append(d.obj())
    i = 1
    for w, ops in ((S, sw+uw), (N, N.op), (We, We.op), (Ea, Ea.op)):
        for o in ops: objs.append(w.window('House_Window_%02d' % i, o, boards={1: 2, 6: 3, 8: 2}.get(i, 0))); i += 1
    export('SB_House', objs)

# ================= STODOLA =================
def barn():
    objs = []; X, Y, ZT, ZR = 5., 7., 3.9, 7.4; col = P('Barn_Col'); wl = P('Barn_Walls'); fr = P('Barn_Frame')
    roofz = lambda x: ZR-abs(x)*(ZR-ZT)/X
    def planks(axis, at, a, b, z1f, cuts, side):
        u = a; idx = 0
        while u < b-.02:
            e = min(u+.27, b); m = (u+e)/2; z1 = z1f(m); idx += 1; dd = side*.011*(idx % 2)
            for z0, zz in minus(.05+random.uniform(0, .12), z1, [(c[2], c[3]) for c in cuts if c[0] < e-.03 and c[1] > u+.03]):
                if random.random() < .045: continue
                t = random.uniform(-.4, .4) if random.random() < .93 else random.uniform(-2.5, 2.5)
                if axis == 'x': wl.box((m, at+dd, (z0+zz)/2), (e-u-.015, .05, zz-z0), BARN, (0, t, 0))
                else: wl.box((at+dd, m, (z0+zz)/2), (.05, e-u-.015, zz-z0), BARN, (t, 0, 0))
            u = e
    big = (-2., 2., 0, 3.5); back = (2.6, 3.8, 0, 2.3); loft = (-.7, .7, 4.7, 5.9); wins = [(-3.6, -2.6, 1.7, 2.6), (2.4, 3.4, 1.7, 2.6)]
    planks('x', -Y, -X, X, roofz, [big, loft], -1); planks('x', Y, -X, X, roofz, [back], 1)
    planks('y', -X, -Y, Y, lambda y: ZT, wins, -1); planks('y', X, -Y, Y, lambda y: ZT, [wins[1]], 1)
    for w in (Wall('x', -Y, -X, X, 0, ZT, [big], .12), Wall('x', Y, -X, X, 0, ZT, [back], .12), Wall('y', -X, -Y, Y, 0, ZT, wins, .12), Wall('y', X, -Y, Y, 0, ZT, [wins[1]], .12)): w.core(col, 'WoodDark')
    for s in (-1, 1): col.beam((s*(X+.5), 0, ZT-.35), (0, 0, ZR), 2*Y+1, .06, 'WoodDark')
    for y in (-Y+.12, -2.4, 2.4, Y-.12):
        for x in (-X+.15, X-.15): fr.ab(x-.1, x+.1, y-.1+(.03 if y < -5 else -.03 if y > 5 else 0), y+.1+(.03 if y < -5 else -.03 if y > 5 else 0), 0, ZT, 'WoodDark')
        fr.ab(-X+.06, X-.06, y-.08, y+.08, ZT-.15, ZT+.05, 'WoodDark')
        for s in (-1, 1): fr.beam((s*(X+.4), y, ZT-.33), (0, y, ZR-.08), .12, .16, 'WoodDark'); fr.beam((s*(X-.12), y, ZT-1.), (s*(X-1.1), y, ZT-.1), .1, .1, 'WoodDark')
        fr.beam((0, y, ZT), (0, y, ZR-.1), .12, .12, 'WoodDark')
    for x in (-2.1, 2.1):
        fr.ab(x-.11, x+.11, -Y-.075, -Y+.055, 0, 3.6, 'TrimWhite')
    fr.ab(-2.2, 2.2, -Y-.09, -Y+.07, 3.47, 3.68, 'TrimWhite')
    for s in (-1, 1): fr.ab(s*X-.07, s*X+.07, -Y-.07, -Y+.07, 0, ZT, 'TrimWhite'); fr.beam((s*(X+.45), -Y-.08, ZT-.3), (0, -Y-.08, ZR+.02), .06, .2, 'TrimWhite')
    floor(fr, -X+.1, X-.1, 3.2, Y-.1, 3.0, GRAY, (-1.2, .4, 3.2, 4.4), .3, .07)   # stryszek na siano
    for x in (-3.3, 0, 3.3): fr.ab(x-.08, x+.08, 3.2, Y, 2.78, 2.93, 'WoodDark')
    for x in (-3.3, 3.3): fr.ab(x-.09, x+.09, 3.15, 3.33, 0, 2.8, 'WoodDark'); col.ab(x-.09, x+.09, 3.15, 3.33, 0, 2.8, 'WoodDark')
    for s in (-.25, .25): fr.beam((-2.+s, 2.3, 0), (-2.+s, 3.15, 3.5), .06, .06, OLD)
    for i in range(9):
        if i != 4: k = (i+1)/10.5; fr.box((-2., 2.3+.85*k, 3.5*k), (.56, .05, .05), OLD)
    gr = P("Barn_Floor")
    for i in range(10):
        for j in range(14): gr.ab(-X+i, -X+i+1, -Y+j, -Y+j+1, -.1, .03+random.uniform(0, .012), ["Dirt", "DirtB", "DirtB"])
    objs += [wl.obj(), fr.obj(), col.obj(), gr.obj()]
    ro = P('Barn_Roof'); roof_slope(ro, -Y-.5, Y+.5, (-X-.5, ZT-.35), (0, ZR), GRAY, [(3.4, 3.4, 1.5, 1.1), (-4.6, 1.2, .9, .7)], .8, .5, 'y')
    q = P('q'); roof_slope(q, -Y-.5, Y+.5, (-X-.5, ZT-.35), (0, ZR), GRAY, [(1.2, 2.4, 1.7, 1.3), (5.7, 4.6, .8, .7)], .8, .5, 'y')
    for f, m in zip(q.f, q.m): ro.mesh([(-q.v[i][0], -q.v[i][1], q.v[i][2]) for i in f], [tuple(range(len(f)))], q.mats[m])
    ro.box((0, 0, ZR+.08), (.32, 2*Y+1, .09), 'WoodDark'); objs.append(ro.obj())
    def leaf(name):
        p = P(name)
        for i in range(8): p.box((-.86+i*.247, 0, 1.7), (.235, .05, 3.4), BARN)
        for z in (.3, 3.1): p.box((0, -.05, z), (2., .05, .18), 'TrimWhite')
        p.beam((-.9, -.045, .4), (.9, -.045, 3.), .06, .16, 'TrimWhite'); return p
    d = leaf('Barn_Door_Left').obj(); d.data.transform(Euler((math.radians(-2), math.radians(4), math.radians(-105))).to_matrix().to_4x4()); d.data.transform(__import__('mathutils').Matrix.Translation((-2.35, -8.05, .02)))
    e = leaf('Barn_Door_Right').obj(); e.data.transform(Euler((math.radians(-14), 0, math.radians(3))).to_matrix().to_4x4()); e.data.transform(__import__('mathutils').Matrix.Translation((3.55, -8.1, .02)))
    objs += [d, e]; export('SB_Barn', objs)

# ================= CHLEW =================
def pigsty():
    objs = []; X, Y = 4.5, 2.6; zf, zb = 3.1, 2.4
    S = Wall('x', -Y+.1, -X, X, 0, zf, [(-.6, .6, 0, 2.15), (-3.6, -2.7, 1.2, 1.9), (2.7, 3.6, 1.2, 1.9)]); N = Wall('x', Y-.1, -X, X, 0, zb, [(-3.2, -2.4, 0, .85), (2.4, 3.2, 0, .85)])
    We = Wall('y', -X+.1, -Y+.2, Y-.2, 0, zb, []); Ea = Wall('y', X-.1, -Y+.2, Y-.2, 0, zb, [(-.5, .5, 1.2, 1.9)])
    p = P('Pigsty_Walls')
    for w in (S, N, We, Ea): w.core(p, 'WhiteWash')
    for x in (-X+.1, X-.1):
        a, b = x-.1, x+.1; v = [(a, -Y, zb), (a, Y, zb), (a, -Y, zf), (b, -Y, zb), (b, Y, zb), (b, -Y, zf)]; p.mesh(v, [(0, 2, 1), (3, 4, 5), (1, 2, 5, 4), (0, 1, 4, 3), (2, 0, 3, 5)], 'WhiteWash')
    objs.append(p.obj()); b = P('Pigsty_Bricks')
    def patch(axis, at, side, u, z, n):   # odpadniety tynk
        for i in range(n):
            r = i % 4; q = u+(i//4)*.27+(.13 if r % 2 else 0)+random.uniform(-.02, .02)
            if random.random() < .15: continue
            c = (q, at+side*.11, z+r*.13); b.box(c if axis == 'x' else (c[1], c[0], c[2]), (.25, .05, .115) if axis == 'x' else (.05, .25, .115), ['Brick', 'BrickB'])
    for a in ((-4.2, .1, 14), (1., .3, 20), (3.4, 2.2, 10), (-2., 2.2, 12)): patch('x', -Y+.1, -1, *a)
    for a in ((-1.2, .2, 18), (3.5, 1.4, 8)): patch('x', Y-.1, 1, *a)
    patch('y', -X+.1, -1, -1.6, .2, 18); patch('y', X-.1, 1, .9, .1, 14)
    S.doorframe(b, S.op[0], 'WoodB'); objs.append(b.obj())
    i = P('Pigsty_Inside'); i.ab(-X+.2, X-.2, -Y+.2, Y-.2, 0, .05, 'StoneB')
    for x in (-1.5, 1.5):
        for z in (.35, .7, 1.05): i.box((x, .95, z), (.06, 2.9, .2), GRAY)
        for y in (-.5, 2.3): i.ab(x-.07, x+.07, y-.07, y+.07, 0, 1.25, 'WoodDark')
    for x0, x1 in ((-X+.2, -3.), (3., X-.2)):
        for z in (.35, .7, 1.05): i.box(((x0+x1)/2, -.5, z), (x1-x0, .06, .2), GRAY)
    for x in (-3., 3.): i.ab(x-.07, x+.07, -.57, -.43, 0, 1.25, "WoodDark")
    for x in (-3.4, 3.4): i.ab(x-.7, x+.7, 1.85, 2.3, .05, .35, 'Stone'); i.ab(x-.62, x+.62, 1.92, 2.23, .35, .36, 'Soil')
    objs.append(i.obj()); r = P('Pigsty_Roof'); roof_slope(r, -X-.4, X+.4, (Y+.45, zb-.06), (-Y-.5, zf+.1), ROOF, [(-2.6, 3.2, 1., .8), (3., 1.6, .7, .6)], .7, .42) if False else None
    q = P('q'); roof_slope(q, -X-.4, X+.4, (-Y-.45, zb-.02), (Y+.5, zf+.12), ROOF, [(-2.6, 3.2, 1., .8), (3., 1.6, .7, .6)], .7, .42)
    for f, m in zip(q.f, q.m): r.mesh([(-q.v[k][0], -q.v[k][1], q.v[k][2]) for k in f], [tuple(range(len(f)))], q.mats[m])
    for x in (-4.3, -2.6, -.9, .9, 2.6, 4.3): r.beam((x, Y+.4, zb-.06), (x, -Y-.45, zf+.05), .09, .1, 'WoodDark')
    objs.append(r.obj()); c = P('Pigsty_Roof_Col'); c.beam((0, Y+.45, zb), (0, -Y-.5, zf+.1), 2*X+.8, .06, 'WoodDark'); objs.append(c.obj())
    d = P('Pigsty_Door'); [d.box((-1.1+k*.0, 0, 0), (.01, .01, .01), 'WoodB') for k in range(1)]
    for k in range(5): d.box((-.75-.09-k*.2, -Y-.35-.02*k, 1.02), (.19, .05, 2.), OLD, (0, 6, 12))
    for z in (.45, 1.6): d.box((-1.25+.1*(z-1), -Y-.49, z), (.98, .05, .13), 'WoodDark', (0, 6, 12))
    objs.append(d.obj()); export('SB_Pigsty', objs)

# ================= REKWIZYTY =================
def prop(name, fn): p = P(name); fn(p); export('SB_'+name, [p.obj()])
def fence(kind):
    def f(p):   # odcinek 3 m wzdluz x
        lean = {'A': 0, 'B': 6, 'C': -14}[kind]
        p.box((-1.5, 0, .6), (.13, .13, 1.35), GRAY, (lean*.5, lean*.3, 0))
        if kind == 'A':
            for z in (.45, .9): p.box((0, .07, z), (3., .05, .16), GRAY, (0, random.uniform(-1, 1), 0))
        if kind == 'B': p.box((0, .07, .9), (3., .05, .16), GRAY, (0, 2, 0)); p.box((-.2, .1, .3), (2.8, .05, .16), GRAY, (0, 10.5, 0))
        if kind == 'C': p.box((-.6, .12, .33), (1.9, .05, .16), GRAY, (0, 17, 5)); p.box((.7, .3, .04), (2., .16, .05), GRAY, (0, 0, 24))
    return f
def well(p):
    for r in range(5):
        for i in range(12):
            a = 2*math.pi*(i+.5*(r % 2))/12; p.box((math.cos(a)*.85, math.sin(a)*.85, .1+r*.18+.009*(i % 2)), (.3, .43, .17), ['Stone', 'StoneB'], (0, 0, math.degrees(a)+random.uniform(-3, 3)))
    p.cyl((0, 0, .35), .74, .1, 'Glass', 12)
    for x in (-.95, .95): p.ab(x-.07, x+.07, -.07, .07, 0, 2.2, 'WoodDark')
    p.cyl((0, 0, 1.75), .08, 1.9, OLD, 8, rot=(0, 90, 0))
    for s in (-1, 1):
        for i in range(7):
            if (s, i) in ((1, 4), (1, 5)): continue
            p.box((-1.2+i*.4, s*.42, 2.38), (.38, 1.0, .05), ROOF, (-s*38, 0, 0))
    p.ab(-1.35, 1.35, -.06, .06, 2.62, 2.74, 'WoodDark'); p.cyl((.45, .1, 1.3), .15, .3, 'WoodGray', 8, .18); p.box((.45, .1, 1.58), (.02, .02, .3), 'Hay')
def planks_pile(p, n=9, l=2.4):
    for i in range(n): p.box((random.uniform(-.06, .06), -.36+(i % 4)*.24, .04+(i//4)*.075+.011*(i % 2)), (l*random.uniform(.85, 1), .2, .05), NEW if i % 3 else OLD, (0, 0, random.uniform(-4, 4)))
def scrap(p):
    for i in range(6): a = i*1.1; p.box((.35*math.cos(a), .3*math.sin(a), .07+.03*i), (random.uniform(.4, .8), random.uniform(.12, .4), .03), ['Rust', 'Metal', 'RustB'], (random.uniform(-20, 20), random.uniform(-20, 20), random.uniform(0, 180)))
    p.cyl((.1, .05, .24), .05, .9, 'Rust', 7, rot=(80, 0, 40)); p.cyl((-.25, -.2, .15), .16, .1, 'Metal', 10, rot=(25, 10, 0)); p.cyl((.3, -.25, .1), .11, .2, 'RustB', 8, rot=(90, 0, 70))
def cans(p):
    for x, y, z, m in ((-.12, 0, .07, 'Metal'), (.03, .06, .07, 'Metal'), (.05, -.1, .07, 'Metal'), (-.03, 0, .21, 'Metal')):
        p.cyl((x, y, z), .055, .13, m, 10); p.cyl((x, y, z), .063, .08, random.choice(['BarnC', 'Leaf', 'RoofC']), 10)
def firewood(p):
    for r in range(6):
        for i in range(12-r % 2):
            if r == 5 and i > 6: continue
            p.cyl((random.uniform(-.05, .05), -1.3+.12*(r % 2)+i*.225, .11+r*.2), .108, .5, ['WoodB', 'WoodDark'], 7, rot=(0, 90, random.uniform(-3, 3)), cap='WoodNew')
    for y in (-1.48, 1.48): p.ab(-.05, .05, y-.05, y+.05, 0, 1.45, 'WoodDark')
def stump(p):
    p.cyl((0, 0, .22), .34, .46, 'WoodDark', 9, .3, cap='WoodNew')
    for i in range(5): a = i*1.3+.4; p.box((.75*math.cos(a), .7*math.sin(a), .05), (.42, .12, .1), ['WoodNew', 'WoodB'], (0, 0, random.uniform(0, 180)))
def haybale(p): p.cyl((0, 0, .6), .62, 1.15, 'Hay', 12, rot=(90, 0, 0), cap='HayB'); [p.cyl((0, y, .6), .632, .05, 'HayB', 12, rot=(90, 0, 0)) for y in (-.3, .3)]
def haysquare(p): p.box((0, 0, .22), (1., .5, .44), ['Hay']); [p.box((x, 0, .22), (.03, .515, .455), 'WoodDark') for x in (-.25, .25)]
def haypile(p):
    for i in range(16): a = i*2.4; r = .12*i**.75; p.box((r*math.cos(a), r*math.sin(a), .22*(1-i/18)), (.8, .6, .42*(1-i/22)), ['Hay', 'HayB'], (random.uniform(-18, 18), random.uniform(-18, 18), random.uniform(0, 180)))
def cart(p):
    for i in range(7): p.box((0, -.6+i*.2, .72), (2.6, .185, .05), GRAY, (0, 5, 0))
    for y in (-.72, .72): p.box((0, y, .92), (2.6, .05, .3), GRAY, (0, 5, 0))
    p.beam((-1.2, 0, .62), (-3., 0, .12), .1, .1, 'WoodDark')
    for y, rt in ((-.86, 0), (.86, 0)):
        for i in range(12): a = 2*math.pi*i/12; p.box((.2+.5*math.cos(a), y, .53+.5*math.sin(a)), (.09, .08, .29), 'WoodDark', (0, -math.degrees(a), 0))
        for i in range(4): p.box((.2, y, .53), (.05, .05, 1.), 'WoodB', (0, i*45, 0))
def gate(p):
    for x in (-2.2, 2.2): p.ab(x-.12, x+.12, -.12, .12, 0, 1.9, 'WoodDark')
    for z in (.4, .8, 1.2): p.box((-3.05, -1.75, z-.05), (2.1, .06, .14), GRAY, (0, 3, 64))
    p.beam((-2.58, -.93, .3), (-3.38, -2.63, 1.15), .05, .12, GRAY)
def barrel(p):
    p.cyl((0, 0, .45), .29, .88, 'Rust', 12); [p.cyl((0, 0, z), .305, .04, 'RustB', 12) for z in (.045, .3, .6, .865)]
def rubble(p):
    for i in range(12): p.box((random.gauss(0, .5), random.gauss(0, .4), .05+random.random()*.08), (random.uniform(.3, .9), random.uniform(.1, .3), .05), ROOF+OLD, (random.uniform(-14, 14), random.uniform(-14, 14), random.uniform(0, 180)))
def crop(p):
    for i in range(6):
        for k in range(4): p.box((-1.5+i*.6, 0, .12), (.05, .3, .05), 'Leaf' if i % 3 else 'Hay', (random.uniform(20, 60), 0, k*90+i*20))
# stare meble do rozbicia siekiera
def table(p):
    for i in range(5): p.box((0, -.36+i*.18, .74), (1.5, .172, .045), OLD, (0, 4, 0))
    for x, y, h in ((-.65, -.33, .76), (-.65, .33, .76), (.65, .33, .68)): p.box((x, y, h/2), (.08, .08, h), 'WoodB')
    p.box((.7, -.55, .05), (.08, .7, .08), 'WoodB', (0, 0, 25))
def chair(p):
    p.box((0, 0, .45), (.44, .44, .05), OLD); [p.box((x, y, .22), (.05, .05, .45), 'WoodB') for x in (-.18, .18) for y in (-.18, .18)]
    [p.box((x, .2, .72), (.05, .05, .55), 'WoodB', (-6, 0, 0)) for x in (-.18, .18)]; p.box((0, .225, .9), (.42, .04, .12), OLD, (-6, 0, 0)); p.box((0, .21, .7), (.42, .03, .08), OLD, (-6, 9, 0))
def wardrobe(p):
    p.ab(-.57, .57, .2, .245, .08, 1.99, 'WoodB')
    for x in (-.6, .56): p.ab(x, x+.04, -.28, .26, 0, 2., 'WoodA')
    p.ab(-.64, .64, -.32, .28, 2., 2.07, 'WoodB'); p.ab(-.57, .57, -.265, .23, .08, .13, 'WoodB'); p.ab(-.56, .56, -.2, .2, 1.5, 1.53, 'WoodB')
    p.ab(.0, .57, -.31, -.28, .14, 1.98, 'WoodC'); p.box((-.66, -.52, 1.02), (.04, .54, 1.8), 'WoodC', (5, 0, -8)); p.box((.08, -.33, 1.05), (.03, .03, .12), 'Metal')
def bed(p):
    for y in (-1., 1.): p.box((0, y, .5 if y > 0 else .35), (1.1, .07, 1. if y > 0 else .6), 'WoodB')
    for x in (-.5, .5): p.box((x, 0, .3), (.05, 2., .16), 'WoodA')
    p.box((0, -.02, .42), (.94, 1.86, .17), 'Mattress', (0, 1.5, 0)); p.box((.1, -.45, .52), (.98, .85, .06), 'ClothB', (0, 2, 9)); p.box((0, .7, .55), (.6, .35, .11), 'Cloth', (0, 0, 8))
def shelf(p):
    for x in (-.5, .5): p.ab(x-.025, x+.025, -.16, .16, 0, 1.8, 'WoodB')
    for z, t in ((.12, 0), (.6, 0), (1.08, 9), (1.6, 0)): p.box((0, 0, z), (.98, .3, .04), OLD, (0, t, 0))
    p.ab(-.5, .5, .14, .17, 0, 1.8, 'WoodA'); [p.box((-.35+i*.07, 0, .74), (.05, .2, .24), ['BarnB', 'ClothB', 'Leaf', 'HayB'], (0, random.uniform(-6, 6), 0)) for i in range(5)]
def crate(p):
    for s in (-1, 1):
        for i in range(3): p.box((0, s*.33, .13+i*.22), (.64, .04, .2), OLD); p.box((s*.33, 0, .13+i*.22), (.04, .6, .2), OLD)
    [p.box((x, y, .35), (.1, .1, .7), 'WoodDark') for x in (-.33, .33) for y in (-.33, .33)]; [p.box((0, -.24+i*.24, .715+.008*(i % 2)), (.72, .22, .04), OLD, (0, 0, random.uniform(-5, 5))) for i in range(3)]
def dresser(p):
    p.ab(-.55, .55, -.22, .24, .1, .86, 'WoodB'); p.ab(-.6, .6, -.27, .26, .86, .91, 'WoodA'); [p.box((x, y, .05), (.07, .07, .1), 'WoodDark') for x in (-.48, .48) for y in (-.16, .18)]
    for i, o in ((0, .0), (1, .16), (2, .02)): p.box((0, -.235-o, .24+i*.25), (1., .04+o, .21), 'WoodC'); p.box((0, -.27-o*1.5, .24+i*.25), (.16, .02, .03), 'Metal')
def bench(p): p.box((0, 0, .44), (1.5, .32, .05), GRAY); [p.box((x, 0, .21), (.07, .28, .42), 'WoodDark') for x in (-.6, .6)]

# ---- centrum dowodzenia, skrzynia bazy, kuchnia
def command_table(p):   # maly stolik z mapa i notatkami, przod = -y
    p.ab(-.6, .6, -.3, .3, .70, .75, 'WoodA'); p.ab(-.55, .55, -.25, .25, .6, .69, 'WoodB')
    for x in (-.52, .52):
        for y in (-.22, .22): p.ab(x-.035, x+.035, y-.035, y+.035, 0, .61, 'WoodDark')
    p.box((-.1, -.02, .757), (.62, .44, .006), 'Paper', (0, 0, 4))
    for c, d, r in (((-.22, .02), (.2, .14), 4), ((.02, -.08), (.16, .1), 4), ((.06, .1), (.12, .08), 4)): p.box((*c, .7625), (*d, .003), 'Leaf', (0, 0, r))
    p.box((-.08, -.01, .7655), (.5, .018, .003), 'Dirt', (0, 0, 24)); p.box((-.16, .03, .769), (.05, .05, .005), 'BarnC', (0, 0, 40))
    for i, (x, y, r) in enumerate(((.36, -.14, -14), (.41, -.02, 9), (.33, .13, 22), (-.5, -.16, 12))): p.box((x, y, .758+i*.004), (.14, .19, .004), ['Paper', 'PaperB'][i % 2], (0, 0, r)); [p.box((x-.01, y+.05-k*.035, .7615+i*.004), (.08, .008, .002), 'WoodDark', (0, 0, r)) for k in range(3)]
    p.box((.2, -.2, .765), (.16, .012, .012), 'Hay', (0, 0, 35))
    p.box((-.42, .17, .85), (.26, .13, .19), 'Metal'); p.box((-.47, .1, .86), (.1, .012, .1), 'WoodDark'); p.box((-.36, .1, .89), (.04, .02, .04), 'BarnC'); p.box((-.36, .1, .83), (.04, .02, .04), 'TrimWhite'); p.cyl((-.32, .19, 1.13), .006, .4, 'Metal', 5)
    p.cyl((.48, .17, .77), .06, .03, 'WoodDark', 10); p.cyl((.48, .17, .84), .042, .11, 'Hay', 10); p.cyl((.48, .17, .905), .062, .025, 'WoodDark', 10)
def map_board(p):   # tablica z mapa na sciane, przod = -y
    p.box((0, 0, 0), (1.3, .03, .8), 'WoodC')
    for z in (-.42, .42): p.box((0, -.005, z), (1.42, .06, .06), 'WoodDark')
    for x in (-.68, .68): p.box((x, -.005, 0), (.06, .05, .8), 'WoodDark')
    p.box((-.12, -.02, .02), (.8, .006, .6), 'Paper', (0, 1.5, 0)); p.box((-.28, -.0255, .1), (.3, .004, .24), 'Leaf', (0, 1.5, 0)); p.box((.08, -.0255, -.1), (.24, .004, .2), 'GrassC', (0, 1.5, 0)); p.box((-.1, -.029, 0), (.66, .004, .022), 'Dirt', (0, 28, 0)); p.box((-.2, -.029, .16), (.05, .006, .05), 'BarnC', (0, 45, 0))
    for x, z, r in ((.46, .2, 6), (.5, -.03, -8), (.43, -.25, 4)): p.box((x, -.021, z), (.16, .005, .18), 'PaperB', (0, r, 0)); p.box((x, -.03, z+.07), (.022, .02, .022), 'BarnC'); [p.box((x, -.0255, z+.02-k*.03), (.1, .003, .008), 'WoodDark', (0, r, 0)) for k in range(3)]
def storage_chest(p):   # skrzynia bazy, przod = -y
    for i in range(4):
        z = .1+i*.125
        for s in (-1, 1): p.box((0, s*.31, z), (1.08, .04, .12), OLD); p.box((s*.55, 0, z), (.04, .58, .12), OLD)
    p.ab(-.53, .53, -.29, .29, .03, .07, 'WoodB')
    for x in (-.56, .56):
        for y in (-.32, .32): p.ab(x-.045, x+.045, y-.045, y+.045, 0, .56, 'WoodDark')
    for i in range(4): p.box((0, -.26+i*.173, .585+(.02 if i in (1, 2) else 0)), (1.2, .168, .045), OLD)
    for x in (-.36, .36): p.box((x, 0, .635), (.07, .72, .025), 'Metal'); p.box((x, -.345, .33), (.07, .03, .56), 'Metal')
    p.box((0, -.355, .47), (.15, .045, .17), 'RustB'); p.box((0, -.385, .45), (.03, .02, .06), 'WoodDark')
def supply_crate(p):   # otwarta skrzynka z zapasami
    for i in range(2):
        z = .1+i*.16
        for s in (-1, 1): p.box((0, s*.24, z), (.66, .03, .14), NEW); p.box((s*.34, 0, z), (.03, .44, .14), NEW)
    p.ab(-.33, .33, -.225, .225, .01, .035, 'WoodNewB')
    for x in (-.345, .345):
        for y in (-.245, .245): p.ab(x-.035, x+.035, y-.035, y+.035, 0, .36, 'WoodB')
    for i, (x, y) in enumerate(((-.22, -.12), (-.08, -.13), (-.2, .05), (-.06, .06), (.07, -.04))): p.cyl((x, y, .22), .055, .3, 'Metal', 10); p.cyl((x, y, .28), .063, .1, ['BarnC', 'Leaf', 'RoofC'][i % 3], 10)
    p.box((.2, .02, .24), (.2, .36, .3), 'Cloth', (0, 0, 5)); p.box((.2, .02, .4), (.13, .3, .05), 'ClothB', (0, 4, 5))
def cooker(p):   # kuchnia na drewno, przod = -y
    p.ab(-.36, .36, -.29, .3, .09, .82, 'Iron'); p.ab(-.39, .39, -.33, .31, .82, .87, 'Metal')
    for x in (-.31, .31):
        for y in (-.24, .25): p.ab(x-.035, x+.035, y-.035, y+.035, 0, .1, 'WoodDark')
    p.box((.1, -.3, .42), (.44, .035, .42), 'Metal'); p.box((.1, -.335, .59), (.34, .03, .03), 'Rust'); p.box((-.25, -.3, .56), (.18, .035, .2), 'Metal'); p.box((-.25, -.3, .28), (.18, .035, .26), 'Rust')
    for x, y, r in ((-.18, -.13, .11), (.18, -.13, .12), (-.18, .14, .09), (.18, .14, .09)): p.cyl((x, y, .876), r, .014, 'Iron', 12)
    p.cyl((-.02, .2, 1.78), .065, 1.82, 'Iron', 8)
def kitchen_sink(p):   # szafka ze zlewem 1.2 m, przod = -y
    p.ab(-.6, .6, -.27, .29, .06, .82, 'SidingB'); p.ab(-.56, .56, -.22, .28, 0, .07, 'WoodDark'); p.ab(-.63, .63, -.31, .3, .82, .87, 'WoodC')
    for x in (-.4, 0, .4): p.box((x, -.28, .44), (.36, .03, .64), 'SidingA'); p.box((x+.12, -.302, .6), (.025, .02, .1), 'WoodDark')
    p.ab(-.05, .5, -.22, .2, .87, .895, 'TrimWhite'); p.ab(.0, .45, -.17, .15, .895, .9, 'Metal'); p.cyl((.22, .24, .98), .015, .22, 'Metal', 6); p.box((.22, .16, 1.09), (.025, .18, .025), 'Metal')
# ================= TEREN =================
ROAD = [(4, -125), (5, -80), (7, -58), (3, -40), (1, -27), (2, -12), (0, 0)]; R2 = [(2, -10), (8, 2), (11, 6)]; R3 = [(0, 0), (-6, 2), (-9, 3.5)]
def dist(p, line):
    best = 1e9
    for a, b in zip(line, line[1:]):
        a = Vector(a); b = Vector(b); d = b-a; t = max(0, min(1, (Vector(p)-a).dot(d)/d.length_squared)); best = min(best, (a+d*t-Vector(p)).length)
    return best
def height(x, y):
    r = max(abs(x), abs(y)); s = max(0, min(1, (r-28)/16)); s = s*s*(3-2*s); rd = min(1, dist((x, y), ROAD)/7)
    h = s*(noise.noise((x*.055, y*.055, 3))*1.5+.25)*(.25+.75*rd)
    if r > 60: h += ((r-60)/50)**1.4*9*(.15+.85*rd)*(1+.5*noise.noise((x*.03, y*.03, 9)))
    return h
def edge_height(x, y):
    """Na granicy 60 m oba tereny maja te same wysokosci (co 6 m), zeby nie bylo szpary."""
    if abs(abs(x)-60) > .05 and abs(abs(y)-60) > .05 or max(abs(x), abs(y)) > 60.05: return height(x, y)
    along_y = abs(abs(x)-60) <= .05; u = y if along_y else x; a = math.floor(u/6+1e-6)*6; k = (u-a)/6
    h = lambda q: height(x, q) if along_y else height(q, y)
    return h(a)*(1-k)+h(a+6)*k if k > 1e-4 else h(a)
def ground():
    st = 1.5; n = int(120/st); inner = P('Ground'); outer = P('Ground_Horizon')
    def cell(p, x, y, s):
        def v(a, b):
            j = 0 if max(abs(a), abs(b)) >= 59.9 and max(abs(a), abs(b)) <= 60.1 else .28
            a2 = a+noise.noise((a*1.7, b*1.7, 5))*j*s; b2 = b+noise.noise((a*1.7, b*1.7, 8))*j*s; return (a2, b2, edge_height(a2, b2) if j == 0 else height(a2, b2))
        q = [v(x, y), v(x+s, y), v(x+s, y+s), v(x, y+s)]; tr = ((0, 1, 2), (0, 2, 3)) if (int(x/s)+int(y/s)) % 2 else ((0, 1, 3), (1, 2, 3))
        for t in tr:
            cx = sum(q[i][0] for i in t)/3; cy = sum(q[i][1] for i in t)/3; k = noise.noise((cx*.16, cy*.16, 1)); r = max(abs(cx), abs(cy)); e = noise.noise((cx*.5, cy*.5, 2))*.5
            if -24 < cx < -15.8 and -10.2 < cy < -3: m = 'Soil'
            elif dist((cx, cy), ROAD) < 2.1+e or dist((cx, cy), R2) < 1.7+e or dist((cx, cy), R3) < 1.2+e or math.hypot(cx-1, cy+1) < 5+3*e: m = 'Dirt' if k > -.1 else 'DirtB'
            elif math.hypot(cx-8.5, cy+13) < 4.6+2*e: m = 'DirtB'
            elif r > 33+6*k: m = 'Forest' if noise.noise((cx*.2, cy*.2, 6)) > 0 else 'ForestB'
            else: m = 'GrassC' if k > .22 else ('Grass' if k > -.15 else 'GrassB')
            p.mesh([q[i] for i in t], [(0, 1, 2)], m)
    for i in range(n):
        for j in range(n): cell(inner, -60+i*st, -60+j*st, st)
    s = 6
    for i in range(-20, 20):
        for j in range(-20, 20):
            x, y = i*s, j*s
            if -60 <= x < 60 and -60 <= y < 60: continue
            cell(outer, x, y, s)
    export('SB_Ground', [inner.obj(), outer.obj()])

house(); barn(); pigsty()
for k in 'ABC': prop('Fence'+k, fence(k))
for n, f in dict(Well=well, PlanksPile=planks_pile, ScrapPile=scrap, Cans=cans, Firewood=firewood, ChopStump=stump, HayBale=haybale, HaySquare=haysquare, HayPile=haypile, Cart=cart,
    Gate=gate, Barrel=barrel, Rubble=rubble, Crop=crop, OldTable=table, OldChair=chair, OldWardrobe=wardrobe, OldBed=bed, OldShelf=shelf, OldCrate=crate, OldDresser=dresser, OldBench=bench, CommandTable=command_table, MapBoard=map_board, StorageChest=storage_chest, SupplyCrate=supply_crate, Cooker=cooker, KitchenSink=kitchen_sink).items(): prop(n, f)
ground()
# plik do recznej edycji: modele ustawione obok siebie
x = -40
for objs in ALL[:-1]:
    w = max((max(v.co.x for v in o.data.vertices) for o in objs))-min((min(v.co.x for v in o.data.vertices) for o in objs))
    for o in objs: o.location.x = x+w/2
    x += w+1.5
for o in ALL[-1]: o.location.y = 160
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, 'StartingBase.blend'))
print('DONE')
