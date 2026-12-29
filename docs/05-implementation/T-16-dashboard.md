# T-16 implementation notes — Dashboard (three counts)
Task: [T-16](../04-planning/T-16-dashboard.md) · Features: F-10 · Decisions: D-010 (no new decision)
Date: 2026-12-29 · Tests: TC-58 to TC-61

## What was built
| Item | Where | Serves |
|---|---|---|
| The page `/`: total, count per status, count per category | `Features/Dashboard/Index.cshtml(.cs)` | BR-5, BR-6, BR-10; F-10.AC-01 to AC-06, AC-08, AC-09 |
| "Dashboard" in the side menu leads to `/`, as `interfaces.md` says | `Shared/Layout/_SideMenu.cshtml` | F-10.AC-10 |

The placeholder home page of T-02, its texts (`Home.*`) and the placeholder `Features/Dashboard/README.md` are deleted.

## Choices made inside the decisions
- **No chart.** The approved prototype shows cards and a table, so each number already has its text (AX-3).
- **The counts do not go through `AssetFilter`.** The list without a filter is every asset that is not deleted, and the query filter of the database context gives the same. TC-59 compares both pages.

## Deviations from the plan
**One `GROUP BY` query instead of three.** The database counts the active assets per category and status together, at most three rows per category. The page adds these rows up for the total, the statuses and the categories. With three queries, a save between two of them could show a total that differs from its parts. Nothing is cached or stored, as planned.

## New screen state (approved by the user, 2026-12-29)
It had no prototype. Built from NDS components and added to `docs/03-design/ui/components.html`:
- the dashboard without categories: "No categories yet." in the table, and the total row stays with 0. It has no "add" advice, because viewers see it too.

## Changed tests of earlier tasks
- **TC-03:** the menu address is `/`, and the title of `/` is "Dashboard".
- **TC-07:** the title of `/` is "Dashboard". What it proves is the same.

## Verification (2026-12-29)
- Full test suite: 501 of 501 pass (490 before this task). The new tests were written first and failed before the code.
- Speed with 10,000 assets: 66 ms for the first opening, then at most 16 ms (TC-60). In the browser at most 146 ms (TC-61). The limit is 3 s.
- Browser: TC-61.

## Follow-ups for later tasks (not done here)
- **T-14, T-15:** after an edit or a delete through the page, the dashboard shows the new counts (F-10.AC-06). TC-59 proves it with changes in the database.
- **T-18:** a real phone, real zoom, contrast and a screen reader (F-10.AC-11).
- **T-20:** the final speed measurement (F-10.AC-07).
- **No task yet:** the app has no `favicon.ico`, so the browser console shows a 404 on every page.
