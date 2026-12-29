# BUG-23 — A method without an action skips the check of the page
Status: Fixed
Task: T-02 · Test case: TC-79 (extra check), TC-77 (step 4)
Severity: Minor
Found: 2026-12-29, T-19, by the all-endpoints test

## Steps to reproduce
1. On the Docker instance (Production), sign in and send a `PUT` with a valid antiforgery token to a development page, or to `/users` or `/assets/{number}/edit` as an administrator.

## Expected / Actual
- **Expected:** 404 for the development pages, and 405 for the others.
- **Actual:** the two development pages open for any signed-in user. `/users` and the edit page end in the general error page (500). Other pages open without their data.

Permissions are not affected: guests are sent to sign-in and viewers are refused as usual (TC-77). Nothing is read or changed. The development pages hold only component samples.

**Cause:** Razor Pages draws the page when it has no action for the method. The "Development only" check is inside `OnGet`, so it does not run.

## Proposed fix
- Refuse a method for which a page has no action with 405: one page filter, registered in `src/GeoAssets.Web/Program.cs`.
- Do not register `Features/Dev/*` outside Development, instead of a check inside each page.
- Then remove the limit to GET and HEAD in `AllEndpointsTests`, and the two entries of its development list.

## Fix
`Shared/Security/RequestRules.cs`: a method that a page has no action for gives 405. Outside Development the pages in `Features/Dev` have no address at all (`Program.cs`), so the check inside each page is gone. The limit and the list in `AllEndpointsTests` are removed.

## Verification
TC-79 step 11, TC-77 step 4 and TC-05, run 2026-12-29. The new tests failed before the fix.
