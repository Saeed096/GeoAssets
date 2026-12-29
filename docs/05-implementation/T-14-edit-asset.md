# T-14 implementation notes — Edit an asset and update its status
Task: [T-14](../04-planning/T-14-edit-asset.md) · Features: F-05, F-07.AC-02, and Edit in F-08.AC-08 · Decisions: D-005, D-010, D-012, D-034 (no new decision)
Date: 2026-12-29 · Tests: TC-62 to TC-66

## What was built
| Item | Where | Serves |
|---|---|---|
| Page `/assets/{number}/edit`, administrators only | `Features/Assets/Edit.cshtml(.cs)` | F-05.AC-01 to AC-10 |
| One form and one set of rules for registering and editing | `Features/Assets/AssetFormModel.cs`, `_AssetForm.cshtml`; `Create.cshtml(.cs)` now uses them | BR-3, BR-9, BR-12; F-05.AC-02, AC-06 |
| Nearby warning only for a new location or category, without the asset itself | `Edit.cshtml.cs`, `wwwroot/js/asset-form.js` | F-05.AC-07; F-07.AC-02 |
| Photo: keep, replace, remove, and undo a removal before the save | `_AssetForm.cshtml`, `asset-form.js`, `Edit.cshtml.cs` | F-05.AC-05; D-012 |
| Refusal of the second of two saves | `Edit.cshtml.cs` with `Asset.Version` | Data-model answer 4 |
| Edit on the details page, before Delete, and in each row of the list | `Details.cshtml`, `List.cshtml`, `ListPlace.cs` | F-05.AC-01; F-08.AC-08 |

**From the map:** a marker opens the details of its asset (T-11), and Edit is there. The approved screens have no edit action on the map itself.

## Choices made inside the decisions
- **The version is checked first.** The other checks compare with the saved values, so they would be wrong on an old form. The database checks it again during the save.
- **After a conflict the form keeps what was typed and the old version.** Saving again is refused again, so nobody overwrites a colleague by pressing twice. A link opens the current data.
- **The language switch keeps the version and the choice to remove the photo.** The switch opens the page again and puts the typed values back. With a new version, it would hide the change of a colleague.
- **The number comes from the route, and the fields from the form only.** ASP.NET Core otherwise prefers a form field named `number`. The address also holds the filter of the list, with fields of the same names (`status`, `category`).
- **The location is sent with every digit.** Rounding would move the asset a little on each save, and would start the nearby check.
- **Coordinates are compared as numbers, on the server and in the script.** 21.42027 and 21.420270 are one place, so placing the location on the same spot does not warn.
- **The old photo is deleted after the save.** If that fails, the save still counts, and the log has a warning (event 1301) with the file name.
- **A deleted or unknown asset leads to the list with the message of T-15**, also when the page is only opened.
- **The current photo has a list of its own in the page.** NDS shows only the first row in a single-photo field, so the row of the current photo hid the new one. Found in the browser check.

## New screen states (approved by the user, 2026-12-29)
They had no prototype. Built from NDS components and added to `docs/03-design/ui/components.html`:
1. the message "The changes to asset 100248 were saved." on the details page ("Alerts and messages");
2. the title "The changes were not saved. Complete these fields:" over a refused form ("Alerts and messages");
3. the message that another user changed the asset, with the link to the current data ("Alerts and messages");
4. the photo row "Current photo", without a file name, because the original name is not stored (D-012) ("Form fields");
5. after "remove": the line "The current photo will be removed when you save." and the button "Keep the photo" ("Form fields").

The rest follows the approved `asset-edit.html`, `asset-details.html`, `assets.html` and `nearby-warning.html`. The edit button in the rows is as in `assets.html`.

## Verification (2026-12-29)
- Full test suite: 596 of 596 pass (546 before this task). The new tests were written first and failed before the code. The browser script has no automated test; TC-66 checks it by hand.
- Browser: TC-66.

## Follow-ups for later tasks (not done here)
- **T-18:** a real phone, real zoom, contrast and a screen reader (F-05.AC-12, AC-13, AC-15).
- **No task yet:** in some places the map writes the console warning "Image "townhall" could not be loaded". The icon is not in the map sprite (T-11). The map itself works.
