# T-09 implementation notes — Category management
Task: [T-09](../04-planning/T-09-category-management.md) · Features: F-03 · Decisions: D-010, D-020 (no new decision)
Date: 2026-12-29 · Tests: TC-30 to TC-33

## What was built
| Item | Where | Serves |
|---|---|---|
| Category list | `Features/Categories/List.cshtml`, `_List.cshtml` | F-03.AC-01, AC-08 |
| Add and rename, as a dialog over the list, each with its own address | `Create.cshtml`, `Rename.cshtml`, `_FormDialog.cshtml`; the rules are in `CategoryFormModel.cs` | F-03.AC-02 to AC-04 |
| Delete (POST only, behind a dialog) | `DeleteCategory.cs` | F-03.AC-05, AC-06 |
| Name and order of categories in the interface language, for every screen | `Shared/Data/CategoryLanguage.cs` | F-03.AC-07, AC-08; BR-23 rule 10 |

## How BR-7 and BR-8 hold
The handler checks first and gives the message. If another request changes the data between the check and the save, the unique index or the foreign key of T-04 refuses, and the same message is shown. TC-31 tests this with a second transaction that is held open, so the result does not depend on luck.

## Choices made inside the decisions (no new D-xxx needed)
- **The database sorts, with the ICU rules of each language** (`ar-x-icu`, `en-x-icu`). By character codes, "Zebra" would come before "apple" and all of أ before ا. The ICU rule puts آ before the other alef forms, as dictionaries do. BR-23 rule 1 (all alef forms are equal) is about search, not order.
- **A category that is already gone** (another administrator deleted it) leads back to the list with a message, not to a "not found" page. Accounts are never deleted, so T-08 did not need this.
- **Two administrators rename the same category:** the last save wins. The data model has no version column for categories.
- **The caption is "Number of categories: 8"**, not "8 categories" as in the prototype. The Arabic word changes with the number (تصنيفان، تصنيفات، تصنيفاً).

## Changes outside the category folder
- `_Alert.cshtml` moved from `Features/Users/` to `Features/`, because two features use it now. Its content is the same.
- `js/open-dialog.js` can lead to another address when the dialog closes. The reset-password dialog of T-08 does not use this.
- `category-form.html`: the form is now inside the scrolling part of the dialog, as in the NDS markup. It looks the same. With the old markup the fields could not scroll on their own, so the buttons would leave the dialog at 200 % zoom (AX-7).
- Test infrastructure: idle test connections close after 2 seconds. With the new tests the full suite passed the limit of 100 connections of the PostgreSQL container, and unrelated tests failed with "too many clients already".

## New screen states (approved by the user, 2026-12-29)
They had no prototype. Built from NDS components and the patterns approved in T-08, and added to `docs/03-design/ui/components.html`.
- the delete confirmation dialog;
- the empty list;
- the message "Category not found".

## Deviations from the plan
None.

## Verification (2026-12-29)
- Full test suite: 309 of 309 pass (270 before this task). The new tests were written first and failed before the code. One expected order in them was wrong (آ) and was corrected.
- Browser: TC-33.

## Follow-ups for later tasks (not done here)
- **T-10, T-11, T-12, T-14, T-16:** use `InLanguageOrder()` and `Name()` wherever categories are shown. F-03.AC-07 and AC-08 stay partial until then.
- **T-12, T-14:** the opposite case, a category deleted while an asset is being saved in it, needs its own message there (`fk_assets_category`).
- **T-18:** real phone, real zoom, contrast and screen reader (F-03.AC-13).
