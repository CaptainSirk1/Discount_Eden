using Unity.Mathematics;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Look of the atmosphere from space (Docs/Surface/ATMOSPHERE_VIEW.md; Experimental, view only): vertical optical
    /// depths of molecular (Rayleigh) scattering and of hazes from the composition, pressure and gravity, and the ocean
    /// mist schedule. Nothing here feeds back into the climate or the surface state.
    /// </summary>
    public static class AtmosphereOptics
    {
        /// <summary>Earth's vertical Rayleigh optical depth at 650 / 550 / 450 nm (1.013 bar of air, g = 9.81).</summary>
        public static readonly float3 EarthRayleighTau = new float3(0.052f, 0.097f, 0.22f);
        const float EarthMolarMass = 0.02897f, EarthPressureBar = 1.013f, EarthG = 9.81f;
        // Rayleigh cross-section per molecule relative to N₂ (visible): N₂ 1, CO₂ 2.45, O₂ 0.86, CH₄ 2.3, SO₂ 3.7, H₂O 0.66
        const float SigmaN2 = 1f, SigmaCO2 = 2.45f, SigmaO2 = 0.86f, SigmaCH4 = 2.3f, SigmaSO2 = 3.7f, SigmaH2O = 0.66f;
        const float SigmaAir = 0.98f;

        public struct Look
        {
            public float3 rayleighTau;   // vertical optical depth per channel (R, G, B)
            public float hazeTau;        // vertical optical depth of aerosols (all channels)
            public float3 hazeColour;    // single-scattering colour of the aerosols (linear)
        }

        /// <summary>
        /// Rayleigh: τ = τ⊕(λ) · (p / p⊕) · (g⊕ / g) · (μ⊕ / μ) · (σ̄ / σ̄⊕): the column of molecules is p / (g·μ), each
        /// scattering with its relative cross-section. Thick atmospheres saturate to white in the shader (1 − e^−τ).
        /// Hazes (Open: simple stand-ins): sulfate aerosol from SO₂ (pale yellow, Venus), organic haze from CH₄ once
        /// CH₄/CO₂ exceeds ~0.1 (orange, Titan, the Archean haze), and water: condensed steam while vapour is
        /// abundant (white).
        /// </summary>
        public static Look Compute(float4 atmA, float2 atmB, float dryBar, float vapourBar, float g)
        {
            float sumF = math.max(atmA.x + atmA.y + atmA.w + atmB.x + atmB.y, 1e-6f);
            float pN2 = dryBar * atmA.x / sumF, pCO2 = dryBar * atmA.y / sumF, pO2 = dryBar * atmA.w / sumF;
            float pCH4 = dryBar * atmB.x / sumF, pSO2 = dryBar * atmB.y / sumF, pH2O = math.max(vapourBar, 0f);
            float P = pN2 + pCO2 + pO2 + pCH4 + pSO2 + pH2O;
            var look = new Look { hazeColour = new float3(1f, 1f, 1f) };
            if (P <= 1e-9f) return look;
            float sigma = (pN2 * SigmaN2 + pCO2 * SigmaCO2 + pO2 * SigmaO2 + pCH4 * SigmaCH4 + pSO2 * SigmaSO2 + pH2O * SigmaH2O) / P;
            float mu = PlanetBulk.MolarMassKgMol(atmA, atmB, dryBar, vapourBar);
            look.rayleighTau = EarthRayleighTau * (P / EarthPressureBar) * (EarthG / math.max(g, 0.1f))
                               * (EarthMolarMass / math.max(mu, 1e-3f)) * (sigma / SigmaAir);

            // hazes: optical depth per bar of the source gas (stand-ins), and their colours
            float sulfate = 300f * pSO2;                                             // 1 mbar SO₂ → τ ≈ 0.3
            float ratio = pCH4 / math.max(pCO2, 1e-9f);
            float organic = 60f * pCH4 * math.smoothstep(0.08f, 0.3f, ratio);         // Archean haze above CH₄/CO₂ ≈ 0.1
            float steam = 0.6f * math.saturate(pH2O / 50f);                           // a whitening veil while steam lasts
            float sum = sulfate + organic + steam;
            look.hazeTau = sum;
            if (sum > 1e-6f)
                look.hazeColour = (sulfate * new float3(1f, 0.9f, 0.62f) + organic * new float3(0.85f, 0.5f, 0.22f)
                                   + steam * new float3(1f, 1f, 1f)) / sum;
            return look;
        }

        /// <summary>Boiling point of water at a vapour pressure (Clausius–Clapeyron, L/R = 4895 K), K; ≤ 647 K.</summary>
        public static float BoilingK(float vapourBar)
        {
            float p = math.max(vapourBar, 1e-4f);
            return math.min(1f / (1f / 373.15f - math.log(p / 1.013f) / 4895f), 647f);
        }

        /// <summary>
        /// Ocean mist (steam rising from the future ocean basins), 0..1. It builds as the basins cool toward the
        /// boiling point at the steam pressure (over the last 400 K), fades as the oceans fill, and leaves a faint sea
        /// smoke over warm water (above ~290 K). None without water or in a runaway greenhouse.
        /// </summary>
        /// <summary>
        /// Steam blanket over the whole future ocean basin (0..1, view only; ATMOSPHERE_VIEW.md §3.1). It forms ahead of
        /// condensation (basins within ~600 K of the boiling point), so the first liquid water appears under it rather
        /// than popping in, and it clears as the oceans fill (liquid share 0.35 → 0.95).
        /// </summary>
        public static float SteamSea(in ClimateState c, float basinK, float waterKm3)
        {
            if (waterKm3 <= 0f || c.runaway) return 0f;
            float tb = BoilingK(c.vapourBar);
            float ahead = math.smoothstep(tb + 600f, tb + 150f, basinK);
            float clearing = 1f - math.smoothstep(0.35f, 0.95f, c.liquidFrac);
            return ahead * clearing;
        }

        public static float Mist(in ClimateState c, float basinK, float waterKm3)
        {
            if (waterKm3 <= 0f || c.runaway) return 0f;
            float tb = BoilingK(c.vapourBar);
            float building = math.smoothstep(tb + 400f, tb, basinK);
            float filling = 1f - math.smoothstep(0.5f, 1f, c.liquidFrac);
            float smoke = c.liquidFrac > 0f && !c.frozen ? 0.25f * math.smoothstep(290f, 340f, basinK) : 0f;
            return math.max(building * filling, smoke);
        }
    }
}
