# T-11 implementation notes — Asset map, details and photos
Task: [T-11](../04-planning/T-11-asset-map-and-details.md) · Features: F-08, and the open parts of F-09 · Decisions: D-005, D-011, D-012, D-029, D-030, D-031 (no new decision)
Date: 2026-12-29 · Tests: TC-38 to TC-43

## What was built
| Item | Where | Serves |
|---|---|---|
| Map points, with the filter of the list | `Features/Assets/MapPoints.cs` | BR-5, BR-11; F-08.AC-02, AC-04; F-09.AC-12 |
| Map on `/assets`: groups with counts, three markers, legend, buttons | `Features/Assets/List.cshtml`, `_MapControls`, `_MapCanvas`, `_MapLegend`, `_MapScripts`; `wwwroot/js/map.js`, `asset-map.js`; `css/assets.css` | F-08.AC-01, AC-03, AC-05, AC-09 to AC-13 |
| Details page `/assets/{number}` with its own small map | `Features/Assets/Details.cshtml`, `js/asset-place.js` | F-08.AC-06, AC-07 |
| Photo and basemap for signed-in users only | `Features/Assets/AssetPhoto.cs`, `Basemap.cs`, `Shared/Photos/PhotoStore.cs` | D-012, D-029 |
| The filter and page carried in every link | `Features/Assets/ListPlace.cs` | F-08.AC-07 |

## The basemap file on the server
The app reads it from the setting `Basemap:File`. In Docker, `deploy/docker-compose.yml` gives the folder `deploy/basemap/` to the app, read-only. The file must be there before the stack starts (command in `deploy/basemap/README.md`). Without it every page opens, and the map shows an error message.

## Points left open by T-05
| Point | Now |
|---|---|
| Grey area outside the Kingdom | Gone. The map draws the coarser picture there (`sparse` source of MapLibre) |
| One finger on a phone moved the map, not the page | One finger scrolls the page; two move the map |
| English legend text was cut | Shorter: "25 = group of assets" |
| Thin, light borders (AX-2) | Darker and wider: contrast at least 4.8, before 1.4 |

## Speed with 10,000 assets
Same computer as T-05 (i7-13650HX, Intel UHD Graphics), Edge, 1440 × 900, app in Docker on the same computer. How "ready" is measured: TC-43. The target is 3 s; the final measurement is T-20.

| | Arabic | English |
|---|---|---|
| Empty browser cache, 5 openings | 0.52–0.91 s | 0.51–0.81 s |
| Opened before, 5 openings | 0.43–1.17 s | 0.42–0.51 s |
| Everything sent, first opening | 1,354 KB | 1,292 KB |
| Everything sent, opened before | 407 KB | 405 KB |

The points are 135 KB of this. An earlier series was thrown away, because the script's browser had gone to the background, where nothing is drawn.

## Choices made inside the decisions (no new D-xxx needed)
- **A click on a marker opens the details page**, not a popup, as the task planned.
- **The map gets every asset of the result**, not only the 25 on the list page.
- **"Show on the map" draws a ring** around the asset, because others can be a few metres away.
- **A deleted asset and a wrong number get the same page**, which does not say which it was.
- **A kept photo is checked with the server at every use**, so it is not shown after sign-out.

## Removed
The test page `/dev/map-check`, its script, style and tests, and `deploy/docker-compose.map-check.yml`. All are in the git history (46c7360).

## New screen states (approved by the user, 2026-12-29)
They had no prototype. Built from NDS components and added to `docs/03-design/ui/components.html`:
- the page "This asset was not found";
- details without notes or a photo;
- the map's title for a filtered result, its longer help, and the line that names the shown asset;
- the message when part of the map does not load;
- the short messages about Ctrl and two fingers;
- the button "Show on the map" in each row;
- the shorter English legend text.

## Not here yet
Edit (T-14) and Delete (T-15) in the details, for administrators (F-08.AC-08). Their pages do not exist, and a link to nothing would be an error.

## Verification (2026-12-29)
- Full test suite: 424 of 424 pass (387 before this task). The new tests were written first and failed before the code. The browser scripts have no automated test; TC-42 checks them by hand.
- Browser: TC-42. Speed: TC-43.

## Follow-ups for later tasks (not done here)
- **T-12:** the crosshair for picking a location is in the old `map-check.js` and `map-check.css` (git 46c7360). `PhotoStore` needs saving. The side menu links to `/assets/register`, but `interfaces.md` says `/assets/new`.
- **T-14, T-15:** add the buttons to `Details.cshtml` and finish F-08.AC-08.
- **T-16:** the side menu links to `/dashboard`, but `interfaces.md` says `/`.
- **T-18:** real phone, real zoom and screen reader (F-08.AC-14).
- **T-20:** the final speed measurement, also on a phone.
- **No task yet:** the browser asks for `/favicon.ico`, which does not exist (404). It was so before this task.
