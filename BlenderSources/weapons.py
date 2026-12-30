# Nowe bronie z osobnych, ruchomych czesci. Kazda czesc to osobny obiekt, a jego srodek lezy w osi obrotu albo na torze ruchu.
# Uruchomienie: blender -b -P weapons.py -- <folder na fbx>
# Wspolrzedne jak w Unity: (x w prawo, y w gore, z do przodu), metry. Bron palna: 0,0,0 przy chwycie. Biala: 0,0,0 w srodku dloni, ostrze w gore (+y), krawedz tnaca w przod (+z).
import bpy, bmesh, math, os, sys, random
from mathutils import Matrix, Vector, Euler
OUT = sys.argv[sys.argv.index('--')+1]; random.seed(7); U = random.uniform
PAL = dict(Gun='33363B', GunLight='4B4F55', GunDark='1F2124', Steel='8E9397', Blade='A9AFB2', Edge='D5D9DB', Polymer='2A2B2C', Rubber='1C1C1D', Wood='7A4A2B', WoodDark='55321E', WoodPale='A47B4C', Brass='B48A3C', Copper='9A5B3A', Rust='7B4630', RustB='5F3726', Leather='5B3B26', Cloth='8D7F66', ClothRed='7E3B33', Tape='6D7378', Olive='585C42', Dot='D9D6C4', Red='A33A2C', Glass='3C5566', Blue='3F5B73', Shell='9C3328')
MAT = {}
def mat(n):
    if n not in MAT:
        m = bpy.data.materials.new('WP_'+n); h = PAL[n]; m.diffuse_color = (*[(int(h[i:i+2], 16)/255)**2.2 for i in (0, 2, 4)], 1); m.use_nodes = True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (*[int(h[i:i+2], 16)/255 for i in (0, 2, 4)], 1)   # Unity bierze te liczby wprost jako sRGB
        MAT[n] = m
    return MAT[n]
B3 = lambda v: Vector((-v[0], -v[2], v[1]))      # Unity -> Blender
def R3(r):                                         # obrot w stopniach, osie Unity
    return Matrix.Rotation(math.radians(r[1]), 3, 'Y') @ Matrix.Rotation(math.radians(r[0]), 3, 'X') @ Matrix.Rotation(math.radians(r[2]), 3, 'Z')
class Part:
    def __init__(s, name, pivot=(0, 0, 0)): s.parent = None; s.name = name; s.pivot = pivot; s.v = []; s.f = []; s.m = []
    def bm(s, bm, m, side=None):
        """side(normal, srodek) -> nazwa materialu albo None"""
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4]); bm.verts.index_update(); bm.normal_update(); k = len(s.v)
        s.v += [v.co.copy() for v in bm.verts]
        for f in bm.faces: s.f.append([k+v.index for v in f.verts]); s.m.append((side and side(f.normal, f.calc_center_median())) or m)
        bm.free(); return k
    def turn(s, k, c, r):
        M = R3(r); c = Vector(c); s.v[k:] = [c+M @ (v-c) for v in s.v[k:]]
    # wielokat boczny (z, y) wyciagniety w x, ze scietymi krawedziami
    def prof(s, pts, w, m, b=.0012, x=0., side=None, taper=None, seg=1):
        bm = bmesh.new(); vs = [bm.verts.new((x-w/2, y, z)) for z, y in pts]; f = bm.faces.new(vs); e = bmesh.ops.extrude_face_region(bm, geom=[f]); n = [q for q in e['geom'] if isinstance(q, bmesh.types.BMVert)]
        for q in n: q.co.x = x+w/2
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        if b: bmesh.ops.bevel(bm, geom=[q for q in bm.edges if len(q.link_faces) == 2 and q.calc_face_angle(0) > .5], offset=b, segments=seg, affect='EDGES', clamp_overlap=True)
        if taper:
            for q in bm.verts: q.co.x = x+(q.co.x-x)*taper(q.co.z, q.co.y)
        return s.bm(bm, m, side)
    def box(s, c, d, m, r=(0, 0, 0), b=.001):   # c srodek, d wymiary
        k = s.prof([(c[2]-d[2]/2, c[1]-d[1]/2), (c[2]+d[2]/2, c[1]-d[1]/2), (c[2]+d[2]/2, c[1]+d[1]/2), (c[2]-d[2]/2, c[1]+d[1]/2)], d[0], m, b, c[0]); s.turn(k, c, r); return k
    # bryla obrotowa wzdluz osi: [(pozycja, promien)], od p w kierunku d
    def lathe(s, p, prof, m, n=12, d='z', side=None, start=0.):
        bm = bmesh.new(); rings = []
        for t, r in prof: rings.append([bm.verts.new((r*math.cos(start+i*math.tau/n), r*math.sin(start+i*math.tau/n), t)) for i in range(n)] if r > 1e-6 else [bm.verts.new((0, 0, t))])
        for a, c in zip(rings, rings[1:]):
            for i in range(n):
                q = [a[i % len(a)], a[(i+1) % len(a)], c[(i+1) % len(c)], c[i % len(c)]]; q = list(dict.fromkeys(q))
                if len(q) > 2: bm.faces.new(q)
        for g in (rings[0], rings[-1]):
            if len(g) > 2: bm.faces.new(g)
        M = {'z': Matrix.Identity(3), 'y': R3((-90, 0, 0)), 'x': R3((0, 90, 0))}[d] if isinstance(d, str) else Vector((0, 0, 1)).rotation_difference(Vector(d).normalized()).to_matrix()
        for v in bm.verts: v.co = M @ v.co+Vector(p)
        return s.bm(bm, m, side)
    def cyl(s, p, r, l, m, n=12, d='z', b=0.): return s.lathe(p, [(0, r-b), (b, r), (l-b, r), (l, r-b)] if b else [(0, r), (l, r)], m, n, d)
    def tube(s, p, r, ri, l, m, n=14, d='z', deep=None, inner='GunDark'):   # lufa z prawdziwym otworem z przodu
        deep = deep or min(l*.9, .05); c = Vector(p); return s.lathe(p, [(0, r), (l-.001, r), (l, r-.001), (l, ri), (l-deep, ri), (l-deep, 0)], m, n, d, side=lambda nn, q: inner if ((q-c).length < l-.0005 and _axd(q, c, d) < ri*1.02) else None)
    def wire(s, pts, r, m, n=6):   # drut albo pret przez punkty
        for a, b in zip(pts, pts[1:]): a, b = Vector(a), Vector(b); q = b-a; e = q.normalized()*r*.4; s.cyl(a-e, r, q.length+r*.8, m, n, tuple(q))
    def obj(s, col):   # B3 odbija lustrzanie, wiec sciany trzeba odwrocic
        me = bpy.data.meshes.new(s.name); p = Vector(s.pivot); me.from_pydata([B3(v-p) for v in s.v], [], [f[::-1] for f in s.f]);  names = list(dict.fromkeys(s.m))
        for n in names: me.materials.append(mat(n))
        for poly, n in zip(me.polygons, s.m): poly.material_index = names.index(n)
        me.validate(); me.update(); o = bpy.data.objects.new(s.name, me); o.location = B3(p); col.objects.link(o); return o
def _axd(q, c, d):
    a = {'z': Vector((0, 0, 1)), 'y': Vector((0, 1, 0)), 'x': Vector((1, 0, 0))}[d] if isinstance(d, str) else Vector(d).normalized(); w = q-c; return (w-a*w.dot(a)).length
ALL = {}
def link(parts, obs):   # czesc podpieta pod inna rusza sie razem z nia
    by = {p.name: o for p, o in zip(parts, obs)}
    for p, o in zip(parts, obs):
        if p.parent: o.parent = by[p.parent.name]; o.location = B3(Vector(p.pivot)-Vector(p.parent.pivot))
def weapon(name, *parts):
    col = bpy.data.collections.new(name); bpy.context.scene.collection.children.link(col); obs = [p.obj(col) for p in parts]; link(parts, obs); bpy.ops.object.select_all(action='DESELECT')
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, 'WP_'+name+'.fbx'), use_selection=True, object_types={'MESH'}, axis_forward='-Z', axis_up='Y', bake_space_transform=True, apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False)
    for o in obs: o.name = o.data.name = name+'_'+o.name   # zwalnia nazwe, zeby w kazdym pliku czesci nazywaly sie tak samo
    print('BRON', name, sum(len(p.f) for p in parts), [p.name for p in parts]); ALL[name] = obs
def arc(c, r, a0, a1, n): return [(c[0]+r*math.cos(math.radians(a0+(a1-a0)*i/n)), c[1]+r*math.sin(math.radians(a0+(a1-a0)*i/n))) for i in range(n+1)]
def guard(p, pts, w, t, m):   # kablak spustu: pasek o grubosci t wzdluz (z, y)
    for a, b in zip(pts, pts[1:]):
        d = Vector((b[0]-a[0], b[1]-a[1])); n = Vector((-d.y, d.x)).normalized()*t/2; e = d.normalized()*t*.35; p.prof([(a[0]-e.x-n.x, a[1]-e.y-n.y), (b[0]+e.x-n.x, b[1]+e.y-n.y), (b[0]+e.x+n.x, b[1]+e.y+n.y), (a[0]-e.x+n.x, a[1]-e.y+n.y)], w, m, .0006)
def serr(p, z0, z1, n, y0, y1, w, m, lean=.0):   # naciecia do odciagania, po obu stronach
    for i in range(n):
        z = z0+(z1-z0)*i/(n-1)
        for s in (-1, 1): p.prof([(z-.0011, y0), (z+.0011, y0), (z+.0011+lean, y1), (z-.0011+lean, y1)], .0012, m, 0, s*(w/2+.0003))
def screw(p, x, y, z, m='Steel', r=.0032): s = 1 if x > 0 else -1; p.cyl((x, y, z), r, .0014, m, 8, (s, 0, 0)); p.box((x+s*.0014, y, z), (.0004, r*1.5, .0008), 'GunDark', (U(0, 90), 0, 0), 0)
def trig(name, y, z, m='GunLight', h=.024, w=.006, curve=1): p = Part(name, (0, y, z)); p.prof([(z-.003, y+.002), (z+.004, y+.002), (z+.0045, y-.006), (z+.003*(1-curve)+.002, y-h*.55), (z+.006, y-h), (z+.003, y-h), (z-.002, y-h*.55), (z-.002, y-.006)], w, m, .0008); return p
def bullet(p, c, r, l, d=(0, 0, 1), tip='Copper', case='Brass'): d = Vector(d).normalized(); c = Vector(c); p.lathe(c, [(0, r*.96), (l*.05, r*1.04), (l*.1, r), (l*.62, r), (l*.64, r*.92)], case, 8, tuple(d)); p.lathe(c+d*l*.64, [(0, r*.92), (l*.2, r*.72), (l*.36, r*.2)], tip, 8, tuple(d))

# ================= PISTOLETY =================
def pistol45():   # stary wojskowy: kurek, drewniane okladki
    b = Part('Body'); s = Part('Slide', (0, .06, 0)); L = Part('Barrel', (0, .064, 0)); h = Part('Hammer', (0, .043, -.092)); m = Part('Magazine', (0, -.02, -.062)); sf = Part('Safety', (.013, .038, -.074)); rl = Part('SlideStop', (.013, .04, -.012))
    b.prof([(-.098, .04), (-.104, .03), (-.088, .018), (-.092, 0), (-.108, -.07), (-.062, -.078), (-.042, -.004), (-.036, .012), (.012, .016), (.02, .026), (.108, .027), (.108, .044), (-.098, .044)], .024, 'Gun', .0018)
    guard(b, [(-.043, .0)]+[(-.036, -.012), (-.012, -.0165), (.004, -.012), (.0125, .003), (.014, .02)], .010, .0036, 'Gun'); b.prof([(-.098, .045), (-.114, .04), (-.119, .031), (-.108, .027), (-.09, .02), (-.088, .04)], .012, 'Gun', .002)
    for x in (-1, 1):
        b.prof([(-.086, .008), (-.05, .008), (-.049, -.008), (-.067, -.07), (-.101, -.063), (-.088, -.005)], .006, 'Wood', .0018, x*.0132); screw(b, x*.016, .001, -.062); screw(b, x*.016, -.06, -.083)
        for i in range(5): b.box((x*.0163, -.016-i*.008, -.072-i*.0022), (.0006, .0012, .024), 'WoodDark', (0, 0, 0), 0)
    s.prof([(-.098, .0432), (.108, .0432), (.112, .048), (.112, .072), (.106, .076), (-.094, .076), (-.1, .07)], .024, 'GunLight', .003); serr(s, -.088, -.064, 8, .05, .071, .024, 'GunDark'); s.box((.0105, .069, -.012), (.006, .012, .046), 'GunDark', b=.0006); s.prof([(.094, .075), (.104, .075), (.1, .083)], .004, 'GunDark', .0004); s.box((0, .0785, -.086), (.015, .007, .009), 'GunDark', b=.0008); s.box((0, .0815, -.0905), (.004, .003, .001), 'Dot', b=0)
    L.tube((0, .0635, -.03), .0075, .0052, .1455, 'Steel'); L.cyl((0, .0635, .1045), .0095, .008, 'GunDark', 14, b=.001); L.cyl((0, .0515, .1), .0065, .0125, 'Gun', 10, b=.001); L.box((0, .0645, -.022), (.0165, .016, .032), 'Steel')
    h.prof([(-.095, .037), (-.088, .043), (-.09, .052), (-.101, .066), (-.108, .063), (-.107, .056), (-.1, .05)], .0065, 'GunDark', .0008); h.box((0, .0635, -.105), (.0085, .0035, .008), 'GunDark', (-35, 0, 0))
    m.prof([(-.081, .036), (-.052, .036), (-.0695, -.076), (-.101, -.07)], .013, 'Steel', .001); m.prof([(-.107, -.07), (-.066, -.0775), (-.0675, -.084), (-.109, -.0765)], .02, 'GunDark', .0015); bullet(m, (0, .039, -.079), .0056, .031)
    for i in range(4): m.cyl((.0062, -.002-i*.014, -.068-i*.0035), .002, .0006, 'GunDark', 6, 'x')
    sf.box((.0142, .039, -.066), (.004, .006, .018), 'GunDark', (12, 0, 0)); sf.cyl((.012, .038, -.074), .004, .005, 'GunDark', 8, 'x'); rl.box((.0138, .041, -.022), (.0035, .006, .026), 'GunDark', (-4, 0, 0)); rl.cyl((.012, .04, -.012), .0035, .005, 'GunDark', 8, 'x')
    weapon('Pistol45', b, s, L, h, trig('Trigger', .014, -.022, 'Steel', .02), m, sf, rl)
def service9():   # nowszy, dwurzedowy, z polimerem i latarka
    b = Part('Body'); s = Part('Slide', (0, .058, 0)); L = Part('Barrel', (0, .064, 0)); m = Part('Magazine', (0, -.02, -.066)); rl = Part('SlideStop', (.015, .043, -.03)); li = Part('Flashlight', (0, .022, .07))
    b.prof([(-.098, .044), (-.112, .036), (-.1, .022), (-.098, .006), (-.116, -.066), (-.114, -.072), (-.066, -.078), (-.062, -.07), (-.049, -.02), (-.044, .008), (-.034, .02), (.026, .022), (.03, .028), (.098, .028), (.098, .044)], .027, 'Polymer', .003); guard(b, [(-.046, -.002), (-.028, -.012), (.0, -.014), (.018, -.012), (.022, .004), (.028, .024)], .012, .004, 'Polymer')
    for i in range(6): b.box((0, -.012-i*.0095, -.0535-i*.0026), (.0285, .004, .006), 'Rubber', b=.001)
    for x in (-1, 1): b.prof([(-.094, .0), (-.06, .0), (-.074, -.06), (-.108, -.055)], .0014, 'Rubber', .0005, x*.0138)
    for i in range(4): b.box((0, .0262, .045+i*.013), (.02, .004, .006), 'GunDark', b=.0005)
    s.prof([(-.1, .0432), (.098, .0432), (.104, .05), (.104, .072), (.098, .0785), (-.096, .0785), (-.1, .073)], .0275, 'Gun', .0032); serr(s, -.09, -.064, 6, .05, .073, .0275, 'GunDark', .003); serr(s, .066, .086, 5, .05, .073, .0275, 'GunDark', .003); s.box((.0115, .071, -.012), (.0065, .013, .04), 'GunDark', b=.0006); s.box((0, .082, -.088), (.02, .007, .009), 'GunDark', b=.001); s.box((0, .0815, .094), (.0045, .0065, .007), 'GunDark', b=.0006); s.box((0, .0827, .0902), (.0024, .0024, .0006), 'Dot', b=0)
    for x in (-1, 1): s.box((x*.0062, .0827, -.0927), (.0024, .0024, .0006), 'Dot', b=0)
    L.tube((0, .064, -.03), .0078, .0048, .139, 'Steel'); L.box((0, .0655, -.018), (.018, .018, .03), 'Steel'); L.cyl((0, .0515, .02), .004, .083, 'GunDark', 8)
    m.prof([(-.09, .036), (-.056, .036), (-.075, -.074), (-.11, -.069)], .019, 'GunDark', .0015); m.prof([(-.118, -.071), (-.066, -.079), (-.066, -.088), (-.12, -.08)], .0265, 'Polymer', .002); bullet(m, (.003, .039, -.087), .0049, .029); bullet(m, (-.003, .032, -.088), .0049, .029)
    rl.box((.0152, .044, -.034), (.0035, .006, .026), 'GunDark'); li.box((0, .0135, .066), (.026, .019, .034), 'GunDark', b=.003); li.cyl((0, .0135, .083), .0115, .014, 'GunDark', 12, b=.0012); li.cyl((0, .0135, .0968), .009, .0006, 'Dot', 12); li.box((0, .0135, .0475), (.02, .008, .005), 'Rubber')
    t = trig('Trigger', .02, -.014, 'Polymer', .025, .007); weapon('Service9', b, s, L, t, m, rl, li)
def compact():   # maly pistolet kieszonkowy, lufa nieruchoma
    b = Part('Body'); s = Part('Slide', (0, .05, 0)); h = Part('Hammer', (0, .038, -.072)); m = Part('Magazine', (0, -.01, -.05)); sf = Part('Safety', (-.013, .055, -.064))
    b.prof([(-.078, .038), (-.086, .03), (-.074, .02), (-.075, .004), (-.086, -.052), (-.05, -.058), (-.036, -.004), (-.03, .012), (.012, .016), (.018, .024), (.052, .026), (.052, .038)], .021, 'Gun', .002); guard(b, [(-.036, -.001), (-.026, -.011), (-.006, -.0135), (.008, -.006), (.013, .018)], .009, .0034, 'Gun')
    for x in (-1, 1): b.prof([(-.073, .012), (-.04, .012), (-.039, -.004), (-.053, -.053), (-.0815, -.049), (-.073, .002)], .0055, 'ClothRed', .0018, x*.0115); screw(b, x*.0142, -.018, -.061)
    b.tube((0, .0535, -.02), .0066, .0042, .1, 'Steel', deep=.04)
    s.prof([(-.076, .0372), (.06, .0372), (.071, .046), (.071, .061), (.066, .065), (-.07, .065), (-.077, .058)], .021, 'GunLight', .003); serr(s, -.066, -.046, 7, .043, .06, .021, 'GunDark'); s.box((.0088, .059, -.008), (.006, .01, .03), 'GunDark', b=.0005); s.prof([(.054, .064), (.064, .064), (.062, .07)], .003, 'GunDark', .0003); s.box((0, .0667, -.064), (.011, .0055, .006), 'GunDark', b=.0006)
    h.prof([(-.075, .033), (-.068, .038), (-.07, .046), (-.08, .058), (-.086, .054), (-.08, .045)], .006, 'GunDark', .0008); m.prof([(-.066, .03), (-.043, .03), (-.053, -.056), (-.08, -.052)], .012, 'Steel', .001); m.prof([(-.09, -.05), (-.047, -.0565), (-.04, -.062), (-.044, -.0655), (-.088, -.0585)], .018, 'GunDark', .0016); bullet(m, (0, .032, -.064), .0045, .023)
    sf.box((-.0118, .056, -.058), (.003, .005, .015), 'GunDark', (-10, 0, 0)); sf.cyl((-.0125, .055, -.064), .0045, .004, 'GunDark', 8, 'x'); weapon('PistolCompact', b, s, h, trig('Trigger', .016, -.014, 'GunLight', .021), m, sf)
def revolver():
    Y = .054; b = Part('Body'); c = Part('Cylinder', (0, .043, .012)); cr = Part('Crane', (-.008, .022, .034)); h = Part('Hammer', (0, .034, -.05)); e = Part('Ejector', (0, .043, .012)); la = Part('Latch', (-.012, .045, -.032))
    # rama z otwartym oknem na bebenek
    b.prof([(-.052, .028), (-.05, .06), (-.03, .0745), (.052, .0745), (.052, .0665), (-.012, .0665), (-.012, .02), (.036, .02), (.036, .0665), (.052, .0665), (.052, .012), (-.018, .012), (-.034, .002), (-.046, .006)], .02, 'GunLight', .002)
    b.tube((0, Y+.004, .05), .0095, .0058, .118, 'GunLight'); b.prof([(.05, .066), (.166, .066), (.166, .0725), (.05, .0745)], .008, 'GunLight', .001); b.prof([(.052, .049), (.052, .031), (.13, .036), (.142, .049)], .0125, 'GunLight', .002); b.prof([(.148, .072), (.163, .072), (.161, .083), (.156, .083)], .0035, 'Red', .0004); b.box((0, .0765, -.03), (.013, .005, .008), 'GunDark', b=.0006)
    guard(b, [(-.034, .003), (-.026, -.0115), (-.008, -.0165), (.01, -.013), (.02, .0), (.024, .013)], .01, .0036, 'GunLight')
    b.prof([(-.048, .034), (-.066, .026), (-.064, .012), (-.054, -.004), (-.066, -.03), (-.088, -.062), (-.082, -.074), (-.05, -.074), (-.044, -.05), (-.036, -.02), (-.032, .004), (-.036, .02)], .025, 'Wood', .005, taper=lambda y, z: .8 if y < 0 and False else 1)
    for x in (-1, 1): screw(b, x*.0125, -.03, -.055, 'Brass', .004)
    # bebenek z szescioma gniazdami
    k = 6; c.lathe((0, .043, -.0095), [(0, .0165), (.0015, .019), (.041, .019), (.0432, .0175)], 'Gun', 18)
    for i in range(k):
        a = math.tau*i/k+math.pi/2; x, y = .0124*math.cos(a), .043+.0124*math.sin(a); c.cyl((x, y, .0334), .0052, .0006, 'GunDark', 10); c.lathe((x, y, -.0103), [(0, .0054), (.0012, .0056)], 'Brass', 10); c.cyl((x, y, -.0106), .0018, .0004, 'Steel', 6); a += math.pi/k; c.box((.0186*math.cos(a), .043+.0186*math.sin(a), .021), (.0035, .006, .024), 'GunDark', (0, 0, math.degrees(a)), .0012)
    e.cyl((0, .043, -.0112), .006, .001, 'Steel', 6); e.cyl((0, .043, .034), .0032, .062, 'Steel', 8); e.cyl((0, .043, .094), .0045, .01, 'Steel', 10, b=.001)
    cr.box((-.002, .0315, .0365), (.0115, .026, .005), 'GunLight'); cr.box((-.002, .0195, .0415), (.0125, .0075, .015), 'GunLight', b=.0015)
    h.prof([(-.056, .03), (-.046, .034), (-.043, .05), (-.0365, .062), (-.045, .062), (-.052, .054), (-.063, .064), (-.068, .061), (-.06, .048)], .0075, 'GunDark', .001); la.box((-.0118, .045, -.034), (.004, .008, .016), 'GunDark', b=.0012)
    c.parent = e.parent = cr; weapon('Revolver', b, c, cr, e, h, trig('Trigger', .014, -.008, 'GunDark', .024), la)
def pipegun():   # samorobka z rury, jeden naboj
    b = Part('Body'); L = Part('Barrel', (0, .03, .02)); h = Part('Striker', (0, .055, -.05)); sh = Part('Round', (0, .055, -.01))
    b.prof([(-.07, .042), (-.066, .02), (-.072, .0), (-.096, -.066), (-.058, -.078), (-.034, -.012), (-.026, .012), (.11, .018), (.118, .036), (-.02, .04), (-.024, .046)], .027, 'WoodPale', .004); b.box((0, .052, -.045), (.026, .026, .04), 'Rust', b=.002); guard(b, [(-.03, .004), (-.02, -.012), (.006, -.0135), (.02, .0), (.024, .016)], .007, .003, 'RustB')
    for i in range(3): b.box((0, -.03-i*.012, -.0635-i*.0048), (.0295, .0115, .038), ['Tape', 'Cloth'][i % 2], (17, 0, U(-3, 3)), .002)
    for x in (-1, 1): screw(b, x*.0135, .055, -.053, 'Steel', .004); screw(b, x*.0135, .028, .016, 'Steel', .004)
    L.tube((0, .055, -.022), .0115, .0085, .19, 'Rust', 12); L.tube((0, .055, -.0215), .0135, .012, .03, 'RustB', 8, deep=.002, inner='RustB'); L.prof([(.0, .046), (.03, .046), (.026, .026), (.012, .026)], .012, 'RustB', .002)
    for z in (.075, .092): L.tube((0, .055, z), .0135, .0118, .009, 'Steel', 12, deep=.002, inner='Steel'); L.box((0, .0705, z+.0045), (.007, .006, .0075), 'Steel', b=.0008)
    L.box((0, .0705, .158), (.003, .009, .006), 'Copper', b=.0005); h.cyl((0, .055, -.094), .0042, .05, 'Steel', 8); h.cyl((0, .055, -.1), .0085, .012, 'RustB', 8, b=.0015)
    for i in range(6): h.tube((0, .055, -.087+i*.0036), .0072, .0052, .0017, 'Steel', 8, deep=.0008, inner='Steel')
    h.wire([(.0055, .055, -.094), (.022, .06, -.091)], .0022, 'Steel'); bullet(sh, (0, .055, -.02), .008, .05, tip='Shell', case='Brass'); weapon('PipePistol', b, L, h, trig('Trigger', .014, -.006, 'RustB', .021, .005, 0), sh)

# ================= DLUGA BRON =================
def pump():   # strzelba powtarzalna
    b = Part('Body'); p = Part('Pump', (0, .052, .2)); bo = Part('Bolt', (.01, .083, .0)); ca = Part('ShellLift', (0, .046, -.03)); sh = Part('Shell', (0, .048, .02))
    b.prof([(-.085, .05), (-.1, .092), (-.088, .1), (.085, .1), (.085, .042), (.04, .038), (-.06, .034)], .034, 'Gun', .004); guard(b, [(-.056, .036), (-.05, .016), (-.03, .008), (-.004, .009), (.012, .022), (.014, .038)], .013, .0042, 'Gun'); b.box((.0155, .083, -.005), (.005, .02, .07), 'GunDark', b=.001); b.box((0, .0385, .0), (.018, .004, .06), 'GunDark', b=.0008)
    b.tube((0, .083, .08), .0118, .0095, .43, 'GunLight', 16); b.cyl((0, .055, .08), .0112, .345, 'Gun', 14, b=.0015); b.cyl((0, .055, .42), .0128, .02, 'GunLight', 14, b=.002); b.prof([(.4, .093), (.4, .05), (.415, .047), (.418, .093)], .028, 'Gun', .004); b.lathe((0, .0955, .497), [(0, .001), (.0008, .0026), (.0036, .0026), (.0044, .001)], 'Brass', 8)
    b.prof([(-.082, .054), (-.09, .088), (-.12, .082), (-.16, .066), (-.21, .074), (-.4, .058), (-.405, -.068), (-.385, -.072), (-.2, .018), (-.166, .008), (-.146, -.012), (-.126, -.01), (-.118, .03)], .032, 'Wood', .006, taper=lambda z, y: 1+.22*max(0, min(1, (-.16-z)/.22))); b.prof([(-.4, .059), (-.418, .057), (-.42, -.069), (-.404, -.07)], .041, 'Rubber', .003)
    p.prof([(.125, .032), (.32, .032), (.327, .04), (.327, .064), (.318, .071), (.127, .071), (.12, .064), (.12, .04)], .04, 'Wood', .006)
    for i in range(8): p.box((0, .05, .145+i*.021), (.0412, .026, .0055), 'WoodDark', b=.001)
    for x in (-1, 1): p.box((x*.014, .063, .08), (.003, .009, .1), 'Steel', b=.0006)
    bo.box((.0135, .083, -.004), (.005, .0165, .062), 'Steel', b=.0015); bo.box((.018, .083, -.022), (.004, .006, .01), 'GunDark'); ca.box((0, .0425, -.002), (.015, .003, .056), 'Steel', (-3, 0, 0)); shell(sh, (0, .05, -.012), .0092, .062)
    weapon('PumpShotgun', b, p, bo, ca, trig('Trigger', .036, -.026, 'GunDark', .022), sh)
def shell(p, c, r, l): p.lathe(c, [(0, r*.9), (.0012, r*1.1), (.0026, r*1.1), (.003, r), (l*.28, r)], 'Brass', 10); p.lathe((c[0], c[1], c[2]+l*.28), [(0, r*.97), (l*.68, r*.97), (l*.72, r*.7)], 'Shell', 10)
def sawedoff():   # ucieta dwururka, lufy sie lamia
    b = Part('Body'); L = Part('Barrels', (0, .038, .052)); hs = [Part('Hammer'+n, (x, .06, -.052)) for n, x in (('Left', -.013), ('Right', .013))]; le = Part('Lever', (0, .083, -.045)); s1 = Part('ShellLeft', (-.0118, .07, .0)); s2 = Part('ShellRight', (.0118, .07, .0)); ts = [trig(n, .028, z, 'Steel', .021, .005) for n, z in (('TriggerFront', -.012), ('TriggerBack', -.03))]
    b.prof([(-.08, .05), (-.072, .08), (-.01, .0855), (-.006, .046), (.062, .042), (.062, .03), (-.03, .026), (-.072, .03)], .04, 'Steel', .003); guard(b, [(-.062, .03), (-.055, .01), (-.034, .001), (-.008, .001), (.008, .012), (.012, .03)], .011, .0036, 'Steel')
    b.prof([(-.074, .034), (-.07, .078), (-.096, .072), (-.128, .046), (-.16, .0), (-.182, -.05), (-.17, -.068), (-.142, -.062), (-.128, -.04), (-.112, -.004), (-.094, .024)], .034, 'Wood', .007)
    for i in range(4): b.box((0, .001-i*.012, -.1385-i*.0062), (.0365, .0115, .041), ['Leather', 'WoodDark'][i % 2], (28, 0, U(-3, 3)), .003)
    for x in (-1, 1): b.prof([(-.068, .042), (-.02, .042), (-.012, .056), (-.03, .072), (-.066, .068)], .002, 'GunLight', .0006, x*.0205); screw(b, x*.0214, .056, -.032); screw(b, x*.0195, .038, .052, 'GunLight', .005)
    for x in (-1, 1): L.tube((x*.0118, .07, -.006), .0128, .0098, .266, 'Gun', 14); L.cyl((x*.0118, .07, -.0065), .0102, .0008, 'GunDark', 12)
    L.prof([(-.004, .0815), (.258, .08), (.258, .076), (-.004, .076)], .007, 'Gun', .001); L.prof([(.03, .06), (.05, .034), (.062, .042), (.062, .06)], .014, 'Steel', .001); L.prof([(.058, .046), (.068, .034), (.18, .044), (.19, .056), (.186, .068), (.058, .068)], .038, 'Wood', .006); L.lathe((0, .083, .25), [(-.003, .001), (-.002, .0026), (.002, .0026), (.003, .001)], 'Brass', 8)
    for i in range(3): L.box((U(-.012, .012), .07+U(-.01, .01), .2596), (.004, .002, .001), 'Steel', (0, 0, U(0, 90)), 0)
    for q, x in zip(hs, (-.013, .013)): q.prof([(-.058, .054), (-.047, .056), (-.044, .074), (-.03, .087), (-.036, .092), (-.05, .087), (-.066, .1), (-.071, .097), (-.058, .078)], .007, 'GunLight', .001, x)
    le.box((0, .0862, -.05), (.011, .004, .034), 'GunLight', b=.0012); le.box((.006, .0868, -.068), (.014, .005, .008), 'GunLight', (0, 25, 0)); shell(s1, (-.0118, .07, -.0075), .0092, .062); shell(s2, (.0118, .07, -.0075), .0092, .062)
    weapon('SawedOff', b, L, *hs, *ts, le, s1, s2)
def hunting():   # sztucer mysliwski z luneta
    b = Part('Body'); bo = Part('Bolt', (0, .078, -.03)); m = Part('Magazine', (0, .03, .035)); sc = Part('Scope', (0, .12, .02)); sf = Part('Safety', (.013, .084, -.088)); ro = Part('Round', (0, .068, .02))
    b.prof([(-.42, .066), (-.422, -.058), (-.405, -.062), (-.21, .014), (-.17, .004), (-.146, -.026), (-.118, -.03), (-.11, -.006), (-.098, .026), (-.05, .034), (.12, .034), (.3, .046), (.34, .056), (.336, .066), (.1, .07), (-.09, .07), (-.12, .062), (-.17, .046), (-.21, .058), (-.3, .078), (-.38, .076)], .036, 'WoodDark', .007, taper=lambda z, y: 1+.14*max(0, min(1, (-.16-z)/.2))-.25*max(0, min(1, (z-.1)/.22))); b.prof([(-.42, .067), (-.436, .065), (-.438, -.058), (-.42, -.059)], .04, 'Rubber', .003)
    for i in range(5):
        for x in (-1, 1): b.box((x*.0184, -.0-i*.007, -.128-i*.002), (.0008, .0014, .026), 'GunDark', (22, 0, 0), 0)
    b.prof([(-.098, .064), (-.098, .078), (-.088, .086), (-.02, .078), (-.02, .069), (.062, .069), (.062, .092), (.112, .092), (.118, .064)], .029, 'Gun', .003); b.lathe((0, .078, .1), [(0, .0148), (.04, .0135), (.09, .0105), (.42, .0085), (.4215, .0075), (.4215, .0042), (.38, .0042), (.38, 0)], 'Gun', 14, side=lambda n, q: 'GunDark' if q.z > .47 and _axd(q, Vector((0, .078, 0)), 'z') < .0043 else None); guard(b, [(-.082, .03), (-.076, .012), (-.054, .004), (-.03, .006), (-.018, .02), (-.016, .034)], .012, .0038, 'Gun'); b.box((0, .0925, .496), (.0035, .01, .012), 'Gun', b=.0006)
    for z in (-.06, .09): b.box((0, .093, z), (.016, .012, .014), 'GunDark', b=.0012)
    bo.lathe((0, .078, -.108), [(0, .007), (.002, .0092), (.016, .0092), (.018, .0078), (.16, .0078), (.162, .006)], 'Steel', 12); bo.wire([(.006, .078, -.087), (.026, .068, -.088), (.042, .05, -.09)], .0038, 'Steel', 8); bo.lathe((.043, .049, -.09), [(-.0075, .002), (-.005, .0068), (0, .0082), (.005, .0068), (.0075, .002)], 'GunDark', 10, (.6, -.7, -.05)); bo.cyl((0, .078, -.114), .004, .008, 'GunLight', 8)
    m.prof([(-.004, .06), (.072, .064), (.075, .018), (-.001, .014)], .018, 'GunDark', .0015); m.box((0, .013, .037), (.024, .005, .084), 'Gun', (-3, 0, 0), .0015); bullet(m, (0, .062, -.0), .0052, .068); bullet(ro, (0, .076, -.0), .0052, .068)
    sc.lathe((0, .124, -.13), [(0, .015), (.002, .0175), (.05, .0175), (.066, .0128), (.19, .0128), (.225, .021), (.28, .021), (.282, .0195), (.282, .018), (.272, .018), (.272, 0)], 'GunDark', 16, side=lambda n, q: 'Glass' if q.z > .1415 and n.z > .9 and _axd(q, Vector((0, .124, 0)), 'z') < .015 else None); sc.cyl((0, .124, -.1305), .0142, .0008, 'Glass', 14); sc.cyl((0, .134, .0), .009, .014, 'GunDark', 12, 'y', .001); sc.cyl((.01, .124, .0), .009, .014, 'GunDark', 12, 'x', .001)
    for z in (-.06, .09): sc.tube((0, .124, z-.007), .0158, .0128, .014, 'Gun', 12, deep=.003, inner='Gun'); sc.box((0, .105, z), (.014, .014, .014), 'Gun', b=.0012)
    sf.box((.0145, .087, -.09), (.005, .005, .014), 'GunLight', (18, 0, 0)); weapon('HuntingRifle', b, bo, m, sc, sf, trig('Trigger', .034, -.048, 'Steel', .023), ro)
def smg():   # maly pistolet maszynowy ze skladana kolba
    b = Part('Body'); bo = Part('Bolt', (0, .092, .02)); m = Part('Magazine', (0, -.03, -.03)); st = Part('Stock', (0, .058, -.132)); s2 = Part('StockPlate', (0, .058, -.3)); se = Part('Selector', (-.017, .03, -.045))
    b.prof([(-.13, .04), (-.13, .098), (-.122, .104), (.118, .104), (.128, .096), (.128, .05), (.116, .036), (-.004, .034), (-.01, .026), (-.052, .026), (-.06, .034)], .042, 'Gun', .004); b.prof([(-.056, .03), (-.008, .03), (-.014, -.066), (-.058, -.066)], .032, 'Polymer', .005)
    for i in range(6):
        for x in (-1, 1): b.box((x*.0163, .008-i*.011, -.035), (.0012, .0045, .032), 'Rubber', b=.0004)
    guard(b, [(-.012, .002), (.006, -.004), (.026, -.002), (.036, .012), (.038, .036)], .011, .0036, 'Gun'); b.tube((0, .078, .12), .0088, .0052, .075, 'GunLight', 14); b.cyl((0, .078, .124), .0145, .02, 'GunDark', 12, b=.0015); b.box((.0205, .082, .01), (.003, .019, .052), 'GunDark', b=.0008); b.box((0, .1045, .02), (.011, .002, .135), 'GunDark', b=.0004)
    for x in (-1, 1): [b.box((x*.0212, .068, -.1+i*.017), (.0012, .034, .005), 'GunDark', b=.0004) for i in range(4)]; b.prof([(.1, .102), (.118, .102), (.115, .12), (.106, .12)], .003, 'Gun', .0006, x*.009); b.prof([(-.122, .102), (-.104, .102), (-.108, .12), (-.118, .12)], .003, 'Gun', .0006, x*.009)
    b.box((0, .108, .11), (.003, .012, .004), 'Dot', b=.0004); b.box((0, .108, -.113), (.014, .01, .003), 'GunDark', b=.0004); bo.box((.0195, .082, .016), (.0035, .016, .034), 'Steel', b=.001); bo.cyl((0, .104, .034), .0048, .012, 'GunDark', 8, 'y'); bo.cyl((0, .115, .034), .0095, .008, 'GunDark', 12, 'y', .0015)
    m.prof([(-.05, .034), (-.015, .034), (-.0185, -.125), (-.0535, -.125)], .0185, 'GunDark', .0015); m.box((0, -.127, -.036), (.024, .006, .042), 'Gun', b=.0015); bullet(m, (0, .037, -.046), .0049, .029); [m.box((.0094, -.075-i*.012, -.0355), (.0008, .003, .02), 'GunLight', b=0) for i in range(4)]
    for x in (-1, 1): st.wire([(x*.0165, .058, -.13), (x*.0165, .058, -.3)], .0036, 'GunLight', 8); st.cyl((x*.013, .058, -.132), .0085, .008 if x > 0 else -.008, 'Gun', 10, 'x')
    s2.wire([(-.02, .058, -.3), (.02, .058, -.3)], .0042, 'GunLight', 8); s2.prof([(-.299, .064), (-.309, .06), (-.312, -.012), (-.304, -.016), (-.298, .05)], .03, 'GunDark', .002); se.cyl((-.0215, .03, -.045), .0045, .0055, 'GunLight', 8, 'x'); se.box((-.0222, .03, -.038), (.003, .0045, .017), 'GunLight', b=.0006)
    s2.parent = st; weapon('Smg', b, bo, m, st, s2, trig('Trigger', .03, .008, 'GunDark', .025), se)

# ================= NOZE =================
def blade(p, back, edge, w, m='Blade', ed=.32, y=0, e2='Edge'):
    """back i edge: punkty (z, y) od nasady do czubka. Klin: gruby grzbiet, ostra krawedz, jasny pas szlifu."""
    n = 12
    def at(l, t):
        d = [0]; [d.append(d[-1]+math.dist(a, b)) for a, b in zip(l, l[1:])]; s = t*d[-1]
        for i in range(len(l)-1):
            if s <= d[i+1]+1e-9: k = (s-d[i])/(d[i+1]-d[i]); return (l[i][0]+(l[i+1][0]-l[i][0])*k, l[i][1]+(l[i+1][1]-l[i][1])*k)
        return l[-1]
    ts = sorted(set([i/n for i in range(n+1)])); rows = []; bm = bmesh.new()
    for t in ts:
        a, b = at(back, t), at(edge, t); q = (b[0]+(a[0]-b[0])*ed, b[1]+(a[1]-b[1])*ed); th = w/2*(1 if t < .8 else 1-(t-.8)/.2*.75); rows.append([bm.verts.new((s*x, c[1], c[0])) for s, x, c in ((-1, th, a), (1, th, a), (1, th*.82, q), (0, 0, b), (-1, th*.82, q))])
    kind = {}
    for r0, r1 in zip(rows, rows[1:]):
        for i in range(5):
            q = list(dict.fromkeys([r0[i], r0[(i+1) % 5], r1[(i+1) % 5], r1[i]])); f = bm.faces.new(q); kind[f] = i in (2, 3)
    bm.faces.new(rows[0]); bm.faces.new(rows[-1]); edge_c = [f.calc_center_median().copy() for f, k in kind.items() if k]
    return p.bm(bm, m, side=lambda nn, c: e2 if min((c-e).length for e in edge_c) < 1e-6 else None)
def hiltwrap(p, y0, y1, n, wx, wz, ms, cz=0, tilt=9):
    for i in range(n): y = y0+(y1-y0)*(i+.5)/n; p.box((0, y, cz), (wx, abs(y1-y0)/n*1.12, wz), ms[i % len(ms)], (U(-2, 2)+tilt, 0, U(-3, 3)), .002)
def hunter():   # nóż mysliwski, drewno i mosiadz
    h = Part('Handle'); b = Part('Blade', (0, .062, 0)); blade(b, [(-.013, .058), (-.013, .15), (-.008, .19), (.012, .228)], [(.013, .062), (.016, .12), (.018, .17), (.012, .228)], .0052); b.box((0, .06, 0), (.0045, .02, .02), 'Blade'); [b.box((0, .075+i*.006, -.0135), (.0056, .003, .003), 'GunDark', b=0) for i in range(4)]
    h.prof([(-.015, .052), (-.0165, .02), (-.014, -.02), (-.019, -.058), (.012, -.062), (.0165, -.045), (.012, -.018), (.0165, .012), (.014, .052)], .023, 'Wood', .005); h.box((0, .057, .002), (.026, .011, .046), 'Brass', b=.003); h.box((0, -.061, -.004), (.024, .008, .034), 'Brass', b=.003); [h.cyl((-.0122, y, -.001), .0035, .0244, 'Brass', 8, 'x') for y in (.03, -.005, -.038)]; weapon('HuntingKnife', h, b)
def kitchen():
    h = Part('Handle'); b = Part('Blade', (0, .06, 0)); blade(b, [(-.012, .06), (-.012, .2), (-.007, .245), (.004, .268)], [(.034, .062), (.034, .12), (.03, .18), (.004, .268)], .0036, ed=.22); b.box((0, .062, .0), (.0036, .02, .022), 'Blade', b=.0008); h.prof([(-.013, .058), (-.013, -.045), (-.018, -.06), (.01, -.064), (.016, -.05), (.012, -.02), (.014, .05), (.01, .058)], .02, 'GunDark', .004); [h.cyl((-.0104, y, 0), .003, .0208, 'Steel', 8, 'x') for y in (.038, .0, -.038)]; h.box((0, .058, 0), (.0195, .008, .025), 'Steel', b=.002); weapon('KitchenKnife', h, b)
def machete():
    h = Part('Handle'); b = Part('Blade', (0, .07, 0)); blade(b, [(-.017, .068), (-.018, .25), (-.026, .4), (-.012, .47), (.01, .49)], [(.018, .072), (.021, .25), (.034, .39), (.036, .44), (.01, .49)], .0046, 'Steel', .2); [b.box((U(-.0005, .0005)+s*.0023, y, z), (.0006, U(.012, .03), U(.006, .014)), 'Rust', (U(-20, 20), 0, 0), 0) for s, y, z in ((1, .14, -.002), (1, .27, -.006), (-1, .2, .0), (-1, .36, -.004), (1, .39, .0))]
    b.box((0, .06, 0), (.0046, .03, .026), 'Steel', b=.0006); h.prof([(-.017, .066), (-.018, -.03), (-.024, -.062), (-.01, -.074), (.018, -.066), (.021, -.052), (.0135, -.034), (.016, .0), (.018, .066)], .024, 'WoodDark', .005); hiltwrap(h, -.03, .05, 6, .0275, .038, ['Cloth', 'Tape'], 0); weapon('Machete', h, b)
def folding():   # scyzoryk: ostrze sklada sie w rekojesc (obrot wokol X)
    h = Part('Handle'); b = Part('Blade', (0, .05, 0)); c = Part('Clip', (.0095, -.05, -.004)); blade(b, [(-.009, .053), (-.0095, .11), (-.004, .14), (.007, .152)], [(.0105, .058), (.0115, .1), (.011, .13), (.007, .152)], .0034); b.cyl((-.0017, .05, 0), .0095, .0034, 'Blade', 14, 'x'); b.cyl((-.0055, .068, -.0058), .0022, .011, 'GunDark', 8, 'x')
    for x in (-1, 1): h.prof([(-.0115, .054), (-.0135, .03), (-.012, -.03), (-.0085, -.056), (.008, -.056), (.0135, -.04), (.0105, -.01), (.013, .03), (.0105, .057), (0, .061)], .0055, 'Olive', .0018, x*.0052); h.cyl((x*.0078, .05, 0), .0052, .0011, 'Steel', 10, (x, 0, 0)); [h.cyl((x*.0078, y, 0), .0026, .0009, 'GunDark', 8, (x, 0, 0)) for y in (.02, -.044)]; [h.box((x*.0081, -.004-i*.0075, .0), (.0008, .003, .017), 'GunDark', (12, 0, 0), 0) for i in range(4)]
    h.box((0, -.002, -.0108), (.006, .1, .003), 'GunDark', b=.0006); c.prof([(-.007, -.052), (.0, -.052), (.0, .008), (-.004, .012), (-.007, .008)], .0014, 'Steel', .0004, .0118); c.box((.0095, -.049, -.0035), (.005, .006, .007), 'Steel', b=.0006); weapon('FoldingKnife', h, b, c)
def butterfly():   # dwie rekojesci krecone wokol ostrza
    b = Part('Blade', (0, .062, 0)); hs = [Part('HandleFront', (0, .058, .0068)), Part('HandleBack', (0, .058, -.0068))]; lt = Part('Latch', (0, -.062, .0068)); blade(b, [(-.0085, .064), (-.0095, .12), (-.006, .15), (.002, .172)], [(.0085, .068), (.0105, .12), (.0105, .148), (.002, .172)], .0036); b.box((0, .061, 0), (.0036, .018, .026), 'Blade', b=.001)
    for p, z in zip(hs, (.0068, -.0068)):
        for x in (-1, 1):
            p.prof([(z-.0058, .066), (z-.006, -.06), (z-.003, -.066), (z+.003, -.066), (z+.006, -.06), (z+.0058, .066)], .003, 'GunLight', .001, x*.0042); p.cyl((x*.0057, .058, z), .0036, .0012, 'Brass', 8, (x, 0, 0)); [p.cyl((x*.0056, .036-i*.018, z), .0032, .0004, 'GunDark', 8, (x, 0, 0)) for i in range(5)]
        p.box((0, -.0635, z), (.007, .004, .009), 'GunLight', b=.0006)
    lt.box((0, -.0695, .0), (.0045, .004, .02), 'Brass', b=.001); lt.box((0, -.066, .0072), (.004, .009, .004), 'Brass', b=.0008); lt.parent = hs[0]; weapon('ButterflyKnife', b, *hs, lt)
def shiv():   # szpikulec ze zlomu
    h = Part('Handle'); b = Part('Blade', (0, .05, 0)); blade(b, [(-.011, .02), (-.014, .09), (-.006, .13), (.004, .168)], [(.009, .02), (.013, .07), (.009, .115), (.004, .168)], .0042, 'Rust', .3, e2='Steel'); h.box((0, -.005, 0), (.018, .1, .022), 'WoodPale', b=.003); hiltwrap(h, -.05, .046, 8, .0235, .028, ['Cloth', 'ClothRed', 'Cloth'], 0, 14); h.box((.004, -.066, .006), (.003, .034, .014), 'Cloth', (12, 0, 14), .001); h.box((-.004, -.062, -.005), (.003, .028, .012), 'ClothRed', (-14, 0, -10), .001); h.wire([(.012, .044, -.012), (.012, .04, .014), (-.012, .036, .014), (-.012, .032, -.012), (.012, .028, -.012)], .0012, 'Steel', 5); weapon('ScrapShiv', h, b)
# ================= INNE BIALE =================
def bat():   # kij z gwozdziami
    b = Part('Bat'); n = Part('Nails', (0, .5, 0)); b.lathe((0, -.1, 0), [(0, .012), (.004, .0215), (.016, .0215), (.024, .014), (.2, .0135), (.36, .02), (.52, .0315), (.7, .034), (.735, .031), (.748, .018)], 'WoodPale', 12, 'y'); hiltwrap(b, -.07, .1, 9, .0315, .0315, ['Tape', 'Leather'], 0, 6)
    for i in range(2): b.tube((0, .4+i*.17, 0), .0347-(.0028 if i == 0 else 0), .03, .012, 'Rust', 12, 'y', deep=.001, inner='Rust')
    for i in range(11): a = i*2.4; y = .43+i*.0175; r = .03; d = Vector((math.cos(a), U(-.25, .25), math.sin(a))).normalized(); n.cyl((math.cos(a)*r, y, math.sin(a)*r), .0022, .042, 'Steel' if i % 3 else 'Rust', 6, tuple(d)); q = Vector((math.cos(a)*r, y, math.sin(a)*r))+d*.0415; n.cyl(q, .0052, .0018, 'Steel' if i % 3 else 'Rust', 8, tuple(d))
    weapon('NailBat', b, n)
def crowbar():
    b = Part('Bar'); pts = [(0, -.14, 0), (0, .37, 0), (0, .41, .008), (0, .435, .03), (0, .435, .056), (0, .42, .076)]; b.wire(pts, .0095, 'ClothRed', 6); b.prof([(.068, .432), (.084, .418), (.108, .376), (.104, .372), (.066, .412)], .021, 'Steel', .002); b.prof([(-.009, -.13), (.008, -.13), (.018, -.182), (.012, -.186), (-.004, -.16)], .021, 'Steel', .002); [b.box((U(-.001, .001), y, U(-.002, .002)), (.0197, U(.012, .03), .0172), 'Rust', (0, U(0, 60), 0), .001) for y in (.13, .26, .33)]; hiltwrap(b, -.06, .06, 6, .0235, .0235, ['Tape'], 0, 5); weapon('Crowbar', b)
def pipewrench():   # klucz nastawny: szczeka jezdzi po trzonku
    b = Part('Handle'); j = Part('Jaw', (0, .3, .0)); k = Part('Nut', (0, .285, .0)); b.prof([(-.013, -.13), (.013, -.13), (.014, .2), (.018, .235), (.018, .3), (-.03, .3), (-.034, .285), (-.03, .24), (-.014, .2)], .02, 'ClothRed', .004); b.prof([(-.034, .3), (.018, .3), (.012, .312), (-.03, .312)], .022, 'Steel', .0015); b.box((0, -.125, 0), (.021, .016, .02), 'GunDark', b=.004); [b.box((0, .3125, -.027+i*.007), (.021, .003, .003), 'GunDark', (45, 0, 0), 0) for i in range(6)]
    j.prof([(.0, .2), (.014, .2), (.014, .342), (.004, .368), (-.03, .372), (-.044, .36), (-.04, .347), (.0, .346)], .015, 'Steel', .002); [j.box((0, .3465, -.034+i*.007), (.0145, .003, .003), 'GunDark', (45, 0, 0), 0) for i in range(5)]; [j.box((0, .215+i*.008, .0145), (.012, .003, .002), 'GunDark', b=0) for i in range(11)]
    k.tube((0, .262, .007), .0175, .0085, .017, 'GunLight', 12, 'y', deep=.002, inner='GunLight'); [k.box((.0175*math.cos(i*math.tau/12), .2705, .007+.0175*math.sin(i*math.tau/12)), (.0014, .013, .0014), 'GunDark', b=0) for i in range(12)]; weapon('PipeWrench', b, j, k)
bpy.ops.wm.read_factory_settings(use_empty=True)
for f in (pistol45, service9, compact, revolver, pipegun, pump, sawedoff, hunting, smg, hunter, kitchen, machete, folding, butterfly, shiv, bat, crowbar, pipewrench): f()
x = 0
for n, obs in ALL.items():   # w pliku .blend bronie stoja obok siebie
    for o in obs:
        if not o.parent: o.location.x += x
    x += .25
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(os.path.dirname(os.path.abspath(__file__)), 'Weapons.blend')); print('DONE')
