# Magazyn w stodole: stojak na bron, regal, palety i zapasy. blender -b -P warehouse.py -- <folder na fbx>
import os
here = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(here, 'starting_base.py'), encoding='utf-8').read()
exec(src[:src.index('# ================= DOM')]); random.seed(57)
RND = random.uniform
RUST = ['Rust', 'RustB', 'Rust']; JUNKW = ['WoodGray', 'WoodGrayB', 'WoodB', 'WoodA']
def prop(name, fn): p = P(name); fn(p); export('WH_'+name, [p.obj()])
# tyl (sciana) = +y, srodek na podlodze
def pallet(p, w, l, z=0):
    for u in (-w/2+.05, 0, w/2-.05): p.box((u, 0, z+.045), (.09, l, .08), 'WoodB')
    n = max(3, round(l/.16))
    for i in range(n): p.box((RND(-.015, .015), -l/2+(i+.5)*l/n, z+.1), (w+RND(-.05, .03), l/n-.03, .024), JUNKW, (0, 0, RND(-1.5, 1.5)))

def gun_rack(p):   # 2.6 m: z lewej 6 miejsc na dlugie, z prawej tablica na 6 krotkich
    for x in (-1.24, .16, 1.24): p.box((x, .16, 1.), (.1, .09, 2.+RND(-.05, .05)), 'WoodDark', (0, RND(-.6, .6), 0))
    for i in range(9):   # tyl z desek pod dlugie
        if i == 5: continue
        p.box((-1.16+i*.155, .215, .98+RND(-.05, .05)), (.145, .025, 1.86+RND(-.08, .1)), ['WoodGray', 'WoodGrayB', 'BarnB', 'WoodB'], (0, RND(-.7, .7), 0))
    p.ab(-1.24, .16, -.2, .2, .1, .14, 'WoodA'); p.ab(-1.22, .14, -.2, -.16, .14, .2, 'WoodB')   # polka na kolby i listwa, zeby nie wyjechaly
    for x in (-1.2, .12): p.box((x, 0, .05), (.08, .36, .1), 'WoodDark')
    for z, y in ((.78, .15),): p.box((-.54, y, z), (1.42, .07, .09), 'WoodA', (0, .6, 0)); [p.box((-1.18+i*.215, y-.07, z), (.028, .09, .05), 'ClothB') for i in range(7)]
    p.box((-.52, .14, 1.78), (1.36, .05, .2), 'WoodC', (0, -1.2, 0))   # stara deska z malowanym pasem
    p.box((-.52, .112, 1.78), (1.1, .006, .06), 'TrimWhite', (0, -1.2, 0))
    # tablica: stare drzwi na bok
    p.box((.7, .2, 1.08), (1.06, .04, 1.78), 'SidingC', (0, .8, 0)); [p.box((.7+sx*.25, .176, z), (.4, .012, .66), 'SidingB', (0, .8, 0)) for sx in (-1, 1) for z in (.68, 1.5)]
    p.box((.7, .172, 1.08), (1.1, .03, .1), 'WoodGray', (0, -1, 0))
    for z in (.97, 1.76):
        for x in (.36, .7, 1.04): [p.cyl((x+d, .13, z), .008, .1, 'Metal', 6, rot=(90, 0, 0)) for d in (-.035, .035)]
def shelf(p):   # 1.9 m, 4 polki
    for x in (-.92, .92):
        for y in (-.21, .21): p.box((x, y, .98), (.07, .06, 1.96+RND(-.03, .05)), ['WoodB', 'WoodDark'], (0, RND(-.5, .5), 0))
    for z in (.1, .56, 1.02, 1.48):
        for y in (-.165, 0, .165): p.box((RND(-.01, .01), y, z-.02), (1.92+RND(-.02, .04), .155, .032), JUNKW, (0, RND(-.2, .2), 0))
        for x in (-.92, .92): p.box((x, 0, z-.055), (.05, .46, .05), 'WoodDark')
    p.beam((-.9, .24, .2), (.9, .24, 1.75), .1, .025, 'WoodGray'); p.box((.1, .245, 1.7), (1.86, .02, .13), 'BarnC', (0, 1.5, 0))
def wood_cradle(p):   # dluga paleta ze slupkami, deski leza wzdluz x
    pallet(p, 1.95, .95)
    for x in (-.72, .72):
        for y in (-.5, .5): p.box((x, y, .4), (.07, .06, .8+RND(-.05, .08)), 'WoodDark', (RND(-2, 2), RND(-2, 2), 0))
def fuel_pallet(p): pallet(p, 1.2, .95); p.box((.1, .46, .3), (1.24, .025, .14), 'WoodGray', (0, 2, 0)); [p.box((x, .45, .2), (.07, .05, .42), 'WoodDark') for x in (-.5, .52)]
def scrap_bin(p):   # skrzynia z palet, otwarta od gory
    p.ab(-.46, .46, -.44, .44, .02, .06, 'WoodB')
    for y in (-.45, .45):
        for i, z in enumerate((.14, .31, .48)): p.box((0, y, z), (.94+RND(-.03, .03), .03, .13), JUNKW, (0, RND(-1.5, 1.5), 0))
    for x in (-.46, .46):
        for z in (.14, .31, .48): p.box((x, 0, z), (.03, .88, .13), JUNKW, (RND(-1.5, 1.5), 0, 0))
        for y in (-.43, .43): p.box((x, y, .3), (.06, .06, .6), 'WoodDark')
# ---- zapasy ----
def can(p, x, y, z, m): p.cyl((x, y, z+.055), .037, .1, m, 9, cap='Metal'); p.cyl((x, y, z+.055), .039, .066, m, 9)
def food_box(p):
    p.ab(-.2, .2, -.17, .17, 0, .03, 'WoodB')
    for y in (-.17, .17): [p.box((0, y, z), (.42, .02, .1), ['WoodA', 'WoodC', 'WoodB']) for z in (.06, .18)]
    for x in (-.2, .2): [p.box((x, 0, z), (.02, .32, .1), ['WoodA', 'WoodC', 'WoodB']) for z in (.06, .18)]
    for i in range(4):
        for j in range(3): can(p, -.143+i*.095, -.1+j*.1, .14, ['BarnC', 'Leaf', 'Hay'][(i+j) % 3])
def one_can(p, m): can(p, 0, 0, 0, m)
def med_box(p):
    p.ab(-.15, .15, -.1, .1, 0, .2, 'PaperB'); p.ab(-.155, .155, -.105, .105, .14, .155, 'TrimWhite')
    p.box((0, -.102, .08), (.1, .008, .032), 'BarnC'); p.box((0, -.102, .08), (.032, .008, .1), 'BarnC'); p.box((0, 0, .215), (.1, .02, .02), 'Metal')
def ammo_box(p):
    p.ab(-.14, .14, -.075, .075, 0, .16, 'Forest'); p.ab(-.146, .146, -.081, .081, .13, .175, 'ForestB'); p.box((0, 0, .185), (.12, .03, .02), 'Iron'); p.box((0, -.077, .07), (.14, .006, .035), 'Hay')
def jerrycan(p):
    p.ab(-.17, .17, -.08, .08, 0, .38, 'BarnB'); p.box((-.02, 0, .4), (.26, .13, .05), 'BarnB'); [p.box((-.05, y, .45), (.17, .018, .022), 'BarnA') for y in (-.035, 0, .035)]; [p.box((x, 0, .43), (.02, .1, .05), 'BarnA') for x in (-.13, .03)]
    p.cyl((.125, 0, .425), .03, .07, 'Metal', 8, rot=(0, 25, 0))
    for s in (-1, 1): p.beam((-.12, s*.083, .06), (.12, s*.083, .31), .008, .03, 'BarnA'); p.beam((.12, s*.083, .06), (-.12, s*.083, .31), .008, .03, 'BarnA')
def planks(p): [p.box((RND(-.04, .04), y, .024), (1.88+RND(-.1, .06), .135, .042), ['WoodA', 'WoodC', 'WoodNewB', 'WoodB'], (0, 0, RND(-.8, .8))) for y in (-.073, .073)]
def scrap_a(p): p.box((0, 0, .03), (.42, .26, .02), 'Rust', (4, -6, 12)); p.cyl((.05, .02, .08), .03, .4, 'Metal', 7, rot=(90, 0, 40)); p.box((-.1, .05, .09), (.2, .12, .015), 'RustB', (14, 8, -20))
def scrap_b(p): p.cyl((0, 0, .06), .13, .05, 'Iron', 12, rot=(12, 6, 0)); p.cyl((0, 0, .065), .05, .07, 'Metal', 8, rot=(12, 6, 0)); p.box((.12, -.08, .1), (.3, .05, .05), 'Rust', (0, -14, 30))
def scrap_c(p): p.box((0, 0, .06), (.2, .16, .11), 'Metal', (6, 4, 25)); p.box((.02, 0, .12), (.34, .1, .014), 'RustB', (-10, 12, -35)); p.cyl((-.1, .06, .1), .018, .34, 'Rust', 6, rot=(78, 0, -30))
# ---- rusztowanie: paliki, zarys z listew i deski czekajace na podlodze ----
def frame(w, d, h):
    def f(p):
        for x in (-w/2+.05, w/2-.05):
            for y in (-d/2+.05, d/2-.05): p.box((x, y, h/2), (.05, .05, h+RND(-.06, .06)), NEW, (RND(-1, 1), RND(-1, 1), 0))
            p.box((x, 0, h-.06), (.04, d, .05), NEW)
        for y in (-d/2+.05, d/2-.05): p.box((0, y, h-.03), (w, .04, .05), NEW, (0, RND(-.6, .6), 0))
        p.beam((-w/2+.05, d/2-.02, .1), (w/2-.05, d/2-.02, h-.15), .07, .02, 'WoodNewB')
        for i in range(3): p.box((RND(-.05, .05), -d/4+i*d/4, .03+.03*(i % 2)), (w*.85, .13, .03), NEW, (0, 0, RND(-6, 6)))
    return f
# ---- klatka z siatki dookola magazynu: slupki z rur i belek, siatka osobno (bez cieni). Drzwi nie ma, samo przejscie. ----
CAGE_H = 2.12
def cage(w):
    def f(p):
        n = max(1, round(w/1.95))
        for i in range(n+1):
            x = -w/2+.04+i*(w-.08)/n
            if i % 2: p.cyl((x, 0, CAGE_H/2), .032, CAGE_H+RND(-.02, .06), RUST, 8, rot=(RND(-.8, .8), RND(-.8, .8), 0))
            else: p.box((x, 0, CAGE_H/2+.02), (.09, .09, CAGE_H+.06), 'WoodDark', (0, RND(-.6, .6), 0))
            p.box((x, 0, .012), (.16, .16, .024), 'Rust')
        for z in (.07, 1.08, CAGE_H-.05): p.beam((-w/2, 0, z+RND(-.012, .012)), (w/2, 0, z+RND(-.012, .012)), .035, .03, RUST)
        p.box((-w/2+.62, -.045, .36), (1.05, .012, .6), 'RustB', (0, 2.2, 0))   # latka z blachy
        for x in (-w/2+.2, -w/2+1.04): [p.cyl((x, -.056, z), .014, .012, 'Iron', 6, rot=(90, 0, 0)) for z in (.16, .56)]
    return f
def net(w):
    def f(p):
        step, z0, z1 = .145, .08, CAGE_H-.05; h = z1-z0
        for i in range(-int(h/step)-1, int(w/step)+1):
            for s in (1, -1):
                x0 = -w/2+i*step; a, b = max(x0, -w/2+.03), min(x0+h, w/2-.03)
                if b-a > .04: p.beam((s*a, s*.004, z0+a-x0), (s*b, s*.004, z0+b-x0), .008, .008, 'Metal')
    return f
def door_top(p): p.box((0, 0, 0), (1.52, .1, .1), 'WoodDark', (0, 1, 0)); p.box((.05, -.06, .0), (.62, .02, .2), 'WoodC', (0, -3, 0)); p.box((.05, -.072, 0), (.46, .006, .05), 'TrimWhite', (0, -3, 0))
def candle_shelf(p): p.box((0, 0, -.015), (.2, .24, .03), 'WoodB'); p.box((0, .115, -.08), (.13, .07, .36), 'WoodGray', (0, 2, 0)); [p.cyl((0, .077, z), .01, .01, 'Iron', 6, rot=(90, 0, 0)) for z in (.07, -.23)]; p.beam((0, .1, -.2), (0, -.06, -.03), .03, .03, 'Rust'); p.cyl((0, 0, .003), .075, .008, 'Metal', 10)
def cage_frame(w):
    def f(p):
        for x in (-w/2+.05, 0, w/2-.05): p.box((x, 0, 1.), (.05, .05, 2.+RND(-.05, .05)), NEW, (RND(-1, 1), RND(-1, 1), 0))
        for z in (.3, 1.9): p.box((0, 0, z), (w, .03, .05), NEW, (0, RND(-.5, .5), 0))
    return f
SETS = dict(GunRack=gun_rack, Shelf=shelf, WoodCradle=wood_cradle, FuelPallet=fuel_pallet, ScrapBin=scrap_bin, FoodBox=food_box, CanA=lambda p: one_can(p, 'BarnC'), CanB=lambda p: one_can(p, 'Leaf'), CanC=lambda p: one_can(p, 'Hay'),
  MedBox=med_box, AmmoBox=ammo_box, Jerrycan=jerrycan, Planks=planks, ScrapA=scrap_a, ScrapB=scrap_b, ScrapC=scrap_c,
  FrameRack=frame(2.5, .5, 1.9), FrameShelf=frame(1.9, .5, 1.9), FrameWood=frame(1.95, .95, .75), FrameFuel=frame(1.2, .95, .6), FrameScrap=frame(.95, .95, .6),
  CageA=cage(2.2), CageB=cage(5.85), CageC=cage(2.6), NetA=net(2.2), NetB=net(5.85), NetC=net(2.6), DoorTop=door_top, CandleShelf=candle_shelf, FrameCageA=cage_frame(2.2), FrameCageB=cage_frame(5.85), FrameCageC=cage_frame(2.6))
for n, f in SETS.items(): prop(n, f)
