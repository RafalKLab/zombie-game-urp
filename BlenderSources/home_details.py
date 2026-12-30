# Dekoracje domu i podworka w StartingBase (rodzina, ktora wyjechala w pospiechu).
# Uruchomienie: blender -b -P home_details.py -- <folder na fbx>
# Rzeczy w domu maja wspolrzedne domu (jak w starting_base.py): x -4.8..4.8, y -3.8..3.8, przod = -y, parter z=.3, gora z=3.2
import os
_h4 = os.path.dirname(os.path.abspath(__file__)); _s4 = open(os.path.join(_h4, 'store_details.py'), encoding='utf-8').read(); __file__ = os.path.join(_h4, 'store_details.py')
exec(_s4[:_s4.index('# ---------- towar')])
random.seed(52); G, H = .3, 3.2
def out(name, fn): p = P(name); fn(p); export('HD_'+name, [p.obj()])
def rot2(x, y, r): a = math.radians(r); return x*math.cos(a)-y*math.sin(a), x*math.sin(a)+y*math.cos(a)
def move(p, k, x, y, z, r=0): p.v[k:] = [(*(lambda q: (q[0]+x, q[1]+y))(rot2(a, b, r)), c+z) for a, b, c in p.v[k:]]
def ball(p, c, r, m, n=8, sz=1.): [p.cyl((c[0], c[1], c[2]+z*r*sz), a*r, h*r*sz, m, n, b*r) for z, a, b, h in ((-.72, .45, .85, .5), (-.24, .85, 1, .46), (.22, 1, .85, .46), (.7, .85, .4, .5))]
# ---------- na scianie
def pic(w, u, v, du, dv, kind, r=0, m='WoodDark'):   # ramka z obrazkiem
    def q(x, y, d, a, b, t, c):   # warstwy co 2-3 mm, zeby nie migaly
        dx, dy = rot2(x, y, r)
        if d >= .022: d = .022+(d-.022)*2.4; t *= 2.4
        w.box(u+dx, v+dy, d, a, b, t, c, r)
    q(0, 0, 0, du, dv, .022, m); q(0, 0, .022, du-.05, dv-.05, .002, 'Paper'); W, V = du-.09, dv-.09; q(0, 0, .024, W, V, .002, {'land': 'ClothB', 'house': 'ClothB', 'sea': 'ClothB'}.get(kind, 'PaperB'))
    if kind in ('land', 'house', 'sea'):
        q(0, -V*.3, .026, W, V*.4, .002, 'Blue' if kind == 'sea' else 'Leaf'); q(W*.24, V*.28, .026, V*.16, V*.16, .002, 'HayB')
        if kind == 'land': q(-W*.2, -V*.04, .025, W*.5, V*.26, .002, 'Forest'); q(W*.15, -V*.36, .028, W*.12, V*.27, .002, 'Dirt'); [q(x*W, V*y, .029, W*.09, V*.24, .002, 'ForestB') for x, y in ((-.38, -.02), (-.24, .03), (.38, -.04))]
        if kind == 'house': q(-W*.05, -V*.03, .028, W*.34, V*.26, .002, 'SidingA'); q(-W*.05, V*.14, .029, W*.42, V*.12, .002, 'RoofA'); q(-W*.05, -V*.09, .03, W*.07, V*.15, .002, 'BarnA'); q(W*.33, -V*.03, .028, W*.18, V*.2, .002, 'BarnC')
        if kind == 'sea': q(-W*.12, -V*.05, .028, W*.26, V*.07, .002, 'WoodB'); q(-W*.1, V*.12, .028, W*.14, V*.24, .002, 'Paper')
        return
    def man(x, h, top, hair, s=1):
        s *= V; q(x*W, -V*.5+h*s*.3, .027, s*.2, h*s*.62, .002, top); q(x*W, -V*.5+h*s*.74, .029, s*.13, s*.16, .002, 'WoodNew'); q(x*W, -V*.5+h*s*.74+s*.075, .031, s*.15, s*.06, .002, hair)
    q(0, V*.1, .0255, W, V*.8, .0014, 'Folder' if kind != 'wed' else 'BlueB')
    if kind == 'family': man(-.3, 1., 'BlueB', 'WoodDark'); man(-.08, .93, 'BarnC', 'HayB'); man(.14, .66, 'Amber', 'HayB'); man(.32, .54, 'Leaf', 'WoodDark')
    if kind == 'wed': man(-.16, 1., 'Iron', 'WoodDark'); man(.14, .93, 'PaperB', 'HayB'); q(.14*W, V*.17, .0265, V*.24, V*.3, .0013, 'Paper')
    if kind == 'girl': man(0, 1.1, 'Amber', 'HayB')
    if kind == 'boy': man(0, 1.1, 'Leaf', 'WoodDark')
    if kind == 'dog': q(0, -V*.22, .027, W*.5, V*.3, .002, 'WoodA'); q(W*.2, V*.06, .029, W*.26, V*.26, .002, 'WoodA'); q(W*.1, V*.12, .031, W*.08, V*.2, .002, 'WoodDark'); q(W*.27, V*.09, .031, W*.04, V*.05, .002, 'Iron'); q(W*.17, -V*.09, .031, W*.2, V*.05, .002, 'BarnC')
def ghost(w, u, v, du, dv, m='Plaster'): w.box(u, v, 0, du, dv, .0025, m); w.box(u, v+dv*.4, 0, .012, .012, .03, 'Iron')   # slad po obrazku
def base(w, u0, u1, z): w.box((u0+u1)/2, z+.06, 0, u1-u0, .12, .016, 'WoodB'); w.box((u0+u1)/2, z+.125, 0, u1-u0, .015, .022, 'WoodA')
def crack(w, u, v, l=.5):   # pekniety tynk
    x, y = u, v
    for i in range(5): dx, dy = U(-.07, .07), -l/5*U(.7, 1.2); n = math.hypot(dx, dy); w.box(x+dx/2, y+dy/2, 0, .009*(1-i*.13), n+.01, .002, 'WoodGrayB', math.degrees(math.atan2(-dx, dy))+180); x += dx; y += dy
def curtain(w, u, v, m, torn=0, d=.15):   # zaslony po bokach okna, v = karnisz
    w.box(u, v, d+.02, 1.75, .028, .028, 'WoodDark'); [w.box(u+s*.89, v, d+.008, .05, .05, .052, 'WoodDark') for s in (-1, 1)]; [w.box(u+s*.8, v, 0, .025, .025, d+.03, 'Iron') for s in (-1, 1)]
    for s in (-1, 1):
        L = 1.45-(torn if s > 0 else 0)
        for i in range(5): l = L-U(0, .05)-(i*.09 if torn and s > 0 else 0); w.box(u+s*(.82-i*.072), v-.01-l/2, d+(.012 if i % 2 else .034), .078, l, .022, m, U(-1, 1)); w.box(u+s*(.82-i*.072), v+.012, d+.012, .02, .05, .045, 'WoodDark')
def sheet(w, u, v, kind, r=0):   # rysunek dziecka na tasmie
    def q(x, y, a, b, c, t=0, rr=0): dx, dy = rot2(x, y, r); w.box(u+dx, v+dy, .004+t*2.2, a, b, .003, c, r+rr)
    w.box(u, v, 0, .3, .22, .004, 'PaperB', r); [q(s*.13, .1, .05, .022, 'Folder', .002, s*40) for s in (-1, 1)]
    if kind == 'sun': q(.08, .05, .05, .05, 'HayB'); q(.08, .05, .05, .05, 'HayB', .001, 45); q(0, -.08, .27, .03, 'Leaf'); q(-.06, -.03, .08, .07, 'BarnC', .001); q(-.06, .02, .06, .06, 'RoofA', .0005, 45)
    if kind == 'us': [q(x, -.095+h/2, .024, h, c) for x, h, c in ((-.1, .12, 'Blue'), (-.05, .11, 'BarnC'), (0, .08, 'Amber'), (.04, .06, 'Leaf'))]; [q(x, -.095+h+.012, .026, .026, 'WoodNew', .001) for x, h in ((-.1, .12), (-.05, .11), (0, .08), (.04, .06))]; q(.1, -.075, .05, .024, 'WoodA'); q(.12, -.055, .02, .02, 'WoodA', .001)
    if kind == 'cow': q(-.02, -.02, .1, .05, 'Iron'); q(-.06, -.06, .014, .05, 'Iron'); q(.02, -.06, .014, .05, 'Iron'); q(.045, .01, .04, .035, 'Iron'); q(.11, -.03, .022, .1, 'BottleGreen'); q(.11, .03, .028, .028, 'BarnC', .001); q(0, -.09, .27, .008, 'Leaf')
def coat(w, u, v, m, m2, l=.75):
    w.box(u, v+.03, 0, .03, .03, .07, 'Iron'); w.box(u, v-l/2, .03, .36, l, .09, m); w.box(u, v-l*.45, .118, .015, l*.8, .008, m2)
    for s in (-1, 1): w.box(u+s*.2, v-l*.42, .035, .1, l*.72, .08, m, s*6); w.box(u+s*.09, v-l*.72, .118, .11, .1, .008, m2)
    w.box(u, v-.02, .03, .2, .09, .1, m2)
# ---------- rzeczy
def book(p, x, y, z, m, r=0, s=1): p.box((x, y, z+.018*s), (.15*s, .21*s, .034*s), m, (0, 0, r)); p.box((x+.004, y, z+.018*s), (.146*s, .2*s, .024*s), 'PaperB', (0, 0, r+.2))
def books(p, x, y, z, n=4): [book(p, x+U(-.02, .02), y+U(-.02, .02), z+i*.036, ['BarnB', 'Blue', 'Leaf', 'Amber', 'WoodDark', 'RugB'][i % 6], U(-25, 25)) for i in range(n)]
def plate(p, x, y, z, m='Ceramic', r=.11): p.cyl((x, y, z+.01), r*.62, .018, m, 12, r)
def jar(p, x, y, z, m='Glass', full=None):
    p.cyl((x, y, z+.075), .045, .15, m, 9); p.cyl((x, y, z+.16), .042, .022, ['BarnC', 'Metal', 'HayB'][int(U(0, 2.99))], 9)
    if full: p.cyl((x, y, z+.05), .0465, .08, full, 9)
def mug(p, x, y, z, m, r=0): cup(p, (x, y, z), .04, .085, m, 'WoodDark', 9); a, b = rot2(.055, 0, r); p.box((x+a, y+b, z+.045), (.03, .012, .05), m, (0, 0, r))
def boot(p, x, y, z, m, r=0, s=1.): k = len(p.v); p.box((0, 0, .035*s), (.1*s, .27*s, .07*s), 'Iron'); p.box((0, .01*s, .07*s), (.092*s, .25*s, .06*s), m); p.box((0, .075*s, .17*s), (.095*s, .11*s, .2*s), m); p.box((0, .075*s, .272*s), (.075*s, .09*s, .006*s), 'WoodDark'); move(p, k, x, y, z, r)
def pot(p, x, y, z, dead=True, s=1.):
    p.cyl((x, y, z+.09*s), .075*s, .18*s, 'Brick', 9, .105*s); p.cyl((x, y, z+.18*s), .115*s, .035*s, 'BrickB', 9); p.cyl((x, y, z+.196*s), .095*s, .01, 'Soil', 9)
    for i in range(6): a = i*60+U(-20, 20); l = U(.16, .3)*s; t = U(18, 45) if dead else U(8, 26); d = (math.cos(math.radians(a))*math.sin(math.radians(t)), math.sin(math.radians(a))*math.sin(math.radians(t)), math.cos(math.radians(t))); e = (x+d[0]*l, y+d[1]*l, z+.19*s+d[2]*l); p.beam((x, y, z+.19*s), e, .012, .012, 'WoodGrayB' if dead else 'Leaf'); p.box((e[0]+d[0]*.02, e[1]+d[1]*.02, e[2]-(.02 if dead else 0)), (.055, .035, .012), ['LeafDry', 'Dirt'] if dead else 'Leaf', (U(-40, 40), U(-40, 40), a))
def bucket(p, x, y, z, m='Metal', water=False, r=.15): cup(p, (x, y, z), r, .28, m, 'Blue' if water else 'Iron', 12); p.cyl((x, y, z+.275), r*1.04, .02, m, 12); [p.beam((x+s*r, y, z+.27), (x+s*r*.6, y+r*.7, z+.36), .012, .012, 'Iron') for s in (-1, 1)]; p.beam((x-r*.6, y+r*.7, z+.36), (x+r*.6, y+r*.7, z+.36), .012, .012, 'Iron')
def teddy(p, x, y, z, r=0):
    k = len(p.v); A, B = 'WoodA', 'WoodNew'; ball(p, (0, 0, .13), .12, A, 9, 1.1); ball(p, (0, -.02, .33), .1, A, 9); p.box((0, -.11, .13), (.12, .03, .13), B); p.box((0, -.115, .3), (.07, .05, .05), B); p.box((0, -.145, .315), (.028, .012, .02), 'Iron')
    for s in (-1, 1): p.cyl((s*.075, 0, .425), .036, .03, A, 8, rot=(90, 0, 0)); p.box((s*.038, -.112, .355), (.018, .012, .018), 'Iron'); p.cyl((s*.13, -.05, .17), .036, .17, A, 7, rot=(35, s*25, 0)); p.cyl((s*.085, -.16, .045), .045, .19, A, 7, rot=(90, 0, s*14)); p.cyl((s*.108, -.258, .05), .046, .012, B, 7, rot=(90, 0, s*14))
    p.box((0, -.09, .235), (.13, .03, .03), 'BarnC', (0, 8, 0)); p.box((-.035, -.118, .355), (.03, .006, .03), 'Iron', (0, 45, 0)); move(p, k, x, y, z, r)
def suitcase(p, x, y, z, r=0):   # otwarta, niedopakowana
    k = len(p.v); m, n = 'BarnB', 'WoodDark'
    for s in (-1, 1): p.box((s*.34, 0, .085), (.02, .46, .17), m)
    for s in (-1, 1): p.box((0, s*.23, .085), (.68, .02, .17), m)
    p.box((0, 0, .012), (.68, .46, .02), 'Cloth'); p.box((0, .4, .24), (.7, .47, .035), m, (62, 0, 0)); p.box((0, .385, .235), (.62, .4, .02), 'RugB', (62, 0, 0)); [p.box((s*.22, .24, .17), (.05, .05, .02), 'Metal') for s in (-1, 1)]; p.box((0, -.245, .1), (.16, .02, .035), n)
    for i, (a, b, c, t) in enumerate((('Blue', -.17, .06, 6), ('Amber', .14, .1, -8), ('PaperB', -.16, -.11, -4), ('Leaf', .17, -.1, 12))): p.box((b, c, .11+i*.012), (.28, .19, .1), a, (0, 0, t)); p.box((b, c, .165+i*.012), (.24, .15, .02), a, (0, 0, t+5))
    p.box((.3, -.3, .06), (.3, .22, .02), 'Amber', (0, 24, 18)); p.box((.43, -.36, .014), (.24, .2, .02), 'Amber', (0, 0, 30)); move(p, k, x, y, z, r)

def living_walls(p):
    W = On(p, (-4.8, 0, 0), '+x'); S = On(p, (0, -3.8, 0), '+y'); I = On(p, (1.33, 0, 0), '-x'); N = On(p, (0, 3.8, 0), '-y'); T = On(p, (0, STAIR, 0), '-y')
    base(W, -3.8, 3.8, G); base(S, .72, 4.8, G); base(S, -1.33, -.72, G); base(I, 1.62, 3.8, G); base(I, -STAIR, .18, G); base(N, -4.8, -3.02, G)
    # zdjecia wzdluz schodow
    pic(T, -.62, 1.45, .34, .42, 'girl', -2); pic(T, -.12, 1.62, .46, .36, 'family', 7); ghost(T, .4, 1.72, .32, .4); pic(T, .4, 1.22, .3, .24, 'dog', 1); pic(T, .92, 2.02, .32, .4, 'boy', -1)
    pic(N, -3.95, 1.95, .8, .55, 'land', -1.5); pic(W, -.35, 1.95, .5, .4, 'sea', 2); ghost(W, 3.0, 1.9, .45, .55, 'SidingA')
    # wieszak przy drzwiach do kuchni
    I.box(2.72, 1.86, 0, 1.3, .12, .03, 'WoodDark'); [I.box(2.2+i*.26, 1.83, .03, .03, .03, .06, 'Iron') for i in range(5)]; coat(I, 2.28, 1.8, 'Forest', 'ForestB', .82); coat(I, 3.2, 1.8, 'Amber', 'HayB', .5); I.box(2.72, 1.72, .05, .08, .32, .03, 'BarnC', 3); I.box(2.77, 1.62, .05, .07, .42, .025, 'BarnC', -3); I.box(2.72, 2.0, 0, 1.36, .03, .22, 'WoodDark'); p.cyl((1.21, -2.95, 2.05), .13, .07, 'HayB', 10, .1); p.cyl((1.21, -2.95, 2.02), .2, .015, 'HayB', 12)
    # kalendarz nad fotelem
    u, v = 1.5, 1.78; S.box(u, v+.18, 0, .42, .3, .008, 'ClothB'); S.box(u, v+.09, .008, .42, .12, .002, 'Leaf'); S.box(u-.06, v+.16, .01, .14, .1, .002, 'BarnC'); S.box(u, v-.14, 0, .42, .34, .01, 'PaperB'); S.box(u, v+.0, .01, .4, .045, .002, 'BarnA'); S.box(u, v+.34, 0, .012, .012, .03, 'Iron')
    for i in range(30):
        x, y = u-.165+(i % 7)*.055, v-.06-(i//7)*.055; S.box(x, y, .01, .046, .046, .002, 'Paper')
        if i < 16: [S.box(x, y, .012, .045, .007, .0025, 'BarnC', a) for a in (45, -45)]
        if i in (8, 17): [S.box(x+a*.024, y+b*.024, .012, .006 if a else .05, .006 if b else .05, .002, 'Blue' if i == 8 else 'BarnA') for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))]
    for w, u in ((S, 1.05), (I, 1.78)): w.box(u, 1.45, 0, .08, .12, .01, 'PlasticA'); w.box(u, 1.46, .01, .028, .045, .008, 'Paper')
    crack(W, 1.0, 2.9, .5); crack(S, 4.2, 2.9, .4); crack(I, 3.4, 2.75, .45); crack(N, -3.4, 2.8, .5)
    p.cyl((-1.7, .3, 2.86), .008, .34, 'Iron', 5); p.cyl((-1.7, .3, 2.56), .27, .24, 'Rug', 12, .16); p.cyl((-1.7, .3, 2.435), .272, .012, 'RugB', 12, .272); p.cyl((-1.7, .3, 2.47), .05, .09, 'PaperB', 8)
def clock(p):   # zegar stojacy, przod = -y
    p.box((0, 0, .1), (.5, .32, .2), 'WoodDark'); p.box((0, 0, .85), (.38, .25, 1.3), 'WoodB'); p.box((0, -.128, .85), (.26, .01, 1.05), 'WoodDark'); p.box((0, -.134, .85), (.22, .004, 1.), 'Screen'); p.box((0, 0, 1.68), (.48, .3, .42), 'WoodDark'); p.box((0, 0, 1.91), (.54, .34, .05), 'WoodB'); p.cyl((0, 0, 1.96), .06, .08, 'WoodB', 8, .02)
    p.cyl((0, -.152, 1.68), .165, .012, 'HayB', 16, rot=(90, 0, 0)); p.cyl((0, -.16, 1.68), .15, .01, 'PaperB', 16, rot=(90, 0, 0)); w = On(p, (0, -.165, 1.68), '-y')
    for i in range(12): a = math.radians(i*30); w.box(.125*math.sin(a), .125*math.cos(a), 0, .01, .026, .002, 'Iron', -i*30)
    w.box(-.03, .04, .002, .014, .1, .002, 'Iron', 37); w.box(.045, -.035, .004, .009, .13, .002, 'Iron', 52+180)   # stanal
    p.beam((0, -.14, 1.3), (.03, -.14, .72), .012, .006, 'HayB'); p.cyl((.03, -.142, .68), .07, .012, 'HayB', 12, rot=(90, 0, 0)); [p.cyl((s*.07, -.142, .95-s*.12), .02, .16, 'HayB', 8) for s in (-1, 1)]
def armchair(p):   # przod = -y
    A, B = 'Rug', 'RugB'; bev(p, (0, 0, .2), (.86, .8, .22), A, b=.04); bev(p, (0, -.05, .36), (.56, .66, .16), B, (3, 0, 0), .05); bev(p, (0, .34, .62), (.84, .2, .8), A, (-10, 0, 0), .07); bev(p, (0, .24, .66), (.54, .14, .54), B, (-10, 0, 0), .05)
    for s in (-1, 1): bev(p, (s*.36, -.03, .42), (.17, .78, .36), A, b=.06); [p.box((s*.34, y, .05), (.06, .06, .1), 'WoodDark') for y in (-.32, .32)]
    p.box((.36, -.1, .608), (.12, .2, .012), 'PaperB', (0, 0, 14)); p.box((.1, -.08, .455), (.2, .28, .012), 'Paper', (3, 0, -20))
def living_floor(p):
    k = len(p.v)   # buty przy drzwiach do kuchni
    p.box((1.17, -2.7, G+.05), (.3, 1.25, .03), 'WoodB'); [p.box((1.17, y, G+.02), (.3, .04, .04), 'WoodDark') for y in (-3.28, -2.12)]; boot(p, 1.13, -3.18, G+.065, 'Forest', -88); boot(p, 1.15, -3.03, G+.065, 'Forest', -95); boot(p, 1.13, -2.6, G+.065, 'Amber', -84, .7); boot(p, 1.12, -2.49, G+.065, 'Amber', -98, .7); boot(p, .82, -2.28, G, 'BarnC', -40, .62)
    suitcase(p, -.35, STAIR-.75, G, 8); books(p, -1.05, STAIR-.22, G, 5); p.box((-1.35, STAIR-.35, G+.004), (.24, .3, .006), 'PaperB', (0, 0, 24)); p.box((.35, 1.72, G+.004), (.2, .26, .006), 'Paper', (0, 0, -31))
    p.box((-.02, -3.42, G+.008), (.8, .5, .014), 'WoodGrayB', (0, 0, 3)); [p.box((-.02, -3.42+s*.19, G+.0155), (.76, .03, .004), 'RugB', (0, 0, 3)) for s in (-1, 1)]
    p.box((-1.0, -3.05, G+.006), (.3, .4, .01), 'PaperB', (0, 0, 38)); [p.box((-1.0+i*.02, -3.05-i*.05, G+.012), (.2, .012, .002), 'Iron', (0, 0, 38)) for i in range(-2, 3)]
def kitchen(p):
    I = On(p, (1.47, 0, 0), '+x'); S = On(p, (0, -3.8, 0), '+y'); E = On(p, (4.8, 0, 0), '-x'); N = On(p, (0, 3.8, 0), '-y')
    base(I, -3.8, -1.62, G); base(I, -.18, 3.8, G); base(E, .55, 3.8, G); base(E, -3.8, -.55, G); base(N, 1.47, 4.8, G); base(S, -4.8, -1.47, G)
    # polki z naczyniami
    for z, a, b in ((1.52, .1, 1.75), (1.92, .1, 1.75)):
        I.box((a+b)/2, z, 0, b-a, .03, .24, 'WoodB'); [I.box(u, z-.075, 0, .03, .12, .16, 'WoodDark') for u in (a+.15, b-.15)]
    X = 1.6; [plate(p, X, .3, 1.535+i*.014, ['Ceramic', 'CeramicB'][i % 2]) for i in range(5)]; mug(p, X, .55, 1.535, 'BarnC', 40); mug(p, X, .68, 1.535, 'Blue', -30); mug(p, X, .83, 1.535, 'Leaf', 10); p.box((X-.02, 1.12, 1.62), (.16, .1, .17), 'HayB', (0, 0, 8)); jar(p, X, 1.35, 1.535); jar(p, X, 1.48, 1.535, 'Glass', 'Amber'); jar(p, X, 1.62, 1.535)
    jar(p, X, .25, 1.935, 'Glass', 'BarnC'); jar(p, X, .38, 1.935); p.cyl((X, .72, 2.02), .11, .17, 'Blue', 11); p.cyl((X, .72, 2.112), .115, .02, 'BlueB', 11); p.cyl((X, .72, 2.13), .02, .03, 'Iron', 7); pot(p, X, 1.1, 1.935, True, .8); plate(p, X, 1.5, 1.935, 'CeramicB', .1); mug(p, X, 1.5, 1.955, 'PaperB', 80)
    # drazek z garnkami
    p.cyl((1.53, -2.45, 1.95), .012, 1.0, 'Iron', 6, rot=(90, 0, 0)); [I.box(u, 1.95, 0, .025, .04, .07, 'Iron') for u in (-2.9, -2.0)]
    for y, r, m in ((-2.75, .12, 'Iron'), (-2.42, .1, 'Metal'), (-2.13, .08, 'Rust')): p.box((1.545, y, 1.8), (.014, .03, .28), m); p.cyl((1.53, y, 1.66-r), r, .05, m, 12, rot=(0, 90, 0)); p.cyl((1.557, y, 1.66-r), r*.86, .008, 'WoodDark', 12, rot=(0, 90, 0))
    # wzrost dzieci przy framudze
    for i, (z, m, o) in enumerate(((1.02, 'Leaf', 0), (1.1, 'Leaf', 0), (1.19, 'Leaf', 0), (1.24, 'BarnC', 1), (1.36, 'BarnC', 1), (1.47, 'BarnC', 1), (1.58, 'BarnC', 1))): I.box(-1.78, z, 0, .1+.03*(i % 2), .009, .002, m); I.box(-1.89, z+.012, 0, .05, .022, .002, m)
    I.text('LILY', -1.79, 1.68, .003, .08, 'BarnC', 4); I.text('BEN', -1.79, .93, .003, .08, 'Leaf', -3)
    pic(I, 2.6, 1.75, .5, .4, 'house', -4); sheet(N, 2.2, 1.75, 'us', 4); E.box(3.45, 1.45, 0, .08, .12, .01, 'PlasticA')
    curtain(S, -3.4, 2.62, 'BarnC', 0); curtain(E, 2.0, 2.62, 'BarnC', .35); crack(I, 2.6, 2.8, .5); crack(N, 1.8, 2.9, .4)
    # podloga
    p.box((3.3, -2.72, G+.006), (1.1, .6, .01), 'Blue', (0, 0, -4)); [p.box((3.3, -2.72+s*.22, G+.0125), (1.06, .05, .003), 'PaperB', (0, 0, -4)) for s in (-1, 1)]; plate(p, 4.35, 1.35, G, 'CeramicB', .1); [p.box((4.2+U(-.15, .15), 1.1+U(-.15, .15), G+.006), (U(.04, .08), U(.03, .06), .008), 'Ceramic', (0, 0, U(0, 180))) for i in range(6)]
    p.beam((4.68, -3.6, G), (4.7, -3.68, G+1.3), .025, .025, 'WoodNew'); p.box((4.67, -3.58, G+.1), (.1, .26, .2), 'Hay', (0, 0, 0)); p.box((4.67, -3.58, G+.21), (.07, .2, .04), 'BarnC'); cup(p, (4.1, 1.75, G), .1, .06, 'BarnC', 'Iron', 10)
def fridge(p):   # przod = -y
    bev(p, (0, 0, .78), (.62, .58, 1.5), 'SidingA', b=.05); p.box((0, .02, .03), (.56, .5, .06), 'Iron'); bev(p, (0, -.31, 1.24), (.6, .06, .52), 'PaperB', b=.03); bev(p, (0, -.31, .52), (.6, .06, .86), 'PaperB', b=.03)
    for z in (1.12, .82): p.box((-.24, -.36, z), (.03, .04, .18), 'Chrome')
    p.box((.24, -.33, .2), (.1, .06, .2), 'RustB', (0, 6, 0)); w = On(p, (0, -.34, 0), '-y'); sheet(w, .1, 1.32, 'sun', -5); w.box(-.06, .74, 0, .17, .25, .004, 'Paper', 3); [w.box(-.07+U(-.01, .01), .82-i*.035, .004, U(.06, .12), .008, .001, 'Iron', 3) for i in range(5)]
    for u, v, m in ((-.06, .86, 'BarnC'), (.17, 1.12, 'Blue'), (.22, .7, 'HayB'), (.06, 1.09, 'Leaf')): w.box(u, v, .004, .03, .03, .008, m, U(0, 45))
    p.box((.08, .05, 1.64), (.36, .3, .22), 'Cardboard', (0, 0, 9)); p.box((-.2, .02, 1.6), (.13, .2, .15), 'BarnC', (0, 0, -12))
def landing(p):
    T = On(p, (0, 1.07, 0), '+y'); E = On(p, (4.8, 0, 0), '-x'); base(T, -1.8, 1.8, H); base(T, 3.1, 4.8, H); base(T, -4.8, -3.1, H)
    pic(T, -.2, 4.75, .8, .55, 'family', 1.5); pic(T, .75, 4.7, .3, .38, 'wed', -3); ghost(T, -1.1, 4.7, .34, .42); crack(T, 1.3, 5.4, .5); crack(E, -1.6, 5.2, .5); sheet(T, -3.45, 4.55, 'cow', -6)
    p.box((1.75, 2.0, H+.006), (2.3, .72, .01), 'Rug', (0, 0, 2)); [p.box((1.75, 2.0+s*.29, H+.0125), (2.26, .05, .003), 'HayB', (0, 0, 2)) for s in (-1, 1)]
    # stolik z pamietnikiem
    p.cyl((.75, 1.34, H+.62), .24, .03, 'WoodB', 12); p.cyl((.75, 1.34, H+.31), .03, .6, 'WoodDark', 8); [p.box((.75+math.cos(a)*.11, 1.34+math.sin(a)*.11, H+.04), (.24, .05, .05), 'WoodDark', (0, 0, math.degrees(a))) for a in (0, 2.1, 4.2)]; pot(p, .64, 1.24, H+.635, True, .62)
def diary(p): book(p, 0, 0, 0, 'BarnC', 0, .9); p.box((.0, -.03, .034), (.08, .05, .002), 'PaperB'); p.box((.075, .02, .017), (.012, .04, .03), 'HayB'); p.beam((-.1, .07, .008), (-.06, -.08, .008), .012, .012, 'HayB')
def room_left(p):   # rodzice
    W = On(p, (-4.8, 0, 0), '+x'); S = On(p, (0, -3.8, 0), '+y'); I = On(p, (-.07, 0, 0), '-x'); N = On(p, (0, .93, 0), '-y')
    curtain(S, 2.5, 5.38, 'ClothB', .3); curtain(W, -1.6, 5.38, 'ClothB', 0); pic(W, .15, 4.75, .6, .72, 'wed', 2); pic(I, 3.3, 4.7, .42, .54, 'land', -5); ghost(I, .7, 4.8, .5, .62); crack(N, -1.2, 5.3, .5)
    N.box(-1.1, 4.55, 0, .5, .95, .02, 'WoodDark'); N.box(-1.1, 4.55, .02, .42, .87, .003, 'Chrome'); [p.beam(N.at(-1.05, 4.7, .025), N.at(-1.05+x, 4.7+y, .025), .006, .003, 'Iron') for x, y in ((.15, .2), (.14, -.4), (-.2, .15), (-.18, -.35), (.02, -.5))]
    N.box(-3.8, 4.9, 0, .9, .1, .025, 'WoodDark'); [N.box(-4.15+i*.23, 4.88, .025, .025, .03, .05, 'Iron') for i in range(4)]; [N.box(-4.15+s*.09, 4.83, .045, .05, .09, .03, 'BarnC', s*-14) for s in (-1, 1)]; [N.box(-4.15, 4.74-i*.115, .04, [.27, .25, .24, .29, .34, .39, .44][i], .13, .05+.004*(i % 2), 'BarnC') for i in range(7)]; N.box(-4.15, 4.5, .036, .26, .05, .066, 'BarnB'); N.box(-4.15, 3.985, .036, .46, .03, .062, 'PaperB'); N.box(-3.7, 4.72, .04, .05, .32, .02, 'HayB', 4)
    p.box((-2.5, -1.3, H+.006), (1.2, .75, .01), 'Cloth', (0, 0, 14)); boot(p, -3.2, -1.95, H, 'WoodA', 70, .8); boot(p, -3.05, -1.7, H, 'WoodA', 110, .8); books(p, -4.55, -3.65+.15, H, 1); p.box((-1.5, .4, H+.012), (.5, .35, .02), 'Blue', (0, 0, 20)); p.box((-1.35, .5, H+.03), (.3, .25, .03), 'PaperB', (0, 6, 50)); p.box((-.35, .62, H+.2), (.42, .36, .4), 'Cardboard', (0, 0, 6)); p.box((-.35, .62, H+.41), (.3, .2, .06), 'Rug', (0, 5, 20))
def room_right(p):   # dzieci
    S = On(p, (0, -3.8, 0), '+y'); E = On(p, (4.8, 0, 0), '-x'); I = On(p, (.07, 0, 0), '+x'); N = On(p, (0, .93, 0), '-y')
    curtain(S, -2.5, 5.38, 'Amber', .3); curtain(E, 1.6, 5.38, 'Amber', 0); sheet(I, -.5, 4.45, 'sun', 5); sheet(I, -.85, 4.62, 'us', -4); sheet(I, -.2, 4.7, 'cow', 3); pic(I, -3.1, 4.7, .5, .4, 'dog', -3)
    for i, (c, m) in enumerate(zip('LILY+BEN', ('BarnC', 'Blue', 'Leaf', 'BarnC', 'Iron', 'Leaf', 'BarnC', 'Blue'))): N.text(c, .32+i*.17, 5.0+U(-.015, .02), .004, .2, m, U(-10, 10))
    a = [Vector((.12+i*.21, .89, 5.45-.16*math.sin(math.pi*i/8))) for i in range(9)]; [p.beam(a[i], a[i+1], .008, .008, 'PaperB') for i in range(8)]
    for i in range(8): c = (a[i]+a[i+1])/2; p.mesh([c+Vector((-.07, 0, 0)), c+Vector((.07, 0, 0)), c+Vector((0, 0, -.16))], [(0, 1, 2), (2, 1, 0)], ['BarnC', 'Amber', 'Leaf', 'Blue'][i % 4])
    # kat z zabawkami
    teddy(p, .38, .62, H, -40); [p.box((.95+x, .55+y, H+.04+z), (.08, .08, .08), m, (0, 0, r)) for x, y, z, m, r in ((0, 0, 0, 'BarnC', 10), (.1, .03, 0, 'Blue', -5), (.05, .02, .081, 'HayB', 22), (-.14, -.12, 0, 'Leaf', 40), (.22, -.2, 0, 'WoodNew', 15))]
    ball(p, (.42, -.55, H+.11), .11, 'BarnC', 10); p.cyl((.42, -.55, H+.11), .113, .05, 'PaperB', 10)
    k = len(p.v); p.box((0, 0, .055), (.3, .1, .03), 'WoodNew'); p.cyl((-.05, 0, .11), .042, .16, 'Leaf', 8, rot=(0, 90, 0)); p.box((.09, 0, .12), (.09, .1, .11), 'BarnC'); p.cyl((-.1, 0, .17), .015, .05, 'Iron', 6); [p.cyl((x, y, .03), .03, .02, 'Iron', 8, rot=(90, 0, 0)) for x in (-.09, .09) for y in (-.055, .055)]; move(p, k, 1.25, .05, H, 35)
    books(p, .3, -.95, H, 3); p.box((1.05, -.35, H+.004), (.22, .3, .005), 'PaperB', (0, 0, 33)); [p.box((1.2+i*.05, -.5+i*.03, H+.008), (.012, .1, .012), m, (0, 0, 50+i*40)) for i, m in enumerate(('BarnC', 'Blue', 'Leaf'))]
def porch(p):
    z = PORCH; p.box((0, -4.35, z+.01), (.85, .5, .018), 'WoodB', (0, 0, -3)); w = On(p, (0, 0, 0), '-y'); pot(p, -.98, -4.28, z, True, 1.); boot(p, -1.3, -4.3, z, 'Leaf', 170, 1.); boot(p, -1.45, -4.33, z, 'Leaf', 150, 1.)
    k = len(p.v)   # wiatraczek z rurek
    p.cyl((-1.1, -5.4, 2.62), .004, .3, 'Iron', 4); p.cyl((-1.1, -5.4, 2.46), .08, .015, 'WoodB', 8); [p.cyl((-1.1+.06*math.cos(i*1.26), -5.4+.06*math.sin(i*1.26), 2.33-i*.012), .009, .2+i*.024, 'Chrome', 6) for i in range(5)]
def rocker(p):   # bujany fotel, przod = -y
    M = ['WoodGray', 'WoodB', 'WoodGrayB']
    for s in (-1, 1):
        q = [Vector((s*.27, -.42+i*.14, .03+.11*((i-3.2)/3.2)**2)) for i in range(7)]; [p.beam(q[i], q[i+1], .04, .05, 'WoodDark') for i in range(6)]
        p.beam((s*.27, -.24, .07), (s*.27, -.27, .68), .04, .04, 'WoodDark'); p.beam((s*.27, .2, .07), (s*.26, .38, 1.15), .04, .04, 'WoodDark'); p.box((s*.28, -.03, .67), (.08, .52, .03), 'WoodB', (-4, 0, 0))
    [p.box((0, -.22+i*.1, .42-i*.008), (.56, .085, .025), M, (4, 0, U(-1, 1))) for i in range(5)]; [p.beam((-.2+i*.1, .25, .43), (-.2+i*.1, .37, 1.1), .06, .02, M) for i in range(5)]; p.box((0, .375, 1.12), (.58, .03, .1), 'WoodB', (-10, 0, 0)); p.box((.03, .02, .45), (.4, .38, .06), 'BarnC', (4, 0, 7))
# ---------- podworko (kazda rzecz stoi w 0,0,0)
def clothesline(p):
    for s in (-1, 1): p.cyl((s*2.1, 0, .98), .05, 1.96, 'WoodB', 7, .042, rot=(0, -s*2, 0)); p.box((s*2.08, 0, 1.86), (.06, .8, .06), 'WoodDark')
    for y in (-.32, .32): q = [Vector((-2.08+i*.52, y, 1.9-.1*math.sin(math.pi*i/8))) for i in range(9)]; [p.beam(q[i], q[i+1], .009, .009, 'PaperB') for i in range(8)]
    z = lambda x: 1.9-.1*math.sin(math.pi*(x+2.08)/4.16)
    def cloth(x, y, w_, l, m, r=0): p.box((x, y, z(x)-l/2), (w_, .018, l), m, (r, 0, 0)); [p.box((x+s*w_*.38, y, z(x)), (.014, .034, .07), 'WoodNew') for s in (-1, 1)]
    cloth(-1.2, -.32, 1.1, 1.2, 'PaperB', 3); p.box((-1.2, -.33, z(-1.2)-1.1), (1.1, .024, .05), 'Blue', (3, 0, 0)); cloth(.1, -.32, .4, .55, 'BarnC', -3); [p.box((.1+s*.25, -.32, z(.1)-.14), (.16, .02, .2), 'BarnC', (-3, s*28, 0)) for s in (-1, 1)]; cloth(.95, -.32, .28, .38, 'Amber', 2); [p.box((.95+s*.17, -.32, z(.95)-.1), (.1, .02, .14), 'Amber', (2, s*28, 0)) for s in (-1, 1)]
    cloth(-.9, .32, .2, .3, 'Leaf'); cloth(-.55, .32, .1, .24, 'PaperB'); cloth(1.2, .32, .9, .95, 'ClothB', -4); [p.box((.3+s*.1, .32, z(.3)-.42), (.16, .02, .8), 'BlueB', (2, s*3, 0)) for s in (-1, 1)]; p.box((.3, .32, z(.3)-.05), (.38, .024, .1), 'BlueB')
    p.box((-.4, -.75, .02), (.6, .5, .02), 'PaperB', (0, 0, 25)); k = len(p.v); p.cyl((.85, .85, .13), .2, .26, 'Hay', 10, .27); p.cyl((.85, .85, .255), .25, .02, 'WoodDark', 10); p.box((.83, .86, .28), (.3, .26, .1), 'Cloth', (6, 0, 30))
def scarecrow(p):
    p.cyl((0, 0, .95), .035, 1.9, 'WoodB', 7); p.box((0, 0, 1.4), (1.5, .05, .05), 'WoodDark', (0, 4, 0)); p.box((0, 0, 1.2), (.42, .2, .6), 'BarnC'); [p.box((x, -.102, 1.2), (.05, .008, .6), 'BarnB') for x in (-.12, .12)]; [p.box((0, -.104, z), (.42, .008, .04), 'BarnB') for z in (1.05, 1.32)]
    for s in (-1, 1): p.box((s*.42, 0, 1.4-s*.03), (.45, .16, .17), 'BarnC', (0, 4, 0)); [p.beam((s*.63, y, 1.4-s*.045), (s*(.8+U(0, .05)), y*2.4, 1.33+U(-.05, .06)-s*.05), .014, .014, 'Hay') for y in (-.04, -.015, .015, .04)]; p.box((s*.11, 0, .72), (.18, .17, .45), 'BlueB', (0, s*3, 0)); [p.beam((s*.12+x, 0, .5), (s*.14+x*1.8, U(-.05, .05), .36), .014, .014, 'Hay') for x in (-.05, 0, .05)]
    ball(p, (0, 0, 1.72), .15, 'Sack', 9); p.cyl((0, 0, 1.585), .1, .05, 'WoodDark', 8); [p.box((s*.055, -.142, 1.75), (.035, .012, .035), 'Iron', (0, 45, 0)) for s in (-1, 1)]; [p.box((-.06+i*.03, -.14, 1.665+.012*abs(i-2)), (.008, .012, .035), 'Iron') for i in range(5)]
    p.cyl((0, .01, 1.85), .27, .02, 'HayB', 12, rot=(5, 0, 0)); p.cyl((0, .01, 1.93), .15, .16, 'HayB', 10, .1, rot=(5, 0, 0)); p.cyl((0, .01, 1.875), .154, .035, 'BarnA', 10, .147, rot=(5, 0, 0))
    k = len(p.v); p.box((.58, 0, 1.52), (.09, .2, .09), 'Iron'); p.box((.58, -.12, 1.56), (.07, .09, .07), 'Iron'); p.box((.58, -.18, 1.555), (.02, .06, .02), 'Amber'); p.box((.58, .15, 1.52), (.06, .14, .02), 'Iron', (-12, 0, 0))   # wrona go sie nie boi
def swing(p):   # opona na linie; z=0 to ziemia
    for a in range(16): b = math.radians(a*22.5); c = Vector((.3*math.cos(b), 0, .85+.3*math.sin(b))); p.box(c, (.15, .2, .13), 'Tire', (0, -a*22.5, 0)); p.box(c+Vector((.075*math.cos(b), 0, .075*math.sin(b))), (.012, .21, .05), 'Iron', (0, -a*22.5, 0))
    p.cyl((0, 0, 2.6), .016, 2.9, 'HayB', 6); p.box((0, 0, 1.19), (.05, .24, .17), 'HayB'); p.box((0, 0, 1.33), (.06, .06, .07), 'Hay')
def mailbox(p):
    p.box((0, 0, .55), (.09, .09, 1.1), 'WoodB', (0, 3, 0)); p.box((.03, 0, 1.12), (.12, .5, .03), 'WoodDark'); bev(p, (.03, 0, 1.23), (.2, .46, .18), 'BlueB', b=.02); p.cyl((.03, 0, 1.31), .1, .46, 'BlueB', 10, rot=(90, 0, 0)); p.box((.03, -.26, 1.15), (.19, .02, .2), 'Blue', (70, 0, 0)); p.box((.03, -.232, 1.26), (.17, .01, .2), 'Iron'); p.box((.145, .1, 1.38), (.012, .03, .2), 'BarnC'); p.box((.145, .06, 1.46), (.012, .1, .06), 'BarnC')
    for i, r in enumerate((4, -7, 10)): p.box((.03, -.26-.01*i, 1.2+i*.02), (.13, .2, .006), ['PaperB', 'Paper'][i % 2], (6, 0, r))
    p.box((.3, -.35, .012), (.2, .13, .006), 'PaperB', (0, 0, 30)); w = On(p, (.13, 0, 1.24), '+x'); w.text('MILLER', 0, 0, .004, .1, 'PaperB')
def bicycle(p):   # jedzie w strone +x, oparty o sciane za +y
    k = len(p.v); m = 'BarnC'
    for x in (-.52, .52):
        for a in range(14): b0, b1 = a*math.tau/14, (a+1)*math.tau/14; p.beam((x+.32*math.cos(b0), 0, .33+.32*math.sin(b0)), (x+.32*math.cos(b1), 0, .33+.32*math.sin(b1)), .035, .035, 'Tire')
        [p.beam((x, 0, .33), (x+.31*math.cos(a*math.pi/4), 0, .33+.31*math.sin(a*math.pi/4)), .005, .005, 'Metal') for a in range(8)]; p.cyl((x, 0, .33), .03, .07, 'Metal', 8, rot=(90, 0, 0))
    for a, b in (((-.52, .03, .33), (-.08, .03, .3)), ((-.52, .03, .33), (-.2, .02, .72)), ((-.08, 0, .3), (-.22, 0, .8)), ((-.2, 0, .7), (.36, 0, .76)), ((-.08, 0, .3), (.38, 0, .7)), ((.34, 0, .9), (.4, 0, .66)), ((.4, .03, .66), (.52, .03, .33)), ((.4, -.03, .66), (.52, -.03, .33))): p.beam(a, b, .03, .03, m)
    p.beam((.33, -.26, .95), (.33, .26, .95), .025, .025, 'Chrome'); [p.box((.28, s*.25, .95), (.12, .035, .035), 'Iron') for s in (-1, 1)]; bev(p, (-.23, 0, .85), (.24, .14, .05), 'WoodDark', b=.02); p.cyl((-.08, -.03, .3), .08, .015, 'Rust', 10, rot=(90, 0, 0)); p.box((-.02, -.09, .22), (.03, .02, .17), 'Metal', (0, 30, 0)); p.box((.02, -.13, .14), (.1, .07, .02), 'Iron')
    p.box((.52, 0, .8), (.26, .28, .02), 'Hay'); [p.box((.52, s*.14, .88), (.28, .015, .16), 'HayB') for s in (-1, 1)]; [p.box((.52+s*.135, 0, .88), (.015, .28, .16), 'HayB') for s in (-1, 1)]; p.box((.5, .02, .86), (.14, .16, .1), 'Cloth', (0, 10, 20)); tilt(p, k, (0, 0, 0), (-9, 0, 0))
def wheelbarrow(p):   # przod = +x
    p.cyl((.62, 0, .19), .19, .07, 'Tire', 12, rot=(90, 0, 0)); p.cyl((.62, 0, .19), .08, .08, 'Rust', 8, rot=(90, 0, 0))
    for s in (-1, 1): p.beam((.64, s*.07, .19), (-.85, s*.29, .56), .045, .045, 'WoodB'); p.beam((-.3, s*.22, .42), (-.36, s*.24, 0), .04, .04, 'Iron'); p.box((-.8, s*.283, .55), (.16, .055, .055), 'Iron', (0, 14, 0))
    A = [(-.42, -.24), (.36, -.2), (.36, .2), (-.42, .24)]; B = [(-.6, -.36), (.62, -.32), (.62, .32), (-.6, .36)]; vs = [(x, y, .4) for x, y in A]+[(x, y, .7) for x, y in B]; fs = [(0, 1, 2, 3), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)]; p.mesh(vs, fs, 'Rust'); p.mesh([(x, y, z-.012) for x, y, z in vs], [f[::-1] for f in fs], 'RustB')
    p.box((-.02, 0, .53), (.86, .46, .14), 'Soil', (0, 3, 0)); p.box((.1, .02, .6), (.4, .3, .08), 'Dirt', (4, 6, 20)); p.beam((-.3, -.1, .6), (.75, .22, .92), .03, .03, 'WoodNew'); p.box((-.38, -.125, .575), (.24, .2, .02), 'Metal', (0, -14, 16))
def buckets(p): bucket(p, 0, 0, 0, 'Metal', True); k = len(p.v); bucket(p, 0, 0, 0, 'Rust'); tilt(p, k, (0, 0, 0), (84, 0, 0)); move(p, k, .5, .25, .15, 35); p.cyl((-.42, .1, .1), .1, .2, 'BottleGreen', 10); p.beam((-.42, .0, .06), (-.42, -.3, .26), .03, .03, 'BottleGreen'); p.cyl((-.42, -.31, .27), .045, .03, 'BottleGreen', 8, rot=(55, 0, 0)); p.beam((-.42, .1, .3), (-.42, .22, .16), .02, .02, 'BottleGreen'); p.beam((-.42, -.02, .24), (-.42, .1, .3), .02, .02, 'BottleGreen')
def doghouse(p):   # przod = -y
    M = ['BarnA', 'BarnB', 'BarnC']; p.box((0, 0, .05), (.86, 1.0, .08), 'WoodDark')
    for s in (-1, 1): [p.box((s*.4, 0, .14+i*.12), (.03, .96, .115), M) for i in range(5)]
    [p.box((0, .47, .14+i*.12), (.82, .03, .115), M) for i in range(5)]; [p.box((s*.31, -.47, .14+i*.12), (.2, .03, .115), M) for s in (-1, 1) for i in range(5)]; p.box((0, -.47, .635), (.82, .03, .12), 'BarnA')
    for y in (-.47, .47): p.mesh([(-.41, y-.014, .69), (.41, y-.014, .69), (0, y-.014, 1.02), (-.41, y+.014, .69), (.41, y+.014, .69), (0, y+.014, 1.02)], [(0, 1, 2), (5, 4, 3), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], 'BarnB')
    for s in (-1, 1): [p.box((s*(.1+i*.155), 0, .985-i*.125), (.21, 1.16, .03), ['WoodGray', 'WoodGrayB'], (0, s*39, 0)) for i in range(3)]
    p.box((0, -.02, .1), (.74, .88, .02), 'Iron'); p.box((.05, .05, .125), (.55, .6, .05), 'Cloth', (0, 0, 9)); On(p, (0, -.487, 0), '-y').box(0, .8, 0, .34, .14, .01, 'PaperB', -4); On(p, (0, -.497, 0), '-y').text('REX', 0, .8, .003, .12, 'Iron', -4)
    cup(p, (.62, -.7, 0), .12, .07, 'Blue', 'Iron', 11); p.box((.62, -.7, .02), (.1, .1, .01), 'Iron'); q = [(-.5, -.35, .02), (-.62, -.62, .015), (-.45, -.9, .015), (-.15, -1.0, .015), (.05, -1.25, .015)]; [p.beam(a, b, .022, .018, 'Iron') for a, b in zip(q, q[1:])]; p.cyl((-.5, -.35, .1), .02, .2, 'Rust', 6); p.cyl((.09, -1.32, .015), .07, .02, 'BarnC', 10); p.cyl((.09, -1.32, .017), .052, .022, 'Dirt', 10)
    p.box((-.15, -.75, .025), (.18, .035, .035), 'PaperB', (0, 0, 30)); [p.box((-.15+s*.085*math.cos(.52)+a*.018, -.75+s*.085*math.sin(.52)-a*.02, .025), (.04, .04, .04), 'PaperB', (0, 0, 30)) for s in (-1, 1) for a in (-1, 1)]
def sandbox(p):
    for s in (-1, 1): p.box((0, s*.75, .1), (1.6, .07, .2), ['WoodB', 'WoodA'], (0, 0, s)); p.box((s*.78, 0, .1), (.07, 1.5, .2), ['WoodGray', 'WoodB'])
    [p.box((sx*.74, sy*.71, .215), (.3, .3, .025), 'WoodA', (0, 0, 45)) for sx in (-1, 1) for sy in (-1, 1)]; p.box((0, 0, .06), (1.5, 1.44, .1), 'HayB'); p.box((.2, .15, .1), (.7, .6, .08), 'HayB', (4, -3, 20)); p.cyl((-.3, -.2, .16), .17, .16, 'Hay', 10, .11); p.cyl((-.3, -.2, .27), .05, .07, 'Hay', 8, .03); p.beam((-.3, -.2, .28), (-.3, -.2, .46), .01, .01, 'WoodNew'); p.box((-.255, -.2, .43), (.09, .006, .06), 'BarnC')
    k = len(p.v); cup(p, (0, 0, 0), .09, .16, 'BarnC', 'HayB', 10); tilt(p, k, (0, 0, 0), (78, 0, 0)); move(p, k, .3, -.35, .19, 50); p.beam((.05, .3, .16), (.25, .38, .17), .02, .02, 'Blue'); p.box((.31, .405, .17), (.1, .09, .015), 'Blue', (0, 0, 22)); p.box((-.35, .35, .15), (.2, .1, .07), 'Leaf', (0, 0, 40)); p.box((-.37, .335, .2), (.09, .09, .05), 'HayB', (0, 0, 40))
def workbench(p):   # przod = -y, sciana za +y; narzedzia na desce
    [p.box((0, -.27+i*.18, .87), (1.9, .17, .05), ['WoodB', 'WoodA', 'WoodGray'], (0, U(-.3, .3), 0)) for i in range(4)]; [p.box((x, y, .42), (.09, .09, .84), 'WoodDark') for x in (-.85, .85) for y in (-.28, .28)]; p.box((0, 0, .2), (1.75, .55, .04), 'WoodGrayB'); p.box((0, -.3, .78), (1.7, .04, .1), 'WoodDark')
    p.box((0, .33, 1.6), (1.9, .03, 1.0), 'WoodGray'); [p.box((0, .312, z), (1.9, .01, .012), 'WoodDark') for z in (1.35, 1.6, 1.85)]; w = On(p, (0, .31, 0), '-y')
    def peg(u, v): w.box(u, v, 0, .015, .015, .05, 'Iron')
    peg(-.75, 1.98); w.box(-.75, 1.78, .02, .035, .36, .025, 'WoodNew'); w.box(-.75, 1.95, .012, .16, .06, .04, 'Iron'); peg(-.48, 1.98); w.box(-.46, 1.72, .02, .13, .5, .006, 'Metal', 4); w.box(-.48, 1.98, .016, .15, .12, .02, 'WoodB', 4)
    for i, l in enumerate((.32, .27, .22, .18)): peg(-.2+i*.1, 1.97); w.box(-.2+i*.1, 1.96-l/2, .02, .022, l, .01, 'Chrome'); w.box(-.2+i*.1, 1.96, .02, .045, .045, .012, 'Chrome', 45); w.box(-.2+i*.1, 1.96-l, .02, .045, .045, .012, 'Chrome', 45)
    peg(.45, 1.97); [w.box(.45+s*.03, 1.83, .02, .02, .26, .014, 'BarnC', s*6) for s in (-1, 1)]; w.box(.45, 1.98, .02, .05, .08, .014, 'Metal'); [w.box(.72, 1.85, 0, .05, .34, .002, 'PaperB'), w.box(.72, 1.99, 0, .17, .07, .002, 'PaperB')]   # tu wisial mlotek
    w.box(.1, 1.44, .0, 1.3, .03, .12, 'WoodB'); [p.cyl((-.45+i*.16, .24, 1.505), .04, .1, m, 8, cap='Metal') for i, m in enumerate(('Rust', 'BarnC', 'Leaf', 'HayB', 'Metal', 'Rust'))]
    bev(p, (.72, -.18, .96), (.12, .24, .14), 'BlueB', b=.02); p.box((.72, -.34, .99), (.14, .05, .08), 'Metal'); p.beam((.62, -.37, .97), (.82, -.37, .99), .012, .012, 'Chrome'); p.box((-.6, .02, .985), (.42, .2, .18), 'BarnC'); p.box((-.6, .02, 1.1), (.4, .03, .03), 'Iron'); [p.beam((-.76+i*.1, .02, 1.04), (-.8+i*.12, .05, 1.16), .015, .015, ['Metal', 'WoodNew'][i % 2]) for i in range(4)]
    p.box((.2, -.05, .9), (.3, .06, .012), 'WoodNew', (0, 0, 20)); [p.box((U(-.2, .5), U(-.25, .15), .898), (U(.02, .05), .012, .004), 'Hay', (0, 0, U(0, 180))) for i in range(14)]; p.cyl((-.3, 0, .33), .13, .22, 'Rust', 10); p.box((.35, 0, .33), (.5, .32, .22), 'WoodB'); bucket(p, 1.2, -.05, 0, 'Rust')
def barnwall(p):   # wieszak na narzedzia rolnicze, sciana za +y
    w = On(p, (0, 0, 0), '-y'); w.box(0, 1.75, 0, 1.6, .1, .04, 'WoodDark'); [w.box(-.65+i*.32, 1.77, .04, .025, .025, .07, 'Iron') for i in range(5)]
    w.box(-.65, 1.05, .05, .035, 1.5, .035, 'WoodNew'); w.box(-.65, .33, .05, .34, .05, .035, 'WoodDark'); [w.box(-.79+i*.056, .27, .055, .012, .1, .02, 'Iron') for i in range(6)]
    w.box(-.33, 1.1, .05, .035, 1.35, .035, 'WoodB'); [w.box(-.33+x, .3, .055, .014, .34, .014, 'Iron') for x in (-.09, -.03, .03, .09)]; w.box(-.33, .46, .05, .2, .03, .025, 'Iron'); w.box(0, 1.12, .05, .035, 1.3, .035, 'WoodA'); w.box(0, .36, .05, .22, .3, .02, 'Metal')
    for i in range(12): a = i*math.tau/12; w.box(.33+.13*math.cos(a), 1.6+.17*math.sin(a), .05, .03, .1, .035, 'HayB', math.degrees(math.atan2(.17*math.cos(a), -.13*math.sin(a)))-90)
    w.box(.63, 1.6, .06, .16, .26, .1, 'Iron'); w.box(.63, 1.6, .075, .12, .16, .1, 'Amber'); w.box(.63, 1.76, .07, .1, .05, .09, 'Iron'); [w.box(s*.07+0, 2.1, 0, .03, .16, .025, 'Rust', -s*10) for s in (-1, 1)]; w.box(0, 2.19, 0, .11, .03, .025, 'Rust')
def wallnote(p): w = On(p, (0, 0, 0), '-y'); w.paper(0, 0, 0, .24, .32, 'PaperB', 0, 5); w.box(0, .14, .004, .02, .02, .012, 'BarnC')

STAIR = 2.7; PORCH = .285
for n, f in dict(LivingWalls=living_walls, LivingFloor=living_floor, Clock=clock, Armchair=armchair, Kitchen=kitchen, Fridge=fridge, Landing=landing, Diary=diary, RoomLeft=room_left, RoomRight=room_right, Porch=porch, Rocker=rocker, Clothesline=clothesline, Scarecrow=scarecrow, TireSwing=swing, Mailbox=mailbox, Bicycle=bicycle, Wheelbarrow=wheelbarrow, Buckets=buckets, DogHouse=doghouse, Sandbox=sandbox, Workbench=workbench, BarnTools=barnwall, WallNote=wallnote).items(): out(n, f)
print('DONE')
