# BUG-03 — An unknown address or an expired form shows the browser's own error page
Status: Open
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

## Proposed fix
Not done here (T-17 only records).
- `Program.cs`: `UseStatusCodePagesWithReExecute` for page requests only. The answers of `/api/*`, photos and the basemap must stay as they are.
- A page for 404 and 400 built like the existing `/Error` page, with texts in both `SharedResource` files. It is a new screen state, so it needs the user's approval.

## Verification
TC-67 step 5 again after the fix.
