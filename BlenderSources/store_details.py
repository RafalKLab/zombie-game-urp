# Dokladniejsze wersje rzeczy ze sklepu i drobiazgi do pomieszczen.
# Uruchomienie PO abandoned_store.py: blender -b -P store_details.py -- <folder na fbx>
import os, bmesh
_h = os.path.dirname(os.path.abspath(__file__)); _s = open(os.path.join(_h, 'abandoned_store.py'), encoding='utf-8').read(); __file__ = os.path.join(_h, 'abandoned_store.py')
exec(_s[:_s.index('\nstore()\n')])
random.seed(77)
PAL.update(PlasticA='CFC5AB', PlasticB='B4AA91', Screen='26302E', Chrome='A9AEAE', Ceramic='D9D6CB', CeramicB='C6C2B5', Cork='A98558', Folder='C49A55', BottleGreen='4E7A52', Blue='4A6E8C', BlueB='3D5C76', Amber='C98B3A', Rug='6E4038', RugB='8A5648', LeafDry='8A7B45')
LBL = ['BarnC', 'Leaf', 'Blue', 'HayB', 'PaperB', 'Amber']; F = .12
U = random.uniform; C = random.choice
# ---------- pomocnicze
def bev(p, c, d, m, rot=(0, 0, 0), b=.012):   # pudelko ze scietymi krawedziami
    b = min(b, min(d)*.45); R = Euler([math.radians(a) for a in rot]).to_matrix(); c = Vector(c); bm = bmesh.new()
    for x in (-1, 1):
        for y in (-1, 1):
            for z in (-1, 1):
                for k in range(3): v = [(x*d[0]/2), (y*d[1]/2), (z*d[2]/2)]; v = [q-(s*b if i != k else 0) for i, (q, s) in enumerate(zip(v, (x, y, z)))]; bm.verts.new(v)
    bmesh.ops.convex_hull(bm, input=bm.verts); bmesh.ops.dissolve_limit(bm, angle_limit=.02, verts=bm.verts, edges=bm.edges); bm.normal_update(); bm.verts.index_update()
    p.mesh([c+R @ v.co for v in bm.verts], [tuple(v.index for v in f.verts) for f in bm.faces], m); bm.free()
def tilt(p, k, c, rot):   # obraca wszystko dodane od wierzcholka k
    R = Euler([math.radians(a) for a in rot]).to_matrix(); c = Vector(c); p.v[k:] = [tuple(c+R @ (Vector(v)-c)) for v in p.v[k:]]
def cup(p, c, r, h, m, inside, n=9):   # puste naczynie
    p.cyl((c[0], c[1], c[2]+h/2), r*.88, h, m, n, r); p.cyl((c[0], c[1], c[2]+h-.002), r*.84, .01, inside, n)
FONT = bpy.data.fonts.load(os.path.join(_h, '..', 'Assets', 'Fonts', 'BebasNeue-Regular.ttf'))
AX = {'-y': ((1, 0, 0), (0, -1, 0)), '+y': ((-1, 0, 0), (0, 1, 0)), '-x': ((0, -1, 0), (-1, 0, 0)), '+x': ((0, 1, 0), (1, 0, 0))}
class On:   # rysowanie na scianie: u w prawo, v w gore, w od sciany
    def __init__(s, p, o, face): s.p = p; s.o = Vector(o); s.u, s.w = (Vector(q) for q in AX[face])
    def at(s, u, v, w): return s.o+s.u*u+Vector((0, 0, v))+s.w*w
    def box(s, u, v, w, du, dv, dw, m, r=0):   # r = przekrzywienie na scianie
        k = len(s.p.v); a = math.radians(r); R = lambda x, y: (x*math.cos(a)-y*math.sin(a), x*math.sin(a)+y*math.cos(a)); vs = []
        for x in (-1, 1):
            for y in (-1, 1):
                for z in (0, 1): q = R(x*du/2, y*dv/2); vs.append(s.at(u+q[0], v+q[1], w+z*dw))
        s.p.mesh(vs, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], m)
    def text(s, t, u, v, w, size, m, r=0):   # wysrodkowany napis
        cu = bpy.data.curves.new('t', 'FONT'); cu.body = t; cu.font = FONT; cu.size = size; cu.resolution_u = 2; cu.align_x = 'CENTER'; o = bpy.data.objects.new('t', cu); bpy.context.scene.collection.objects.link(o); bpy.context.view_layer.update(); me = o.to_mesh(); a = math.radians(r)
        vs = [(q.co.x, q.co.y-size*.35) for q in me.vertices]; s.p.mesh([s.at(u+x*math.cos(a)-y*math.sin(a), v+x*math.sin(a)+y*math.cos(a), w) for x, y in vs], [tuple(f.vertices) for f in me.polygons], m); o.to_mesh_clear(); bpy.data.objects.remove(o)
    def paper(s, u, v, w, du, dv, m='Paper', r=0, lines=4, head=None):
        s.box(u, v, w, du, dv, .004, m, r)
        if head: s.box(u, v+dv*.36, w+.004, du*.8, dv*.13, .002, head, r)
        for i in range(lines): s.box(u-du*U(0, .08), v+dv*(.18-i*.15), w+.004, du*U(.45, .75), .008, .002, 'Iron', r)
# ---------- towar
def goods(p, x, y, z, big=1.):
    k = random.random(); a = U(-35, 35); m = C(LBL)
    if k < .42: tin(p, x, y, z, U(0, 180) if random.random() < .4 else None)
    elif k < .66:   # karton z etykieta
        w, d, h = U(.1, .16), U(.05, .09), U(.15, .24); q = len(p.v); p.box((x, y, z+h/2), (w, d, h), m)
        for s in (-1, 1): p.box((x, y+s*d/2, z+h*.6), (w*.72, .004, h*.34), C(['Paper', 'HayB'])); p.box((x, y+s*d/2, z+h*.24), (w*.5, .004, h*.1), 'Paper')
        tilt(p, q, (x, y, z), (0, 0, a))
        if random.random() < .3: tilt(p, q, (x, y, z), (0, 90, 0)); lo = min(v[2] for v in p.v[q:]); p.v[q:] = [(v[0], v[1], v[2]-lo+z) for v in p.v[q:]]
    elif k < .85:   # butelka
        g = C(['BottleGreen', 'Amber', 'Blue']); q = len(p.v); p.cyl((x, y, z+.085), .036, .17, g, 8); p.cyl((x, y, z+.195), .036, .05, g, 8, .014); p.cyl((x, y, z+.24), .014, .045, g, 7); p.cyl((x, y, z+.265), .017, .02, 'BarnC', 7); p.cyl((x, y, z+.085), .038, .075, 'Paper', 8)
        if random.random() < .45: tilt(p, q, (x, y, z+.036), (90, 0, U(0, 180)))
    else: p.cyl((x, y, z+.055), .045, .11, 'Amber', 8); p.cyl((x, y, z+.12), .048, .025, C(['BarnC', 'Metal']), 8); p.cyl((x, y, z+.055), .047, .05, 'Paper', 8)
def carton(p, x, y, z, s=.4, r=0, open_=False):
    k = len(p.v); w, d, h = s, s*.8, s*.76; t = .012; A, B = 'Cardboard', 'CardboardB'
    if open_:
        for q in (-1, 1): p.ab(*sorted((q*w/2, q*(w/2-t))), -d/2, d/2, 0, h, A); p.ab(-w/2, w/2, *sorted((q*d/2, q*(d/2-t))), 0, h, B)
        p.ab(-w/2, w/2, -d/2, d/2, 0, .012, B)
        for i in range(5): p.box((U(-w*.28, w*.28), U(-d*.25, d*.25), h*U(.35, .62)), (w*.3, d*.3, .03), ['Paper', 'PaperB', 'CardboardB'], (U(-30, 30), U(-30, 30), U(0, 90)))
        for q in (-1, 1): a = U(18, 52); L = d*.48; b = math.radians(a); p.box((0, q*(d/2+L/2*math.cos(b)), h-L/2*math.sin(b)), (w*.98, L, .01), A, (-q*a, 0, 0))
        for q in (-1, 1): a = U(8, 62); L = w*.4; b = math.radians(a); p.box((q*(w/2+L/2*math.cos(b)), 0, h-L/2*math.sin(b)), (L, d*.96, .01), B, (0, q*a, 0))
    else:
        p.box((0, 0, h/2), (w, d, h), C([A, B])); p.box((0, 0, h+.001), (w*1.004, .006, .004), 'WoodDark'); p.box((0, 0, h+.003), (w*1.01, s*.13, .006), 'Paper')
        for q in (-1, 1): p.box((q*w/2, 0, h*.86), (.006, s*.13, h*.28), 'Paper')
    p.box((w*.2, -d/2, h*.62), (w*.34, .006, h*.28), 'Paper'); [p.box((w*.2, -d/2-.004, h*(.69-i*.07)), (w*(.26-.05*i), .003, .008), 'Iron') for i in range(3)]
    for i in (0, 1): p.box((-w*(.18+i*.13), -d/2, h*.55), (w*.03, .005, h*.2), 'WoodDark'); p.box((-w*(.18+i*.13), -d/2, h*.66), (w*.08, .005, h*.05), 'WoodDark', (0, 45, 0))
    tilt(p, k, (0, 0, 0), (0, 0, r)); shift_from(p, k, x, y, z)
def shift_from(p, k, x, y, z): p.v[k:] = [(a+x, b+y, c+z) for a, b, c in p.v[k:]]
def gondola(fill, broken=0):
    def f(p):
        p.ab(-1.5, 1.5, -.42, .42, .05, .16, 'ShelfB'); p.ab(-1.47, 1.47, -.38, .38, 0, .05, 'Iron'); p.ab(-1.5, 1.5, -.018, .018, .16, 1.85, 'ShelfA')
        for x in (-1.5, 0, 1.5):
            p.box((x, 0, .95), (.06, .1, 1.9), 'ShelfB')
            for s in (-1, 1): [p.box((x, s*.051, .3+i*.13), (.012, .004, .06), 'Iron') for i in range(12)]
        p.ab(-1.53, 1.53, -.1, .1, 1.85, 1.9, 'BarnB'); p.ab(-1.53, 1.53, -.112, .112, 1.872, 1.88, 'PaperB')
        for s in (-1, 1):
            for z in (.45, .92, 1.36, 1.72):   # rowki plecow
                for x in (-.75, .75): p.ab(x-.7, x+.7, *sorted((s*.018, s*.022)), z, z+.012, 'ShelfB')
            for k, z in enumerate((.2, .68, 1.14, 1.56)):
                for x in (-.75, .75):
                    d = .4 if k == 0 else .34
                    if random.random() < broken: p.box((x, s*.3, z-.12), (1.44, .36, .03), 'ShelfA', (s*U(20, 40), U(-8, 8), 0)); continue
                    p.box((x, s*(.02+d/2), z), (1.46, d, .03), 'ShelfA'); p.box((x, s*(.02+d), z+.005), (1.46, .018, .075), 'ShelfB'); p.box((x, s*(.031+d), z+.007), (1.44, .006, .046), 'PaperB')
                    if k:
                        for e in (-.7, .7): p.mesh([(x+e-.008, s*.03, z-.015), (x+e-.008, s*(d-.04), z-.015), (x+e-.008, s*.03, z-.12), (x+e+.008, s*.03, z-.015), (x+e+.008, s*(d-.04), z-.015), (x+e+.008, s*.03, z-.12)], [(0, 1, 2), (5, 4, 3), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], 'Metal')
                    for i in range(6):
                        if random.random() < .5: p.box((x-.6+i*.24+U(-.05, .05), s*(.036+d), z+U(-.004, .008)), (.075, .005, .05), C(['Paper', 'Paper', 'HayB', 'BarnC']), (0, U(-7, 7), 0))
                    n = 0
                    while random.random() < fill and n < 6: n += 1; goods(p, x+U(-.62, .62), s*U(.12, d-.08), z+.016)
    return f
def fallen(p):
    q = P('t'); gondola(.1, .35)(q); a = math.radians(74); c, s = math.cos(a), math.sin(a); p.v += [(x, y*c-z*s+.9, y*s+z*c+.38) for x, y, z in q.v]; p.mats = q.mats; p.m = q.m; p.f = q.f
    for i in range(20): goods(p, U(-1.6, 1.6), U(-1.7, .9), 0)
def rack(p):
    for x in (-1.2, 0, 1.2):
        for y in (-.28, .28): p.ab(x-.03, x+.03, y-.03, y+.03, 0, 2.3, 'BlueB'); p.box((x, y, .008), (.12, .12, .016), 'Metal'); [p.box((x, y+math.copysign(.031, y), .2+i*.17), (.018, .004, .05), 'Iron') for i in range(12)]
        for z in (.15, 1.2): p.beam((x, -.28, z), (x, .28, z+.45), .025, .025, 'BlueB'); p.beam((x, .28, z+.45), (x, -.28, z+.9), .025, .025, 'BlueB')
    for z in (.3, .95, 1.6, 2.25):
        for i in range(4): p.box((0, -.225+i*.15, z), (2.4, .142, .03), ['WoodGray', 'WoodGrayB'], (0, 0, U(-.3, .3)))
        for y in (-.3, .3): p.box((0, y, z-.03), (2.36, .03, .08), 'Amber')
        for x in (-.9, .3): p.box((x+U(0, .3), -.318, z-.03), (.16, .005, .055), 'Paper')
    p.beam((-1.2, .31, .3), (0, .31, 1.6), .03, .015, 'Metal'); p.beam((1.2, .31, .3), (0, .31, 1.6), .03, .015, 'Metal')
    carton(p, -.8, 0, .318, .42, 8); carton(p, .5, .02, .968, .36, -12, True); carton(p, -.55, .03, .968, .3, 22); carton(p, .85, 0, .318, .38, -6); carton(p, .78, .02, 2.268, .4, 14); goods(p, .1, -.1, .318); goods(p, .9, 0, 1.618); goods(p, .7, .1, 1.618)
    for x in (-.85, -.62): p.cyl((x, 0, 1.72), .1, .2, 'Metal', 10); p.cyl((x, 0, 1.72), .103, .12, C(LBL), 10); p.cyl((x, 0, 1.825), .09, .012, 'Chrome', 10)
    p.cyl((-.1, 0, 2.36), .13, .5, 'Sack', 9, rot=(0, 90, 8)); p.beam((-1.05, -.2, 1.62), (-.35, .1, 1.62), .06, .04, 'WoodB')
def keys(p, x, y, z, nx, ny, sx, sy, m, rot=(0, 0, 0), s=.82, h=.008):
    k = len(p.v)
    for i in range(nx):
        for j in range(ny): p.box((x+(i-(nx-1)/2)*sx, y+(j-(ny-1)/2)*sy, z), (sx*s, sy*s, h), m)
    return k
def checkout(p):   # kasa, 2.6 m wzdluz y
    p.ab(-.38, .38, -1.26, 1.26, 0, .08, 'Iron'); p.ab(-.42, .42, -1.3, 1.3, .08, .82, 'StoreC'); p.ab(-.45, .45, -1.32, 1.32, .3, .5, 'BarnA')
    for z in (.29, .51): p.ab(-.455, .455, -1.325, 1.325, z-.012, z+.012, 'Metal')
    for y in (-.65, 0, .65): [p.box((s*.421, y, .67), (.006, .012, .28), 'Iron') for s in (-1, 1)]
    bev(p, (0, 0, .85), (.92, 2.68, .06), 'Metal', b=.015)
    p.ab(-.3, .3, -1.2, .3, .878, .894, 'Iron'); [p.box((0, y, .888), (.64, .045, .02), 'Chrome') for y in (-1.23, .33)]; [p.box((0, -1.12+i*.115, .8945), (.598, .006, .003), 'Screen') for i in range(13)]
    for s in (-1, 1): p.box((s*.34, -.44, .9), (.025, 1.6, .04), 'Chrome')
    p.box((.02, .1, .91), (.58, .035, .035), 'BarnC', (0, 0, 8))   # deseczka miedzy zakupami
    p.box((0, .5, .885), (.36, .24, .012), 'Metal'); p.box((0, .5, .892), (.26, .16, .004), 'Screen'); [p.box((0, .5, .896), (.2, .008, .003), 'BarnC', (0, 0, a)) for a in (30, -30)]
    # kasa fiskalna z wysunieta szuflada
    k = len(p.v); bev(p, (0, .86, .935), (.46, .42, .1), 'Iron'); p.box((0, .635, .93), (.42, .012, .08), 'Metal')
    p.ab(-.19, .19, .44, .64, .895, .905, 'Metal'); [p.ab(x-.004, x+.004, .44, .64, .9, .94, 'Metal') for x in (-.19, -.095, 0, .095, .19)]; p.ab(-.2, .2, .43, .445, .89, .95, 'Metal'); p.box((-.05, .55, .912), (.07, .13, .004), 'Leaf', (0, 0, 7)); [p.cyl((.05+U(-.02, .1), .5+U(-.02, .1), .91), .011, .006, 'Amber', 7) for i in range(5)]
    bev(p, (0, .92, 1.03), (.42, .28, .1), 'PlasticB', (-10, 0, 0)); q = keys(p, -.06, .84, 1.085, 5, 4, .042, .036, 'Paper'); keys(p, .13, .84, 1.085, 2, 4, .046, .036, 'BarnC'); tilt(p, q, (0, .9, 1.06), (14, 0, 0))
    p.box((-.1, 1.02, 1.12), (.05, .04, .14), 'Iron'); bev(p, (-.1, .99, 1.26), (.27, .04, .19), 'Iron', (-14, 0, 0)); p.box((-.1, .967, 1.257), (.23, .006, .15), 'Screen', (-14, 0, 0)); p.beam((-.18, .957, 1.21), (-.06, .972, 1.31), .005, .003, 'Chrome'); p.beam((-.06, .972, 1.31), (-.03, .96, 1.24), .005, .003, 'Chrome')
    bev(p, (.13, 1.0, 1.11), (.13, .15, .1), 'PlasticA'); p.box((.13, .955, 1.19), (.08, .004, .09), 'Paper', (18, 0, 0)); p.box((.13, .91, 1.225), (.08, .06, .004), 'Paper', (-15, 0, 0)); tilt(p, k, (0, .85, .9), (0, 0, 6))
    p.cyl((-.36, .55, .96), .012, .16, 'Metal', 7); bev(p, (-.36, .53, 1.06), (.08, .05, .14), 'Iron', (-28, 0, 0)); p.box((-.36, .505, 1.09), (.06, .006, .04), 'BottleGreen', (-28, 0, 0)); keys(p, -.36, .49, 1.035, 3, 2, .018, .018, 'PaperB')
    # torby na haczykach
    p.beam((.36, 1.12, .88), (.36, 1.12, 1.2), .016, .016, 'Chrome'); p.beam((.36, 1.12, 1.19), (.36, 1.26, 1.19), .014, .014, 'Chrome'); [p.box((.36, 1.15+i*.025, 1.06), (.22, .008, .24), 'PaperB', (U(-3, 3), 0, U(-3, 3))) for i in range(4)]
    # numer kasy
    p.cyl((.47, .12, 1.18), .02, .72, 'Metal', 8); p.box((.47, .12, .84), (.07, .07, .02), 'Metal'); k = len(p.v); bev(p, (.47, .12, 1.6), (.34, .1, .28), 'BarnB', b=.02)
    for fc, y in (('-y', .069), ('+y', .171)): w = On(p, (.47, y, 1.6), fc); w.box(0, 0, 0, .28, .22, .004, 'PaperB'); w.text('OPEN', 0, .065, .006, .07, 'BarnB'); w.text(CHECK, 0, -.035, .006, .15, 'BarnB')
    tilt(p, k, (.47, .12, 1.5), (0, 9, 0))
    # drobne slodycze od strony klienta
    for i, z in enumerate((.56, .7)):
        p.box((-.5, -.75, z), (.13, .7, .012), 'ShelfA'); p.box((-.565, -.75, z+.025), (.008, .7, .05), 'Chrome'); [p.box((-.5, -1.04+j*.085, z+.035), (.07, .06, .055), C(LBL), (0, 0, U(-9, 9))) for j in range(8) if random.random() < .5]
    for y in (-1.1, -.4): p.box((-.5, y, .64), (.12, .012, .2), 'Metal')
def desk(p):
    bev(p, (0, 0, .745), (1.62, .78, .05), 'WoodB', b=.014); p.box((0, 0, .712), (1.54, .7, .016), 'WoodDark')
    for s in (-1, 1):
        x = s*.59; p.ab(x-.17, x+.17, -.3, .3, 0, .05, 'WoodDark'); p.ab(x-.19, x-.165, -.34, .34, .05, .71, 'WoodA'); p.ab(x+.165, x+.19, -.34, .34, .05, .71, 'WoodA'); p.ab(x-.17, x+.17, -.3, .34, .05, .71, 'WoodA')
        for i, (z, h) in enumerate(((.18, .25), (.41, .18), (.6, .16))):
            o = .13 if s < 0 and i == 2 else 0; bev(p, (x, -.35-o, z), (.33, .03, h-.012), 'WoodC', b=.008); p.box((x, -.367-o, z), (.27, .006, h-.07), 'WoodB')
            for e in (-.045, .045): p.box((x+e, -.38-o, z), (.012, .03, .012), 'Iron')
            p.box((x, -.396-o, z), (.12, .012, .016), 'Chrome')
            if o: p.ab(x-.15, x+.15, -.47, -.32, z-.06, z-.05, 'WoodA'); [p.ab(x+e*.15-.006, x+e*.15+.006, -.47, -.32, z-.06, z+.05, 'WoodA') for e in (-1, 1)]; p.box((x, -.4, z-.02), (.21, .1, .03), 'Paper', (4, 3, 6)); p.box((x+.05, -.41, z+.005), (.16, .1, .01), 'Folder', (6, 0, -12))
        p.cyl((x, -.372, .665), .009, .012, 'Chrome', 7, rot=(90, 0, 0))
    p.ab(-.4, .4, .28, .3, .2, .7, 'WoodDark'); p.box((0, .275, .45), (.7, .008, .4), 'WoodA')
    T = .77
    # komputer
    k = len(p.v); bev(p, (.3, .08, T+.06), (.44, .42, .11), 'PlasticA'); p.box((.3, -.132, T+.06), (.41, .006, .085), 'PlasticB'); p.box((.38, -.138, T+.075), (.16, .006, .022), 'Iron'); p.box((.38, -.142, T+.075), (.1, .004, .005), 'Screen'); p.box((.44, -.142, T+.062), (.022, .006, .008), 'PlasticA'); p.box((.38, -.138, T+.04), (.16, .006, .022), 'PlasticA'); bev(p, (.14, -.14, T+.06), (.03, .014, .03), 'PlasticA', b=.005); p.box((.185, -.137, T+.075), (.012, .004, .006), 'Leaf'); [p.box((.225, -.137, T+.03+i*.012), (.07, .004, .005), 'Iron') for i in range(6)]
    p.cyl((.3, .08, T+.125), .11, .02, 'PlasticB', 10); p.cyl((.3, .08, T+.145), .07, .03, 'PlasticB', 10)
    z = T+.335; bev(p, (.3, -.07, z), (.43, .09, .36), 'PlasticA', b=.02)   # obudowa z ramka
    def ring(y, w, h): return [(.3-w/2, y, z-h/2), (.3+w/2, y, z-h/2), (.3+w/2, y, z+h/2), (.3-w/2, y, z+h/2)]
    p.mesh(ring(-.03, .4, .34)+ring(.13, .36, .3)+ring(.27, .23, .19), [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (4, 5, 9, 8), (5, 6, 10, 9), (6, 7, 11, 10), (7, 4, 8, 11), (8, 9, 10, 11)], 'PlasticB')
    for i in range(4): [p.box((.3+s*(.193-i*.0028), .0+i*.024, z+.05), (.006, .009, .12), 'StoneB') for s in (-1, 1)]; p.box((.3, .0+i*.024, z+.166-i*.003), (.22, .009, .006), 'StoneB')
    [p.box((.3+e*.186, -.125, z+.012), (.03, .03, .29), 'PlasticB') for e in (-1, 1)]; [p.box((.3, -.125, z+.012+e*.137), (.4, .03, .026), 'PlasticB') for e in (-1, 1)]; p.mesh([(.3+x*.171, -.1165, z+.012+y*.125) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))]+[(.3, -.12, z+.012)], [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)], 'Screen')
    g = lambda u, v: (.3+u, -.122, z+.012+v)
    for q, r in (((.04, .03), (.15, .1)), ((.04, .03), (.12, -.06)), ((.04, .03), (-.03, .115)), ((.04, .03), (-.06, -.03)), ((.12, .083), (.09, .12)), ((-.03, -.005), (-.05, -.1))): p.beam(g(*q), g(*r), .004, .003, 'Chrome')
    [p.box((.4+i*.022, -.117, z-.15), (.013, .008, .009), 'Iron') for i in range(3)]; p.box((.16, -.117, z-.15), (.05, .004, .012), 'Chrome'); p.box((.47, -.142, z+.13), (.06, .004, .06), 'HayB', (0, -9, 0)); [p.box((.47, -.1455, z+.143-i*.014), (.036, .002, .004), 'Iron', (0, -9, 0)) for i in range(3)]
    p.beam((.3, .27, z-.05), (.36, .33, T+.02), .014, .014, 'Iron'); p.beam((.36, .33, T+.01), (.5, .385, T+.01), .014, .014, 'Iron'); p.beam((.5, .39, T), (.5, .39, .1), .014, .014, 'Iron'); tilt(p, k, (.3, .1, T), (0, 0, 9))
    # klawiatura i mysz
    k = len(p.v); bev(p, (.22, -.265, T+.014), (.42, .15, .026), 'PlasticA', b=.007)
    for r in range(4): [p.box((.075+i*.0235+r*.004, -.215-r*.028, T+.031), (.0195, .023, .01), 'PlasticB' if i in (0, 11) else 'Paper') for i in range(12) if (r, i) not in ((1, 4), (2, 8))]
    p.box((.2, -.327, T+.03), (.14, .02, .009), 'Paper'); [p.box((.39+i*.0, -.327, T+.03), (.05, .02, .009), 'PlasticB') for i in (0,)]; tilt(p, k, (.22, -.26, T), (0, 0, 5))
    p.box((.56, -.27, T+.002), (.18, .16, .004), 'BlueB', (0, 0, -6)); bev(p, (.56, -.27, T+.02), (.05, .085, .03), 'PlasticA', (0, 0, -14), .01); p.box((.553, -.297, T+.036), (.003, .032, .003), 'Iron', (0, 0, -14)); p.beam((.55, -.23, T+.01), (.5, -.12, T+.008), .006, .006, 'Iron')
    # telefon
    k = len(p.v); bev(p, (-.62, .18, T+.03), (.19, .2, .055), 'Iron', (6, 0, 0)); keys(p, -.59, .15, T+.062, 3, 4, .024, .024, 'PaperB'); p.box((-.59, .24, T+.07), (.075, .03, .006), 'Paper'); p.box((-.685, .18, T+.085), (.045, .2, .024), 'Iron'); [p.box((-.685, .18+s*.085, T+.068), (.05, .045, .04), 'Iron') for s in (-1, 1)]; p.beam((-.69, .09, T+.02), (-.74, -.03, T+.01), .01, .01, 'Iron'); tilt(p, k, (-.62, .18, T), (0, 0, 14))
    # kubek, dlugopisy, lampka, papiery
    cup(p, (-.06, .02, T), .042, .1, 'BarnC', 'WoodDark'); [p.beam(a, b, .01, .01, 'BarnC') for a, b in (((-.1, .02, T+.08), (-.13, .02, T+.075)), ((-.13, .02, T+.075), (-.13, .02, T+.035)), ((-.13, .02, T+.035), (-.1, .02, T+.025)))]
    cup(p, (-.02, .26, T), .036, .1, 'BlueB', 'Iron'); [p.beam((-.02+U(-.015, .015), .26, T+.05), (-.02+U(-.05, .05), .26+U(-.04, .04), T+.17), .008, .008, m) for m in ('HayB', 'BarnC', 'Iron', 'HayB')]
    p.cyl((-.32, .27, T+.012), .075, .024, 'BottleGreen', 10); p.beam((-.32, .27, T+.02), (-.38, .3, T+.26), .014, .014, 'Chrome'); p.beam((-.38, .3, T+.26), (-.29, .1, T+.4), .014, .014, 'Chrome'); p.cyl((-.28, .07, T+.37), .085, .1, 'BottleGreen', 10, .035, rot=(18, 0, 0)); p.cyl((-.275, .055, T+.322), .03, .03, 'PaperB', 8)
    for i in range(7): x, y, a = U(-.62, -.16), U(-.3, .02), U(-50, 50); p.box((x, y, T+.004+i*.003), (.2, .28, .003), ['Paper', 'PaperB'], (0, 0, a)); q = len(p.v); [p.box((x-.02, y+.09-j*.03, T+.0065+i*.003), (U(.08, .15), .006, .002), 'Iron') for j in range(6)]; tilt(p, q, (x, y, 0), (0, 0, a))
    p.box((-.5, -.2, T+.034), (.24, .31, .012), 'Folder', (0, 0, 11)); p.box((-.5, -.2, T+.043), (.2, .28, .006), 'Paper', (0, 0, 15)); p.box((-.36, -.1, T+.036), (.13, .013, .01), 'HayB', (0, 0, 40))
def filing(p):
    p.ab(-.235, .235, -.24, .28, 0, .05, 'Iron'); [p.ab(s*.225-.015, s*.225+.015, -.28, .28, .05, 1.3, 'StoneB') for s in (-1, 1)]; p.ab(-.24, .24, .265, .28, .05, 1.3, 'StoneB'); bev(p, (0, 0, 1.3), (.49, .58, .03), 'StoneB', b=.01); [p.ab(-.21, .21, -.27, .26, z-.01, z+.01, 'StoneB') for z in (.06, .43, .85)]
    for i in range(3):
        z = .245+i*.415; o = .26 if i == 2 else (.03 if i == 0 else 0); y = -.285-o; bev(p, (0, y, z), (.415, .025, .39), 'Metal', b=.008); p.box((0, y-.014, z), (.37, .004, .34), 'StoneB')
        p.box((0, y-.02, z+.1), (.12, .008, .055), 'Chrome'); p.box((0, y-.025, z+.1), (.1, .004, .038), 'Paper'); p.box((-.01, y-.028, z+.1), (.06, .002, .006), 'Iron'); [p.box((e, y-.03, z-.02), (.012, .03, .012), 'Chrome') for e in (-.065, .065)]; p.box((0, y-.045, z-.02), (.15, .012, .02), 'Chrome')
        if o > .1:
            [p.ab(s*.195-.006, s*.195+.006, y, .1, z-.17, z+.05, 'Metal') for s in (-1, 1)]; p.ab(-.19, .19, y, .1, z-.17, z-.16, 'Metal')
            for j in range(9): p.box((0, y+.04+j*.028, z-.02+U(-.01, .03)), (.33, .005, .27), C(['Folder', 'Folder', 'Paper', 'BlueB']), (U(-9, 9), 0, 0)); p.box((-.12+j*.03, y+.04+j*.028, z+.125), (.05, .006, .022), 'Paper')
    p.cyl((.17, -.302, 1.215), .01, .012, 'Chrome', 7, rot=(90, 0, 0)); p.box((-.03, .05, 1.335), (.26, .33, .04), 'Folder', (0, 0, 12)); p.box((-.02, .05, 1.362), (.23, .3, .016), 'Paper', (0, 0, 5)); p.box((.1, -.291, .6), (.1, .006, .07), 'Rust', (0, 0, 0))
def sink(p):
    p.cyl((0, .02, .03), .13, .06, 'CeramicB', 10); p.cyl((0, .02, .4), .085, .72, 'CeramicB', 10, .1); p.cyl((0, 0, .75), .12, .06, 'Ceramic', 10, .2)
    x, y0, y1 = .3, -.26, .2; hx, h0, h1 = .23, -.2, .08; z = .89
    o = [(-x+.05, y0, z), (x-.05, y0, z), (x, y0+.06, z), (x, y1, z), (-x, y1, z), (-x, y0+.06, z)]; i = [(-hx+.05, h0, z), (hx-.05, h0, z), (hx, h0+.06, z), (hx, h1, z), (-hx, h1, z), (-hx, h0+.06, z)]
    lo = [(a*.72, b*.72, .75) for a, b, c in o]; bo = [(a*.62, b*.6-.02, .79) for a, b, c in i]; n = 6; J = lambda a, b: [(a+k, a+(k+1) % n, b+(k+1) % n, b+k) for k in range(n)]
    p.mesh(o+i, J(0, n), 'Ceramic'); p.mesh(lo+o, J(0, n), 'Ceramic'); p.mesh(i+bo, J(0, n), 'CeramicB'); p.mesh(bo, [tuple(range(n))], 'CeramicB'); p.mesh(lo, [tuple(range(n))[::-1]], 'CeramicB')
    p.cyl((0, -.06, .793), .028, .008, 'Chrome', 9); p.cyl((0, -.06, .798), .016, .004, 'Iron', 8); p.box((.05, -.1, .8), (.1, .02, .003), 'Rust', (4, 0, 40))
    bev(p, (0, .14, .905), (.22, .06, .03), 'Chrome'); p.cyl((0, .14, .99), .016, .16, 'Chrome', 8); p.beam((0, .14, 1.06), (0, .02, 1.075), .026, .026, 'Chrome'); p.beam((0, .025, 1.075), (0, .02, 1.03), .024, .024, 'Chrome')
    for s, m in ((-1, 'Blue'), (1, 'BarnC')): p.cyl((s*.085, .14, .935), .014, .05, 'Chrome', 8); [p.box((s*.085, .14, .965), (.06, .012, .012), 'Chrome', (0, 0, a)) for a in (15, 105)]; p.cyl((s*.085, .14, .973), .009, .006, m, 7)
    bev(p, (.24, .13, .91), (.08, .055, .028), 'PaperB', (0, 0, 14)); p.cyl((0, .17, .55), .02, .3, 'Chrome', 8)
_cart, _dump, _bag, _pal, _lamp = cart_shop, dumpster, foodbag, pallet, lamp
def cart2(p):
    _cart(p); [p.box((x, .55, 1.04), (.13, .056, .056), 'BarnB') for x in (-.24, .24)]; bev(p, (0, .55, 1.045), (.13, .07, .07), 'HayB', b=.01); k = len(p.v)   # siedzisko
    [p.beam((-.26+i*.065, .4, .62), (-.26+i*.065, .34, .93), .01, .01, 'Metal') for i in range(9)]; p.beam((-.28, .34, .93), (.28, .34, .93), .018, .018, 'Metal'); p.box((0, .27, .64), (.5, .2, .02), 'BarnA')
    p.box((0, -.53, .8), (.36, .012, .16), 'BarnA', (9, 0, 0)); On(p, (0, -.54, .8), '-y').text('GOODS', 0, 0, .004, .11, 'Paper')
    for s in (-1, 1):
        for y in (.4, -.43): x = s*(.27 if y > 0 else .22); [p.box((x+e, y, .1), (.006, .05, .09), 'Chrome') for e in (-.026, .026)]; p.cyl((x, y, .06), .022, .05, 'Chrome', 7, rot=(0, 90, 0))
    [p.beam((-.2+i*.1, .3, .17), (-.18+i*.09, -.4, .18), .012, .012, 'Metal') for i in range(5)]
def basket2(p):
    for k in range(4):
        z = .065*k+.01; s = .5+.012*k; r = .35*s/.5; q = len(p.v)
        for a in (-1, 1):
            for h, t in ((.03, .04), (.135, .018), (.23, .03)): p.box((a*s*.5, 0, z+h), (.016, 2*r*.98, t), 'BarnA'); p.box((0, a*r, z+h), (s, .016, t), 'BarnA')
            if k == 3 or k == 0: [p.box((a*s*.5, -r+.05+i*.075, z+.13), (.014, .014, .2), 'BarnB') for i in range(int((2*r-.05)/.075))]; [p.box((-s/2+.05+i*.072, a*r, z+.13), (.014, .014, .2), 'BarnB') for i in range(int((s-.04)/.072))]
        p.box((0, 0, z+.01), (s, 2*r, .014), 'BarnB'); tilt(p, q, (0, 0, 0), (0, 0, U(-3, 3)))
    for a in (-1, 1): p.beam((-.24, 0, .44), (-.2, a*.24, .46), .014, .014, 'Iron'); p.beam((-.2, a*.24, .46), (.2, a*.24, .46), .02, .02, 'Iron'); p.beam((.2, a*.24, .46), (.24, 0, .44), .014, .014, 'Iron')
    p.box((.05, -.03, .235), (.2, .16, .004), 'Paper', (0, 0, 25)); goods(p, -.1, .08, .225)
def dump2(p):
    _dump(p)
    for s in (-1, 1): bev(p, (s*1.03, -.02, .75), (.12, .7, .16), 'BinGreenB'); p.box((s*1.095, -.02, .75), (.006, .5, .07), 'Iron'); p.box((s*.5, .585, 1.28), (.3, .06, .07), 'Iron'); p.beam((s*.45-.13, -.62, 1.02), (s*.45+.13, -.62, 1.02), .025, .025, 'Iron')
    p.box((0, -.64, 1.13), (2.06, .05, .06), 'BinGreenB'); p.box((-.3, -.585, .78), (.34, .008, .24), 'HayB', (6.5, 0, 0)); [p.box((-.3, -.592, .84-i*.05), (.26-.05*i, .006, .014), 'Iron', (6.5, 0, 0)) for i in range(4)]
    for x, z, w in ((.33, .3, .3), (-.82, .32, .22), (.8, .95, .18), (.2, 1.0, .16)): p.box((x, -.53-(z-.14)*.12, z), (w, .014, U(.06, .13)), 'Rust', (6.5, U(-9, 9), 0))
    for x, y, s in ((.72, -.05, .23), (.28, .12, .2)): p.cyl((x, y, 1.2), s, .2, 'Iron', 8, s*.5); p.cyl((x, y, 1.34), s*.22, .1, 'Iron', 7, s*.42); p.cyl((x, y, 1.3), s*.25, .02, 'HayB', 7)
    p.box((-1.2, -.5, .015), (.4, .3, .02), 'Cardboard', (0, 0, 24)); goods(p, .5, -.95, 0); goods(p, -.5, -.9, 0)
def bag2(p):
    _bag(p); [p.cyl((0, 0, .418+i*.018), .212, .016, 'HayB', 11) for i in range(2)]; p.beam((.1, -.21, .42), (.14, -.28, .3), .014, .014, 'HayB'); p.beam((.1, -.21, .42), (.05, -.28, .33), .014, .014, 'HayB')
    On(p, (0, -.279, .185), '-y').text('FOOD', 0, 0, .001, .085, 'BarnB'); [p.box((.262*math.cos(a), .262*math.sin(a), .15), (.006, .03, .27), 'SackB', (0, 0, math.degrees(a))) for a in (.6, 2.4, 3.6)]; p.box((.2, .14, .16), (.02, .12, .11), 'SackB', (0, 0, 36))
def pal2(p):
    _pal(p); [p.box((x, 0, .012), (.11, 1.1, .022), 'WoodGrayB') for x in (-.52, 0, .52)]; [p.box((0, y, .1), (1.18, .1, .02), 'WoodGray') for y in (-.5, 0, .5)]
    for i in range(6): [p.box((x+e, -.5+i*.2, .139), (.014, .014, .004), 'Iron') for x in (-.52, 0, .52) for e in (-.02, .02)]
def lamp2(p):
    _lamp(p); p.box((0, 0, .41), (.26, .26, .025), 'Metal'); [p.cyl((x, y, .43), .018, .05, 'Iron', 6) for x in (-.09, .09) for y in (-.09, .09)]; p.box((0, -.078, .85), (.08, .012, .24), 'Iron'); [p.cyl((0, 0, z), .085, .04, 'Iron', 8) for z in (1.4, 3.4)]; p.box((0, -1.7, 6.06), (.18, .5, .04), 'Metal', (10, 0, 0)); p.box((0, -.084, 1.75), (.2, .004, .28), 'Paper', (0, 5, 0)); [p.box((0, -.088, 1.8-i*.05), (.13, .003, .012), 'Iron', (0, 5, 0)) for i in range(4)]
def car2(A, B, hood):
    base = car(A, B, hood)
    def f(p):
        base(p)
        for s in (-1, 1):
            for y in (-1.32, 1.3):
                for i in range(9): a = math.pi*i/8; p.box((s*.878, y+.355*math.cos(a), .29+.355*math.sin(a)), (.05, .14, .035), B, (math.degrees(a)+90, 0, 0)) if math.sin(a) > -.1 and .29+.355*math.sin(a) > .24 else None
                p.cyl((s*.918, y, .29), .05, .02, 'Iron', 7, rot=(0, 90, 0)); [p.cyl((s*.918, y+.1*math.cos(a), .29+.1*math.sin(a)), .013, .012, 'Iron', 6, rot=(0, 90, 0)) for a in (0, 1.257, 2.513, 3.77, 5.027)]
            bev(p, (s*.94, -.62, 1.0), (.16, .09, .11), B, b=.02); p.box((s*.94, -.572, 1.0), (.13, .006, .08), 'Chrome'); p.box((s*.885, .4, .52), (.02, 2.3, .035), 'Iron'); p.box((s*.875, .55, .96), (.03, 1.9, .02), 'Iron')
            p.box((s*.58, -2.128, .62), (.29, .012, .18), 'Chrome'); p.box((s*.58, -2.137, .62), (.24, .01, .13), 'Paper'); p.box((s*.74, -2.09, .62), (.05, .06, .13), 'Amber'); p.box((s*.6, 2.142, .68), (.26, .01, .05), 'PaperB'); p.box((s*.36, .5, 1.36), (.24, .1, .13), 'WoodDark', (-12, 0, 0)); p.beam((s*.2, -.83, .985), (s*.52, -.72, 1.05), .014, .014, 'Iron')
        [p.box((0, -2.128, .565+i*.028), (.78, .012, .01), 'Chrome') for i in range(5)]; p.box((0, -2.187, .44), (.44, .012, .11), 'Paper'); p.box((0, 2.207, .46), (.44, .012, .11), 'Paper')
        On(p, (0, -2.194, .44), '-y').text(PLATE[hood], 0, 0, .002, .1, 'Iron'); On(p, (0, 2.214, .46), '+y').text(PLATE[hood], 0, 0, .002, .1, 'Iron')
        p.cyl((.5, 2.16, .27), .035, .2, 'Rust', 8, rot=(90, 0, 0)); p.beam((-.7, -.93, .95), (-.78, -.6, 1.75), .01, .01, 'Iron'); p.box((0, 1.98, .9), (.24, .05, .025), 'Chrome')
        p.box((0, -.68, 1.03), (1.36, .24, .12), 'Iron', (-8, 0, 0)); [p.box((-.36+.17*math.cos(a), -.5+.05*math.sin(a), 1.12+.15*math.sin(a)), (.09, .022, .022), 'Tire', (0, -math.degrees(a)-90, 0)) for a in [i*math.pi/5 for i in range(10)]]; p.beam((-.5, -.5, 1.12), (-.22, -.5, 1.12), .025, .025, 'Tire'); p.beam((-.36, -.5, 1.1), (-.36, -.62, 1.05), .03, .03, 'Tire')
        if hood: bev(p, (.05, -1.42, 1.0), (.42, .5, .1), 'Metal'); p.cyl((.05, -1.45, 1.07), .13, .06, 'Rust', 9); bev(p, (-.42, -1.62, 1.01), (.2, .24, .12), 'Iron'); [p.cyl((-.42+e, -1.62, 1.08), .02, .03, c, 7) for e, c in ((-.06, 'BarnC'), (.06, 'Chrome'))]; p.beam((-.42, -1.55, 1.08), (.0, -1.35, 1.07), .02, .02, 'BarnC'); p.beam((.3, -1.2, 1.03), (.42, -1.75, 1.0), .03, .03, 'Iron'); p.beam((.62, -1.75, .95), (.6, -1.2, 1.4), .015, .015, 'Metal')
        for i in range(12): p.box((U(-.6, .6), U(-.3, 1.1), 1.462), (.07, .05, .006), ['LeafDry', 'Rust', 'Leaf'], (U(-12, 12), U(-12, 12), U(0, 180)))
        for i in range(8): p.box((U(-.6, .6), U(-1.8, -1.0), .965 if not hood else .99), (.07, .05, .006), ['LeafDry', 'Rust'], (6, 0, U(0, 180)))
    return f
PLATE = {False: 'KT 482', True: 'BW 917'}

# ---------- nowe rzeczy
def vending(p):   # przod = -y
    p.ab(-.48, .48, -.36, .38, 0, .08, 'Iron'); bev(p, (0, .02, .98), (1., .78, 1.8), 'BarnA', b=.03); p.box((-.12, -.372, 1.12), (.66, .02, 1.3), 'Iron'); p.box((-.12, -.384, 1.12), (.6, .006, 1.24), 'Screen')
    for r in range(5): p.box((-.12, -.39, .62+r*.24), (.6, .02, .02), 'Chrome'); [goods_front(p, -.36+i*.12, -.395, .63+r*.24) for i in range(5) if random.random() < .35]
    p.box((.35, -.378, 1.3), (.2, .02, .5), 'Metal'); keys(p, 0, 0, 0, 0, 0, 1, 1, 'Paper'); [p.box((.31+c*.04, -.392, 1.3-r*.045), (.03, .01, .034), 'PaperB') for c in range(3) for r in range(4)]; p.box((.35, -.392, 1.42), (.14, .01, .06), 'Screen'); p.box((.35, -.392, 1.08), (.03, .01, .08), 'Iron'); p.box((-.12, -.385, .33), (.6, .02, .2), 'Iron'); p.box((-.1, -.41, .35), (.56, .015, .17), 'Metal', (-20, 0, 0))
    On(p, (0, -.372, 1.822), '-y').text('COLD DRINKS', 0, 0, .004, .1, 'Paper'); g = lambda x, z: (x, -.3885, z); [p.beam(g(-.05, 1.2), g(*q), .006, .004, 'Chrome') for q in ((.16, 1.5), (.1, .9), (-.3, 1.6), (-.38, 1.05), (-.1, .7))]
def goods_front(p, x, y, z): p.cyl((x, y, z+.055), .03, .11, C(LBL), 7)
def cooler(p):   # dystrybutor wody
    bev(p, (0, 0, .5), (.34, .34, 1.), 'PlasticA', b=.02); p.box((0, -.172, .72), (.26, .01, .3), 'PlasticB'); p.box((0, -.2, .6), (.24, .08, .02), 'Iron'); [p.box((e, -.2, .78), (.035, .05, .05), m) for e, m in ((-.06, 'Blue'), (.06, 'BarnC'))]; p.cyl((0, 0, 1.03), .09, .06, 'PlasticB', 10); p.cyl((0, 0, 1.12), .06, .1, 'Blue', 10, .13); p.cyl((0, 0, 1.32), .14, .3, 'Blue', 10); p.cyl((0, 0, 1.49), .14, .04, 'Blue', 10, .11); [p.cyl((0, 0, z), .145, .02, 'BlueB', 10) for z in (1.25, 1.38)]; p.cyl((.21, -.03, .75), .035, .3, 'Paper', 8)
def plant(p):
    p.cyl((0, 0, .15), .13, .3, 'Brick', 10, .18); p.cyl((0, 0, .3), .195, .05, 'BrickB', 10); p.cyl((0, 0, .325), .165, .01, 'WoodDark', 10); p.beam((0, 0, .3), (.04, .02, .95), .025, .025, 'WoodDark'); p.beam((.02, .01, .6), (-.16, .06, .85), .016, .016, 'WoodDark')
    for i in range(13): a = U(0, 6.28); z = U(.55, .98); L = U(.18, .32); q = Vector((.03, .02, z)); r = Vector((math.cos(a), math.sin(a), 0)); s = Vector((-math.sin(a), math.cos(a), 0))*.035; e = q+r*L*.6+Vector((0, 0, .04)); t = q+r*L-Vector((0, 0, U(.08, .22))); p.mesh([q, e+s, t, e-s], [(0, 1, 2, 3), (3, 2, 1, 0)], ['LeafDry', 'LeafDry', 'Rust'])
    [p.box((U(-.35, .35), U(-.35, .35), .006), (.1, .05, .004), 'LeafDry', (0, 0, U(0, 180))) for i in range(6)]
def lockers(p):   # szafki personelu, przod = -y
    for i in range(2):
        x = -.2+i*.4; p.ab(x-.195, x+.195, -.2, .22, .06, 1.85, 'BlueB'); o = i == 1; k = len(p.v); p.box((x, -.212, .955), (.37, .02, 1.74), 'Blue'); [p.box((x, -.224, 1.6+j*.035), (.2, .006, .012), 'Iron') for j in range(5)]; p.box((x+.13, -.232, 1.0), (.03, .025, .13), 'Chrome'); p.box((x, -.224, 1.42), (.11, .005, .05), 'Paper')
        if o: tilt(p, k, (x-.185, -.2, 0), (0, 0, -68)); p.ab(x-.18, x+.18, -.201, -.196, .09, 1.82, 'Iron'); p.box((x, -.2, 1.5), (.35, .02, .02), 'Blue'); p.box((x+.03, -.205, 1.2), (.2, .03, .5), 'Folder', (0, 4, 0)); p.box((x-.05, -.21, .17), (.13, .06, .1), 'WoodDark')
    p.ab(-.39, .39, -.18, .2, 0, .06, 'Iron'); carton(p, -.15, 0, 1.85, .34, 12); p.cyl((.2, 0, 1.94), .11, .18, 'HayB', 10, .08); p.cyl((.2, -.03, 1.88), .15, .015, 'HayB', 10)
def news(p):   # stojak na gazety, przod = -y
    [p.beam((s*.4, .16, 0), (s*.4, .02, 1.35), .03, .03, 'Iron') for s in (-1, 1)]; [p.beam((s*.4, -.2, 0), (s*.4, .06, .95), .025, .025, 'Iron') for s in (-1, 1)]
    for i in range(3): z = .35+i*.35; y = -.06+i*.05; p.box((0, y, z), (.8, .16, .015), 'Metal', (12, 0, 0)); p.box((0, y-.08, z+.05), (.8, .012, .07), 'Metal'); [(p.box((x, y+.0, z+.15+U(-.03, .02)), (.2, .014, .27), ['Paper', 'PaperB', C(LBL)], (-14, U(-5, 5), 0)), p.box((x, y-.01, z+.2), (.15, .012, .05), C(LBL), (-14, 0, 0))) for x in (-.27, 0, .27) if random.random() < .62]
    p.box((0, .02, 1.42), (.84, .025, .16), 'BarnA'); On(p, (0, .006, 1.42), '-y').text('NEWS', 0, 0, .002, .15, 'Paper'); [p.box((U(-.6, .6), U(-.7, -.3), .008+i*.004), (.22, .3, .004), ['Paper', 'PaperB'], (0, 0, U(0, 180))) for i in range(5)]
def dolly(p):   # wozek reczny, oparty
    k = len(p.v); [p.beam((s*.19, 0, .1), (s*.19, 0, 1.2), .03, .03, 'BarnC') for s in (-1, 1)]; [p.beam((-.19, 0, z), (.19, 0, z), .025, .025, 'BarnC') for z in (.35, .65, .95)]; p.beam((-.19, 0, 1.2), (-.12, .1, 1.32), .03, .03, 'BarnC'); p.beam((.19, 0, 1.2), (.12, .1, 1.32), .03, .03, 'BarnC'); p.beam((-.13, .1, 1.32), (.13, .1, 1.32), .035, .035, 'Tire'); p.box((0, -.12, .02), (.42, .26, .015), 'Metal'); [(p.cyl((s*.25, .08, .13), .13, .06, 'Tire', 10, rot=(0, 90, 0)), p.cyl((s*.285, .08, .13), .06, .012, 'Chrome', 8, rot=(0, 90, 0))) for s in (-1, 1)]; tilt(p, k, (0, 0, 0), (-10, 0, 0)); carton(p, 0, -.18, .04, .36, 5)
def mop(p):
    p.cyl((0, 0, .15), .15, .3, 'HayB', 10, .19); p.cyl((0, 0, .29), .17, .01, 'Screen', 10); [p.cyl((x, y, .02), .025, .03, 'Tire', 7) for x in (-.1, .1) for y in (-.1, .1)]; p.box((.02, .1, .33), (.24, .12, .07), 'Metal'); p.beam((.02, .02, .2), (.12, .32, 1.45), .028, .028, 'WoodB'); [p.beam((.02, .02, .3), (U(-.1, .1), U(-.12, .06), .12), .025, .025, 'PaperB') for i in range(8)]

# ---------- drobiazgi w pomieszczeniach: kazde pomieszczenie to osobny obiekt, bo ma wlasna jasnosc
def deadlamp(p, x, y, z, along='y', hang=0, tubes=2):   # stara jarzeniowka, nie swieci
    k = len(p.v); d = lambda a, b, c: (a, b, c) if along == 'x' else (b, a, c)
    p.box((x, y, z), d(1.25, .2, .05), 'PlasticB'); [p.box((x+(e*.61 if along == 'x' else 0), y+(0 if along == 'x' else e*.61), z-.04), d(.03, .17, .05), 'Metal') for e in (-1, 1)]
    for i in range(tubes): o = -.045+i*.09; q = (x, y+o, z-.05) if along == 'x' else (x+o, y, z-.05); p.cyl(q, .017, 1.16, 'Paper', 7, rot=(0, 90, 0) if along == 'x' else (90, 0, 0))
    if hang: q = -.6; c = (x+q, y, z) if along == 'x' else (x, y+q, z); tilt(p, k, c, (0, hang, 0) if along == 'x' else (-hang, 0, 0)); p.beam(c, (c[0], c[1], z+.18), .01, .01, 'Iron')
def switch(w, u, v=1.2): w.box(u, v, 0, .08, .12, .01, 'PlasticA'); w.box(u, v+.01, .01, .028, .045, .008, 'Paper')
def socket(w, u, v=.35): w.box(u, v, 0, .15, .08, .01, 'PlasticA'); [w.box(u+e, v, .01, .05, .05, .002, 'PlasticB') for e in (-.034, .034)]; [w.box(u+e+q, v, .012, .008, .012, .001, 'Iron') for e in (-.034, .034) for q in (-.01, .01)]
def door_sign(w, t, u, v, m='BarnB', wd=.7): w.box(u, v, 0, wd, .2, .012, m); w.box(u, v, .012, wd-.04, .16, .002, 'PaperB'); w.text(t, u, v, .016, .14, m)
def poster(w, u, v, top, big, m, r=0, wd=.62, h=.84): w.box(u, v, 0, wd, h, .005, 'Paper', r); w.box(u, v+h*.3, .005, wd*.92, h*.28, .002, m, r); w.text(top, u, v+h*.3, .009, h*.2, 'Paper', r); w.text(big, u, v-h*.08, .009, h*.36, m, r); [w.box(u, v-h*(.34+.06*i), .006, wd*(.6-.15*i), .012, .002, 'Iron', r) for i in range(2)]
def cork(w, u, v, du, dv, n): w.box(u, v, 0, du, dv, .02, 'WoodB'); w.box(u, v, .02, du-.07, dv-.07, .002, 'Cork'); [(w.paper(u-du*.36+(i % 4)*du*.24+U(-.02, .02), v+(dv*.2 if i < 4 else -dv*.21)+U(-.02, .02), .023, .17, .22, C(['Paper', 'PaperB', 'HayB']), U(-9, 9), 4, C([None, 'BarnC', 'Blue'])), w.box(u-du*.36+(i % 4)*du*.24, v+(dv*.2 if i < 4 else -dv*.21)+.09, .029, .016, .016, .01, 'BarnC')) for i in range(n)]
def pipe(p, pts, r=.03, m='Metal'): [p.beam(a, b, r*1.8, r*1.8, m) for a, b in zip(pts, pts[1:])]
def vent(w, u, v, a=.5, b=.3): w.box(u, v, 0, a, b, .02, 'Metal'); [w.box(u, v-b*.36+i*b*.12, .02, a*.86, b*.05, .008, 'Iron') for i in range(7)]
def extinguisher(p, x, y, z, w):
    p.cyl((x, y, z), .07, .4, 'BarnC', 10); p.cyl((x, y, z+.22), .07, .05, 'BarnC', 10, .03); p.cyl((x, y, z+.27), .02, .06, 'Iron', 8); p.box((x, y-.03, z+.31), (.02, .12, .02), 'Iron'); p.beam((x, y+.03, z+.28), (x-.06, y+.075, z), .016, .016, 'Tire'); p.cyl((x, y, z+.02), .072, .12, 'Paper', 10); w.box(0, .55, 0, .22, .22, .006, 'BarnC'); w.text('FIRE', 0, .55, .009, .1, 'Paper')
def camera(p, x, y, z, dx, dy): p.beam((x, y, z), (x+dx*.12, y+dy*.12, z-.04), .03, .03, 'Metal'); bev(p, (x+dx*.22, y+dy*.22, z-.1), (.1, .24, .1), 'PlasticA', (18, 0, math.degrees(math.atan2(-dx, dy))+180)); p.beam((x+dx*.31, y+dy*.31, z-.14), (x+dx*.34, y+dy*.34, z-.155), .055, .055, 'Screen')
def details():
    out = []
    def room(n): p = P('Details_'+n); out.append(p); return p
    # SALA (scianka x=5.9, zachod -13.81, tyl 19.81, przod .15)
    p = room('HallSigns'); names = ['BREAD & CEREAL', 'CANNED FOOD', 'DRINKS', 'SNACKS', 'HOUSEHOLD']
    for i, (x, t) in enumerate(zip((-9.3, -5.9, -2.5, .9, 4.2), names)):
        k = len(p.v); bev(p, (x, 6.6, 3.15), (1.5, .05, .46), 'BarnB', b=.01)
        for fc, y in (('-y', 6.574), ('+y', 6.626)): w = On(p, (x, y, 3.15), fc); w.box(0, 0, 0, 1.42, .38, .003, 'PaperB'); w.box(-.56, 0, .003, .27, .33, .003, 'BarnB'); w.text(str(i+1), -.56, 0, .008, .32, 'Paper'); w.text(t, .15, 0, .006, .17, 'BarnB')
        h = (0, 13, 0, 0, -9)[i]
        if h: tilt(p, k, (x-math.copysign(.65, h), 6.6, 3.38), (0, h, 0))
        for s in (-1, 1): z = 3.38 if not h or s == -math.copysign(1, h) else 3.8; p.beam((x+s*.65, 6.6, z), (x+s*.65, 6.6, 4.35), .012, .012, 'Iron')
    p = room('HallLamps')
    for x in (-9.4, -2.4, 4.3):
        for j, y in enumerate((4., 9.2, 14.4)): deadlamp(p, x, y, 3.95, 'y', 0 if (x, y) not in ((-9.4, 14.4), (-2.4, 4.), (4.3, 9.2)) else 34); [p.beam((x, y+e, 3.97), (x, y+e, 4.6), .008, .008, 'Iron') for e in (-.5, .5) if not ((x, y) in ((-9.4, 14.4), (-2.4, 4.), (4.3, 9.2)) and e > 0)]
    for a, b in (((-7.5, 5., 4.2), (-6.9, 5.3, 2.7)), ((.5, 15., 4.2), (.9, 14.8, 2.4)), ((4.2, 6.8, 4.2), (3.9, 6.9, 3.))): m = tuple((q+r)/2 for q, r in zip(a, b)); m = (m[0]-.2, m[1], m[2]); pipe(p, [a, m, b], .011, 'Iron')
    p = room('HallWalls'); w = On(p, (5.895, 0, 0), '-x')
    door_sign(w, 'STAFF ONLY', -8.1, 2.78, wd=.95); cork(w, -5.35, 1.72, 1.15, .74, 7); w.text('COMMUNITY BOARD', -5.35, 2.18, .004, .13, 'BarnB'); switch(w, -6.95); socket(w, -1.5); socket(w, -12.); extinguisher(p, 5.78, 9.6, .95, On(p, (5.895, 9.6, .95), '-x')); poster(w, -11.3, 1.9, 'SUPER', 'SALE', 'BarnC', 3); poster(w, -14.6, 1.9, 'FRESH', 'MILK', 'BlueB', -4); poster(w, -1.55, 1.95, 'TODAY', '-50%', 'BarnC', -2)
    pipe(p, [(5.86, 6.95, 1.27), (5.86, 6.95, 3.6), (5.86, .4, 3.6)], .014); w.box(-17., 1.7, 0, .5, .7, .12, 'Metal'); w.box(-17., 1.7, .12, .44, .64, .01, 'StoneB'); w.box(-17., 1.82, .13, .12, .12, .004, 'HayB'); pipe(p, [(5.85, 17., 2.05), (5.85, 17., 4.)], .02); camera(p, 5.88, 19.4, 3.7, -.7, -.7); camera(p, 5.88, .5, 3.4, -.7, .7)
    w = On(p, (-13.805, 0, 0), '+x'); poster(w, 6.5, 1.9, 'BIG', 'DEAL', 'HayB', 5); poster(w, 12.5, 1.9, 'FARM', 'EGGS', 'BottleGreen', -3); socket(w, 6.5); [w.paper(18.2+i*.3, 1.6+i*.05, 0, .21, .29, 'Paper', U(-6, 6), 5, 'BarnC') for i in range(3)]; vent(w, 18.4, 3.2)
    w = On(p, (0, 19.805, 0), '-y'); w.box(-6.5, 3.75, 0, 5.4, .36, .02, 'BarnB'); w.text('DAIRY  &  FROZEN', -6.5, 3.75, .023, .3, 'Paper'); w.box(2., 3.75, 0, 3., .36, .02, 'BarnB', -2.5); w.text('BAKERY', 2., 3.75, .024, .3, 'Paper', -2.5); poster(w, .2, 1.4, 'HOT', 'DOGS', 'BarnC', 6)
    w = On(p, (0, .155, 0), '+y'); w.box(4., 3.05, 0, .7, .26, .03, 'BottleGreen'); w.text('EXIT', 4., 3.05, .034, .22, 'Paper'); w.paper(1.8, 1.5, .1, .21, .29, 'Paper', 4, 5, 'BarnC')
    # potluczone szklo i pekniete plytki
    for i in range(60): x = C([U(-13, -6.7), U(-1.3, 5.)]); p.box((x, U(.3, 1.5), F+.006), (U(.03, .1), U(.02, .06), .005), 'Glass', (0, 0, U(0, 180)))
    for i in range(16):
        x, y, a = U(-13, 5), U(1, 19), U(0, 6.28)
        for j in range(4): a += U(-.8, .8); L = U(.15, .4); q = (x+L*math.cos(a), y+L*math.sin(a)); (p.beam((x, y, F+.002), (q[0], q[1], F+.002), .014, .005, 'Iron') if -13.5 < q[0] < 5.6 and .4 < q[1] < 19.6 else None); x, y = q
    # BIURO (6.1..10.9, .15..5.9)
    p = room('Office'); w = On(p, (10.895, 0, 0), '-x'); cork(w, -2.7, 1.62, 1.3, .8, 8); w.box(-4.15, 2.3, 0, .34, .34, .02, 'Iron'); q = len(p.v); p.cyl((10.87, 4.15, 2.3), .19, .035, 'Iron', 14, rot=(0, 90, 0)); p.cyl((10.85, 4.15, 2.3), .165, .01, 'Paper', 14, rot=(0, 90, 0)); wc = On(p, (10.844, 4.15, 2.3), '-x'); [wc.box(.135*math.sin(a), .135*math.cos(a), 0, .012, .028, .002, 'Iron', -math.degrees(a)) for a in [i*math.pi/6 for i in range(12)]]; wc.box(.03, .035, .002, .014, .1, .002, 'Iron', -40); wc.box(-.045, -.03, .003, .01, .12, .002, 'BarnC', -60); socket(w, -1.6)
    w = On(p, (6.105, 0, 0), '+x'); w.box(2.55, 1.75, 0, .52, .4, .02, 'WoodDark'); w.box(2.55, 1.75, .02, .45, .33, .002, 'Paper'); w.text('MANAGER OF THE YEAR', 2.55, 1.84, .024, .055, 'BarnB'); [w.box(2.55, 1.75-i*.045, .022, .3-.08*i, .008, .002, 'Iron') for i in range(3)]; p.cyl((6.135, 2.68, 1.65), .025, .008, 'HayB', 8, rot=(0, 90, 0)); w.box(1.4, 1.75, 0, .7, .06, .02, 'WoodB'); [w.box(1.15+i*.17, 1.74, .02, .02, .05, .06, 'Chrome') for i in range(4)]; w.box(1.32, 1.42, .03, .36, .62, .07, 'BlueB', 2); w.box(1.13, 1.38, .04, .09, .5, .06, 'BlueB', -5); w.box(1.51, 1.38, .04, .09, .5, .06, 'BlueB', 7); w.box(1.32, 1.4, .1, .012, .56, .004, 'Chrome', 2)
    w = On(p, (0, 5.895, 0), '-y'); switch(w, 8.75); vent(w, 9.6, 3.1); w.box(6.8, 1.7, 0, .55, .75, .01, 'Paper', 2); w.text('SALES', 6.8, 1.98, .013, .13, 'BarnB', 2); [w.box(6.62+i*.09, 1.5+.03*(5-i), .012, .06, .06*(5-i), .003, 'BarnC' if i > 2 else 'Leaf') for i in range(5)]
    w = On(p, (0, .155, 0), '+y'); [bev(p, (8.25+i*.115, .22, .48), (.095, .09, .55), 'Ceramic', b=.015) for i in range(12)]; p.box((8.88, .22, .72), (1.42, .05, .04), 'Ceramic'); p.box((8.88, .22, .25), (1.42, .05, .04), 'Ceramic'); p.cyl((9.62, .25, .72), .03, .06, 'BarnC', 8, rot=(90, 0, 0)); pipe(p, [(8.15, .22, .25), (8.15, .22, .13)], .02); [w.box(-(8.02+i*.055), 1.86, .02, .05, .9, .01, 'PaperB', U(-2, 2)) for i in range(5)]; w.box(-9.1, 2.45, .02, 2.4, .05, .05, 'Metal')
    p.box((8.55, 2.15, F+.002), (1.75, 1.95, .006), 'Rug', (0, 0, 2)); [p.box((8.55, 2.15+s*.86, F+.004), (1.7, .08, .005), 'RugB', (0, 0, 2)) for s in (-1, 1)]; [p.box((8.55+s*.76, 2.15, F+.004), (.08, 1.7, .005), 'RugB', (0, 0, 2)) for s in (-1, 1)]; deadlamp(p, 8.5, 3.2, 4.05, 'x', 0); [p.box((U(6.6, 10), U(3.2, 5.4), F+.008), (.2, .28, .004), ['Paper', 'PaperB'], (0, 0, U(0, 180))) for i in range(9)]; p.box((9.9, 3.3, F+.02), (.24, .32, .03), 'Folder', (0, 0, 30))
    # TOALETA (11.1..13.85, .15..5.9): kafelki do 1.3 m
    p = room('Toilet'); S = .28
    for fc, o, a, b, holes in (('+y', (0, .155, 0), -13.82, -11.12, []), ('+x', (11.105, 0, 0), .17, 5.88, []), ('-x', (13.845, 0, 0), -5.88, -.17, []), ('-y', (0, 5.895, 0), 11.12, 13.82, [(12.05, 13.35)])):
        w = On(p, o, fc); n = int((b-a)/S); s = (b-a)/n
        for i in range(n):
            u = a+(i+.5)*s
            if any(q < u < r for q, r in holes): continue
            for j in range(4):
                if random.random() > .07: w.box(u, F+.02+(j+.5)*S, 0, s-.012, S-.012, .012, 'Ceramic' if random.random() < .8 else 'CeramicB', 0 if random.random() < .97 else U(-9, 9))
            w.box(u, F+.02+4*S+.025, 0, s, .04, .018, 'BlueB')
    w = On(p, (13.845, 0, 0), '-x'); w.box(-3., 1.75, 0, .62, .8, .02, 'Metal'); w.box(-3., 1.75, .02, .56, .74, .003, 'Chrome'); [p.beam(w.at(-3.1, 1.85, .025), w.at(-3.1+x, 1.85+y, .025), .006, .003, 'Iron') for x, y in ((.35, .2), (.3, -.35), (-.15, .22), (-.16, -.3), (.05, .26))]; w.box(-3.55, 1.45, 0, .12, .2, .1, 'PlasticA'); w.box(-2.2, 1.5, 0, .28, .3, .14, 'PlasticA'); w.box(-2.2, 1.32, .05, .18, .12, .004, 'Paper'); w.text('WASH YOUR HANDS', -3., 2.28, .003, .09, 'BlueB')
    w = On(p, (0, .155, 0), '+y'); w.box(-11.62, .85, .012, .15, .04, .08, 'Chrome'); p.cyl((11.62, .235, .8), .05, .11, 'Paper', 9, rot=(0, 90, 0)); w.box(-11.62, .7, .06, .1, .16, .003, 'Paper'); vent(w, -12.4, 3.1, .4, .25); deadlamp(p, 12.4, 3., 4.05, 'y'); pipe(p, [(11.17, .6, .14), (11.17, .6, 3.9)], .035, 'Rust'); [p.box((U(11.4, 13.4), U(1.2, 5.2), F+.006), (.11, .11, .003), 'Paper', (0, 0, U(0, 90))) for i in range(7)]; p.box((12.6, 2.9, F+.001), (.7, .5, .003), 'StoreC', (0, 0, 20))
    # ZAPLECZE (6.1..13.85, 6.1..9.9)
    p = room('Backroom'); w = On(p, (0, 6.105, 0), '+y'); door_sign(w, 'OFFICE', -7.95, 2.48); door_sign(w, 'WC', -12.7, 2.48, wd=.36); switch(w, -8.75); w.box(-9.45, 1.65, 0, .62, .46, .015, 'Metal'); w.box(-9.45, 1.65, .015, .57, .41, .002, 'Paper'); w.text('SHIFTS', -9.45, 1.8, .019, .09, 'BarnB'); [w.box(-9.45, 1.72-i*.06, .018, .52, .005, .002, 'Iron') for i in range(5)]; [w.box(-9.62+i*.11, 1.6, .018, .005, .25, .002, 'Iron') for i in range(4)]; [w.box(-9.67+C(range(5))*.11, 1.69-i*.06, .018, .07, .03, .002, C(['BarnC', 'Leaf', 'Blue'])) for i in range(4)]
    w = On(p, (0, 9.895, 0), '-y'); door_sign(w, 'WAREHOUSE', 10., 2.53, wd=.95); w.box(7.1, 1.6, 0, .34, .34, .12, 'Paper'); w.box(7.1, 1.6, .12, .2, .06, .003, 'BarnC'); w.box(7.1, 1.6, .12, .06, .2, .003, 'BarnC'); socket(w, 9.); vent(w, 7.4, 3.2)
    w = On(p, (13.845, 0, 0), '-x'); w.box(-8., 2.62, 0, .6, .22, .03, 'BottleGreen'); w.text('EXIT', -8., 2.62, .034, .18, 'Paper'); w.box(-6.75, 1.7, 0, .4, .55, .1, 'Metal'); w.box(-6.75, 1.7, .1, .35, .5, .008, 'StoneB'); w.box(-6.75, 1.8, .108, .1, .1, .003, 'HayB'); pipe(p, [(13.8, 6.75, 1.97), (13.8, 6.75, 4.)], .02); deadlamp(p, 10., 8., 4.05, 'x', 28); pipe(p, [(6.2, 9.8, 3.7), (13.8, 9.8, 3.7)], .035, 'Metal')
    # MAGAZYN (6.1..13.85, 10.1..19.85)
    p = room('Warehouse'); w = On(p, (0, 10.105, 0), '+y'); w.box(-7.6, 1.75, 0, .7, .5, .008, 'HayB'); w.text('KEEP DOOR', -7.6, 1.84, .012, .16, 'Iron'); w.text('CLOSED', -7.6, 1.66, .012, .16, 'Iron'); extinguisher(p, 11.1, 10.23, .95, On(p, (11.1, 10.105, .95), '+y'))
    [p.box((9.2+i*.2, 10.9, F+.002), (.11, .3, .004), 'HayB' if i % 2 else 'Iron', (0, 0, 35)) for i in range(9)]; pipe(p, [(6.2, 10.4, 3.75), (6.2, 19.6, 3.75)], .05, 'Metal'); pipe(p, [(6.2, 19.6, 3.75), (13.7, 19.6, 3.75)], .05, 'Metal'); [p.box((6.2, 11+i*2, 3.78), (.13, .04, .14), 'Iron') for i in range(5)]
    for x, y, h in ((8.2, 12.5, 0), (11.8, 12.5, 0), (8.2, 17., 30), (11.8, 17., 0)): deadlamp(p, x, y, 4.02, 'y', h)
    w = On(p, (6.105, 0, 0), '+x'); [w.text(t, u, 2.5, .003, .5, 'StoneB') for t, u in (('A', 12.5), ('B', 17.))]; w.paper(14.6, 1.6, 0, .42, .56, 'Paper', -3, 5, 'BarnC')
    # NA ZEWNATRZ
    p = room('Outside'); w = On(p, (0, -.235, 0), '-y'); poster(w, 7.44, 1.75, 'MISSING', 'CAT', 'BarnB', 4, .5, .68); poster(w, 11.1, 1.85, 'OPEN', '7 - 21', 'BottleGreen', -2); poster(w, 12.6, 1.8, 'STAY', 'HOME', 'BarnC', 5); w = On(p, (-6.2, -.345, 0), '-y'); w.box(0, 1.55, 0, .36, .5, .012, 'BarnB', -4); w.text('SORRY', 0, 1.67, .016, .1, 'Paper', -4); w.text('CLOSED', 0, 1.55, .016, .12, 'Paper', -4)
    for x in (-14.05, 14.05): pipe(p, [(x, -.3, 4.7), (x, -.3, .35)], .045, 'StoneB'); p.beam((x, -.3, .36), (x, -.5, .2), .08, .08, 'StoneB'); [p.box((x, -.27, z), (.13, .09, .04), 'Iron') for z in (1.2, 2.6, 4.)]
    for x in (-8.6, 7.4): w = On(p, (x, 20.24, 0), '+y'); w.box(0, 1.2, 0, 1., .75, .4, 'PlasticB'); w.box(-.15, 1.2, .4, .6, .6, .01, 'Iron'); [p.box((x+.15, 20.655, 1.2), (.56, .012, .05), 'Metal', (0, a, 0)) for a in (15, 75, 135)]; [w.box(-.15, .95+i*.1, .425, .62, .012, .008, 'PlasticB') for i in range(6)]; [w.box(e, .78, 0, .05, .08, .42, 'Iron') for e in (-.4, .4)]; pipe(p, [(x-.45, 20.3, .9), (x-.45, 20.3, .15)], .02, 'Iron')
    w = On(p, (14.24, 0, 0), '+x'); door_sign(w, 'DELIVERIES', 8., 3.15, wd=1.1); w.box(10.2, 1.6, 0, .36, .5, .16, 'Metal'); w.box(10.2, 1.7, .16, .18, .16, .02, 'Screen'); pipe(p, [(14.3, 10.2, 1.85), (14.3, 10.2, 4.1)], .02); vent(w, 13.5, 2.9, .8, .5); vent(w, 17., 2.9, .8, .5); p.beam((14.25, 8., 2.95), (14.45, 8., 2.88), .05, .05, 'Iron')
    p.cyl((-8.9, -3.4, 1.2), .035, 2.4, 'Metal', 8); w = On(p, (-8.9, -3.44, 2.2), '-y'); w.box(0, 0, 0, .55, .55, .015, 'BlueB'); w.box(0, 0, .015, .5, .5, .002, 'Paper'); w.box(0, 0, .017, .46, .46, .002, 'BlueB'); w.text('P', 0, 0, .021, .44, 'Paper'); w.box(0, -.4, 0, .5, .17, .012, 'Paper'); w.text('CUSTOMERS', 0, -.4, .015, .11, 'BlueB')
    for x, y in ((-3.6, -9.), (9.5, -10.5)): p.box((x, y, .012), (.7, .45, .012), 'Iron'); [p.box((x-.28+i*.08, y, .02), (.035, .38, .008), 'Metal') for i in range(8)]
    for i in range(22): x, y = U(-14, 13), U(-6, -.6); goods(p, x, y, .11 if y > -2 else .005) if i % 3 == 0 else p.box((x, y, .115 if y > -2 else .012), (U(.1, .22), U(.1, .28), .004), ['Paper', 'PaperB', 'Cardboard'], (0, 0, U(0, 180)))
    ex('StoreDetails', [q.obj() for q in out])

CHECK = 'CASH'
for n, f in dict(ShelfA=gondola(.62), ShelfB=gondola(.45, .1), ShelfC=gondola(.3, .28), ShelfFallen=fallen, Rack=rack, Checkout=checkout, ShopCart=cart2, Baskets=basket2, Dumpster=dump2, CarRed=car2('CarRed', 'CarRedB', False), CarTan=car2('CarTan', 'CarTanB', True), Pallet=pal2, Boxes=boxes, BoxOpen=box1, FoodBag=bag2, LampPost=lamp2, Desk=desk, FilingCabinet=filing, Sink=sink,
    VendingMachine=vending, WaterCooler=cooler, DryPlant=plant, Lockers=lockers, NewsStand=news, HandTruck=dolly, MopBucket=mop).items(): prop(n, f)
details(); print('DONE')
