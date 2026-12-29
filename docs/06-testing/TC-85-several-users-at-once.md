# TC-85 — The targets hold with several users at once (C-1, C-2, C-3)
Criteria: F-14.AC-04 (partial), F-14.AC-05 (partial), F-14.AC-08 · Task: T-20 · Kind: Manual (measured by a script, D-039)
Languages / devices: AR + EN · computer

Why partial: the pages and searches one by one are TC-83 and TC-84. The scenarios and their reasons are in the [planning README](../04-planning/README.md#concurrency-test-scenarios-f-14).

## Steps and expected result
Same system as TC-83. Every user has an own account. Two users are real browsers with an empty cache at each opening. The others are a script that sends the requests of the page, the map points and parts of the basemap, with pauses as a person makes.
1. **C-1:** for 40 seconds, 10 viewers open the map and filter, while 2 administrators register assets, each with a photo of 3.4 MB. Pages take 3 s or less, filters 2 s or less.
2. **C-2:** 25 users sign in, then open the dashboard and the list, spread over one minute. Pages take 3 s or less.
3. **C-2, harder:** the same 25 users within one second. For information; it is not part of the agreed scenario.
4. **C-3:** two administrators open the same asset and save different names at the same moment, 10 times on 10 assets. Each time exactly one save works, the other gets the message that someone else changed the asset, and the asset holds the values of the save that worked.
5. No request fails.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 6689aaf · by Claude · **C-1:** 28 assets registered. In the real browsers the map and list were ready in at most 1.18 s, and a filtered result (opened by its address) in at most 0.98 s. **C-2:** dashboard at most 0.31 s, map and list at most 1.86 s, sign-in at most 0.24 s. **C-3:** 10 of 10 rounds right. No failed request and no error in the log | Pass | — |

## Observed, not a failure
- **25 users within one second** (step 3): pages stay fast (map and list at most 1.57 s), but the last of the 23 script users waited 2.9 s for the sign-in. The app checks passwords one after the other on purpose, so that simultaneous guesses are counted (T-07).
