# BUG-22 — A null character in a text field gives the general error page
Status: Fixed
Task: T-12 · Test case: TC-79 (step 9)
Severity: Minor
Found: 2026-12-29, T-19

## Steps to reproduce
1. Send a form with a null character inside a text field, as multipart form data. A browser does not do this by itself.

## Expected / Actual
- **Expected:** the form again with a message, or 400.
- **Actual:** 500 with the general error page, and an error with its full trace in the log. Seen for the name and notes of an asset, the category names, a new username, and the username at sign-in, which is open to guests. Nothing is saved and no detail is shown.

**Cause:** PostgreSQL refuses this character in a text. The search already replaces it (`Shared/Data/AssetFilter.cs`); the forms do not. The same form sent url-encoded is refused earlier with 400.

**Why it matters:** wrong input looks like a system fault, and a guest can fill the log with errors.

## Proposed fix
One rule for all forms instead of one per field: refuse a posted form value with this character with 400, in one middleware or page filter registered in `src/GeoAssets.Web/Program.cs`. Add a test for the sign-in page and one form.

## Fix
`Shared/Security/RequestRules.cs`, one filter for all Razor pages: a form value with a null character gives 400 and the page "The form could not be sent".

## Verification
TC-79 step 9, run 2026-12-29: an automated test for sign-in, a category and an asset. It failed before the fix.
