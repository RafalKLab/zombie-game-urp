# Droga pod nogi idacego (powtarzalny kawalek) i drogowskaz "HOME" przy sklepie.
# Uruchomienie: blender -b -P travel.py -- <folder na fbx>
import os
_h5 = os.path.dirname(os.path.abspath(__file__)); _s5 = open(os.path.join(_h5, 'store_details.py'), encoding='utf-8').read(); __file__ = os.path.join(_h5, 'store_details.py')
exec(_s5[:_s5.index('# ---------- towar')])
random.seed(91)
L, W, ST = 12., 36., 1.2      # kawalek ma 12 m wzdluz y i powtarza sie bez szwu
def road():
    p = P('Road'); nx, ny = int(W/ST), int(L/ST)
    def wave(x, y, k): a = y/L*math.tau; return noise.noise((x*.55+k*7, math.cos(a)*1.1, math.sin(a)*1.1))   # to samo na obu koncach
    def v(i, j): x, y = -W/2+i*ST, -L/2+j*ST; e = 0 if j in (0, ny) else .12; return (x+wave(x, y, 1)*.16*(1 if e else 0), y+wave(x, y, 2)*e, 0)
    for i in range(nx):
        for j in range(ny):
            q = [v(i, j), v(i+1, j), v(i+1, j+1), v(i, j+1)]
            for t in (((0, 1, 2), (0, 2, 3)) if (i+j) % 2 else ((0, 1, 3), (1, 2, 3))):
                cx = sum(q[n][0] for n in t)/3; cy = sum(q[n][1] for n in t)/3; k = wave(cx, cy, 3); g = abs(cx)
                m = 'AsphaltB' if k > .14 else ('AsphaltC' if k < -.2 else 'Asphalt')
                if g > 4.1: m = 'DirtB'
                if g > 5.2: m = ['Grass', 'GrassB', 'GrassC'][int(U(0, 2.99))]
                p.mesh([q[n] for n in t], [(0, 1, 2)], m)
    for y in (-3.6, 1.4): p.box((0, y, .004), (.14, 2.4, .012), 'LinePaint'); p.box((.02, y+.5, .0065), (.16, .1, .012), 'Asphalt', (0, 0, 24))
    for s in (-1, 1):
        for i in range(8): p.box((s*3.2, -L/2+.75+i*1.5, .004), (.11, 1.3 if i % 3 else .8, .012), 'LinePaint')
    def crack(x, y, a, n, w=.045):
        for i in range(n): l = U(.3, .8); a += U(-.7, .7); x2, y2 = x+l*math.cos(a), y+l*math.sin(a); p.beam((x, y, .003), (x2, y2, .003), w, .01, 'Iron'); x, y = x2, y2
    for x, y, a in ((-1.6, -3, .6), (1.3, .5, 2.2), (-.8, 3, -.7), (2.3, -2, 1.5)): crack(x, y, a, 4)
    for i in range(46): x = U(-4, 4); s = U(.02, .06); p.box((x, U(-5.8, 5.8), s*.4), (s, s*1.3, s), ['StoneA', 'StoneB'] if 'StoneA' in PAL else ['AsphaltC', 'DirtB'], (U(-30, 30), U(-30, 30), U(0, 90)))
    export('TR_RoadTile', [p.obj()])
def sign():   # przod = -y, strzalka w strone +x
    p = P('Sign'); p.box((0, 0, .95), (.1, .1, 1.9), 'WoodGray', (1.5, 2.5, 0)); p.box((.03, .08, .3), (.08, .06, .7), 'WoodB', (-14, 3, 8))
    for i in range(7): a = i*math.tau/7; r = U(.13, .2); p.box((r*math.cos(a), r*math.sin(a), .05), (U(.1, .17), U(.1, .15), U(.08, .15)), ['AsphaltC', 'WoodGrayB'], (U(-20, 20), U(-20, 20), U(0, 90)))
    w = On(p, (0, -.06, 0), '-y'); z = 1.55
    w.box(.02, z+.085, 0, .84, .16, .028, 'WoodA', 2.5); w.box(.05, z-.085, .004, .9, .165, .028, 'WoodB', 1.2)
    for s in (-1, 1): w.box(.52, z+s*.06, .006, .3, .11, .03, 'WoodNew', 2-s*38)   # grot
    w.text('HOME', -.02, z, .036, .27, 'PaperB', 2)
    b = On(p, (0, -.06+.0, 0), '+y'); b.text('HOME', .02, z, .008, .27, 'PaperB', -2)
    for u in (-.02, .06): w.box(u, z+.11, .03, .02, .02, .008, 'Iron'); w.box(u, z-.1, .034, .02, .02, .008, 'Iron')
    w.box(0, 1.26, 0, .13, .035, .035, 'Rust'); p.box((.0, -.075, 1.18), (.035, .02, .2), 'BarnC', (0, 7, 0)); p.box((.05, -.07, 1.16), (.035, .02, .17), 'BarnC', (0, -12, 0))   # drut i szmatka
    export('TR_HomeSign', [p.obj()])
road(); sign(); print('DONE')
