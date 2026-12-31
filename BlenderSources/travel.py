# Droga pod nogi idacego (powtarzalny kawalek) stary drogowskaz "HOME", szyld farmy Millerow i zbocza lasu przy drodze.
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
def farm_sign():   # szyld Millerow przy drodze do sklepu: przod = -y, strzalka w strone +x
    random.seed(17); p = P('FarmSign')
    for s in (-1, 1):
        p.box((s*.78, .06, .92), (.1, .1, 1.9), 'WoodGray', (U(-2, 2), 2*s, 0)); p.box((s*.78, .06, .02), (.3, .28, .1), 'DirtB', (4, 6, 20*s))
    p.box((.62, .34, .5), (.07, .05, 1.15), 'WoodGrayB', (32, 0, 0))   # podporka z tylu
    w = On(p, (0, 0, 0), '-y'); tilt = -1.6
    for i, (z, du) in enumerate(((1.72, 1.96), (1.47, 1.92), (1.22, 1.98))): w.box(U(-.02, .02), z, 0, du, .235, .03, 'WhiteWash' if i != 1 else 'TrimWhite', tilt+U(-.5, .5))
    w.box(.12, .9, 0, 1.3, .24, .03, 'WhiteWash', tilt+3.2)   # osobna deska ze strzalka
    w.text('MILLER FARM', -.02, 1.6, .036, .43, 'BarnA', tilt); w.text('FRESH EGGS', -.02, 1.24, .036, .24, 'Iron', tilt)
    w.text('3 MI', -.2, .885, .036, .22, 'Iron', tilt+3.2)
    w.box(.32, .905, .031, .5, .035, .004, 'BarnA', tilt+3.2)
    for s in (-1, 1): w.box(.52, .912+s*.045, .031, .15, .035, .004, 'BarnA', tilt+3.2-s*38)
    # farba odlazi, szpary i zacieki rdzy pod gwozdziami
    for i in range(34): s = U(.02, .07); w.box(U(-.9, .9), random.choice((1.72, 1.47, 1.22))+U(-.09, .09), .031, s*U(1, 3.2), s*.45, .0065, 'WoodGray', U(-14, 14))
    for i in range(9): w.box(U(-.42, .68), .9+U(-.08, .08), .031, U(.03, .12), .018, .0065, 'WoodGray', U(-10, 10))
    for s in (-1, 1):
        for z in (1.72, 1.47, 1.22): w.box(s*.78, z, .031, .022, .022, .008, 'Iron'); w.box(s*.78, z-.05, .031, .012, U(.05, .09), .004, 'Rust')
    export('TR_FarmSign', [p.obj()])
FL = 48.
def hill(d): return 0 if d < 17 else 15*((min(d, 80)-17)/63)**1.35
def forest_ground():   # zbocza po obu stronach drogi, powtarzaja sie co 48 m
    random.seed(5); p = P('Forest'); st = 3.
    for s in (-1, 1):
        def v(i, j): d = 17+i*st; y = -FL/2+j*st; a = (j % int(FL/st))/(FL/st)*math.tau; k = min(1, i/3); return (s*(d+k*.8*noise.noise((d*.3, math.cos(a)*2, math.sin(a)*2))), y, hill(d)-(.12 if i == 0 else 0)+k*1.3*noise.noise((d*.11+s*9, math.cos(a)*1.3, math.sin(a)*1.3)))
        for i in range(21):
            for j in range(int(FL/st)):
                q = [v(i, j), v(i+1, j), v(i+1, j+1), v(i, j+1)]; q = q if s > 0 else q[::-1]
                for tr in (((0, 1, 2), (0, 2, 3)) if (i+j) % 2 else ((0, 1, 3), (1, 2, 3))): p.mesh([q[n] for n in tr], [(0, 1, 2)], ['Grass', 'GrassB', 'GrassC', 'GrassC'][int(U(0, 3.99))])
    export('TR_ForestGround', [p.obj()])
if '--new' in sys.argv: farm_sign(); forest_ground()
else: road(); sign(); farm_sign(); forest_ground()
print('DONE')
