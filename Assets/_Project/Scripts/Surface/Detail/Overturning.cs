using System.Collections.Generic;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>
    /// Thermohaline overturning for the formation climate (FINAL_DETAIL_PASS.md §5.1.6). The upper ocean (mixed and deep
    /// layers, ~560 m) gets a salinity, set by evaporation minus precipitation and carried by the currents. Its densest
    /// surface water sinks to the abyss; the abyss returns the same volume by upwelling everywhere else in the same
    /// connected ocean. So the upper ocean flows toward the sinking sites (a potential flow: H·u = ∇φ, ∇²φ = upwelling −
    /// sinking), carrying warm, salty water poleward, which keeps sinking where it is salty enough (the salt-advection
    /// feedback that keeps Earth's North Atlantic ice-free and not its North Pacific).
    ///
    /// Strength: thermal-wind scaling, Q = C·g′·D²/f per unit of ocean area share, g′ = g·Δρ/ρ₀ the reduced gravity of
    /// the sinking water against the ocean's mean surface density, D the upper ocean's depth, f the Coriolis parameter at
    /// 60° (never below Earth's, so a slowly spinning planet's flow stays bounded). C is calibrated so an Earth-like
    /// planet overturns ~20 Sv.
    ///
    /// Salinity needs centuries to settle, so it is solved as a steady state for the given currents, and the overturning
    /// and salinity are iterated to agree (temperatures are those of the first energy-balance pass). Units: SI, psu.
    /// Not saved: it follows from the geography and the climate.
    /// </summary>
    public static class Overturning
    {
        public const float ReferenceSalinity = 35f;                // psu
        public const float HalineContraction = 7.6e-4f;            // 1/psu
        public const float ThermalExpansion0 = 0.5e-4f, ThermalExpansionSlope = 1.0e-5f;   // α = α0 + slope·T(°C), 1/K
        public const float Gravity = 9.81f;
        /// <summary>Share of each ocean's area whose surface water is dense enough to sink (Earth: the Labrador, Nordic,
        /// Weddell and Ross seas, a few percent).</summary>
        public const float SinkingAreaShare = 0.03f;
        /// <summary>Calibration of the thermal-wind scaling (dimensionless); see §5.1.6.</summary>
        public const float StrengthCalibration = 0.25f;
        public const int Iterations = 6;
        /// <summary>Lateral eddy mixing of salt, m²/s: the top of measured mesoscale eddy diffusivities (10³–10⁴). Not the
        /// energy balance's heat diffusivity, which stands in for all ocean heat transport and would erase salinity
        /// contrasts. At 2e3 a synthetic test fell into the haline mode (warm, salty subtropical sinking, 6 Sv; §5.1.6).</summary>
        public const float SaltDiffusivity = 1.0e4f;
        /// <summary>Slow mixing of every part of the upper ocean with the abyss (1/s, ~3,000 years): keeps salinity
        /// defined in a sea with no currents (a one-vertex sea, or one too small to overturn).</summary>
        public const float AbyssExchangePerS = 1f / (3000f * 365.25f * 86400f);

        public sealed class Result
        {
            public float3[] velocityMs;      // upper-ocean flow toward the sinking sites, m/s
            public float[] upwellingMs;      // abyssal water rising into the upper ocean, m/s (0 at sinking sites, land)
            public float[] sinkingM3s;       // per vertex, m³/s
            public float[] salinityPsu;      // upper ocean, steady state; 0 on land
            public float abyssK, abyssPsu;   // temperature and salinity of the sunk (and so of the upwelled) water
            public float totalSv;
            public long ms;
        }

        /// <summary>Surface density anomaly (kg/m³ / ρ₀), nonlinear in temperature (cold water expands little, which is
        /// why salinity decides where polar water sinks).</summary>
        public static float Density(float tK, float sPsu)
        {
            float t = tK - 273.15f;
            return -(ThermalExpansion0 * t + 0.5f * ThermalExpansionSlope * t * t) + HalineContraction * (sPsu - ReferenceSalinity);
        }

        /// <param name="sstK">Yearly-mean sea-surface temperature (first pass).</param>
        /// <param name="freshMmYr">Precipitation minus evaporation over each ocean vertex, mm/yr.</param>
        /// <param name="gyreMs">The wind-driven current (m/s), which also carries salt.</param>
        public static Result Solve(float3[] pos, MeshAdjacency adj, bool[] ocean, float[] sstK, float[] freshMmYr,
                                   float3[] gyreMs, float rotationDays, float radiusM, float upperOceanM, float diffusivity = SaltDiffusivity)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int n = pos.Length;
            var a = adj.vertexArea;
            const float w = 0.57735027f;

            // connected oceans
            var comp = new int[n]; for (int i = 0; i < n; i++) comp[i] = -1;
            var compArea = new List<double>();
            var stack = new Stack<int>();
            for (int i = 0; i < n; i++)
            {
                if (!ocean[i] || comp[i] >= 0) continue;
                int c = compArea.Count; double area = 0;
                comp[i] = c; stack.Push(i);
                while (stack.Count > 0)
                {
                    int v = stack.Pop(); area += a[v];
                    for (int k = adj.start[v]; k < adj.start[v + 1]; k++)
                    {
                        int j = adj.nb[k];
                        if (ocean[j] && comp[j] < 0) { comp[j] = c; stack.Push(j); }
                    }
                }
                compArea.Add(area);
            }
            int nc = compArea.Count;
            double oceanArea = 0; foreach (var x in compArea) oceanArea += x;
            var res = new Result
            {
                velocityMs = new float3[n], upwellingMs = new float[n], sinkingM3s = new float[n], salinityPsu = new float[n],
                abyssK = 275f, abyssPsu = ReferenceSalinity,
            };
            if (nc == 0) return res;

            // freshwater forcing with the rivers' return spread evenly (each ocean's mean removed), m/s
            var fresh = new float[n];
            var cSum = new double[nc];
            for (int i = 0; i < n; i++) if (ocean[i]) cSum[comp[i]] += freshMmYr[i] * a[i];
            for (int i = 0; i < n; i++)
                if (ocean[i]) fresh[i] = (float)((freshMmYr[i] - cSum[comp[i]] / compArea[comp[i]]) * 1e-3 / (365.25 * 86400.0));

            float omega = 2f * math.PI / (math.max(rotationDays, 1e-3f) * 86400f);
            float f = math.max(2f * omega, 2f * 7.292e-5f) * math.sin(math.radians(60f));
            float D = upperOceanM;

            var S = new float[n];
            for (int i = 0; i < n; i++) S[i] = ocean[i] ? ReferenceSalinity : 0f;
            var rho = new float[n];
            var order = new List<int>[nc];
            for (int c = 0; c < nc; c++) order[c] = new List<int>();
            for (int i = 0; i < n; i++) if (ocean[i]) order[comp[i]].Add(i);
            var phi = new float[n]; var rhs = new float[n];
            var vel = new float3[n];

            for (int it = 0; it < Iterations; it++)
            {
                // 1. sinking: the densest SinkingAreaShare of each ocean, weighted by its excess density
                for (int i = 0; i < n; i++) rho[i] = ocean[i] ? Density(sstK[i], S[i]) : 0f;
                System.Array.Clear(res.sinkingM3s, 0, n);
                System.Array.Clear(res.upwellingMs, 0, n);
                double totalQ = 0, abT = 0, abS = 0;
                for (int c = 0; c < nc; c++)
                {
                    var list = order[c];
                    list.Sort((x, y) => rho[y] != rho[x] ? rho[y].CompareTo(rho[x]) : x.CompareTo(y));
                    double meanRho = 0; foreach (int v in list) meanRho += rho[v] * a[v]; meanRho /= compArea[c];
                    double target = SinkingAreaShare * compArea[c], acc = 0; int last = 0;
                    while (last < list.Count - 1 && acc < target) { acc += a[list[last]]; last++; }
                    float threshold = rho[list[last]];
                    double wsum = 0, wr = 0;
                    for (int k = 0; k < last; k++) { int v = list[k]; double e = (rho[v] - threshold) * a[v]; wsum += e; wr += e * rho[v]; }
                    if (wsum <= 0 || last == 0) continue;
                    double dRho = wr / wsum - meanRho;   // sinking water against the ocean's mean, /ρ₀
                    if (dRho <= 0) continue;
                    double Q = StrengthCalibration * Gravity * dRho * D * D / f * (compArea[c] / oceanArea);
                    double up = Q / (compArea[c] * radiusM * radiusM);   // m/s over the rest of the ocean
                    for (int k = 0; k < last; k++)
                    {
                        int v = list[k];
                        float q = (float)(Q * (rho[v] - threshold) * a[v] / wsum);
                        res.sinkingM3s[v] = q; abT += q * sstK[v]; abS += q * S[v];
                    }
                    double rest = compArea[c];
                    for (int k = 0; k < last; k++) rest -= a[list[k]];
                    if (rest <= 0) continue;
                    up = Q / (rest * radiusM * radiusM);
                    for (int k = last; k < list.Count; k++) res.upwellingMs[list[k]] = (float)up;
                    totalQ += Q;
                }
                res.totalSv = (float)(totalQ / 1e6);
                if (totalQ > 0) { res.abyssK = (float)(abT / totalQ); res.abyssPsu = (float)(abS / totalQ); }

                // 2. the upper ocean's flow toward the sinks: Σ_j w(φ_j − φ_i) = a_i·R²·w_up,i − sink_i (no flow
                // through coasts), H·u = ∇φ
                for (int i = 0; i < n; i++) rhs[i] = ocean[i] ? a[i] * radiusM * radiusM * res.upwellingMs[i] - res.sinkingM3s[i] : 0f;
                SolvePoisson(adj, ocean, a, rhs, phi);
                for (int i = 0; i < n; i++)
                {
                    if (!ocean[i]) { vel[i] = float3.zero; continue; }
                    float3 up3 = math.normalize(pos[i]), g = float3.zero;
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                    {
                        int j = adj.nb[k];
                        if (!ocean[j]) continue;
                        float3 d = pos[j] - pos[i];
                        float len = math.length(d);
                        g += 0.5f * (phi[j] - phi[i]) * len * w * (d / len);
                    }
                    g /= a[i] * radiusM;
                    g -= up3 * math.dot(g, up3);
                    vel[i] = g / D;
                }

                // 3. steady salinity for these currents (gyres and overturning together), damped between iterations
                var Snew = SteadySalinity(pos, adj, ocean, gyreMs, vel, res.upwellingMs, res.abyssPsu, fresh, radiusM, D, diffusivity, S);
                for (int i = 0; i < n; i++) if (ocean[i]) S[i] = it == 0 ? Snew[i] : 0.5f * (S[i] + Snew[i]);
                // the ocean's salt is conserved: the balance fixes only differences, so hold each ocean's mean at the
                // reference
                var sMean = new double[nc];
                for (int i = 0; i < n; i++) if (ocean[i]) sMean[comp[i]] += S[i] * a[i];
                for (int i = 0; i < n; i++) if (ocean[i]) S[i] += (float)(ReferenceSalinity - sMean[comp[i]] / compArea[comp[i]]);
            }
            res.velocityMs = vel;
            res.salinityPsu = S;
            res.ms = sw.ElapsedMilliseconds;
            return res;
        }

        /// <summary>Steady advection–diffusion of salt: Σ_inflow r_ij·(S_i − S_j) + κ-diffusion + (w_up/H)·(S_i − S_abyss) =
        /// −S₀·(P − E)/H, upwind inflow rates from the current; solved by BiCGSTAB from the previous field.</summary>
        static float[] SteadySalinity(float3[] pos, MeshAdjacency adj, bool[] ocean, float3[] gyre, float3[] ot, float[] upwell,
                                      float abyssPsu, float[] fresh, float radiusM, float H, float kappa, float[] start)
        {
            int n = pos.Length; var a = adj.vertexArea;
            const float w = 0.57735027f;
            int m = adj.nb.Length;
            var coef = new float[m];   // per directed entry i←j: total rate (1/s) of S_j into i (upwind inflow + diffusion)
            var diag = new float[n];
            var b = new float[n];
            float kd = kappa / (radiusM * radiusM);
            for (int i = 0; i < n; i++)
            {
                if (!ocean[i]) { diag[i] = 1f; continue; }
                float d = upwell[i] / H + AbyssExchangePerS;
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++)
                {
                    int j = adj.nb[k];
                    if (!ocean[j]) continue;
                    float3 e = pos[j] - pos[i];
                    float len = math.length(e);
                    if (len <= 0f) continue;
                    float u = math.dot(0.5f * (gyre[i] + gyre[j] + ot[i] + ot[j]), e / len);
                    float c = kd * w / a[i] + (u < 0f ? -u * len * w / (a[i] * radiusM) : 0f);
                    coef[k] = c; d += c;
                }
                diag[i] = d;
                b[i] = (upwell[i] / H + AbyssExchangePerS) * abyssPsu - ReferenceSalinity * fresh[i] / H;
            }
            // each row scaled by its diagonal (the rates are ~1e-5 1/s and the forcing ~1e-9 psu/s: unscaled, the solver's
            // float arithmetic breaks down)
            for (int i = 0; i < n; i++)
            {
                if (!ocean[i]) continue;
                float inv = 1f / diag[i];
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++) coef[k] *= inv;
                b[i] *= inv; diag[i] = 1f;
            }
            void Apply(float[] x, float[] y)
            {
                System.Threading.Tasks.Parallel.For(0, n, i =>
                {
                    if (!ocean[i]) { y[i] = x[i]; return; }
                    float s = x[i];
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++) if (coef[k] != 0f) s -= coef[k] * x[adj.nb[k]];
                    y[i] = s;
                });
            }
            var x0 = (float[])start.Clone();
            OceanGyres.BiCgStab(Apply, b, x0, diag, 1500, 1e-5);
            return x0;
        }

        /// <summary>Σ_j w·(φ_j − φ_i) = rhs_i over ocean–ocean edges (no flow through coasts), solved by Jacobi-preconditioned
        /// conjugate gradients with a tiny shift for the free constant; rhs sums to zero over each ocean.</summary>
        static void SolvePoisson(MeshAdjacency adj, bool[] ocean, float[] a, float[] rhs, float[] phi)
        {
            int n = phi.Length;
            const float w = 0.57735027f, eps = 1e-6f;
            var diag = new float[n];
            for (int i = 0; i < n; i++)
            {
                if (!ocean[i]) { diag[i] = 1f; continue; }
                float d = eps * a[i];
                for (int k = adj.start[i]; k < adj.start[i + 1]; k++) if (ocean[adj.nb[k]]) d += w;
                diag[i] = d;
            }
            void Apply(float[] x, float[] y)
            {
                System.Threading.Tasks.Parallel.For(0, n, i =>
                {
                    if (!ocean[i]) { y[i] = x[i]; return; }
                    float s = eps * a[i] * x[i];
                    for (int k = adj.start[i]; k < adj.start[i + 1]; k++) { int j = adj.nb[k]; if (ocean[j]) s += w * (x[i] - x[j]); }
                    y[i] = s;
                });
            }
            // the operator is −Laplacian (+shift), so solve for −rhs
            var r = new float[n]; var z = new float[n]; var p = new float[n]; var q = new float[n]; var b = new float[n];
            for (int i = 0; i < n; i++) b[i] = ocean[i] ? -rhs[i] : 0f;
            System.Array.Clear(phi, 0, n);
            double rz = 0, bb = 0;
            for (int i = 0; i < n; i++) { r[i] = b[i]; z[i] = r[i] / diag[i]; p[i] = z[i]; rz += (double)r[i] * z[i]; bb += (double)b[i] * b[i]; }
            if (bb == 0) return;
            double tol = 1e-12 * bb;
            for (int it = 0; it < 4000; it++)
            {
                Apply(p, q);
                double pq = 0; for (int i = 0; i < n; i++) pq += (double)p[i] * q[i];
                if (pq <= 0) break;
                double alpha = rz / pq, rr = 0, rzN = 0;
                for (int i = 0; i < n; i++) { phi[i] += (float)(alpha * p[i]); r[i] -= (float)(alpha * q[i]); rr += (double)r[i] * r[i]; }
                if (rr <= tol) break;
                for (int i = 0; i < n; i++) { z[i] = r[i] / diag[i]; rzN += (double)r[i] * z[i]; }
                double beta = rzN / rz; rz = rzN;
                for (int i = 0; i < n; i++) p[i] = (float)(z[i] + beta * p[i]);
            }
        }
    }
}
