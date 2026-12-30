# Modele sceny AbandonedStore. Uruchomienie: blender -b -P abandoned_store.py -- <folder na fbx>
# Bryly i kolory sa wspolne z baza: poczatek starting_base.py.
import os
_here = os.path.dirname(os.path.abspath(__file__))
_src = open(os.path.join(_here, 'starting_base.py'), encoding='utf-8').read()
exec(_src[:_src.index('# ================= DOM')])
random.seed(23)
PAL.update(Asphalt='5A5B5C', AsphaltB='505153', AsphaltC='646463', LinePaint='C2BCA9', Tile='A9A391', TileB='9B9583', TileC='8B8674',
  StoreA='C6BEA9', StoreB='BAB29C', StoreC='ABA38D', SheetA='7E7F7A', SheetB='6F716E', SheetC='8B7460', ShelfA='B5A98B', ShelfB='A2977B',
  CarRed='8C4036', CarRedB='7A372F', CarTan='B39F79', CarTanB='A18E6B', Tire='2C2C2E', Cardboard='B68C59', CardboardB='A17A4B', Sack='A08E66', SackB='8E7D59', BinGreen='506C4B', BinGreenB='455E41')
STORE = ['StoreA', 'StoreA', 'StoreB', 'StoreC']; SHEET = ['SheetA', 'SheetB', 'SheetA', 'SheetC']; TILE = ['Tile', 'Tile', 'TileB', 'TileC']; RED = ['BarnA', 'BarnB']
CANS = ['BarnC', 'Leaf', 'RoofC', 'HayB', 'ClothB']
def ex(name, objs): export('AS_'+name, objs)
def shift(p, dx=0, dy=0, dz=0): p.v = [(a+dx, b+dy, c+dz) for a, b, c in p.v]
def tin(p, x, y, z, lying=None, m=None):
    m = m or random.choice(CANS)
    if lying is None: p.cyl((x, y, z+.06), .045, .12, 'Metal', 8); p.cyl((x, y, z+.06), .051, .075, m, 8)
    else: p.cyl((x, y, z+.05), .045, .12, 'Metal', 8, rot=(90, 0, lying)); p.cyl((x, y, z+.05), .051, .075, m, 8, rot=(90, 0, lying))
def carton(p, x, y, z, s=.4, r=0, open_=False):
    p.box((x, y, z+s*.38), (s, s*.8, s*.76), ['Cardboard', 'CardboardB'], (0, 0, r)); 
    if open_:
        R = Euler((0, 0, math.radians(r))).to_matrix()
        for k in (-1, 1): c = Vector((x, y, z+s*.8)) + R @ Vector((0, k*s*.52, 0)); p.box(c, (s*.96, s*.36, .015), 'Cardboard', (-k*35, 0, r))
    else: p.box((x, y, z+s*.765), (s*.16, s*.81, .012), 'Paper', (0, 0, r))

# ================= SKLEP =================
# x -14..14, y 0..20 (przod = y 0). Sala x<6, z prawej biuro i toaleta (y<6), zaplecze (6-10), magazyn (10-20).
def store():
    objs = []; F = .12; H = 4.2; RZ = 6.4; X = 14.; D = 20.
    def add(p): objs.append(p.obj()); return p
    p = P('Store_Foundation'); p.ab(-X-.25, X+.25, -.25, D+.25, -.3, .09, 'Stone')
    x = -15.5
    while x < 15.5: p.ab(x+.012, x+1.538, -2.1, -.26, -.3, .1+random.uniform(0, .015), ['Stone', 'StoneB', 'Stone']); x += 1.55
    p.ab(X+.26, X+2., 6.7, 9.3, -.3, .1, 'StoneB'); add(p)
    p = P('Store_Tiles')
    for i in range(28):
        for j in range(20):
            if random.random() < .035: continue
            t = .0 if random.random() < .93 else random.uniform(-1.6, 1.6); p.box((-13.5+i, .5+j, .075+random.uniform(0, .003)), (.985, .985, .08), TILE, (t, 0, 0))
    add(p)
    # sciany: rdzen i plyty z zewnatrz
    door = (-5.7, -2.3, F-.05, 2.75); W1 = (-13., -6.7, .95, 2.65); W2 = (-1.3, 5., .95, 2.65); W3 = (8., 10.2, 1.2, 2.4)
    front = Wall('x', 0, -X, X, .09, 4.95, [door, W1, W2, W3], .3)
    back = Wall('x', D, -X, X, .09, H, [(-11.5, -8.5, 2.1, 3.3), (-4.5, -1.5, 2.1, 3.3)], .3)
    west = Wall('y', -X, .15, D-.15, .09, H, [(2.2, 5., 1.3, 2.9), (8., 11., 1.3, 2.9), (14., 17., 1.3, 2.9)], .3)
    east = Wall('y', X, .15, D-.15, .09, H, [(7.4, 8.6, F-.05, 2.35), (3.6, 4.6, 2.2, 2.8)], .3)
    p = P('Store_Walls')
    for w in (front, back, west, east): w.core(p, 'StoreB')
    for s in (-1, 1):   # szczyty
        xs = (s*X-.14, s*X+.14); a = [(xs[0], 0, H), (xs[0], D, H), (xs[0], D/2, RZ), (xs[1], 0, H), (xs[1], D, H), (xs[1], D/2, RZ)]
        p.mesh(a, [(0, 2, 1), (3, 4, 5), (0, 1, 4, 3), (1, 2, 5, 4), (2, 0, 3, 5)], 'StoreB')
    add(p)
    p = P('Store_Panels')
    for w, s, top in ((front, -1, 4.9), (back, 1, H), (west, -1, H), (east, 1, H)): w.siding(p, s, STORE, .69, .035, ztop=top)
    # czerwony pas i zwienczenie
    for w, s in ((front, -1), (west, -1), (east, 1), (back, 1)):
        o = s*.225; x = w.a
        while x < w.b-.05:
            e = min(w.b, x+random.uniform(1.5, 3.2)); zz = 3.05 if w is front else 3.42
            if random.random() > .1 and not (w is front and e > -7.3 and x < -.7): w._b(p, x+.01, e-.01, min(o-s*.05, o), max(o-s*.05, o)+.001, zz, zz+.42, RED)
            x = e
    x = -X-.2
    while x < X+.2:
        e = min(X+.2, x+random.uniform(1.3, 2.4)); 
        if random.random() > .07: p.box(((x+e)/2, 0, 4.99), (e-x-.012, .46, .1), RED, (0, random.uniform(-.7, .7), 0))
        x = e
    for x in (-X, -6.2, -1.8, X): p.box((x, -.2, 2.45), (.5, .28, 4.9), 'StoreA')
    # odlupany tynk: cegly
    for c, n, ax in (((-9.6, -.19, .5), 9, 'x'), ((6.4, -.19, 1.6), 12, 'x'), ((12.2, -.19, .7), 12, 'x'), ((14.21, 11.6, 1.1), 12, 'y'), ((-14.21, 6.6, .8), 10, 'y'), ((14.21, 2., 2.4), 8, 'y')):
        for i in range(n):
            u, v = random.gauss(0, .38), round(random.gauss(0, .24)/.12)*.12; q = (c[0]+u, c[1]-.03, c[2]+v) if ax == 'x' else (c[0]+(.03 if c[0] > 0 else -.03), c[1]+u, c[2]+v)
            p.box(q, (.26, .08, .1) if ax == 'x' else (.08, .26, .1), ['Brick', 'BrickB'])
    add(p)
    # sciany w srodku
    p = P('Store_Inner')
    for w in (Wall('y', 6, .15, D-.15, F-.05, H, [(7.3, 8.9, F-.05, 2.55)], .2), Wall('x', 6, 6.1, X-.15, F-.05, H, [(7.4, 8.5, F-.05, 2.3), (12.2, 13.2, F-.05, 2.3)], .2), Wall('y', 11, .15, 5.9, F-.05, H, [], .2), Wall('x', 10, 6.1, X-.15, F-.05, H, [(9.4, 10.6, F-.05, 2.35)], .2)):
        w.core(p, 'StoreB')
        for o in w.op: w.doorframe(p, o, 'WoodDark')
    add(p)
    p = P('Store_Trim')
    for y0, y1 in ((.2, 7.2), (9., 19.8)): p.ab(5.86, 5.9, y0, y1, F, 1.1, 'StoreC'); p.ab(5.85, 5.9, y0, y1, 1.1, 1.2, 'BarnB')
    p.ab(-13.85, -13.81, .2, 19.8, F, 1.0, 'StoreC'); p.ab(-13.85, 5.9, 19.81, 19.85, F, 1.0, 'StoreC'); east.doorframe(p, east.op[0], 'WoodDark')
    # daszek nad tylnym wejsciem
    for i in range(4): p.box((X+.85, 6.95+i*.7, 2.72), (1.5, .68, .05), SHEET, (0, 12, 0))
    for y in (6.8, 9.2): p.beam((X+.15, y, 2.1), (X+1.4, y, 2.6), .07, .07, 'BarnB')
    add(p)
    p = P('Store_Ceiling'); y = .15
    while y < 19.8:
        p.ab(6.1, X-.15, y+.006, min(y+1.2, 19.85)-.006, H-.1, H-.02, ['StoreC', 'StoreB']); y += 1.2
    p.ab(6.05, X-.1, .1, 19.9, H-.02, H+.02, 'StoreC'); add(p)
    # okna: ramy i resztki szyb
    p = P('Store_Windows')
    def win(w, o, n, rows=1):
        a, b, z0, z1 = o; w._b(p, a-.06, b+.06, -.2, .2, z0-.09, z0+.015, 'StoneB'); w._b(p, a-.02, b+.02, -.12, .12, z1-.05, z1+.02, 'Metal')
        for i in range(n+1): x = a+(b-a)*i/n; w._b(p, x-.035, x+.035, -.09, .09, z0, z1, 'Metal')
        for r in range(1, rows): z = z0+(z1-z0)*r/rows; w._b(p, a, b, -.05, .05, z-.025, z+.025, 'Metal')
        pt = lambda x, z: (x, w.at, z) if w.axis == 'x' else (w.at, x, z)
        for i in range(n):
            for r in range(rows):
                x0 = a+(b-a)*i/n+.035; x1 = a+(b-a)*(i+1)/n-.035; c0 = z0+(z1-z0)*r/rows; c1 = z0+(z1-z0)*(r+1)/rows; h = c1-c0; k = 5; gl = []
                if random.random() > .18: gl.append([pt(x0, c0)]+[pt(x0+(x1-x0)*q/k, c0+h*random.uniform(.04, .34)) for q in range(k+1)]+[pt(x1, c0)])
                if random.random() > .3: gl.append([pt(x1, c1)]+[pt(x1-(x1-x0)*q/k, c1-h*random.uniform(.03, .38)) for q in range(k+1)]+[pt(x0, c1)])
                for g in gl:
                    for q in range(1, len(g)-2): t = [g[0], g[q], g[q+1]]; p.mesh(t, [(0, 1, 2)], 'Glass'); p.mesh(t, [(0, 2, 1)], 'Glass')
                    t = [g[0], g[-2], g[-1]]; p.mesh(t, [(0, 1, 2)], 'Glass'); p.mesh(t, [(0, 2, 1)], 'Glass')
    win(front, W1, 4); win(front, W2, 4); win(front, W3, 2)
    for w in (back, west): [win(w, o, 3, 2) for o in w.op]
    win(east, east.op[1], 1)
    for i in range(3): p.box((9.1, -.24, 1.45+i*.42), (2.6, .05, .2), OLD, (0, random.uniform(-7, 7), 0))      # biuro zabite deskami
    for y, z in ((9.5, 1.7), (9.4, 2.4)): p.box((-14.26, y, z), (.05, 3.4, .22), OLD, (random.uniform(-8, 8), 0, 0))
    add(p)
    # wejscie: rama i krzywe skrzydla
    p = P('Store_Entrance'); a, b, z0, z1 = door
    for x in (a+.05, b-.05): p.ab(x-.06, x+.06, -.14, .14, z0, z1, 'Metal')
    p.ab(a, b, -.14, .14, z1-.1, z1, 'Metal')
    def leaf(hx, ang, lean, s, broken):
        R = Euler((math.radians(lean), 0, math.radians(ang))).to_matrix(); o = Vector((hx, -.1, z0+.03)); f = lambda u, v: o+R @ Vector((s*u, 0, v))
        for u0, v0, u1, v1, w in ((0, 0, 0, 2.45, .08), (1.5, 0, 1.5, 2.45, .08), (0, .06, 1.5, .06, .14), (0, 2.42, 1.5, 2.42, .08), (0, 1.05, 1.5, 1.05, .07)): p.beam(f(u0, v0), f(u1, v1), .05, w, 'Metal')
        for g in broken: q = [f(*u) for u in g]; n = tuple(range(len(q))); p.mesh(q, [n], 'Glass'); p.mesh(q, [n[::-1]], 'Glass')
    leaf(a+.1, -78, 0, 1, [((.04, .13), (1.46, .13), (1.46, .7), (.8, .35), (.04, .95))]); leaf(b-.1, 62, 5, -1, [((.04, 1.1), (.5, 1.1), (.04, 2.2)), ((1.46, 2.4), (.6, 2.4), (1.46, 1.7))])
    add(p)
    # szyld
    p = P('Store_Sign'); p.ab(-7.5, -.5, -.52, -.36, 3.1, 4.75, 'BarnA')
    for q in ((-7.6, -.4, 3.02, 3.14), (-7.6, -.4, 4.71, 4.83)): p.ab(q[0], q[1], -.58, -.34, q[2], q[3], 'BarnB')
    for x in (-7.55, -.45): p.ab(x-.06, x+.06, -.58, -.34, 3.02, 4.83, 'BarnB')
    p.ab(-7.4, -.6, -.36, -.15, 3.3, 4.6, 'WoodDark'); add(p)
    font = bpy.data.fonts.load(os.path.join(_here, '..', 'Assets', 'Fonts', 'BebasNeue-Regular.ttf')); p = P('Store_Letters'); x = -7.05
    for i, ch in enumerate('GOODS STORE'):
        if ch == ' ': x += .42; continue
        cu = bpy.data.curves.new('t', 'FONT'); cu.body = ch; cu.font = font; cu.size = 1.62; cu.extrude = .035; cu.resolution_u = 3; o = bpy.data.objects.new('t', cu); bpy.context.scene.collection.objects.link(o); bpy.context.view_layer.update()
        me = o.to_mesh(); w = max(v.co.x for v in me.vertices)-min(v.co.x for v in me.vertices); mx = min(v.co.x for v in me.vertices); r, dz = {10: (-13, -.13), 3: (4, 0)}.get(i, (0, 0)); r = math.radians(r)
        vs = [(v.co.x-mx-w/2, v.co.z, v.co.y-1.13) for v in me.vertices]; vs = [(x+w/2+a*math.cos(r)-c*math.sin(r), -.56-b, 4.49+dz+a*math.sin(r)+c*math.cos(r)) for a, b, c in vs]
        p.mesh(vs, [tuple(f.vertices)[::-1] for f in me.polygons], 'TrimWhite'); o.to_mesh_clear(); bpy.data.objects.remove(o); x += w+.115
    add(p)
    # dach z blachy, dziury tylko nad sala
    p = P('Store_Roof'); L = math.hypot(10.7, RZ-H+.05)
    roof_slope(p, -14.5, 14.5, (-10.7, H-.02), (0, RZ+.03), SHEET, [(-9.3, 7.6, 2.8, 2.6), (.2, 5.6, 2.9, 2.2), (-3.4, 9.6, 2., 1.5)], .97, 1.36)
    roof_slope(p, -14.5, 14.5, (10.7, H-.02), (0, RZ+.03), SHEET, [(-6.2, 8.8, 3.4, 2.2), (2.2, 7.2, 1.9, 2.), (-11.6, 4., 1.5, 1.6)], .97, 1.36); shift(p, dy=D/2)
    for i in range(15): p.box((-14+i*2, D/2, RZ+.1), (1.98, .5, .05), SHEET) if random.random() > .25 else None
    add(p)
    p = P('Store_Trusses')
    for x in (-11.5, -7.5, -3.5, .5, 4.2):
        p.beam((x, .1, H+.02), (x, D-.1, H+.02), .11, .15, 'BarnB')
        for s in (-1, 1):
            f = lambda d: (x, 10+s*d, H+.02+(RZ-H-.1)*(1-d/10)); g = lambda d: (x, 10+s*d, H+.02)
            p.beam(f(0), f(9.9), .11, .14, 'BarnA')
            for d in (2.5, 5., 7.5): p.beam(g(d), f(d), .08, .08, 'BarnA'); p.beam(g(d), f(d-2.5), .07, .07, 'BarnB')
        p.beam((x, 10, H), (x, 10, RZ-.1), .08, .08, 'BarnA')
    for s in (-1, 1):
        for d in (2.5, 5., 7.5, 9.7):
            z = H-.02+(RZ-H)*(1-d/10)
            for a, b in ((-13.9, -11.5), (-11.5, -7.5), (-7.5, -3.5), (-3.5, .5), (.5, 4.2), (4.2, 6.)):
                if random.random() < .87: p.beam((a, 10+s*d, z), (b, 10+s*d, z), .08, .07, 'WoodGrayB')
    p.beam((-8.6, 6.2, 4.2), (-9.4, 7.6, .2), .1, .12, 'BarnA'); p.beam((1.4, 13.6, 4.9), (2.3, 12.4, .15), .08, .1, 'WoodGrayB'); add(p)
    # gruz pod dziurami
    p = P('Store_Debris')
    for cx, cy, n, sp in ((-9.2, 7.6, 7, 1.1), (.1, 5.3, 5, .8), (-6.2, 12.4, 6, 1.1), (2.6, 13.6, 4, .7), (-11.6, 16.5, 3, .6)):
        for i in range(n): p.box((cx+random.gauss(0, sp), cy+random.gauss(0, sp), F+.05+.03*i), (random.uniform(.5, .95), random.uniform(.7, 1.3), .035), SHEET, (random.uniform(-9, 9), random.uniform(-9, 9), random.uniform(0, 180)))
        for i in range(n): p.box((cx+random.gauss(0, sp*1.3), cy+random.gauss(0, sp*1.3), F+.05), (random.uniform(.1, .3), random.uniform(.1, .25), .1), ['StoreC', 'StoneB', 'WoodGrayB'], (random.uniform(-20, 20), 0, random.uniform(0, 180)))
    for i in range(110): x, y = random.uniform(-13.5, 5.5), random.uniform(.6, 19.4); p.box((x, y, F+.012), (random.uniform(.05, .3), random.uniform(.05, .22), .012), ['Paper', 'StoreC', 'WoodGrayB', 'Cardboard', 'PaperB'], (0, 0, random.uniform(0, 180)))
    for i in range(45): x, y = random.uniform(6.5, 13.5), random.uniform(6.4, 19.4); p.box((x, y, F+.012), (random.uniform(.05, .3), random.uniform(.05, .22), .012), ['Paper', 'StoreC', 'Cardboard'], (0, 0, random.uniform(0, 180)))
    add(p); ex('Store', objs)

# ================= RZECZY =================
def prop(name, fn): p = P(name); fn(p); ex(name, [p.obj()])
def gondola(fill, broken=0):
    def f(p):   # regal dwustronny 3 m wzdluz x
        p.ab(-1.5, 1.5, -.42, .42, 0, .16, 'ShelfB'); p.ab(-1.5, 1.5, -.025, .025, .16, 1.85, 'ShelfA')
        for x in (-1.5, 0, 1.5): p.box((x, 0, .95), (.06, .1, 1.9), 'ShelfB')
        p.ab(-1.53, 1.53, -.1, .1, 1.85, 1.9, 'BarnB')
        for s in (-1, 1):
            for k, z in enumerate((.2, .68, 1.14, 1.56)):
                for j, x in enumerate((-.75, .75)):
                    if random.random() < broken: p.box((x, s*.3, z-.12), (1.44, .36, .03), 'ShelfA', (s*random.uniform(20, 40), random.uniform(-8, 8), 0)); continue
                    d = .4 if k == 0 else .34; p.box((x, s*(.02+d/2), z), (1.46, d, .035), 'ShelfA'); p.box((x, s*(.02+d), z+.005), (1.46, .02, .07), 'ShelfB')
                    n = 0
                    while random.random() < fill and n < 5:
                        n += 1; u = x+random.uniform(-.6, .6); v = s*random.uniform(.1, d-.06)
                        if random.random() < .7: tin(p, u, v, z+.018, random.uniform(0, 180) if random.random() < .55 else None)
                        else: p.box((u, v, z+.018+.09), (.14, .08, .18), ['Cardboard', 'Paper', 'BarnC'], (0, 0, random.uniform(-30, 30)))
    return f
def fallen(p):   # przewrocony regal, oparty krawedzia
    q = P('t'); gondola(.1, .35)(q); a = math.radians(74); c, s = math.cos(a), math.sin(a); k = len(p.v); p.v += [(x, y*c-z*s+.9, y*s+z*c+.38) for x, y, z in q.v]; p.mats = q.mats; p.m = q.m; p.f = q.f
    for i in range(14): tin(p, random.uniform(-1.6, 1.6), random.uniform(-1.7, .9), .0, random.uniform(0, 180))
def rack(p):   # regal magazynowy 2.4 m
    for x in (-1.2, 0, 1.2):
        for y in (-.28, .28): p.ab(x-.03, x+.03, y-.03, y+.03, 0, 2.3, 'Metal')
    for z in (.3, .95, 1.6, 2.25): p.box((0, 0, z), (2.46, .62, .045), ['WoodGray', 'WoodGrayB'])
    p.beam((-1.2, .29, .3), (0, .29, 1.6), .03, .03, 'Metal'); p.beam((1.2, .29, .3), (0, .29, 1.6), .03, .03, 'Metal')
    carton(p, -.8, 0, .325, .42, 8); carton(p, .5, .02, .975, .36, -12, True); tin(p, .1, -.1, .325); tin(p, .9, 0, 1.62, 30)
def checkout(p):   # kasa, 2.6 m wzdluz y
    p.ab(-.42, .42, -1.3, 1.3, 0, .82, 'StoreC'); p.ab(-.45, .45, -1.3, 1.3, .3, .5, 'BarnA'); p.ab(-.46, .46, -1.34, 1.34, .82, .88, 'Metal'); p.ab(-.3, .3, -1.25, .35, .875, .895, 'Iron')
    p.box((0, .8, .98), (.46, .42, .18), 'Iron', (0, 0, 6)); p.box((.02, .92, 1.14), (.34, .06, .24), 'StoneB', (-14, 0, 6)); p.box((0, .6, .93), (.4, .3, .05), 'Metal', (0, 0, 6)); p.box((0, .42, .9), (.42, .24, .02), 'Iron', (0, 0, 9))
    p.ab(.44, .5, .1, .14, .8, 1.5, 'Metal'); p.box((.47, .12, 1.55), (.3, .06, .22), 'BarnB', (0, 9, 0))
def cart_shop(p):   # wozek, przod = -y
    M = 'Metal'; T = [(-.24, -.42, .5), (.24, -.42, .5), (.3, .42, .42), (-.3, .42, .42)]; U = [(-.27, -.52, .95), (.27, -.52, .95), (.34, .44, 1.0), (-.34, .44, 1.0)]
    b = lambda a, c, w=.022: p.beam(a, c, w, w, M)
    lp = lambda a, c, t: tuple(a[i]+(c[i]-a[i])*t for i in range(3))
    for i in range(4):
        b(T[i], T[(i+1) % 4]); b(U[i], U[(i+1) % 4], .032); b(T[i], U[i], .028)
        for k in range(1, 6): b(lp(T[i], T[(i+1) % 4], k/6), lp(U[i], U[(i+1) % 4], k/6), .012)
        for t in (.35, .68): b(lp(T[i], U[i], t), lp(T[(i+1) % 4], U[(i+1) % 4], t), .012)
    for k in range(1, 6): b(lp(T[0], T[1], k/6), lp(T[3], T[2], k/6), .012)
    p.beam((-.36, .55, 1.04), (.36, .55, 1.04), .045, .045, 'BarnA')
    for s in (-1, 1):
        b((s*.33, .44, 1.0), (s*.34, .55, 1.04), .03); b((s*.29, .42, .42), (s*.27, .4, .14), .03); b((s*.27, .4, .14), (s*.22, -.45, .16), .03)
        for y in (.4, -.43): p.cyl((s*(.27 if y > 0 else .22), y, .06), .06, .035, 'Tire', 8, rot=(0, 90, 0))
def basket(p):
    for k in range(4):
        z = .06*k+.01; s = .5+.01*k
        for a in (-1, 1): p.box((a*s*.5, 0, z+.13), (.02, s*.7, .24), 'BarnA'); p.box((0, a*s*.35, z+.13), (s, .02, .24), 'BarnB')
        p.box((0, 0, z+.01), (s, s*.7, .02), 'BarnB')
def dumpster(p):   # przod = -y
    for x, w in ((0, 1.9),): 
        p.mesh([(-.95, -.5, .14), (.95, -.5, .14), (.95, .5, .14), (-.95, .5, .14), (-1., -.62, 1.15), (1., -.62, 1.15), (1., .55, 1.3), (-1., .55, 1.3)], [(0, 3, 2, 1), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], 'BinGreen')
    for x in (-.6, 0, .6): p.box((x, -.58, .66), (.08, .06, .9), 'BinGreenB', (6.5, 0, 0))
    for x, r in ((-.5, 8), (.5, 34)): 
        a = math.radians(r); c = (x, .55-.6*math.cos(a), 1.33+.6*math.sin(a)-.08*(r < 20)); p.box(c, (.98, 1.2, .05), 'BinGreenB', (-r, 0, 0))
    for x in (-.8, .8): [p.cyl((x, y, .07), .07, .06, 'Tire', 8, rot=(0, 90, 0)) for y in (-.35, .35)]
    for i in range(7): p.box((.5+random.uniform(-.35, .35), random.uniform(-.3, .3), 1.05+random.uniform(0, .14)), (.35, .28, .16), ['Iron', 'Cardboard', 'Paper', 'Iron'], (random.uniform(-25, 25), random.uniform(-25, 25), random.uniform(0, 90)))
def car(A, B, hood):
    def f(p):   # dlugosc wzdluz y, przod = -y
        def loft(sec, m):   # (y, z0, z1, pol szerokosci dol, gora)
            vs = []
            for y, z0, z1, w0, w1 in sec: vs += [(-w0, y, z0), (w0, y, z0), (w1, y, z1), (-w1, y, z1)]
            n = len(sec); fs = [(0, 1, 2, 3), tuple(4*(n-1)+i for i in (3, 2, 1, 0))]
            for i in range(n-1):
                for k in range(4): a = 4*i+k; b_ = 4*i+(k+1) % 4; fs.append((a, a+4, b_+4, b_))
            p.mesh(vs, fs, m)
        loft([(-2.1, .34, .72, .76, .74), (-1.95, .25, .84, .84, .8), (-.95, .22, .95, .87, .83), (1.35, .22, .97, .87, .83), (2.0, .26, .93, .84, .8), (2.12, .36, .8, .78, .76)], A)
        # dach i slupki, w srodku pusto
        p.box((0, .42, 1.43), (1.28, 1.5, .05), A)
        S = [(-.83, .95), (-.34, 1.42), (1.18, 1.42), (1.72, .96)]
        for s in (-1, 1):
            for (y0, z0), (y1, z1) in ((S[0], S[1]), (S[3], S[2])): p.beam((s*.8, y0, z0), (s*.63, y1, z1), .07, .07, B)
            p.beam((s*.81, .45, .95), (s*.64, .42, 1.42), .06, .1, B)
            for y in (-1.32, 1.3): p.cyl((s*.8, y, .29), .3, .2, 'Tire', 10, rot=(0, 90, 0)); p.cyl((s*.905, y, .29), .16, .02, 'Metal', 8, rot=(0, 90, 0))
            p.box((s*.872, .02, .62), (.02, .02, .55), 'Iron'); p.box((s*.872, .95, .62), (.02, .02, .55), 'Iron'); p.box((s*.88, .2, .8), (.02, .14, .03), 'Metal')
            p.box((s*.58, -2.1, .62), (.26, .05, .15), 'PaperB'); p.box((s*.6, 2.12, .68), (.24, .04, .14), 'BarnC'); p.box((s*random.uniform(.3, .5), random.uniform(-1.8, -1.2), .93), (.35, .3, .012), 'Rust', (4, 0, random.uniform(0, 90)))
            p.box((s*.875, random.uniform(-.7, 1.), .4), (.012, random.uniform(.4, .8), .2), 'RustB')
        p.box((0, -2.13, .44), (1.62, .1, .14), 'Metal'); p.box((0, 2.15, .46), (1.62, .1, .14), 'Metal'); p.box((0, -2.1, .62), (.8, .05, .16), 'Iron')
        p.box((0, .4, .99), (1.4, 2.1, .03), 'Iron'); [p.box((x, .55, 1.12), (.5, .14, .4), 'WoodDark', (-12, 0, 0)) for x in (-.36, .36)]; p.box((0, 1.25, 1.1), (1.2, .14, .34), 'WoodDark', (-14, 0, 0))
        for g in ([(-.76, -.8, .97), (-.62, -.38, 1.38), (-.2, -.36, 1.4), (-.42, -.65, 1.12)], [(.76, -.8, .97), (.2, -.82, .97), (.5, -.6, 1.15), (.64, -.42, 1.34)], [(.7, 1.68, 1.), (-.1, 1.7, .99), (.3, 1.5, 1.14), (.62, 1.25, 1.38)]):
            p.mesh(g, [(0, 1, 2, 3)], 'Glass'); p.mesh(g, [(3, 2, 1, 0)], 'Glass')
        if hood: p.box((.03, -1.33, 1.2), (1.5, 1.05, .04), B, (-33, 0, 3)); p.box((0, -1.45, .96), (1.1, .7, .05), 'Iron')
        else: p.box((0, -1.42, .945), (1.46, .96, .025), B, (5, 0, 0))
        p.box((0, 1.9, .965), (1.42, .4, .02), B, (-3, 0, 0))
        [p.box((random.uniform(-1.3, 1.3), random.uniform(-2.4, 2.4), .012), (.1, .07, .01), 'Glass', (0, 0, random.uniform(0, 180))) for i in range(14)]
    return f
def pallet(p):
    for i in range(6): p.box((0, -.5+i*.2, .125), (1.2, .15, .025), ['WoodGray', 'WoodB'])
    for x in (-.52, 0, .52): p.ab(x-.05, x+.05, -.55, .55, .0, .11, 'WoodGrayB')
def boxes(p): carton(p, -.3, 0, 0, .55, 5); carton(p, .32, .08, 0, .5, -14); carton(p, -.05, .03, .42, .45, 20, True)
def box1(p): carton(p, 0, 0, 0, .46, 0, True)
def foodbag(p):   # worek z puszkami, lup
    p.cyl((0, 0, .15), .25, .3, 'Sack', 9, .27); p.cyl((0, 0, .36), .27, .13, 'SackB', 9, .2); p.cyl((0, 0, .015), .235, .03, 'SackB', 9)
    for a in range(9): t = a*2*math.pi/9; p.box((.2*math.cos(t), .2*math.sin(t), .45), (.05, .12, .1), 'Sack', (random.uniform(-10, 10), 22, math.degrees(t)))
    for x, y, r in ((-.07, .05, 0), (.08, .02, 14), (-.01, -.09, -10)): p.cyl((x, y, .45), .055, .14, 'Metal', 9, rot=(r, r*.6, 0)); p.cyl((x, y, .45), .062, .085, CANS, 9, rot=(r, r*.6, 0))
    p.box((0, -.262, .17), (.2, .03, .13), 'Paper', (3, 0, 0))
def litter(p):   # puste puszki na podlodze
    for i in range(11): tin(p, random.gauss(0, .55), random.gauss(0, .45), 0, random.uniform(0, 180))
    for i in range(3): p.box((random.gauss(0, .5), random.gauss(0, .5), .06), (.2, .14, .11), ['Cardboard', 'CardboardB'], (random.uniform(-9, 9), 0, random.uniform(0, 180)))
def bollard(p): p.cyl((0, 0, .5), .09, 1., 'HayB', 9); p.cyl((0, 0, .8), .094, .1, 'Iron', 9)
def lamp(p):
    p.cyl((0, 0, .2), .2, .4, 'StoneB', 8); p.cyl((0, 0, 3.), .075, 5.6, 'Metal', 8, .055); p.beam((0, 0, 5.75), (0, -1.6, 6.05), .08, .08, 'Metal'); p.box((0, -1.7, 6.), (.26, .7, .1), 'Iron', (10, 0, 0)); p.box((0, -1.72, 5.94), (.18, .5, .03), 'PaperB', (10, 0, 0))
def chain(p):   # siatka 3 m wzdluz x
    for x in (-1.5, 1.5): p.cyl((x, 0, 1.), .04, 2.1, 'Metal', 7)
    for z in (.08, 1.95): p.beam((-1.5, 0, z), (1.5, 0, z), .035, .035, 'Metal')
    n = 12
    for i in range(-7, n):
        for s in (0, 1):
            x0 = -1.5+i*.25; a, b = max(x0, -1.5), min(x0+1.87, 1.5)
            if b-a < .05: continue
            z = lambda x: .08+(x-x0); q = (a, z(a)), (b, z(b)); q = [(x*(1-2*s), v) for x, v in q]; p.beam((q[0][0], 0, q[0][1]), (q[1][0], 0, q[1][1]), .009, .012, 'StoneB')
def barrier(p):   # betonowa zapora 2 m
    p.mesh([(-1., -.3, 0), (1., -.3, 0), (1., .3, 0), (-1., .3, 0), (-1., -.1, .85), (1., -.1, .85), (1., .1, .85), (-1., .1, .85)], [(0, 3, 2, 1), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (4, 5, 6, 7)], 'Stone')
    for x in (-.65, 0, .65): p.box((x, -.205, .45), (.3, .02, .5), 'BarnA', (-13.2, 0, 0))
def lockdoor(m, w, h, chainlock):
    def f(p):   # zamkniete drzwi z desek, do rozbicia, przod = -y
        n = 6
        for i in range(n): p.box((-w/2+(i+.5)*w/n, random.uniform(-.004, .004), h/2), (w/n-.008, .055, h), m)
        for y in (-.045, .045):
            for z in (.35, h-.35): p.box((0, y, z), (w-.04, .035, .16), 'WoodDark')
            a = math.degrees(math.atan2(h-.95, w-.1)); p.box((0, y, h/2), (math.hypot(w-.25, h-.95), .03, .14), 'WoodDark', (0, -a, 0))
        for y in (-.08, .08): p.box((w/2-.16, y, 1.02), (.1, .03, .22), 'Metal'); p.cyl((w/2-.16, y*1.3, 1.06), .035, .06, 'Iron', 8, rot=(90, 0, 0))
        if chainlock:
            for i in range(9): p.box((-w/2+.1+i*(w-.2)/8, -.1, 1.25+.02*math.sin(i*2)), (.13, .03, .05), 'Iron', (i*90, random.uniform(-14, 14), 0))
            p.box((.05, -.13, 1.16), (.13, .06, .14), 'HayB')
    return f
def notice(p): p.box((0, 0, 0), (.42, .02, .3), 'PaperB'); [p.box((0, -.012, .08-i*.055), (.3, .005, .018), 'Iron') for i in range(4)]
def sink(p):   # umywalka, plecy = +y
    p.ab(-.08, .08, .0, .16, 0, .74, "StoneB"); p.ab(-.29, .29, -.24, .2, .74, .88, "PaperB"); p.ab(-.22, .22, -.18, .1, .876, .885, "Stone"); p.box((0, .14, .96), (.05, .05, .16), "Metal"); p.box((0, .06, 1.03), (.04, .18, .035), "Metal")
def desk(p):
    p.ab(-.8, .8, -.38, .38, .72, .77, 'WoodB'); p.ab(-.78, -.4, -.34, .34, 0, .72, 'WoodA'); p.ab(.4, .78, -.34, .34, 0, .72, 'WoodA'); p.ab(-.4, .4, .28, .32, .25, .72, 'WoodDark')
    for x in (-.59, .59): [p.box((x, -.35, .13+i*.23), (.34, .03, .2), 'WoodC') for i in range(3)]
    p.box((.3, .1, .95), (.42, .34, .32), 'StoneB', (0, 0, 14)); p.box((.26, -.075, .96), (.34, .012, .24), 'Iron', (0, 0, 14)); p.box((.2, -.22, .785), (.42, .15, .03), 'Stone', (0, 0, 8))
    for i in range(6): p.box((random.uniform(-.65, 0), random.uniform(-.28, .28), .775+i*.002), (.2, .28, .004), ['Paper', 'PaperB'], (0, 0, random.uniform(-60, 60)))
def filing(p): p.ab(-.24, .24, -.28, .28, 0, 1.3, 'StoneB'); [p.box((0, -.29-(.12 if i == 2 else 0), .22+i*.42), (.42, .03+(.24 if i == 2 else 0), .38), 'Metal') for i in range(3)]; [p.box((0, -.32-(.24 if i == 2 else 0), .26+i*.42), (.14, .02, .03), 'Iron') for i in range(3)]
def scrapheap(p):   # duza sterta zlomu i belek
    for i in range(26): a = random.uniform(0, 6.28); r = random.uniform(0, 1.3); p.beam((r*math.cos(a), r*math.sin(a), .08+.5*(1.3-r)), (r*math.cos(a)+random.uniform(-1.3, 1.3), r*math.sin(a)+random.uniform(-1.1, 1.1), random.uniform(.05, .9)*(1.6-r)/1.6), .13, .06, ['WoodGray', 'WoodGrayB', 'WoodB', 'BarnB', 'Rust'])
    for i in range(12): a = random.uniform(0, 6.28); r = random.uniform(.2, 1.5); p.box((r*math.cos(a), r*math.sin(a), .1+.35*(1.5-r)), (random.uniform(.5, 1.1), random.uniform(.4, .8), .03), SHEET+['Rust'], (random.uniform(-35, 35), random.uniform(-35, 35), random.uniform(0, 180)))
    p.cyl((.9, -.9, .29), .3, .2, 'Tire', 10); p.cyl((1.1, -.75, .5), .3, .2, 'Tire', 10, rot=(24, 0, 0)); p.cyl((-1.1, .5, .44), .29, .88, 'RustB', 10, rot=(90, 0, 30))

# ================= ZIEMIA =================
RY = -23.5   # os drogi
def base_h(x, y):
    dx = max(abs(x)-34, 0); dy = max(y-30, -32-y, 0); r = math.hypot(dx, dy); s = min(1, r/16); s = s*s*(3-2*s); rd = min(1, max(0, abs(y-RY)-4)/7)
    h = s*(noise.noise((x*.055, y*.055, 3))*1.5+.45)*rd; q = max(abs(x), abs(y))
    if q > 60: h += ((q-60)/50)**1.4*9*(.12+.88*rd)*(1+.5*noise.noise((x*.03, y*.03, 9)))
    return h
def h2(x, y):
    if abs(abs(x)-60) > .05 and abs(abs(y)-60) > .05 or max(abs(x), abs(y)) > 60.05: return base_h(x, y)
    ay = abs(abs(x)-60) <= .05; u = y if ay else x; a = math.floor(u/6+1e-6)*6; k = (u-a)/6; f = lambda q: base_h(x, q) if ay else base_h(q, y)
    return f(a)*(1-k)+f(a+6)*k if k > 1e-4 else f(a)
def ground():
    st = 1.2; inner = P('Ground'); outer = P('Ground_Horizon')
    def paved(x, y, e):
        if abs(y-RY) < 3.7+e*.5: return 1
        if -20+e < x < 18.5+e and -16.5+e < y < 1: return 1
        if -9+e < x < 1+e and -21 < y < -15: return 1
        if 13 < x < 24+e*2 and 1.5+e < y < 17+e*2: return 2
        return 1 if 13 < x < 18+e and -4 < y < 3 else 0
    def cell(p, x, y, s):
        def v(a, b):
            q = max(abs(a), abs(b)); j = 0 if 59.9 <= q <= 60.1 else .26
            if j and abs(b-RY) < 6: j = .1
            a2 = a+noise.noise((a*1.7, b*1.7, 5))*j*s; b2 = b+noise.noise((a*1.7, b*1.7, 8))*j*s; return (a2, b2, h2(a2, b2) if j else h2(a2, b2))
        q = [v(x, y), v(x+s, y), v(x+s, y+s), v(x, y+s)]; tr = ((0, 1, 2), (0, 2, 3)) if (round(x/s)+round(y/s)) % 2 else ((0, 1, 3), (1, 2, 3))
        for t in tr:
            cx = sum(q[i][0] for i in t)/3; cy = sum(q[i][1] for i in t)/3; k = noise.noise((cx*.16, cy*.16, 1)); e = noise.noise((cx*.5, cy*.5, 2)); r = max(abs(cx)-32, cy-29, -32-cy); pv = paved(cx, cy, e) if s < 3 else (abs(cy-RY) < 3.2)
            if pv: m = 'AsphaltB' if k > .18 else ('AsphaltC' if k < -.28 else 'Asphalt'); m = ('GrassB' if e > .3 else 'DirtB') if noise.noise((cx*.9, cy*.9, 12)) > (.42 if pv == 1 else .22) and abs(cy-RY) > 3 else m
            elif paved(cx, cy, e-.9) or paved(cx-.8, cy, e) or paved(cx+.8, cy, e): m = 'DirtB'
            elif r > 2+5*k: m = 'Forest' if noise.noise((cx*.2, cy*.2, 6)) > 0 else 'ForestB'
            else: m = 'GrassC' if k > .22 else ('Grass' if k > -.15 else 'GrassB')
            p.mesh([q[i] for i in t], [(0, 1, 2)], m)
    for i in range(100):
        for j in range(100): cell(inner, -60+i*st, -60+j*st, st)
    for i in range(-20, 20):
        for j in range(-20, 20):
            x, y = i*6, j*6
            if not (-60 <= x < 60 and -60 <= y < 60): cell(outer, x, y, 6)
    # namalowane linie, pekniecia, kaluze
    p = P('Ground_Paint'); Z = .012
    def paint(x0, x1, y0, y1):
        lx = x1-x0 > y1-y0; a, b = (x0, x1) if lx else (y0, y1); u = a
        while u < b-.05:
            w = min(b, u+random.uniform(.5, 1.4))
            if random.random() > .17: p.ab(u, w-.02, y0, y1, 0, Z, 'LinePaint') if lx else p.ab(x0, x1, u, w-.02, 0, Z, 'LinePaint')
            u = w
    for x in range(-58, 58, 5): paint(x, x+2.4, RY-.07, RY+.07)
    paint(-59, 59, RY-3.25, RY-3.13); paint(-59, -10, RY+3.13, RY+3.25); paint(2, 59, RY+3.13, RY+3.25)
    for i in range(6): paint(-18.6+i*2.75, -18.5+i*2.75, -8.4, -3.2) if i < 4 else None
    for i in range(6): paint(1.4+i*2.85, 1.5+i*2.85, -8.4, -3.2)
    for i in range(6): paint(-7.4+i*1.25, -6.8+i*1.25, -8., -3.1)
    def crack(x, y, a, n, w=.05):
        for i in range(n):
            l = random.uniform(.4, 1.1); a += random.uniform(-.7, .7); x2, y2 = x+l*math.cos(a), y+l*math.sin(a); p.beam((x, y, .004), (x2, y2, .004), w, .012, 'Iron')
            if random.random() < .28 and n > 3: crack(x2, y2, a+random.choice((-1, 1))*1.1, n//2, w*.7)
            x, y = x2, y2
    for i in range(13): crack(random.uniform(-45, 45), RY+random.uniform(-2.5, 2.5), random.uniform(0, 6.28), 6)
    for i in range(12): crack(random.uniform(-17, 16), random.uniform(-14.5, -3.5), random.uniform(0, 6.28), 6)
    for i in range(4): crack(random.uniform(16, 22), random.uniform(4, 14), random.uniform(0, 6.28), 5)
    ex('Ground', [inner.obj(), outer.obj(), p.obj()])

store()
for n, f in dict(ShelfA=gondola(.45), ShelfB=gondola(.28, .1), ShelfC=gondola(.15, .28), ShelfFallen=fallen, Rack=rack, Checkout=checkout, ShopCart=cart_shop, Baskets=basket, Dumpster=dumpster, CarRed=car('CarRed', 'CarRedB', False), CarTan=car('CarTan', 'CarTanB', True),
    Pallet=pallet, Boxes=boxes, BoxOpen=box1, FoodBag=foodbag, EmptyCans=litter, Bollard=bollard, LampPost=lamp, ChainFence=chain, Barrier=barrier, DoorBack=lockdoor(GRAY, 1.18, 2.2, False), DoorWarehouse=lockdoor(OLD, 1.18, 2.2, True), Desk=desk, FilingCabinet=filing, ScrapHeap=scrapheap, Sink=sink).items(): prop(n, f)
ground()
x = -40
for objs in ALL[1:-1]:
    w = max(v.co.x for o in objs for v in o.data.vertices)-min(v.co.x for o in objs for v in o.data.vertices)
    for o in objs: o.location = (x+w/2, -45, 0)
    x += w+1.2
for o in ALL[-1]: o.location.y = 160
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(_here, 'AbandonedStore.blend')); print('DONE')
