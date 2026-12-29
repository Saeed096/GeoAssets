# BUG-03 — An unknown address or an expired form shows the browser's own error page
Status: Fixed (2026-12-29)
Task: T-02 · Test case: TC-67 (step 5) · Decision: D-014
Severity: Major
Found: 2026-12-29, while walking through the edge states (T-17)

## Steps to reproduce
1. Sign in, with Arabic chosen.
2. Open `/no-such-page`, or `/assets/abc`, or, as an administrator, `/users/999999/edit`.
3. Or open a form, let its antiforgery token become invalid, and save. (In the test the token was changed by script.)

## Expected / Actual
- **Expected (F-11.AC-05, BR-22):** a page of the system, in the chosen language, that says what happened and leads back.
- **Actual:** the answer is 404 (400 for the form) with an empty body, so the browser shows its own page, "This localhost page can't be found". It follows the language of the browser, not of the system, and has no language switch and no way back.

**Why it matters:** it is the one place found in the walk where an Arabic user gets text that is not from the system. A form that was open too long is a normal case, not only a typing error in the address.

`/assets/999999` and `/categories/999999/edit` are not affected: they have their own messages in both languages.

## Fix
An answer with an error status and no text is now shown with the existing `/Error` page, in the chosen language, with the language switch and a way home. There are texts for an address that does not exist (404, 405) and for a refused form (400). The status code stays the same. The language switch returns to the address that was asked; if that address only takes posts, it goes to the home page.

Only requests for a page get this. Scripts, photos and map files still get the plain status. No new address is open without sign-in.

Files: `Program.cs`, `Features/Error.cshtml`, `Shared/Layout/_LanguageForm.cshtml`, `Shared/Security/SessionEvents.cs`, both `SharedResource` files. The user asked for the fix on 2026-12-29.

## Verification
2026-12-29: TC-67 step 5 passes in both languages. Automated: `BilingualScreensTests`.
