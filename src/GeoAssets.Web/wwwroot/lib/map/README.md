# Map library files (T-05, D-011)
Served at `/lib/map/`. Taken unchanged from the published packages, except that the `sourceMappingURL` line is removed.

| File | Source | Licence |
|---|---|---|
| `maplibre-gl.mjs`, `maplibre-gl-worker.mjs`, `maplibre-gl.css` | npm `maplibre-gl` 6.23.1 | BSD-3-Clause, `LICENSE-maplibre-gl.txt` |
| `pmtiles.js` | npm `pmtiles` 4.5.0 (contains `fflate`) | BSD-3-Clause, `LICENSE-pmtiles.txt`; fflate: MIT, `LICENSE-fflate.txt` |
| `basemaps.js` | npm `@protomaps/basemaps` 5.7.2 | BSD-3-Clause, `LICENSE-basemaps.txt` |
| `fonts/` | [protomaps/basemaps-assets](https://github.com/protomaps/basemaps-assets): Noto Sans, 12 ranges (Latin, Greek, Arabic, punctuation) of each of 3 styles | SIL OFL 1.1, `fonts/OFL.txt` |
| `sprites/` | protomaps/basemaps-assets, `sprites/v4/light` | MIT, `sprites/LICENSE.txt` |

A letter outside these font ranges is drawn with a font of the device.

To update: take the new package files, remove the `sourceMappingURL` line, change the versions here, and run TC-15, TC-42 and TC-43 again.
