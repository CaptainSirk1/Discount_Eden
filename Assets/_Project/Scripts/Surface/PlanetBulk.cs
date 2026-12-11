using Unity.Mathematics;

namespace PlanetGen.Surface
{
    /// <summary>What the bulk planet model derives from radius, surface gravity and water inventory.</summary>
    public struct PlanetBulkState
    {
        public float gravityMin, gravityMax;   // plausible range for this radius and water inventory, m/s²
        public float gravity;                  // the setting clamped to the range, m/s² (what the climate uses)
        public bool clamped;                   // the setting was outside the range
        public bool waterFits;                 // false: the water inventory alone is larger than the planet
        public float massEarth;                // total mass, Earth masses
        public float densityKgM3;              // bulk density
        public float coreMassFraction;         // iron core / rock + iron (Earth ≈ 0.32)
        public float waterMassFraction;        // water / total mass
        public float escapeVelocityKms;
    }

    /// <summary>
    /// Bulk planet model (Docs/Surface/CLOUDS.md §2.3, Experimental): three layers, always in this order: an iron core,
    /// a rock mantle and the water inventory as an outer water/ice shell. Users set radius and surface gravity; the
    /// core fraction and the plausible gravity range follow from them and the water inventory, so an icy planet is
    /// light and never carries iron near its surface.
    ///   rocky part   R = (1.07 − 0.21·CMF)·M^e  (Earth units; Zeng et al. 2016, e = 1/3.7 at ≥ 1 M⊕ and 1/3.3 below,
    ///                fitted here because small bodies are less compressed: Earth, Venus, Mars, Mercury, Moon within 3%)
    ///   water shell  added by volume at 1300 kg/m³ (Ganymede within 0.4%)
    ///   range        CMF 0 (no core) to 0.7 (Mercury-like)
    /// Managed code: evaluated on settings changes, not per frame or per vertex.
    /// </summary>
    public static class PlanetBulk
    {
        public const double G = 6.674e-11, EarthMassKg = 5.972e24, EarthRadiusM = 6.371e6;
        public const double WaterShellDensity = 1300.0;   // kg/m³, water and compressed ice
        public const float MaxCoreMassFraction = 0.7f;
        public const float EarthGravity = 9.81f;
        const double WaterDensity = 1000.0;               // liquid-equivalent inventory → kg

        /// <summary>Radius (m) of a planet of total mass M (Earth masses), core mass fraction cmf of its rocky part
        /// and water mass waterKg. NaN when the water outweighs the planet.</summary>
        public static double RadiusM(double massEarth, double cmf, double waterKg)
        {
            double rocky = massEarth - waterKg / EarthMassKg;
            if (rocky <= 0.0) return double.NaN;
            double e = rocky >= 1.0 ? 1.0 / 3.7 : 1.0 / 3.3;
            double rr = (1.07 - 0.21 * cmf) * math.pow(rocky, e) * EarthRadiusM;
            double v = 4.0 / 3.0 * math.PI_DBL * rr * rr * rr + waterKg / WaterShellDensity;
            return math.pow(v * 3.0 / (4.0 * math.PI_DBL), 1.0 / 3.0);
        }

        /// <summary>Total mass (Earth masses) for which the planet has radius radiusM (radius grows with mass).</summary>
        public static double MassFor(double radiusM, double cmf, double waterKg)
        {
            double lo = waterKg / EarthMassKg * (1.0 + 1e-9) + 1e-12, hi = 1000.0;
            for (int k = 0; k < 100; k++)
            {
                double m = math.sqrt(lo * hi);
                double r = RadiusM(m, cmf, waterKg);
                if (double.IsNaN(r) || r < radiusM) lo = m; else hi = m;
            }
            return math.sqrt(lo * hi);
        }

        static double GravityOf(double massEarth, double radiusM) => G * massEarth * EarthMassKg / (radiusM * radiusM);

        /// <summary>Water inventory in km³ of liquid water → kg.</summary>
        public static double WaterKg(float waterKm3) => math.max(waterKm3, 0f) * 1e9 * WaterDensity;

        /// <summary>Derives the bulk state from the radius (km), the gravity setting (m/s²) and the water inventory (km³).</summary>
        public static PlanetBulkState Derive(float radiusKm, float gravitySetting, float waterKm3)
        {
            double R = math.max(radiusKm, 1f) * 1000.0;
            double w = WaterKg(waterKm3);
            var s = new PlanetBulkState();

            // the water alone as a ball: if it is larger than the planet, no composition fits
            double waterOnlyR = math.pow(w / WaterShellDensity * 3.0 / (4.0 * math.PI_DBL), 1.0 / 3.0);
            s.waterFits = waterOnlyR < R;

            double mMin = MassFor(R, 0.0, w), mMax = MassFor(R, MaxCoreMassFraction, w);
            s.gravityMin = (float)GravityOf(mMin, R);
            s.gravityMax = (float)GravityOf(mMax, R);
            s.gravity = math.clamp(gravitySetting, s.gravityMin, s.gravityMax);
            s.clamped = s.gravity != gravitySetting;

            // core fraction for the gravity used: gravity grows with the core fraction at a fixed radius
            double lo = 0.0, hi = MaxCoreMassFraction, m = mMin;
            for (int k = 0; k < 40; k++)
            {
                double c = 0.5 * (lo + hi);
                m = MassFor(R, c, w);
                if (GravityOf(m, R) < s.gravity) lo = c; else hi = c;
            }
            s.coreMassFraction = (float)(0.5 * (lo + hi));
            s.massEarth = (float)(s.gravity * R * R / G / EarthMassKg);
            double massKg = s.massEarth * EarthMassKg;
            s.densityKgM3 = (float)(massKg / (4.0 / 3.0 * math.PI_DBL * R * R * R));
            s.waterMassFraction = (float)math.min(w / massKg, 1.0);
            s.escapeVelocityKms = (float)(math.sqrt(2.0 * G * massKg / R) / 1000.0);
            return s;
        }

        /// <summary>Atmospheric scale height H = R·T / (M·g), km. Molar mass in kg/mol.</summary>
        public static float ScaleHeightKm(float tempK, float molarMassKgMol, float gravity)
            => 8.314f * tempK / (math.max(molarMassKgMol, 1e-3f) * math.max(gravity, 1e-3f)) / 1000f;

        /// <summary>Mean molar mass (kg/mol) of the atmosphere: dry gases by mole fraction (CompositionFractions order
        /// N₂, CO₂, −, O₂ / CH₄, SO₂) at dryBar, plus water vapour at vapourBar.</summary>
        public static float MolarMassKgMol(float4 atmA, float2 atmB, float dryBar, float vapourBar)
        {
            float dry = atmA.x * 0.028014f + atmA.y * 0.04401f + atmA.w * 0.031998f + atmB.x * 0.016043f + atmB.y * 0.064066f;
            float sumF = atmA.x + atmA.y + atmA.w + atmB.x + atmB.y;
            dry = sumF > 1e-6f ? dry / sumF : 0.029f;
            float P = math.max(dryBar, 0f) + math.max(vapourBar, 0f);
            if (P <= 1e-9f) return dry;
            return (dry * math.max(dryBar, 0f) + 0.018015f * math.max(vapourBar, 0f)) / P;
        }
    }
}
