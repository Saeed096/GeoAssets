# BUG-15 — The filter panel is announced as a menu, but it holds a form
Status: Fixed
Task: T-10 · Test case: TC-74 (step 2) · Criteria: F-12.AC-08 (AX-6)
Severity: Minor (axe-core: critical, `aria-required-children`, WCAG 1.3.1)
Found: 2026-12-29, cf2df09, axe-core 4.14.1

## Steps to reproduce
1. Open `/assets` and press "Filter", in Arabic or English.
2. Read `#asset-filter-menu` in the accessibility tree, or run axe-core.

## Expected / Actual
- **Expected:** the panel is announced as a group or a form named "Filter", with its checkboxes and dates.
- **Actual:** it has `role="menu"`. A menu may hold menu items only, and this one holds checkboxes, text fields and buttons. Screen readers can switch to their menu mode there and read the fields wrongly or skip them. What a real screen reader does was not tested.

With the keyboard alone everything works (TC-72, step 3).

## Proposed fix
NDS sets `role="menu"` only when the element has no role of its own (`nds-dropmenu.js`, `_setDefault`). Give `#asset-filter-menu` in `Features/Assets/_FilterForm.cshtml` a `role="group"` and an `aria-label` with the text of the button. Check afterwards that the arrow keys, Escape and Tab still work as in TC-37.

## Fix
`Features/Assets/_FilterForm.cshtml` and the prototypes `assets.html`, `assets-empty.html`: the panel is a group named "Filter".

## Verification
2026-12-29, in Edge: axe-core finds nothing on the open filter in Arabic and English. Enter, Tab, the arrows and Escape work as before (Arabic). Automated: `TC74_The_filter_is_a_named_group_and_the_users_table_shares_no_name`.
