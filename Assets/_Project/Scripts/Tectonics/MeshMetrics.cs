using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Unity.Mathematics;

namespace PlanetGen.Tectonics.MeshSim
{
    // ---------------------------------------------------------------------------------
    // EVALUATION METRICS (Experimental). Read-only measurements of a SphereMeshState, used by the batch runner to
    // compare seeds, settings and code changes. Nothing here feeds back into the simulation, and none of it is a
    // downstream data contract. See Docs/Tectonics/TECTONICS.md, "Evaluation harness".
    //
    // Units: area fractions are of the planet surface; thickness and elevation km; age Myr; speed rad/Myr.
    // "Continental" = thickness > 0.75 x continentThicknessKm, the same threshold as MeshDiagnostics.
    // ---------------------------------------------------------------------------------

    public struct MeshMetricsConfig
    {
        /// <summary>Connected continental regions at least this share of the surface count as continents (Earth's
        /// smallest continent, Australia, is ~1.5%); smaller ones count as fragments.</summary>
        public float continentMinSurfaceFrac;
        /// <summary>Regions with fewer vertices than this are specks (mesh noise), not fragments.</summary>
        public int fragmentMinVertices;

        public static MeshMetricsConfig Default => new MeshMetricsConfig { continentMinSurfaceFrac = 0.01f, fragmentMinVertices = 3 };
    }

    /// <summary>Metrics of one simulation state.</summary>
    public sealed class MeshSnapshot
    {
        public float timeMyr;
        public int step, vertexCount;
        public ulong stateHash;

        public float continentalAreaFrac, buoyantAreaFrac, felsicAreaFrac;
        public int continentCount, fragmentCount, speckCount;
        public float largestFrac, secondFrac;        // surface fractions of the two largest continental regions
        public float largestShare;                   // share of all continental area in the largest region
        public float inContinentsShare;              // share of continental area in regions >= continentMinSurfaceFrac
        /// <summary>|area-weighted mean position| of continental crust: 1 = all in one spot, ~0 = spread evenly.
        /// High values mean a supercontinent or a hemispheric cluster.</summary>
        public float aggregation;

        public float contThickness, oceanThickness;  // km, area-weighted means
        public float contElevation, oceanElevation;  // km, MakePoint's rough isostatic elevation (TMath.ElevationKm)
        public float contAge, oceanAge;              // Myr
        public float meanSpeed, contSpeed;           // rad/Myr
        public float relResidual, relFelsicResidual; // ledger residual / total
        public float crustVolume, felsicVolume, reservoir; // km^3
        public int invertedTriangles = -1;           // only filled where the topology validator ran
        // convection cells (rates since the previous snapshot passed to Compute, or since Begin)
        public float liveCells;                      // cells with amplitude > 0
        public float meanAmplitude;                  // mean amplitude over all slots
        public float convJitter;                     // mean |temp change| per live cell per step
        public float convFlipsPerCellGyr;            // hot <-> cold sign flips (|temp| >= 0.1 both sides) per live cell per Gyr
        public double diagJitter, diagFlips, diagCellSteps, diagBirths; // cumulative counters at this snapshot
        // output fields (area-weighted means over the whole surface; they feed the preview and the export, not the motion)
        public float meanOrogeny, meanArc, meanShear, meanExtension, meanHotspot, meanDamage;
        public float elevationSd;                    // km, area-weighted standard deviation of TMath.ElevationKm
        public string validation = "";               // "", "ok" or the first validator error

        /// <summary>Continental area fraction per equal-area bin (MeshMetrics.BinCount), for the repetition metrics.</summary>
        public float[] occupancy;
        /// <summary>Area-weighted mean continental velocity per bin (rad/Myr, tangent 3-vectors; zero where no continent).</summary>
        public float3[] binVelocity;
        /// <summary>Surface fractions of every region with >= fragmentMinVertices vertices, largest first.</summary>
        public float[] regionFracs;

        public static readonly string CsvHeader =
            "seed,step,timeMyr,vertexCount,stateHash,continentalAreaFrac,buoyantAreaFrac,felsicAreaFrac," +
            "continentCount,fragmentCount,speckCount,largestFrac,secondFrac,largestShare,inContinentsShare,aggregation," +
            "contThicknessKm,oceanThicknessKm,contElevationKm,oceanElevationKm,contAgeMyr,oceanAgeMyr," +
            "meanSpeed,contSpeed,relResidual,relFelsicResidual,crustVolumeKm3,felsicVolumeKm3,reservoirKm3,invertedTriangles," +
            "liveCells,meanAmplitude,convJitter,convFlipsPerCellGyr,cellBirths," +
            "meanOrogeny,meanArc,meanShear,meanExtension,meanHotspot,meanDamage,elevationSdKm,validation";

        public string ToCsv(int seed)
        {
            var c = CultureInfo.InvariantCulture;
            string F(float v) => v.ToString("G6", c);
            return string.Join(",", new[]
            {
                seed.ToString(c), step.ToString(c), F(timeMyr), vertexCount.ToString(c), stateHash.ToString("X16"),
                F(continentalAreaFrac), F(buoyantAreaFrac), F(felsicAreaFrac),
                continentCount.ToString(c), fragmentCount.ToString(c), speckCount.ToString(c),
                F(largestFrac), F(secondFrac), F(largestShare), F(inContinentsShare), F(aggregation),
                F(contThickness), F(oceanThickness), F(contElevation), F(oceanElevation), F(contAge), F(oceanAge),
                F(meanSpeed), F(contSpeed), F(relResidual), F(relFelsicResidual), F(crustVolume), F(felsicVolume), F(reservoir),
                invertedTriangles.ToString(c),
                F(liveCells), F(meanAmplitude), F(convJitter), F(convFlipsPerCellGyr), diagBirths.ToString("G6", c),
                F(meanOrogeny), F(meanArc), F(meanShear), F(meanExtension), F(meanHotspot), F(meanDamage), F(elevationSd),
                "\"" + (validation ?? "").Replace("\"", "'").Replace("\n", " | ") + "\""
            });
        }
    }

    public static class MeshMetrics
    {
        // Equal-area bins: uniform bands in z (Lambert cylindrical), equal longitude sectors. 16 x 32 = 512 bins of
        // ~1000 km across on an Earth-sized planet; coarse on purpose (continent-scale, insensitive to mesh noise).
        public const int BandCount = 16, SectorCount = 32, BinCount = BandCount * SectorCount;

        public static int Bin(float3 p)
        {
            int band = math.clamp((int)((p.z + 1f) * 0.5f * BandCount), 0, BandCount - 1);
            float lon = math.atan2(p.y, p.x);                       // -pi..pi
            int sector = math.clamp((int)((lon + math.PI) / (2f * math.PI) * SectorCount), 0, SectorCount - 1);
            return band * SectorCount + sector;
        }

        public static MeshSnapshot Compute(SphereMeshState s, in MeshParams M, in MeshDiagnostics d, int step, MeshMetricsConfig cfg,
                                           MeshSnapshot previous = null)
        {
            var snap = new MeshSnapshot { timeMyr = d.timeMyr, step = step, stateHash = StateHash(s) };

            // ---- convection cells: live count, and flicker since the previous snapshot ----
            {
                int live = 0; float amp = 0f;
                for (int k = 0; k < s.ConvCount; k++) { float a = s.conv[k].amplitude; amp += a; if (a > 0f) live++; }
                snap.liveCells = live; snap.meanAmplitude = s.ConvCount > 0 ? amp / s.ConvCount : 0f;
                snap.diagJitter = s.convDiag[ConvDiag.JitterSum]; snap.diagFlips = s.convDiag[ConvDiag.Flips];
                snap.diagCellSteps = s.convDiag[ConvDiag.CellSteps]; snap.diagBirths = s.convDiag[ConvDiag.Births];
                double j0 = previous?.diagJitter ?? 0, f0 = previous?.diagFlips ?? 0, n0 = previous?.diagCellSteps ?? 0;
                double dn = snap.diagCellSteps - n0;
                if (dn > 0)
                {
                    snap.convJitter = (float)((snap.diagJitter - j0) / dn);
                    snap.convFlipsPerCellGyr = (float)((snap.diagFlips - f0) / dn / math.max(M.P.dt, 1e-6f) * 1000.0);
                }
            }
            float contLimit = 0.75f * M.P.contThick;
            int cap = s.VCap;

            // ---- per-vertex pass ----
            var isCont = new bool[cap];
            double A = 0, Ac = 0, Ab = 0, Af = 0;
            double tC = 0, tO = 0, eC = 0, eO = 0, aC = 0, aO = 0;
            double sOro = 0, sArc = 0, sShear = 0, sExt = 0, sHot = 0, sDmg = 0, sE = 0, sE2 = 0;
            double3 centroid = 0;
            var binAll = new double[BinCount]; var binCont = new double[BinCount]; var binVel = new double3[BinCount];
            int nv = 0;
            for (int i = 0; i < cap; i++)
            {
                if (s.alive[i] == 0) continue;
                nv++;
                double a = s.area[i];
                float t = s.thickness[i], age = s.age[i];
                float3 p = s.pos[i];
                float elev = TMath.ElevationKm(t, age, M.P);
                A += a;
                sOro += s.orogeny[i] * a; sArc += s.arc[i] * a; sShear += s.shear[i] * a; sExt += s.extension[i] * a;
                sHot += s.hotspot[i] * a; sDmg += s.damage[i] * a; sE += elev * a; sE2 += (double)elev * elev * a;
                if (s.cfrac[i] >= 0.5f) Ab += a;
                if (s.felsic[i] >= 0.5f * s.volume[i] && s.volume[i] > 0f) Af += a;
                int b = Bin(p);
                binAll[b] += a;
                if (t > contLimit)
                {
                    isCont[i] = true;
                    Ac += a; tC += t * a; eC += elev * a; aC += age * a;
                    centroid += (double3)p * a;
                    binCont[b] += a;
                    binVel[b] += (double3)s.vel[i] * a;
                }
                else { tO += t * a; eO += elev * a; aO += age * a; }
            }
            snap.vertexCount = nv;
            double Ao = A - Ac;
            if (A > 0)
            {
                snap.meanOrogeny = (float)(sOro / A); snap.meanArc = (float)(sArc / A); snap.meanShear = (float)(sShear / A);
                snap.meanExtension = (float)(sExt / A); snap.meanHotspot = (float)(sHot / A); snap.meanDamage = (float)(sDmg / A);
                double me = sE / A; snap.elevationSd = (float)math.sqrt(math.max(0.0, sE2 / A - me * me));
            }
            if (A > 0) { snap.continentalAreaFrac = (float)(Ac / A); snap.buoyantAreaFrac = (float)(Ab / A); snap.felsicAreaFrac = (float)(Af / A); }
            if (Ac > 0)
            {
                snap.contThickness = (float)(tC / Ac); snap.contElevation = (float)(eC / Ac); snap.contAge = (float)(aC / Ac);
                snap.aggregation = (float)(math.length(centroid) / Ac);
            }
            if (Ao > 0) { snap.oceanThickness = (float)(tO / Ao); snap.oceanElevation = (float)(eO / Ao); snap.oceanAge = (float)(aO / Ao); }
            snap.occupancy = new float[BinCount];
            snap.binVelocity = new float3[BinCount];
            for (int b = 0; b < BinCount; b++)
            {
                snap.occupancy[b] = binAll[b] > 0 ? (float)(binCont[b] / binAll[b]) : 0f;
                snap.binVelocity[b] = binCont[b] > 0 ? (float3)(binVel[b] / binCont[b]) : float3.zero;
            }

            // ---- connected continental regions (flood fill over mesh edges) ----
            var visited = new bool[cap];
            var stack = new Stack<int>();
            var regions = new List<(double area, int count)>();
            for (int i = 0; i < cap; i++)
            {
                if (!isCont[i] || visited[i]) continue;
                double ra = 0; int rc = 0;
                visited[i] = true; stack.Push(i);
                while (stack.Count > 0)
                {
                    int v = stack.Pop();
                    ra += s.area[v]; rc++;
                    int c0 = s.vc[v], c = c0, n = 0;
                    do
                    {
                        int w = s.V[MeshTopo.Next(c)];
                        if (isCont[w] && !visited[w]) { visited[w] = true; stack.Push(w); }
                        c = MeshTopo.Next(s.O[MeshTopo.Next(c)]);
                    } while (c != c0 && ++n < MeshTopo.MaxRing);
                }
                regions.Add((ra, rc));
            }
            regions.Sort((x, y) => y.area.CompareTo(x.area));
            var fracs = new List<float>();
            double inCont = 0;
            foreach (var r in regions)
            {
                float f = A > 0 ? (float)(r.area / A) : 0f;
                if (r.count < cfg.fragmentMinVertices) { snap.speckCount++; continue; }
                fracs.Add(f);
                if (f >= cfg.continentMinSurfaceFrac) { snap.continentCount++; inCont += r.area; }
                else snap.fragmentCount++;
            }
            snap.regionFracs = fracs.ToArray();
            snap.largestFrac = fracs.Count > 0 ? fracs[0] : 0f;
            snap.secondFrac = fracs.Count > 1 ? fracs[1] : 0f;
            if (Ac > 0)
            {
                snap.largestShare = regions.Count > 0 ? (float)(regions[0].area / Ac) : 0f;
                snap.inContinentsShare = (float)(inCont / Ac);
            }

            // ---- diagnostics already computed by MeshDiagnostics ----
            snap.meanSpeed = d.meanSpeed; snap.contSpeed = d.continentalSpeed;
            snap.crustVolume = d.crustVolume; snap.felsicVolume = d.felsicVolume; snap.reservoir = d.reservoir;
            snap.relResidual = d.crustVolume > 0f ? d.residual / d.crustVolume : 0f;
            snap.relFelsicResidual = d.felsicVolume > 0f ? d.felsicResidual / d.felsicVolume : 0f;
            return snap;
        }

        /// <summary>FNV-1a hash over the authoritative state: live vertex slots and their position, velocity, volume,
        /// felsic volume, age and damage, live triangles, convection cells, reservoirs and the ledger. Two runs that
        /// agree bit for bit give the same hash.</summary>
        public static ulong StateHash(SphereMeshState s)
        {
            ulong h = 14695981039346656037UL;
            void Mix(uint x) { for (int k = 0; k < 4; k++) { h ^= (x >> (8 * k)) & 0xFF; h *= 1099511628211UL; } }
            void MixF(float f) => Mix(math.asuint(f));
            void Mix3(float3 v) { MixF(v.x); MixF(v.y); MixF(v.z); }
            void MixD(double v) { ulong u = (ulong)BitConverter.DoubleToInt64Bits(v); Mix((uint)u); Mix((uint)(u >> 32)); }

            for (int i = 0; i < s.VCap; i++)
            {
                if (s.alive[i] == 0) continue;
                Mix((uint)i); Mix3(s.pos[i]); Mix3(s.vel[i]);
                MixF(s.volume[i]); MixF(s.felsic[i]); MixF(s.age[i]); MixF(s.damage[i]);
            }
            for (int t = 0; t < s.TCap; t++)
            {
                if (s.triAlive[t] == 0) continue;
                Mix((uint)s.V[t * 3]); Mix((uint)s.V[t * 3 + 1]); Mix((uint)s.V[t * 3 + 2]);
            }
            for (int k = 0; k < s.ConvCount; k++)
            {
                var c = s.conv[k];
                Mix3(c.pos); MixF(c.temp); MixF(c.baseTemp); MixF(c.feedback);
                // lifecycle fields only once they differ from the immortal-cell defaults, so lifecycle-off runs
                // keep the same hashes as runs made before the lifecycle existed
                if (c.phase != ConvPhase.Active || c.generation != 0 || c.amplitude != 1f || c.strength != 0f || c.phaseEnd != float.MaxValue)
                {
                    MixF(c.amplitude); MixF(c.strength); MixF(c.phaseStart); MixF(c.phaseEnd); Mix((uint)c.phase); Mix(c.generation);
                }
                MixD(s.convPool[k]); MixD(s.convAccrete[k]);
            }
            for (int k = 0; k < s.ledger.Length; k++) MixD(s.ledger[k]);
            return h;
        }
    }

    /// <summary>Whole-run measures of how much the continental arrangement changes over geological time, from the
    /// per-sample occupancy maps. Samples before spinUpMyr (continents still forming) are ignored.</summary>
    public sealed class MeshHistorySummary
    {
        public int samples;
        /// <summary>Mean share of bins that are mostly continental (occupancy >= 0.5).</summary>
        public float meanCoverage;
        /// <summary>Share of bins that were mostly continental at any time after spin-up.</summary>
        public float everCovered;
        /// <summary>everCovered / meanCoverage. 1 = continents never moved; higher = they visited more of the planet.</summary>
        public float turnover;
        /// <summary>Mean, over samples, of the best occupancy correlation with any sample at least recurrenceGapMyr
        /// earlier. High = the planet keeps returning to arrangements it had before (static or oscillating).</summary>
        public float recurrence;
        /// <summary>Mean occupancy correlation between samples lagMyr[k] apart. Healthy reorganisation decays
        /// toward 0 with lag; repetitive back-and-forth motion dips and rises again.</summary>
        public float[] lagMyr, lagCorrelation;
        public float meanAggregation, maxAggregation;
        public float meanContinents, meanFragments;
        /// <summary>Full lag curve at every multiple of the sample interval, up to half the analysed span.
        /// occCurve = occupancy correlation (where continents are); velCurve = cosine similarity of the binned
        /// continental velocity (which way they move). Back-and-forth motion: velCurve negative at half the period,
        /// positive again at the full period.</summary>
        public float[] curveLagMyr, occCurve, velCurve;

        public static MeshHistorySummary Compute(IReadOnlyList<MeshSnapshot> all, float spinUpMyr, float recurrenceGapMyr, float[] lags, float sampleIntervalMyr)
        {
            var list = new List<MeshSnapshot>();
            foreach (var s in all) if (s.timeMyr >= spinUpMyr && s.occupancy != null) list.Add(s);
            var r = new MeshHistorySummary { samples = list.Count, lagMyr = lags, lagCorrelation = new float[lags.Length] };
            if (list.Count == 0) return r;

            int B = MeshMetrics.BinCount;
            var ever = new bool[B];
            double cov = 0, agg = 0, cont = 0, frag = 0;
            foreach (var s in list)
            {
                int n = 0;
                for (int b = 0; b < B; b++) if (s.occupancy[b] >= 0.5f) { n++; ever[b] = true; }
                cov += n / (double)B;
                agg += s.aggregation; r.maxAggregation = math.max(r.maxAggregation, s.aggregation);
                cont += s.continentCount; frag += s.fragmentCount;
            }
            int everN = 0; for (int b = 0; b < B; b++) if (ever[b]) everN++;
            r.meanCoverage = (float)(cov / list.Count);
            r.everCovered = everN / (float)B;
            r.turnover = r.meanCoverage > 0f ? r.everCovered / r.meanCoverage : 0f;
            r.meanAggregation = (float)(agg / list.Count);
            r.meanContinents = (float)(cont / list.Count);
            r.meanFragments = (float)(frag / list.Count);

            // correlation matrix (samples x samples) is small: ~80 samples for 4 Gyr at 50 Myr
            int N = list.Count;
            var corr = new float[N, N];
            for (int i = 0; i < N; i++)
                for (int j = 0; j <= i; j++)
                    corr[i, j] = corr[j, i] = i == j ? 1f : Correlation(list[i].occupancy, list[j].occupancy);

            double rec = 0; int recN = 0;
            for (int i = 0; i < N; i++)
            {
                float best = float.NegativeInfinity;
                for (int j = 0; j < i; j++) if (list[i].timeMyr - list[j].timeMyr >= recurrenceGapMyr) best = math.max(best, corr[i, j]);
                if (!float.IsNegativeInfinity(best)) { rec += best; recN++; }
            }
            r.recurrence = recN > 0 ? (float)(rec / recN) : float.NaN;

            // full lag curve over regularly spaced samples (the last sample may be off-grid: skip pairs that don't fit)
            float dtS = math.max(sampleIntervalMyr, 1e-3f);
            int maxK = math.max(1, (int)((list[N - 1].timeMyr - list[0].timeMyr) * 0.5f / dtS));
            r.curveLagMyr = new float[maxK]; r.occCurve = new float[maxK]; r.velCurve = new float[maxK];
            for (int k = 1; k <= maxK; k++)
            {
                double so = 0, sv = 0; int cnt = 0;
                for (int i = 0; i < N; i++)
                    for (int j = i + 1; j < N; j++)
                    {
                        float lag = list[j].timeMyr - list[i].timeMyr;
                        if (math.abs(lag - k * dtS) >= 0.5f * dtS) continue;
                        so += corr[i, j]; sv += Cosine(list[i].binVelocity, list[j].binVelocity); cnt++;
                    }
                r.curveLagMyr[k - 1] = k * dtS;
                r.occCurve[k - 1] = cnt > 0 ? (float)(so / cnt) : float.NaN;
                r.velCurve[k - 1] = cnt > 0 ? (float)(sv / cnt) : float.NaN;
            }

            float tol = 0.5f * math.max(sampleIntervalMyr, 1e-3f);
            for (int k = 0; k < lags.Length; k++)
            {
                double sum = 0; int cnt = 0;
                for (int i = 0; i < N; i++)
                    for (int j = i + 1; j < N; j++)
                        if (math.abs(list[j].timeMyr - list[i].timeMyr - lags[k]) < tol) { sum += corr[i, j]; cnt++; }
                r.lagCorrelation[k] = cnt > 0 ? (float)(sum / cnt) : float.NaN;
            }
            return r;
        }

        /// <summary>Cosine similarity of two binned velocity fields: sum of dot products over sqrt of the summed squared
        /// lengths. +1 = same motion everywhere, -1 = reversed. 0 if either is empty.</summary>
        public static float Cosine(float3[] a, float3[] b)
        {
            if (a == null || b == null) return 0f;
            double d = 0, aa = 0, bb = 0;
            for (int i = 0; i < a.Length; i++) { d += math.dot(a[i], b[i]); aa += math.lengthsq(a[i]); bb += math.lengthsq(b[i]); }
            return aa > 1e-30 && bb > 1e-30 ? (float)(d / math.sqrt(aa * bb)) : 0f;
        }

        /// <summary>Pearson correlation of two occupancy maps (bins are equal-area, so unweighted). 0 if either is uniform.</summary>
        public static float Correlation(float[] a, float[] b)
        {
            int n = a.Length;
            double ma = 0, mb = 0;
            for (int i = 0; i < n; i++) { ma += a[i]; mb += b[i]; }
            ma /= n; mb /= n;
            double sab = 0, saa = 0, sbb = 0;
            for (int i = 0; i < n; i++) { double x = a[i] - ma, y = b[i] - mb; sab += x * y; saa += x * x; sbb += y * y; }
            return saa > 1e-12 && sbb > 1e-12 ? (float)(sab / math.sqrt(saa * sbb)) : 0f;
        }

        public static string CsvHeader(float[] lags)
        {
            var sb = new StringBuilder("seed,samples,meanCoverage,everCovered,turnover,recurrence,meanAggregation,maxAggregation,meanContinents,meanFragments");
            foreach (var l in lags) sb.Append(",lagCorr_").Append(l.ToString("0", CultureInfo.InvariantCulture));
            return sb.Append(",wallSeconds,myrPerSecond,steps,dtMyr").ToString();
        }

        public string ToCsv(int seed, float wallSeconds, float myrPerSecond, int steps, float dt)
        {
            var c = CultureInfo.InvariantCulture;
            string F(float v) => v.ToString("G5", c);
            var sb = new StringBuilder();
            sb.Append(seed.ToString(c)).Append(',').Append(samples.ToString(c)).Append(',').Append(F(meanCoverage)).Append(',')
              .Append(F(everCovered)).Append(',').Append(F(turnover)).Append(',').Append(F(recurrence)).Append(',')
              .Append(F(meanAggregation)).Append(',').Append(F(maxAggregation)).Append(',').Append(F(meanContinents)).Append(',').Append(F(meanFragments));
            foreach (var v in lagCorrelation) sb.Append(',').Append(F(v));
            sb.Append(',').Append(F(wallSeconds)).Append(',').Append(F(myrPerSecond)).Append(',').Append(steps.ToString(c)).Append(',').Append(F(dt));
            return sb.ToString();
        }
    }
}
