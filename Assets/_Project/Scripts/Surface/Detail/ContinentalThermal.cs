using PlanetGen.Tectonics;
using Unity.Mathematics;

namespace PlanetGen.Surface.Detail
{
    /// <summary>
    /// Thermal state of continental lithosphere (Docs/World/FINAL_DETAIL_PASS.md §4.3.3, Experimental; elevation
    /// function version 5). The tectonic elevation (TMath.ElevationKm) sets continental height from crust thickness
    /// alone. Real continental lithosphere that was heated recently (orogens, arcs, accreted terranes) stands higher, and
    /// cools and subsides over ~100 Myr, which is why old platforms and cratonic sag basins lie low. Here:
    /// Δ = −A·(1 − e^(−t/τ)) · cf, where t is the time since the last mountain building (the crust's age if never) and
    /// cf the crust fraction of the tectonic thickness. The area-weighted continental mean is subtracted, so the
    /// average continental elevation, which the tectonics calibration already sets, is kept: only the pattern changes.
    /// Derived from the geology (nothing stored). Constants are first guesses (§9 question 7).
    /// </summary>
    public static class ContinentalThermal
    {
        public static float AmplitudeKm = 0.6f;   // tunable (static) while §4.3.3 is being tuned
        public const float TauMyr = 100f;

        /// <summary>Myr since the column's last heating: its last orogeny, or its age if it never had one.</summary>
        public static float ThermalAgeMyr(GeologicalSnapshot s, int i)
        {
            float t = math.max(s.crustAgeMyr[i], 0f);
            if (s.lastOrogenyMyr[i] >= 0f) t = math.min(t, math.max(s.header.timeMyr - s.lastOrogenyMyr[i], 0f));
            return t;
        }

        /// <summary>Elevation offset per vertex, km. vertexArea: any consistent area unit.</summary>
        public static float[] OffsetKm(GeologicalSnapshot s, float[] vertexArea)
        {
            int n = s.VertexCount;
            var h = s.header;
            var P = new TectonicParams { oceanThick = h.oceanicThicknessKm, contThick = h.continentalThicknessKm };
            var off = new float[n]; var cf = new float[n];
            double sumW = 0, sumWD = 0;
            for (int i = 0; i < n; i++)
            {
                cf[i] = TMath.CrustFrac(s.crustThicknessKm[i], P);
                off[i] = -AmplitudeKm * (1f - math.exp(-ThermalAgeMyr(s, i) / TauMyr));
                double w = vertexArea[i] * cf[i];
                sumW += w; sumWD += w * off[i];
            }
            float mean = sumW > 0 ? (float)(sumWD / sumW) : 0f;
            for (int i = 0; i < n; i++) off[i] = (off[i] - mean) * cf[i];
            return off;
        }
    }
}
