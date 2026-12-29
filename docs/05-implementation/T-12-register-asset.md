# T-12 implementation notes — Register an asset
Task: [T-12](../04-planning/T-12-register-asset.md) · Features: F-04 · Decisions: D-005, D-010, D-012, D-018, [D-034](../decisions/D-034-photo-re-encoding-library.md) (new)
Date: 2026-12-29 · Tests: TC-44 to TC-49

## What was built
| Item | Where | Serves |
|---|---|---|
| Page `/assets/new` with every check on save | `Features/Assets/Create.cshtml(.cs)`, `_FieldError.cshtml` | BR-12; F-04.AC-01 to AC-05, AC-07, AC-11 to AC-13, AC-21 |
| Inside-the-Kingdom check in the database, used by the save and the live check | `Features/Assets/AssetLocation.cs`, `CheckLocation.cs` | BR-3; F-04.AC-09, AC-10 |
| Photo: type by content, size, written again, saved, removed after a failed save | `Shared/Photos/PhotoImage.cs`, `PhotoStore.cs` | BR-9; D-012, D-034; F-04.AC-06 |
| Picking and moving the location, live check, photo, messages | `wwwroot/js/asset-form.js`; crosshair in `_MapCanvas` and `css/assets.css`; neutral pin in `js/map.js` | D-005 Q2; F-04.AC-08, AC-17 to AC-20, AC-22 |
| Button on the asset list and link in the side menu, for administrators | `Features/Assets/List.cshtml`, `_SideMenu.cshtml` | F-04.AC-16 |
| Message with the number and the date, once | `Features/Assets/Details.cshtml` | F-04.AC-12, AC-13 |

## Choices made inside the decisions
- **The live check answers `insideKingdom` only.** `interfaces.md` also lists `nearby`. An empty list would say "nothing is near", which nobody checked. T-13 adds it.
- **The photo is written before the row and deleted when the row is not saved.** The other order could leave an asset that points to no file.
- **A new line in the notes counts as one character**, as in the browser, although the browser sends two.
- **A refused photo stops the save.** Otherwise the asset would be saved without it, and nobody would notice.
- **A refused save or a language switch loses the photo.** No browser lets a page fill a file field again. The page says so.
- **The language switch keeps hidden fields marked `data-keep-on-switch="on"`** (`js/language-switch.js`): the category and the location.

## New screen states (approved by the user, 2026-12-29)
They had no prototype. Built from NDS components and added to `docs/03-design/ui/components.html`, "Register asset (T-12)":
- messages: the category no longer exists; pick the location; move the location inside the Kingdom; the photo cannot be opened; choose the photo again;
- the line for a system without categories, with a link;
- the location lines "outside the Kingdom" and "could not be checked now";
- the grey marker with a dot, before a status is chosen.

## Not here yet
- The 10 m warning before saving (F-04.AC-15): T-13.
- The dashboard counts (part of F-04.AC-14): T-16.

## Verification (2026-12-29)
- Full test suite: 490 of 490 pass (424 before this task). The new tests were written first and failed before the code. The browser script has no automated test; TC-49 checks it by hand.
- Browser: TC-49.

## Follow-ups for later tasks (not done here)
- **T-13:** add `nearby` to `CheckLocation.cs` and send the category with the request.
- **T-14:** the form, the script and `AssetLocation` can be shared with the edit page. The edit page also has to delete a replaced photo.
- **T-18:** a real phone, real zoom and a screen reader (F-04.AC-17, AC-23).
- **T-19:** check the two SkiaSharp packages with the others (D-034).
- **No task yet:** the details page crops a wide photo to the height of the data beside it (T-11).
