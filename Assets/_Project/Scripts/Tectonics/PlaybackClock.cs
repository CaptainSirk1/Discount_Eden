using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace PlanetGen.Tectonics.MeshSim
{
    /// <summary>
    /// Playback clock of the planet's visual effects (Docs/Surface/CLOUDS.md §3.4, Experimental). Maps simulated time
    /// (Myr) to "playback seconds": the wall time the run spent playing to reach it. The displayed spin, the seasons and
    /// the clouds are functions of it, so the same displayed frame always looks the same, also after scrubbing back or
    /// rewinding. Visual only: never read by the simulation.
    ///
    /// Recorded as the run goes: each new simulated time adds the wall time the simulation played since the previous
    /// record, so live the clock runs 1:1 with real time. Where no playing time was measured (single steps, the first
    /// record after a branch) it adds ΔMyr / the run's 1x replay rate instead. When the simulation goes back (rewind,
    /// restart) the entries after it are dropped; re-simulated steps up to a rewind target are not recorded again, so
    /// their times stay as they were. The 1x replay rate is total Myr / total playing time, so a 1x replay takes as long
    /// as the run did overall (its pace is even, the run's was not).
    /// </summary>
    public sealed class PlaybackClock
    {
        readonly List<float> _myr = new List<float>();
        readonly List<double> _sec = new List<double>();
        float _rate = 1f;      // Myr per playback second at the last record (extrapolation past the end)
        double _lastWall;      // playing wall time at the last record

        public int Count => _myr.Count;

        public void Clear() { _myr.Clear(); _sec.Clear(); _lastWall = 0; }

        /// <summary>Records the newest simulated time. wallSeconds: total wall time the simulation has played so far;
        /// rateMyrPerSecond: the run's 1x replay speed now.</summary>
        public void Record(float timeMyr, double wallSeconds, float rateMyrPerSecond)
        {
            _rate = math.max(rateMyrPerSecond, 1e-6f);
            int n = _myr.Count;
            // the simulation went back: drop the abandoned branch
            bool branched = false;
            while (n > 0 && _myr[n - 1] > timeMyr + 1e-4f) { _myr.RemoveAt(n - 1); _sec.RemoveAt(n - 1); n--; branched = true; }
            if (n > 0 && Mathf.Abs(_myr[n - 1] - timeMyr) <= 1e-4f)
            {
                // no new step: keep counting the playing time toward the next one, unless the abandoned branch's
                // playing time must be dropped
                if (branched) _lastWall = wallSeconds;
                return;
            }
            double played = wallSeconds - _lastWall;
            _lastWall = wallSeconds;
            double dt = (timeMyr - (n > 0 ? _myr[n - 1] : 0f)) / _rate;
            if (n > 0 && !branched && played > 0.0) dt = played;
            double s = n == 0 ? timeMyr / _rate : _sec[n - 1] + dt;
            _myr.Add(timeMyr); _sec.Add(s);
        }

        /// <summary>Playback seconds at a simulated time (interpolated; extrapolated past the newest record).</summary>
        public double SecondsAt(float timeMyr)
        {
            int n = _myr.Count;
            if (n == 0) return timeMyr / _rate;
            if (timeMyr <= _myr[0]) return _sec[0] - (_myr[0] - timeMyr) / _rate;
            if (timeMyr >= _myr[n - 1]) return _sec[n - 1] + (timeMyr - _myr[n - 1]) / _rate;
            int lo = 0, hi = n - 1;
            while (hi - lo > 1) { int m = (lo + hi) >> 1; if (_myr[m] <= timeMyr) lo = m; else hi = m; }
            double u = (timeMyr - _myr[lo]) / math.max(_myr[hi] - _myr[lo], 1e-9f);
            return _sec[lo] + u * (_sec[hi] - _sec[lo]);
        }
    }
}
