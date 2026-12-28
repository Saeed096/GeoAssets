# D-031 — Making the map open within 3 seconds on a phone
Status: Accepted (approved by the user, 2026-12-28)
Date: 2026-12-28
Related: D-011, D-029, D-030; F-08, F-14; T-05, T-11, T-20

## Context
The target is 3 s (F-14.AC-04). On the user's phone (Xiaomi Mi 10T Pro, Wi-Fi, Arabic) T-05 measured:

| Opening | 1 (first) | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|
| Map ready, seconds | **6.4** | 2.0 | 2.7 | **4.6** | 2.5 | 2.1 |
| Of that, waiting for the page itself | 2.9 | 0.1 | 0.1 | 0.1 | 0.1 | 0.1 |

Two of six are over the target. Movement is smooth: 60 frames per second, and the user finds it fast.

**Where the time goes, as far as it is known:**
- **Not the server.** It answers in about 0.2 s, even just after a restart.
- **Mostly downloads.** The first opening sent 1.6 MB, and four of the five later ones sent 1.3 MB again. The computer needs 0.36 MB when it reopens the page. The likely reason is the untrusted test certificate, because browsers avoid storing files from such a site. This was not proved.
- **The points are a small part:** 135 KB of 1.6 MB.
- **The fonts are the largest avoidable part:** 877 KB, sent without compression. About 460 KB of that is for letters of neighbouring countries and second-language lines.
- The 2.9 s wait for the page in the first opening is connection time. Its cause is not known.

## Options considered
### Option A — Keep the design and send less
Compress the font files, and drop the letters that D-030 makes unnecessary. By calculation the fonts fall from 877 KB to about 240 KB. Then measure again on the same phone, without the certificate problem.
- Pros: about a third less to download at the first opening. A small change that every user gains from. No new software.
- Cons: the gain in seconds is not known until it is measured. It cannot repair a slow connection.
### Option B — Group the assets on the server
- Pros: far fewer points to send. Helps if assets grow well past 10,000.
- Cons: saves at most 135 KB. A new request at every zoom, which can make movement slower. More code.
### Option C — Vector tiles from PostGIS
- Pros: the best answer for very large numbers of assets.
- Cons: the same small saving now, the most code, and every filter must also work in the tiles.
### Option D — Leaflet instead of MapLibre
- Pros: a smaller library.
- Cons: rebuilds what already works. Our basemap needs another drawing plugin, or ready-made pictures. Smoothness with 10,000 points would have to be tested again.
### Option E — A paid MapTiler basemap
- Pros: nothing to host.
- Cons: a cost and an outside service, and the phone still downloads a map.
### Option F — Accept the result as it is
- Pros: no work.
- Cons: the target is missed on the first screen the client opens.

## Decision
Option A, then a second measurement on the same phone. If the map is still over 3 s, Option B is considered with the new numbers.

## Rationale
The downloads are the problem, and the points are only 8 % of them. Options B and C work on that 8 %. Option A works on the largest avoidable part, for the least effort.

## Consequences
- The change is made in T-05, on the test page, before T-11 builds on it. It includes the label change of D-030, if that is approved.
- T-05 stays open until the second measurement.
- T-21 needs a certificate the demo devices trust. Otherwise the browser may download everything at each visit.
- The Mi 10T Pro was a strong phone when it was new. A cheaper phone may be slower, so T-20 should measure one if possible.
