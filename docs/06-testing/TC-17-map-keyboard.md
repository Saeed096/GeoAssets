# TC-17 — The map works with the keyboard, with visible focus
Criteria: F-08.AC-11 (partial), F-08.AC-12 (partial), F-12.AC-06 (partial), F-12.AC-07 (partial) · Task: T-05 · Kind: Manual
Languages / devices: AR + EN · computer

**Closed on 2026-12-29:** T-11 removed the test page `/dev/map-check`. The real map is checked by TC-42. The results below stay as the record of T-05.

Why partial: opening an asset from the linked list comes with T-10 and T-11, and T-18 checks every screen.

## Steps and expected result
On `/dev/map-check`, keyboard only.
1. Tab goes through zoom in, zoom out, whole Kingdom, the map, the credit and the buttons below, and then leaves the page. Nothing holds the focus.
2. On the map, a ring is clearly visible around it.
3. The arrows move the map in their own direction. + and − zoom one level.
4. Shift with an arrow does not turn or tilt the map.
5. The crosshair is at the centre. Enter on «وضع الموقع في مركز الخريطة» places the point there and shows its position.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 7486d3b + T-05 working tree · steps 1–5 in Arabic and English, Edge 159, key presses sent by a script. The ring was checked in a picture in Arabic | Pass | — |
| — | Still to do by a person with a real keyboard, and with a screen reader. Planned in T-18 | — | — |
