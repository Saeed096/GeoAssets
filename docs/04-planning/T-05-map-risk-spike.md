# T-05 — Map risk test: basemap, Arabic labels, clustering 10,000 points, keyboard
Status: Done (2026-12-28) · Notes: [T-05 implementation](../05-implementation/T-05-map-risk-spike.md) · Tests: TC-15, TC-16, TC-17, TC-18
Features: F-08, F-12, F-14
Decisions: D-005, D-011; D-001 open points 3 and 4
Size: L · Week 2 · Depends on: T-01, T-06

## What
- Build the Kingdom PMTiles extract and serve it from the app (D-011). Use the 2026-12-27 build, the same snapshot as the boundary loaded in T-04 (D-018).
- Load MapLibre GL JS 6 with the RTL text plugin.
- Show the 10,000 synthetic assets with built-in clustering and count labels, plus the three status markers (D-005 Q4).
- Check that the basemap borders match the loaded Kingdom boundary (D-018: same OSM source, no extra border layer).
- Check keyboard pan and zoom with visible focus, and the centre crosshair (D-005 Q2).
- **Measure** on a mid-range phone and a computer:
  - map ready time;
  - points payload size;
  - frame rate when zooming.

## Recommended approach and why
- **Approach.** A time-boxed test (about 3 days) of the riskiest part of the system, done before any map feature is built.
- **Why it suits the business.**
  - The client judges the POC on "accurate display of locations" and on the 3 s / 2 s targets.
  - The map is the one place where an untested assumption could fail. No published MapLibre figure exists (D-011).
  - Finding a problem in week 2 leaves time to switch to the fallbacks:
    - a smaller payload;
    - server-side clustering;
    - vector tiles from PostGIS;
    - Leaflet;
    - a paid MapTiler basemap.

    Finding it in week 6 does not leave that time.
- **Rejected alternative.** Build the map screens directly and measure in F-14 at the end. This is exactly the risk raised in the manager challenge.

## Done when
- [x] A short measurement note (device, browser, connection, numbers) is saved in `docs/05-implementation/`. *[Written](../05-implementation/T-05-map-risk-spike.md).*
- [x] The map with 10,000 points is ready in 3 s or less on the reference phone, or a fallback is chosen and recorded as D-xxx. *1.2 s at the first opening on good Wi-Fi, after the smaller download of [D-031](../decisions/D-031-map-first-opening-on-a-phone.md). On weak Wi-Fi it took 6.2 s; [D-032](../decisions/D-032-connection-for-the-3-second-target.md) names the connection to measure on.*
- [x] Arabic place labels render correctly. The basemap borders match the loaded boundary (D-018), or the difference is reported to the user. *Land: within 6 m. Difference reported: the basemap draws no border at sea.*
- [x] Keyboard pan and zoom work with visible focus (AX-4, AX-5), or the gap is recorded with a workaround.
- [x] D-001 open points 3 and 4 are closed with a decision or a clear next step. *Point 4 is closed: the keyboard works. Point 3 is closed by D-018, D-028 and D-030.*
