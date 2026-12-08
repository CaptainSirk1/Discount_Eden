using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Global climate history (Docs/Surface/SURFACE_COMPOSITION.md §5.2, Experimental). Integrated in fixed steps from
    /// formation, because CO₂ drawdown makes the equilibrium temperature change with time. Depends only on the
    /// settings, not on the tectonic state, so it is computed once per settings change and cached.
    ///
    /// Per step:
    ///   equilibrium T from the current CO₂ (SimpleClimate, with water-vapour feedback);
    ///   highlands and basins relax toward it (cooling time scaled by the greenhouse; basins basinCoolingFactor slower);
    ///   steam vs liquid from the basin temperature;
    ///   silicate weathering rate r = exp(0.07 (T_highland − 288 K)), clamped to [0.01, 5] (≈ doubling per 10 K),
    ///   only with liquid, unfrozen water;
    ///   cumulative weathering H += r dt / weatheringTimescale;
    ///   carbon cycle: dp_CO₂/dt = outgassing − κ r √p_CO₂, κ = 0.002 /Myr/√bar. Outgassing is constant, calibrated so
    ///   p_CO₂ = 0.0004 bar at 288 K is a steady state (× outgassingRelative). Buried carbonate accumulates the
    ///   drawdown (bar equivalent).
    /// Outputs at each step k (time k·dt): a = (T_highland K, T_basin K, p_CO₂ bar, H), b = (carbonate bar, liquid
    /// share, frozen 0/1, equilibrium K).
    /// </summary>
    [BurstCompile]
    public struct ClimateHistoryJob : IJob
    {
        public const float Kappa = 0.002f;
        public const float EarthCO2Bar = 0.0004f;
        /// <summary>Cap of the temperature boost of weathering (reached at ~311 K). Without it the hot transient right
        /// after the oceans form (highlands still ~150 °C) drew CO₂ down to ~1e-5 bar and weathered every surface
        /// completely within ~30 Myr.</summary>
        public const float MaxRate = 5f;

        public SurfaceParams S;              // initial settings (atmosphere at formation)
        public float dtMyr;
        public int overrideEquilibrium;      // 1: use S.equilibriumTempK as given
        public float coolingSettingMyr, referenceFactor, weatheringTauMyr, outgassingRelative;
        public int carbonCycle;
        public NativeArray<float4> a, b;     // steps + 1

        public void Execute()
        {
            float dry0 = S.dryPressureBar;
            float pCO2 = S.atmA.y * dry0;
            float pOther = math.max(dry0 - pCO2, 0f);
            float outgas = outgassingRelative * Kappa * math.sqrt(EarthCO2Bar);
            float tH = S.initialTempK, tB = S.initialTempK, H = 0f, carb = 0f;

            for (int k = 0; k < a.Length; k++)
            {
                var St = WithCO2(S, pCO2, pOther);
                float teq = overrideEquilibrium != 0 ? S.equilibriumTempK : SimpleClimate.EquilibriumK(St, out _);
                var basin = SimpleClimate.StateAt(St, tB);
                a[k] = new float4(tH, tB, pCO2, H);
                b[k] = new float4(carb, basin.liquidFrac, basin.frozen ? 1f : 0f, teq);
                if (k == a.Length - 1) break;

                // relax toward the current equilibrium
                float g = SimpleClimate.GreenhouseFactor(SimpleClimate.StateAt(St, teq).depth);
                float tau = math.max(coolingSettingMyr * g / referenceFactor, 1e-3f);
                tH = teq + (tH - teq) * math.exp(-dtMyr / tau);
                tB = teq + (tB - teq) * math.exp(-dtMyr / (tau * math.max(S.basinCoolingFactor, 1f)));

                // weathering and the carbon cycle (needs open liquid water)
                bool wet = basin.liquidFrac > 0.05f && !basin.frozen;
                float r = wet ? math.clamp(math.exp(0.07f * (tH - 288f)), 0.01f, MaxRate) : 0f;
                H += r * dtMyr / math.max(weatheringTauMyr, 1e-3f);
                if (carbonCycle != 0)
                {
                    const int sub = 10;
                    float h = dtMyr / sub;
                    for (int s = 0; s < sub; s++)
                    {
                        float draw = math.min(Kappa * r * math.sqrt(math.max(pCO2, 0f)) * h, pCO2);
                        pCO2 = math.max(pCO2 + outgas * h - draw, 0f);
                        carb += draw;
                    }
                }
            }
        }

        /// <summary>Settings with the CO₂ partial pressure replaced (other dry gases unchanged).</summary>
        public static SurfaceParams WithCO2(in SurfaceParams S, float pCO2, float pOther)
        {
            var St = S;
            float dry = math.max(pOther + pCO2, 1e-9f);
            float otherShare = math.max(1f - S.atmA.y, 1e-9f);
            float scale = pOther / dry / otherShare;     // other gases keep their relative amounts
            St.dryPressureBar = pOther + pCO2;
            St.atmA = new float4(S.atmA.x * scale, pCO2 / dry, 0f, S.atmA.w * scale);
            St.atmB = S.atmB * scale;
            return St;
        }

        /// <summary>Linear interpolation of a history table at time t (clamped to its range).</summary>
        public static float4 Sample(NativeArray<float4> table, float dtMyr, float t)
        {
            float x = math.clamp(t / dtMyr, 0f, table.Length - 1);
            int i = math.min((int)x, table.Length - 2);
            if (i < 0) return table[0];
            return math.lerp(table[i], table[i + 1], x - i);
        }
    }
}
