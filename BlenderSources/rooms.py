# Meble z odzysku do pokoi w domu (sypialnia, ambulatorium). blender -b -P rooms.py -- <folder na fbx>
import os
here = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(here, 'starting_base.py'), encoding='utf-8').read()
exec(src[:src.index('# ================= DOM')]); random.seed(31)
RND = random.uniform
RUST = ['Rust', 'RustB', 'Rust']; JUNKW = ['WoodGray', 'WoodGrayB', 'WoodB', 'WoodA']
def prop(name, fn): p = P(name); fn(p); export('SB_'+name, [p.obj()])
# przod = -y, wezglowie przy +y. Wszystko krzywe i z tego, co bylo pod reka.
def pipe(p, a, b, r=.028, m='Rust'):
    a = Vector(a); b = Vector(b); d = b-a; e = d.to_track_quat('Z', 'Y').to_euler(); p.cyl((a+b)/2, r, d.length, m, 7, rot=[math.degrees(x) for x in e])
def wrap(p, c, r=.05, h=.07): p.cyl(c, r, h, 'Cloth', 7)   # szmata albo tasma na laczeniu
def pallet(p, x, y, z, w, l, rz=0):
    R = math.radians(rz); f = lambda u, v: (x+u*math.cos(R)-v*math.sin(R), y+u*math.sin(R)+v*math.cos(R))
    for u in (-w/2+.05, 0, w/2-.05): p.box((*f(u, 0), z+.045), (.09, l, .07), 'WoodB', (0, 0, rz))
    n = round(l/.155)
    for i in range(n):
        if i == n-3: continue
        p.box((*f(RND(-.015, .015), -l/2+(i+.5)*l/n), z+.095), (w+RND(-.05, .03), l/n-.03, .024), JUNKW, (0, RND(-1, 1), rz+RND(-1.5, 1.5)))
def mattress(p, x, y, z, w=.86, l=1.86, rz=0, h=.13, m='Mattress'):
    R = math.radians(rz); f = lambda u, v: (x+u*math.cos(R)-v*math.sin(R), y+u*math.sin(R)+v*math.cos(R))
    p.box((*f(0, l*.25), z+h/2+.012), (w, l*.52, h), m, (-1.5, 0, rz)); p.box((*f(0, -l*.24), z+h/2), (w*1.015, l*.53, h*.95), m, (1, 0, rz))
    for u, v, a, b, c in ((-.18, .1, .26, .2, 20), (.2, -.42, .2, .3, -15), (.05, .42, .16, .12, 40)): p.box((*f(u, v), z+h+.006+(.012 if v > 0 else 0)), (a, b, .012), c if isinstance(c, str) else random.choice(['PlasterOld', 'WoodGray']), (0, 0, rz+c))
def blanket(p, x, y, z, m, w=.95, l=.95, rz=0):   # zmieta, zwisa z jednej strony
    for i in range(4): p.box((x+RND(-.03, .03), y-l/2+(i+.5)*l/4, z+.02+.012*(i % 2)), (w+RND(-.06, .06), l/4+.03, .035), m, (RND(-5, 5), RND(-2, 2), rz+RND(-5, 5)))
    p.box((x+w*.5, y-.1, z-.1), (.03, l*.6, .24), m, (0, -8, rz+4)); p.box((x-.1, y+l*.52, z+.05), (w*.8, .16, .08), m, (12, 0, rz-6))
def pillow(p, x, y, z, m='Cloth', rz=0): p.box((x, y, z+.05), (.5, .28, .09), m, (5, 0, rz)); p.box((x+.02, y+.01, z+.09), (.36, .2, .05), m, (5, 4, rz+7))
def corr(p, x, y, z, w, h, m, tilt=0, lean=0):   # blacha falista
    n = max(4, round(w/.08)); R = Euler((math.radians(lean), math.radians(tilt), 0)).to_matrix(); a = []; b = []
    for i in range(n+1):
        for q in (0, h): v = Vector((-w/2+w*i/n, .02*(1 if i % 2 else -1), q)); a.append(Vector((x, y, z))+R@v); b.append(Vector((x, y, z))+R@(v-Vector((0, .008, 0))))
    F = [(2*i, 2*i+1, 2*i+3, 2*i+2) for i in range(n)]; p.mesh(a, F, m); p.mesh(b, [f[::-1] for f in F], m)
def tire(p, x, y, z, r=.3, h=.19): p.cyl((x, y, z+h/2), r, h, 'Iron', 14); p.cyl((x, y, z+h/2), r*.55, h+.006, 'WoodDark', 10); [p.box((x+r*math.cos(a), y+r*math.sin(a), z+h/2), (.035, .07, h*.8), 'Iron', (0, 0, math.degrees(a))) for a in [k*math.pi/6 for k in range(12)]]
def can(p, x, y, z, r=.04, h=.1, m='Rust'): p.cyl((x, y, z+h/2), r, h, m, 8, cap='Metal')
def bottle(p, x, y, z, m='Leaf'): p.cyl((x, y, z+.08), .035, .16, m, 8); p.cyl((x, y, z+.19), .013, .07, m, 6)
def candle(p, x, y, z): p.cyl((x, y, z+.012), .055, .02, 'Rust', 8); p.cyl((x, y, z+.06), .022, .09, 'PaperB', 7)

def bed_pallet(p):   # dwie warstwy palet, blacha za glowa
    pallet(p, 0, -.48, 0, 1.08, .98, 2); pallet(p, .02, .5, 0, 1.05, .96, -3); pallet(p, 0, .0, .115, 1.02, 1.9, 1)
    mattress(p, 0, 0, .22, rz=2); blanket(p, .03, -.42, .35, 'ClothB'); pillow(p, -.05, .72, .37, 'Cloth', 9)
    corr(p, -.18, 1.03, 0, .72, .98, 'Rust', 3, 4); corr(p, .33, 1.05, 0, .5, .8, 'RustB', -5, 4); p.box((0, .98, .62), (1.1, .035, .12), 'WoodGray', (0, 4, 0))
def bed_door(p):   # stare drzwi na oponach i cegle
    for x, y in ((-.24, -.68), (.24, .68)): tire(p, x, y, 0)
    for x, y in ((.36, -.75), (-.36, .75)): [p.box((x, y, .045+i*.09), (.24, .13, .085), ['Brick', 'BrickB', 'StoneB'], (0, 0, RND(-14, 14))) for i in range(2)]
    p.ab(-.47, .47, -1.02, 1.02, .19, .235, 'SidingC'); [p.box((sx*.2, y, .237), (.3, .62, .012), 'SidingB') for sx in (-1, 1) for y in (-.55, .5)]
    p.cyl((.4, -.98, .27), .03, .06, 'Rust', 8); p.box((-.47, .5, .21), (.03, .14, .1), 'Rust')
    mattress(p, -.01, .03, .24, .8, 1.8, -2, .1, 'Cloth'); blanket(p, -.02, -.3, .345, 'BarnB', .88, 1.1, 4); pillow(p, .06, .74, .345, 'PlasterOld', -12)
def bunk(p):   # pietrowka spawana z rur, desek i blachy
    H = {(-1, -1): 1.62, (1, -1): 1.7, (-1, 1): 1.98, (1, 1): 1.9}
    for (sx, sy), h in H.items():
        x, y = sx*.5, sy*.98
        if (sx, sy) == (1, 1): p.box((x, y, h/2), (.09, .1, h), 'WoodB', (0, 1, 0))   # jednej rury zabraklo
        else: pipe(p, (x, y, 0), (x+RND(-.02, .02), y, h), .034, random.choice(RUST)); p.cyl((x, y, .02), .07, .04, 'Iron', 8)
    for z, k in ((.32, 0), (1.18, 1)):
        for x in (-.5, .5): pipe(p, (x, -1.03, z), (x, 1.03, z+RND(-.02, .02)), .03, ['Metal', 'Rust'][k])
        for y in (-.98, .98): pipe(p, (-.55, y, z), (.55, y, z), .028, 'RustB')
        for i in range(8):
            if (i, k) in ((2, 0), (5, 1)): continue
            p.box((RND(-.03, .03), -.88+i*.25, z+.04), (1.08+RND(-.04, .08), .17+RND(-.03, .03), .026), JUNKW, (0, RND(-1, 1), RND(-3, 3)))
        for sx, sy in ((-1, -1), (1, -1), (-1, 1)): wrap(p, (sx*.5, sy*.98, z))
    mattress(p, 0, 0, .375, .88, 1.86, 1); blanket(p, .02, -.35, .505, 'ClothB'); pillow(p, .02, .72, .51, 'Cloth', -7)
    mattress(p, 0, 0, 1.235, .88, 1.84, -2, .11, 'PlasterOld'); blanket(p, 0, -.4, 1.345, 'BarnB', .93, .85, -5); pillow(p, -.06, .7, 1.35, 'WhiteWash', 11)
    corr(p, -.555, .3, 1.16, .02, .02, 'Rust')
    p.box((-.545, .35, 1.42), (.02, .95, .34), 'RustB', (2, 0, 0)); p.box((-.55, -.3, 1.36), (.03, .9, .1), 'WoodGray', (4, 0, 0))   # burta ze zlomu
    p.box((.02, 1.02, 1.5), (1.0, .02, .5), 'Rust', (0, 2, 0)); p.box((.25, 1.045, .75), (.6, .02, .55), 'SidingC', (0, -4, 0)); p.beam((-.48, 1.0, .1), (.48, 1.0, 1.05), .05, .03, 'WoodGrayB')
    for x in (.16, .46): p.beam((x, -1.28, 0), (x, -1.0, 1.5), .05, .05, 'WoodGray')   # drabinka
    for i in range(5): p.box((.31, -1.245+i*.052, .2+i*.27), (.42, .045, .05), ['WoodB', 'Rust', 'WoodGray'], (0, RND(-5, 5), 0))
    pipe(p, (-.5, -.98, 1.5), (.0, -.98, 1.46), .012, 'Cloth'); p.box((-.28, -.985, 1.3), (.3, .02, .36), 'Cloth', (0, 3, 0))   # suszy sie szmata
def mattress_floor(p):   # materac na kartonach
    p.box((.05, .1, .008), (1.02, 1.5, .014), 'WoodC', (0, 0, 5)); p.box((-.06, -.5, .012), (.9, .9, .014), 'WoodA', (0, 0, -8))
    mattress(p, 0, 0, .02, .82, 1.84, 1, .12); blanket(p, .0, -.35, .145, 'Cloth', .86, .9, 6); pillow(p, .04, .7, .15, 'ClothB', -14); [can(p, .52, .55+i*.11, 0, m=m) for i, m in enumerate(('Rust', 'Leaf'))]
def crate_stand(p):   # skrzynka zamiast szafki
    for z in (.06, .19, .32):
        for s in (-1, 1): p.box((0, s*.2, z), (.56, .025, .1), JUNKW, (0, RND(-2, 2), 0)); p.box((s*.27, 0, z), (.025, .4, .1), JUNKW)
    for i in range(3): p.box((0, -.14+i*.14, .39), (.6, .125, .025), JUNKW, (0, RND(-1, 1), RND(-4, 4)))
    candle(p, -.18, .02, .4); bottle(p, .16, .08, .4, 'Leaf'); can(p, .04, -.09, .4); can(p, .42, -.02, 0, .05, .12, 'RustB'); p.box((.17, -.1, .412), (.13, .17, .02), 'BarnB', (0, 0, 22))
def stash(p):   # deski na pustakach, plecak, buty, koce
    for z in (0, .47):
        for x in (-.42, .42): p.box((x, 0, z+.1), (.17, .34, .2), 'StoneB', (0, 0, RND(-6, 6))); p.box((x, 0, z+.31), (.17, .34, .2), 'Stone', (0, 0, RND(-8, 8)))
        p.box((0, 0, z+.435), (1.16, .36, .04), 'WoodGray', (0, RND(-1, 1), RND(-2, 2)))
    p.box((-.05, .0, .52), (.42, .3, .1), 'Cloth', (0, 0, 5)); p.box((-.04, .0, .61), (.4, .28, .08), 'ClothB', (0, 0, -4)); [can(p, .3+i*.1, .02*(-1)**i, .455, m=m) for i, m in enumerate(('Rust', 'Metal'))]
    p.box((.2, 0, 1.12), (.36, .24, .38), 'Forest', (0, 5, 6)); p.box((.2, -.14, 1.06), (.24, .08, .2), 'ForestB', (0, 5, 6)); p.box((.2, -.0, 1.32), (.3, .2, .06), 'ForestB', (0, 9, 6)); candle(p, -.35, .02, .93); bottle(p, -.2, .06, .93, 'RustB')
    for x in (-.12, .06): p.box((x, -.06, .05), (.1, .27, .09), 'WoodDark', (0, 0, x*60)); p.box((x, .04, .14), (.1, .1, .14), 'WoodDark', (0, 0, x*60))
# ---- ambulatorium polowe
def blood(p, x, y, z, s=1, rz=0): p.box((x, y, z), (.22*s, .15*s, .008), 'BarnB', (0, 0, rz)); p.box((x+.1*s, y-.07*s, z+.002), (.11*s, .12*s, .008), 'BarnB', (0, 0, rz+35)); p.box((x-.16*s, y+.06*s, z), (.05*s, .05*s, .008), 'BarnB', (0, 0, rz+15))
def field_cot(p):   # nosze na kozlach, kroplowka na kiju
    for y in (-.72, .72):
        for s in (-1, 1): p.beam((s*.42, y, 0), (-s*.4, y+.03, .5), .05, .05, JUNKW)
        wrap(p, (0, y+.02, .25), .055, .1)
    for x in (-.42, .42): pipe(p, (x, -1.05, .5), (x, 1.05, .5+x*.02), .03, 'Rust')
    p.box((0, 0, .5), (.8, 1.88, .03), 'Cloth', (0, 0, .5)); p.box((0, .02, .53), (.72, 1.6, .035), 'WhiteWash', (0, 0, -2)); blood(p, .08, -.05, .552, 1.4, 20); blood(p, -.15, -.5, .552, .9, -40)
    p.box((-.02, -.72, .57), (.8, .32, .06), 'Forest', (3, 0, 5)); pillow(p, 0, .74, .53, 'PlasterOld', 5)
    p.beam((.52, .8, 0), (.47, .84, 1.78), .035, .035, 'WoodGray'); p.beam((.5, .83, 1.72), (.26, .8, 1.8), .02, .02, 'Rust'); p.box((.28, .8, 1.6), (.13, .05, .24), 'PaperB', (0, 5, 0)); p.box((.28, .8, 1.54), (.11, .055, .1), 'BarnC', (0, 5, 0)); pipe(p, (.28, .8, 1.48), (.3, .5, .58), .007, 'BarnB'); wrap(p, (.5, .81, .52), .05, .1)
def op_table(p):   # blat z drzwi na beczkach, narzedzia, wiadro
    for x, m in ((-.52, 'Rust'), (.52, 'RustB')):
        p.cyl((x, 0, .38), .25, .76, m, 14, cap='Iron'); [p.cyl((x, 0, z), .262, .03, 'Iron', 14) for z in (.03, .27, .51, .74)]
    p.box((0, 0, .79), (1.62, .7, .05), 'SidingC', (0, 1, 1)); p.box((.05, 0, .822), (1.3, .74, .012), 'WhiteWash', (0, 1, -2)); p.box((.05, -.36, .72), (1.28, .012, .2), 'WhiteWash', (4, 0, -2))
    blood(p, .1, .02, .832, 2, 10); blood(p, -.35, -.12, .834, 1, 70); p.box((.12, -.367, .74), (.12, .012, .17), 'BarnB', (4, 0, 0)); p.box((.24, -.367, .77), (.05, .012, .1), 'BarnB', (4, 0, 0))
    p.box((-.6, .1, .84), (.36, .1, .012), 'Metal', (0, 0, 24)); p.box((-.43, .18, .85), (.13, .05, .035), 'WoodB', (0, 0, 24))   # pila
    p.box((-.58, -.14, .84), (.2, .03, .01), 'Metal', (0, 0, -12)); p.box((-.45, -.17, .845), (.12, .03, .022), 'WoodDark', (0, 0, -12)); p.box((-.7, -.02, .84), (.16, .018, .012), 'Iron', (0, 0, 50)); p.box((-.7, -.02, .845), (.16, .018, .012), 'Iron', (0, 0, 72))
    bottle(p, .62, .16, .82, 'HayB'); bottle(p, .52, .22, .82, 'Leaf'); can(p, .66, -.06, .82, .05, .09, 'Metal'); [p.cyl((.45+i*.09, -.2, .86), .038, .06, 'PaperB', 8) for i in range(2)]
    p.cyl((.0, -.12, .14), .13, .28, 'Metal', 10, .16); p.cyl((.0, -.12, .283), .14, .01, 'BarnB', 10); p.box((.1, -.16, .29), (.18, .1, .05), 'BarnC', (0, 30, 20))
def med_shelf(p):   # zardzewialy regal, resztki lekow, krzyz namazany farba
    for x in (-.55, .55):
        for y in (-.2, .2): p.box((x, y, .92), (.04, .04, 1.84+RND(-.03, .03)), 'Rust', (0, RND(-.6, .6), 0))
    for z, t in ((.12, 0), (.62, 1.5), (1.12, 0), (1.6, -2)): p.box((0, 0, z), (1.12, .42, .025), ['Rust', 'RustB', 'Metal'], (0, t, 0))
    p.beam((-.54, .215, .15), (.54, .215, 1.1), .03, .015, 'Rust')
    p.box((-.3, -.0, .27), (.42, .32, .26), 'WoodC', (0, 0, 6)); p.box((.25, .02, .24), (.36, .22, .2), 'Forest', (0, 0, -7)); p.box((.25, .02, .355), (.38, .24, .03), 'ForestB', (0, 0, -7)); p.box((.25, -.1, .25), (.1, .01, .1), 'PaperB', (0, 0, -7))
    x = -.44
    for m in ('HayB', 'Leaf', 'WhiteWash', 'BarnC', 'HayB', 'Leaf'):
        if RND(0, 1) < .8: bottle(p, x, RND(-.08, .08), .635+x*.026, m)
        x += .11
    [p.cyl((.3+i*.1, RND(-.08, .05), .68), .045, .07, 'PaperB', 8) for i in range(3)]; p.cyl((.35, 0, .75), .045, .07, 'PaperB', 8)
    p.box((-.32, 0, 1.2), (.3, .22, .13), 'WhiteWash', (0, 0, 12)); p.box((-.31, -.1, 1.2), (.03, .012, .09), 'BarnC', (0, 0, 12)); p.box((-.31, -.1, 1.2), (.09, .012, .03), 'BarnC', (0, 0, 12)); [can(p, .0+i*.13, RND(-.06, .06), 1.135, .045, .11, m) for i, m in enumerate(('Metal', 'Rust', 'WhiteWash', 'Metal'))]
    p.box((.2, .0, 1.69), (.5, .3, .14), 'Cloth', (0, -2, 5)); p.box((-.33, 0, 1.68), (.26, .26, .1), 'WhiteWash', (0, -2, -9))
    # szmata z krzyzem zwisa z boku gornej polki
    p.box((-.12, -.225, 1.42), (.46, .012, .42), 'WhiteWash', (0, 3, 0)); p.box((-.12, -.234, 1.43), (.09, .008, .3), 'BarnB', (0, 5, 0)); p.box((-.12, -.235, 1.43), (.29, .008, .085), 'BarnB', (0, 1, 0)); p.box((-.14, -.234, 1.25), (.02, .008, .09), 'BarnB')
def room_frame(p):   # material na mebel, zanim ekipa go zlozy
    for i in range(5): p.box((RND(-.04, .04), -.24+i*.12, .035), (1.1+RND(-.15, .1), .1, .04), JUNKW, (0, 0, RND(-4, 4)))
    for i in range(2): p.box((.04, -.16+i*.2, .08), (1.05, .1, .04), JUNKW, (0, 0, RND(-9, 9)))
    pipe(p, (-.55, .02, .13), (.5, .14, .13), .03); pipe(p, (-.5, -.16, .13), (.55, -.04, .12), .024, 'Metal'); corr(p, -.2, .34, .0, .6, .5, 'RustB', 4, -28); p.box((.32, -.06, .2), (.26, .16, .12), 'BarnC', (0, 0, 9)); p.box((.32, -.06, .28), (.2, .02, .03), 'Iron', (0, 0, 9))
for n, f in dict(BedPallet=bed_pallet, BedDoor=bed_door, BunkScrap=bunk, MattressFloor=mattress_floor, CrateStand=crate_stand, Stash=stash, FieldCot=field_cot, OpTable=op_table, MedShelf=med_shelf, RoomFrame=room_frame).items(): prop(n, f)
print('DONE')
