# BUG-25 — The details page sends the full photo, so it misses 3 seconds at 10 Mbit/s
Status: Fixed in cf7fa6b (2026-12-29), D-040. Stays open until TC-87 is measured again
Task: T-11 (the photo is stored by T-12) · Test case: TC-87 (step 3) · Criteria: F-14.AC-04
Severity: Major (an agreed target is missed). It shows only with a photo of a few MB, on a connection near the limit of D-032, at the first opening.
Found: 2026-12-29, T-20, 6689aaf

## Steps to reproduce
1. Upload a JPG of 4000 × 3000 pixels and 3.4 MB to an asset. Phone cameras make photos of about this size.
2. Open the details page of the asset with an empty browser cache at 10 Mbit/s.

## Expected / Actual
- **Expected:** ready in 3 s or less (F-14.AC-04, D-032).
- **Actual:** 3.8 to 5.0 s. The text is there earlier; the photo comes last. Without a photo the same page takes at most 1.7 s.

**Cause:** `/photos/{number}` sends the stored picture as it is: 4000 × 3000 pixels, 3.3 MB. The page shows it at 540 × 427. At 10 Mbit/s this file alone needs about 2.7 s, and it shares the connection with the map. The server is not the cause: it answers the page in at most 12 ms.

**On a phone it can happen at every opening:** a browser keeps no files from a certificate it does not trust (T-05), and the POC certificate is self-signed.

## Proposed fix
Send a smaller picture. The files are `Shared/Photos/PhotoImage.cs`, `Features/Assets/AssetPhoto.cs` and, for option 2, `Shared/Photos/PhotoStore.cs` and `Details.cshtml`. D-034 says that a photo keeps its size in pixels, so the choice needs a new D-xxx and the user's approval:
1. **Reduce the photo at the upload** to at most 1600 pixels on the long side (recommended for the POC). Small change, less disk space. The original resolution is lost.
2. **Keep the original and store a second, smaller copy** for the page. Nothing is lost, but there are two files to keep in step at replace and remove.

**Chosen by the user (2026-12-29): option 1**, [D-040](../decisions/D-040-photo-size-reduced-at-upload.md). TC-46 step 6 failed before the fix and passes after it.

Photos that are already stored stay large until they are uploaded again or converted once.

**Tried, without changing the product:** the same picture reduced to 1600 × 1200 has 213 KB. With it the page was ready in 1.70 s (slowest of 5: 1.87 s) at 10 Mbit/s, against 3.98 s (slowest 4.20 s) with the full photo in the same series.

## Verification
TC-87, run 2026-12-29 on 1112814: the same photo is now served as 1600 × 1200 and 300 KB instead of 3.3 MB. The page is as fast as with a photo of 3 KB (median 1.77 s for both, 12 openings each at 10 Mbit/s). The bug stays open all the same: 2 of 84 openings took more than 3 s. They happened on battery power, and the page with the small photo has such openings too. It is closed when every opening of a run on mains power is ready in 3 s or less.
