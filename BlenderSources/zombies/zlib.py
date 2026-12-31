# narzedzia do czesci zombie. Uklad swiata Blendera: przod -y, lewa strona +x, wagi zostaja przy cieciu
import bpy,bmesh,math,sys,numpy as np
from mathutils import Vector,Matrix,noise
from mathutils.kdtree import KDTree
from mathutils.bvhtree import BVHTree
ZO='D:/UNITY/_zkit/'; BN='mixamorig:'
S=dict(HAIR=0,BROW=1,TOP=2,TRIM=3,SHIRT=4,PANT=5,CUFF=6,BOOT=7,SOLE=8,SCARF=9,LEATH=10,METAL=11,PATCH=12,LACE=13,WHITE=14,IRIS=15,PUPIL=16,HV=17,BLOOD=18,GORE=19,FLESH=20,BONE=21,DIRT=22,TEETH=23,TOPB=24,TOPB2=25,PANTB=26,PANTB2=27,TOPD=28,PANTD=29)
rng=np.random.default_rng(7)
def sm(a,b,x): t=np.clip((np.asarray(x,float)-a)/(b-a),0,1); return t*t*(3-2*t)
def P(o): q=np.empty(len(o.data.vertices)*3); o.data.vertices.foreach_get('co',q); return q.reshape(-1,3)
def setP(o,p): o.data.vertices.foreach_set('co',np.asarray(p,float).ravel()); o.data.update()
def nz(p,f,s=0): return np.array([noise.noise(Vector(v)*f+Vector((s*7.3,s*3.1,s*5.7))) for v in np.atleast_2d(p)])
def edges(o): E=np.empty(len(o.data.edges)*2,int); o.data.edges.foreach_get('vertices',E); return E.reshape(-1,2)
def lap(p,E,it,lam=.5):
    n=len(p); dg=np.maximum(np.bincount(E.ravel(),minlength=n),1)[:,None]
    for _ in range(it): p=p+lam*(np.stack([np.bincount(E[:,0],p[E[:,1],k],n)+np.bincount(E[:,1],p[E[:,0],k],n) for k in range(p.shape[1])],1)/dg-p)
    return p
def dup(name,new):
    o=bpy.data.objects[name]; k=o.copy(); k.data=o.data.copy(); k.name=new; bpy.context.scene.collection.objects.link(k); return k
def bm_(o): b=bmesh.new(); b.from_mesh(o.data); return b
def put(b,o): b.to_mesh(o.data); b.free(); o.data.update()
def tri(o): b=bm_(o); bmesh.ops.triangulate(b,faces=b.faces); put(b,o)
def dec(o,n):
    k=sum(len(f.vertices)-2 for f in o.data.polygons)
    if k>n:
        d=o.modifiers.new('d','DECIMATE'); d.ratio=n/k; me=bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); o.modifiers.clear(); o.data=me
    tri(o)
def kill(o,fn):
    """usuwa scianki, dla ktorych fn(srodki)=True"""
    b=bm_(o); b.faces.ensure_lookup_table(); c=np.array([f.calc_center_median() for f in b.faces]).reshape(-1,3); k=fn(c); bmesh.ops.delete(b,geom=[f for f,x in zip(b.faces,k) if x],context='FACES'); bmesh.ops.delete(b,geom=[v for v in b.verts if not v.link_faces],context='VERTS'); put(b,o)
def slot_of(o): 
    uv=o.data.uv_layers[0].data; return np.array([(int(uv[f.loop_start].uv[1]*64) if uv[f.loop_start].uv[1]<.5 else 99) for f in o.data.polygons])
def killslot(o,fn):
    s=slot_of(o); b=bm_(o); b.faces.ensure_lookup_table(); bmesh.ops.delete(b,geom=[f for f,x in zip(b.faces,s) if fn(x)],context='FACES'); bmesh.ops.delete(b,geom=[v for v in b.verts if not v.link_faces],context='VERTS'); put(b,o)
def refine(o,fn,L,it=3):
    """zageszcza scianki tam, gdzie fn(srodki)=True, az krawedzie beda krotsze niz L"""
    for _ in range(it):
        b=bm_(o); b.faces.ensure_lookup_table(); c=np.array([f.calc_center_median() for f in b.faces]).reshape(-1,3); k=fn(c); es={e for f,x in zip(b.faces,k) if x for e in f.edges if e.calc_length()>L}
        if not es: b.free(); return
        bmesh.ops.subdivide_edges(b,edges=list(es),cuts=1,use_grid_fill=False); bmesh.ops.triangulate(b,faces=b.faces); put(b,o)
def cut(o,fn):
    """zostawia tylko fn(punkty)>0"""
    s_=fn(P(o)); b=bm_(o); la=b.verts.layers.float_vector.new('op'); b.verts.ensure_lookup_table()
    for v,k in zip(b.verts,s_): v[la]=v.co.copy(); v.co=(v.co.x,v.co.y,float(k))
    bmesh.ops.bisect_plane(b,geom=b.verts[:]+b.edges[:]+b.faces[:],dist=1e-6,plane_co=(0,0,0),plane_no=(0,0,-1),clear_outer=True)
    for v in b.verts: v.co=v[la]
    b.verts.layers.float_vector.remove(la); bmesh.ops.triangulate(b,faces=b.faces); put(b,o)
def uvset(o,k,slot,var=.10,sh=1.):
    uv=o.data.uv_layers[0].data
    for f in o.data.polygons:
        if k[f.index]:
            s_=sh*(1+var*(rng.random()*2-1)); u=((round(np.clip((s_-.6)/.8,0,1)*63)+.5)/64,(S[slot]+.5)/64)
            for l in f.loop_indices: uv[l].uv=u
def cen(o): c=np.empty(len(o.data.polygons)*3); o.data.polygons.foreach_get('center',c); return c.reshape(-1,3)
def paint(o,fn,slot,var=.10,sh=1.): uvset(o,fn(cen(o)),slot,var,sh)
def flat(o,v=False): o.data.polygons.foreach_set('use_smooth',[v]*len(o.data.polygons)); o.data.update()
def weigh(o,**w):
    o.vertex_groups.clear(); 
    for n,x in w.items(): o.vertex_groups.new(name=BN+n).add(range(len(o.data.vertices)),x,'REPLACE')
def mesh(name,V,F,slot,smooth=False,var=.10,sh=1.):
    me=bpy.data.meshes.new(name); me.from_pydata([tuple(map(float,v)) for v in V],[],[tuple(map(int,f)) for f in F]); o=bpy.data.objects.new(name,me); bpy.context.scene.collection.objects.link(o); b=bm_(o); bmesh.ops.recalc_face_normals(b,faces=b.faces); bmesh.ops.triangulate(b,faces=b.faces); put(b,o); o.data.uv_layers.new(name='UVMap'); uvset(o,np.ones(len(o.data.polygons),bool),slot,var,sh); flat(o,smooth); return o
def tube(name,path,rad,n,slot,flatk=1.,var=.10,sh=1.,up=(0,0,1)):
    path=np.array(path,float); rad=np.broadcast_to(rad,len(path)); V=[]
    for i,q in enumerate(path):
        t=path[min(i+1,len(path)-1)]-path[max(i-1,0)]; t/=np.linalg.norm(t); a=np.cross(t,up); a/=np.linalg.norm(a); b=np.cross(t,a); V+=[q+rad[i]*(a*math.cos(k*2*math.pi/n)*flatk+b*math.sin(k*2*math.pi/n)) for k in range(n)]
    m=len(path); return mesh(name,V,[(i*n+k,i*n+(k+1)%n,(i+1)*n+(k+1)%n,(i+1)*n+k) for i in range(m-1) for k in range(n)]+[tuple(range(n))[::-1],tuple((m-1)*n+k for k in range(n))],slot,False,var,sh)
def box(name,c,x,y,z,sz,slot,taper=1.,var=.08,sh=1.):
    X,Y,Z=[np.array(a,float)/np.linalg.norm(a) for a in(x,y,z)]; V=[np.array(c)+X*ix*sz[0]/2*(taper if iz<0 else 1)+Y*iy*sz[1]/2*(taper if iz<0 else 1)+Z*iz*sz[2]/2 for iz in(-1,1) for ix,iy in((-1,-1),(1,-1),(1,1),(-1,1))]
    return mesh(name,V,[(0,1,2,3),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)],slot,False,var,sh)
def join(name,L):
    L=[o for o in L if o]; bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in L]; bpy.context.view_layer.objects.active=L[0]; 
    if len(L)>1: bpy.ops.object.join()
    o=L[0]; o.name=name; o.data.name=name; return o
def bvh(o): d=o.data; return BVHTree.FromPolygons([v.co.copy() for v in d.vertices],[tuple(f.vertices) for f in d.polygons])
def ntri(o): return sum(len(f.vertices)-2 for f in o.data.polygons)
def bones():
    a=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]; return a,{b.name.split(':')[1]:np.array(a.matrix_world@b.head_local) for b in a.data.bones}
def jag(p,f,amp,s=0):
    """zab na brzegu porwanego materialu"""
    n=nz(p,f,s); return amp*(np.abs(((n*3.1)%1)*2-1)*1.4-.7+n)
# paleta zombie
def palette(path,**c):
    D=dict(HAIR=(.13,.12,.11),BROW=(.10,.09,.08),TOP=(.41,.33,.24),TRIM=(.27,.21,.15),SHIRT=(.47,.45,.38),PANT=(.19,.21,.24),CUFF=(.24,.26,.28),BOOT=(.15,.12,.10),SOLE=(.09,.08,.08),SCARF=(.33,.13,.11),LEATH=(.16,.11,.08),METAL=(.36,.34,.31),PATCH=(.30,.14,.11),LACE=(.36,.32,.26),WHITE=(.74,.73,.62),IRIS=(.60,.62,.56),PUPIL=(.42,.44,.40),HV=(.52,.31,.13),BLOOD=(.33,.04,.035),GORE=(.25,.035,.03),FLESH=(.42,.11,.09),BONE=(.56,.52,.43),DIRT=(.16,.135,.11),TEETH=(.62,.55,.36),TOPB=(.27,.035,.03),TOPB2=(.27,.035,.03),PANTB=(.27,.035,.03),PANTB2=(.27,.035,.03),TOPD=(.27,.22,.165),PANTD=(.18,.17,.165)); SK=np.array(c.pop('SKIN',(.57,.59,.53))); D.update(c); im=np.ones((64,64,4),np.float32)
    for k,i in S.items(): im[i,:,:3]=np.clip(np.array(D[k])*(.6+.8*np.arange(64)/63)[:,None],0,1)
    LT=np.array([.50,.32,.34]); SH=np.array(c.get('SHADE',(.40,.33,.36)))
    for y in range(32):
        t=1-y/31*(1-SH)
        for x in range(32): im[32+y,x,:3]=SK*(1-x/31*(1-LT))*t; im[32+y,32+x,:3]=(SK*(1-x/31)+SK*np.array([.62,.60,.60])*x/31)*t
    I=bpy.data.images.new('zp',64,64); I.pixels.foreach_set(im.ravel()); I.filepath_raw=path; I.file_format='PNG'; I.save()
