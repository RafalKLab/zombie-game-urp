SRC=open('D:/UNITY/_low_work/kit_a.py',encoding='utf-8').read(); exec(SRC)
ZO='D:/UNITY/_zkit/'; hd=np.array(s.B.hand); ft=np.array(s.B.foot); lg=np.array(s.B.leg)
o=new('zbody',m,F0); E0=edges(o); n=lapmesh(NRM(o),E0,6); n/=np.linalg.norm(n,axis=1)[:,None]
p=lapmesh(m,E0,3); x,y,z=abs(p[:,0]),p[:,1],p[:,2]; torso=(arm<.4)*smooth(.88,.95,z)*(1-smooth(1.40,1.44,z))
d=np.zeros(len(p))
d-=.013*np.clip(arm,0,1)*(1-np.clip(hd*2,0,1))                      # chude rece
leg_=(arm<.3)*smooth(.90,.80,z)*smooth(.10,.18,z); d-=.015*leg_
kn=np.exp(-((z-.476)/.045)**2)*leg_; d+=.012*kn                      # kolana
fr=smooth(.02,-.04,y); belly=torso*np.exp(-((z-1.045)/.060)**2); d-=belly*(.030*fr+.016)
d-=.006*torso
# zebra: skosne waly na bokach i z przodu klatki
rz=z+.42*np.clip(x-.02,0,.2)*np.where(y<0,1,-.5); ph=(rz-1.115)/.0365; rk=torso*smooth(1.085,1.115,z+.30*np.clip(.09-x,0,.1)*fr)*smooth(1.315,1.285,z)*smooth(.022,.045,x)*np.where(y>.05,.6,1); d+=rk*.0040*np.cos(2*np.pi*ph)
# mostek i obojczyki
d-=.006*torso*np.exp(-((x)/.016)**2)*fr*smooth(1.10,1.16,z)
sp_=torso*np.exp(-(x/.014)**2)*smooth(.0,.05,y); d+=sp_*.010*np.abs(np.cos(np.pi*z/.045))
col=np.exp(-((z-(1.372+.10*np.clip(x,0,.16)))/.010)**2)*smooth(.018,.03,x)*smooth(.17,.13,x)*fr; d+=.008*col-.007*np.exp(-((z-1.402)/.016)**2)*fr*smooth(.02,.05,x)*smooth(.15,.1,x)
q_=lapmesh(p+n*d[:,None],E0,3); setP(o,q_)
F=np.array([list(f)+[f[-1]]*(4-len(f)) for f in F0]); c=q_[F].mean(1)
kill=(c[:,2]>1.440)&(abs(c[:,0])<.2)|(hd[F].mean(1)>.60); delfaces(o,kill)
# gdzie glowa/dlon: ciecie zostaje otwarte, zakryja je szyja i dlon
b=bmesh.new(); b.from_mesh(o.data); [b.faces.remove(f) for f in list(b.faces) if False]; bmesh.ops.delete(b,geom=[v for v in b.verts if not v.link_faces],context='VERTS'); 
# najwiekszy spojny kawalek
seen=set(); best=[]
for v in b.verts:
    if v in seen: continue
    st=[v]; comp=[]; seen.add(v)
    while st:
        a=st.pop(); comp.append(a)
        for e in a.link_edges:
            w_=e.other_vert(a)
            if w_ not in seen: seen.add(w_); st.append(w_)
    if len(comp)>len(best): best=comp
bs=set(best); bmesh.ops.delete(b,geom=[v for v in b.verts if v not in bs],context='VERTS'); b.to_mesh(o.data); b.free()
half(o,4200); o['grp']='ZBody'
for f in o.data.polygons: f.use_smooth=False
[o.data.uv_layers.remove(u) for u in list(o.data.uv_layers)]; o.data.uv_layers.new(name='UVMap')
for u in o.data.uv_layers[0].data: u.uv=(.5/64,32.5/64)
print('BODY',len(o.data.polygons)); bpy.ops.wm.save_as_mainfile(filepath=ZO+'body.blend')
