# D-001 — Tech stack (whole stack)
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Related: F-01..F-14; D-003, D-004, D-005, D-006, D-007; layer records D-008 (backend), D-009 (frontend), D-010 (database), D-011 (maps); summary [docs/03-design/tech-stack.md](../03-design/tech-stack.md)

## Context
CLAUDE.md reserves D-001 for the tech stack. The user asked for one decision per layer (backend, frontend, database, maps), each with the reasons it beats the alternatives. The user chose (STEP 0, 2026-12-13) to keep D-001 as the whole-stack record and give each layer its own ID, D-008 to D-011, so that every earlier reference to "D-001" (CLAUDE.md, D-003, D-005, D-007, `docs/03-design/README.md`) stays correct.

Inputs fixed in STEP 0 (user, 2026-12-13). Item 2 was answered by the user; the rest are the defaults the user accepted:
1. One developer (the user), equally strong in .NET and Java; another language is acceptable if it is clearly better.
2. Paid licences are allowed.
3. The POC runs in Docker on one Linux machine. Nothing may block later hosting inside the Kingdom.
4. An external basemap service is allowed for the POC.
5. No known client platform constraint.
6. About 6–8 weeks of build time.
7. No preference between server-rendered pages and a single-page app.

Business inputs: 50 accounts, 10,000 assets, pages ≤ 3 s, search ≤ 2 s (F-14); point assets only (A-12); whole Kingdom (BR-3); one organization per copy (A-28); browser only (A-24); standard public street map is enough (A-18); no real data or production hosting now (Q-08).

## Criteria (approved by the user in STEP 1)
| # | Criterion | Weight |
|---|---|---|
| C1 | Fit to features and spatial needs (inside-Kingdom check, 10 m distance, clustering 10,000 points, shared list and map filters) | 20 |
| C2 | Team skills and speed of delivery | 15 |
| C3 | Arabic, RTL and language switching | 10 |
| C4 | Fit with DGA / NDS (D-003, D-004) | 10 |
| C5 | Maturity and long-term maintenance | 10 |
| C6 | Accessibility AX-1..AX-7 | 8 |
| C7 | Licensing and cost, including later hosting inside the Kingdom | 8 |
| C8 | Security (F-01, F-13) | 7 |
| C9 | Ease of deployment | 6 |
| C10 | Right size for a POC | 6 |

Scores are 1–5. A criterion that does not apply to a layer is left out, and the weights are rescaled. The numbers support the reasoning; they do not replace it.

## Options considered
Each layer record lists its options and comparison. In short:

| Layer | Options | Record |
|---|---|---|
| Backend | ASP.NET Core 10 · Spring Boot 4 · Django + GeoDjango | D-008 |
| Frontend | Server-rendered pages + NDS-vanilla · React · Angular · Blazor | D-009 |
| Database | PostgreSQL + PostGIS · SQL Server · SQLite + SpatiaLite | D-010 |
| Maps | MapLibre GL JS · Leaflet · OpenLayers · ArcGIS Maps SDK; basemap Protomaps (self-hosted) · MapTiler · Esri · Google | D-011 |

## Decision
The GeoAssets POC stack:
- **Backend:** ASP.NET Core 10 (LTS).
- **Frontend:** server-rendered Razor Pages that use NDS-vanilla CSS and JS as they are, plus one JavaScript module for the map page.
- **Database:** PostgreSQL 18 with PostGIS.
- **Maps:** MapLibre GL JS 6, with a self-hosted Protomaps (PMTiles) basemap of the Kingdom.
- **Deployment:** two Docker containers, the app and PostGIS.

## Rationale
- Each layer wins on its own criteria (see D-008 to D-011).
- The layers also fit together:
  - **One language and one app.** Razor Pages renders the NDS markup already proven in the prototypes.
  - **Spatial queries stay in the database.** EF Core + Npgsql + NetTopologySuite translate distance queries to PostGIS `ST_DWithin` on `geography`, in metres ([Npgsql NTS docs](https://www.npgsql.org/efcore/mapping/nts.html), checked 2026-12-13).
  - **Same filters for list and map.** One set of search and filter parameters returns both a paged HTML list and a GeoJSON point set for the map (BR-11).
  - **No outside services.** The basemap is a static file served by the app, so the system calls no external service and can move inside the Kingdom as is.
- **How the layers connect.** No compatibility check found anything that blocks the stack. Three gaps remain (open points 1–3).

## Consequences
- **What it enables.** Phase 04 can plan tasks against one known stack. The D-005 placeholder can be replaced by a real map.
- **What we give up.**
  - A Java-standard client would need the backend rewritten.
  - The UI is less "app-like" than a single-page app.
  - The basemap needs a periodic rebuild from OpenStreetMap.
- **Revisit D-001 (by a new record) if:**
  - the client names a mandatory platform (for example Java/Oracle or Esri);
  - real data must stay on a specific in-Kingdom provider that cannot run these containers;
  - growth needs multi-organization (FP-12) or linear and area assets (FP-08) earlier than expected.

## Open points (kept for future discussion and decisions)
The user asked to keep these gaps open. Each one is decided later in its own D-xxx record, in a phase 04 task, or by a client answer. They are not decided here.

| # | Gap | Why it matters | Default until decided | Decide in / by |
|---|---|---|---|---|
| 1 | **NDS JS bundles.** `design-system/` holds the `_js/` sources only. Upstream builds `nds-main.min.js` and its other bundles with a Ruby plugin (`js_processor.rb`) that was not copied. | The real pages need NDS behaviour (modals, filters, tables, language switch). | Load the needed `_js/` files in order, with `nds-core.js` first. | New D-xxx, before the first UI task in phase 04 |
| 2 | **Kingdom boundary source** for BR-3 (`ST_Covers`). | Border lines are sensitive for a government client, and licences differ. GEOSA open data forbids political use, and its licence name is unclear ([GEOSA](https://geosa.gov.sa/en/About/Pages/Open_data.aspx)). The HDX data is derived from GADM, whose licence is restrictive ([HDX](https://data.humdata.org/m/dataset/cod-ab-sau)). | GEOSA open data, if a national boundary is available. Maritime areas are excluded until the client decides. | Client question, then a new D-xxx |
| 3 | **Basemap Arabic labels and border depiction** in the OpenStreetMap-based tiles. | Arabic labels need the MapLibre RTL plugin ([MapLibre example](https://maplibre.org/maplibre-gl-js/docs/examples/add-support-for-right-to-left-scripts/)). OpenStreetMap border lines may not match the official view. | Protomaps tiles. Fall back to a paid MapTiler plan if the labels fail review. | Check in the first map task. A new D-xxx if the provider changes |
| 4 | **MapLibre keyboard pan and zoom, and focus**, against the D-005 list. | AX-4 and AX-5 on the map. Not verified from the documentation (assumption). | Use the library's keyboard handler and NDS buttons outside the map canvas. | First map task, tested in phase 06 |
| 5 | **Hosting target and in-Kingdom region.** | Needed only before real operation (go-live considerations, items 3–4). In-Kingdom regions exist or are announced: Google Dammam, Oracle Jeddah and Riyadh, Azure Saudi East (11/2026), AWS (target 12/2026, unconfirmed). | Docker on one Linux machine. | At go-live planning |
| 6 | **Facts not verified from primary sources:** SQL Server Express limits; `STDistance` units; GeoDjango features; Blazor and NDS DOM conflicts. | They matter only if D-008 or D-010 is revisited. | — | Re-check if those records are revisited |
