# BUG-11 — An unknown address shows the browser's own error page
Status: Fixed
Task: T-02 · Test case: TC-71 (step 1) · Criteria: F-12.AC-01, F-12.AC-08 (AX-6)
Severity: Minor
Found: 2026-12-29, cf2df09, Edge (Chromium)

## Steps to reproduce
1. Sign in.
2. Open an address that does not exist, for example `/nothing-here`.

## Expected / Actual
- **Expected:** a page of the system, in the user's language, that says the page was not found and leads back.
- **Actual:** the server answers 404 with an empty body. The browser then shows its own page, "HTTP ERROR 404", in the browser's language, with 10 px text and no way back into the system. At 640 × 400 it scrolls sideways.

An unknown **asset** number is not affected: `/assets/99999999` shows the system's own "not found" page.

## Proposed fix
Show a small not-found page for empty 404 answers of page requests, for example with `UseStatusCodePagesWithReExecute` in `Program.cs` and a page next to `Features/Error.cshtml`. The JSON, photo and map addresses must keep their empty answers. `interfaces.md` lists no such page and it has no prototype, so its text and look need the user's approval.

## Fix
The same problem as [BUG-03](BUG-03-no-page-for-unknown-address.md), found by T-17 at the same time and fixed there.

## Verification
2026-12-29: `/nothing-here` shows the page of the system in Arabic and in English, with a way home. Automated: `BilingualScreensTests`.
