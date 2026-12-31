exec(open('D:/UNITY/_zkit/zlib.py').read()); bpy.ops.wm.open_mainfile(filepath=ZO+'kits.blend')
h=dup('M_Head_1','ZHead'); [bpy.data.objects.remove(o) for o in list(bpy.data.objects) if o!=h]
killslot(h,lambda s:s in(1,14,15,16)); tri(h); E=edges(h); p=P(h); x,y,z=p.T; ax=abs(x)
g=lambda cx,cz,rx,rz:np.exp(-((ax-cx)/rx)**2-((z-cz)/rz)**2); fr=sm(-.03,-.09,y)
d=np.zeros_like(p)
d[:,1]+=fr*(.017*g(.041,1.678,.024,.020)); d[:,1]+=-fr*.006*g(.034,1.703,.034,.008)      # oczodoly, luk brwiowy
d[:,0]-=np.sign(x)*fr*.016*g(.062,1.612,.026,.026); d[:,1]+=fr*.013*g(.052,1.612,.020,.024)  # policzki
d[:,0]+=np.sign(x)*fr*.004*g(.066,1.650,.014,.010); d[:,1]-=fr*.005*g(.058,1.650,.016,.009)  # kosci policzkowe
d[:,0]-=np.sign(x)*.006*np.exp(-((z-1.70)/.03)**2)*sm(.06,.09,ax)*sm(-.02,-.06,y)          # skronie
nk=sm(1.555,1.52,z); d[:,0]-=x*.10*nk
p=p+d; setP(h,p)
# szczeka w dol
def jaw(q,A=math.radians(17)):
    x,y,z=q.T; w=sm(1.5985,1.5945,z+0*y)*sm(-.035,-.085,y)*sm(1.52,1.555,z); py,pz=-.055,1.630; c,s=np.cos(A*w),np.sin(A*w); Y,Z=y-py,z-pz; r=q.copy(); r[:,1]=py+Y*c-Z*s; r[:,2]=pz+Y*s+Z*c; return r
q=jaw(p); print('broda',q[p[:,2]>1.54][:,2].min()); 
if (q[(p[:,2]<1.590)&(p[:,1]<-.15)][:,2]-p[(p[:,2]<1.590)&(p[:,1]<-.15)][:,2]).mean()>0: q=jaw(p,-math.radians(17))
setP(h,q)
W0=sm(1.5985,1.5945,p[:,2])*sm(-.035,-.085,p[:,1]); b=bm_(h); b.verts.ensure_lookup_table(); bmesh.ops.delete(b,geom=[f for f in b.faces if max(W0[v.index] for v in f.verts)-min(W0[v.index] for v in f.verts)>.45 and f.calc_center_median().y<-.10],context='FACES'); put(b,h)
lip=q[(abs(q[:,0])<.03)&(q[:,1]<-.12)&(q[:,2]<1.60)]; print('dol',lip.min(0))
inner=dup('ZHead','Inner'); 
# otwory: usta, oczy, nos, czaszka, policzek
def holes(v):
    x,y,z=v.T; f=y<-.085; n=.10*nz(v,70,1)+.05*nz(v,210,2); D=np.full(len(v),9.)
    m=np.sqrt((x/.029)**2+((z-1.577)/.0235)**2)-1+n*1.2; D=np.where(f,np.minimum(D,m),D)
    for s,r in((1,1.),(-1,1.18)): D=np.where(f,np.minimum(D,np.sqrt(((x*s-.041)/(.0185*r))**2+((z-1.676)/(.0125*r))**2)-1+n*.5),D)
    D=np.where(f,np.minimum(D,np.sqrt((x/.0095)**2+((z-1.628)/.011)**2)-1+n*.3),D)
    D=np.minimum(D,np.where(x<0,np.sqrt(((x+.060)/.036)**2+((y+.080)/.070)**2+((z-1.762)/.040)**2)-1+n*3.2+.75*nz(v,24,9),9))  # czaszka po prawej
    D=np.minimum(D,np.where((x>0)&f,np.sqrt(((y+.128)/.026)**2+((z-1.592)/.017)**2+((x-.055)/.04)**2)-1+n*2.6,9))        # rozdarty policzek
    return D
for o,L in((h,.0045),): refine(o,lambda c:abs(holes(c))<.35,L,4)
cut(h,holes)
paint(h,lambda c:holes(c)<.07,'GORE'); paint(h,lambda c:(holes(c)>=.07)&(holes(c)<.22),'FLESH',.14)
# w srodku: pomniejszona glowa = mieso/czaszka
pi_=P(inner); nr=np.empty(len(pi_)*3); inner.data.vertices.foreach_get('normal',nr); nr=lap(nr.reshape(-1,3),edges(inner),4); nr/=np.linalg.norm(nr,axis=1)[:,None]
v=pi_-nr*.0075; setP(inner,v); kill(inner,lambda c:(holes(c)>.55)|((c[:,1]<-.08)&(c[:,2]<1.72)&~((c[:,0]>.036)&(abs(c[:,2]-1.592)<.03)))|(c[:,2]<1.52)); uvset(inner,np.ones(len(inner.data.polygons),bool),'GORE',.25)
sk=lambda c:(c[:,2]>1.72); paint(inner,sk,'BONE',.12); paint(inner,lambda c:sk(c)&(holes(c)>-.18),'FLESH',.2)
paint(inner,lambda c:(c[:,1]<-.08)&(abs(c[:,2]-1.592)<.02)&(c[:,0]>.036),'FLESH',.25)
crk=lambda c:(c[:,2]>1.72)&((abs(c[:,1]+.085+.35*(c[:,2]-1.765)+.022*nz(c,40,17))<.0032)|(abs(c[:,2]-1.768-.022*nz(c,45,18))<.0026)&(c[:,1]>-.085))
refine(inner,lambda c:crk(c)|((c[:,2]>1.72)&(holes(c)<.1)),.006,3); paint(inner,lambda c:(c[:,2]>1.72)&(nz(c,40,19)>.33),'BLOOD',.25); paint(inner,crk,'GORE',.2)
dec(inner,900); dec(h,3300); flat(h); flat(inner); L=[h,inner]
def bowl(n,c,r,slot='GORE',a=12,m=5,var=.25):
    V=[];F=[]
    for i in range(m):
        t_=math.pi/2*i/m
        for k in range(a): u=2*math.pi*k/a; V.append((c[0]+r[0]*math.cos(t_)*math.cos(u),c[1]+r[1]*math.sin(t_),c[2]+r[2]*math.cos(t_)*math.sin(u)))
    V.append((c[0],c[1]+r[1],c[2])); F=[(i*a+k,i*a+(k+1)%a,(i+1)*a+(k+1)%a,(i+1)*a+k) for i in range(m-1) for k in range(a)]+[((m-1)*a+k,(m-1)*a+(k+1)%a,m*a) for k in range(a)]; return mesh(n,V,F,slot,False,var)
L+=[bowl('mouth',(0,-.150,1.575),(.0375,.070,.033)),bowl('so1',(.041,-.142,1.676),(.0235,.030,.0175)),bowl('so2',(-.041,-.142,1.676),(.028,.034,.021)),bowl('nos',(0,-.166,1.628),(.014,.030,.016))]
# jezyk
L.append(tube('jezyk',[(0,-.105,1.560),(0,-.130,1.565),(.002,-.150,1.560),(.004,-.160,1.553)],[.010,.013,.012,.006],6,'FLESH',1.3,.2))
# oczy: jedno zamglone, drugie puste
def ball(n,c,r,slot,k=1):
    b=bmesh.new(); bmesh.ops.create_icosphere(b,subdivisions=2,radius=r); V=[np.array(v.co)+c for v in b.verts]; F=[[v.index for v in f.verts] for f in b.faces]; b.free(); return mesh(n,V,F,slot,True,.05)
eb=ball('eye',np.array([.0405,-.1400,1.6755]),.0128,'WHITE'); paint(eb,lambda c:np.hypot(c[:,0]-.0405,c[:,2]-1.676)<.0065,'IRIS',.04); L.append(eb)

# zeby: luk gorny i dolny, nierowne, czesci brak
def teeth(zc,up,yf,skip,seed):
    r=np.random.default_rng(seed); T=[]
    for i in range(-4,5):
        if i in skip: continue
        t=i*.0056; yy=yf+ (t/.030)**2*.020; H=.0125*(.75+.5*r.random()); tl=(r.random()-.5)*.35
        T.append(box(f't{zc}{i}',(t,yy,zc+(-1 if up else 1)*H/2),(1,(t/.03)*1.1,0),(0,1,0),(tl,0,-1 if up else 1),(.0050,.0045,H),'TEETH',1. ,.22) if True else None)
    V=[];n=9
    for k in range(n):
        t=-.027+.054*k/(n-1); yy=yf+(t/.030)**2*.020
        for a,b_ in((-.004,0),(-.004,.006),(.007,.006),(.007,0)): V.append((t,yy+a,zc+(1 if up else -1)*b_ -(0 if up else 0)))
    T.append(mesh('gum',V,[(k*4+j,k*4+(j+1)%4,(k+1)*4+(j+1)%4,(k+1)*4+j) for k in range(n-1) for j in range(4)],'FLESH',False,.2)); return T
L+=teeth(1.5935,True,-.1655,{2},3)+teeth(1.5605,False,-.1555,{-1,3},5)
extra=[o for o in L if o not in(h,)]; [weigh(o,Head=1.) for o in extra]
# kikut szyi (na pozniejsze sciecie) zostaje osobno; broda z krwia
paint(h,lambda c:(c[:,1]<-.10)&(c[:,2]<1.575)&(abs(c[:,0]+.004)<.030+.012*nz(c,60,3))&(nz(c,45,4)>-.18),'BLOOD',.2)
r=join('ZHead',L); print('HEAD',ntri(r)); palette(ZO+'zp.png'); bpy.ops.wm.save_as_mainfile(filepath=ZO+'head.blend')
