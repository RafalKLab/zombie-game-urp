# Nowy plot i brama do rozdzialu 1. blender -b -P fence.py -- <folder na fbx>
import os
here = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(here, 'starting_base.py'), encoding='utf-8').read()
exec(src[:src.index('# ================= DOM')]); random.seed(11)
def prop(name, fn): p = P(name); fn(p); export('SB_'+name, [p.obj()])
def posts(p, h=1.75):
    p.box((-1.5, 0, h/2-.1), (.15, .15, h+.2), 'WoodB'); p.box((0, 0, h/2-.12), (.13, .13, h+.1), 'WoodB')
def rails(p, zs):
    for z in zs: p.box((0, .09, z), (3.0, .05, .13), 'WoodNewB')
def fence_new(p):   # odcinek 3 m wzdluz x, przod (na zewnatrz) = +y
    posts(p); rails(p, (.45, 1.35))
    for i in range(12):
        x = -1.375+i*.25; h = 1.72+random.uniform(-.07, .1); y = .135+.006*(i % 2); w = .115
        v = [(x-w, y-.018, .05), (x+w, y-.018, .05), (x+w, y-.018, h), (x, y-.018, h+.13), (x-w, y-.018, h)]
        v += [(a, y+.018, c) for a, b, c in v]
        p.mesh(v, [(0, 1, 2, 3, 4), (9, 8, 7, 6, 5), (0, 5, 6, 1), (1, 6, 7, 2), (2, 7, 8, 3), (3, 8, 9, 4), (4, 9, 5, 0)], NEW)
def fence_frame(p):
    posts(p); rails(p, (.45,))
    for i in range(4): p.box((.2+.02*i, -.55+.03*i, .03+i*.05), (1.7, .2, .04), NEW, (0, 0, random.uniform(-6, 6)))
def gate_posts(p):
    for x in (-2.2, 2.2): p.ab(x-.14, x+.14, -.14, .14, -.1, 2.35, 'WoodDark'); p.ab(x-.18, x+.18, -.18, .18, 2.35, 2.43, 'WoodB')
def gate_new(p):   # brama otwarta do srodka (-y)
    gate_posts(p)
    for s in (-1, 1):
        x = s*2.1
        for z in (.4, 1.4): p.ab(x-.03, x+.03, -2.2, -.16, z-.07, z+.07, 'WoodNewB')
        p.beam((x, -.25, .45), (x, -2.1, 1.35), .05, .12, 'WoodNewB')
        for i in range(8): p.box((x-s*.055, -.3-i*.255, .93), (.036, .235, 1.6+random.uniform(-.05, .05)), NEW)
for n, f in dict(FenceNew=fence_new, FenceFrame=fence_frame, GateNew=gate_new, GateFrame=gate_posts).items(): prop(n, f)
print('DONE')
