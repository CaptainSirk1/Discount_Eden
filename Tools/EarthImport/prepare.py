"""Earth baseline, step 1: turns the raw datasets into simple binary grids for the Unity importer
(Assets/_Project/Scripts/World/Editor/EarthImport.cs; Docs/World/EARTH_BASELINE.md).

Run from Tools/EarthImport with the venv:  venv/Scripts/python.exe prepare.py
Inputs (data/, not in git; fetch.sh downloads them):
  ETOPO_2022_60s_surface.nc   NOAA ETOPO 2022, 60 arc-second surface elevation (m), public domain
  age.2020.1.GTS2012.6m.nc    Seton et al. 2020 ocean-floor age (Myr), EarthByte, CC BY 4.0
  crust1.bnds                 CRUST1.0 (Laske et al. 2013), 1-degree layer boundaries (km)
Outputs (out/, not in git), all little-endian, rows from north to south, columns from 180 W eastward, cell-centred:
  earth_relief_5m.i16    2160 x 4320 int16, metres: ETOPO block mean over 5 x 5 arc-minutes (~9 km)
  earth_age_6m.f32       1800 x 3600 float32, Myr, NaN off oceanic crust (mean of the 4 corner nodes)
  earth_crust_1deg.f32   180 x 360 float32 x 3 planes: crust thickness without water and ice (km), ice (km), water (km)
  earth_grids.json       layout of the above
"""
import json, os
import numpy as np
import netCDF4

HERE = os.path.dirname(os.path.abspath(__file__))
DATA, OUT = os.path.join(HERE, "data"), os.path.join(HERE, "out")
os.makedirs(OUT, exist_ok=True)


def relief():
    d = netCDF4.Dataset(os.path.join(DATA, "ETOPO_2022_60s_surface.nc"))
    v = d.variables["z"]                         # (10800 lat ascending from -89.99, 21600 lon from -179.99)
    v.set_auto_mask(False)
    nlat, nlon, b = 10800, 21600, 5
    z = v[:]                                     # whole grid at once (~0.9 GB): strip reads of the compressed file are slow
    print("relief read", z.shape, flush=True)
    m = z.reshape(nlat // b, b, nlon // b, b).mean(axis=(1, 3), dtype=np.float64)[::-1]   # north to south
    out = np.clip(np.rint(m), -32768, 32767).astype(np.int16)
    del z, m
    out.tofile(os.path.join(OUT, "earth_relief_5m.i16"))
    print("relief", out.shape, out.min(), out.max())
    return {"file": "earth_relief_5m.i16", "type": "int16", "units": "m", "rows": out.shape[0], "cols": out.shape[1],
            "cellDeg": 5 / 60, "source": "NOAA ETOPO 2022 60 arc-second surface elevation (public domain)"}


def age():
    d = netCDF4.Dataset(os.path.join(DATA, "age.2020.1.GTS2012.6m.nc"))
    z = np.ma.filled(np.asarray(d.variables["z"][:], np.float64) if not np.ma.isMaskedArray(d.variables["z"][:])
                     else d.variables["z"][:].astype(np.float64), np.nan)      # (1801 lat from -90, 3601 lon from -180), nodes
    cells = 0.25 * (z[:-1, :-1] + z[1:, :-1] + z[:-1, 1:] + z[1:, 1:])        # NaN if any corner is off the ocean floor
    cells = cells[::-1].astype(np.float32)                                     # north to south
    cells.tofile(os.path.join(OUT, "earth_age_6m.f32"))
    print("age", cells.shape, np.nanmin(cells), np.nanmax(cells), "ocean share", np.isfinite(cells).mean())
    return {"file": "earth_age_6m.f32", "type": "float32", "units": "Myr", "rows": cells.shape[0], "cols": cells.shape[1],
            "cellDeg": 0.1, "source": "Seton et al. 2020, ocean-floor age, GTS2012 (EarthByte, CC BY 4.0)"}


def crust():
    b = np.loadtxt(os.path.join(DATA, "crust1.bnds"))   # 64800 x 9: depths (km, up positive) of the layer boundaries
    b = b.reshape(180, 360, 9)                           # from 89.5 N, 179.5 W, longitude inner: already north-first
    water = b[:, :, 0] - b[:, :, 1]
    ice = b[:, :, 1] - b[:, :, 2]
    crust = b[:, :, 2] - b[:, :, 8]                      # sediments and crystalline crust, to the Moho
    planes = np.stack([crust, ice, water]).astype(np.float32)
    planes.tofile(os.path.join(OUT, "earth_crust_1deg.f32"))
    print("crust", crust.min(), crust.max())
    return {"file": "earth_crust_1deg.f32", "type": "float32", "units": "km", "rows": 180, "cols": 360, "planes":
            ["crust (no water or ice)", "ice", "water"], "cellDeg": 1.0, "source": "CRUST1.0 (Laske et al. 2013)"}


if __name__ == "__main__":
    grids = {"layout": "rows north to south, columns from 180 W eastward, cell-centred, little-endian",
             "relief": relief(), "age": age(), "crust": crust()}
    with open(os.path.join(OUT, "earth_grids.json"), "w") as f:
        json.dump(grids, f, indent=2)
    print("wrote", OUT)
