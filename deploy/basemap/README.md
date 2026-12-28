# Basemap of the Kingdom
`ksa.pmtiles` (about 440 MB) goes in this folder. It is not in git: GitHub refuses files over 100 MB.

**Make it** (from the repository root; needs `pmtiles` 1.31.2 or later from [go-pmtiles](https://github.com/protomaps/go-pmtiles/releases)):

```powershell
pmtiles extract https://build.protomaps.com/20261227.pmtiles deploy/basemap/ksa.pmtiles --region=src/GeoAssets.Web/Shared/Data/Boundary/kingdom-boundary.geojson
```

It reads only the Kingdom's parts of the 140 GB world file. Then check it with `pmtiles verify deploy/basemap/ksa.pmtiles`.

- **Keep the date.** `20261227` is the snapshot of the boundary file (D-018). Protomaps removes old builds after a while, so keep a copy of the result.
- **Licence:** © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/). The credit must stay visible on the map.
