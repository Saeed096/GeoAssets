# T-05 implementation notes — Map risk test
Task: [T-05](../04-planning/T-05-map-risk-spike.md) · Features: F-08, F-12, F-14 · Decisions: D-005, D-011, D-018; [D-028](../decisions/D-028-arabic-text-on-the-map.md), [D-029](../decisions/D-029-where-the-basemap-file-is-kept.md), [D-030](../decisions/D-030-names-outside-the-kingdom.md), [D-031](../decisions/D-031-map-first-opening-on-a-phone.md)
Date: 2026-12-28 · Tests: [TC-15](../06-testing/TC-15-map-files-self-hosted.md), [TC-16](../06-testing/TC-16-map-content.md), [TC-17](../06-testing/TC-17-map-keyboard.md), [TC-18](../06-testing/TC-18-map-speed.md)

**Since T-11 (2026-12-29)** the test page `/dev/map-check` and its compose file no longer exist. They are in the git history (46c7360). The real map is on `/assets`: [T-11 notes](T-11-asset-map-and-details.md).

## Result
- **On the computer the map passes:** ready in about 0.5 s, and 2.4 s in a browser that has just started. The target is 3 s.
- **On the phone the map passes on a good connection:** 1.2 s at the first opening, then 0.8 to 1.0 s.
- **On weak Wi-Fi the same phone needed 6.2 to 6.4 s.** The connection decides the result, so [D-032](../decisions/D-032-connection-for-the-3-second-target.md) names the one to measure on.
- Movement on the phone is smooth: 60 frames per second.
- Arabic labels, land borders and the keyboard work.

## What was built
| Item | Where |
|---|---|
| Test page `/dev/map-check` and its data, in Development only | `Features/Dev/MapCheck.cshtml`, `MapCheck.cshtml.cs`, `wwwroot/js/map-check.js`, `wwwroot/css/map-check.css` |
| Basemap style with the names inside the Kingdom only (D-030). T-11 can use it as it is | `wwwroot/js/basemap-style.js`, `wwwroot/js/kingdom-outline.js` |
| MapLibre GL JS 6.23.1, the PMTiles reader, the Protomaps style, fonts and icons (5 MB) | `wwwroot/lib/map/` (sources and licences in its README) |
| Basemap of the Kingdom, 444 MB, not in git (D-029) | `deploy/basemap/` (command in its README) |
| Compose addition that runs the test page in Docker | `deploy/docker-compose.map-check.yml` |

## Speed
**Ready** means that the basemap, its labels and the asset groups are drawn and nothing is still loading, counted from the start of the page request.

**Computer:** Intel i7-13650HX, 24 GB, Intel UHD Graphics, 144 Hz screen, Windows 11, Edge 159, window 1440 × 900. App and browser on the same computer over HTTP, so there is almost no network delay.

| | Arabic | English | Target |
|---|---|---|---|
| First opening after the browser starts | 2.4 s | not measured | 3 s |
| Nothing in the browser cache (4 Arabic, 5 English openings) | 0.42–0.51 s | 0.44–0.51 s | 3 s |
| Opened before (5 openings) | 0.39–0.43 s | 0.40–0.44 s | 3 s |
| Frames per second, zooming and moving | 142–144 | 138–144 | — |
| Longest single frame | 49 ms | 69 ms | — |

An earlier series the same day, before the last changes, was slower (0.9–1.0 s). The cause was not looked for.

| Data | Size |
|---|---|
| 10,000 points | **135 KB** sent, 1,100 KB unpacked |
| Everything, first opening | about 2.0 MB |
| Everything, opened before | 360 KB |

**First phone measurement**, before D-031, on weak Wi-Fi.

**Phone:** Xiaomi Mi 10T Pro (8 cores, 8 GB, Adreno 650), Android, Chrome 159, Arabic, the user's Wi-Fi, over HTTPS with the untrusted test certificate. Measured by the user, 2026-12-28. Chrome rated the connection "3g". English was not measured.

| Opening | Page received | Points received | Map ready | Sent |
|---|---|---|---|---|
| 1 (first) | 2.9 s | 5.2 s | **6.4 s** | 1,639 KB |
| 2 | 0.06 s | 0.8 s | 2.0 s | 975 KB |
| 3 | 0.06 s | 1.4 s | 2.7 s | 1,297 KB |
| 4 | 0.08 s | 2.4 s | **4.6 s** | 1,297 KB |
| 5 | 0.06 s | 1.3 s | 2.5 s | 1,297 KB |
| 6 | 0.06 s | 1.0 s | 2.1 s | 1,297 KB |

| Movement | Frames per second | Longest frame |
|---|---|---|
| Zoom in to Riyadh | 60 | 50 ms |
| Zoom out | 60 | 34 ms |
| Zoom to Jeddah | 60 | 19 ms |
| Move sideways | 60 | 19 ms |

The user also moved the map by hand and did not find it slow.

### After D-031: less to download
The fonts are sent compressed, and names outside the Kingdom are no longer drawn (D-030), so their letters are not fetched. The Arabic names of the seas use the upright font, because the italic one has no Arabic letters. Measured on the same computer, Arabic, 2026-12-28:

| First opening | Before | After |
|---|---|---|
| Fonts sent | 877 KB, 9 files | **64 KB, 2 files** |
| Map ready, nothing in the browser cache | 0.42–0.51 s | 0.45–0.47 s, and 0.9 s right after the browser starts (1.8 s right after the app restarts) |

English sends 99 KB of fonts. Frames per second stay at 138 to 144.

**Second phone measurement** (same phone, Wi-Fi, HTTP, Arabic, 2026-12-28). Only the first of six openings was received; the other five and the frame numbers are missing.

| First opening | Before | After |
|---|---|---|
| Page received | 2.9 s | 0.13 s |
| Library ready | 4.1 s | 3.9 s |
| Points received | 5.2 s | 5.9 s |
| **Map ready** | **6.4 s** | **6.2 s** |
| Sent | 1,639 KB | 1,423 KB |

Over HTTP the browser accepts gzip only, not Brotli, so files are larger than over HTTPS (points 204 KB instead of 135 KB).

**Simulated connection speeds** on the computer, 40 ms delay, phone-sized window, 1,218 KB, two openings each. These are not phone results:

| Speed | Files one after another (now) | Files requested together (trial, not in the code) |
|---|---|---|
| 1.8 Mbit/s | 6.5 s (the other one took 25.7 s, cause not looked for) | 6.2–6.3 s |
| 3 Mbit/s | 4.3–4.4 s | 4.2 s |
| 10 Mbit/s | 2.0–2.1 s | 2.0 s |

- 1.8 Mbit/s gives the phone's result, so the phone's connection probably worked at about that speed.
- The computer that served the page was itself on weak Wi-Fi right after the measurement: 2.4 GHz, 34 % signal. The data crosses that Wi-Fi twice, from the computer to the router and from the router to the phone.
- At that speed 3 s allows roughly 600 KB in total. The map library alone is 336 KB.
- Requesting the files together gains almost nothing.
- F-14.AC-04 gives the 3 s without naming a connection.

**Third phone measurement** (same phone and page, Arabic, HTTP, 2026-12-28), after the network was changed. The computer was on 5 GHz Wi-Fi, 67 % signal, 260 Mbit/s link rate.

| Opening | Page received | Points received | Map ready | Sent |
|---|---|---|---|---|
| 1 (first) | 0.11 s | 0.74 s | **1.18 s** | 1,423 KB |
| 2 | 0.05 s | 0.38 s | 0.80 s | 209 KB |
| 3 | 0.16 s | 0.39 s | 0.79 s | 209 KB |
| 4 | 0.04 s | 0.33 s | 0.76 s | 209 KB |
| 5 | 0.28 s | 0.67 s | 1.01 s | 209 KB |
| 6 | 0.06 s | 0.37 s | 0.76 s | 209 KB |

All four movements ran at 60 frames per second, and the longest frame was 19 ms. Without the certificate warning the browser kept its files: 209 KB sent instead of about 1,300 KB. Most of the 209 KB is the points (204 KB).

**Not covered:** English on the phone, and a cheaper phone. The Mi 10T Pro was a strong phone when it was new. T-20 measures both languages.

### Steps to repeat it on a phone
The computer must be on, with the test copy running (command below). Phone and computer must be on the same Wi-Fi.
1. On the phone, open `https://<computer address>:18443/dev/map-check` in Chrome or Safari, and accept the certificate warning (D-023). The second and third measurements used plain HTTP through a temporary setting that was not kept, because the browser does not keep files from an untrusted certificate. The address is the "IPv4 Address" of the Wi-Fi in `ipconfig`.
2. Wait until the map appears, then press «بدء القياس». Do not touch the screen for about 40 seconds. The page reloads five times and then moves the map.
3. When it says «انتهى القياس», send a screenshot of the results, with the phone's model.
4. Move and zoom the map with your fingers, and say if it feels slow.

To start the test copy, with the basemap in place:

```powershell
$env:HTTP_PORT='18080'; $env:HTTPS_PORT='18443'; docker compose -p geoassets-t05 -f deploy/docker-compose.yml -f deploy/docker-compose.map-check.yml up -d --build
```

On an empty database, also load the synthetic data ([T-06 notes](T-06-synthetic-data.md)) with the same `-p` and `-f` options.

## Checks on the map
| Check | Result |
|---|---|
| Arabic labels | Correct from country level to street names, without a plugin (D-028) |
| Land borders | 113 points along the boundary compared with the basemap's line: median 1 m, largest 6 m |
| **Border at sea** | **The basemap draws no line at the edge of the territorial sea.** All but 2 of the 57 points at sea had no border line in view. A user refused at sea sees no line that explains it |
| Coast towns | Jeddah 1,050 assets, Yanbu 221, Dammam 689, Jazan 278: none in water. Jubail 196: none in the sea, but 6 are in inland industrial basins (assets 1547, 2515, 4853, 5793, 8108, 8230) |
| Keyboard | Arrows move, + and − zoom, in both languages. Shift with an arrow does not turn the map. Tab enters and leaves the map |
| Focus | A black and white ring around the map |
| Crosshair | On the exact centre (within 0.2 pixel). «وضع الموقع في مركز الخريطة» places the point there |
| Phone width (390 px, simulated) | No sideways scrolling |
| **Names outside the Kingdom** | Not shown any more (D-030). Seas keep their names, and the English map says "Arabian Gulf" |

## Choices made inside the decisions
- **One HTTP request for all points**, with number and status only, compressed. Coordinates have six decimals, about 0.1 m.
- **Groups up to zoom 14.** From zoom 15 every asset has its own marker.
- **Turning and tilting are switched off.** They add nothing here and can confuse keyboard users.
- **The markers are the pins of the approved prototypes** (D-007), drawn with NDS colours.

## Deviations from the plan
- No RTL plugin (D-028).
- The label change of D-030 is made here, not in T-11, because it also reduces the download (D-031).

## Follow-ups for later tasks (not done here)
- **T-11:**
  - Move the points and basemap addresses behind sign-in, then remove the test page.
  - Outside the Kingdom the map is grey when zoomed in, because the file holds only the Kingdom. Limit how far the map moves, or choose a softer colour.
  - On a phone, one finger moves the map instead of the page. Check that users can still scroll past it.
  - The English legend text "25 = a group of close assets" is cut off.
  - The basemap's border lines are thin and light grey. Check their contrast (AX-2).
- **T-12:** the message for a refused location at sea must explain itself in words, because the map shows no line there. Drawing one would change D-018.
- **T-18:** the keyboard and focus check on the real screens.
- **T-20:** the final measurements, with HTTPS and a real network.
