# D-018 — Source of the Kingdom boundary, and how borders appear on the map
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Related: F-04, F-05, F-08; BR-3; Q-37, Q-38, Q-39; D-001 open points 2 and 3; D-011; T-04, T-05

## Context
- **The inside-the-Kingdom check needs a boundary.** BR-3, F-04 and F-05 refuse a location outside the Kingdom, and the check is `ST_Covers(kingdom_boundary.area, point)`. It needs a polygon of the Kingdom.
- **Client answers, round 4 (2026-12-13, [source](../01-business-analysis/sources/answers-round-4-2026-12-13.md)):**
  - **Q-37:**
    - The client will not provide a boundary file.
    - Choosing the source is our engineering responsibility, weighing accuracy, coverage, licence, cost and fit.
    - The recommendation, reasons and limits go into the technical specification.
  - **Q-38:**
    - The requirement stays "inside the geographic borders of the Kingdom".
    - There is no extra rule for marine assets.
    - Territorial waters are **not** excluded; the details follow the chosen source.
  - **Q-39:**
    - There is no requirement to draw our own border layer or to hide the basemap's borders.
    - A recommendation is welcome, without new requirements or needless complexity.
- **What matters for accuracy:**
  - **Coasts.** Many assets sit on corniches, ports and islands such as Farasan. A coarse coastline would refuse real assets.
  - **Land borders.** These matter less: few assets sit right on them.

## Options considered (checked 2026-12-13)
| Option | What it is | Accuracy and coverage | Licence and cost | Fit |
|---|---|---|---|---|
| **A — OpenStreetMap country boundary** (Saudi Arabia, `admin_level=2`), taken from the **same OSM snapshot** as the basemap (D-011) | Community map data, detailed. Saudi region boundaries were imported in 2021 from an official Ministry of Health dataset ([OSM wiki](https://wiki.openstreetmap.org/wiki/Saudi_Arabia/Admin_Boundaries_of_Regions_and_Governorates_Import)). | Detailed land borders. By OSM practice the country boundary includes the territorial sea. **To verify in T-04.** | ODbL, free. Its attribution is already shown for the basemap. | Good: matches what users see on the map. |
| **B — GEOSA official map of the Kingdom** | The official reference for the Kingdom's boundaries ([GEOSA](https://geosa.gov.sa/en/About/Pages/OfficialSaudiMap.aspx)) | Scale 1:2,000,000, so a line is about 1 km wide. Shows land and sea borders. | Supplied as **GeoPDF or GeoTIFF images on request**, not as vector data. Terms of use are not published on the page. | Poor as data: it would have to be traced by hand, roughly. **Excellent as the visual reference** to check A. |
| **C — GEOSA National Geospatial Platform / Saudi Open Data "international land borders"** | Official datasets | Unknown. The title says *land* borders, so it is likely without the sea. | The pages could not be reached from our network on 2026-12-13. | Unverified; cannot rely on it now. |
| **D — Natural Earth 1:10m** | Free world dataset; shows *de facto* borders, with point-of-view variants for some countries ([Natural Earth](https://www.naturalearthdata.com/downloads/10m-cultural-vectors/10m-admin-0-countries/)) | Coarse: coast errors of hundreds of metres. Land only, no territorial sea. | Free. | Poor: would refuse coastal assets. |
| **E — GADM / geoBoundaries** | World administrative boundaries | Medium, land only. | GADM restricts redistribution and commercial use. geoBoundaries is CC BY 4.0 but from mixed sources. | Weaker than A on every point. |

### How borders appear on the map (Q-39)
| Option | Effort | Result |
|---|---|---|
| **M1 — Keep the basemap borders.** With source A they are the same OSM line the check uses. | None | What users see matches what the system checks. |
| M2 — Hide the basemap borders and draw our own layer | Extra layer and style work | Only needed if the check used a different source than the map. |
| M3 — No borders at all | Small style change | Users cannot see why a location near a border is refused. |

## Decision
1. **Boundary source: A.** Use the OSM country boundary of Saudi Arabia, cut from the same OSM snapshot as the basemap, including the territorial sea, as Q-38 allows. Then:
   - **Check A against B.** Compare it visually with the GEOSA official map. Record any visible difference and report it to the user before the demo.
   - **Store the provenance.** Save the source, snapshot date and licence in `kingdom_boundary.source`.
2. **Map display: M1.** Keep the basemap's borders. Add no extra layer.
3. **Replaceable.** If the client later obtains an official vector file (from GEOSA or its own GIS unit), it replaces A by reloading one table. No code changes.

## Rationale
- **Accuracy where it matters.** Because the polygon includes the territorial sea, coastal and island assets sit well inside it. Coastline precision stops mattering, and land borders in OSM are detailed.
- **Consistency.** The map and the check use the same line, so a refused location is explainable on screen (AX-friendly), and M1 adds no work. This answers Q-39's "no needless complexity".
- **Licence and cost.**
  - It is free.
  - ODbL attribution is already required and shown for the basemap (D-011).
  - Our reading of ODbL: using the data inside the system does not trigger share-alike, because we publish no derived database. T-19 re-checks this.
- **Why not B or C as data.** B is an image at 1:2,000,000: tracing it would be slow and less accurate than A. C could not be verified, and its title suggests land borders only.
- **The official reference still counts.** It is used where it is strong: checking A.

## Limits (to state in the technical specification)
- **Not official.** OSM is community data, drawn by actual control on the ground. It is not an official delimitation. The visual check against GEOSA reduces this risk but does not certify the line.
- **Mixed sources at low zoom.** The basemap draws borders from Natural Earth at country-wide zoom levels and from OSM when zoomed in, so the far-out line is simplified.
- **Fixed snapshot.** The boundary does not update itself; it changes only when the data is reloaded.
- **Not yet verified.** That the OSM country boundary includes the territorial sea is common OSM practice, but it is verified in T-04 before loading (D-001 open point 6).

## Consequences
- **Open points closed.** D-001 open point 2 (boundary source) and the border part of open point 3 are settled by this record once it is accepted.
- **T-04.**
  - Load the boundary from the OSM extract.
  - Verify the territorial sea.
  - Compare with the GEOSA map.
  - Fill in `kingdom_boundary.source`.
- **T-05.** The task "hide basemap borders and draw the approved boundary" is dropped. Instead, check that the basemap borders match the loaded boundary.
- **T-21.** The demo notes state the source and its limits.
