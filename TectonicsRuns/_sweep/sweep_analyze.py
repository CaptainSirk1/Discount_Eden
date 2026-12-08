import csv, glob, os, re, statistics as st, sys
root = r'c:\Game_Dev\Discount_Eden\TectonicsRuns'
M = ['continentalAreaFrac', 'felsicAreaFrac', 'continentCount', 'fragmentCount', 'largestShare', 'aggregation',
     'contThicknessKm', 'oceanThicknessKm', 'contElevationKm', 'oceanElevationKm', 'elevationSdKm', 'contAgeMyr',
     'oceanAgeMyr', 'contSpeed', 'meanOrogeny', 'meanArc', 'meanShear', 'meanExtension', 'meanHotspot', 'meanDamage']
S = ['recurrence', 'lagCorr_250']
OUTPUT_ONLY = {'meanOrogeny', 'meanArc', 'meanShear', 'meanExtension', 'meanHotspot'}

def load(d):
    rows = list(csv.DictReader(open(os.path.join(d, 'samples.csv'))))
    out, bad = {}, False
    for m in M:
        per = {}
        for r in rows:
            if float(r['timeMyr']) >= 500: per.setdefault(r['seed'], []).append(float(r[m]))
        out[m] = st.mean(st.mean(v) for v in per.values())
    for r in rows:
        if r['validation'] not in ('', 'ok'): bad = True
    srows = list(csv.DictReader(open(os.path.join(d, 'summary.csv'))))
    for s in S:
        k = [c for c in srows[0] if c.lower().replace('_', '') == s.lower().replace('_', '') or c == s]
        if k: out[s] = st.mean(float(r[k[0]]) for r in srows)
    out['_bad'] = bad
    return out

runs = {}
for d in sorted(glob.glob(os.path.join(root, '*_sweep_*'))):
    rp = os.path.join(d, 'report.md')
    if not os.path.exists(rp) or 'PARTIAL' in open(rp, encoding='utf-8').read(): continue
    m = re.match(r'.*_sweep_(.+)_(ref|null|lo|hi|on)$', d)
    if m: runs[(m.group(1), m.group(2))] = load(d)
null = [v for (n, t), v in runs.items() if t in ('ref', 'null')]
keys = M + [s for s in S if s in null[0]]
ref = {k: st.mean(v[k] for v in null) for k in keys}
sd = {k: max(st.stdev([v[k] for v in null]), 1e-9) for k in keys} if len(null) > 1 else None
params = sorted({n for (n, t) in runs if t not in ('ref', 'null')})
res = []
for p in params:
    best = (0, '', '', 0)
    dyn = 0; outz = 0; bad = False
    for t in ('lo', 'hi', 'on'):
        v = runs.get((p, t))
        if not v: continue
        bad |= v['_bad']
        for k in keys:
            z = abs(v[k] - ref[k]) / sd[k]
            rel = (v[k] - ref[k]) / (abs(ref[k]) + 1e-9) * 100
            if k in OUTPUT_ONLY: outz = max(outz, z)
            else: dyn = max(dyn, z)
            if z > best[0]: best = (z, k, t, rel)
    res.append((max(dyn, outz), dyn, outz, p, best, bad))
res.sort()
print(f'null runs: {len(null)}; params: {len(params)}')
print('noise sd:', ', '.join(f'{k} {sd[k]:.3g}' for k in keys))
print(f'{"param":32} {"maxZ":>6} {"dynZ":>6} {"outZ":>6}  strongest')
for z, dz, oz, p, b, bad in res:
    print(f'{p:32} {z:6.1f} {dz:6.1f} {oz:6.1f}  {b[1]} ({b[2]}, {b[3]:+.0f}%){"  VALIDATION FAIL" if bad else ""}')
