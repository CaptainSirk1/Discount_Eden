// Version 2 terms of the shared elevation function (Docs/World/FINAL_DETAIL_PASS.md §4.2.3–4.2.4). Must stay identical
// to PlanetGen.Surface.ElevationV2 (Scripts/Surface/ElevationFunction.cs), the authoritative CPU definition. The only
// addition here is the antialiasing footprint passed to the noise and the profiles.
#ifndef ELEVATION_V2_INCLUDED
#define ELEVATION_V2_INCLUDED
#include "SurfaceDetail.hlsl"

#define EV_REFERENCE_RELIEF 0.6
#define EV_ELONGATION 0.25
#define EV_GRAIN_SALT 20u
// ocean province
#define EV_AGE_DEPTH_K 0.25
#define EV_AGE_CAP 150.0
#define EV_MIN_HALF_RATE 2.5

// icosahedron axes, normalised: (0, ±1, φ), (±1, φ, 0), (φ, 0, ±1) / √(1 + φ²)
static const float3 EV_Axes[6] =
{
    float3(0.0, 0.5257311, 0.8506508), float3(0.0, -0.5257311, 0.8506508),
    float3(0.5257311, 0.8506508, 0.0), float3(-0.5257311, 0.8506508, 0.0),
    float3(0.8506508, 0.0, 0.5257311), float3(0.8506508, 0.0, -0.5257311)
};

float EV_G(float x) { return exp(-x * x); }

// feature segments (ElevationInputs.segA/segB) and per-triangle candidate lists (triStart/triSeg)
StructuredBuffer<float4> _EvSegA, _EvSegB;
StructuredBuffer<uint> _EvTriStart, _EvTriSeg;

// asin by its series below 0.2 (error < 2e-8): GPU asin is an approximation good to only ~1e-4 rad (~0.5 km),
// which is too coarse for a 30 km wide trench. Identical in ElevationV2.Asin.
float EV_Asin(float x)
{
    float x2 = x * x;
    float series = x * (1.0 + x2 * (1.0 / 6.0 + x2 * (3.0 / 40.0 + x2 * (5.0 / 112.0))));
    return x < 0.2 ? series : asin(min(x, 1.0));
}

// angular distance from unit p to the arc a → b; side +1 left of a → b (single return: the D3D compiler rejects the
// early-return form)
float EV_SegmentAngle(float3 p, float3 a, float3 b, out float side)
{
    float3 n = cross(a, b);
    float ln = length(n);
    float3 nn = ln > 1e-12 ? n / max(ln, 1e-30) : float3(0.0, 0.0, 0.0);
    float s = dot(p, nn);
    float3 q = p - s * nn;
    bool onArc = ln > 1e-12 && dot(cross(a, q), nn) >= 0.0 && dot(cross(q, b), nn) >= 0.0;
    side = s >= 0.0 ? 1.0 : -1.0;
    float da = length(p - a), db = length(p - b);
    return onArc ? EV_Asin(abs(s)) : 2.0 * EV_Asin(0.5 * min(da, db));
}

float EV_Band(float d, float sigma, float fw)
{
    float s2 = sqrt(sigma * sigma + fw * fw);
    return sigma / s2 * EV_G(d / s2);
}

// trench and arc taper (ElevationV2.TipDepth/TipWidth, DecodeTaper, SegmentParam)
#define EV_TIP_DEPTH 0.15
#define EV_TIP_WIDTH 0.4
// arc platform noise (ElevationV2.ArcWobbleKm, ArcSizeVariation, ArcNoiseWavelengthKm, salts)
#define EV_ARC_WOBBLE 40.0
#define EV_ARC_SIZE_VAR 0.3
#define EV_ARC_NOISE_WAVELENGTH 700.0
#define EV_ARC_WOBBLE_SALT 50u
#define EV_ARC_SIZE_SALT 51u
float EV_DecodeTaper(float w, float lambda)
{
    float q0 = floor(w / 2048.0), q1 = w - q0 * 2048.0;
    return lerp(q0, q1, saturate(lambda)) / 1000.0;
}
float EV_SegmentParam(float3 p, float3 a, float3 b)
{
    float3 ab = b - a;
    return saturate(dot(p - a, ab) / max(dot(ab, ab), 1e-30));
}

float EV_Profiles(float ridge, float rate, float transform, float trench, float trenchT, float arc, float arcT,
                  float coll, float rift, float fz, float rift3, float rift3T, float fw)
{
    float t = saturate((rate - 20.0) / 60.0);
    float h = (1.0 - t) * (-0.6 * EV_Band(ridge, 12.0, fw) + 0.2 * EV_Band(ridge - 25.0, 10.0, fw))
              + t * 0.25 * EV_Band(ridge, 35.0, fw);
    h += -0.3 * EV_Band(transform, 8.0, fw);
    h += -0.12 * EV_Band(fz, 6.0, fw);
    float td = lerp(EV_TIP_DEPTH, 1.0, trenchT), tw = lerp(EV_TIP_WIDTH, 1.0, trenchT);
    h += td * (-3.0 * EV_Band(trench, 35.0 * tw, fw) + 0.3 * EV_Band(trench + 120.0 * tw, 45.0 * tw, fw));
    h += 0.4 * lerp(EV_TIP_DEPTH, 1.0, arcT) * EV_Band(arc, 70.0 * lerp(EV_TIP_WIDTH, 1.0, arcT), fw);
    h += 1.0 * EV_Band(coll, 70.0, fw);
    h += -1.0 * EV_Band(rift, 20.0, fw) + 0.4 * EV_Band(rift - 40.0, 15.0, fw);
    // version 3 continental rift: a broad valley with low shoulders, tapering at its ends
    float rd = lerp(EV_TIP_DEPTH, 1.0, rift3T), rw = lerp(EV_TIP_WIDTH, 1.0, rift3T);
    h += rd * (-0.6 * EV_Band(rift3, 40.0 * rw, fw) + 0.2 * EV_Band(rift3 - 80.0 * rw, 30.0 * rw, fw));
    return h;
}

// classes: 1 ridge, 2 transform/strike-slip, 3 trench (sign = orientation), 4 arc, 5 collision, 6 rift, 7 fracture zone,
// 8 tapered continental rift (version 3)
float EV_ProfilesKm(float3 p, uint tri, float radiusKm, float footprintKm, out float ridgeKm, out float ridgeRate)
{
    float ridgeD = 1e9, transD = 1e9, trenchD = 1e9, trenchSide = 1.0, arcD = 1e9, collD = 1e9, riftD = 1e9, fzD = 1e9, rate = 0.0,
          trenchT = 1.0, arcT = 1.0, arcSide = 1.0, rift3D = 1e9, rift3T = 1.0;
    uint k0 = _EvTriStart[tri], k1 = _EvTriStart[tri + 1];
    [loop] for (uint k = k0; k < k1; k++)
    {
        uint sg = _EvTriSeg[k];
        float4 A = _EvSegA[sg], B = _EvSegB[sg];
        float side;
        float d = EV_SegmentAngle(p, A.xyz, B.xyz, side) * radiusKm;
        int cls = (int)abs(A.w);
        if (cls == 1) { if (d < ridgeD) { ridgeD = d; rate = B.w; } }
        else if (cls == 2) transD = min(transD, d);
        else if (cls == 3) { if (d < trenchD) { trenchD = d; trenchSide = side * sign(A.w); trenchT = EV_DecodeTaper(B.w, EV_SegmentParam(p, A.xyz, B.xyz)); } }
        else if (cls == 4) { if (d < arcD) { arcD = d; arcSide = side; arcT = EV_DecodeTaper(B.w, EV_SegmentParam(p, A.xyz, B.xyz)); } }
        else if (cls == 5) collD = min(collD, d);
        else if (cls == 6) riftD = min(riftD, d);
        else if (cls == 7) fzD = min(fzD, d);
        else if (cls == 8) { if (d < rift3D) { rift3D = d; rift3T = EV_DecodeTaper(B.w, EV_SegmentParam(p, A.xyz, B.xyz)); } }
    }
    ridgeKm = ridgeD; ridgeRate = rate;
    if (arcD < 1e8)
    {
        float3 q = p * (radiusKm / EV_ARC_NOISE_WAVELENGTH);
        arcD = abs(arcSide * arcD - EV_ARC_WOBBLE * SD_Value(q, SD_SALT + EV_ARC_WOBBLE_SALT));
        arcT *= 1.0 + EV_ARC_SIZE_VAR * SD_Value(q, SD_SALT + EV_ARC_SIZE_SALT);
    }
    return EV_Profiles(ridgeD, rate, transD, trenchSide * trenchD, trenchT, arcD, arcT, collD, riftD, fzD, rift3D, rift3T, footprintKm);
}

float EV_RidgeAge(float distanceKm, float rate) { return distanceKm / max(0.5 * rate, EV_MIN_HALF_RATE); }
float EV_AgeDepth(float age) { return -EV_AGE_DEPTH_K * sqrt(clamp(age, 0.0, EV_AGE_CAP)); }

// isotropic noise blended with six layers stretched along the icosahedron axes, weighted by the grain tensor
float EV_Aniso(float3 p, float4 g0, float4 g1, int octaves, uint salt, float elongation, float footprint)
{
    float tr = saturate(g0.x + g0.y + g0.z);
    float iso = SD_FbmAdditive(p, octaves, salt + 6u, footprint);
    float sum = (1.0 - tr) * iso, n2 = (1.0 - tr) * (1.0 - tr);
    [unroll] for (int k = 0; k < 6; k++)
    {
        float3 a = EV_Axes[k];
        float w = 0.5 * (g0.x * a.x * a.x + g0.y * a.y * a.y + g0.z * a.z * a.z
                         + 2.0 * (g1.x * a.x * a.y + g1.y * a.x * a.z + g1.z * a.y * a.z));
        w = max(w, 0.0);
        [branch] if (w > 1e-3)
        {
            float3 q = p + (elongation - 1.0) * dot(p, a) * a;
            sum += w * SD_FbmAdditive(q, octaves, salt + (uint)k, footprint);
        }
        n2 += w * w;
    }
    return sum / max(sqrt(n2), 0.05);
}

float EV_DetailKm(float3 pf, float4 g0, float4 g1, int octaves, float detailReliefKm, float footprint)
{
    return g0.w * (detailReliefKm / EV_REFERENCE_RELIEF) * EV_Aniso(pf, g0, g1, octaves, EV_GRAIN_SALT, EV_ELONGATION, footprint);
}

// Height above the interpolated base, km (ElevationV2.HeightAboveBaseKm). p = unit direction, pf = p × frequency;
// oc = (ridge age Myr, ocean fraction, ridge rate mm/yr, 0). Footprints: noise in lattice units, profiles in km.
float EV_HeightAboveBaseKm(float3 p, float3 pf, float4 g0, float4 g1, float4 oc, uint tri, int octaves,
                           float detailReliefKm, float radiusKm, float noiseFootprint, float profileFootprintKm,
                           float grainScale = 1.0)
{
    float ridgeKm, ridgeRate;
    float prof = EV_ProfilesKm(p, tri, radiusKm, profileFootprintKm, ridgeKm, ridgeRate);
    float ocean = saturate(oc.y);
    float axis = 1.0 - smoothstep(150.0, 250.0, ridgeKm);
    float corr = axis * ocean * (EV_AgeDepth(EV_RidgeAge(ridgeKm, ridgeRate)) - EV_AgeDepth(oc.x));
    float cont = (1.0 - ocean) * grainScale * EV_DetailKm(pf, g0, g1, octaves, detailReliefKm, noiseFootprint);
    return prof + corr + cont;
}


// ---- version 3: the smooth, warped base (ElevationV3 in ElevationFunction.cs; identical, float)
#define EV3_WARP_KM 50.0
#define EV3_WARP_WAVELENGTH 400.0
#define EV3_BLEND 0.75
#define EV3_WARP_SALT 60u
#define EV3_MAX_WALK 12
#define EV3_EDGE_TOLERANCE 1e-5   // ElevationV3.EdgeTolerance
StructuredBuffer<float4> _EvVertBase, _EvBaseGrad;   // per vertex: (unit position, base km), (surface gradient, 0)
StructuredBuffer<int> _EvTri, _EvTriNb;              // per triangle: 3 vertices; neighbour across the edge opposite each

float3 EV3_Warp(float3 p, float radiusKm)
{
    float3 f = p * (radiusKm / EV3_WARP_WAVELENGTH);
    float3 v = SD_Value3(f, EV3_WARP_SALT) + 0.5 * SD_Value3(2.0 * f, EV3_WARP_SALT + 1u);
    v -= p * dot(v, p);
    return normalize(p + v * (EV3_WARP_KM / (1.5 * radiusKm)));
}

float3 EV3_Weights(float3 q, float3 a, float3 b, float3 c)
{
    return float3(dot(q, cross(b, c)), dot(q, cross(c, a)), dot(q, cross(a, b)));
}

uint EV3_Locate(float3 q, uint t, out float3 w)
{
    [loop] for (int step = 0; step < EV3_MAX_WALK; step++)
    {
        w = EV3_Weights(q, _EvVertBase[_EvTri[t * 3]].xyz, _EvVertBase[_EvTri[t * 3 + 1]].xyz, _EvVertBase[_EvTri[t * 3 + 2]].xyz);
        float m = min(w.x, min(w.y, w.z));
        if (m >= -EV3_EDGE_TOLERANCE * (w.x + w.y + w.z)) break;
        int k = w.x == m ? 0 : (w.y == m ? 1 : 2);
        int nb = _EvTriNb[t * 3 + k];
        if (nb < 0) break;
        t = (uint)nb;
    }
    // the weights always belong to the triangle returned (a walk that runs out of steps has just moved on)
    w = EV3_Weights(q, _EvVertBase[_EvTri[t * 3]].xyz, _EvVertBase[_EvTri[t * 3 + 1]].xyz, _EvVertBase[_EvTri[t * 3 + 2]].xyz);
    w = max(w, 0.0);
    float sum = w.x + w.y + w.z;
    w = sum > 0.0 ? w / sum : float3(1.0 / 3.0, 1.0 / 3.0, 1.0 / 3.0);
    return t;
}

// The smooth base at unit direction p, the search starting at triangle t (the one drawn); also the triangle and weights
// at the warped position.
float EV3_BaseKm(float3 p, uint t, float radiusKm, out uint triW, out float3 w)
{
    float3 q = EV3_Warp(p, radiusKm);
    triW = EV3_Locate(q, t, w);
    int ia = _EvTri[triW * 3], ib = _EvTri[triW * 3 + 1], ic = _EvTri[triW * 3 + 2];
    float4 a = _EvVertBase[ia], b = _EvVertBase[ib], c = _EvVertBase[ic];
    float lin = w.x * a.w + w.y * b.w + w.z * c.w;
    float grad = w.x * dot(_EvBaseGrad[ia].xyz, q - a.xyz) + w.y * dot(_EvBaseGrad[ib].xyz, q - b.xyz)
               + w.z * dot(_EvBaseGrad[ic].xyz, q - c.xyz);
    return lin + EV3_BLEND * grad;
}

// The vertex gradients blended at the warped position (planet frame, km per unit of the unit sphere): continuous
// across triangles, unlike the derivative of the base itself, so lighting from it shows no creases. View only.
float3 EV3_SmoothGradient(uint triW, float3 w)
{
    return w.x * _EvBaseGrad[_EvTri[triW * 3]].xyz + w.y * _EvBaseGrad[_EvTri[triW * 3 + 1]].xyz
         + w.z * _EvBaseGrad[_EvTri[triW * 3 + 2]].xyz;
}


// ---- version 6: relief by terrain style (ElevationV6 in ElevationFunction.cs; identical, float)
#define EV6_RIDGED_REPLACE 0.8
#define EV6_RIDGED_SCALE 0.0
#define EV6_GRAIN_SCALE 0.3
#define EV6_RIDGED_GAIN 0.55
#define EV6_RIDGED_WAVELENGTH 250.0
#define EV6_GULLY_WAVELENGTH 60.0
#define EV6_GULLY_AMP 0.6
#define EV6_GULLY_GAIN 0.5
#define EV6_GULLY_SLOPE_REF 0.005
#define EV6_GULLY_FLOOR 0.0
#define EV6_GULLY_MIN_RELIEF 0.3
#define EV6_GULLY_JITTER 0.8
#define EV6_GULLY_MAX_OCTAVES 5
#define EV6_GULLY_SHARPNESS 2.0
#define EV6_GULLY_FEEDBACK 0.0
#define EV6_RIDGED_SALT 70u
#define EV6_GULLY_SALT 90u
#define EV6_PI 3.14159265
StructuredBuffer<float4> _EvChanA, _EvChanB, _EvChanC;   // version 6 valley pieces (ElevationInputs.chan*)
StructuredBuffer<float2> _EvChanW;
StructuredBuffer<int> _EvChanStart, _EvChanList;
StructuredBuffer<float4> _EvStyle;   // per vertex: (ridged, dissection, 0, 0)

// Version 6 base: Clough–Tocher (C1) surface of the vertex heights and gradients (ElevationV6.CloughTocher).
float EV6_EdgeMid(float4 pi, float4 pj, float3 gi, float3 gj, float3 cen)
{
    float3 e = pj.xyz - pi.xyz, m = cen - pi.xyz;
    float dv = -dot(m, e) / dot(e, e), du = -dv - 1.0;
    float3 n = m + dv * e;
    float eij = pi.w + dot(gi, e) / 3.0, eji = pj.w - dot(gj, e) / 3.0;
    return (dot(gi, n) + dot(gj, n)) / 6.0 - du * eij - dv * eji;
}

float EV6_CloughTocher(float3 w, float4 a, float4 b, float4 c, float3 ga, float3 gb, float3 gc, out float3 grad)
{
    float3 cen = (a.xyz + b.xyz + c.xyz) / 3.0;
    float eab = EV6_EdgeMid(a, b, ga, gb, cen), ebc = EV6_EdgeMid(b, c, gb, gc, cen), eca = EV6_EdgeMid(c, a, gc, ga, cen);
    float ia = a.w + dot(ga, cen - a.xyz) / 3.0, ib = b.w + dot(gb, cen - b.xyz) / 3.0, ic = c.w + dot(gc, cen - c.xyz) / 3.0;
    float ca = (ia + eab + eca) / 3.0, cb = (ib + ebc + eab) / 3.0, cc = (ic + eca + ebc) / 3.0;
    float cv = (ca + cb + cc) / 3.0;
    float4 P, Q; float3 gp, gq; float ip, iq, cp, cq, e, wi, wj, wk;
    if (w.z <= w.x && w.z <= w.y) { P = a; Q = b; gp = ga; gq = gb; ip = ia; iq = ib; cp = ca; cq = cb; e = eab; wi = w.x; wj = w.y; wk = w.z; }
    else if (w.x <= w.y) { P = b; Q = c; gp = gb; gq = gc; ip = ib; iq = ic; cp = cb; cq = cc; e = ebc; wi = w.y; wj = w.z; wk = w.x; }
    else { P = c; Q = a; gp = gc; gq = ga; ip = ic; iq = ia; cp = cc; cq = ca; e = eca; wi = w.z; wj = w.x; wk = w.y; }
    float u = wi - wk, v = wj - wk, s = 3.0 * wk;
    float3 pq = Q.xyz - P.xyz;
    float epq = P.w + dot(gp, pq) / 3.0, eqp = Q.w - dot(gq, pq) / 3.0;
    float f = u * u * u * P.w + v * v * v * Q.w + s * s * s * cv
              + 3.0 * u * u * v * epq + 3.0 * u * v * v * eqp + 3.0 * u * u * s * ip + 3.0 * v * v * s * iq
              + 3.0 * u * s * s * cp + 3.0 * v * s * s * cq + 6.0 * u * v * s * e;
    float fu = 3.0 * u * u * P.w + 6.0 * u * v * epq + 3.0 * v * v * eqp + 6.0 * u * s * ip + 3.0 * s * s * cp + 6.0 * v * s * e;
    float fv = 3.0 * v * v * Q.w + 3.0 * u * u * epq + 6.0 * u * v * eqp + 6.0 * v * s * iq + 3.0 * s * s * cq + 6.0 * u * s * e;
    float fs = 3.0 * s * s * cv + 3.0 * u * u * ip + 3.0 * v * v * iq + 6.0 * u * s * cp + 6.0 * v * s * cq + 6.0 * u * v * e;
    float3 e1 = pq, e2 = cen - P.xyz;
    float g11 = dot(e1, e1), g12 = dot(e1, e2), g22 = dot(e2, e2);
    float r1 = fv - fu, r2 = fs - fu, det = g11 * g22 - g12 * g12;
    float al = (r1 * g22 - r2 * g12) / det, be = (r2 * g11 - r1 * g12) / det;
    grad = al * e1 + be * e2;
    return f;
}

float EV6_BaseKm(float3 p, uint t, float radiusKm, out uint triW, out float3 w, out float3 grad, out float3 q)
{
    q = EV3_Warp(p, radiusKm);
    triW = EV3_Locate(q, t, w);
    int ia = _EvTri[triW * 3], ib = _EvTri[triW * 3 + 1], ic = _EvTri[triW * 3 + 2];
    return EV6_CloughTocher(w, _EvVertBase[ia], _EvVertBase[ib], _EvVertBase[ic],
                            _EvBaseGrad[ia].xyz, _EvBaseGrad[ib].xyz, _EvBaseGrad[ic].xyz, grad);
}

#define EV6_VALLEY_RIDGE_SOFTNESS 0.5

// ElevationV6.CombineValley: a maximum, smoothed where the two valleys slope against each other
void EV6_CombineValley(inout float best, inout float3 bestGrad, float c, float3 g)
{
    if (best <= 0.0) { best = c; bestGrad = g; return; }
    float la = length(bestGrad), lb = length(g);
    float opp = (la > 1e-12 && lb > 1e-12) ? saturate(-dot(bestGrad, g) / (la * lb)) : 0.0;
    float k = EV6_VALLEY_RIDGE_SOFTNESS * min(best, c) * opp;
    if (k <= 1e-7) { if (c > best) { best = c; bestGrad = g; } return; }
    float h = saturate(0.5 + 0.5 * (c - best) / k);
    best = lerp(best, c, h) + k * h * (1.0 - h);
    bestGrad = lerp(bestGrad, g, h);
}

// Valleys along the drainage (ElevationV6.ValleyKm): the pieces near q combined, and the gradient of −depth.
float EV6_ValleyKm(float3 q, uint tw, float radiusKm, out float3 grad)
{
    grad = 0.0;
    float best = 0.0;
    int k1 = _EvChanStart[tw + 1];
    for (int k = _EvChanStart[tw]; k < k1; k++)
    {
        int c = _EvChanList[k];
        float4 A = _EvChanA[c], C = _EvChanC[c], B4 = _EvChanB[c]; float3 Bc = B4.xyz; float2 W = _EvChanW[c];
        float dMin = 1e9, tMin = 0.0; float3 cl = q;
        float3 prev = A.xyz;
        [unroll] for (int i = 1; i <= 3; i++)
        {
            float t1 = i / 3.0, u1 = 1.0 - t1;
            float3 nxt = u1 * u1 * A.xyz + 2.0 * t1 * u1 * Bc + t1 * t1 * C.xyz;
            float3 seg = nxt - prev;
            float sp = saturate(dot(q - prev, seg) / max(dot(seg, seg), 1e-20));
            float3 x = prev + sp * seg;
            float dd = distance(q, x);
            if (dd < dMin) { dMin = dd; tMin = (i - 1 + sp) / 3.0; cl = x; }
            prev = nxt;
        }
        float depth = lerp(A.w, C.w, tMin), wu = lerp(W.x, W.y, tMin) / radiusKm;
        float xr = dMin / max(wu, 1e-9);
        if (xr >= 1.0) continue;
        float fl = B4.w, x = saturate((xr - fl) / (1.0 - fl));
        float carve = depth * (1.0 - x * x * (3.0 - 2.0 * x));
        if (carve <= 1e-7) continue;
        float3 dir = q - cl; dir -= q * dot(dir, q);
        float dl = length(dir);
        float3 g = dl > 1e-12 ? depth * 6.0 * x * (1.0 - x) / ((1.0 - fl) * wu) * (dir / dl) : 0.0;
        EV6_CombineValley(best, grad, carve, g);
    }
    return best;
}

void EV6_StyleAt(uint tw, float3 w, out float4 st, out float3 grad)
{
    int a = _EvTri[tw * 3], b = _EvTri[tw * 3 + 1], c = _EvTri[tw * 3 + 2];
    st = w.x * _EvStyle[a] + w.y * _EvStyle[b] + w.z * _EvStyle[c];
    grad = w.x * _EvBaseGrad[a].xyz + w.y * _EvBaseGrad[b].xyz + w.z * _EvBaseGrad[c].xyz;
}

// footprint: pixel size in base-lattice units (as SD_FbmAdditive)
float EV6_Ridged(float3 p, int octaves, float footprint)
{
    float sum = 0.0, amp = 1.0, f = 1.0, wgt = 1.0;
    [loop] for (int o = 0; o < octaves; o++)
    {
        float fw = saturate(2.0 - 4.0 * footprint * f);
        float n = SD_Value(p * f, SD_SALT + EV6_RIDGED_SALT + (uint)o);
        float r = (1.0 - abs(n)) * (1.0 - abs(n));
        sum += fw * amp * (2.0 * r - 1.0) * wgt;
        wgt = saturate(1.5 * r);
        amp *= EV6_RIDGED_GAIN; f *= 2.0;
    }
    return sum / SD_ADDITIVE_NORM;
}

int EV6_FinerOctaves(float startKm, int octaves, float detailWavelengthKm, int maxOct)
{
    float finest = detailWavelengthKm / pow(2.0, max(octaves - 1, 0));
    int k = 0;
    float wl = startKm;
    [loop] for (; k < maxOct && wl >= finest * 0.999; wl *= 0.5) k++;
    return k;
}

// footprint: pixel size on the unit sphere (0: none)
float EV6_Gullies(float3 p, float3 gradKm, float amp, int octaves, float detailWavelengthKm, float radiusKm, float footprint)
{
    int n = EV6_FinerOctaves(EV6_GULLY_WAVELENGTH, octaves, detailWavelengthKm, EV6_GULLY_MAX_OCTAVES);
    float h = 0.0; float3 g = gradKm;
    float fq = radiusKm / EV6_GULLY_WAVELENGTH;
    [loop] for (int o = 0; o < n; o++)
    {
        float fade = footprint > 0.0 ? saturate(1.5 - 4.0 * footprint * fq) : 1.0;
        float3 gt = g - p * dot(g, p);
        float gl = length(gt);
        float strength = smoothstep(0.0, 1.0, EV6_GULLY_FLOOR + gl / radiusKm / EV6_GULLY_SLOPE_REF) * fade;
        [branch] if (strength > 1e-3)
        {
            float3 side = cross(p, gt / gl);   // same formula as Unity.Mathematics' cross
            float3 q = p * fq;
            float3 c0 = floor(q - 0.5);
            float sum = 0.0, wsum = 0.0; float3 dsum = 0.0;
            [unroll] for (int k = 0; k < 8; k++)
            {
                float3 cell = c0 + float3(k & 1, (k >> 1) & 1, (k >> 2) & 1);
                uint3 hsh = SD_Pcg3d(asuint(int3(cell)) + (SD_SALT + EV6_GULLY_SALT + (uint)o));
                float3 pt = cell + 0.5 + EV6_GULLY_JITTER * (float3(hsh >> 8) * (1.0 / 16777216.0) - 0.5);
                float3 d = q - pt;
                float w = exp(-EV6_GULLY_SHARPNESS * dot(d, d));
                float ph = dot(d, side) * (2.0 * EV6_PI);
                sum += w * cos(ph); dsum -= w * sin(ph) * (2.0 * EV6_PI) * side; wsum += w;
            }
            if (wsum > 1e-6)
            {
                float a = amp * strength;
                h += a * sum / wsum;
                g += EV6_GULLY_FEEDBACK * a * fq * dsum / wsum;
            }
        }
        amp *= EV6_GULLY_GAIN; fq *= 2.0;
    }
    return h;
}

float EV6_ExtraKm(float3 p, float3 pf, float reliefAmp, float4 st, float3 grad, int octaves, float detailReliefKm,
                  float detailWavelengthKm, float radiusKm, float noiseFootprint, float sphereFootprint)
{
    float A = reliefAmp * (detailReliefKm / EV_REFERENCE_RELIEF);
    float h = 0.0;
    float rf = radiusKm / EV6_RIDGED_WAVELENGTH;
    [branch] if (st.x > 1e-3)
        h += A * st.x * EV6_RIDGED_SCALE * EV6_Ridged(p * rf, EV6_FinerOctaves(EV6_RIDGED_WAVELENGTH, octaves, detailWavelengthKm, 16),
                                                      sphereFootprint * rf);
    [branch] if (st.y > 1e-3)
        h += EV6_Gullies(p, grad, max(A, EV6_GULLY_MIN_RELIEF) * st.y * EV6_GULLY_AMP, octaves, detailWavelengthKm, radiusKm, sphereFootprint);
    return h;
}

#endif
