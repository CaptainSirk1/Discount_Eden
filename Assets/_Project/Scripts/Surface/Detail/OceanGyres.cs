using System.Collections.Generic;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>
    /// Wind-driven ocean circulation for the formation climate (FINAL_DETAIL_PASS.md §5.1.4): Stommel's model on the
    /// mesh. The depth-integrated transport streamfunction ψ (m³/s) satisfies, over each ocean basin,
    ///     r·∇²ψ + β·∂ψ/∂x = curl(τ)/ρ₀,   ψ = 0 on every coast,
    /// with τ the wind stress from the surface wind, β = 2Ω·cos(lat)/R and x eastward (the direction of spin). The β
    /// term gives the slow interior (Sverdrup) flow; the friction r closes it in a narrow current along the western
    /// side of each basin (the Gulf Stream and Kuroshio on Earth). The transport is up × ∇ψ, spread over the upper ocean
    /// (mixed and deep layers of the energy balance) to give a velocity, which then carries their heat.
    ///
    /// Units: SI (m, s, N). Positions are on the unit sphere; R is the planet radius in metres. Islands are walls at
    /// ψ = 0 (no net flow around them: a known simplification, which also stops a circumpolar current).
    ///
    /// The circulation depends on the fixed geography and the winds only. A gameplay climate can recompute it whenever
    /// its winds change; one solve is a fraction of a second.
    /// </summary>
    public static class OceanGyres
    {
        public const float AirDensity = 1.2f, DragCoefficient = 1.3e-3f, WaterDensity = 1025f;
        /// <summary>Width of the frictional western boundary current, in mesh spacings: the mesh cannot resolve
        /// Earth's ~100 km, so it is held at two spacings (~300 km at 20k vertices on an Earth-size planet).</summary>
        public const float BoundaryWidthSpacings = 2f;

        /// <summary>Ocean current velocity per vertex (m/s, tangent; zero on land), and the streamfunction (m³/s).</summary>
        public static float3[] Solve(float3[] pos, MeshAdjacency adj, bool[] ocean, float3[] windMs, float3 spinAxis,
                                     float rotationDays, float radiusM, float upperOceanM, out float[] psi)
        {
            int n = pos.Length;
            var a = adj.vertexArea;
            float omega = 2f * math.PI / (math.max(rotationDays, 1e-3f) * 86400f);
            float betaEq = 2f * omega / radiusM;
            float betaEarth = 2f * 7.292e-5f / 6.371e6f;
            float spacingM = radiusM * math.sqrt(4f * math.PI / n);
            // friction: the boundary current r/β is BoundaryWidthSpacings wide at the equator's β; never less friction
            // than Earth would get, so a slowly spinning planet's flow is friction-limited, not unbounded
            float r = math.max(betaEq, betaEarth) * BoundaryWidthSpacings * spacingM;   // 1/s
            const float w = 0.57735027f;   // cotangent weight per edge on an equilateral mesh, 1/√3

            var up = new float3[n]; var east = new float3[n]; var beta = new float[n]; var tau = new float3[n];
            for (int i = 0; i < n; i++)
            {
                up[i] = math.normalize(pos[i]);
                float3 e = math.cross(spinAxis, up[i]);
                float el = math.length(e);
                east[i] = el > 1e-6f ? e / el : float3.zero;
                beta[i] = betaEq * el;   // |axis × up| = cos(lat)
                float sp = math.length(windMs[i]);
                tau[i] = AirDensity * DragCoefficient * sp * windMs[i];   // N/m²
            }

            // per directed neighbour entry: dual-edge length (unit sphere) and outward unit direction
            int m = adj.nb.Length;
            var dual = new float[m]; var dir = new float3[m];
            for (int i = 0; i < n; i++)
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                {
                    float3 d = pos[adj.nb[k]] - pos[i];
                    float len = math.length(d);
                    dir[k] = len > 0f ? d / len : float3.zero;
                    dual[k] = len * w;
                }

            // right-hand side: −a·R²·curl(τ)/ρ₀, the curl by Stokes around the dual cell
            var b = new float[n];
            for (int i = 0; i < n; i++)
            {
                if (!ocean[i]) continue;
                float circ = 0f;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                {
                    int j = adj.nb[k];
                    float3 t = math.cross(up[i], dir[k]);   // counter-clockwise along the dual edge, seen from above
                    circ += math.dot(0.5f * (tau[i] + tau[j]), t) * dual[k];
                }
                b[i] = -radiusM / WaterDensity * circ;
            }

            // operator: (Aψ)_i = Σ_j [ r·w·(ψ_i − ψ_j) − β_i·R·dual/2·(dir·east_i)·(ψ_j − ψ_i) ], ψ_land = 0
            var coefB = new float[m];
            for (int i = 0; i < n; i++)
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                    coefB[k] = beta[i] * radiusM * dual[k] * 0.5f * math.dot(dir[k], east[i]);
            var diag = new float[n];
            for (int i = 0; i < n; i++) diag[i] = ocean[i] ? r * w * (adj.start[i + 1] - adj.start[i]) : 1f;
            void Apply(float[] x, float[] y)
            {
                System.Threading.Tasks.Parallel.For(0, n, i =>
                {
                    if (!ocean[i]) { y[i] = x[i]; return; }
                    float xi = x[i], s = 0f;
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                    {
                        int j = adj.nb[k];
                        float xj = ocean[j] ? x[j] : 0f;
                        s += r * w * (xi - xj) - coefB[k] * (xj - xi);
                    }
                    y[i] = s;
                });
            }
            psi = new float[n];
            BiCgStab(Apply, b, psi, diag, 2000, 1e-6);

            // transport up × ∇ψ (m²/s), ∇ψ by Green's theorem over the dual cell; velocity over the upper ocean
            var vel = new float3[n];
            for (int i = 0; i < n; i++)
            {
                if (!ocean[i]) continue;
                float3 g = float3.zero;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                {
                    int j = adj.nb[k];
                    float pj = ocean[j] ? psi[j] : 0f;
                    g += 0.5f * (pj - psi[i]) * dual[k] * dir[k];
                }
                g /= a[i] * radiusM;
                g -= up[i] * math.dot(g, up[i]);
                vel[i] = math.cross(up[i], g) / upperOceanM;
            }
            return vel;
        }

        /// <summary>Jacobi-preconditioned BiCGSTAB (the operator is not symmetric). Sums are sequential, so the result is
        /// deterministic.</summary>
        internal static void BiCgStab(System.Action<float[], float[]> A, float[] b, float[] x, float[] diag, int maxIter, double relTol)
        {
            int n = b.Length;
            var r = new float[n]; var r0 = new float[n]; var p = new float[n]; var v = new float[n];
            var s = new float[n]; var t = new float[n]; var ph = new float[n]; var sh = new float[n];
            A(x, v);
            double bb = 0;
            for (int i = 0; i < n; i++) { r[i] = b[i] - v[i]; r0[i] = r[i]; bb += (double)b[i] * b[i]; }
            if (bb == 0) return;
            double tol2 = relTol * relTol * bb;
            double rho = 1, alpha = 1, om = 1;
            System.Array.Clear(v, 0, n); System.Array.Clear(p, 0, n);
            var best = (float[])x.Clone();
            double bestRR = 0; for (int i = 0; i < n; i++) bestRR += (double)r[i] * r[i];
            for (int it = 0; it < maxIter; it++)
            {
                double rhoN = 0; for (int i = 0; i < n; i++) rhoN += (double)r0[i] * r[i];
                if (rhoN == 0 || double.IsNaN(rhoN)) { System.Array.Copy(best, x, n); return; }
                double beta = rhoN / rho * (alpha / om);
                for (int i = 0; i < n; i++) p[i] = (float)(r[i] + beta * (p[i] - om * v[i]));
                for (int i = 0; i < n; i++) ph[i] = p[i] / diag[i];
                A(ph, v);
                double r0v = 0; for (int i = 0; i < n; i++) r0v += (double)r0[i] * v[i];
                if (r0v == 0 || double.IsNaN(r0v)) { System.Array.Copy(best, x, n); return; }
                alpha = rhoN / r0v;
                double ss = 0;
                for (int i = 0; i < n; i++) { s[i] = (float)(r[i] - alpha * v[i]); ss += (double)s[i] * s[i]; }
                if (ss <= tol2) { for (int i = 0; i < n; i++) x[i] += (float)(alpha * ph[i]); return; }
                for (int i = 0; i < n; i++) sh[i] = s[i] / diag[i];
                A(sh, t);
                double tt = 0, ts = 0;
                for (int i = 0; i < n; i++) { tt += (double)t[i] * t[i]; ts += (double)t[i] * s[i]; }
                om = tt > 0 ? ts / tt : 0;
                double rr = 0;
                for (int i = 0; i < n; i++)
                {
                    x[i] += (float)(alpha * ph[i] + om * sh[i]);
                    r[i] = (float)(s[i] - om * t[i]);
                    rr += (double)r[i] * r[i];
                }
                rho = rhoN;
                // float arithmetic limits how far the residual can fall: keep the best iterate, stop if it diverges
                if (rr < bestRR) { bestRR = rr; System.Array.Copy(x, best, n); }
                else if (double.IsNaN(rr) || rr > 1e4 * bestRR) { System.Array.Copy(best, x, n); return; }
                if (rr <= tol2 || om == 0) return;
            }
            if (bestRR < double.MaxValue) { double rr = 0; for (int i = 0; i < n; i++) rr += (double)r[i] * r[i]; if (!(rr <= bestRR)) System.Array.Copy(best, x, n); }
        }

        /// <summary>Monthly upwind advection of ocean temperatures by the current, over ocean–ocean edges, in enough
        /// substeps to keep each under a Courant number of 0.5. Advective form (dT/dt = −u·∇T), so stable and bounded;
        /// the energy balance recalibrates the global mean afterwards.</summary>
        public sealed class Advection
        {
            readonly int[] to, from; readonly float[] rate;   // per inflow link: T_to += rate·(T_from − T_to) each substep
            readonly int substeps;
            readonly float[] dT;

            public Advection(float3[] pos, MeshAdjacency adj, bool[] ocean, float3[] vel, float dt, float radiusM)
            {
                int n = pos.Length;
                var lt = new List<int>(); var lf = new List<int>(); var lr = new List<float>();
                var sumIn = new float[n];
                const float w = 0.57735027f;
                for (int i = 0; i < n; i++)
                {
                    if (!ocean[i]) continue;
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                    {
                        int j = adj.nb[k];
                        if (!ocean[j]) continue;
                        float3 d = pos[j] - pos[i];
                        float len = math.length(d);
                        if (len <= 0f) continue;
                        float u = math.dot(0.5f * (vel[i] + vel[j]), d / len);   // m/s from i toward j
                        if (u >= 0f) continue;                                    // inflow into i from j
                        float c = -u * dt * len * w / (adj.vertexArea[i] * radiusM);
                        lt.Add(i); lf.Add(j); lr.Add(c); sumIn[i] += c;
                    }
                }
                float courant = 0f;
                for (int i = 0; i < n; i++) courant = math.max(courant, sumIn[i]);
                substeps = math.max(1, (int)math.ceil(courant / 0.5f));
                to = lt.ToArray(); from = lf.ToArray(); rate = lr.ToArray();
                for (int k = 0; k < rate.Length; k++) rate[k] /= substeps;
                dT = new float[n];
                MaxCourant = courant; Substeps = substeps;
            }

            public float MaxCourant { get; }
            public int Substeps { get; }

            public void Apply(float[] T)
            {
                for (int s = 0; s < substeps; s++)
                {
                    System.Array.Clear(dT, 0, dT.Length);
                    for (int k = 0; k < rate.Length; k++) dT[to[k]] += rate[k] * (T[from[k]] - T[to[k]]);
                    for (int i = 0; i < T.Length; i++) T[i] += dT[i];
                }
            }
        }
    }
}
