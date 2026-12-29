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
| 2026-12-29 | 1112814 (with the fix, D-040) · by Claude · the served picture is 1600 × 1200, 300 KB. **Laptop on battery power.** Two series of 42 openings: 82 of the 84 were ready in at most 2.36 s; one took **4.78 s** (first series, no speed limit, English) and one **3.19 s** (second series, 10 Mbit/s, English). The photo is not the cause any more, see below. To be repeated on mains power | Fail | [BUG-25](BUG-25-details-page-sends-the-full-photo.md) |

## Why the run on battery power is slow
The same page was opened 12 times with the large photo and 12 times with a synthetic photo of 3 KB, in turn, at 10 Mbit/s with an empty cache, in English:

| Photo | Ready, median | Slowest | Openings over 3 s |
|---|---|---|---|
| 4000 × 3000 at the upload, 300 KB served | 1.77 s | 3.67 s | 1 |
| Synthetic, 3 KB | 1.77 s | 3.91 s | 1 |

- Both pages are equally fast and have the same single slow openings, so these do not come from the photo.
- In the opening of 3.19 s the photo was painted after 1.14 s, and the server had answered after 41 ms. The map was the last to finish.
- On mains power, before the fix, the page with the small photo took at most 1.51 s in the same conditions (T-20 notes). The laptop had gone to sleep and was on battery for these series, with its processor at about 58 % of its nominal speed when checked right after. That this is the cause is likely, not proven.
- In the first series the test browser went to the background four times, where nothing is drawn. Those openings were repeated. The opening of 4.78 s came right after one of them. In the second series it did not happen.
