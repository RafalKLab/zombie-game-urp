# pelny zestaw zombie: python kitz.py -- M|F
exec(open('D:/UNITY/_zkit/zlib.py').read()); import time; T0=time.time()
G=sys.argv[-1]; FEM=G=='F'; bpy.ops.wm.open_mainfile(filepath=ZO+'rigged.blend')
def app(f):
    with bpy.data.libraries.load(ZO+f) as (a,b): b.objects=[n for n in a.objects if n[:2]==G+'_' and 'Beard' not in n and '_Hair' not in n and not n.endswith('_T')]
    for o in b.objects: bpy.context.scene.collection.objects.link(o)
app('kits.blend'); A,J=bones(); O=bpy.data.objects; OUT=[]
def done(o,name): o.name=name; o.data.name=name; OUT.append(o); return o
def ones(o): return np.ones(len(o.data.polygons),bool)
def nrm(o,it=5): n=np.empty(len(o.data.vertices)*3); o.data.vertices.foreach_get('normal',n); n=lap(n.reshape(-1,3),edges(o),it); return n/(np.linalg.norm(n,axis=1)[:,None]+1e-9)
def ball(n,c,r,slot,sub=2):
    b=bmesh.new(); bmesh.ops.create_icosphere(b,subdivisions=sub,radius=1); V=[np.array(v.co)*r+c for v in b.verts]; F=[[v.index for v in f.verts] for f in b.faces]; b.free(); return mesh(n,V,F,slot,True,.05)
def bowl(n,c,r,slot='GORE',a=12,m=5,var=.25):
    V=[]
    for i in range(m):
        t_=math.pi/2*i/m
        for k in range(a): u=2*math.pi*k/a; V.append((c[0]+r[0]*math.cos(t_)*math.cos(u),c[1]+r[1]*math.sin(t_),c[2]+r[2]*math.cos(t_)*math.sin(u)))
    V.append((c[0],c[1]+r[1],c[2])); return mesh(n,V,[(i*a+k,i*a+(k+1)%a,(i+1)*a+(k+1)%a,(i+1)*a+k) for i in range(m-1) for k in range(a)]+[((m-1)*a+k,(m-1)*a+(k+1)%a,m*a) for k in range(a)],slot,False,var)
def backplate(o):
    """plaska blacha na plecach zbroi odstawala od garbu jak koperta"""
    b=bm_(o); seen=set(); bad=[]
    for v in b.verts:
        if v in seen: continue
        st=[v]; c_=[]; seen.add(v)
        while st:
            a=st.pop(); c_.append(a)
            for e in a.link_edges:
                w=e.other_vert(a)
                if w not in seen: seen.add(w); st.append(w)
        if len(c_)<60 and min(a.co.y for a in c_)>.085 and np.mean([a.co.z for a in c_])>1.2: bad+=c_
    print('blacha',len(bad)); bmesh.ops.delete(b,geom=bad,context='VERTS'); put(b,o)
def scraps(o,least=14,low=False):
    """wyrzuca drobne skrawki wiszace przy rekawach"""
    b=bm_(o); seen=set(); bad=[]
    for v in b.verts:
        if v in seen: continue
        st=[v]; c_=[]; seen.add(v)
        while st:
            a=st.pop(); c_.append(a)
            for e in a.link_edges:
                w=e.other_vert(a)
                if w not in seen: seen.add(w); st.append(w)
        if len(c_)<least and (np.mean([a.co.z for a in c_])<(.45 if low else -9) or not low and abs(np.mean([a.co.x for a in c_]))>.20): bad+=c_
    bmesh.ops.delete(b,geom=bad,context='VERTS'); put(b,o)
def skin(o,fn):
    uv=o.data.uv_layers[0].data; c=cen(o); k=np.clip(fn(c)+rng.normal(0,.03,len(c)),0,1); s=slot_of(o)
    for f in o.data.polygons:
        if s[f.index]==99:
            for l in f.loop_indices: uv[l].uv=(.5/64,(32.5+31*k[f.index]*.8)/64)
# ================= GLOWY
EX,EZ,MZ,NZ,EY=(.038,1.6885,1.6145,1.642,-.1395) if FEM else (.0405,1.6760,1.5965,1.628,-.1400); SKC=np.array([-.060,-.080,1.762])
def lid(s,deg):
    """gorna powieka"""
    b=bmesh.new(); bmesh.ops.create_uvsphere(b,u_segments=10,v_segments=8,radius=.0140); a=math.radians(deg)
    bmesh.ops.bisect_plane(b,geom=b.verts[:]+b.edges[:]+b.faces[:],plane_co=(0,0,0),plane_no=Vector((0,-math.sin(a),-math.cos(a))),clear_outer=True); b.verts.index_update()
    V=[np.array(v.co)+np.array([s*EX,EY,EZ+.0022]) for v in b.verts]; F=[[v.index for v in q.verts] for q in b.faces]; b.free(); o=mesh('lid',V,F,'FLESH',True); o.data.uv_layers[0].data.foreach_set('uv',np.tile([.5/64,(32.5+31*.38)/64],len(o.data.loops))); return o
NT=bvh(O['ZBody'])
def head(idx,src,skull=0,eyes='ww',nose=0,cheek='',jaw=17,nojaw=0,flay=0,seed=0,sunk=1.):
    h=dup(f'{G}_Head_{src}','H'); killslot(h,lambda s:s in(1,14,15,16)); tri(h); E=edges(h); p=P(h); x,y,z=p.T; ax=abs(x); dm=MZ-1.5965
    g=lambda cx,cz,rx,rz:np.exp(-((ax-cx)/rx)**2-((z-cz)/rz)**2); fr=sm(-.03,-.09,y); d=np.zeros_like(p)
    d[:,1]+=fr*.017*g(EX,EZ+.002,.024,.020)-fr*.006*g(.034,EZ+.027,.034,.008); d[:,0]-=np.sign(x)*fr*.016*sunk*g(.062,1.612+dm,.026,.026); d[:,1]+=fr*.013*sunk*g(.052,1.612+dm,.020,.024)
    d[:,0]+=np.sign(x)*fr*.004*g(.066,1.650+dm*.7,.014,.010); d[:,1]-=fr*.005*g(.058,1.650+dm*.7,.016,.009); d[:,0]-=np.sign(x)*.006*np.exp(-((z-1.70)/.03)**2)*sm(.06,.09,ax)*sm(-.02,-.06,y); d[:,0]-=x*.10*sm(1.555,1.52,z); p=p+d
    w=sm(MZ+.002,MZ-.002,p[:,2])*sm(-.035,-.085,p[:,1])*sm(1.52,1.555+dm*.6,p[:,2]); a_=-math.radians(jaw); c_,s_=np.cos(a_*w),np.sin(a_*w); Y,Z=p[:,1]+.055,p[:,2]-1.630-dm; q=p.copy(); q[:,1]=-.055+Y*c_-Z*s_; q[:,2]=1.630+dm+Y*s_+Z*c_
    k_=(p[:,2]<1.590+dm)&(p[:,1]<-.15)
    if (q[k_][:,2]-p[k_][:,2]).mean()>0: c_,s_=np.cos(-a_*w),np.sin(-a_*w); q[:,1]=-.055+Y*c_-Z*s_; q[:,2]=1.630+dm+Y*s_+Z*c_
    # dol szyi lezy na barkach, a nie odstaje
    for i_ in np.where(q[:,2]<1.535)[0]:
        c_,n_,_,d_=NT.find_nearest(Vector(q[i_]))
        if d_<.10: w_=float(sm(1.535,1.500,q[i_,2])); q[i_]=q[i_]*(1-w_)+w_*(np.array(c_)+np.array(n_)*(-.007 if FEM else .0015))
    setP(h,q); W0=sm(MZ+.002,MZ-.002,p[:,2])*sm(-.035,-.085,p[:,1]); b=bm_(h); b.verts.ensure_lookup_table(); bmesh.ops.delete(b,geom=[f for f in b.faces if max(W0[v.index] for v in f.verts)-min(W0[v.index] for v in f.verts)>.45 and f.calc_center_median().y<-.10],context='FACES'); put(b,h)
    inner=dup('H','I'); mo=jaw/17.; mc=MZ-.0195*mo
    def comp(v):
        x,y,z=v.T; f=y<-.085; n=.10*nz(v,70,1+seed)+.05*nz(v,210,2+seed); N=np.full(len(v),9.)
        Dm=np.where(f,np.sqrt((x/.029)**2+((z-mc)/(.0235*mo+.001))**2)-1+n*1.2,9)
        De=np.where(f,np.minimum(np.sqrt(((x-EX)/(.0185*(1.18 if eyes[0]=='0' else 1)))**2+((z-EZ)/(.0125*(1.18 if eyes[0]=='0' else 1)))**2),np.sqrt(((x+EX)/(.0185*(1.18 if eyes[1]=='0' else 1)))**2+((z-EZ)/(.0125*(1.18 if eyes[1]=='0' else 1)))**2))-1+n*.5,9)
        Dn=np.where(f,np.sqrt((x/.0095)**2+((z-NZ)/.011)**2)-1+n*.3,9) if nose else N
        Ds=np.where(x<.02,np.sqrt(((x-SKC[0])/.036)**2+((y-SKC[1])/.070)**2+((z-SKC[2])/.040)**2)-1+n*3.2+.75*nz(v,24,9+seed),9) if skull else N
        Dc=N
        for c in cheek: s=1 if c=='L' else -1; Dc=np.minimum(Dc,np.where((x*s>0)&f,np.sqrt(((y+.128)/.026)**2+((z-1.592-dm)/.017)**2+((x*s-.055)/.04)**2)-1+n*2.6,9))
        Df=np.where((x*flay>.006)&(y<.02),np.sqrt(((x*flay-.055)/.052)**2+((y+.11)/.085)**2+((z-1.665-dm*.5)/.074)**2)-1+n*2.6+.5*nz(v,26,5+seed),9) if flay else N
        Dj=np.where((y<-.055)&(z>np.where(y<-.098,1.50,1.548)+dm),((z-MZ+.002)/.03)+n*1.0,9) if nojaw else N
        return Dm,De,Dn,Ds,Dc,Df,Dj
    holes=lambda v:np.min(comp(v),axis=0)
    refine(h,lambda c:abs(holes(c))<.35,.0050,4); cut(h,holes); c=cen(h); D=holes(c); uvset(h,D<.07,'GORE'); uvset(h,(D>=.07)&(D<.22),'FLESH',.14)
    setP(inner,P(inner)-nrm(inner,4)*.0075)
    def drop(c): Dm,De,Dn,Ds,Dc,Df,Dj=comp(c); keep=(Ds<.55)|(Dc<.5)|(Df<.4)|((Dj<.3)&(c[:,1]>-.10)&False); return ~keep|(np.min([Dm,De,Dn],axis=0)<(.12 if flay else .0))|(c[:,2]<1.52)|(Dj<.0)
    kill(inner,drop); L=[h]
    if len(inner.data.polygons)>4:
        bn=lambda c:(comp(c)[3]<.6)|(comp(c)[5]<.6); crk=lambda c:(c[:,2]>1.72)&((abs(c[:,1]+.085+.35*(c[:,2]-1.765)+.022*nz(c,40,17))<.0032)|(abs(c[:,2]-1.768-.022*nz(c,45,18))<.0026)&(c[:,1]>-.085))
        refine(inner,lambda c:crk(c)|(bn(c)&(holes(c)<.1)),.007,3); uvset(inner,ones(inner),'FLESH',.25); paint(inner,bn,'BONE',.12); paint(inner,lambda c:bn(c)&(holes(c)>-.16),'FLESH',.2); paint(inner,lambda c:bn(c)&(nz(c,40,19)>.33),'BLOOD',.25)
        if skull: paint(inner,crk,'GORE',.2)
        dec(inner,1200 if flay else 850); L.append(inner)
    else: bpy.data.objects.remove(inner)
    paint(h,lambda c:(c[:,1]<-.10)&(c[:,2]<MZ-.0215)&(abs(c[:,0]+.004)<.030+.012*nz(c,60,3+seed))&(nz(c,45,4+seed)>-.18),'BLOOD',.2)
    dec(h,3300); [flat(o) for o in L]
    if nojaw:
        L.append(ball('gardlo',np.array([0,-.070,1.560+dm]),np.array([.047,.040,.040]),'FLESH')); g_=L[-1]; pg=P(g_); setP(g_,pg*[1,1,1]+np.stack([nz(pg,45,60+k) for k in range(3)],1)*.022); uvset(g_,ones(g_),'GORE',.4); paint(g_,lambda c:nz(c,40,64)>.05,'FLESH',.35); flat(L[-1]); L.append(tube('jezyk',[(0,-.105,1.580+dm),(.002,-.135,1.578+dm),(.006,-.150,1.556+dm),(.010,-.150,1.528+dm),(.009,-.145,1.510+dm)],[.012,.015,.014,.012,.005],6,'BLOOD',1.35,.2,1.25))
        for s in(1,-1): L.append(tube('zuchwa',[(s*.062,-.045,1.602+dm),(s*.058,-.062,1.575+dm),(s*.054,-.080,1.564+dm)],[.008,.009,.003],5,'BONE'))
    else: L+=[bowl('mouth',(0,-.150,mc-.002),(.0375,.070,.033*mo)),tube('jezyk',[(0,-.105,MZ-.036*mo),(0,-.130,MZ-.031*mo),(.002,-.150,MZ-.036*mo),(.004,-.160,MZ-.043*mo)],[.010,.013,.012,.006],6,'FLESH',1.3,.2)]
    if nojaw: L.append(bowl('mouth',(0,-.145,MZ-.006),(.036,.060,.016)))
    for s,e in((1,eyes[0]),(-1,eyes[1])):
        k=1.15 if e=='0' else 1.; L.append(bowl('so',(s*EX,-.142,EZ),(.0235*k,.030*k,.0175*k)))
        if e=='w': eb=ball('eye',np.array([s*EX,EY,EZ-.0005]),.0128,'WHITE'); paint(eb,lambda c:np.hypot(c[:,0]-s*EX,c[:,2]-EZ)<.0070,'IRIS',.04); L.append(eb); L.append(lid(s,(14,24,4,20,30)[(seed//11+(s<0)*2)%5]))
    if nose: L.append(bowl('nos',(0,-.166,NZ),(.014,.030,.016)))
    ty=-.1615 if FEM else -.1655
    def teeth(zc,up,yf,skip,sd):
        r=np.random.default_rng(sd)
        for i in range(-4,5):
            if i in skip: continue
            t=i*.0056; H=.0125*(.75+.5*r.random()); L.append(box('t',(t,yf+(t/.030)**2*.020,zc+(-1 if up else 1)*H/2),(1,(t/.03)*1.1,0),(0,1,0),((r.random()-.5)*.35,0,-1 if up else 1),(.0050,.0045,H),'TEETH',1.,.22))
        V=[];n=9
        for k in range(n):
            t=-.027+.054*k/(n-1); yy=yf+(t/.030)**2*.020
            for a,b_ in((-.004,0),(-.004,.006),(.007,.006),(.007,0)): V.append((t,yy+a,zc+(1 if up else -1)*b_))
        L.append(mesh('gum',V,[(k*4+j,k*4+(j+1)%4,(k+1)*4+(j+1)%4,(k+1)*4+j) for k in range(n-1) for j in range(4)],'FLESH',False,.2))
    r=np.random.default_rng(seed+3); teeth(MZ-.003,True,ty,set(r.choice(range(-4,5),1+seed%2)),3+seed)
    if not nojaw: teeth(MZ-.003-.033*mo,False,ty+.010,set(r.choice(range(-4,5),2)),5+seed)
    [weigh(o,Head=1.) for o in L[1:]]
    uvh=h.data.uv_layers[0].data; ch=cen(h); s0=slot_of(h); n1,n2=nz(ch,22,34),nz(ch,14,35+seed); k=np.clip(.95*sm(1.715,1.75,ch[:,2]+.35*np.maximum(ch[:,1]+.09,0))*(.65+.9*n1),0,.95); e_=np.exp(-((abs(ch[:,0])-EX)/.030)**2-((ch[:,2]-EZ+.004)/.022)**2)*(ch[:,1]<-.09); K=np.maximum(k*.75,np.maximum(e_*.6,np.clip(n2-.10,0,.5)*.9))
    for f in h.data.polygons:
        if s0[f.index]==99:
            for l in f.loop_indices: u,v=uvh[l].uv; uvh[l].uv=(u,min(63.5/64,max(v,(32.5+31*K[f.index])/64)))
    return done(join('H',L),f'Head_{idx}')
HC=[dict(src=1,skull=1,eyes='w0',nose=1,cheek='L',seed=0),dict(src=7 if not FEM else 4,nojaw=1,eyes='ww',jaw=4,seed=11,sunk=.6),dict(src=4 if not FEM else 7,eyes='00',nose=1,jaw=21,cheek='',seed=22,sunk=1.5),dict(src=5 if not FEM else 3,flay=1,eyes='0w',nose=1,jaw=13,seed=33),dict(src=3 if not FEM else 5,eyes='ww',cheek='R',jaw=11,seed=44,sunk=.7)]
HD=[head(i+1,**c) for i,c in enumerate(HC)]; print('GLOWY',[ntri(h) for h in HD],round(time.time()-T0,1))
# ================= WLOSY (cienkie strakki)
base=dup(f'{G}_Head_1','hb'); killslot(base,lambda s:s in(1,14,15,16)); ht=bvh(base)
def hair(idx,n,ln,wd,sd,front=1.,down=.62,side=0,z0=1.70,bald=.12):
    rr=np.random.default_rng(sd); SX=[]; tryn=0
    while len(SX)<n and tryn<4000:
        tryn+=1; a=rr.uniform(-math.pi,math.pi); e=rr.uniform(.12,1.35); d=np.array([math.sin(a)*math.cos(e),math.cos(a)*math.cos(e),math.sin(e)]); h_=ht.ray_cast(Vector(np.array([0,-.055,1.70])+d*.3),Vector(-d),.3)
        if h_[0] is None: continue
        q=np.array(h_[0])
        if np.sqrt(((q-SKC)/[.047,.085,.052])@((q-SKC)/[.047,.085,.052]))<1.12 or (q[1]<-.10 and q[2]<1.745) or q[2]<z0 or nz(q,16,33+sd)[0]<-bald: continue
        L_=rr.uniform(*ln)*(1.25 if q[1]>-.02 else .8*front); m_=7 if L_>.16 else 6; pt=[];nn=[]; out=q*[1,1,0]-[0,-.055,0]; dr=out/np.linalg.norm(out)*.8+np.array([rr.normal(0,.35)+side,rr.normal(0,.2),-.55]); p_=q
        for k in range(m_):
            c,nn_,_,_=ht.find_nearest(Vector(p_)); c=np.array(c); N=np.array(nn_); s_=(p_-c)@N; g_=.0015+.0050*math.sin(math.pi*k/(m_-1))+.004*k/(m_-1)
            if s_<.03 and (s_<g_ or k<4): p_=c+N*g_
            pt.append(p_.copy()); nn.append(N); dr=dr*.72+np.array([rr.normal(0,.12)+side*.4,rr.normal(0,.12),-down]); dr/=np.linalg.norm(dr); p_=p_+dr*L_/(m_-1)
        if any(v[1]<-.125 and v[2]<EZ+.028 for v in pt): continue
        w0=rr.uniform(*wd); V=[]
        for k in range(m_):
            t_=pt[min(k+1,m_-1)]-pt[max(k-1,0)]; s_=np.cross(t_,nn[k]); s_/=np.linalg.norm(s_)+1e-9; w=w0*(1.15-.95*k/(m_-1)); V+=[pt[k]-s_*w,pt[k]+nn[k]*w*.55,pt[k]+s_*w]
        SX.append(mesh('wl',V,[(k*3+u,k*3+u+1,k*3+u+4,k*3+u+3) for k in range(m_-1) for u in(0,1)],'HAIR',False,.18))
    o=join('hr',SX); weigh(o,Head=1.); return done(o,f'Hair_{idx}')
if FEM: HR=[hair(1,85,(.16,.26),(.005,.009),5),hair(2,85,(.09,.14),(.005,.010),6),hair(3,40,(.18,.30),(.004,.007),7),hair(4,95,(.05,.10),(.005,.010),8,down=.3),hair(5,75,(.14,.24),(.005,.009),9,side=.5)]
else: HR=[hair(1,74,(.05,.13),(.004,.0085),5),hair(2,95,(.022,.045),(.004,.008),6,z0=1.71),hair(3,30,(.09,.17),(.003,.006),7),hair(4,80,(.05,.09),(.005,.009),8,side=.7),hair(5,70,(.13,.22),(.005,.009),9)]
print('WLOSY',[ntri(h) for h in HR],round(time.time()-T0,1))
# ================= CIALO
body=O['ZBody']; body.parent=None; body.modifiers.clear(); kill(body,lambda c:c[:,2]>1.62); cut(body,lambda v:1.496-v[:,2] if FEM else np.maximum(1.496-v[:,2],np.hypot(v[:,0],v[:,1]+.034)-.080))
AX={s:(J[n+'Hand']-J[n+'ForeArm'],J[n+'ForeArm'],J[n+'Hand'],J[n+'Arm']) for s,n in((1,'Left'),(-1,'Right'))}
for s in(1,-1): f_=AX[s][0]/np.linalg.norm(AX[s][0]); cut(body,lambda v:np.where(v[:,0]*s>.25,-((v-AX[s][2])@f_)-.012,1.))
p=P(body)
def prof(v,s):
    f_=AX[s][0]/np.linalg.norm(AX[s][0]); d=v-AX[s][2]; a=d@f_; R_=np.linalg.norm(d-np.outer(a,f_),axis=1); m=(v[:,0]*s>.22)&(R_<.12); return a,R_,m
hp=P(O[f'{G}_Hands'])
for nm_,v in(('cialo',p),('dlon',hp)):
    a,R_,m=prof(v,1); print('PROF',nm_,' '.join(f'{q:.2f}:{R_[m&(abs(a-q)<.006)].mean():.3f}/{R_[m&(abs(a-q)<.006)].max():.3f}' for q in np.arange(-.20,.021,.02) if (m&(abs(a-q)<.006)).any()))
for s in(1,-1):
    a,R_,m=prof(hp,s); f_=AX[s][0]/np.linalg.norm(AX[s][0]); lim=np.interp(a,[-.10,-.075,-.05,-.03,.0,.012] if FEM else [-.088,-.074,-.052,-.03,.0,.012],[.023,.0255,.031,.032,.040,.09] if FEM else [.015,.022,.030,.033,.040,.09]); q_=hp-AX[s][2]; ra=q_-np.outer(a,f_); hp=np.where((m&(R_>lim))[:,None],AX[s][2]+np.outer(a,f_)+ra*(lim/np.maximum(R_,1e-6))[:,None],hp)
setP(O[f'{G}_Hands'],hp)
a,R_,m=prof(hp,1); print('PROF po',' '.join(f'{q:.2f}:{R_[m&(abs(a-q)<.011)].mean():.3f}/{R_[m&(abs(a-q)<.011)].max():.3f}' for q in np.arange(-.20,.021,.02) if (m&(abs(a-q)<.011)).any()))
for s in(1,-1):
    a,R_,m=prof(p,s); f_=AX[s][0]/np.linalg.norm(AX[s][0]); lim=np.interp(a,[-.115,-.065,-.035],[.045,.0285,.012]); q_=p-AX[s][2]; ra=q_-np.outer(a,f_); p=np.where((m&(a>-.115)&(R_>lim))[:,None],AX[s][2]+np.outer(a,f_)+ra*(lim/np.maximum(R_,1e-6))[:,None],p)
# u kobiet nogawki i buty stoja wezej niz noga: golen ze stopa idzie w ich os
def legsh(z,sd): return np.stack([-sd*np.interp(z,[.14,.22,.26,.34,.50,.62,.74],[.052,.046,.042,.031,.029,.018,0]),-np.interp(z,[.14,.22,.26,.34,.50,.62,.74],[.028,.018,.014,.014,.022,.010,0]),0*z],1)
if FEM: p=p+np.where((abs(p[:,0])<.30)[:,None],legsh(p[:,2],np.sign(p[:,0])),0)
setP(body,p)
def armpos(v,s):
    e=AX[s][1]; u=e-AX[s][3]; u=u/np.linalg.norm(u)
    def seg(a,b): ab=b-a; k=np.clip(((v-a)@ab)/(ab@ab),0,1); return np.linalg.norm(v-a-k[:,None]*ab,axis=1)
    return np.where((v[:,0]*s>.15)&(np.minimum(seg(AX[s][3],e),seg(e,AX[s][2]))<.075),(v-e)@u+.085,-1.)   # >0 = ta reka ponizej polowy ramienia
# cialo zawsze pod ubraniem
Eb=edges(body); CL=[f'{G}_Top_{i}' for i in((18,7,9,2,21,10) if FEM else (7,8,9,2))]+[f'{G}_Pants_{i}' for i in((11,1,12,13,14) if FEM else (5,1,7))]
for nm_ in CL:
    k_=dup(nm_,'cl'); killslot(k_,lambda s:s in(99,10,11,12,3,13)); T_=bvh(k_); pc=P(k_); lo_,hi_=pc[:,2].min()+.01,min(pc[:,2].max()-.01,1.47 if FEM else 1.52)
    for it in range(3):
        dv=np.zeros(len(p))
        nb=nrm(body,3)
        ar_=np.maximum(armpos(p,1),armpos(p,-1)); am=ar_>-.10; lg=(p[:,2]<.88)
        for i_ in np.where((p[:,2]>lo_)&(p[:,2]<hi_)&(p[:,2]>(.54 if FEM else 0))&(ar_<.03))[0]:
            D_=.026 if am[i_] or p[i_,2]<.56 else .045 if lg[i_] else .060; v=Vector(p[i_]); n_=Vector(nb[i_]); o_=v-n_*D_; left=D_+.008; gone=0.
            for _ in range(4):
                h_=T_.ray_cast(o_,n_,left)
                if h_[0] is None: break
                gone+=h_[3]
                if h_[1].dot(n_)>.35: dv[i_]=max(0,D_+.007-gone); break
                gone+=.0005; o_=h_[0]+n_*.0005; left-=h_[3]+.0005
        dv=np.minimum(dv,.045)*sm(.03,-.05,ar_); sm_=lap(dv[:,None],Eb,3)[:,0]; dv=np.maximum(dv,sm_); p=p-nb*dv[:,None]; setP(body,p)
        if (dv>.004).sum()<20: break
    print('pod',nm_,it,(dv>.004).sum()); bpy.data.objects.remove(k_)
if FEM:
    CT_=[]
    for nm_ in ('F_Pants_11','F_Pants_12','F_Pants_13','F_Pants_14','F_Pants_1','F_Pants_15'):
        if nm_ in O: k_=dup(nm_,'cl'); killslot(k_,lambda s:s==99); CT_.append(bvh(k_)); bpy.data.objects.remove(k_)
    p=P(body); nc=0
    for n_,sd_ in(('Left',1),('Right',-1)):
        k0,k1=J[n_+'Leg'],J[n_+'Foot']; ab=k1-k0
        for i_ in np.where((p[:,0]*sd_>0)&(p[:,2]<.60)&(p[:,2]>.15))[0]:
            u_=np.clip(((p[i_]-k0)@ab)/(ab@ab),-.3,1.1); q0=k0+ab*u_; q0=q0+legsh(q0[2:3],sd_)[0]; d_=p[i_]-q0; R0=np.linalg.norm(d_); d_=d_/R0; hs=[h_[3] for T_ in CT_ for h_ in(T_.ray_cast(Vector(q0),Vector(d_),.12),) if h_[0] is not None and h_[3]>.014]
            if hs and R0>min(hs)-.006: p[i_]=q0+d_*max(.010,min(hs)-.006); nc+=1
    setP(body,p); print('lydki pod nogawke',nc)
full=dup('ZBody','full'); tree0=bvh(full); pb=P(full); kd=KDTree(len(pb)); [kd.insert(v,i) for i,v in enumerate(pb)]; kd.balance(); dec(body,3000)
def near(o,skip=()):
    gn=[g.name for g in full.vertex_groups]; o.vertex_groups.clear(); GG={}
    for i,v in enumerate(P(o)):
        for g in full.data.vertices[kd.find(v)[1]].groups:
            if g.weight>.02:
                n=gn[g.group]
                if any(k in n for k in skip): continue
                if n not in GG: GG[n]=o.vertex_groups.new(name=n)
                GG[n].add([i],g.weight,'REPLACE')
def part(o,fn,name): k=dup(o.name,name); cut(k,fn); return k
sk0=lambda c:.18+.55*np.clip(nz(c,9,2),0,1)+.3*sm(.35,0,c[:,2])
trunk=part(body,lambda v:-np.maximum(armpos(v,1),armpos(v,-1)),'trunk'); legcut=.135; cut(trunk,lambda v:v[:,2]-legcut)
feet={s:part(body,lambda v,s=s:np.minimum(legcut-v[:,2],v[:,0]*s),f'foot{s}') for s in(1,-1)}; arms={s:part(body,lambda v,s=s:armpos(v,s),f'arm{s}') for s in(1,-1)}
for s in(1,-1): skin(feet[s],lambda c:.45); paint(feet[s],lambda c:nz(c,22,62)>.18,'BLOOD',.2); paint(feet[s],lambda c:nz(c,25,63)>.02,'DIRT',.2)
WC=[None,([.075,-.10,1.165],[.075,.095,.092]),([.0,-.125,1.110],[.082,.080,.072]),([.105,-.035,1.450],[.052,.075,.050]),([-.045,.095,1.270],[.080,.075,.100])]
def wound(i,v,k=1.):
    if WC[i] is None: return np.full(len(v),9.)
    c,r=WC[i]; return np.linalg.norm((v-np.array(c))/(np.array(r)*k),axis=1)-1+1.6*(.10*nz(v,28,4+i)+.06*nz(v,80,5+i))
def rib(z0,a0,a1,rad=.0098,n=11,dp=.0075,sl=.026,tilt=0.):
    pt=[]
    for a in np.linspace(a0,a1,n):
        z1=z0-tilt*((a-a0)/(a1-a0+1e-9))**1.3
        d=np.array([math.sin(math.radians(a)),-math.cos(math.radians(a)),0]); c0=np.array([.0,-.01,z1+sl*sm(0,75,abs(a) if abs(a)<90 else 180-abs(a))]); hit=tree0.ray_cast(Vector(c0+d*.4),Vector(-d),.4)
        if hit[0] is not None: pt.append(np.array(hit[0])-d*dp)
    return tube('rib',pt,[rad*.85]+[rad]*(len(pt)-2)+[rad*.85],6,'BONE',.8,.14)
def bodyw(i):
    b=dup('trunk','b'); skin(b,sk0); L=[]
    refine(b,lambda c:(c[:,0]<0)&(abs(c[:,2]-.53)<.09)&(c[:,1]<.02),.018,3)
    paint(b,lambda c:np.where((c[:,0]<0)&(c[:,1]<0),np.hypot((c[:,0]+.135)/.045,(c[:,2]-.53)/.05),9)+nz(c,30,61)<1,'FLESH',.3); refine(b,lambda c:(c[:,0]>0)&(c[:,2]<.32),.030,1); paint(b,lambda c:(c[:,0]>0)&(c[:,2]<.32)&(nz(c,22,62)>.18),'BLOOD',.2)
    if i:
        fw=lambda v:wound(i,v); refine(b,lambda c:abs(fw(c))<.4,.012,4); cut(b,fw); c=cen(b); D=fw(c); uvset(b,D<.05,'GORE'); uvset(b,(D>=.05)&(D<.20),'FLESH',.15)
        inn=dup('full','inn'); dep=.010 if i==3 else .012; setP(inn,P(inn)-nrm(inn,6)*(dep+(.010 if i==3 else .030)*sm(.5,-.3,fw(P(inn))))[:,None]); kill(inn,lambda c:fw(c)>.9); dec(inn,420); uvset(inn,ones(inn),'GORE',.3); paint(inn,lambda c:nz(c,30,36)>(-.15 if i==3 else .1),'FLESH',.3,.75); L.append(inn)
        if i==1: L+=[rib(1.238,-22,78),rib(1.202,-22,78),rib(1.166,-22,78),rib(1.130,-22,20,n=6)]
        if i==2: L+=[rib(1.185,-60,-22,n=6),rib(1.185,22,60,n=6)]
        if i==4:
            L+=[rib(z,a,b_,rad=.0082,n=8,sl=0,dp=.003,tilt=tl) for z,a,b_,tl in((1.365,184,236,.030),(1.330,183,243,.038),(1.294,184,212,.016),(1.262,183,240,.044),(1.226,185,230,.036))]; L=[o for o in L if ntri(o)>10]
            for z in np.arange(1.19,1.36,.026): h_=tree0.ray_cast(Vector((0,.5,z)),Vector((0,-1,0)),1)[0]; L.append(box('kr',np.array(h_)+[0,-.012,0],(1,0,0),(0,1,0),(0,0,1),(.026,.022,.019),'BONE',.8))
        if i==3:
            for (a,b_) in(((.045,-.075,1.470),(.140,-.030,1.482)),): 
                pt=[np.array(a)+(np.array(b_)-np.array(a))*t for t in np.linspace(0,1,5)]; pt=[np.array(tree0.find_nearest(Vector(q))[0])-np.array(tree0.find_nearest(Vector(q))[1])*.006 for q in pt]; L.append(tube('obojczyk',pt,.0095,6,'BONE'))
        if i in(1,2):
            c0,x0=((WC[i][0][0]-.005,1.105),0) if i==1 else ((0,1.105),0); g0=np.array(tree0.ray_cast(Vector((c0[0],-.5,c0[1])),Vector((0,1,0)),1)[0])
            pt=[g0+[(.030 if i==1 else .045)*math.sin(t*2.3),-.004-.010*math.sin(t*1.3)**2,.012-.0105*t] for t in np.linspace(0,6,16)]; L.append(tube('guts',pt,[.009]+[.0125]*14+[.007],6,'BLOOD',1.,.25,1.3))
            if i==2: 
                pt=[g0+[.028+.012*math.sin(t*2),-.022-.020*math.sin(min(t,1.6)),.010-.030*t] for t in np.linspace(0,5.2,11)]; L.append(tube('guts2',pt,[.009]+[.0125]*9+[.006],6,'FLESH',1.,.25))
                pt=[g0+[-.035+.010*math.sin(t*2.6),-.016-.020*math.sin(min(t,1.6)),.010-.026*t] for t in np.linspace(0,4,9)]; L.append(tube('guts3',pt,[.009]+[.0115]*7+[.006],6,'BLOOD',1.,.25,1.3))
        [near(o) for o in L]
    flat(b); return done(join('b',[b]+L),f'Wound_{i}')
BD=[bodyw(i) for i in range(5)]; print('CIALA',[ntri(o) for o in BD],round(time.time()-T0,1))
# ================= RECE
hn=O[f'{G}_Hands']; dec(hn,1100); skin(hn,lambda c:.35+.4*sm(.95,.86,c[:,2])); paint(hn,lambda c:c[:,2]+.03*nz(c,40,81)<.915,'BLOOD',.3)
hand={s:part(hn,lambda v,s=s:v[:,0]*s,f'hand{s}') for s in(1,-1)}
def cap(o): [flat(o)]; return o
def armv(s,kind):
    a=dup(f'arm{s}','a'); skin(a,sk0); fa,e,w_,_=AX[s]; LF=np.linalg.norm(fa); fa=fa/LF; sd=np.cross(fa,[0,1,0]); sd/=np.linalg.norm(sd); n=('Left' if s==1 else 'Right'); L=[a]
    if kind=='ok':
        paint(a,lambda c:nz(c,26,70+s)>.30,'BLOOD',.2); hh=dup(f'hand{s}','hh'); return [a,hh]
    if kind=='cut':
        CT=e+fa*LF*.42; st=lambda v:-((v-CT)@fa+nz(v,60,8)*.010); refine(a,lambda c:abs(st(c))<.03,.010,4); cut(a,st); kill(a,lambda c:((c-CT)@fa>.02)); c=cen(a); D=st(c); uvset(a,D<.007,'GORE'); uvset(a,(D>=.007)&(D<.022+.02*nz(c,40,2)),'FLESH',.18); uvset(a,(D>=.022)&(D<.10)&(nz(c,38,6)>.12),'BLOOD',.2)
        for k,(q,L_) in enumerate(((1,.095),(-1,.045))): b0=CT-fa*.030+sd*q*.013; L.append(tube('kosc',[b0,b0+fa*(L_*.6),b0+fa*L_*.9,b0+fa*(L_+.012)+sd*q*.004],[.0115,.0095,.0115,.0015],6,'BONE',1,.14))
        w2=np.cross(fa,sd); hs=[CT-fa*.006+(sd*math.cos(u)+w2*math.sin(u))*(.030+.004*(k%2)) for k,u in enumerate(np.linspace(0,2*math.pi,14,endpoint=False))]; L.append(mesh('mieso',[CT-fa*.014]+hs,[(0,1+k,1+(k+1)%14) for k in range(14)],'FLESH',False,.35)); [weigh(o,**{n+'ForeArm':1.}) for o in L[1:]]; return L
    # obgryzione przedramie: kosci, a dlon jeszcze wisi
    M=e+fa*LF*.52; fl=lambda v:abs((v-M)@fa)/(LF*.27)-1+.35*nz(v,45,9)+np.where((v[:,0]*s>.2)&(abs((v-M)@fa)<LF*.7),0,9); refine(a,lambda c:abs(fl(c))<.35,.011,4); cut(a,fl); c=cen(a); D=fl(c); uvset(a,D<.08,'GORE'); uvset(a,(D>=.08)&(D<.30),'FLESH',.2)
    for q in(1,-1): L.append(tube('kosc',[M+fa*LF*t+sd*q*(.011+.004*math.cos(t*4)) for t in(-.36,-.2,0,.2,.36)],[.011,.009,.0085,.009,.011],6,'BONE',1,.14))
    w2=np.cross(fa,sd); L.append(tube('sciegno',[M+fa*LF*t+w2*.008*math.cos(t*5) for t in(-.36,-.1,.15,.36)],[.012,.006,.005,.011],5,'FLESH',1,.3)); [weigh(o,**{n+'ForeArm':1.}) for o in L[1:]]; L.append(dup(f'hand{s}','hh')); return L
for i,(l,r) in enumerate((('ok','ok'),('cut','ok'),('ok','cut'),('cut','cut'),('gnaw','ok'),('ok','gnaw'))): done(join('ar',armv(1,l)+armv(-1,r)),f'Arms_{i}')
print('RECE',[ntri(o) for o in OUT if o.name.startswith('Arms')],round(time.time()-T0,1))
# ================= GORY
def sleeve(v):
    D=np.full(len(v),9.)
    for s in(1,-1): fa,e,_,_=AX[s]; LF=np.linalg.norm(fa); fa=fa/LF; D=np.minimum(D,np.where((v[:,0]*s>.24)&(v[:,2]<1.36),-((v-e)@fa-LF*.20+.040*nz(v,20,15+s)+.02*nz(v,70,16)),9)/.05)
    return D
CMP={1:lambda p:0}
def top(idx,src,extra=None,budget=2300):
    o=dup(f'{G}_Top_{src}','t'); s0=slot_of(o); killslot(o,lambda s:s==99); backplate(o) if src==14 else 0; s0=slot_of(o); tri(o); lo=P(o)[:,2].min(); dec(o,4600 if src==14 else 2600); budget=3200 if src==14 else budget
    # luzne ozdoby przy nadgarstkach
    kill(o,lambda c:sleeve(c)<-.9); hem=lo+.030
    if extra=='gown':
        tp=bvh(o); V=[];n=22;zz=np.linspace(1.10,.60,8)
        for z in zz:
            t=(1.10-z)/.5
            for k in range(n): u=2*math.pi*k/n; V.append((math.sin(u)*(.186+.060*t)*(1+.03*(k%2)),-.022-math.cos(u)*(.158+.055*t)*(1+.03*(k%2)),z))
        sk_=mesh('sk',V,[(i*n+k,i*n+(k+1)%n,(i+1)*n+(k+1)%n,(i+1)*n+k) for i in range(7) for k in range(n)],'TOP',False,.10); v=P(sk_); wl=np.clip(.5+v[:,0]/.18,0,1); dp=sm(1.02,.80,v[:,2])*.85; g=[sk_.vertex_groups.new(name=BN+x) for x in('Hips','LeftUpLeg','RightUpLeg')]
        for i_ in range(len(v)): g[0].add([i_],float(1-dp[i_]),'REPLACE'); g[1].add([i_],float(dp[i_]*wl[i_]),'REPLACE'); g[2].add([i_],float(dp[i_]*(1-wl[i_])),'REPLACE')
        cut(o,lambda v:v[:,2]-1.07); o=join('t',[o,sk_]); hem=.66; uvset(o,ones(o),'TOP',.08)
    ap=None
    if extra=='apron':
        tp=bvh(o); pp=bvh(O[f'{G}_Pants_1']); V=[];nx=9;zz=np.linspace(1.40,.66,13); yl=None
        for z in zz:
            hw=.095 if z>1.27 else .095+.090*sm(1.27,1.18,z); row=[]
            for x in np.linspace(-hw,hw,nx):
                hs=[h_[0].y for h_ in(tp.ray_cast(Vector((x,-.6,z)),Vector((0,1,0)),.62),pp.ray_cast(Vector((x,-.6,z)),Vector((0,1,0)),.62)) if h_[0] is not None]; row.append(min(hs) if hs else -.10)
            row=np.array(row); row=np.minimum(row,np.convolve(np.pad(row,1,mode='edge'),[.25,.5,.25],'valid')); row=row if yl is None else np.minimum(row,yl+.012); yl=row; V+=[(x,y-.012,z) for x,y in zip(np.linspace(-hw,hw,nx),row)]
        V=[(x+rng.normal(0,.005)*(abs(x)<.08),y,z_+rng.normal(0,.007)) for x,y,z_ in V]; ap=mesh('ap',V,[(i*nx+k,i*nx+k+1,(i+1)*nx+k+1,(i+1)*nx+k) for i in range(12) for k in range(nx-1)],'SHIRT',False,.10); near(ap,('Arm','Hand','Shoulder')); v=P(ap)
        for s in(1,-1):
            c0=v[0 if s<0 else nx-1]; pt=[c0,(s*.085,-.130,1.455),(s*.070,-.045,1.515),(s*.055,.030,1.520)]; st_=tube('pas',pt,.010,5,'LEATH',1.4); weigh(st_,Spine2=1.); ap=join('ap',[ap,st_])
        for s in(1,-1): c0=v[5*nx+(0 if s<0 else nx-1)]; pt=[c0]+[np.array(tp.ray_cast(Vector((math.sin(a)*.5,-math.cos(a)*.5,c0[2])),Vector((-math.sin(a),math.cos(a),0)),.5)[0])*[1.05,1.05,1] for a in(s*1.4,s*2.0,s*2.9)]; st_=tube('pas',pt,.010,5,'LEATH',1.4); near(st_,('Arm','Hand','Shoulder')); ap=join('ap',[ap,st_])
    p=P(o); k=sm(1.462,1.492,p[:,2])*(np.hypot(p[:,0],p[:,1]+.03)<.16); p[:,0]*=1-.15*k; p[:,1]=-.030+(p[:,1]+.030)*(1-.15*k); setP(o,p)
    def tear(i,v):
        x,y,z=v.T; n=.10*nz(v,30,11+idx)+.07*nz(v,95,12+idx); D=np.minimum(sleeve(v),(z-(hem+.055*nz(v,14,13+idx)+.020*nz(v,60,14)))/.05)
        if i: D=np.minimum(D,wound(i,v,1.38))
        if not FEM and i!=3: D=np.minimum(D,np.where((x<-.06)&(y<0),np.sqrt(((x+.115)/.055)**2+((z-1.385+.35*(x+.115))/.014)**2)-1+n*3,9))
        sx=1 if idx%2 else -1
        if i!=4:
            for k_ in(-1,0,1):
                u_=(x+sx*.02)*.80-(z-1.27)*.60*sx; w_=(x+sx*.02)*.60*sx+(z-1.27)*.80-k_*.036; D=np.minimum(D,np.where((y>0)&(abs(x)<.2),np.sqrt((u_/(.070-.014*abs(k_)))**2+(w_/.0085)**2)-1+n*3.,9))
        return D
    def stain(i,c):
        a=np.where(c[:,1]<0,np.hypot(c[:,0]/.075,(c[:,2]-1.44)/.10),9)
        if i: w=np.array(WC[i][0]); d=c-w-np.array([0,0,-.06]); a=np.minimum(a,np.sqrt((d[:,0]/.125)**2+(d[:,1]/.15)**2+(d[:,2]/.17)**2))
        return a+.9*nz(c,16,21+idx)+.45*nz(c,55,22)
    if ap: refine(ap,lambda c:abs(np.hypot(c[:,0]/.12,(c[:,2]-1.05)/.26)+.9*nz(c,14,77)-.95)<.4,.030,2); paint(ap,lambda c:np.hypot(c[:,0]/.12,(c[:,2]-1.05)/.26)+.9*nz(c,14,77)+.5*nz(c,50,78)<.95,'BLOOD',.25,.85); refine(ap,lambda c:c[:,2]<.72,.02,2); cut(ap,lambda v:(v[:,2]-.685-.05*nz(v,16,79))/.05)
    R=[]
    for i in range(5):
        q=dup(o.name,'q'); refine(q,lambda c:tear(i,c)<.6,.020,4); cut(q,lambda v:tear(i,v)); refine(q,lambda c:abs(stain(i,c)-1.15)<.55,.028,2); c=cen(q); s_=stain(i,c)
        dd=nz(c,8,31+idx)+.35*nz(c,40,32); uvset(q,dd>.20,'TOPD',.18); uvset(q,s_<1.22,'TOPB2',.22,.9); uvset(q,s_<.95,'TOPB',.22,.9)
        if i: t_=tear(i,c); uvset(q,(t_<.20)&(wound(i,c)<1.2),'GORE',.3)
        scraps(q); dec(q,budget); flat(q)
        if ap: 
            a2=dup('ap','a2'); 
            if i in(1,2,3): refine(a2,lambda c:wound(i,c,1.25)<.5,.018,3); cut(a2,lambda v:wound(i,v,1.25)); paint(a2,lambda c:wound(i,c,1.25)<.25,'GORE',.3)
            flat(a2); q=join('q',[q,a2])
        done(q,f'Top_{idx}_{i}'); R.append(ntri(q))
    if ap: bpy.data.objects.remove(ap)
    bpy.data.objects.remove(o); return R
TS=[(7,None),(9,None),(2,None),(1,None),(10,None),(15,None),(19,None),(21,None),(7,'gown')] if FEM else [(7,None),(9,None),(8,None),(2,None),(1,None),(10,None),(15,None),(14,None),(7,'apron'),(7,'gown')]
FAST='szybko' in sys.argv; TS=TS if not FAST else TS[:1]
for i,(s,e) in enumerate(TS): r_=top(i+1,s,e); print('top',i+1,s,e,r_,round(time.time()-T0,1),flush=True)
# ================= SPODNIE
def pants(idx,src,short=None):
    o=dup(f'{G}_Pants_{src}','p'); killslot(o,lambda s:s==99); tri(o); lo=P(o)[:,2].min(); dec(o,1500)
    def ptear(v):
        x,y,z=v.T; n=.10*nz(v,30,41+idx)+.07*nz(v,95,42+idx); D=np.minimum(np.where(x>0,(z-(max(.27,lo+.02)+.075*nz(v,17,43+idx)+.025*nz(v,70,44)))/.05,(z-(max(.15,lo+.012)+.03*nz(v,30,45+idx)))/.05),9)
        if lo<.4: D=np.minimum(D,np.where((x<0)&(y<.03),np.sqrt(((x+.135)/.062)**2+((z-.53)/.070)**2)-1+n*2.2,9)); D=np.minimum(D,np.where((x>.03)&(y<0),np.sqrt(((x-.115)/.050)**2+((z-.74-.3*(x-.115))/.017)**2)-1+n*3.,9))
        return D
    refine(o,lambda c:ptear(c)<.6,.022,4); cut(o,ptear); scraps(o,40,True); refine(o,lambda c:(c[:,2]<.60)|(c[:,0]>0)&(c[:,2]>.62)&(c[:,1]<.06),.050,2); c=cen(o)
    uvset(o,c[:,2]+.20*nz(c,11,51+idx)+.13*nz(c,38,53)<.42,'PANTD',.2); s_=np.where((c[:,0]>-.03)&(c[:,1]<.05),np.hypot((c[:,0]-.08)/.11,(c[:,2]-.92)/.18),9)+.9*nz(c,17,52+idx)+.6*nz(c,50,54); uvset(o,s_<1.35,'PANTB2',.22,.9); uvset(o,s_<.8,'PANTB',.22,.9); uvset(o,(ptear(c)<.35)&(c[:,2]>.42)&(c[:,2]<.66),'BLOOD',.2,.85); dec(o,1800); flat(o); return ntri(done(o,f'Pants_{idx}'))
print('SPODNIE',[pants(i+1,s) for i,s in enumerate([1,2,11,13,12,14] if FEM else [1,5,2,3,7,10])],round(time.time()-T0,1))
# ================= BUTY
def boots(idx,src,bare=''):
    L=[]
    if src:
        o=dup(f'{G}_Boots_{src}','b'); killslot(o,lambda s:s==99)
        if 'L' in bare: kill(o,lambda c:c[:,0]>0)
        if 'R' in bare: kill(o,lambda c:c[:,0]<0)
        tri(o); dec(o,700); paint(o,lambda c:nz(c,20,71)>.12,'DIRT',.2); L.append(o)
    L+=[dup(f'foot{s}','f') for s,k in((1,'L'),(-1,'R')) if k in bare]; [flat(o) for o in L]; return ntri(done(join('b',L),f'Boots_{idx}'))
print('BUTY',[boots(i+1,*a) for i,a in enumerate([(None,'LR'),(1,''),(1,'L'),(2,''),(2,'R'),(9,''),(9,'L'),(6,'')])])
# ================= EKSPORT
keep=set(o.name for o in OUT)
for o in list(O):
    if o.type=='MESH' and o.name not in keep: bpy.data.objects.remove(o)
for o in OUT:
    o.parent=A; o.matrix_parent_inverse=A.matrix_world.inverted(); o.modifiers.clear(); m=o.modifiers.new('a','ARMATURE'); m.object=A; bad=[v.index for v in o.data.vertices if sum(g.weight for g in v.groups)<.5]
    if bad: print('BEZ WAG',o.name,len(bad))
    used={g.group for v in o.data.vertices for g in v.groups if g.weight>.001}; [o.vertex_groups.remove(g) for g in [g for g in o.vertex_groups if g.index not in used]]
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active=o; bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL',limit=4); bpy.ops.object.vertex_group_normalize_all(group_select_mode='ALL',lock_active=False); o.data.materials.clear()
palette(ZO+f'zp_{G}.png'); bpy.ops.wm.save_as_mainfile(filepath=ZO+f'kitz_{G}.blend'); bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in OUT]; A.select_set(True)
bpy.ops.export_scene.fbx(filepath=ZO+f"ZombieKit_{'Female' if FEM else 'Male'}.fbx",use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,mesh_smooth_type='FACE',apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP'); print('KONIEC',len(OUT),sum(ntri(o) for o in OUT),round(time.time()-T0,1))
