# TC-46 — The photo of a new asset
Criteria: F-04.AC-06 · Task: T-12 · Kind: Automated (`RegisterPhotoTests`, trait `TC=TC-46`)
Languages / devices: AR + EN

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-46"`; Docker must be running).
1. A JPG and a PNG are saved under a random name and shown with the asset. The type comes from the content, not from the file name.
2. Only the picture is stored: hidden content and EXIF data (such as the place) are gone (D-012). A phone photo stands upright. A transparent PNG stays transparent.
3. Exactly 5 MB is accepted. One byte more, a PDF or GIF with a photo's name, and an empty file are refused. The message in both languages states the allowed types and size.
4. A damaged file, a cut-off file and a picture of 60 megapixels are refused with a message (D-034).
5. When the form is refused, the category is deleted or the database fails, no photo file is left behind.
6. A photo with a long side over 1600 pixels is stored with 1600 and the same proportions, also when it is turned. A smaller one keeps its size (D-040, BUG-25).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | a02c3b2 + T-12 working tree · all steps | Pass | — |
| 2026-12-29 | cf7fa6b · all steps (20 of 20). Without the fix step 6 failed in 4 of its 5 cases, as expected | Pass | [BUG-25](BUG-25-details-page-sends-the-full-photo.md) |
