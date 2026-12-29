# D-040 — An uploaded photo is reduced to 1600 pixels
Status: Accepted (the user chose option A, 2026-12-29)
Date: 2026-12-29
Related: D-012, D-032, D-034; F-04, F-05, F-08, F-14; F-14.AC-04; T-12, T-14, T-20; BUG-25

This record changes one line of D-034: a photo no longer keeps its size in pixels. The rest of D-034 stands.

## Context
The details page must be ready in 3 seconds on a connection of 10 Mbit/s (F-14.AC-04, D-032). With a photo of 4000 × 3000 pixels and 3.4 MB it needs up to 5.04 s, because the page sends the full file and shows it at 540 × 427 (BUG-25). Phone cameras make photos of about this size.

## Options considered
### Option A — Reduce the photo at the upload to at most 1600 pixels on the long side
- Pros:
  - A small change in the one class that already writes every photo again.
  - One file per asset, as today, and less disk space.
  - Tried in T-20: a photo of 213 KB, and the page ready in 1.87 s at most.
- Cons: the original resolution is lost. Small details in a photo, such as a distant sign, may not be readable any more.
### Option B — Keep the original and store a second, smaller copy for the page
- Pros: nothing is lost, and the original could be offered as a download later.
- Cons: two files to keep in step when a photo is saved, replaced or removed, more disk space, and a column or a naming rule for the second file.
### Option C — Keep the full photo and accept the slower page
- Pros: no change.
- Cons: an agreed target is missed for ordinary phone photos.

## Decision
Option A. A photo whose long side is over 1600 pixels is made smaller, with the same proportions, before it is stored. Smaller photos are never enlarged.

## Rationale
- It meets the target with the least code.
- 1600 pixels is about three times the width at which the page shows the photo, so it stays sharp on dense screens.
- No requirement asks for the original photo, so option B would add work for something nobody asked for.

## Consequences
- The limits for the user do not change: JPG or PNG, up to 5 MB (BR-9), up to 50 megapixels (D-034).
- Photos stored before this change keep their size until they are uploaded again. The synthetic photos have 3 KB, so nothing has to be converted.
- **Revisit if:** the client needs the original photo, for example as evidence.
