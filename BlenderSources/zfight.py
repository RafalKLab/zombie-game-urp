# Szuka nakladajacych sie scian w tej samej plaszczyznie (migotanie). blender -b StartingBase.blend -P zfight.py
import bpy, collections, math
TOL = .0025
def clip(sub, cl):
    out = sub
    for i in range(len(cl)):
        a, b = cl[i], cl[(i+1) % len(cl)]; inp, out = out, []
        f = lambda p: (b[0]-a[0])*(p[1]-a[1])-(b[1]-a[1])*(p[0]-a[0])
        for j in range(len(inp)):
            p, q = inp[j], inp[(j+1) % len(inp)]; fp, fq = f(p), f(q)
            if fp >= 0: out.append(p)
            if fp*fq < 0: t = fp/(fp-fq); out.append((p[0]+(q[0]-p[0])*t, p[1]+(q[1]-p[1])*t))
        if not out: return []
    return out
def area(p): return sum(p[i][0]*p[(i+1) % len(p)][1]-p[(i+1) % len(p)][0]*p[i][1] for i in range(len(p)))/2
groups = collections.defaultdict(list)
for o in bpy.data.objects:
    if o.type == 'MESH' and not o.name.endswith('_Col') and not o.name.startswith('Ground'): groups[o.name.split('_')[0].split('.')[0]].append(o)
total = 0
for g, objs in groups.items():
    B = collections.defaultdict(list)
    for o in objs:
        for p in o.data.polygons:
            n = p.normal; vs = [o.data.vertices[i].co for i in p.vertices]
            if p.area < .001 or (n.z < -.9 and p.center.z < .03): continue
            ax = max(range(3), key=lambda k: abs(n[k])); B[(tuple(round(c*12) for c in n))].append((n.copy(), p.center.dot(n), vs, o.name, o.data.materials[p.material_index].name))
    hits = collections.Counter(); ex = {}
    for k, fs in B.items():
        fs.sort(key=lambda f: f[1])
        for i in range(len(fs)):
            n, d, vs, on, m = fs[i]; u = n.orthogonal().normalized(); w = n.cross(u); P = [(v.dot(u), v.dot(w)) for v in vs]
            x0, x1 = min(p[0] for p in P), max(p[0] for p in P); y0, y1 = min(p[1] for p in P), max(p[1] for p in P); c = sum(vs, start=vs[0]*0)/len(vs)
            for j in range(i+1, len(fs)):
                n2, d2, vs2, on2, m2 = fs[j]
                if d2-d > .4: break
                if m == m2 or n.dot(n2) < .9995: continue
                if abs((sum(vs2, start=vs2[0]*0)/len(vs2)-c).dot(n)) > TOL: continue
                Q = [(v.dot(u), v.dot(w)) for v in vs2]
                if min(q[0] for q in Q) > x1 or max(q[0] for q in Q) < x0 or min(q[1] for q in Q) > y1 or max(q[1] for q in Q) < y0: continue
                r = clip(P, Q); A = area(r) if len(r) > 2 else 0
                if A > .002: key = (on, m, on2, m2); hits[key] += A; ex.setdefault(key, tuple(round(x, 2) for x in c))
    if hits:
        print('ZF', g, round(sum(hits.values()), 2), 'm2')
        for k, a in hits.most_common(12): print('   ', round(a, 3), k, ex[k])
        total += sum(hits.values())
print('ZF TOTAL', round(total, 3))
