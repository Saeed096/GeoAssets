# T-13 implementation notes — Nearby-asset warning (10 m)
Task: [T-13](../04-planning/T-13-nearby-asset-warning.md) · Features: F-07, F-04.AC-15 · Decisions: D-005, D-008, D-010, D-033 (no new decision)
Date: 2026-12-29 · Tests: TC-50 to TC-52

## What was built
| Item | Where | Serves |
|---|---|---|
| One query for the live check, the save and the edit page: same category, active, 10 m included, an asset can be left out; distance from the database | `Features/Assets/NearbyAssets.cs` | BR-4, BR-5; F-07.AC-02 to AC-05, AC-07 |
| `nearby` in the live check, with `categoryId` and `assetNumber` in the request | `Features/Assets/CheckLocation.cs` | F-07.AC-05 |
| The save warns before it saves; "Save anyway" answers this warning only | `Features/Assets/Create.cshtml(.cs)` | F-07.AC-01, AC-06; F-04.AC-15 |
| Dialog and list, shared by the live warning, the save and later the edit page | `_NearbyDialog.cshtml`, `_NearbyTable.cshtml`, `_NearbyRow.cshtml` | F-07.AC-05, AC-08 to AC-12 |
| Live warning, and the check before the form is sent | `wwwroot/js/asset-form.js`; one rule in `css/assets.css` | F-07.AC-01, AC-06, AC-09, AC-12 |

## Choices made inside the decisions
- **The page asks before it sends the form.** Pressing "Save asset" repeats the live check and opens the dialog over the form, as in the approved prototype. The page is never left, so the photo stays, and "Save anyway" sends everything once.
- **The server still decides** (architecture §3). If the live check cannot answer, or a colleague saves a nearby asset at that moment, the server shows the form again with the same dialog. A browser cannot refill a file field, so in this rare case the photo must be chosen again. The dialog and the field both say so. Keeping the photo on the server between the two requests would avoid this, but needs temporary files and their cleanup.
- **The search uses 10.001 m.** Without the extra millimetre, floating-point rounding leaves out some assets at exactly 10 m; TC-50 failed without it. T-06 predicted this.
- **A mistake in the form comes before the warning.** The warning is shown when everything else can be saved.
- **Distances have at most one decimal**, so 9.9 m does not look like 10 m.
- **The title gives the count after a colon** ("… within 10 m: 2"), so it is correct in Arabic for every number.
- **The focus ring in the dialog is set by our script.** NDS moves the focus to the button but draws no ring.

## New screen states (approved by the user, 2026-12-29)
Built from NDS components and added to `docs/03-design/ui/components.html`:
- the live warning under the map, with the list ("Alerts and messages");
- the dialog title with the count after a colon, which differs from the prototype's "2 similar assets" ("Dialogs");
- the line in the dialog about the lost photo ("Dialogs").

## Changed tests of T-12
- TC-45 expects `nearby` in the answer of the live check.
- One test in TC-44 and one in TC-47 save several assets at one place. They now send "Save anyway" (`RegisterForm.Anyway()`).

## Not here yet
- The warning on the edit page (F-07.AC-02): T-14.

## Verification (2026-12-29)
- Full test suite: 514 of 514 pass (490 before this task). The new tests of the new behaviour failed before the code. The browser script has no automated test; TC-52 checks it by hand. After the last change, one line in `asset-form.js`, the parts Features.Assets and Shared ran again and passed.
- Browser: TC-52.

## Follow-ups for later tasks (not done here)
- **T-14:** use `_NearbyDialog` and `db.NearbyAsync(…, except: number)`; send `assetNumber` in `ask` of `asset-form.js`; run the check only when the location or the category changed.
- **T-18:** a real phone, real zoom and a screen reader (F-07.AC-12). Also look for the focus ring in the other dialogs (users, categories, delete), because the same NDS script opens them; this was not checked here.
