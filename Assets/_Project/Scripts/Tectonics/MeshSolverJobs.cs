using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace PlanetGen.Tectonics.MeshSim
{
    // ---------------------------------------------------------------------------------
    // Crustal strength as an edge-spring network, solved for velocity each step.
    //
    //   minimise   sum_i A_i |v_i - d_i|^2  +  sum_edges k_ij ((v_j - v_i) . e_ij)^2        v_i tangent at p_i
    //
    // d_i is the target velocity (convective drive + slab pull, MeshVelocityJob), A_i the dual area (basal traction)
    // and e_ij the unit CHORD between the two vertices. (v_j - v_i) . e_ij is the rate the edge stretches; it is
    // exactly zero for every rigid rotation of the sphere, so coherent plate motion costs nothing and only strain is
    // resisted. The normal equations
    //
    //   (A + K) v = A d,     (K v)_i = P_i sum_j k_ij ((v_i - v_j) . e_ij) e_ij,  P_i = tangent projection
    //
    // are symmetric positive definite and solved with Jacobi-preconditioned conjugate gradients, warm-started from the
    // previous velocity. Every CG iteration is one parallel one-ring sweep (MeshSpringApplyJob) plus one serial job for
    // the dot products and vector updates (MeshSpringIterateJob); once converged, the remaining iterations return at once.
    //
    // Why not the local constraint passes alone: under a uniform stretch every vertex is pulled equally toward both
    // neighbours, so local corrections cancel and homogeneous extension of a continent interior is never resisted
    // (measured: an intact 2 Gyr craton over an upwelling thinned 35 -> 28 km in 100 Myr with almost no damage).
    // The solve transmits force across the whole stiff region.
    //
    // STIFFNESS. k_ij = Abar_ij (l_ij / |e|)^2 : a region of intact crust behaves rigidly over about l_ij.
    //   l_ij = plateCoherence * S_eff * lerp(oceanicCoherence, 1, min crust type of the pair)
    //   S_eff = S (1 - D) + min(F, S) D,  S = 1 - exp(-x),  x = strength exponent
    //   (MeshLimits.IntactExtension without extMax), D = worse damage of the pair, F = fracturedCrustResistance.
    //   Converging pairs that can subduct (active trenches, judged from last step's motion) get k = 0.
    //
    // STRESS. The spring force per unit length across an edge, in units of velocityReference x radians:
    //   stress_ij = l_ij^2 eps_ij / velRef,   eps_ij = (v_j - v_i) . e_ij / |e|   (opening rate, 1/Myr)
    // In a stiff block it is the basal drag the block transmits through that edge (about g R^2 / 2 for a block of
    // radius R over a drive gradient g), independent of mesh resolution and of plateCoherence. Once a weak zone fails
    // and the halves separate, each half carries only its own drag and the stress in the intact interiors drops.
    // MeshSpringFinishJob stores the largest opening stress of each vertex in `tension`.
    //
    // The stiffness of every edge is evaluated once per step (MeshSpringSetupJob, per corner) so that a CG iteration
    // is a plain sparse multiply.
    // ---------------------------------------------------------------------------------

    public static class MeshSpring
    {
        public const int AlphaNum = 0, AlphaDen = 1, Rz = 2, RzNew = 3, Rz0 = 4, Beta = 5, Iterations = 6, Done = 7, Count = 8;

        /// <summary>Coherence length l_ij (rad) of the edge between i and j.</summary>
        public static float Coherence(float cfa, float cfb, float agea, float ageb, float Da, float Db, in MeshParams M)
        {
            float x = 0.5f * (MeshLimits.StrengthExponent(cfa, agea, M) + MeshLimits.StrengthExponent(cfb, ageb, M));
            float S = 1f - math.exp(-x);
            float D = math.max(Da, Db);
            float Se = S * (1f - D) + math.min(M.extFractured, S) * D;
            // oceanic lithosphere is far thinner than continental keels: scale its coherence down by crust type
            float cf = math.min(cfa, cfb);
            return M.coherence * Se * math.lerp(M.oceanCoherence, 1f, cf);
        }

        /// <summary>Edge stiffness, symmetric in i and j. 0 for an active trench or with the solver off.</summary>
        public static float Stiffness(int i, int j, float3 pi, float3 pj, float ai, float aj,
            in NativeArray<float> thickness, in NativeArray<float> cfrac, in NativeArray<float> density, in NativeArray<float> age,
            in NativeArray<float> damage, in NativeArray<float3> vel, in MeshParams M, out float l)
        {
            l = 0f;
            float ti = thickness[i], tj = thickness[j];
            if (MeshLimits.Subducts(ti, cfrac[i], density[i], tj, cfrac[j], density[j], M))
            {
                float3 e = math.normalizesafe(pj - pi);
                if (math.dot(vel[j] - vel[i], e) < 0f) return 0f;   // converging trench: the slab goes under freely
            }
            l = Coherence(cfrac[i], cfrac[j], age[i], age[j], damage[i], damage[j], M);
            float e2 = math.max(math.lengthsq(pj - pi), 1e-12f);
            return 0.5f * (ai + aj) * l * l / e2;
        }
    }

    /// <summary>Right-hand side, Jacobi diagonal and the start of CG: b = A d, x = warm start, Ax.</summary>
    [BurstCompile]
    public struct MeshSpringSetupJob : IJobParallelFor
    {
        public MeshParams M;
        /// <summary>Start from <see cref="start"/> = sx (the previous solution) instead of vel. Off: vel, as before.</summary>
        public bool fromSolution;
        [ReadOnly] public NativeArray<int> V, O, vc;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float3> pos, vel, velNext;
        [ReadOnly] public NativeArray<float3> start;
        [ReadOnly] public NativeArray<float> area, thickness, cfrac, density, age, damage;
        [WriteOnly] public NativeArray<float3> sb, sr, sz, sp;
        [WriteOnly] public NativeArray<float> sdiag, spart;
        /// <summary>Per corner c: stiffness and coherence of the edge V[c] -> V[Next(c)]. Each corner belongs to
        /// exactly one vertex's ring, so the parallel writes never collide.</summary>
        [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> kc, lc;

        public void Execute(int i)
        {
            if (alive[i] == 0) { spart[i] = 0f; return; }
            float3 pi = pos[i];
            float ai = area[i];
            var x0 = fromSolution ? start : vel;
            float3 x = x0[i] - pi * math.dot(x0[i], pi);   // warm start: last step's velocity, or last step's solution
            float3 b = velNext[i] * ai;
            float3 Ax = x * ai;
            float diag = ai;
            int c0 = vc[i], c = c0, n = 0;
            do
            {
                int j = V[MeshTopo.Next(c)];
                float3 pj = pos[j];
                float k = MeshSpring.Stiffness(i, j, pi, pj, ai, area[j], thickness, cfrac, density, age, damage, vel, M, out float l);
                kc[c] = k; lc[c] = l;
                if (k > 0f)
                {
                    float3 e = math.normalizesafe(pj - pi);
                    float3 xj = x0[j] - pj * math.dot(x0[j], pj);
                    Ax += e * (k * math.dot(x - xj, e));
                    float3 et = e - pi * math.dot(e, pi);
                    diag += k * math.lengthsq(et);
                }
                c = MeshTopo.Next(O[MeshTopo.Next(c)]);
            } while (c != c0 && ++n < MeshTopo.MaxRing);
            Ax -= pi * math.dot(Ax, pi);
            b -= pi * math.dot(b, pi);
            float3 r = b - Ax;
            float3 z = r / diag;
            sb[i] = b; sr[i] = r; sz[i] = z; sp[i] = z; sdiag[i] = diag;
            spart[i] = math.dot(r, z);
        }
    }

    /// <summary>Starts the solve: rz = r . z of the warm start (summed in double, in vertex order), and whether it has
    /// already converged.</summary>
    [BurstCompile]
    public struct MeshSpringStartJob : IJob
    {
        public float tolerance;
        [ReadOnly] public NativeArray<float> spart;
        public NativeArray<double> scalars;

        public void Execute()
        {
            double rz = 0;
            for (int i = 0; i < spart.Length; i++) rz += spart[i];
            scalars[MeshSpring.Rz] = rz;
            scalars[MeshSpring.Rz0] = rz;
            scalars[MeshSpring.Iterations] = 0;
            scalars[MeshSpring.Done] = rz > (double)(tolerance * tolerance) * rz ? 0 : 1;
        }
    }

    /// <summary>Ap = (A + K) p, and the per-vertex terms of p . Ap. The one-ring sweep, the expensive part of an
    /// iteration, so it runs in parallel. Returns at once after convergence.</summary>
    [BurstCompile]
    public struct MeshSpringApplyJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<int> V, O, vc;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float3> pos, sp;
        [ReadOnly] public NativeArray<float> area, kc;
        [ReadOnly] public NativeArray<double> scalars;
        [WriteOnly] public NativeArray<float3> sAp;
        [WriteOnly] public NativeArray<float> spart;

        public void Execute(int i)
        {
            if (scalars[MeshSpring.Done] != 0) return;
            if (alive[i] == 0) { spart[i] = 0f; return; }
            float3 pi = pos[i], p = sp[i];
            float3 Ap = p * area[i];
            int c0 = vc[i], c = c0, n = 0;
            do
            {
                float k = kc[c];
                if (k > 0f)
                {
                    int j = V[MeshTopo.Next(c)];
                    float3 e = math.normalizesafe(pos[j] - pi);
                    Ap += e * (k * math.dot(p - sp[j], e));
                }
                c = MeshTopo.Next(O[MeshTopo.Next(c)]);
            } while (c != c0 && ++n < MeshTopo.MaxRing);
            Ap -= pi * math.dot(Ap, pi);
            sAp[i] = Ap;
            spart[i] = math.dot(p, Ap);
        }
    }

    /// <summary>The rest of a CG iteration, serial (light O(V) work; one job instead of five):
    /// alpha = rz / p.Ap, x += alpha p, r -= alpha Ap, z = r / diag, beta = rz_new / rz, p = z + beta p.
    /// Dot products are summed in double, in vertex order. Sets Done once rz falls below tolerance^2 * rz0: from there
    /// alpha would be 0 and further iterations could not change x, so they are skipped.</summary>
    [BurstCompile]
    public struct MeshSpringIterateJob : IJob
    {
        public float tolerance;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float3> sAp;
        [ReadOnly] public NativeArray<float> sdiag, spart;
        public NativeArray<float3> sx, sr, sz, sp;
        public NativeArray<double> scalars;

        public void Execute()
        {
            if (scalars[MeshSpring.Done] != 0) return;
            int n = alive.Length;
            double rz = scalars[MeshSpring.Rz];
            double pAp = 0;
            for (int i = 0; i < n; i++) pAp += spart[i];
            float alpha = pAp > 1e-30 ? (float)(rz / pAp) : 0f;
            double rzNew = 0;
            for (int i = 0; i < n; i++)
            {
                float part = 0f;
                if (alive[i] != 0)
                {
                    float3 r = sr[i] - sAp[i] * alpha;
                    float3 z = r / sdiag[i];
                    sx[i] = sx[i] + sp[i] * alpha; sr[i] = r; sz[i] = z;
                    part = math.dot(r, z);
                }
                rzNew += part;
            }
            float beta = rz > 1e-30 ? (float)(rzNew / rz) : 0f;
            for (int i = 0; i < n; i++)
                if (alive[i] != 0) sp[i] = sz[i] + sp[i] * beta;
            scalars[MeshSpring.Rz] = rzNew;
            scalars[MeshSpring.Iterations] += 1;
            if (!(rzNew > (double)(tolerance * tolerance) * scalars[MeshSpring.Rz0])) scalars[MeshSpring.Done] = 1;
        }
    }

    /// <summary>Writes the solved velocity into velNext and the spring stress into tension.</summary>
    [BurstCompile]
    public struct MeshSpringFinishJob : IJobParallelFor
    {
        public MeshParams M;
        [ReadOnly] public NativeArray<int> V, O, vc;
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float3> pos, sx;
        [ReadOnly] public NativeArray<float> thickness, density, kc, lc;
        [WriteOnly] public NativeArray<float3> velNext;
        [WriteOnly] public NativeArray<float> tension;

        public void Execute(int i)
        {
            if (alive[i] == 0) return;
            float3 pi = pos[i], xi = sx[i];
            float best = 0f;
            float norm = 1f / M.P.velRef;
            int c0 = vc[i], c = c0, n = 0;
            do
            {
                int j = V[MeshTopo.Next(c)];
                float3 pj = pos[j];
                float k = kc[c], l = lc[c];
                if (k > 0f && !MeshLimits.Boundary(thickness[i], density[i], thickness[j], density[j], M))
                {
                    float3 d = pj - pi;
                    float len = math.max(math.length(d), 1e-9f);
                    float eps = math.dot(sx[j] - xi, d / len) / len;   // opening strain rate, 1/Myr
                    // opening counts fully, closing at compStress (crust is stronger in compression)
                    best = math.max(best, l * l * (eps > 0f ? eps : -eps * M.compStress) * norm);
                }
                c = MeshTopo.Next(O[MeshTopo.Next(c)]);
            } while (c != c0 && ++n < MeshTopo.MaxRing);
            velNext[i] = xi - pi * math.dot(xi, pi);
            tension[i] = best;
        }
    }

    public static class MeshSpringSchedule
    {
        /// <summary>Chains the CG solve after dep. Result in velNext (target velocities with crustal strength applied)
        /// and tension (spring stress). iterations = maximum count; the solve stops once converged.</summary>
        public static JobHandle Schedule(SphereMeshState s, in MeshParams M, int iterations, float tolerance, JobHandle dep)
            => Schedule(s, M, iterations, tolerance, false, dep);

        /// <summary>fromSolution: warm-start from sx, the previous step's solution (carried through topology edits),
        /// instead of the inertia-lagged vel. With vel the solve restarts from far away every step; with sx the
        /// iterations accumulate across steps while the solution changes slowly. Experimental (2026-12-10).</summary>
        public static JobHandle Schedule(SphereMeshState s, in MeshParams M, int iterations, float tolerance, bool fromSolution, JobHandle dep)
        {
            int cap = s.VCap;
            var h = new MeshSpringClearJob { scalars = s.springScalars }.Schedule(dep);
            h = new MeshSpringSetupJob
            {
                M = M, fromSolution = fromSolution, start = s.sx,
                V = s.V, O = s.O, vc = s.vc, alive = s.alive, pos = s.pos, vel = s.vel, velNext = s.velNext,
                area = s.area, thickness = s.thickness, cfrac = s.cfrac, density = s.density, age = s.age, damage = s.damage,
                sb = s.sb, sr = s.sr, sz = s.sz, sp = s.sp, sdiag = s.sdiag, spart = s.spart, kc = s.kc, lc = s.lc
            }.Schedule(cap, 128, h);
            // sx = the start vector, tangent-projected at the current positions
            if (fromSolution) h = new MeshSpringProjectXJob { alive = s.alive, pos = s.pos, sx = s.sx }.Schedule(cap, 512, h);
            else h = new MeshSpringInitXJob { alive = s.alive, pos = s.pos, vel = s.vel, sx = s.sx }.Schedule(cap, 512, h);
            h = new MeshSpringStartJob { tolerance = tolerance, spart = s.spart, scalars = s.springScalars }.Schedule(h);
            for (int it = 0; it < iterations; it++)
            {
                h = new MeshSpringApplyJob
                {
                    V = s.V, O = s.O, vc = s.vc, alive = s.alive, pos = s.pos, sp = s.sp, area = s.area, kc = s.kc,
                    scalars = s.springScalars, sAp = s.sAp, spart = s.spart
                }.Schedule(cap, 128, h);
                h = new MeshSpringIterateJob
                {
                    tolerance = tolerance, alive = s.alive, sAp = s.sAp, sdiag = s.sdiag, spart = s.spart,
                    sx = s.sx, sr = s.sr, sz = s.sz, sp = s.sp, scalars = s.springScalars
                }.Schedule(h);
            }
            h = new MeshSpringFinishJob
            {
                M = M, V = s.V, O = s.O, vc = s.vc, alive = s.alive, pos = s.pos, sx = s.sx,
                thickness = s.thickness, density = s.density, kc = s.kc, lc = s.lc,
                velNext = s.velNext, tension = s.tension
            }.Schedule(cap, 128, h);
            return h;
        }
    }

    [BurstCompile]
    public struct MeshSpringClearJob : IJob
    {
        public NativeArray<double> scalars;
        public void Execute() { for (int k = 0; k < scalars.Length; k++) scalars[k] = 0; }
    }

    [BurstCompile]
    public struct MeshSpringInitXJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float3> pos, vel;
        [WriteOnly] public NativeArray<float3> sx;
        public void Execute(int i)
        {
            if (alive[i] == 0) return;
            float3 p = pos[i], v = vel[i];
            sx[i] = v - p * math.dot(v, p);
        }
    }

    /// <summary>Warm start from the previous solution: sx projected onto the tangent plane at the current position.</summary>
    [BurstCompile]
    public struct MeshSpringProjectXJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<byte> alive;
        [ReadOnly] public NativeArray<float3> pos;
        public NativeArray<float3> sx;
        public void Execute(int i)
        {
            if (alive[i] == 0) return;
            float3 p = pos[i], v = sx[i];
            sx[i] = v - p * math.dot(v, p);
        }
    }
}
