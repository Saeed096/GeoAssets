# BUG-20 — The pages send no security headers
Status: Fixed
Task: T-01 · Test case: TC-80 (step 5)
Severity: Major (T-19 names this check, and nothing of it is there). The practical risk today is low: see below.
Found: 2026-12-29, T-19

## Steps to reproduce
1. Open any page of the Docker instance and read the headers of the answer.

## Expected / Actual
- **Expected:** `Content-Security-Policy` (with `frame-ancestors`), `X-Content-Type-Options: nosniff` and `Referrer-Policy` on every answer.
- **Actual:** none of them. Only `/photos/{number}` sends `nosniff`. The framework adds `X-Frame-Options` only to the answer that sets the antiforgery cookie, so signed-in pages do not have it.

**Why it matters:** these headers are the second layer. If one text were ever written into a page without encoding, nothing would stop a script in it. Today no such place is known (TC-79), and the `SameSite=Strict` cookie keeps a signed-in page out of a frame on another site.

## Proposed fix
One small middleware in `src/GeoAssets.Web/Program.cs`, before the static files, and an automated test. Start with `default-src 'self'`, `object-src 'none'`, `base-uri 'self'`, `form-action 'self'`, `frame-ancestors 'none'`. To check while fixing:
- the pages and NDS use `style` attributes, so `style-src` needs `'unsafe-inline'`;
- the map may need `worker-src` and `img-src` with `blob:` or `data:`;
- the NDS bundles have not been tried under a policy. Open every screen, with its dialogs and the map, and read the console.

## Fix
`Shared/Security/SecurityHeaders.cs`, first in `Program.cs`: `Content-Security-Policy`, `X-Content-Type-Options: nosniff` and `Referrer-Policy: same-origin` on every answer. Scripts come from the system only, without `unsafe-inline`; styles need it (NDS, the map).

## Verification
TC-80 step 5, run 2026-12-29: an automated test that failed before the fix, and every screen in a browser in Arabic and English, with its dialogs, three maps and a chosen photo: no violation in the console.
