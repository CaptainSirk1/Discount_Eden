#!/bin/sh
# Earth baseline (Docs/World/EARTH_BASELINE.md): downloads the raw datasets into data/ (not in git, ~0.5 GB),
# then:  python -m venv venv && venv/Scripts/pip install numpy netCDF4 && venv/Scripts/python.exe prepare.py
set -e
cd "$(dirname "$0")"
mkdir -p data && cd data
# NOAA ETOPO 2022, 60 arc-second surface elevation (public domain). Large: resume with -C - if interrupted.
curl -L -C - -o ETOPO_2022_60s_surface.nc \
  "https://www.ngdc.noaa.gov/thredds/fileServer/global/ETOPO2022/60s/60s_surface_elev_netcdf/ETOPO_2022_v1_60s_N90W180_surface.nc"
# Seton et al. 2020, ocean-floor age grid, 6 arc-minutes (EarthByte, CC BY 4.0)
curl -L -C - -o age.2020.1.GTS2012.6m.nc \
  "https://www.earthbyte.org/webdav/ftp/Data_Collections/Seton_etal_2020_PresentDayGrids/age.2020.1.GTS2012.6m.nc"
# CRUST1.0 (Laske et al. 2013), 1-degree crustal model
curl -L -o crust1.0.tar.gz "http://igppweb.ucsd.edu/~gabi/crust1/crust1.0.tar.gz"
tar -xzf crust1.0.tar.gz
