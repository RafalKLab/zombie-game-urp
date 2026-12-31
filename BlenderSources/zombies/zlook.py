import sys; g=sys.argv[-2]; mode=sys.argv[-1]; sys.argv=['x','--',f'D:/UNITY/_zkit/kitz_{g}.blend',f'k{g}{mode}','Head_1',f'D:/UNITY/_zkit/zp_{g}.png','none']
exec(open('D:/UNITY/_zkit/look.py').read().split("MODE=a[4]")[0])
for o in bpy.data.objects:
    if o.type=='MESH': o.data.materials.clear(); o.data.materials.append(mt)
F=(-.35,-1,.08);B=(.45,1,.12)
def s(n,on,d,z=.92,sc_=1.95,rx=260,ry=440,x=0,y=0):
    for o in bpy.data.objects:
        if o.type=='MESH': o.hide_render=o.name not in on
    shot(f'{n:02d}',d,(x,y,z),sc_,rx,ry)
k=0; nT=9 if g=='F' else 10
if mode=='h':
    for d in(F,(1,-.15,.05)):
        for i in range(1,6): s(k,[f'Head_{i}',f'Hair_{i}','Top_1_0','Wound_0'],d,1.64,.42,360,360,0,-.05); k+=1
if mode=='b':
    C=[(1,1,1,1,3),(2,2,2,2,1),(3,3,0,3,4),(4,4,4,4,7),(5,0,3,5,2),(6,1,5,6,6),(7,2,0,2,8),(8,3,1,3,5),(9,4,2,1,1),(10,1,3,5,4)]
    for d in(F,B):
        for i,(t,w,a_,p,b) in enumerate(C[:nT]): s(k,[f'Head_{i%5+1}',f'Hair_{(i*2)%5+1}',f'Wound_{w}',f'Top_{t}_{w}',f'Arms_{a_}',f'Pants_{p}',f'Boots_{b}'],d); k+=1
if mode=='w':
    for d in(F,B):
        for w in range(5): s(k,[f'Head_{w+1}',f'Wound_{w}',f'Arms_{w}',f'Top_1_{w}'],d,1.25,.95,360,360); k+=1
    for d in(F,B):
        for w in range(5): s(k,[f'Head_{w+1}',f'Wound_{w}',f'Arms_{w}','Pants_1'],d,1.25,.95,360,360); k+=1

if mode=='q':
    k=0
    for d in((-.3,-1,.1),(1,-.2,.05),(.3,1,.1)): s(k,['Arms_0'],d,1.1,.42,420,420,-.31 if d[1]<0 else -.31,-.03); k+=1
    for p in(3,4,5):
        for d in((-.8,-1,.1),(-.5,1,.1)): s(k,['Wound_0',f'Pants_{p}',f'Boots_{(2,1,3)[p-3]}'],d,.35,.75,420,420); k+=1
