# TC-40 — The asset photo is for signed-in users only
Criteria: F-08.AC-06 (partial), F-13.AC-02 (partial) · Task: T-11 · Kind: Automated (`AssetPhotoTests`, trait `TC=TC-40`)
Languages / devices: not language- or device-dependent

Why partial: this is the photo only. The other fields are in TC-39, and the other addresses in TC-20, TC-28 and TC-32.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-40"`; Docker must be running).
1. A signed-in user gets the photo with its own type (D-012).
2. A photo kept by the browser is checked with the server at every use, so it is not shown after sign-out.
3. A guest gets no photo.
4. No photo, a missing file, a file name that leaves the photo folder, and a deleted asset all answer 404.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 46c7360 + T-11 working tree · all steps | Pass | — |
