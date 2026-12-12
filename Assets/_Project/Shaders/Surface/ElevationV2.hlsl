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
                           float detailReliefKm, float radiusKm, float noiseFootprint, float profileFootprintKm)
{
    float ridgeKm, ridgeRate;
    float prof = EV_ProfilesKm(p, tri, radiusKm, profileFootprintKm, ridgeKm, ridgeRate);
    float ocean = saturate(oc.y);
    float axis = 1.0 - smoothstep(150.0, 250.0, ridgeKm);
    float corr = axis * ocean * (EV_AgeDepth(EV_RidgeAge(ridgeKm, ridgeRate)) - EV_AgeDepth(oc.x));
    float cont = (1.0 - ocean) * EV_DetailKm(pf, g0, g1, octaves, detailReliefKm, noiseFootprint);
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

#endif
