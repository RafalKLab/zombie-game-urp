import sys; sys.path.insert(0,'D:/UNITY/_zombie_work/src')
from parts import *
import pickle
S='D:/UNITY/_styl_work/'; OUT='D:/UNITY/_low_work/'; Z2=S; CH='Conor'; D=pickle.load(open(S+'Conor.pkl','rb')); D['HT']=1.684; HS=1
bpy.ops.wm.open_mainfile(filepath='D:/UNITY/_zkit/body.blend')
src=open(S+'export.py',encoding='utf-8').read().split('\n'); a=next(i for i,l in enumerate(src) if l.startswith('G=1.06')); b=next(i for i,l in enumerate(src) if l.startswith('# wagi z ciala')); exec('\n'.join(src[a:b]))
ARM=None; from collections import defaultdict
GP=defaultdict(list); [GP[o['grp']].append(o) for o in list(O) if o.type=='MESH' and 'grp' in o]; ALL=[]
exec(open(OUT+'wagi.py',encoding='utf-8').read())
CODE=r'''
trim_under(MS,GN); NM=[]
for i,o in enumerate(MS): at=o.data.attributes.new('part','INT','POINT'); at.data.foreach_set('value',np.full(len(o.data.vertices),i,int)); NM.append(o.name)
bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in MS]; L=MS[0]; bpy.context.view_layer.objects.active=L; bpy.ops.object.join(); L.name=GN+'_m'
p=P(L); vp=np.empty(len(p),int); L.data.attributes['part'].data.foreach_get('value',vp)
Z=np.load(W+'weights.npz'); w=Z['w'].astype(float); w/=w.sum(1)[:,None]; nm=[sh(str(x)) for x in Z['names']]; ix={n:i for i,n in enumerate(nm)}; q=D['q']
is_=lambda *k:np.isin(vp,[i for i,n in enumerate(NM) if n.startswith(k)])
ps=p.copy(); HC=np.array([0,-.02,1.46]); h_=is_('head','eye','brow','hair','beard'); ps[h_]=HC+(p[h_]-HC)/1.10
for sx in(1,-1): hh=is_('handL' if sx>0 else 'handR'); c=D['J']['Hand']*[sx,1,1]; ps[hh]=c+(p[hh]-c)/1.10
t=KDTree(len(q)); [t.insert(v,j) for j,v in enumerate(q)]; t.balance(); A=np.zeros((len(p),len(nm)))
for j,v in enumerate(ps):
    for c,k,d in t.find_n(Vector(v),14 if not hh[j] else 6): A[j]+=w[k]/(d+.006)
A/=A.sum(1)[:,None]; main=base_weights(L,p,A,ix,is_,NM,vp,GN)
def setw(m,**k):
    A[m]=0
    for n,x in k.items(): A[m,ix[n]]=x[m] if hasattr(x,'__len__') else x
setw(is_('eye','brow','hair'),Head=1.); setw(is_('collar'),Spine2=.8,Neck=.2); setw(is_('scarf'),Spine2=.45,Neck=.55)
k=(np.maximum(smooth(1.405,1.450,p[:,2]),smooth(-.060,-.085,p[:,1])*smooth(1.385,1.410,p[:,2]))*is_('head')+is_('beard'))[:,None]; A=A*(1-k); A[:,ix['Head']]+=k[:,0]
up=is_('jacket','pk','chest','shirt'); legs=[ix[a+b] for a in('Left','Right') for b in('UpLeg','Leg')]; g=A[:,legs].sum(1)*.55*up
for k in legs: A[:,k]*=np.where(up,.45,1)
A[:,ix['Hips']]+=g
arms=[i for n,i in ix.items() if any(x in n for x in('Arm','Hand'))]; ta=up*0.; x_=A[:,arms].sum(1)*ta; A[:,arms]*=(1-ta)[:,None]; A[:,ix['Spine1']]+=x_
bk=up*smooth(-.06,.0,p[:,1])*smooth(.86,.92,p[:,2]); al_=[i for n,i in ix.items() if 'Leg' in n]; x_=A[:,al_].sum(1)*bk; A[:,al_]*=(1-bk)[:,None]; A[:,ix['Hips']]+=x_
wa=(up|is_('pants'))*smooth(1.06,.95,p[:,2]); sp=[i for n,i in ix.items() if n.startswith('Spine')]; x_=A[:,sp].sum(1)*wa; A[:,sp]*=(1-wa)[:,None]; A[:,ix['Hips']]+=x_
setw(is_('belt','buckle'),Hips=1.)
for sx,S_ in((1,'Left'),(-1,'Right')):
    side=p[:,0]*sx>0; setw(is_('cuff')&side,**{S_+'ForeArm':1.}); setw(is_('roll','shaft')&side,**{S_+'Leg':1.}); toe=smooth(-.045,-.075,p[:,1]); setw(is_('boot','sole','lace')&side,**{S_+'Foot':1-toe,S_+'ToeBase':toe})
    b_=is_('jacket')&side; hd=[i for n,i in ix.items() if n.startswith(S_+'Hand')]; x_=A[:,hd].sum(1)*b_; A[np.ix_(b_,hd)]=0; A[:,ix[S_+'ForeArm']]+=x_
for S_ in('Left','Right'):   # szeroka nogawka idzie za lydka, nie za stopa
    fa_i=ix[S_+'Foot']; x0=p[(p[:,2]<.25)&(p[:,0]*(1 if S_=='Left' else -1)>0)&is_('pants')]; far=is_('pants')&(np.hypot(p[:,0]-x0[:,0].mean(),p[:,1]-x0[:,1].mean())>.062) if len(x0) else is_('pants')&False; ft=[fa_i,ix[S_+'ToeBase']]; x_=A[:,ft].sum(1)*far; A[np.ix_(far,ft)]=0; A[:,ix[S_+'Leg']]+=x_
stick(p,A,main,is_,NM,vp)
for i,n in enumerate(NM):
    if n.startswith(('pk','chest','knee','thigh')): m_=vp==i; A[m_]=A[m_].mean(0)
A[A<.02]=0; o_=np.argsort(-A,1)[:,4:]; np.put_along_axis(A,o_,0,1); A/=A.sum(1)[:,None]
# palce: krotsze i grubsze (wagi policzone wczesniej na dlugich)
if hh.any() or is_('handL').any():
    KH=1.1
    for sx,S_ in((1,'Left'),(-1,'Right')):
        hm=is_('handL' if sx>0 else 'handR'); c=np.array(D['J']['Hand'])*[sx,1,1]; p0=p.copy(); mv=np.zeros_like(p)
        for fn in('Thumb','Index','Middle','Ring','Pinky'):
            J_=[c+(np.array(D['J'][f'Hand{fn}{k}'])*[sx,1,1]-c)*KH for k in(1,2,3,4)]; fw=A[:,[i for n,i in ix.items() if n.startswith(S_+'Hand'+fn)]].sum(1)*hm; s_,t_=(.86,1.06) if fn=='Thumb' else (0.76,1.14)
            for j in np.nonzero(fw>.02)[0]:
                best=min(((J_[k]+(J_[k+1]-J_[k])*(float(np.clip((p0[j]-J_[k])@(J_[k+1]-J_[k])/((J_[k+1]-J_[k])@(J_[k+1]-J_[k])),0,1 if k<2 else 1.6)))) for k in range(3)),key=lambda q_:np.linalg.norm(p0[j]-q_)); mv[j]+=float(fw[j])*(J_[0]+(best-J_[0])*s_+(p0[j]-best)*t_-p0[j])
        p=p+mv; print('PALCE',GN,S_,round(float(np.linalg.norm(p0[hm]-c,axis=1).max()),3),round(float(np.linalg.norm(p[hm]-c,axis=1).max()),3))
a=next(i for i,l in enumerate(src) if l.startswith('# przeksztalcenie')); b=next(i for i,l in enumerate(src) if l.startswith("if CH=='Ashley':") and i>a); exec('\n'.join(src[a:b]))

setP(L,Q)
L.data.attributes.remove(L.data.attributes['part'])
if 'op' in L.data.attributes: L.data.attributes.remove(L.data.attributes['op'])
for n,i in ix.items():
    if A[:,i].max()>0:
        vg=L.vertex_groups.new(name='mixamorig:'+n); [vg.add([int(j)],float(A[j,i]),'REPLACE') for j in np.nonzero(A[:,i])[0]]
ALL.append((GN,L,len(L.data.polygons),float(Q[:,2].min()),float(Q[:,2].max())))
'''
for GN,MS in sorted(GP.items()): exec(CODE)

a=next(i for i,l in enumerate(src) if l.startswith('# armatura')); b=next(i for i,l in enumerate(src) if l.startswith('for n,i in ix.items():') and i>a); CH='HeroKit'; exec('\n'.join(src[a:b]))
for GN,L,*_ in ALL: L.name=GN; L.data.name=GN; L.parent=ao; md=L.modifiers.new('Armature','ARMATURE'); md.object=ao
bpy.ops.wm.save_as_mainfile(filepath='D:/UNITY/_zkit/rigged.blend'); print('RIG',[(x[0],x[2],x[3],x[4]) for x in ALL])
