# TC-87 — The details page with a photo of realistic size is ready within 3 seconds
Criteria: F-14.AC-04, F-14.AC-06 (partial) · Task: T-20 · Kind: Manual (measured by a script, D-039)
Languages / devices: AR + EN · computer

Why partial: the phone is TC-86. The synthetic photos have only 3 KB, so TC-83 does not show this case.

## Steps and expected result
Same system as TC-83. **Ready** has the same meaning, so it includes the painted photo.
1. Upload a JPG of 4000 × 3000 pixels and 3.4 MB to one asset through the edit form (the limit is 5 MB, BR-9).
2. Open the details page of that asset with an empty browser cache, then with the cache kept, without a speed limit and at 10 Mbit/s with 40 ms delay (D-032).
3. Every opening is ready in 3,000 ms or less.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 6689aaf · by Claude · 10 Mbit/s, empty cache: 4.5 s in Arabic (slowest **5.04 s**) and 3.8 s in English (slowest **3.90 s**), 3 openings each. With the cache kept at most 1.03 s. Without a speed limit at most 1.78 s | Fail | [BUG-25](BUG-25-details-page-sends-the-full-photo.md) |
