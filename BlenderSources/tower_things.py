# Rzeczy na wiezy: krzeslo wartownika i drobiazgi. blender -b -P tower_things.py -- <folder na fbx>
import os
here = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(here, 'house_up.py'), encoding='utf-8').read()
exec(src[:src.index("for n, f in dict(WinGroundA")])
random.seed(41)
def chair(p):   # przod -y, siedzisko 0.44
    for x in (-.19, .19):
        pipe(p, (x, -.19, 0), (x*.95, -.17, .42), .016, 'Rust'); pipe(p, (x*1.05, .24, 0), (x*.95, .17, .42), .016, 'Rust'); pipe(p, (x*.95, .17, .42), (x*.9, .27, .92), .016, 'RustB')
        pipe(p, (x*.95, -.18, .42), (x*.95, .18, .42), .014, 'Rust')
    pipe(p, (-.18, .2, .2), (.18, .2, .2), .012, 'Metal'); pipe(p, (-.185, -.18, .16), (.185, -.18, .16), .012, 'Rust')
    p.box((-.1, 0, .432), (.19, .42, .025), 'WoodGray', (0, 0, 1)); p.box((.1, .005, .434), (.18, .43, .025), 'WoodB', (0, 0, -1.5))
    p.box((.01, -.01, .455), (.38, .36, .03), 'Mattress', (0, 1, 4)); p.box((.05, .03, .472), (.16, .13, .008), 'Cloth', (0, 0, 24))   # poduszka z lata
    p.box((0, .245, .84), (.42, .025, .13), 'WoodGrayB', (-11, 0, 2)); p.box((.01, .225, .67), (.4, .025, .1), 'WoodA', (-11, 0, -3))
    wrap(p, (-.177, .215, .6), .026, .09)
    p.box((-.05, .275, .72), (.3, .03, .42), 'ClothB', (-9, 0, 2)); p.box((-.05, .25, .925), (.31, .09, .025), 'ClothB', (0, 0, 2))   # koc na oparciu
def things(p):   # uklad jak TowerDeck: srodek pokladu, 0 = podloga
    # skrzynka przy krzesle, na niej swieczka (osobny prefab), kubek i puszka
    cx, cy = 1.06, .82
    for z in (.05, .17, .29):
        for s in (-1, 1): p.box((cx, cy+s*.17, z), (.34, .018, .095), JUNKW, (0, RND(-1, 1), 0)); p.box((cx+s*.165, cy, z), (.018, .33, .095), JUNKW, (RND(-1, 1), 0, 0))
    for x in (-.11, 0, .11): p.box((cx+x, cy, .35), (.1, .38, .02), SCRAPW, (0, 0, RND(-2, 2)))
    p.cyl((cx+.1, cy-.12, .405), .038, .09, 'Metal', 9, cap='WoodDark'); can(p, cx-.12, cy+.11, .36); p.box((cx-.1, cy-.1, .368), (.13, .1, .012), 'PaperB', (0, 0, 17))
    # lewy tyl: skrzynka z nabojami, zwiniety koc, butelki
    ax, ay = -.95, .62
    p.box((ax, ay, .1), (.42, .24, .2), 'Leaf', (0, 0, 8)); p.box((ax+.02, ay+.16, .27), (.42, .02, .22), 'Leaf', (-18, 0, 8)); p.box((ax, ay, .2), (.38, .2, .012), 'WoodDark', (0, 0, 8)); p.box((ax, ay-.125, .11), (.16, .01, .07), 'PaperB', (0, 0, 8))
    for i in range(7): p.cyl((ax-.15+i*.05, ay-.03+RND(-.04, .04), .215), .009, .055, 'Hay', 6, rot=(90, 0, RND(-60, 60)))
    p.cyl((-1.0, 1.12, .12), .12, .62, 'ClothB', 10, rot=(0, 90, 4)); [p.cyl((-1.0+d, 1.12, .12), .126, .035, 'Cloth', 10, rot=(0, 90, 4)) for d in (-.17, .17)]
    bottle(p, -.66, .9, 0); bottle(p, -.72, 1.0, 0, 'Metal'); can(p, -.62, 1.02, 0); can(p, -.66, .76, 0, .045, .06)
    # wypalone kreski: ile nocy juz minelo
    p.box((-1.2, .32, .74), (.03, .62, .3), 'WoodDark', (0, 0, 0))
    for k in range(3):
        n = 4 if k < 2 else 3
        for i in range(n): p.box((-1.182, .08+k*.19+i*.032, .76), (.008, .011, .15), 'PaperB', (RND(-5, 5), 0, 0))
        if n == 4: p.box((-1.18, .128+k*.19, .76), (.008, .012, .2), 'PaperB', (62, 0, 0))
    # puszki na sznurku: gdy ktos szarpnie, dzwonia
    for x0, x1 in ((-1.2, -.8), (.82, 1.2)):
        p.beam((x0, -.66, 1.96), (x1, -.66, 1.94), .008, .008, 'Cloth')
        for i in range(3):
            x = x0+.06+i*.14; h = RND(.1, .2); p.beam((x, -.66, 1.95), (x, -.66, 1.95-h), .006, .006, 'Cloth'); can(p, x, -.66, 1.95-h-.1, .035, .1, ['Rust', 'Metal', 'RustB'][i])
    # lornetka na slupku
    p.beam((1.22, -.7, 1.3), (1.2, -.75, 1.06), .008, .012, 'WoodDark'); p.beam((1.27, -.7, 1.3), (1.27, -.75, 1.06), .008, .012, 'WoodDark')
    for x in (1.2, 1.27): p.cyl((x, -.76, .98), .03, .15, 'Iron', 9); p.cyl((x, -.76, .9), .036, .03, 'WoodDark', 9)
    p.box((1.235, -.76, 1.0), (.05, .03, .05), 'Iron')
    # chodnik ze szmaty, zeby deski nie skrzypialy
    p.box((-.25, -.72, .004), (1.3, .46, .012), 'Cloth', (0, 0, 2)); p.box((.36, -.7, .008), (.34, .42, .012), 'ClothB', (0, 0, -5))
for n, f in dict(TowerChair=chair, TowerThings=things).items(): prop(n, f)
print('DONE')
