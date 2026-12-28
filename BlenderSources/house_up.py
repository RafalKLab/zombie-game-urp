# Ulepszenie domu: okna, drzwi i wieza na dachu. blender -b -P house_up.py -- <folder na fbx>
import os
here = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(here, 'rooms.py'), encoding='utf-8').read()
exec(src[:src.index('def bed_pallet')])
full = open(os.path.join(here, 'starting_base.py'), encoding='utf-8').read()
random.seed(77)
SCRAPW = ['WoodGray', 'WoodGrayB', 'WoodB', 'WoodA', 'WoodDark']; TIN = ['Rust', 'RustB', 'Metal', 'SidingC']

def nail(p, x, y, z, s=-1): p.box((x, y+s*.012, z), (.03, .02, .03), 'Iron')
def board(p, a, b, y, w, m=None, t=.035):   # deska w plaszczyznie sciany, z gwozdziami
    a = Vector((a[0], y, a[1])); b = Vector((b[0], y, b[1])); d = (b-a).normalized(); m = m or random.choice(SCRAPW)
    ang = math.degrees(math.atan2(d.z, d.x)); c = (a+b)/2; p.box(c, ((b-a).length, t, w), m, (RND(-1.5, 1.5), -ang, 0))
    for e, s in ((a, 1), (b, -1)):
        q = e+d*s*.07
        for k in (-.25, .25): nail(p, q.x-d.z*w*k, y-t/2, q.z+d.x*w*k)
def plate(p, x0, x1, z0, z1, y, m, tilt=0):   # blacha z nitami
    c = ((x0+x1)/2, y, (z0+z1)/2); p.box(c, (x1-x0, .014, z1-z0), m, (0, tilt, 0)); R = Euler((0, math.radians(tilt), 0)).to_matrix()
    for u in (-1, 0, 1):
        for v in (-1, 1): q = Vector(c)+R@Vector((u*((x1-x0)/2-.05), 0, v*((z1-z0)/2-.05))); p.cyl((q.x, y-.012, q.z), .016, .014, 'Iron', 6, rot=(90, 0, 0))
def rebar(p, a, b, m='Rust'): pipe(p, a, b, .014, m)
def frame(p, W, H, d=.36, th=.1):   # rama z belek, przykrywa stara biala rame; srodek otworu = 0,0,0
    w, h = W/2, H/2
    for s in (-1, 1): p.box((s*(w+th/2-.03), 0, RND(-.01, .01)), (th, d, H+.2), ['WoodGray', 'WoodDark'], (0, RND(-.8, .8), 0))
    p.box((0, 0, h+th/2-.03), (W+.3, d+.03, th), 'WoodB', (0, RND(-1, 1), 0)); p.box((0, 0, -h-th/2+.03), (W+.34, d+.06, th), 'WoodDark', (0, RND(-.8, .8), 0))
    for sx in (-1, 1):   # katowniki
        for sz in (-1, 1): plate(p, sx*(w+.02)-.1, sx*(w+.02)+.1, sz*(h+.02)-.09, sz*(h+.02)+.09, -d/2-.03, 'Metal', RND(-6, 6))
# --- okna na parterze: zabite, ale swiatlo przechodzi szparami
def ground_a(p):
    W, H = 1.2, 1.25; frame(p, W, H); y = -.225
    for z, t, w in ((-.52, .02, .19), (-.27, -.05, .17), (.03, .04, .2), (.29, -.02, .15), (.53, .05, .18)): board(p, (-.74+RND(-.05, .05), z-t), (.74+RND(-.05, .05), z+t), y-RND(0, .012), w)
    corr(p, .2, -.27, -.6, .62, .74, 'RustB', 4); board(p, (-.7, -.62), (.45, .66), -.3, .13, 'WoodDark'); rebar(p, (-.62, .12, -.1), (.62, .12, .08))
def ground_b(p):
    W, H = 1.2, 1.25; frame(p, W, H); y = -.23
    corr(p, -.3, y, -.7, .66, 1.34, 'Rust', -2); plate(p, .1, .7, -.66, -.12, y-.03, 'Metal', 5)
    for x, t in ((.17, .03), (.39, -.03), (.6, .02)): board(p, (x-t, -.7), (x+t, .72), y, .14)
    board(p, (-.76, .3), (.76, .38), y-.06, .15, 'WoodB'); board(p, (-.6, -.3), (.6, -.2), .2, .14)
def ground_c(p):
    W, H = 1.2, 1.25; frame(p, W, H); y = -.225
    for x, t in ((-.5, .02), (-.27, -.02), (-.03, .03), (.27, -.04), (.51, .01)): board(p, (x-t, -.68), (x+t, .7), y, .165)
    plate(p, -.68, .1, .12, .62, y-.035, 'RustB', -4); plate(p, .02, .72, -.6, -.2, y-.035, 'SidingC', 3)
    pipe(p, (-.78, y-.07, -.36), (.78, y-.07, -.28), .024, 'Rust'); pipe(p, (-.78, y-.07, .02), (.78, y-.07, .07), .022, 'RustB')
# --- okna na pietrze: bez szyb, wzmocnione, da sie patrzec
def upper_a(p):
    W, H = 1.2, 1.1; frame(p, W, H, .38, .13); y = -.235
    plate(p, -.72, .74, -.66, -.27, y-.01, 'Rust', 1); board(p, (-.76, -.24), (.76, -.2), y-.04, .1, 'WoodDark')
    for x in (-.3, .3): rebar(p, (x, -.05, -.56), (x+RND(-.02, .02), -.05, .56))
    corr(p, -.93, -.24, -.5, .42, 1.05, 'RustB', 3); corr(p, .95, -.24, -.55, .44, 1.0, 'Metal', -4)
    board(p, (-.7, .5), (.7, .55), y, .12)
def upper_b(p):
    W, H = 1.2, 1.1; frame(p, W, H, .38, .13); y = -.235
    for z in (-.5, -.33): board(p, (-.78, z), (.76, z+RND(-.03, .03)), y, .155)
    corr(p, .28, y-.05, -.68, .7, .42, 'Metal', 4)
    rebar(p, (0, -.05, -.56), (.02, -.05, .56)); rebar(p, (-.62, -.03, .3), (.62, -.03, .34), 'RustB')
    board(p, (-.95, -.62), (-.92, .6), y, .2, 'WoodGray'); board(p, (-.78, -.6), (-.77, .55), y-.02, .16, 'WoodB'); plate(p, .72, 1.08, -.5, .5, y, 'RustB', -3)
def win_plan(p):   # rusztowanie okna
    for s in (-1, 1): p.box((s*.66, -.2, 0), (.07, .05, 1.5), 'WoodNew', (0, s*1.5, 0))
    p.box((0, -.23, .62), (1.5, .04, .09), 'WoodNewB', (0, 2, 0)); p.box((0, -.23, -.5), (1.5, .04, .09), 'WoodNew', (0, -3, 0)); p.box((-.05, -.25, .05), (1.75, .03, .08), 'WoodNewB', (0, 38, 0))
# --- drzwi. srodek progu = 0,0,0, otwor 1.1 x 2.15
def door_frame(p):
    for s in (-1, 1): p.box((s*.6, 0, 1.08), (.15, .4, 2.22), 'WoodDark', (0, s*.3, 0)); plate(p, s*.6-.09, s*.6+.09, .1, .55, -.215, 'Metal', 2*s); plate(p, s*.61-.09, s*.61+.09, 1.5, 1.9, -.215, 'Rust', -2*s)
    p.box((0, -.02, 2.22), (1.6, .46, .17), 'WoodB', (0, 1, 0)); pipe(p, (-.78, -.27, 2.2), (.8, -.27, 2.25), .035, 'Rust'); p.ab(-.55, .55, -.2, .2, -.02, .025, 'Metal')
    for x in (-.5, -.2, .15, .45): p.beam((x, -.24, 2.28), (x+RND(-.05, .05), -.5, 2.44), .03, .03, 'Iron')   # kolce nad wejsciem
def door_leaf(p):   # zawias przy x=0, skrzydlo w +x, przod -y
    W, H = 1.05, 2.1
    for i in range(6): p.box(((i+.5)*W/6, 0, H/2+.03+RND(-.012, .012)), (W/6-.012, .05, H-.03), SCRAPW, (0, RND(-.4, .4), 0))
    for y in (-.036, .036):
        for z in (.3, 1.78): p.box((W/2, y, z), (W-.04, .025, .14), 'Metal' if y < 0 else 'WoodDark', (0, RND(-1, 1), 0))
    corr(p, .56, -.055, .4, .8, .72, 'RustB', 2); plate(p, .1, .95, 1.2, 1.66, -.055, 'Metal', -2); plate(p, .06, .5, .95, 1.3, -.066, 'Rust', 5)
    p.box((.55, -.075, 1.47), (.3, .02, .06), 'Iron'); p.beam((.08, .055, .36), (.97, .055, 1.72), .12, .03, 'WoodDark')
    for s in (-1, 1): pipe(p, (.93, s*.09, .92), (.93, s*.09, 1.2), .016, 'Iron'); [p.box((.93, s*.06, z), (.03, .07, .03), 'Iron') for z in (.93, 1.19)]
    p.box((.6, .075, .75), (.62, .05, .09), 'Rust', (0, 0, 0))
    for z in (.25, 1.05, 1.85): p.cyl((0, 0, z), .035, .16, 'Iron', 8)
def door_plan(p):
    for s in (-1, 1): p.box((s*.62, -.22, 1.1), (.08, .05, 2.25), 'WoodNew', (0, s, 0))
    p.box((0, -.25, 2.2), (1.5, .04, .1), 'WoodNewB', (0, 2, 0))
# ---------- dach z otworem na wieze ----------
HX0, HX1, HY0, HY1 = 1.35, 3.85, -3.0, -.25
def roof_parts():
    """te same dachowki co w domu (to samo ziarno), bez tych w otworze"""
    global random
    keep = export; got = {}
    ns = dict(globals()); s = full[:full.index('house(); barn(); pigsty()')].replace('bpy.ops.wm.read_factory_settings(use_empty=True)', '')
    ns['__file__'] = os.path.join(here, 'starting_base.py'); exec(s, ns)
    ns['export'] = lambda n, objs: got.update({o.name: o for o in objs}); ns['house']()
    return got['House_Roof'], got['House_Rafters']
def roof_with_hole():
    ro, rf = roof_parts(); p = P('Roof')
    for o, name in ((ro, 'r'),):
        me = o.data; vs = [v.co.copy() for v in me.vertices]; mats = [m.name.split('.')[0][3:] for m in me.materials]; k = 0
        fs = [(list(f.vertices), mats[f.material_index]) for f in me.polygons]
        box = {}   # kazda dachowka to 6 scian po 4 wierzcholki z tej samej osemki
        for f, m in fs: box.setdefault(min(f)//8 if max(f)//8 == min(f)//8 else -1, []).append((f, m))
        cut = 0
        for i, faces in box.items():
            ids = sorted({v for f, _ in faces for v in f}); xs = [vs[v].x for v in ids]; ys = [vs[v].y for v in ids]
            if i >= 0 and max(ys) < 0 and max(xs) > HX0 and min(xs) < HX1 and max(ys) > HY0 and min(ys) < HY1+.1: cut += 1; continue
            mp = {v: j for j, v in enumerate(ids)}; q = {}
            for f, m in faces: q.setdefault(m, []).append([mp[v] for v in f])
            for m, ff in q.items(): p.mesh([vs[v] for v in ids], ff, m)
        print('DACHOWKI wyciete', cut, 'z', len(box))
    # obrobka blacharska wokol wiezy
    sl = 2.9/4; rz = lambda y: 8.5+y*sl; ang = math.degrees(math.atan(sl))
    def sheet(x, y, w, l, m, yaw=0):
        n = max(4, round(w/.08)); R = Euler((math.radians(ang), 0, math.radians(yaw))).to_matrix(); a = []
        for i in range(n+1):
            for q in (-l/2, l/2): a.append(Vector((x, y, rz(y)+.11))+R@Vector((-w/2+w*i/n, q, .018*(1 if i % 2 else -1))))
        F = [(2*i, 2*i+2, 2*i+3, 2*i+1) for i in range(n)]; p.mesh(a, F, m); p.mesh([v-Vector((0, 0, .008)) for v in a], [f[::-1] for f in F], m)
    sheet(1.03, -2.5, .72, 1.5, 'Rust', 2); sheet(1.0, -1.35, .74, 1.6, 'RustB', -3); sheet(1.05, -.45, .7, .9, 'Metal', 2); sheet(4.0, -2.3, .55, 1.6, 'RustB', 2); sheet(3.98, -1.0, .5, 1.5, 'Rust', -2)
    sheet(1.9, -3.2, 1.3, .7, 'Metal', 1); sheet(3.1, -3.25, 1.3, .7, 'Rust', -2)
    objs = [p.obj()]
    f = P('Rafters'); sl2 = (8.5-5.6)/4; ev = 5.6-.6*sl2
    for i in range(10):
        x = -5+.25+i*(10-.5)/9
        for s in (-1, 1):
            z = lambda y: ev-.08+(4.55-y)*(8.4-ev+.08)/4.55
            if s < 0 and HX0 < x < HX1: f.beam((x, -4.55, z(4.55)), (x, -1.7, z(1.7)), .09, .15, 'WoodDark'); f.beam((x, -.2, z(.2)), (x, 0, 8.4), .09, .15, 'WoodDark')
            else: f.beam((x, s*4.55, ev-.08), (x, 0, 8.4), .09, .15, 'WoodDark')
    for s in (-1, 1): f.ab(-5.5, 5.5, s*4.55-.05, s*4.55+.05, ev-.16, ev+.02, 'TrimWhite')
    for y in (-2.2, 2.2): f.ab(-5, 5, y-.06, y+.06, 8.5-2.2*sl2-.28, 8.5-2.2*sl2-.16, 'WoodDark')
    f.beam((HX0-.1, -.22, rz(-.22)-.12), (HX1+.1, -.22, rz(-.22)-.12), .1, .14, 'WoodB'); objs.append(f.obj())
    c = P('Roof_Col'); ridge = lambda y: (y, 8.5-abs(y)*sl2)
    def slab(x0, x1, y0, y1): (a, b), (d, e) = ridge(y0), ridge(y1); c.beam(((x0+x1)/2, a, b), ((x0+x1)/2, d, e), x1-x0, .06, 'WoodDark')
    slab(-5.55, 5.55, 4.6, 0); slab(-5.55, 1.25, -4.6, 0); slab(3.95, 5.55, -4.6, 0); slab(1.25, 3.95, -4.6, -3.1); slab(1.25, 3.95, -.18, 0); objs.append(c.obj())
    export('SB_HouseRoofB', objs)
# ---------- wieza. poklad: x 1.3..3.9, y -3.1..-.25, z 7.5. srodek modeli = (2.6,-1.7,7.5)
CX, CY, DZ = 2.6, -1.7, 7.5; X0, X1, Y0, Y1 = -1.3, 1.3, -1.4, 1.45; LX = -.15; LY = .55   # drabina: x 2.45, y -1.15
def deck(p):
    y = Y0
    while y < Y1-.02:
        e = min(y+RND(.17, .24), Y1); cuts = [(LX-.36, LX+.36)] if e > LY-.02 else []
        for a, b in minus(X0+RND(-.05, .03), X1+RND(-.03, .05), cuts): p.box(((a+b)/2, (y+e)/2, -.03+RND(-.004, .004)), (b-a, e-y-.014, .045), SCRAPW, (0, RND(-.4, .4), RND(-.4, .4)))
        y = e
    for x in (X0+.1, LX-.44, LX+.44, X1-.1): p.beam((x, Y0-.05, -.13), (x, Y1, -.13), .09, .14, 'WoodDark')
    for yy in (Y0+.08, LY-.1): p.ab(X0-.08, X1+.08, yy-.05, yy+.05, -.3, -.2, 'WoodB')
    rz = lambda yy: 8.5+(yy+CY)*.725-DZ
    for x in (X0+.05, X1-.05): p.box((x, Y0+.08, (rz(Y0)-.25-.2)/2), (.13, .13, -rz(Y0)+.25), 'WoodDark', (0, RND(-1, 1), 0)); p.beam((x, Y0+.1, -.95), (x, Y0+1.0, -.22), .08, .08, 'WoodB')
    p.beam((X0+.05, Y0+.02, -1.0), (0, Y0+.02, -.25), .08, .06, 'WoodGray'); p.beam((X1-.05, Y0+.02, -1.0), (0, Y0+.02, -.25), .08, .06, 'WoodGray')
    # fartuch z przodu, zeby nie swiecilo pustka
    corr(p, -.75, Y0-.04, -1.1, .95, .95, 'RustB', 1); corr(p, .2, Y0-.05, -1.12, 1.0, .93, 'Rust', -2); corr(p, .98, Y0-.03, -1.08, .6, .9, 'Metal', 2)
    for s, x in ((-1, X0-.03), (1, X1+.03)):
        for i in range(5):
            yy = Y0+.15+i*.3; h = -rz(yy)-.02
            if h > .1: p.box((x, yy, -h/2-.03), (.03, .27, h+.05), SCRAPW+TIN, (0, 0, RND(-1, 1)))
def ladder(p):   # stoi na podlodze pokoju: 0 = podloga (z 3.2)
    H = 5.25
    for s in (-1, 1): pipe(p, (s*.24, 0, 0), (s*.23, 0, H), .028, 'Rust' if s < 0 else 'RustB')
    n = 15
    for i in range(n):
        z = .28+i*.3
        if i in (4, 10): p.box((0, .01, z), (.6, .035, .07), 'WoodGray', (0, 2, 0))
        else: pipe(p, (-.25, 0, z), (.25, 0, z), .017, 'Metal' if i % 3 else 'Rust')
    for z in (1.0, 2.6, 4.0):
        for s in (-1, 1): wrap(p, (s*.24, 0, z), .042, .07)
def sandbag(p, x, y, z, rz=0): p.box((x, y, z+.075), (.46, .26, .15), ['Cloth', 'PlasterOld', 'Mattress'], (RND(-3, 3), RND(-3, 3), rz+RND(-5, 5))); p.box((x, y, z+.075), (.52, .17, .1), 'Cloth', (0, 0, rz))
def par_front(p):
    y = Y0
    for x in (X0+.04, 0, X1-.04): pipe(p, (x, y, -.1), (x, y, 1.12), .035, RUST)
    pipe(p, (X0, y, 1.04), (X1, y, 1.08), .03, 'Rust'); pipe(p, (X0, y, .55), (X1, y, .52), .024, 'Metal')
    corr(p, -.82, y-.05, .02, .92, .98, 'Rust', 2); plate(p, -.38, .42, .1, .88, y-.055, 'Metal', -2); corr(p, .86, y-.05, .0, .84, .92, 'RustB', -3)
    for i in range(4): sandbag(p, -.9+i*.52, y+.17, 0)
    for i in range(3): sandbag(p, -.64+i*.52, y+.17, .15)
    p.cyl((.02, y-.08, .55), .27, .02, 'BarnA', 8, rot=(90, 22, 0)); p.box((.02, y-.095, .55), (.34, .01, .06), 'PaperB', (0, 2, 0))   # stary znak
def par_side(s):
    def f(p):
        x = 0; a, b = Y0, Y1-.15
        for y in (a+.05, (a+b)/2, b): pipe(p, (x, y, -.1), (x, y, 1.1), .033, RUST)
        pipe(p, (x, a, 1.05), (x, b, 1.02), .03, 'RustB'); L = b-a
        if s < 0:   # lewa: stare drzwi lezace na boku i deski
            p.box((x-.05, a+.98, .47), (.045, 1.85, .86), 'SidingC', (1.5, 0, 0)); p.box((x-.078, a+.55, .47), (.012, .6, .6), 'SidingB', (1.5, 0, 0)); p.box((x-.078, a+1.4, .47), (.012, .6, .6), 'SidingB', (1.5, 0, 0))
            for z in (.2, .5, .82): p.box((x-.05, b-.4, z), (.035, .8, .17), SCRAPW, (RND(-3, 3), 0, 0))
        else:   # prawa: palety i blacha
            for yy in (a+.6, a+1.72):
                for z in (.12, .33, .54, .75, .94): p.box((x+.06, yy, z), (.025, 1.08+RND(-.04, .04), .13), JUNKW, (RND(-1, 1), 0, 0))
                for d in (-.45, 0, .45): p.box((x+.02, yy+d, .5), (.07, .08, .95), 'WoodB')
            p.box((x+.09, a+1.15, .5), (.014, .8, .7), 'RustB', (4, 0, 0))
    return f
def top(p):   # daszek nad tylna czescia: slupki, blachy, plachta
    P4 = [(X0+.04, Y0+.75, 2.1), (X1-.04, Y0+.75, 2.02), (X0+.04, Y1-.12, 2.4), (X1-.04, Y1-.12, 2.35)]
    for x, y, h in P4: pipe(p, (x, y, -.05), (x+RND(-.03, .03), y, h), .036, RUST); wrap(p, (x, y, 1.12), .05, .08)
    p.beam((X0-.15, Y0+.75, 2.1), (X1+.15, Y0+.75, 2.02), .07, .08, 'WoodB'); p.beam((X0-.15, Y1-.12, 2.42), (X1+.15, Y1-.12, 2.37), .07, .08, 'WoodDark')
    def sheet(x, w, m, dz, o0, o1):
        n = round(w/.08); a = []
        for i in range(n+1):
            for y, z in ((Y0+.75-o0, 2.13-o0*.16), (Y1-.12+o1, 2.46+o1*.16)): a.append((x-w/2+w*i/n, y, z+dz+.018*(1 if i % 2 else -1)))
        F = [(2*i, 2*i+2, 2*i+3, 2*i+1) for i in range(n)]; p.mesh(a, F, m); p.mesh([(q[0], q[1], q[2]-.008) for q in a], [f[::-1] for f in F], m)
    sheet(-.92, .95, 'Rust', 0, .22, .2); sheet(-.08, .9, 'RustB', .03, .1, .28); sheet(.86, 1.05, 'Metal', .01, .3, .16)
    tz = lambda y: 2.15+(y+.65)*.1667
    tire(p, -.6, .5, tz(.5)-.015, .27, .16); [p.box((x, y, tz(y)+.05), (.22, .12, .08), ['Brick', 'BrickB'], (9, 0, RND(-40, 40))) for x, y in ((.8, .2), (.3, 1.1), (1.0, 1.0))]
    pipe(p, (X1-.04, Y1-.12, 2.3), (X1-.02, Y1-.12, 3.5), .022, 'Metal'); p.box((X1-.3, Y1-.12, 3.27), (.52, .015, .34), 'BarnA', (0, 4, 0)); p.box((X1-.62, Y1-.11, 3.2), (.14, .015, .2), 'BarnB', (0, -14, 0))   # choragiew
def tower_plan(p):
    for x in (X0, X1):
        for y in (Y0, Y1-.15): p.box((x, y, .1), (.08, .08, 2.4), 'WoodNew', (RND(-1.5, 1.5), RND(-1.5, 1.5), 0))
    for z in (-.05, 1.05): [p.box((0, y, z), (2.75, .05, .09), 'WoodNewB', (0, RND(-2, 2), 0)) for y in (Y0, Y1-.15)]; [p.box((x, 0, z), (.05, 2.8, .09), 'WoodNew', (RND(-2, 2), 0, 0)) for x in (X0, X1)]
def top_plan(p):
    for x in (X0+.04, X1-.04):
        for y in (Y0+.75, Y1-.12): p.box((x, y, 1.1), (.06, .06, 2.3), 'WoodNew', (RND(-1.5, 1.5), RND(-1.5, 1.5), 0))
    for y in (Y0+.75, Y1-.12): p.box((0, y, 2.2), (2.7, .05, .08), 'WoodNewB', (0, RND(-2, 2), 0))
def par_plan(p): p.box((0, 0, .6), (1.4, .04, .09), 'WoodNew', (0, 24, 0)); p.box((0, .01, .6), (1.4, .04, .09), 'WoodNewB', (0, -21, 0))
for n, f in dict(WinGroundA=ground_a, WinGroundB=ground_b, WinGroundC=ground_c, WinUpperA=upper_a, WinUpperB=upper_b, WinPlan=win_plan, DoorFrameB=door_frame, DoorLeafB=door_leaf, DoorPlan=door_plan,
    TowerDeck=deck, TowerLadder=ladder, TowerFront=par_front, TowerLeft=par_side(-1), TowerRight=par_side(1), TowerTop=top, TowerPlan=tower_plan, TowerPartPlan=par_plan, TowerTopPlan=top_plan).items(): prop(n, f)
roof_with_hole()
print('DONE')
