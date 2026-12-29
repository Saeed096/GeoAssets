# T-15 implementation notes — Delete an asset (soft delete)
Task: [T-15](../04-planning/T-15-delete-asset.md) · Features: F-06, and Delete in F-08.AC-08 · Decisions: D-010, D-012 (no new decision)
Date: 2026-12-29 · Tests: TC-54 to TC-57

## What was built
| Item | Where | Serves |
|---|---|---|
| `POST /assets/{number}/delete`, administrators only | `Features/Assets/DeleteAsset.cs` | F-06.AC-01, AC-04, AC-05, AC-08 |
| Dialog that names the asset number and name | `Features/Assets/_DeleteDialog.cshtml` | F-06.AC-01, AC-09 to AC-11 |
| Delete button on the details page and in each row of the list | `Details.cshtml`, `List.cshtml` | F-06.AC-01; F-08.AC-08 |
| Return to the same filter and page, with a message | `ListPlace.cs`, `List.cshtml(.cs)` | F-06.AC-01 |

Hiding the asset needed no new code: the global filter of T-04 does it in every query (BR-5). TC-55 proves it.

## Choices made inside the decisions
- **The photo file is kept**, as D-012 says, because the record is kept. Its address answers 404.
- **The message holds the number only.** The name is typed text and can be long.
- **One message for a deleted asset and for a number that never existed**, as on the details page (T-11). So the interface does not reveal which numbers were deleted (F-06.AC-06).
- **A change saved at the same moment does not stop the delete.** The row has a version check (data-model answer 4), so the handler reads the row again and deletes it. The administrator already confirmed the delete.
- **A double press shows only "deleted".** Without this, the second request would add "there is no asset with this number".
- **One dialog per row**, as in the category list (T-09). It needs no script of its own.

## New screen states (approved by the user, 2026-12-29)
They had no prototype. Built from NDS components and the patterns approved in T-08 to T-12, and added to `docs/03-design/ui/components.html`:
- the delete button in each row of the list (section "Button"; `assets.html` shows only "show on the map" and "Edit");
- the message "Asset 100248 was deleted." at the top of the list;
- the message "There is no asset with number 100248. It may already have been deleted. The list shown is up to date."

The dialog and the button of the details page follow the approved `asset-delete.html` and `asset-details.html`.

## Not here yet
- The nearby warning must ignore deleted assets (F-06.AC-03): T-13. Its test must include a deleted asset.
- The dashboard counts (part of F-06.AC-02 and AC-07): T-16. Its test must include a deleted asset and an "Out of service" asset.

## Verification (2026-12-29)
- Full test suite: 511 of 511 pass (490 before this task). The new tests were written first. 17 of the first 20 failed before the code; the other three guard rules that already held (an "Out of service" asset stays visible, a guest is sent to sign-in, opening the delete address deletes nothing).
- Browser: TC-57.

## Follow-ups for later tasks (not done here)
- **T-14:** put Edit before Delete in `Details.cshtml`, in the same `nds-section-action`, and in the rows of `List.cshtml`. F-08.AC-08 is then complete. A save of an asset that was deleted meanwhile needs its own message.
- **T-18:** a real phone, real zoom, contrast and a screen reader (F-06.AC-12).
- **No task yet:** a name of 100 letters without a space is cut in the title of the details page (T-11). In the delete dialog it breaks into lines.
