# D-011 — Maps: MapLibre GL JS 6 with a self-hosted Protomaps basemap
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Related: D-001 (whole stack); D-005 (map requirements), D-007; D-009; D-010; F-04, F-05, F-07, F-08, F-09, F-12, F-14

## Context
D-005 (Accepted) lists what the map library and provider must offer:
- keyboard pan and zoom, with visible focus;
- mirrored controls with Arabic and English labels;
- custom status markers;
- clustering of at least 10,000 points with a count;
- click or tap placement, and centre-crosshair placement;
- a point-in-Kingdom check;
- a provider whose licence and hosting suit a Saudi government entity.

The map must also show the same result set as the list (BR-11), cover the whole Kingdom (F-08) and meet 3 s / 2 s (F-14). Assumption A-18: a standard public street map is enough. Paid licences are allowed (D-001 inputs).

## Options considered: library
### Option A — MapLibre GL JS 6
- Pros:
  - **Active and open.** BSD licence, actively released: v6.0 and v6.1 in 07/2026 ([MapLibre newsletter](https://maplibre.org/news/2026-08-02-maplibre-newsletter-jul-2026/), checked 2026-12-13).
  - **Clustering built in.** Clustering is part of the GeoJSON source, through Supercluster ([MapLibre cluster example](https://maplibre.org/maplibre-gl-js/docs/examples/cluster/), checked 2026-12-13).
  - **Vector tiles.** It reads vector tiles, including PMTiles.
- Cons:
  - **Arabic labels need a plugin.** Arabic label shaping needs the RTL text plugin ([MapLibre RTL example](https://maplibre.org/maplibre-gl-js/docs/examples/add-support-for-right-to-left-scripts/), checked 2026-12-13).
  - **ES modules only.** v6 is ES-module only ([migration guide](https://maplibre.org/maplibre-gl-js/docs/guides/v5-to-v6-migration-guide/)).
  - **WebGL is required.**
### Option B — Leaflet (+ markercluster)
- Pros:
  - The simplest API.
  - Raster tiles carry their labels already drawn.
- Cons:
  - **Old stable, beta successor.** 2.0 is still in beta (beta 4, 11/2026), and 1.9 is the old stable line ([Leaflet blog](https://leafletjs.com/blog.html), checked 2026-12-13).
  - **Clustering is a plugin.**
### Option C — OpenLayers 10.11
- Pros:
  - The most complete: projections and OGC standards ([releases](https://www.github.com/openlayers/openlayers/releases), checked 2026-12-13).
- Cons:
  - A larger API to learn than the POC needs.
### Option D — ArcGIS Maps SDK for JavaScript (Esri)
- Pros:
  - **Licence.** No SDK fee; it uses Location Platform services with a free tier and pay-as-you-go ([Esri licensing](https://developers.arcgis.com/javascript/latest/licensing/), checked 2026-12-13).
  - **Local presence.** Esri is widely used by the municipal sector, including support for Balady ([Arabian Business](https://www.arabianbusiness.com/industries/technology/saudi-arabia-uses-gis-technology-to-help-achieve-vision-2030-goals), checked 2026-12-13).
- Cons:
  - **Vendor lock-in.**
  - **Exposed key.** An API key sits in the browser.
  - **Free tier can change.**
  - **Clashing look.** Its own widget style (Calcite) clashes with NDS.
  - **Arabic quality unverified.** Arabic basemap quality was not checked.

## Options considered: basemap
| Option | Licence and cost | Notes |
|---|---|---|
| **Protomaps PMTiles extract of the Kingdom, served by the app** | OpenStreetMap data under ODbL (visible "© OpenStreetMap" credit). Code under BSD-3. No per-load fee ([Protomaps FAQ](https://protomaps.com/faq), checked 2026-12-13). | No external call and no key. Moves inside the Kingdom with the app. Needs a periodic rebuild. |
| MapTiler Cloud | The free plan is for non-commercial use only ([MapTiler terms](https://www.maptiler.com/cloud/terms/), checked 2026-12-13). Paid plans start at about USD 25–30 per month (third-party figures, unverified). | Quickest to start. External service with a key in the browser. |
| Esri basemaps | Location Platform free tier, then pay-as-you-go. | Ties us to Esri. |
| Google Maps Platform | Monthly free caps per SKU since 2025-03-01 ([Google](https://developers.google.com/maps/billing-and-pricing/march-2025), checked 2026-12-13). | Terms and an external dependency. A weak fit with MapLibre. |

## Criteria and comparison (library; weights from D-001)
| Criterion (weight) | A MapLibre | B Leaflet | C OpenLayers | D ArcGIS | Why |
|---|---|---|---|---|---|
| C1 Fit (20) | 5 | 4 | 5 | 5 | A has built-in clustering. B needs the cluster plugin. |
| C2 Skills (15) | 3 | 4 | 2 | 3 | Leaflet is the easiest to learn. OpenLayers is the hardest. |
| C3 Arabic / RTL (10) | 4 | 4 | 4 | 4 | A needs the RTL plugin. B uses labels drawn in the tiles. |
| C4 NDS fit (10) | 4 | 4 | 4 | 3 | Controls are NDS buttons outside the canvas. ArcGIS widgets use their own style. |
| C5 Maturity (10) | 5 | 3 | 5 | 5 | Leaflet 2.0 is in beta. |
| C6 Accessibility (8) | 4 | 4 | 4 | 4 | The keyboard handlers are unverified for all four (D-001, open point 4). |
| C7 Licence, cost (8) | 5 | 5 | 5 | 3 | ArcGIS is usage-based. |
| C8 Security (7) | 5 | 4 | 5 | 4 | No key with self-hosted tiles. |
| C9 Deployment (6) | 5 | 5 | 5 | 4 | |
| C10 POC size (6) | 4 | 5 | 3 | 3 | |
| **Weighted score** | **4.36** | **4.10** | **4.15** | **3.91** | |

## Decision
Use MapLibre GL JS 6 with:
- the RTL text plugin;
- its built-in GeoJSON clustering;
- custom status markers that reuse the NDS status icons (D-005, Q4);
- NDS buttons for the map controls.

The basemap is a Protomaps PMTiles extract of the Kingdom, served by the app. The map gets the filtered asset points as GeoJSON from the same filter parameters as the list (BR-11).

## Rationale (why it beats each alternative)
- **The top three libraries are close.** That is said honestly. The tie-breakers for MapLibre:
  - clustering is built in;
  - it reads PMTiles directly, which allows a self-hosted basemap with no external service;
  - it has an active stable release.
- **Leaflet** stays a reasonable fallback if simplicity becomes the priority. Its next major version is still in beta.
- **OpenLayers** has more than the POC needs, at a higher learning cost.
- **ArcGIS** brings a widely used government platform, but at the cost of vendor lock-in, a browser key, usage-based terms and a visual clash with NDS. None of that is needed for points on a street map (A-18).
- **Basemap.** Self-hosting avoids per-load fees, browser keys and data leaving the server, and it moves inside the Kingdom unchanged. MapTiler is the fallback if the Arabic labels fail review.

## Consequences
- **Trade-offs:**
  - The basemap must be rebuilt from OpenStreetMap from time to time.
  - The "© OpenStreetMap" credit must stay visible.
  - Basemap styling is our job.
  - WebGL is required in the browser.
- **Follow-up (phase 04):**
  - Replace the D-005 placeholder with the real map.
  - Build the Kingdom extract.
  - Add the RTL plugin.
  - Measure clustering with 10,000 points on a phone (F-14). No published MapLibre figure was found.
- **Risks:**
  - OpenStreetMap border lines and Arabic labels may not match the official Saudi view (D-001, open point 3).
  - Keyboard pan and zoom are not yet verified (D-001, open point 4).
- **Revisit if:**
  - the client requires Esri or an official GEOSA basemap;
  - the Arabic label review fails;
  - lines and areas (FP-08) or administrative areas (FP-10) need server-side vector tiles.
