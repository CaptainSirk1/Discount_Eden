import csv, glob, os, re, statistics as st
root = r'c:\Game_Dev\Discount_Eden\TectonicsRuns'
M = ['continentalAreaFrac','continentCount','fragmentCount','largestShare','aggregation','contThicknessKm','oceanThicknessKm',
     'contElevationKm','oceanElevationKm','elevationSdKm','contAgeMyr','oceanAgeMyr','contSpeed','meanDamage','felsicAreaFrac']
OUT = ['meanOrogeny','meanArc','meanShear','meanExtension','meanHotspot']
def load(d):
    rows = list(csv.DictReader(open(os.path.join(d,'samples.csv'))))
    out = {}
    for m in M+OUT:
        per = {}
        for r in rows:
            if float(r['timeMyr']) >= 500: per.setdefault(r['seed'],[]).append(float(r[m]))
        out[m] = st.mean(st.mean(v) for v in per.values())
    out['_hash'] = tuple(r['stateHash'] for r in rows)
    out['_bad'] = any(r['validation'] not in ('','ok') for r in rows)
    out['_res'] = max(abs(float(r['relResidual'])) for r in rows)
    return out
runs = {}
for d in sorted(glob.glob(os.path.join(root,'*_sweep_*'))):
    m = re.match(r'.*_sweep_(.+)_(ref|null|lo|hi|on)$', d)
    if m: runs[(m.group(1),m.group(2))] = load(d)
ref = runs[('temperatureNoise','ref')]
null = [v for (n,t),v in runs.items() if t in ('ref','null')]
mu = {k: st.mean(v[k] for v in null) for k in M+OUT}
sd = {k: st.stdev([v[k] for v in null]) for k in M+OUT}
# floor felsic sd at 10% of its mean so near-zero noise doesn't explode z
sd['felsicAreaFrac'] = max(sd['felsicAreaFrac'], 0.1*abs(mu['felsicAreaFrac']))
print('ref felsic', mu['felsicAreaFrac'], 'max |relResidual| any run', max(v['_res'] for v in runs.values()), 'validation fails', [k for k,v in runs.items() if v['_bad']])
params = sorted({n for (n,t) in runs if t not in ('ref','null')})
rows=[]
for p in params:
    ident = []; dz=0; oz=0; best=(0,'','')
    for t in ('lo','hi','on'):
        v = runs.get((p,t))
        if not v: continue
        ident.append(v['_hash']==ref['_hash'])
        for k in M:
            z=abs(v[k]-mu[k])/sd[k]
            if z>dz: dz=z
            if z>best[0]: best=(z,k,t,(v[k]-mu[k])/(abs(mu[k])+1e-9)*100)
        for k in OUT:
            oz=max(oz,abs(v[k]-mu[k])/sd[k])
    rows.append((dz,oz,p,all(ident),any(ident),best))
rows.sort()
print(f'{"param":30} {"dynZ":>6} {"outZ":>6} identical  strongest-dynamic')
for dz,oz,p,a,an,b in rows:
    print(f'{p:30} {dz:6.1f} {oz:6.1f} {"ALL" if a else ("some" if an else ""):9}  {b[1]} ({b[2]}, {b[3]:+.0f}%)')
print()
for p in ('sliverAltitude','meshJitter','compressionMergeLength','maxStepFraction','strengthSolveTolerance','constraintPasses'):
    for t in ('lo','hi'):
        v=runs[(p,t)]
        print(p,t,' '.join(f'{k[:10]}={(v[k]-mu[k])/sd[k]:+.1f}' for k in M if abs(v[k]-mu[k])/sd[k]>3))
