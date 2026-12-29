# TC-63 — Keeping, replacing and removing the photo
Criteria: F-05.AC-05, F-05.AC-02 (partial) · Task: T-14 · Kind: Automated (`EditPhotoTests`, trait `TC=TC-63`)
Languages / devices: AR

Why partial: the photo only; the other fields are in TC-62.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-63"`; Docker must be running).
1. A save without a new photo keeps the photo and its file.
2. A new photo gets a new file, and the old file is gone. A browser that kept the old photo and asks again gets the new one, not "not modified".
3. A removed photo is gone from the asset and from the disk, and its address answers 404.
4. An asset without a photo can get one.
5. A save that is refused (wrong name, wrong or damaged file, old version, deleted category) or fails (database error) keeps the old file and leaves no new one. The choice to remove the photo stays in the form.
6. An old file that cannot be deleted after a good save does not give an error page. This step proves it on Windows only: Linux deletes open files.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 0ae2934 + T-14 working tree · all steps, on Windows | Pass | — |
