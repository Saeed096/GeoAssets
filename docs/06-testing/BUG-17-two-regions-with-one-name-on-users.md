# BUG-17 — Two regions of the users page have the same name
Status: Fixed
Task: T-08 · Test case: TC-74 (step 2) · Criteria: F-12.AC-08 (AX-6)
Severity: Minor (axe-core: moderate, `landmark-unique`, a best practice and not a WCAG rule)
Found: 2026-12-29, cf2df09, axe-core 4.14.1

## Steps to reproduce
1. Open `/users` at a width where the table scrolls sideways inside its box, for example 375 × 812.
2. List the regions of the page with a screen reader, or run axe-core.

## Expected / Actual
- **Expected:** each region has its own name.
- **Actual:** the section and the scrolling table inside it are both called "User accounts", because the heading and the caption of the table have the same text (`Users.Accounts`). The user hears the name twice.

## Proposed fix
Give the caption in `Features/Users/List.cshtml` a text of its own, for example "List of accounts, 25 per page", in both languages. It can also be accepted as it is.

## Fix
`Features/Users/List.cshtml`: the section around the table has no region name any more. Its heading stays, and the table keeps the name. No text changed.

## Verification
2026-12-29: the same automated test as BUG-15, and the scan of TC-74.
