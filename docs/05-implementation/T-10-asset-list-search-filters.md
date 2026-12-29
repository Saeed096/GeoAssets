# T-10 implementation notes — Asset list, search and filters
Task: [T-10](../04-planning/T-10-asset-list-search-filters.md) · Features: F-09 · Decisions: D-006, D-009, D-010, D-020 (no new decision)
Date: 2026-12-29 · Tests: TC-34 to TC-37

## What was built
| Item | Where | Serves |
|---|---|---|
| One filter for the list, the map (T-11) and the dashboard (T-16) | `Shared/Data/AssetFilter.cs` | BR-11, BR-23, BR-24; F-09.AC-02, AC-04, AC-06 to AC-12, AC-21, AC-22 |
| The page `/assets`: search, filters, applied filters, list in pages of 25 | `Features/Assets/List.cshtml`, `_FilterForm.cshtml`, `_DateField.cshtml`, `_StatusTag.cshtml` | F-09.AC-01, AC-03, AC-13 to AC-19 |
| Reading a typed date, and the start of a Saudi day | `Shared/Time/SaudiDate.cs` | BR-13 |

## How later tasks use the filter
`AssetFilter.Read(Request.Query)`, then `Matching(db.Assets)` for counts and map points, or `Ordered(db.Assets)` for a list. `ToQuery()` gives the address back. Do not write a second search (BR-11).

## Choices made inside the decisions (no new D-xxx needed)
- **A text of digits only** finds the asset with that number and also names that hold those digits. The asset with that number comes first. BR-24 rule 3 does not mention this case; the reason is that someone who types a number usually wants that asset.
- **A wrong date is not applied, and the page says so.** The other filters still apply. Showing no result would look as if no asset existed.
- **"Reset" in the menu keeps the search text**, as the NDS filter menu does. "Clear all" removes everything.
- **Applied filters are links**, not buttons as in the prototype, because each one only leads to another address.
- **The count is "Matching assets: 103"**, not "103 assets match", as in T-09: the Arabic word changes with the number.
- **The table has a minimum width of 800 px** (`--min-width`, allowed by D-006), so that names stay readable on a phone. Only the table scrolls sideways there.

## Not on the page yet
Their pages do not exist, and a link to nothing would be an error: the map and the link to an asset's details (T-11), "Register asset" (T-12) and "Edit" (T-14). The heading text does not mention the map for now.

## New screen states (approved by the user, 2026-12-29)
They had no prototype. Built from NDS components and added to `docs/03-design/ui/components.html`:
- the message for a wrong date, above the search and under the field;
- the message for a range that ends before it starts;
- "No assets have been registered yet";
- applied filters as links, with a date range;
- pagination with a menu of hidden pages.

In the filter menu the two dates are under each other, because side by side the menu cuts the year.

## Deviations from the plan
**Without JavaScript the form does not work on the screen.** The server part does: the form is a plain GET form, and the page returns the right result with no script (TC-34, TC-35). But `nds.css` hides form fields until the NDS script has loaded (`html:not([data-nds-loaded]) .nds-form-control`), and the filter menu opens only with the script. This was seen in the browser with scripts blocked. It concerns every form since T-02, sign-in included, so it is not changed here. The user chose to state that JavaScript is required: [D-033](../decisions/D-033-javascript-is-required.md).

## Changes outside the asset folder
The placeholder `Features/Assets/README.md` of T-01 was deleted, as the folder is no longer empty.

## Verification (2026-12-29)
- Full test suite: 387 of 387 pass (309 before this task). The new tests were written first and failed before the code.
- Speed with 10,000 assets: at most 77 ms per search and 303 ms for the first request, limit 2 s (TC-36).
- Browser: TC-37.

## Follow-ups for later tasks (not done here)
- **T-11:** the map points use `AssetFilter`, with a test that compares them with the list (F-09.AC-12). The asset name becomes a link to the details (F-09.AC-05, AC-17).
- **T-12:** the side menu links to `/assets/register`, but `interfaces.md` says `/assets/new`.
- **T-16:** the side menu links to `/dashboard`, but `interfaces.md` says `/`.
- **T-18:** real phone, real zoom, contrast and screen reader (F-09.AC-20).
- **T-20:** the final speed measurement (F-09.AC-15).
