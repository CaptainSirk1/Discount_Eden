using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace PlanetGen.Tectonics.MeshSim
{
    /// <summary>
    /// Mesh-based tectonics: crust lives on the vertices of a closed triangle mesh that is rewritten
    /// (split / collapse / flip) as it moves, so holes are impossible and spacing has a hard cap.
    /// Crust VOLUME is the conserved state (thickness = volume / dual area); every change of the planet's total is a
    /// ledgered geological source or sink. See TECTONICS_REVISION_2.md.
    ///
    /// All stepping goes through <see cref="MeshRun"/>, the same code the headless harness runs. Inspector fields
    /// carry the names of <see cref="MeshSettings"/> and take their defaults from <see cref="MeshSettings.D"/>.
    /// </summary>
    /// <summary>Replay speed as a multiple of the speed the simulation ran at.</summary>
    public enum ReplaySpeed { X1 = 1, X2 = 2, X4 = 4 }

    [ExecuteAlways]
    public class PlanetTectonicsMesh : MonoBehaviour
    {
        static MeshSettings D => MeshSettings.D;
        // inspector parent sections (FoldoutInspector); presentation only
        const string AdvancedGroup = "Advanced simulation";
        const string DisplayGroup = "Display, playback and debug";

        [InspectorGroup("Seed & Resolution")]
        public int seed = D.seed;
        [Tooltip("Approximate starting vertex count. Snapped to a geodesic sphere (10 n² + 2 vertices).")]
        [Range(500, 200000)] public int targetVertexCount = D.targetVertexCount;
        [Tooltip("Vertex slots reserved for growth, as a multiple of the starting count.")]
        [Range(1.2f, 4f)] public float capacityMultiplier = D.capacityMultiplier;
        [Tooltip("Random tangential offset of the starting vertices, x target edge length.")]
        [Range(0f, 0.4f)] public float meshJitter = D.meshJitter;
        [Range(3, 50)] public int convectionPointCount = D.convectionPointCount;
        [Range(1, 16)] public int convectionEvenness = D.convectionEvenness;
        [Tooltip("km. Physical radius used by the simulation (erosion), km³ readouts and the export. Does not change the preview size.")]
        public float physicalRadiusKm = D.physicalRadiusKm;

        [InspectorGroup("Initial Crust")]
        [Tooltip("True: near-uniform primordial crust; continents must differentiate. False: noise-seeded continents (testing).")]
        public bool uniformInitialCrust = D.uniformInitialCrust;
        [Tooltip("Uniform mode: starting thickness, km.")]
        public float initialCrustThicknessKm = D.initialCrustThicknessKm;
        [Tooltip("Uniform mode: starting geological age, Myr.")]
        public float initialCrustAgeMyr = D.initialCrustAgeMyr;
        [Tooltip("Uniform mode: +- random thickness per vertex, km.")]
        [Range(0f, 5f)] public float initialThicknessVariationKm = D.initialThicknessVariationKm;
        [Tooltip("Uniform mode: differentiated (felsic) share of the primordial crust. 0 = mafic: all continental material must come from arcs.")]
        [Range(0f, 1f)] public float initialFelsicFraction = D.initialFelsicFraction;
        [Tooltip("Seeded mode only.")]
        [Range(0.05f, 0.7f)] public float continentCoverage = D.continentCoverage;
        [Tooltip("Seeded mode only.")]
        [Range(0.3f, 4f)] public float continentNoiseScale = D.continentNoiseScale;
        [Tooltip("Mature oceanic crust thickness, km (crust fraction 0).")]
        public float oceanThicknessKm = D.oceanThicknessKm;
        [Tooltip("Normal continental thickness, km (crust fraction 1).")]
        public float continentThicknessKm = D.continentThicknessKm;

        [InspectorGroup("Planetary Cooling", Parent = AdvancedGroup)]
        [Tooltip("Global thermal age G(t) = max * (1 - exp(-t / timescale)); thermal age = geological age + G.")]
        public bool enablePlanetaryCooling = D.enablePlanetaryCooling;
        public float planetaryCoolingTimescaleMyr = D.planetaryCoolingTimescaleMyr;
        public float maxGlobalThermalAgeMyr = D.maxGlobalThermalAgeMyr;
        [Tooltip("Thermal age at which crust is half as strong as it can get: strength = T / (T + ref).")]
        public float thermalStrengthRefMyr = D.thermalStrengthRefMyr;

        [InspectorGroup("Time")]
        public float totalTimeMyr = D.totalTimeMyr;
        [Tooltip("0 = automatic: largest step that keeps vertices from moving more than maxStepFraction of an edge.")]
        public float stepMyr = D.stepMyr;
        [Range(0.05f, 0.5f)] public float maxStepFraction = D.maxStepFraction;

        [InspectorGroup("Animation", Parent = DisplayGroup)]
        [Tooltip("With Run Ahead off: simulated Myr per second the animation is paced to.")]
        public float animMyrPerSecond = 100f;
        [Tooltip("On: Animate simulates as fast as it can. Off: the simulation is paced to animMyrPerSecond.")]
        public bool runAhead = true;
        [Range(1, 64)] public int maxStepsPerFrame = 8;
        [Tooltip("Push inspector changes into the running simulation. Resolution, seed, step size and initial crust only take effect on restart.")]
        public bool liveTuning = true;
        public bool animateOnPlay = false;

        [InspectorGroup("Timeline", Parent = DisplayGroup)]
        [Tooltip("Record the planet as drawn at every step (replay) and the simulation state at intervals (checkpoints), so the run can be replayed, scrubbed and rewound to any step. Costs a redraw per step while simulating.")]
        public bool recordTimeline = true;
        [Tooltip("Replay speed, as a multiple of the speed the simulation ran at.")]
        public ReplaySpeed replaySpeed = ReplaySpeed.X1;
        [Tooltip("Visual only: how fast the drawn planet turns while the run plays, in turns per second at 1x playback. " +
                 "Not the physical day length, and never read by the simulation. 0 = no spin.")]
        [HideInInspector, Range(0f, 1f)] public float displaySpinTurnsPerSecond = 0f;
        [Tooltip("Memory for the replay, MB (~200 KB per frame for a 40k-vertex Natural view). When the rest of the run would not fit, frames are recorded every few steps instead of every step.")]
        [Min(16)] public int replayBudgetMB = 768;
        [Tooltip("Simulated Myr between checkpoints (takes effect on restart). Rewinding re-simulates from the nearest earlier one: shorter waits, more memory.")]
        [Min(1f)] public float checkpointIntervalMyr = 50f;
        [Tooltip("Memory for checkpoints, MB (~5.5 MB each at 20k vertices). Past it every other checkpoint is dropped and the interval doubles.")]
        [Min(16)] public int checkpointBudgetMB = 512;

        [InspectorGroup("Preview Mesh", Parent = DisplayGroup)]
        [Tooltip("Display radius of the preview mesh and gizmos, in scene units. Display only: the simulation uses physicalRadiusKm.")]
        [UnityEngine.Serialization.FormerlySerializedAs("planetRadiusKm")]
        public float previewRadius = 10f;
        public bool showPreviewMesh = true;
        public Material previewMaterial;
        public bool showWireframe = true;
        public Color wireColor = new Color(0f, 0f, 0f, 0.35f);
        public Material wireMaterial;

        [InspectorGroup("Mesh Rules (x target edge length)", Parent = AdvancedGroup)]
        [Range(1.2f, 2.5f)] public float maxEdgeLength = D.maxEdgeLength;
        [Range(0.2f, 0.8f)] public float minEdgeLength = D.minEdgeLength;
        [Range(0.3f, 0.79f)] public float compressionMergeLength = D.compressionMergeLength;
        [Range(0.05f, 0.5f)] public float sliverAltitude = D.sliverAltitude;
        [Tooltip("Tangential smoothing per step. Leave at 0 unless triangles look poor.")]
        [Range(0f, 0.3f)] public float relaxation = D.relaxation;
        [Range(8, 24)] public int maxValence = D.maxValence;

        [InspectorGroup("Compression", Parent = AdvancedGroup)]
        [Range(0.5f, 1.2f)] public float barrierStart = D.barrierStart;
        public float barrierStiffness = D.barrierStiffness;
        public float barrierAgeFactor = D.barrierAgeFactor;
        [Tooltip("Gravitational spreading: rad/Myr of outward flow per km of excess-thickness difference.")]
        public float gravitySpreading = D.gravitySpreading;
        [Range(0f, 1f)] public float gravityLock = D.gravityLock;
        public float gravityLockMarginKm = D.gravityLockMarginKm;
        [Tooltip("Gravity-lock thickness, and the thickness above which crustal roots delaminate.")]
        public float maxThicknessKm = D.maxThicknessKm;

        [InspectorGroup("Crustal Strength (spring solve + rigid blocks)", Parent = AdvancedGroup)]
        [Tooltip("Solve an edge-spring network for velocity each step, so strength acts across whole regions. Off: local constraint passes only (old behaviour).")]
        public bool enableStrengthSolve = D.enableStrengthSolve;
        [Tooltip("Rad. Length over which intact, cold continental crust resists strain in the spring network.")]
        public float plateCoherenceRad = D.plateCoherenceRad;
        [Tooltip("Coherence of oceanic lithosphere relative to continental (thin oceanic plates deform and break more easily).")]
        [Range(0.05f, 1f)] public float oceanicCoherenceFactor = D.oceanicCoherenceFactor;
        [Tooltip("CG iterations per step. Converged iterations are no-ops; raise for larger coherence or resolution.")]
        [Range(4, 200)] public int strengthSolveIterations = D.strengthSolveIterations;
        [Tooltip("Experimental: start each solve from the previous step's solution instead of the lagged velocity, so a solve cut off at the iteration cap keeps converging across steps.")]
        public bool strengthSolveWarmStart = D.strengthSolveWarmStart;
        [Tooltip("Relative residual at which the solve stops.")]
        public float strengthSolveTolerance = D.strengthSolveTolerance;
        [Tooltip("Weight of compressive stress relative to tensile stress for damage (crust is stronger in compression).")]
        public float compressiveStressWeight = D.compressiveStressWeight;
        [Tooltip("0..1. How strongly intact continental crust is pulled to its block's rigid rotation.")]
        [Range(0f, 1f)] public float continentalRigidity = D.continentalRigidity;
        [Tooltip("Damage above which a vertex leaves its rigid block and deforms with the spring network.")]
        [Range(0.05f, 1f)] public float rigidBlockDamageLimit = D.rigidBlockDamageLimit;
        [Range(1, 200)] public int rigidBlockMinVertices = D.rigidBlockMinVertices;

        [InspectorGroup("Extension Resistance & Damage", Parent = AdvancedGroup)]
        public bool enableExtensionResistance = D.enableExtensionResistance;
        [Tooltip("Local constraint passes only (strength solve off): max fraction of opening removed per pass.")]
        [Range(0f, 1f)] public float extensionStiffness = D.extensionStiffness;
        [Tooltip("Strength exponent x = s * (ageFactor + thicknessFactor * crust type), s = thermal strength.")]
        public float extensionAgeFactor = D.extensionAgeFactor;
        public float extensionThicknessFactor = D.extensionThicknessFactor;
        [Tooltip("Residual resistance of fully damaged crust (0 = fractured crust separates freely).")]
        [Range(0f, 1f)] public float fracturedCrustResistance = D.fracturedCrustResistance;
        [Tooltip("Intact yield = yield * (0.25 + x) * (intact coherence / plateCoherence)^2, in units of the spring stress.")]
        public float extensionYield = D.extensionYield;
        [Tooltip("Damage growth per Myr per unit of relative over-stress.")]
        public float extensionDamageRate = D.extensionDamageRate;
        [Tooltip("Nucleation weight of intact crust: growth ~ (nucleation + D). Small = sharper, fewer faults.")]
        [Range(0.001f, 1f)] public float damageNucleation = D.damageNucleation;
        [Tooltip("How far full damage lowers the yield (localisation feedback).")]
        [Range(0f, 0.95f)] public float damageWeakening = D.damageWeakening;
        [Tooltip("Damage heals only while stress is below this fraction of the INTACT yield.")]
        [Range(0f, 1f)] public float damageHealThreshold = D.damageHealThreshold;
        [Tooltip("1/Myr exponential healing below the heal threshold.")]
        public float extensionDamageHealing = D.extensionDamageHealing;
        [Tooltip("Damage at which stretched buoyant edges split as new rift crust instead of being refined.")]
        [Range(0.05f, 1f)] public float riftDamageThreshold = D.riftDamageThreshold;

        [InspectorGroup("Material Budget", Parent = AdvancedGroup)]
        [Tooltip("Consumed slab volume leaves the crust. Off: conservative test mode.")]
        public bool enableSubductionSink = D.enableSubductionSink;
        [Tooltip("Rift / ridge splits create new crust. Off: every split is plain refinement.")]
        public bool enableRifting = D.enableRifting;
        public float riftCrustThicknessKm = D.riftCrustThicknessKm;
        [Tooltip("Thickness floor, km. Topping crust up to it is a ledgered mantle source. 0 = off.")]
        public float minimumCrustKm = D.minimumCrustKm;
        [Tooltip("1/Myr: share of a root thicker than maxThicknessKm that founders into the mantle per Myr.")]
        public float delaminationRatePerMyr = D.delaminationRatePerMyr;
        [Tooltip("Diffusivity, km²/Myr, of crust thicker than erosionBaseKm (conservative transport). 0 = off.")]
        public float erosionDiffusivityKm2PerMyr = D.erosionDiffusivityKm2PerMyr;
        public float erosionBaseKm = D.erosionBaseKm;
        [Tooltip("Share of sediment landing on oceanic crust that leaves the crust (subduction recycles the rest anyway).")]
        [Range(0f, 1f)] public float erosionRecycleFraction = D.erosionRecycleFraction;
        [Tooltip("Arc magmatism returns part of the subducted volume to the overriding margins of the same cell.")]
        public bool enableMagmatism = D.enableMagmatism;
        [Tooltip("Returned fraction of subducted volume on a mature planet.")]
        [Range(0f, 1f)] public float magmaticReturnFraction = D.magmaticReturnFraction;
        [Tooltip("Extra return fraction x global heat (1 young .. 0 fully cooled).")]
        public float magmaticYouthBoost = D.magmaticYouthBoost;
        [Tooltip("Myr. Release time of a cell's magma reservoir.")]
        public float magmaReleaseMyr = D.magmaReleaseMyr;
        [Tooltip("Differentiated (felsic) share of arc additions.")]
        [Range(0f, 1f)] public float magmaticFelsicFraction = D.magmaticFelsicFraction;
        [Tooltip("Share of the felsic part of consumed slabs that really sinks; the rest is relaminated onto the overriding margins.")]
        [Range(0f, 1f)] public float felsicSubductionFraction = D.felsicSubductionFraction;
        [Tooltip("Km of felsic column at which crust counts as buoyant (crust type 0.5) however thin it is. 0 = thickness only.")]
        public float felsicBuoyantColumnKm = D.felsicBuoyantColumnKm;

        [InspectorGroup("Convection", Parent = AdvancedGroup)]
        public float convectionStrength = D.convectionStrength;
        [Range(0.5f, 3f)] public float convectionRadiusScale = D.convectionRadiusScale;
        [Range(0.3f, 1.5f)] public float plumeThreshold = D.plumeThreshold;
        [Range(0.05f, 1f)] public float plumeRadius = D.plumeRadius;
        [Tooltip("Rad/Myr that cells migrate toward the trenches / continents that feed them.")]
        public float convectionDrift = D.convectionDrift;
        public float temperatureNoise = D.temperatureNoise;
        [Tooltip("Feedback heating per Myr at full insulation (scales with crust thickness).")]
        public float insulationHeat = D.insulationHeat;
        [Tooltip("Crust fraction at which crust starts to insulate.")]
        [Range(0f, 0.99f)] public float insulationOnset = D.insulationOnset;
        public float surfaceCooling = D.surfaceCooling;
        public float subductionCool = D.subductionCool;
        public float feedbackRelaxPerMyr = D.feedbackRelaxPerMyr;
        [Tooltip("RMS cell temperature of a fully cooled planet. The feedback decides which cells are hot; this decides how hard the mantle convects. 0 = feedback sets the scale (old behaviour).")]
        public float convectionVigor = D.convectionVigor;
        [Tooltip("Extra RMS temperature x global heat (young planets convect harder).")]
        public float convectionYouthVigor = D.convectionYouthVigor;
        [Tooltip("Lower bound on the RMS divisor of the vigour normalisation. Small values let per-step noise be amplified into hot/cold flicker once the cells' raw temperatures converge (0.001 = behaviour before the lifecycle).")]
        public float convectionSpreadFloor = D.convectionSpreadFloor;

        [InspectorGroup("Convection Lifecycle (Experimental)", Parent = AdvancedGroup)]
        [Tooltip("Cells form, stay active for a variable time, decline, go dormant and re-form elsewhere. Off = immortal cells (behaviour before the lifecycle).")]
        public bool enableConvectionLifecycle = D.enableConvectionLifecycle;
        [Tooltip("Mean duration of a cell's active phase, Myr.")]
        public float convectionLifetimeMyr = D.convectionLifetimeMyr;
        [Tooltip("Active duration is uniform in lifetime x (1 +- this).")]
        [Range(0f, 0.95f)] public float convectionLifetimeVariance = D.convectionLifetimeVariance;
        [Tooltip("Duration of the forming ramp and of the declining ramp, Myr each.")]
        public float convectionRampMyr = D.convectionRampMyr;
        [Tooltip("Time a slot stays dormant before re-forming elsewhere, Myr.")]
        public float convectionDormantMyr = D.convectionDormantMyr;
        [Tooltip("Spawn placement: 0 = new cells form far from existing ones; higher values favour new upwellings under insulating (continental) crust.")]
        public float convectionSpawnInsulationBias = D.convectionSpawnInsulationBias;

        [InspectorGroup("Resistance & Coupling", Parent = AdvancedGroup)]
        [Tooltip("Old crust divides the convective drive by up to (1 + this). Keep small: rigidity comes from the strength solve.")]
        public float ageResistance = D.ageResistance;
        public float ageSaturationMyr = D.ageSaturationMyr;
        public float velocityInertiaMyr = D.velocityInertiaMyr;
        [Tooltip("Neighbourhood coupling of the target velocity (strength solve off only).")]
        [Range(0f, 1f)] public float plateCoupling = D.plateCoupling;
        [Range(0, 16)] public int plateRigidityPasses = D.plateRigidityPasses;
        [Tooltip("Jacobi passes for the compression barrier and gravity lock (and extension, with the strength solve off).")]
        [Range(2, 16)] public int constraintPasses = D.constraintPasses;
        public float slabPull = D.slabPull;

        [InspectorGroup("Subduction & Divergence", Parent = AdvancedGroup)]
        public float subductThicknessDiffKm = D.subductThicknessDiffKm;
        public float subductDensityDiff = D.subductDensityDiff;
        [Tooltip("Opening speed (fraction of velocityReference) above which a split oceanic edge is a ridge.")]
        public float riftOpenThreshold = D.riftOpenThreshold;

        [InspectorGroup("Terrain Accumulators", Parent = AdvancedGroup)]
        [Range(0f, 1f)] public float overridingThickening = D.overridingThickening;
        public float orogenyGain = D.orogenyGain;
        public float orogenyDecayMyr = D.orogenyDecayMyr;
        public float arcGain = D.arcGain;
        public float arcDecayMyr = D.arcDecayMyr;

        [InspectorGroup("Fault Classification", Parent = AdvancedGroup)]
        public float velocityReference = D.velocityReference;
        public float faultThreshold = D.faultThreshold;
        public float faultMemoryMyr = D.faultMemoryMyr;
        public float transformDominance = D.transformDominance;

        [InspectorGroup("Debug", Parent = DisplayGroup)]
        public MeshDebugView debugView = MeshDebugView.Elevation;
        public bool drawGizmos = true;
        public bool drawConvection = true;
        public bool drawFaultDirections = false;
        [Range(1, 50)] public int gizmoStride = 2;
        public bool hideBackside = true;
        [Range(1, 30)] public int gizmoSnapshotInterval = 4;
        [Tooltip("Run the full topology validator after every batch (slow). Logs the first problem and pauses.")]
        public bool validateEveryBatch = false;
        [Tooltip("Myr of flash in the TopologyEvents / Magmatism views.")]
        public float eventFlashMyr = D.eventFlashMyr;
        [Tooltip("Recompute the area-weighted diagnostics every N completed batches (they are not needed by the simulation).")]
        [Range(1, 100)] public int diagnosticsInterval = 10;
        [Tooltip("Simulated Myr between entries of the diagnostics history (trend graphs).")]
        public float historyIntervalMyr = 25f;

        /// <summary>The inspector fields as plain settings (what MeshRun and the harness consume).</summary>
        public MeshSettings Settings() => new MeshSettings
        {
            seed = seed, targetVertexCount = targetVertexCount, convectionPointCount = convectionPointCount, convectionEvenness = convectionEvenness,
            capacityMultiplier = capacityMultiplier, meshJitter = meshJitter, physicalRadiusKm = physicalRadiusKm,
            uniformInitialCrust = uniformInitialCrust, initialCrustThicknessKm = initialCrustThicknessKm, initialCrustAgeMyr = initialCrustAgeMyr,
            initialThicknessVariationKm = initialThicknessVariationKm, continentCoverage = continentCoverage, continentNoiseScale = continentNoiseScale,
            oceanThicknessKm = oceanThicknessKm, continentThicknessKm = continentThicknessKm,
            enablePlanetaryCooling = enablePlanetaryCooling, planetaryCoolingTimescaleMyr = planetaryCoolingTimescaleMyr,
            maxGlobalThermalAgeMyr = maxGlobalThermalAgeMyr, thermalStrengthRefMyr = thermalStrengthRefMyr,
            totalTimeMyr = totalTimeMyr, stepMyr = stepMyr, maxStepFraction = maxStepFraction,
            maxEdgeLength = maxEdgeLength, minEdgeLength = minEdgeLength, compressionMergeLength = compressionMergeLength,
            sliverAltitude = sliverAltitude, relaxation = relaxation, maxValence = maxValence,
            barrierStart = barrierStart, barrierStiffness = barrierStiffness, barrierAgeFactor = barrierAgeFactor, gravitySpreading = gravitySpreading,
            gravityLock = gravityLock, gravityLockMarginKm = gravityLockMarginKm, maxThicknessKm = maxThicknessKm,
            enableStrengthSolve = enableStrengthSolve, plateCoherenceRad = plateCoherenceRad, oceanicCoherenceFactor = oceanicCoherenceFactor,
            strengthSolveTolerance = strengthSolveTolerance, strengthSolveIterations = strengthSolveIterations,
            strengthSolveWarmStart = strengthSolveWarmStart,
            compressiveStressWeight = compressiveStressWeight, continentalRigidity = continentalRigidity,
            rigidBlockDamageLimit = rigidBlockDamageLimit, rigidBlockMinVertices = rigidBlockMinVertices,
            enableExtensionResistance = enableExtensionResistance, extensionStiffness = extensionStiffness, extensionAgeFactor = extensionAgeFactor,
            extensionThicknessFactor = extensionThicknessFactor, fracturedCrustResistance = fracturedCrustResistance,
            damageNucleation = damageNucleation, extensionYield = extensionYield, extensionDamageRate = extensionDamageRate,
            damageWeakening = damageWeakening, damageHealThreshold = damageHealThreshold, extensionDamageHealing = extensionDamageHealing,
            riftDamageThreshold = riftDamageThreshold,
            enableSubductionSink = enableSubductionSink, enableRifting = enableRifting, enableMagmatism = enableMagmatism,
            initialFelsicFraction = initialFelsicFraction, felsicBuoyantColumnKm = felsicBuoyantColumnKm, delaminationRatePerMyr = delaminationRatePerMyr,
            riftCrustThicknessKm = riftCrustThicknessKm, minimumCrustKm = minimumCrustKm, erosionDiffusivityKm2PerMyr = erosionDiffusivityKm2PerMyr,
            erosionBaseKm = erosionBaseKm, erosionRecycleFraction = erosionRecycleFraction,
            magmaticReturnFraction = magmaticReturnFraction, magmaticYouthBoost = magmaticYouthBoost, magmaReleaseMyr = magmaReleaseMyr,
            magmaticFelsicFraction = magmaticFelsicFraction, felsicSubductionFraction = felsicSubductionFraction,
            convectionStrength = convectionStrength, convectionRadiusScale = convectionRadiusScale, plumeThreshold = plumeThreshold,
            plumeRadius = plumeRadius, convectionDrift = convectionDrift, temperatureNoise = temperatureNoise,
            insulationHeat = insulationHeat, insulationOnset = insulationOnset, surfaceCooling = surfaceCooling, subductionCool = subductionCool,
            feedbackRelaxPerMyr = feedbackRelaxPerMyr, convectionVigor = convectionVigor, convectionYouthVigor = convectionYouthVigor,
            convectionSpreadFloor = convectionSpreadFloor,
            enableConvectionLifecycle = enableConvectionLifecycle, convectionLifetimeMyr = convectionLifetimeMyr,
            convectionLifetimeVariance = convectionLifetimeVariance, convectionRampMyr = convectionRampMyr,
            convectionDormantMyr = convectionDormantMyr, convectionSpawnInsulationBias = convectionSpawnInsulationBias,
            ageResistance = ageResistance, ageSaturationMyr = ageSaturationMyr, velocityInertiaMyr = velocityInertiaMyr,
            plateCoupling = plateCoupling, slabPull = slabPull, plateRigidityPasses = plateRigidityPasses, constraintPasses = constraintPasses,
            subductThicknessDiffKm = subductThicknessDiffKm, subductDensityDiff = subductDensityDiff, riftOpenThreshold = riftOpenThreshold,
            overridingThickening = overridingThickening, orogenyGain = orogenyGain, orogenyDecayMyr = orogenyDecayMyr,
            arcGain = arcGain, arcDecayMyr = arcDecayMyr,
            velocityReference = velocityReference, faultThreshold = faultThreshold, faultMemoryMyr = faultMemoryMyr,
            transformDominance = transformDominance, eventFlashMyr = eventFlashMyr,
        };

        // ---- results ----
        public PlanetPoint[] Points { get; private set; } = Array.Empty<PlanetPoint>();
        public Convection[] ConvectionPoints { get; private set; } = Array.Empty<Convection>();
        public float LastStepMyr => _run?.Dt ?? 0f;
        public float TargetEdge => _run?.L ?? 0f;

        // ---- status ----
        public bool HasSimulation => _run != null && _run.State != null;
        public bool IsAnimating => _playing;
        public int StepIndex => _run?.StepIndex ?? 0;
        public int TotalSteps => LastStepMyr > 0f ? Mathf.Max(1, Mathf.CeilToInt(totalTimeMyr / LastStepMyr)) : 0;
        public float CurrentTimeMyr => IsFinalized ? _final.Snapshot.header.timeMyr : StepIndex * LastStepMyr;
        public float Progress => TotalSteps > 0 ? Mathf.Clamp01(StepIndex / (float)TotalSteps) : 0f;
        public bool IsFinished => HasSimulation && StepIndex >= TotalSteps;
        public float EffectiveMyrPerSecond { get; private set; }
        public int VertexCount { get; private set; }
        public int TriangleCount { get; private set; }
        public int VertexCapacity => _run?.State?.VCap ?? 0;
        public int TotalSplits { get; private set; }
        public int TotalCollapses { get; private set; }
        public int TotalFlips { get; private set; }
        public int TotalSubducted { get; private set; }
        public int TotalRifts { get; private set; }
        public int InvertedTriangles { get; private set; }
        public int CapacityHits { get; private set; }
        public float MinEdgeRatio { get; private set; }
        public float MaxEdgeRatio { get; private set; }
        public float SplitsPerMyr { get; private set; }
        public float CollapsesPerMyr { get; private set; }
        public float FlipsPerMyr { get; private set; }
        public string LastValidation { get; private set; } = "";
        /// <summary>Area-weighted diagnostics and the material ledger, refreshed every diagnosticsInterval batches.</summary>
        public MeshDiagnostics Diagnostics { get; private set; }
        /// <summary>Diagnostics sampled every historyIntervalMyr of simulated time, for trend graphs.</summary>
        public IReadOnlyList<MeshDiagnostics> History => _history;
        public int ContinentalSubducted { get; private set; }
        public float GlobalThermalAgeMyr => MeshStep.GlobalThermalAge(CurrentTimeMyr, enablePlanetaryCooling, planetaryCoolingTimescaleMyr, maxGlobalThermalAgeMyr);

        // ---- simulation state ----
        MeshRun _run;
        JobHandle _handle;
        bool _jobsInFlight, _previewPending, _playing, _finishPending, _previewDirty;
        int _batchesSinceSnapshot, _batchesSinceDiag;
        float _accum, _lastTick, _stepBudget = 1f;
        int _batchSteps, _rateSteps; float _rateTime;
        int _rateSplits0, _rateCollapses0, _rateFlips0, _rateStep0;
        float _lastHistoryMyr = -1e9f;
        readonly List<MeshDiagnostics> _history = new List<MeshDiagnostics>();
        System.Diagnostics.Stopwatch _runTimer;

        // ---- preview ----
        GameObject _previewGO; MeshRenderer _previewRenderer; Mesh _mesh;
        Material _autoMaterial, _autoWire;
        NativeArray<float3> _verts; NativeArray<Color32> _colors;
        NativeArray<int> _triIdx, _lineIdx;
        bool _linesUploaded;
        float _meshBoundsRadius;
        readonly Material[] _mats1 = new Material[1], _mats2 = new Material[2];

        PlanetPoint[] _live; int _liveCount;

        // ---- timeline (PlanetReplay.cs, MeshCheckpoints.cs) ----
        readonly PlanetReplayTrack _replay = new PlanetReplayTrack();
        readonly MeshCheckpointStore _checkpoints = new MeshCheckpointStore();
        readonly MeshSettingsLog _settingsLog = new MeshSettingsLog();
        int _replayFrame = -1;         // replay frame on display; -1 = the live view
        float _headMyr;                // playback head
        bool _follow = true;           // head follows the simulation
        bool _replayPlaying;
        int _completedStep;            // StepIndex advances when steps are scheduled; this when they have completed
        int _resimTarget = -1, _resimFrom;   // rewinding: re-simulating from a checkpoint to this step
        double _simWallSeconds; int _simWallSteps;   // how fast the simulation ran: the 1x replay speed
        MeshRenderer _displayRenderer; // set by another view that draws the planet (Surface)
        GameObject _replayGO; MeshRenderer _replayRenderer; Mesh _replayMesh; MaterialPropertyBlock _replayMpb;

        // ---- flat map (equirectangular, built from the preview colours; see MeshMapJob) ----
        public const int MapWidth = 1024, MapHeight = 512;
        const float MapRequestTimeout = 2f;   // seconds: the map stops updating once nobody has asked for it this long
        float _mapRequestTime = -1e9f;
        Mesh _mapMesh; Material _mapMaterial; RenderTexture _mapRT; CommandBuffer _mapCmd;
        NativeArray<float3> _mapVerts; NativeArray<Color32> _mapColors;
        /// <summary>The latest flat map, or null before the first one. Updated whenever the preview is, while requested.</summary>
        public RenderTexture MapTexture => _mapRT;
        public bool MapWanted => Time.realtimeSinceStartup - _mapRequestTime < MapRequestTimeout;

        /// <summary>Redraw the preview (and map) on the next tick, e.g. after changing debugView from code.</summary>
        public void MarkPreviewDirty() => _previewDirty = true;

        // ---- timeline. Diagnostics, Points and ExportMesh always describe the simulation, not the replay. ----
        /// <summary>Simulated time of the last completed step (the newest state that can be shown).</summary>
        public float CompletedTimeMyr => _completedStep * LastStepMyr;
        /// <summary>True while a replay frame is shown instead of the live view.</summary>
        public bool IsReplaying => _replayFrame >= 0;
        /// <summary>Simulated time of what the view shows.</summary>
        public float DisplayTimeMyr => IsFinalized ? CurrentTimeMyr : IsReplaying ? _replay.TimeAt(_replayFrame) : CompletedTimeMyr;
        public bool IsReplayPlaying => _replayPlaying;
        public int ReplayFrameCount => _replay.Count;
        public long ReplayBytes => _replay.Bytes;
        public int ReplayStride => _replay.Stride;
        public float ReplayStartMyr => _replay.Count > 0 ? _replay.TimeAt(0) : 0f;
        public int CheckpointCount => _checkpoints.Count;
        public long CheckpointBytes => _checkpoints.Bytes;
        public float CheckpointIntervalMyr => _checkpoints.IntervalMyr;
        /// <summary>The 1x replay speed: the average rate the simulation ran at (animMyrPerSecond until measured).</summary>
        public float BaseReplayMyrPerSecond => _simWallSeconds > 0.25 && _simWallSteps > 0
            ? (float)(_simWallSteps * LastStepMyr / _simWallSeconds) : animMyrPerSecond;
        public float ReplayMyrPerSecond => BaseReplayMyrPerSecond * (int)replaySpeed;
        /// <summary>True while rewinding: re-simulating from a checkpoint to the chosen step.</summary>
        public bool IsRewinding => _resimTarget >= 0;
        public float RewindProgress => IsRewinding ? Mathf.Clamp01((StepIndex - _resimFrom) / (float)Mathf.Max(1, _resimTarget - _resimFrom)) : 1f;
        public float RewindTargetMyr => IsRewinding ? _resimTarget * LastStepMyr : CompletedTimeMyr;

        // ---- playback clock and displayed spin (visual only; Docs/Surface/CLOUDS.md §2.4, §3.4) ----
        readonly PlaybackClock _clock = new PlaybackClock();
        double _shownSec;

        /// <summary>Playback seconds of what is shown: the wall time the run spent playing to reach it (PlaybackClock),
        /// smoothed between displayed frames. Downstream visuals (seasons, clouds) are functions of it, so they rewind with the timeline.</summary>
        public double PlaybackSeconds => _shownSec;
        /// <summary>Playback seconds at a simulated time.</summary>
        public double PlaybackSecondsAt(float timeMyr) => _clock.SecondsAt(timeMyr);
        /// <summary>Rotation of the drawn planet about its local +Y (the spin axis), relative to the planet object. Views
        /// that draw the planet apply it to their own objects; the planet object itself never moves. Advances on real
        /// time at displaySpinTurnsPerSecond, independent of the simulation and the timeline.</summary>
        public Quaternion DisplayRotation { get; private set; } = Quaternion.identity;

        /// <summary>Simulated time the visual clock follows: the continuous head while a replay plays (smooth spin), else
        /// the time of what is shown (a paused replay frame, or the newest step), so a paused frame looks exactly like
        /// the live view after rewinding to it.</summary>
        float HeadTimeMyr => _replayPlaying && !_follow ? _headMyr : DisplayTimeMyr;

        /// <summary>Raised on the main thread when the shown playback clock or the display rotation changed, after the
        /// planet's own objects were turned. Views that draw the planet follow it here, in the same frame.</summary>
        public event Action<PlanetTectonicsMesh> DisplayClockChanged;

        /// <summary>Advances the shown clock toward the head's time at the playback speed (snaps on seeks, rewinds and
        /// restarts), and turns the drawn planet. True when either changed.</summary>
        bool TickDisplayClock(float wall)
        {
            double before = _shownSec;
            if (!HasSimulation) _shownSec = 0.0;
            else
            {
                double target = _clock.SecondsAt(HeadTimeMyr);
                float speed = _replayPlaying && !_follow ? (int)replaySpeed : 1f;
                if (target < _shownSec - 1e-6 || target - _shownSec > 5.0 * speed) _shownSec = target;
                else _shownSec = System.Math.Min(target, _shownSec + wall * speed);
            }
            bool turned = TickSpin();
            if (_shownSec == before && !turned) return false;
            DisplayClockChanged?.Invoke(this);
            return true;
        }

        // The displayed spin runs on real time only (user decision 2026-12-10): a steady rate while the simulation runs,
        // is paused, or replays at any speed. It is not part of the timeline, so it does not rewind.
        double _spinTurns; float _spinTick = -1f;

        bool TickSpin()
        {
            float now = Time.realtimeSinceStartup;
            // up to 1 s per tick, so the rate stays steady when the editor updates slowly
            float dt = _spinTick < 0f ? 0f : Mathf.Clamp(now - _spinTick, 0f, 1f);
            _spinTick = now;
            if (displaySpinTurnsPerSecond <= 0f) return false;
            _spinTurns += dt * displaySpinTurnsPerSecond;
            _spinTurns -= System.Math.Floor(_spinTurns);
            // the surface turns eastward: from +X toward +Z (the flat map's longitude atan2(z, x)), which is a negative
            // angle about +Y in Unity's left-handed frame
            var rot = ComposeDisplayRotation();
            if (rot == DisplayRotation) return false;
            DisplayRotation = rot;
            ApplyDisplayRotation();
            return true;
        }

        Quaternion _displayOrientation = Quaternion.identity, _displayAxisTilt = Quaternion.identity; float _displaySpinSign = 1f;

        Quaternion ComposeDisplayRotation()
            => _displayAxisTilt * Quaternion.AngleAxis(-(float)(_spinTurns * 360.0) * _displaySpinSign, Vector3.up) * _displayOrientation;

        /// <summary>Display only (no effect on the simulation or its data). orientation turns the drawn geography so the
        /// chosen pole is the spin axis (+Y); the spin turns about that axis (backwards when retrograde); axisTilt then
        /// tilts the axis away from the planet object's +Y (the orbit's normal), as the axial tilt. Set by the Surface
        /// system from its orbit and spin settings (Docs/World/FINAL_DETAIL_PASS.md §5).</summary>
        public void SetDisplayOrientation(Quaternion axisTilt, Quaternion orientation, bool retrograde)
        {
            float sign = retrograde ? -1f : 1f;
            if (orientation == _displayOrientation && axisTilt == _displayAxisTilt && sign == _displaySpinSign) return;
            _displayOrientation = orientation; _displayAxisTilt = axisTilt; _displaySpinSign = sign;
            DisplayRotation = ComposeDisplayRotation();
            ApplyDisplayRotation();
        }

        void ApplyDisplayRotation()
        {
            if (_previewGO != null) _previewGO.transform.localRotation = DisplayRotation;
            if (_replayGO != null) _replayGO.transform.localRotation = DisplayRotation;
        }

        /// <summary>Shows the newest replay frame at or before the time (the live view at or past the simulation).</summary>
        public void SeekReplay(float timeMyr)
        {
            if (!HasSimulation || IsRewinding) return;
            _headMyr = Mathf.Clamp(timeMyr, ReplayStartMyr, CompletedTimeMyr);
            _follow = _headMyr >= CompletedTimeMyr - 1e-3f;
            _lastTick = Time.realtimeSinceStartup;
            if (UpdateDisplay()) RepaintViews();
        }

        /// <summary>Moves to the previous (-1) or next (+1) replay frame; past the newest one, to the live view.</summary>
        public void StepReplay(int direction)
        {
            if (!HasSimulation || IsRewinding || _replay.Count == 0) return;
            _replayPlaying = false;
            int i = _replayFrame;
            if (i < 0) i = _replay.TimeAt(_replay.Count - 1) >= CompletedTimeMyr - 1e-3f ? _replay.Count - 1 : _replay.Count;
            int target = i + (direction < 0 ? -1 : 1);
            if (target >= _replay.Count) { SeekReplay(CompletedTimeMyr); return; }
            SeekReplay(_replay.TimeAt(Mathf.Max(0, target)));
        }

        /// <summary>Plays the replay at ReplayMyrPerSecond; from the start if it is at the end and nothing is simulating.</summary>
        public void PlayReplay()
        {
            if (!HasSimulation || IsRewinding) return;
            if (_follow && !_playing && _replay.Count > 0) SeekReplay(ReplayStartMyr);
            _replayPlaying = true;
            _lastTick = Time.realtimeSinceStartup;
        }

        public void PauseReplay() => _replayPlaying = false;

        /// <summary>Rewinds the simulation to the replay frame on display: restores the nearest earlier checkpoint and
        /// re-simulates to that step (over the next ticks), with the settings logged for those steps. Everything recorded
        /// after it is discarded; Resume then continues from there with the current settings.</summary>
        public void RewindToShownFrame()
        {
            if (!IsReplaying || IsRewinding) return;
            RewindTo(_replay.StepAt(_replayFrame));
        }

        /// <summary>Another view drawing the planet (the Surface view) registers its renderer here, so it is recorded in
        /// the replay and hidden while a replay frame is shown. Pass null when it stops drawing.</summary>
        public void SetDisplayRenderer(MeshRenderer r)
        {
            if (_displayRenderer == r) { ApplyRendererVisibility(); return; }
            if (_displayRenderer != null) _displayRenderer.forceRenderingOff = false;
            _displayRenderer = r;
            ApplyRendererVisibility();
        }

        // ---- consumer API for downstream systems (Surface). Experimental contract, see SURFACE_COMPOSITION.md ----
        /// <summary>Raised on the main thread after the preview mesh was refreshed from the simulation state (every
        /// played batch, and after edits that mark the preview dirty). Inside the handler no tectonic jobs are in
        /// flight, so <see cref="TryGetSurfaceView"/> is valid and its arrays may be read, also by jobs completed
        /// before the handler returns.</summary>
        public event Action<PlanetTectonicsMesh> PreviewUploaded;

        /// <summary>When true, the preview mesh is still computed (the flat map keeps working) but not drawn, so another
        /// view can draw the planet instead. Runtime only, not serialised.</summary>
        [NonSerialized] public bool hidePreviewRenderer;

        /// <summary>Read-only view of the current simulation state. Valid only while no tectonic jobs are in flight
        /// (inside <see cref="PreviewUploaded"/>). Never write to its arrays.</summary>
        public bool TryGetSurfaceView(out TectonicSurfaceView view)
        {
            view = default;
            if (IsFinalized) { view = _final.View(previewRadius); return true; }
            if (!HasSimulation || _jobsInFlight) return false;
            var s = _run.State;
            view = new TectonicSurfaceView
            {
                vCap = s.VCap, tCap = s.TCap, timeMyr = CurrentTimeMyr, physicalRadiusKm = physicalRadiusKm,
                previewRadius = previewRadius, P = _run.CurrentParams.P,
                V = s.V, triAlive = s.triAlive, alive = s.alive, pos = s.pos,
                thickness = s.thickness, volume = s.volume, felsic = s.felsic, age = s.age,
                orogeny = s.orogeny, arc = s.arc, extension = s.extension, hotspot = s.hotspot,
                faultActivity = s.faultActivity, damage = s.damage,
                matCoord = s.matCoord, prov = s.prov, metaGrade = s.metaGrade
            };
            return true;
        }

        /// <summary>Asks for the flat map to be kept up to date (call every repaint while it is shown).</summary>
        public void RequestMap()
        {
            if (!MapWanted || _mapRT == null) _previewDirty = true;
            _mapRequestTime = Time.realtimeSinceStartup;
        }

        // ================================================================== final planet (GEOLOGICAL_OUTPUT.md §5.3)
        FinalizedSurfaceView _final;

        /// <summary>True when the planet shows a final (saved) planet instead of a simulation. Tectonics has ended:
        /// there is no simulation, timeline or preview mesh; the Surface view draws it from the snapshot.</summary>
        public bool IsFinalized => _final != null;
        /// <summary>The final planet's geological snapshot, or null.</summary>
        public GeologicalSnapshot FinalSnapshot => _final?.Snapshot;
        /// <summary>Where the final planet was saved or loaded from (set by the world layer), for display only.</summary>
        [NonSerialized] public string finalSource;
        /// <summary>True when downstream views have planet data to draw: a simulation or a final planet.</summary>
        public bool HasSurfaceData => HasSimulation || IsFinalized;

        /// <summary>
        /// Builds the geological snapshot (contract v1) of the current simulation state. Fails while a rewind runs or a
        /// replay frame is shown (the snapshot describes the live state: rewind to the frame first). Pauses a running
        /// animation.
        /// </summary>
        public bool TryBuildGeologicalSnapshot(out GeologicalSnapshot snap, out string reason)
        {
            snap = null; reason = null;
            if (!HasSimulation) { reason = "There is no simulation."; return false; }
            if (IsRewinding) { reason = "A rewind is running. Wait for it to finish."; return false; }
            if (IsReplaying) { reason = "A replay frame is shown. Rewind to it first (Rewind to shown frame), or return to the live view."; return false; }
            Pause();
            CompleteJobs();
            var s = _run.State;
            var M = _run.CurrentParams;
            float time = CurrentTimeMyr;

            var remap = new int[s.VCap];
            int n = 0;
            for (int i = 0; i < s.VCap; i++) remap[i] = s.alive[i] != 0 ? n++ : -1;
            int nt = 0;
            for (int t = 0; t < s.TCap; t++) if (s.triAlive[t] != 0) nt++;

            snap = new GeologicalSnapshot
            {
                position = new float3[n], triangles = new int[nt * 3],
                crustThicknessKm = new float[n], felsicFraction = new float[n], crustAgeMyr = new float[n],
                velocityRadPerMyr = new float3[n], faultType = new byte[n], faultActivity = new float[n],
                faultStrike = new float3[n], damage = new float[n], orogeny = new float[n], extension = new float[n],
                arcVolcanism = new float[n], shear = new float[n], plumeExposure = new float[n],
                materialCoord = new float3[n], provenance = new float4[n], metamorphicGrade = new float[n],
                lastOrogenyMyr = new float[n]
            };
            for (int i = 0; i < s.VCap; i++)
            {
                int k = remap[i];
                if (k < 0) continue;
                float vol = s.volume[i];
                snap.position[k] = s.pos[i];
                snap.crustThicknessKm[k] = s.thickness[i];
                snap.felsicFraction[k] = vol > 0f ? math.saturate(s.felsic[i] / vol) : 0f;
                snap.crustAgeMyr[k] = s.age[i];
                snap.velocityRadPerMyr[k] = s.vel[i];
                snap.faultType[k] = s.faultType[i];
                snap.faultActivity[k] = s.faultActivity[i];
                snap.faultStrike[k] = s.faultDir[i];
                snap.damage[k] = s.damage[i];
                snap.orogeny[k] = s.orogeny[i];
                snap.extension[k] = s.extension[i];
                snap.arcVolcanism[k] = s.arc[i];
                snap.shear[k] = s.shear[i];
                snap.plumeExposure[k] = s.hotspot[i];
                snap.materialCoord[k] = s.matCoord[i];
                snap.provenance[k] = s.prov[i];
                snap.metamorphicGrade[k] = s.metaGrade[i];
                snap.lastOrogenyMyr[k] = OrogenyRecord.LastOrogenyMyr(s.orogAge[i], time);
            }
            int w = 0;
            for (int t = 0; t < s.TCap; t++)
            {
                if (s.triAlive[t] == 0) continue;
                snap.triangles[w++] = remap[s.V[t * 3]]; snap.triangles[w++] = remap[s.V[t * 3 + 1]]; snap.triangles[w++] = remap[s.V[t * 3 + 2]];
            }

            var h = snap.header;
            h.seed = seed;
            h.settings = _run.Settings;
            foreach (var e in _settingsLog.Entries) h.settingsLog.Add(new SettingsLogEntry { step = e.step, settings = e.settings });
            h.stateHash = MeshMetrics.StateHash(s).ToString("X16");
            h.timeMyr = time; h.stepIndex = StepIndex; h.dtMyr = LastStepMyr;
            h.physicalRadiusKm = physicalRadiusKm;
            h.oceanicThicknessKm = M.P.oceanThick; h.continentalThicknessKm = M.P.contThick;
            h.continentalThresholdKm = 0.75f * M.P.contThick;
            h.globalThermalAgeMyr = GlobalThermalAgeMyr; h.globalHeat = M.globalHeat;
            for (int k = 0; k < s.ConvCount; k++)
            {
                var c = s.conv[k];
                h.convectionCells.Add(new ConvectionCellRecord { position = c.pos, temperature = c.temp, amplitude = c.amplitude, phase = c.phase.ToString() });
            }
            var d = MeshDiagnostics.Compute(s, M, physicalRadiusKm, time);
            h.crustVolumeKm3 = d.crustVolume; h.expectedVolumeKm3 = d.expectedVolume; h.residualKm3 = d.residual;
            h.felsicVolumeKm3 = d.felsicVolume; h.felsicResidualKm3 = d.felsicResidual;
            h.vertexCount = n; h.triangleCount = nt;

            string err = snap.Validate();
            if (err != null) { reason = "Snapshot is inconsistent: " + err; snap = null; return false; }
            return true;
        }

        /// <summary>
        /// Ends tectonics and shows a final planet from its snapshot: the simulation, timeline and preview are freed,
        /// and downstream views (the Surface view) redraw from the snapshot. One-way; Clear or a new run leaves it.
        /// </summary>
        public void ShowFinalized(GeologicalSnapshot snap, string source = null)
        {
            if (snap == null) throw new ArgumentNullException(nameof(snap));
            string err = snap.Validate();
            if (err != null) throw new ArgumentException("Snapshot is inconsistent: " + err);
            Clear();
            _final = new FinalizedSurfaceView(snap);
            finalSource = source;
            VertexCount = snap.VertexCount; TriangleCount = snap.TriangleCount;
            _previewDirty = true;
            RepaintViews();
        }

        void DisposeFinal() { _final?.Dispose(); _final = null; finalSource = null; }

        // ================================================================== lifecycle
        void OnEnable()
        {
            _lastTick = Time.realtimeSinceStartup;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.update -= EditorTick;
            UnityEditor.EditorApplication.update += EditorTick;
#endif
            if (Application.isPlaying && animateOnPlay) StartAnimation();
        }

        void OnDisable()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.update -= EditorTick;
#endif
            DisposeSimulation();
            DisposeFinal();
            DestroyPreview();
            SafeDestroy(_autoMaterial); _autoMaterial = null;
            SafeDestroy(_autoWire); _autoWire = null;
            SafeDestroy(_mapMaterial); _mapMaterial = null;
        }

        void OnValidate() { _previewDirty = true; }
        void Update() { if (Application.isPlaying) Tick(); }

#if UNITY_EDITOR
        void EditorTick() { if (!Application.isPlaying && this != null) Tick(); }
#endif

        // ================================================================== public controls
        [ContextMenu("Generate")]
        public void Generate() { BeginSimulation(); RunToEnd(); }

        [ContextMenu("Animate")]
        public void StartAnimation()
        {
            BeginSimulation();
            _playing = true; _accum = 0f; _lastTick = Time.realtimeSinceStartup;
        }

        public void Pause() { _playing = false; _replayPlaying = false; if (HasSimulation && !IsRewinding) PublishPoints(); }

        public void Resume()
        {
            if (!HasSimulation) { StartAnimation(); return; }
            if (IsRewinding) return;
            if (IsFinished) { PlayReplay(); return; }
            ShowLive();
            _playing = true; _accum = 0f; _lastTick = Time.realtimeSinceStartup;
        }

        public void StepOnce()
        {
            if (!HasSimulation) BeginSimulation();
            if (IsRewinding) return;
            _playing = false; _replayPlaying = false;
            CompleteJobs();
            ShowLive();
            if (liveTuning) RefreshTunables();
            _settingsLog.Record(StepIndex, _run.Settings);
            _handle = SchedulePreview(_run.ScheduleSteps(1, default));
            _jobsInFlight = true;
            PublishPoints();
        }

        [ContextMenu("Finish Now")]
        public void FinishNow() { if (!HasSimulation) { Generate(); return; } if (!IsRewinding) RunToEnd(); }

        [ContextMenu("Clear")]
        public void Clear()
        {
            DisposeSimulation();
            DisposeFinal();
            DestroyPreview();
            Points = Array.Empty<PlanetPoint>();
            ConvectionPoints = Array.Empty<Convection>();
            _live = null; _liveCount = 0; VertexCount = 0; TriangleCount = 0;
            _history.Clear();
        }

        /// <summary>Runs the full topology validator now. Returns true if the mesh is valid.</summary>
        [ContextMenu("Validate Mesh")]
        public bool ValidateMesh()
        {
            if (!HasSimulation) { LastValidation = "No simulation"; return false; }
            CompleteJobs();
            string err = _run.State.Validate(0f, out int inverted);
            LastValidation = err == null
                ? $"OK at step {StepIndex}: {VertexCount} verts, {TriangleCount} tris, {inverted} inverted"
                : $"FAILED at step {StepIndex}:\n{err}";
            if (err == null) Debug.Log("[TectonicsMesh] " + LastValidation, this);
            else Debug.LogError("[TectonicsMesh] " + LastValidation, this);
            return err == null;
        }

        public void PublishPoints()
        {
            if (!HasSimulation) return;
            CompleteJobs();
            FillSnapshot();
            var arr = new PlanetPoint[_liveCount];
            Array.Copy(_live, arr, _liveCount);
            Points = arr;
        }

        /// <summary>Compact copy of the current mesh: unit-sphere vertices, CCW triangles, and per-vertex data
        /// in the same order as the vertices.</summary>
        public void ExportMesh(out Vector3[] vertices, out int[] triangles, out PlanetPoint[] points)
        {
            vertices = Array.Empty<Vector3>(); triangles = Array.Empty<int>(); points = Array.Empty<PlanetPoint>();
            if (!HasSimulation) return;
            CompleteJobs();
            var s = _run.State;
            var remap = new int[s.VCap];
            var vl = new List<Vector3>(VertexCount); var pl = new List<PlanetPoint>(VertexCount);
            for (int i = 0; i < s.VCap; i++)
            {
                remap[i] = -1;
                if (s.alive[i] == 0) continue;
                remap[i] = vl.Count;
                vl.Add(s.pos[i]);
                pl.Add(MakePoint(i));
            }
            var tl = new List<int>(TriangleCount * 3);
            for (int t = 0; t < s.TCap; t++)
            {
                if (s.triAlive[t] == 0) continue;
                tl.Add(remap[s.V[t * 3]]); tl.Add(remap[s.V[t * 3 + 1]]); tl.Add(remap[s.V[t * 3 + 2]]);
            }
            vertices = vl.ToArray(); triangles = tl.ToArray(); points = pl.ToArray();
        }

        // ================================================================== per-frame driver
        void Tick()
        {
            float now = Time.realtimeSinceStartup;
            float wall = Mathf.Clamp(now - _lastTick, 0f, 0.1f);
            _lastTick = now;
            if (!HasSimulation)
            {
                // a final planet: no simulation; redraw downstream views when something asked for it
                if (IsFinalized && _previewDirty) { _previewDirty = false; PreviewUploaded?.Invoke(this); }
                if (IsFinalized && TickDisplayClock(wall)) RepaintViews();   // the view spin also turns a final planet
                return;
            }
            if (_playing) _simWallSeconds += wall;
            AdvanceHead(wall);
            if (TickDisplayClock(wall)) RepaintViews();

            if (_jobsInFlight && !_handle.IsCompleted)
            {
                _stepBudget = Mathf.Max(1f, _stepBudget * 0.7f);
                if (_playing) _rateTime += wall;
                // the replay can be played while the simulation works
                if (UpdateDisplay()) RepaintViews();
                return;
            }

            if (IsRewinding) { TickRewind(); return; }

            bool hadBatch = _jobsInFlight && _batchSteps > 0;
            bool uploaded = CompleteJobs();
            // newest completed time on the playback clock (a no-op when unchanged; re-simulation does not get here)
            _clock.Record(CompletedTimeMyr, _simWallSeconds, BaseReplayMyrPerSecond);
            if (hadBatch)
            {
                _rateSteps += _batchSteps;
                _simWallSteps += _batchSteps;
                _batchSteps = 0;
                _stepBudget = Mathf.Min(maxStepsPerFrame, _stepBudget + 0.25f);
            }
            if (_playing)
            {
                _rateTime += wall;
                if (_rateTime >= 0.5f)
                {
                    EffectiveMyrPerSecond = _rateSteps * LastStepMyr / _rateTime;
                    _rateSteps = 0; _rateTime = 0f;
                }
            }

            if (_finishPending)
            {
                _finishPending = false;
                PublishPoints();
                LogRun("finished");
            }

            SyncPreviewObject();

            if (_playing)
            {
                if (liveTuning) RefreshTunables();
                int remaining = TotalSteps - StepIndex;
                if (remaining <= 0) { _playing = false; _finishPending = true; }
                else
                {
                    int cap = Mathf.Clamp((int)_stepBudget, 1, maxStepsPerFrame);
                    int n;
                    if (runAhead) n = Mathf.Min(cap, remaining);
                    else
                    {
                        _accum += wall * Mathf.Max(0f, animMyrPerSecond) / LastStepMyr;
                        n = Mathf.Min((int)_accum, Mathf.Min(cap, remaining));
                        _accum = Mathf.Min(_accum - n, cap);
                    }
                    if (n > 0 && recordTimeline) n = Mathf.Min(n, _replay.StepsUntilDue(StepIndex));   // batches end on replay frames
                    if (n > 0)
                    {
                        _settingsLog.Record(StepIndex, _run.Settings);
                        var steps = _run.ScheduleSteps(n, default);
                        // redraw for the live view, or (while a replay frame is shown) only when a frame is to be recorded
                        bool redraw = !IsReplaying || (recordTimeline && _replay.Due(StepIndex));
                        _handle = redraw ? SchedulePreview(steps) : steps;
                        _batchSteps = n;
                        _jobsInFlight = true;
                        JobHandle.ScheduleBatchedJobs();
                        if (StepIndex >= TotalSteps) { _playing = false; _finishPending = true; }
                    }
                }
            }
            uploaded |= UpdateDisplay();
            if (!_jobsInFlight && _previewDirty)
            {
                if (liveTuning) RefreshTunables();
                _handle = SchedulePreview(default);
                _jobsInFlight = true;
                uploaded |= CompleteJobs();
            }

#if UNITY_EDITOR
            if (!Application.isPlaying && (uploaded || _playing)) UnityEditor.SceneView.RepaintAll();
#endif
        }

        // ================================================================== setup
        void BeginSimulation()
        {
            DisposeSimulation();
            DisposeFinal();
            _runTimer = System.Diagnostics.Stopwatch.StartNew();
            _run = new MeshRun();
            _run.Begin(Settings());

            _accum = 0f; _batchesSinceSnapshot = 0;
            _stepBudget = 1f; _rateSteps = 0; _rateTime = 0f; EffectiveMyrPerSecond = 0f;
            _rateSplits0 = _rateCollapses0 = _rateFlips0 = _rateStep0 = 0;
            SplitsPerMyr = CollapsesPerMyr = FlipsPerMyr = 0f;
            _batchSteps = 0; _playing = false; _finishPending = false;
            _history.Clear(); _lastHistoryMyr = -1e9f;
            _completedStep = 0; _headMyr = 0f; _follow = true; _replayPlaying = false;
            _simWallSeconds = 0; _simWallSteps = 0;
            _checkpoints.Reset(checkpointIntervalMyr);
            _settingsLog.Clear();
            _settingsLog.Record(0, _run.Settings);
            CaptureCheckpointIfDue();
            ReadCounters();
            RefreshDiagnostics();
            _batchesSinceDiag = 0;
            ConvectionPoints = _run.State.conv.ToArray();
            _live = new PlanetPoint[_run.State.VCap];
            FillSnapshot();

            _previewDirty = true;
            SyncPreviewObject();
        }

        /// <summary>Pushes the inspector into the running simulation. Structural values (resolution, seed, step, cell
        /// count, initial crust) stay as they were at Begin: MeshRun keeps its own L, dt and cell count.</summary>
        void RefreshTunables()
        {
            if (!HasSimulation) return;
            var s = Settings();
            var old = _run.Settings;
            s.seed = old.seed; s.targetVertexCount = old.targetVertexCount; s.capacityMultiplier = old.capacityMultiplier;
            s.meshJitter = old.meshJitter; s.convectionPointCount = old.convectionPointCount; s.convectionEvenness = old.convectionEvenness;
            s.stepMyr = old.stepMyr;
            _run.Settings = s;
        }

        // ================================================================== job scheduling
        JobHandle SchedulePreview(JobHandle dependency)
        {
            _previewDirty = false;
            if (!HasSimulation || _mesh == null || !_verts.IsCreated) return dependency;
            var s = _run.State;
            _previewPending = true;
            var vj = new MeshPreviewVertexJob
            {
                M = _run.CurrentParams, view = (int)debugView, radius = previewRadius,
                V = s.V, O = s.O, vc = s.vc, alive = s.alive, faultType = s.faultType, blockId = s.blockId, pos = s.pos, vel = s.vel,
                thickness = s.thickness, cfrac = s.cfrac, felsic = s.felsic, volume = s.volume, age = s.age,
                faultActivity = s.faultActivity, orogeny = s.orogeny, hotspot = s.hotspot,
                flashSplit = s.flashSplit, flashCollapse = s.flashCollapse, damage = s.damage, tension = s.tension,
                achieved = s.achieved, magma = s.magma, orogAge = s.orogAge,
                verts = _verts, colors = _colors
            }.Schedule(s.VCap + 1, 512, dependency);
            var ij = new MeshPreviewIndexJob
            {
                deadVertex = s.VCap, lines = showWireframe, V = s.V, O = s.O, triAlive = s.triAlive,
                triIndices = _triIdx, lineIndices = _lineIdx
            }.Schedule(s.TCap, 512, dependency);
            return JobHandle.CombineDependencies(vj, ij);
        }

        void RunToEnd()
        {
            CompleteJobs();
            _playing = false; _replayPlaying = false;
            ShowLive();
            if (liveTuning) RefreshTunables();
            // in chunks, so the diagnostics history gets filled on the way; with recording, a redraw per replay frame
            int chunk = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(historyIntervalMyr, LastStepMyr) / LastStepMyr));
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int step0 = StepIndex;
            if (recordTimeline && _replay.Due(StepIndex) && _mesh != null)
            {
                // the starting state is a frame too
                _handle = SchedulePreview(default);
                _jobsInFlight = true;
                CompleteJobs();
            }
            while (StepIndex < TotalSteps)
            {
                int n = Mathf.Min(chunk, TotalSteps - StepIndex);
                if (recordTimeline) n = Mathf.Min(n, _replay.StepsUntilDue(StepIndex));
                _settingsLog.Record(StepIndex, _run.Settings);
                var steps = _run.ScheduleSteps(n, default);
                if (recordTimeline && _replay.Due(StepIndex) && _mesh != null)
                {
                    _handle = SchedulePreview(steps);
                    _jobsInFlight = true;
                    CompleteJobs();   // uploads, notifies the views, records the replay frame and any checkpoint
                }
                else
                {
                    steps.Complete();
                    _completedStep = StepIndex;
                    CaptureCheckpointIfDue();
                }
                SampleHistory(true);
            }
            _simWallSeconds += sw.Elapsed.TotalSeconds; _simWallSteps += StepIndex - step0;
            _handle = SchedulePreview(default);
            _jobsInFlight = true;
            JobHandle.ScheduleBatchedJobs();
            PublishPoints();
            _finishPending = false;
            LogRun("generated");
#if UNITY_EDITOR
            if (!Application.isPlaying) UnityEditor.SceneView.RepaintAll();
#endif
        }

        void ReadCounters()
        {
            var st = _run.State;
            var c = st.counters;
            VertexCount = c[MeshTopo.AliveV]; TriangleCount = c[MeshTopo.AliveT];
            TotalSplits = c[MeshTopo.Splits]; TotalCollapses = c[MeshTopo.Collapses]; TotalFlips = c[MeshTopo.Flips];
            TotalSubducted = c[MeshTopo.Subducted]; TotalRifts = c[MeshTopo.Rifts];
            InvertedTriangles = c[MeshTopo.Inverted]; CapacityHits = c[MeshTopo.CapHits];
            ContinentalSubducted = c[MeshTopo.ContinentalSubducted];
            MinEdgeRatio = st.stats[0]; MaxEdgeRatio = st.stats[1];

            int ds = StepIndex - _rateStep0;
            if (ds * LastStepMyr >= 20f)
            {
                float myr = ds * LastStepMyr;
                SplitsPerMyr = (TotalSplits - _rateSplits0) / myr;
                CollapsesPerMyr = (TotalCollapses - _rateCollapses0) / myr;
                FlipsPerMyr = (TotalFlips - _rateFlips0) / myr;
                _rateSplits0 = TotalSplits; _rateCollapses0 = TotalCollapses; _rateFlips0 = TotalFlips; _rateStep0 = StepIndex;
            }
        }

        void RefreshDiagnostics() { Diagnostics = _run.Diagnostics(); }

        void SampleHistory(bool force)
        {
            float interval = Mathf.Max(historyIntervalMyr, LastStepMyr);
            if (CurrentTimeMyr - _lastHistoryMyr < interval * (force ? 0.5f : 0.999f)) return;
            _lastHistoryMyr = CurrentTimeMyr;
            RefreshDiagnostics();
            _history.Add(Diagnostics);
        }

        bool CompleteJobs()
        {
            if (!_jobsInFlight) return false;
            _handle.Complete();
            _jobsInFlight = false;
            if (HasSimulation) _completedStep = StepIndex;

            bool uploaded = false;
            if (_previewPending)
            {
                _previewPending = false;
                uploaded = UploadPreview();
            }

            if (HasSimulation)
            {
                CaptureCheckpointIfDue();
                ReadCounters();
                ConvectionPoints = _run.State.conv.ToArray();
                if (++_batchesSinceDiag >= diagnosticsInterval)
                {
                    _batchesSinceDiag = 0;
                    RefreshDiagnostics();
                }
                SampleHistory(false);
                if (drawGizmos && drawFaultDirections && ++_batchesSinceSnapshot >= gizmoSnapshotInterval)
                {
                    _batchesSinceSnapshot = 0;
                    FillSnapshot();
                }
                if (validateEveryBatch && StepIndex > 0 && !ValidateMesh()) _playing = false;
            }
            return uploaded;
        }

        void DisposeSimulation()
        {
            if (_jobsInFlight) { _handle.Complete(); _jobsInFlight = false; _previewPending = false; }
            _playing = false; _finishPending = false; _replayPlaying = false;
            _run?.Dispose();
            _run = null;
            _replay.Dispose();
            _checkpoints.Reset(checkpointIntervalMyr);
            _settingsLog.Clear();
            _replayFrame = -1; _follow = true; _completedStep = 0; _resimTarget = -1;
            ApplyRendererVisibility();
        }

        void LogRun(string verb)
        {
            long ms = _runTimer != null ? _runTimer.ElapsedMilliseconds : 0;
            var d = Diagnostics;
            Debug.Log($"[TectonicsMesh] {verb}: {StepIndex} steps @ {LastStepMyr:F2} Myr ({CurrentTimeMyr:F0} Myr), " +
                      $"{VertexCount} verts / {TriangleCount} tris, {TotalSplits} splits ({TotalRifts} rifts), " +
                      $"{TotalCollapses} collapses ({TotalSubducted} subducted), {TotalFlips} flips, " +
                      $"edges {MinEdgeRatio:F2}-{MaxEdgeRatio:F2} x target, {InvertedTriangles} inverted. " +
                      $"Crust {d.crustVolume / 1e9f:F3} (residual {d.residual / 1e9f:E2}) 10⁹ km³, continents {d.continentalAreaFrac * 100f:F1}%, " +
                      $"felsic {d.felsicVolume / 1e9f:F3}. {ms} ms", this);
        }

        // ================================================================== timeline
        /// <summary>Records a checkpoint if one is due. Call only with no simulation jobs in flight.</summary>
        void CaptureCheckpointIfDue()
        {
            if (!recordTimeline || !HasSimulation || !_checkpoints.Due(CurrentTimeMyr, LastStepMyr)) return;
            _checkpoints.Add(MeshCheckpoint.Capture(_run), (long)Mathf.Max(16, checkpointBudgetMB) * 1024 * 1024);
        }

        /// <summary>Records the planet as drawn now, if a replay frame is due (after the views have redrawn).</summary>
        void RecordReplayFrame()
        {
            if (!recordTimeline || !HasSimulation || IsRewinding || _jobsInFlight || !_replay.Due(StepIndex)) return;
            Mesh mesh = null; Material mat = null;
            if (_displayRenderer != null && _displayRenderer.enabled && _displayRenderer.gameObject.activeInHierarchy)
            {
                var mf = _displayRenderer.GetComponent<MeshFilter>();
                mesh = mf != null ? mf.sharedMesh : null; mat = _displayRenderer.sharedMaterial;
            }
            else if (_previewRenderer != null && !hidePreviewRenderer) { mesh = _mesh; mat = _previewRenderer.sharedMaterial; }
            if (mesh == null || mat == null) return;
            _replay.Record(mesh, mat, StepIndex, CurrentTimeMyr, Mathf.Max(0, TotalSteps - StepIndex),
                (long)Mathf.Max(16, replayBudgetMB) * 1024 * 1024);
        }

        /// <summary>Moves the playback head: forward at ReplayMyrPerSecond while playing behind the simulation, else
        /// with the simulation while following it.</summary>
        void AdvanceHead(float wall)
        {
            if (IsRewinding) return;
            float end = CompletedTimeMyr;
            if (_replayPlaying && !_follow)
            {
                _headMyr += wall * ReplayMyrPerSecond;
                if (_headMyr >= end)
                {
                    _headMyr = end; _follow = true;
                    if (!_playing) _replayPlaying = false;
                }
            }
            else if (_follow) _headMyr = end;
        }

        /// <summary>Shows the replay frame under the head, or the live view when following. True if it changed.</summary>
        bool UpdateDisplay()
        {
            if (IsRewinding) return false;
            int want = (!_follow && _replay.Count > 0) ? Mathf.Max(0, _replay.IndexAt(_headMyr)) : -1;
            if (want < 0) { bool was = IsReplaying; ShowLive(); return was; }
            if (want == _replayFrame) return false;
            ShowReplayFrame(want);
            return true;
        }

        void ShowReplayFrame(int i)
        {
            if (_replayGO == null)
            {
                _replayMesh = new Mesh { name = "Planet Replay", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.HideAndDontSave };
                _replayMesh.MarkDynamic();
                _replayGO = new GameObject("Planet Replay") { hideFlags = HideFlags.HideAndDontSave, layer = gameObject.layer };
                _replayGO.transform.SetParent(transform, false);
                _replayGO.transform.localRotation = DisplayRotation;
                _replayGO.AddComponent<MeshFilter>().sharedMesh = _replayMesh;
                _replayRenderer = _replayGO.AddComponent<MeshRenderer>();
                _replayRenderer.shadowCastingMode = ShadowCastingMode.Off;
                _replayRenderer.receiveShadows = false;
                _replayMpb = new MaterialPropertyBlock();
            }
            var mat = _replay.Decode(i, _replayMesh, _replayMpb);
            if (mat == null) { ShowLive(); return; }
            _replayRenderer.sharedMaterial = mat;
            _replayRenderer.SetPropertyBlock(_replayMpb);
            _replayFrame = i;
            ApplyRendererVisibility();
        }

        /// <summary>Back to the live view.</summary>
        void ShowLive()
        {
            _follow = true;
            _headMyr = CompletedTimeMyr;
            if (_replayFrame < 0) return;
            _replayFrame = -1;
            ApplyRendererVisibility();
        }

        /// <summary>While a replay frame is shown, the live renderers keep updating (and recording) but are not drawn.</summary>
        void ApplyRendererVisibility()
        {
            bool replay = IsReplaying;
            if (_replayRenderer != null) _replayRenderer.enabled = replay;
            if (_previewRenderer != null) _previewRenderer.forceRenderingOff = replay;
            if (_displayRenderer != null) _displayRenderer.forceRenderingOff = replay;
        }

        void DestroyReplayObject()
        {
            SafeDestroy(_replayGO); _replayGO = null; _replayRenderer = null;
            SafeDestroy(_replayMesh); _replayMesh = null;
            _replayFrame = -1;
        }

        void RewindTo(int target)
        {
            CompleteJobs();
            var cp = _checkpoints.AtOrBefore(target);
            if (cp == null) { Debug.LogWarning("[TectonicsMesh] no checkpoint at or before step " + target, this); return; }
            _playing = false; _replayPlaying = false; _finishPending = false;
            cp.RestoreInto(_run);
            _checkpoints.TruncateAfter(target);
            _replay.TruncateAfter(target);
            _settingsLog.TruncateAfter(target);
            float t = target * LastStepMyr;
            _history.RemoveAll(d => d.timeMyr > t + 1e-3f);
            _lastHistoryMyr = _history.Count > 0 ? _history[_history.Count - 1].timeMyr : -1e9f;
            _resimFrom = StepIndex; _resimTarget = target;
            _completedStep = StepIndex;
            _runTimer = System.Diagnostics.Stopwatch.StartNew();
            if (_resimTarget <= StepIndex) FinishRewind();
        }

        /// <summary>One batch of the rewind's re-simulation per tick (no redraws), with the logged settings.</summary>
        void TickRewind()
        {
            CompleteJobs();
            if (StepIndex >= _resimTarget) { FinishRewind(); return; }
            if (_settingsLog.TryAt(StepIndex, out var logged)) _run.Settings = logged;
            int n = Mathf.Min(16, _resimTarget - StepIndex);
            n = Mathf.Min(n, Mathf.Max(1, _settingsLog.NextChangeAfter(StepIndex) - StepIndex));
            _handle = _run.ScheduleSteps(n, default);
            _jobsInFlight = true;
            JobHandle.ScheduleBatchedJobs();
            RepaintViews();
        }

        void FinishRewind()
        {
            _resimTarget = -1;
            _handle = SchedulePreview(default);
            _jobsInFlight = true;
            CompleteJobs();
            ShowLive();
            PublishPoints();
            RefreshDiagnostics();
            LogRun("rewound");
            RepaintViews();
        }

        void RepaintViews()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) UnityEditor.SceneView.RepaintAll();
#endif
        }

        /// <summary>Uploads the computed preview buffers to the mesh and notifies listeners.</summary>
        bool UploadPreview()
        {
            if (_mesh == null || !_verts.IsCreated || !HasSimulation) return false;
            const MeshUpdateFlags f = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;
            _mesh.SetVertices(_verts, 0, _verts.Length, f);
            _mesh.SetColors(_colors, 0, _colors.Length, f);
            _mesh.SetIndices(_triIdx, MeshTopology.Triangles, 0, false);
            if (showWireframe) { _mesh.SetIndices(_lineIdx, MeshTopology.Lines, 1, false); _linesUploaded = true; }
            if (MapWanted) UpdateMap();
            PreviewUploaded?.Invoke(this);
            RecordReplayFrame();
            return true;
        }

        // ================================================================== snapshot
        PlanetPoint MakePoint(int i)
        {
            var s = _run.State;
            float t = s.thickness[i];
            return new PlanetPoint
            {
                position = s.pos[i], velocity = s.vel[i],
                thickness = t, density = s.density[i], age = s.age[i], stiffness = s.stiffness[i],
                faultType = (FaultType)s.faultType[i], faultActivity = s.faultActivity[i], faultDir = s.faultDir[i],
                orogeny = s.orogeny[i], extension = s.extension[i], arc = s.arc[i],
                shear = s.shear[i], hotspot = s.hotspot[i], crowding = 1f,
                elevationKm = TMath.ElevationKm(t, s.age[i], _run.CurrentParams.P),
                felsic = s.volume[i] > 0f ? s.felsic[i] / s.volume[i] : 0f,
                damage = s.damage[i],
                materialCoord = s.matCoord[i], provenance = s.prov[i], metamorphicGrade = s.metaGrade[i],
                lastOrogenyMyr = OrogenyRecord.LastOrogenyMyr(s.orogAge[i], CurrentTimeMyr)
            };
        }

        void FillSnapshot()
        {
            if (!HasSimulation) return;
            var s = _run.State;
            if (_live == null || _live.Length != s.VCap) _live = new PlanetPoint[s.VCap];
            int n = 0;
            for (int i = 0; i < s.VCap; i++) if (s.alive[i] == 1) _live[n++] = MakePoint(i);
            _liveCount = n;
        }

        public List<FaultSample> ExtractFaultSamples(float minActivity = 0.12f)
        {
            var result = new List<FaultSample>();
            foreach (var p in Points)
            {
                if (p.faultType == FaultType.None || p.faultActivity < minActivity) continue;
                result.Add(new FaultSample { position = p.position, tangent = p.faultDir, type = p.faultType, activity = p.faultActivity, thickness = p.thickness });
            }
            return result;
        }

        // ================================================================== preview mesh
        void SyncPreviewObject()
        {
            bool want = showPreviewMesh && HasSimulation;
            if (!want) { if (_previewGO != null) DestroyPreview(); return; }
            var s = _run.State;

            if (_previewGO == null || _mesh == null || !_verts.IsCreated || _verts.Length != s.VCap + 1 || _triIdx.Length != s.TCap * 3)
            {
                BuildPreview(s.VCap, s.TCap);
                _previewDirty = true;
            }

            var face = previewMaterial != null ? previewMaterial : AutoMaterial();
            if (showWireframe)
            {
                var wire = wireMaterial != null ? wireMaterial : AutoWire();
                if (wireMaterial == null && wire.HasProperty("_Color") && wire.color != wireColor) wire.color = wireColor;
                if (_mats2[0] != face || _mats2[1] != wire || _previewRenderer.sharedMaterials.Length != 2)
                {
                    _mats2[0] = face; _mats2[1] = wire;
                    _previewRenderer.sharedMaterials = _mats2;
                }
                if (!_linesUploaded) _previewDirty = true;
            }
            else
            {
                if (_mats1[0] != face || _previewRenderer.sharedMaterials.Length != 1)
                {
                    _mats1[0] = face;
                    _previewRenderer.sharedMaterials = _mats1;
                }
                _linesUploaded = false;
            }

            if (!Mathf.Approximately(_meshBoundsRadius, previewRadius))
            {
                _meshBoundsRadius = previewRadius;
                _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (previewRadius * 2.2f));
                _previewDirty = true;
            }
            if (_previewRenderer.enabled == hidePreviewRenderer) _previewRenderer.enabled = !hidePreviewRenderer;
            ApplyRendererVisibility();
        }

        void BuildPreview(int vCap, int tCap)
        {
            DestroyPreview();
            _verts = new NativeArray<float3>(vCap + 1, Allocator.Persistent);
            _colors = new NativeArray<Color32>(vCap + 1, Allocator.Persistent);
            _triIdx = new NativeArray<int>(tCap * 3, Allocator.Persistent);
            _lineIdx = new NativeArray<int>(tCap * 6, Allocator.Persistent);
            for (int i = 0; i < _triIdx.Length; i++) _triIdx[i] = vCap;
            for (int i = 0; i < _lineIdx.Length; i++) _lineIdx[i] = vCap;

            _mesh = new Mesh { name = "Tectonics Mesh Preview", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.HideAndDontSave };
            _mesh.MarkDynamic();
            _mesh.SetVertices(_verts);
            _mesh.SetColors(_colors);
            _mesh.subMeshCount = 2;
            _mesh.SetIndices(_triIdx, MeshTopology.Triangles, 0, false);
            _mesh.SetIndices(_lineIdx, MeshTopology.Lines, 1, false);
            _linesUploaded = false;
            _meshBoundsRadius = previewRadius;
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (previewRadius * 2.2f));

            _previewGO = new GameObject("Tectonics Mesh Preview") { hideFlags = HideFlags.HideAndDontSave, layer = gameObject.layer };
            _previewGO.transform.SetParent(transform, false);
            _previewGO.transform.localRotation = DisplayRotation;
            _previewGO.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _previewRenderer = _previewGO.AddComponent<MeshRenderer>();
            _previewRenderer.shadowCastingMode = ShadowCastingMode.Off;
            _previewRenderer.receiveShadows = false;
            _mats1[0] = null; _mats2[0] = null; _mats2[1] = null;
        }

        void DestroyPreview()
        {
            if (_jobsInFlight) { _handle.Complete(); _jobsInFlight = false; }
            _previewPending = false;
            SafeDestroy(_previewGO); _previewGO = null; _previewRenderer = null;
            SafeDestroy(_mesh); _mesh = null;
            if (_verts.IsCreated) _verts.Dispose();
            if (_colors.IsCreated) _colors.Dispose();
            if (_triIdx.IsCreated) _triIdx.Dispose();
            if (_lineIdx.IsCreated) _lineIdx.Dispose();
            DestroyMap();
            DestroyReplayObject();
        }

        // ================================================================== flat map
        void UpdateMap()
        {
            var s = _run.State;
            int n = s.TCap * 6;
            if (_mapMesh == null || !_mapVerts.IsCreated || _mapVerts.Length != n)
            {
                DestroyMap();
                _mapVerts = new NativeArray<float3>(n, Allocator.Persistent);
                _mapColors = new NativeArray<Color32>(n, Allocator.Persistent);
                var idx = new int[n];
                for (int i = 0; i < n; i++) idx[i] = i;
                _mapMesh = new Mesh { name = "Tectonics Map", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.HideAndDontSave };
                _mapMesh.MarkDynamic();
                _mapMesh.SetVertices(_mapVerts);
                _mapMesh.SetColors(_mapColors);
                _mapMesh.SetIndices(idx, MeshTopology.Triangles, 0, false);
                _mapMesh.bounds = new Bounds(Vector3.zero, new Vector3(8f, 4f, 1f));
            }
            if (_mapRT == null)
            {
                _mapRT = new RenderTexture(MapWidth, MapHeight, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
                { name = "Tectonics Map", hideFlags = HideFlags.HideAndDontSave, antiAliasing = 4, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
                _mapRT.Create();
            }
            if (_mapMaterial == null)
            {
                var sh = Shader.Find("PlanetGen/TectonicMap");
                if (sh == null) return;
                _mapMaterial = new Material(sh) { name = "Tectonics Map (auto)", hideFlags = HideFlags.HideAndDontSave };
            }

            new MeshMapJob { V = s.V, triAlive = s.triAlive, pos = s.pos, colors = _colors, mapVerts = _mapVerts, mapColors = _mapColors }
                .Schedule(s.TCap, 256).Complete();
            const MeshUpdateFlags f = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;
            _mapMesh.SetVertices(_mapVerts, 0, n, f);
            _mapMesh.SetColors(_mapColors, 0, n, f);

            _mapCmd ??= new CommandBuffer { name = "Tectonics Map" };
            _mapCmd.Clear();
            _mapCmd.SetRenderTarget(_mapRT);
            _mapCmd.ClearRenderTarget(false, true, new Color(0.05f, 0.05f, 0.06f, 1f));
            // renderIntoTexture = false: with true, the DirectX flip is applied on top of the one Unity already does
            // for render textures and the map comes out upside down (verified by reading the texture back).
            _mapCmd.SetViewProjectionMatrices(Matrix4x4.identity, GL.GetGPUProjectionMatrix(Matrix4x4.identity, false));
            _mapCmd.DrawMesh(_mapMesh, Matrix4x4.identity, _mapMaterial, 0, 0);
            Graphics.ExecuteCommandBuffer(_mapCmd);
        }

        void DestroyMap()
        {
            SafeDestroy(_mapMesh); _mapMesh = null;
            if (_mapVerts.IsCreated) _mapVerts.Dispose();
            if (_mapColors.IsCreated) _mapColors.Dispose();
            if (_mapRT != null) { _mapRT.Release(); SafeDestroy(_mapRT); _mapRT = null; }
            _mapCmd?.Release(); _mapCmd = null;
        }

        Material AutoMaterial()
        {
            if (_autoMaterial != null) return _autoMaterial;
            var sh = Shader.Find("PlanetGen/TectonicPreview");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            _autoMaterial = new Material(sh) { name = "Tectonics Mesh Preview (auto)", hideFlags = HideFlags.HideAndDontSave };
            return _autoMaterial;
        }

        Material AutoWire()
        {
            if (_autoWire != null) return _autoWire;
            var sh = Shader.Find("PlanetGen/TectonicWire");
            if (sh == null) sh = Shader.Find("Hidden/Internal-Colored");
            _autoWire = new Material(sh) { name = "Tectonics Wire (auto)", hideFlags = HideFlags.HideAndDontSave, color = wireColor };
            return _autoWire;
        }

        static void SafeDestroy(UnityEngine.Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
        }

        // ================================================================== gizmos
        static readonly Color[] FaultColors =
        {
            new Color(0.4f, 0.4f, 0.4f), Color.red, new Color(1f, 0.55f, 0f), Color.magenta, Color.cyan
        };

        void OnDrawGizmos()
        {
            if (!drawGizmos) return;
            // gizmos turn with the drawn planet (DisplayRotation; visual only)
            Gizmos.matrix = transform.localToWorldMatrix * Matrix4x4.Rotate(DisplayRotation);
            float r = previewRadius;

            if (drawFaultDirections)
            {
                PlanetPoint[] pts = _liveCount > 0 && _live != null ? _live : Points;
                int count = pts == _live ? _liveCount : (Points?.Length ?? 0);
                Camera cam = Camera.current;
                for (int i = 0; i < count; i += gizmoStride)
                {
                    var p = pts[i];
                    if (p.faultType == FaultType.None || p.faultActivity <= faultThreshold) continue;
                    if (hideBackside && cam != null)
                    {
                        Vector3 wp = transform.TransformPoint(DisplayRotation * (p.position * r));
                        Vector3 nrm = transform.TransformDirection(DisplayRotation * p.position);
                        Vector3 toCam = cam.orthographic ? -cam.transform.forward : cam.transform.position - wp;
                        if (Vector3.Dot(nrm, toCam) <= 0f) continue;
                    }
                    Gizmos.color = FaultColors[(int)p.faultType];
                    Gizmos.DrawRay(p.position * (r * 1.002f), p.faultDir * (TargetEdge * r * 0.8f));
                }
            }

            if (drawConvection && ConvectionPoints != null)
            {
                foreach (var c in ConvectionPoints)
                {
                    // dormant slots grey; forming / declining cells fade with their amplitude
                    var col = c.temp > 0 ? Color.red : Color.blue;
                    Gizmos.color = c.phase == ConvPhase.Dormant ? new Color(0.5f, 0.5f, 0.5f, 0.6f)
                                 : Color.Lerp(new Color(0.5f, 0.5f, 0.5f, 0.6f), col, Mathf.Clamp01(c.amplitude));
                    Gizmos.DrawWireSphere((Vector3)c.pos * r * 1.02f, r * 0.03f * Mathf.Max(0.3f, Mathf.Abs(c.temp)));
                }
            }
        }
    }
}
