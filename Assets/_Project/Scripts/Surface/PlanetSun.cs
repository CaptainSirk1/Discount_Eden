using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Surface
{
    /// <summary>
    /// Sun direction over the seasons (Docs/Surface/CLOUDS.md §2.4). The planet's +Y is the spin axis; the scene light
    /// gives the sun's longitude, and the subsolar latitude follows the season: asin(sin(tilt)·sin(2π·yearPhase)).
    /// The day/night sweep is not here: the drawn planet itself turns (PlanetTectonicsMesh.DisplayRotation).
    /// </summary>
    public static class PlanetSun
    {
        /// <param name="axis">spin axis (world, unit)</param>
        /// <param name="reference">direction to the scene's sun (world, unit)</param>
        /// <param name="yearPhase">0 = northern spring equinox</param>
        public static Vector3 Direction(Vector3 axis, Vector3 reference, float tiltDeg, double yearPhase)
        {
            Vector3 e1 = Vector3.ProjectOnPlane(reference, axis);
            if (e1.sqrMagnitude < 1e-8f) e1 = Vector3.ProjectOnPlane(Vector3.right, axis);
            if (e1.sqrMagnitude < 1e-8f) e1 = Vector3.ProjectOnPlane(Vector3.forward, axis);
            e1.Normalize();
            float decl = DeclinationRad(tiltDeg, yearPhase);
            return (math.cos(decl) * e1 + math.sin(decl) * axis).normalized;
        }

        /// <summary>Latitude of the subsolar point, radians.</summary>
        public static float DeclinationRad(float tiltDeg, double yearPhase)
        {
            double f = yearPhase - math.floor(yearPhase);
            return (float)math.asin(math.sin(math.radians((double)tiltDeg)) * math.sin(2.0 * math.PI_DBL * f));
        }
    }
}
