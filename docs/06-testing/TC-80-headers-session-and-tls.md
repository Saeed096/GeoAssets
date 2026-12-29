# TC-80 — Security headers, cookies, session end, sign-in limit and TLS
Criteria: F-13.AC-03, F-13.AC-04, F-13.AC-05, F-13.AC-06 (partial) · Task: T-19 · Kind: Manual (a script against the Docker instance); steps 5 and 8 also automated (`HardeningTests`, trait `TC=TC-80`)
Languages / devices: not device-dependent

Partial for F-13.AC-06: the headers are the second layer; the checks of the input are in TC-79.

## Steps and expected result
Production settings, over HTTPS, on a local instance.
1. HTTP is redirected to HTTPS. TLS 1.2 and 1.3 work, 1.0 and 1.1 are refused.
2. HSTS is sent for one year. The framework leaves it out for `localhost` on purpose, so it is checked with another host name.
3. The session cookie is `__Host-`, `Secure`, `HttpOnly`, `SameSite=Strict`. The antiforgery cookie is `Secure`, `HttpOnly`, `SameSite=Strict`.
4. Pages with user data are not kept by the browser (`no-store`).
5. Pages send `Content-Security-Policy` with `frame-ancestors`, `X-Content-Type-Options` and `Referrer-Policy`.
6. After sign-out the session is over, also for a copy of its cookie.
7. After 5 wrong passwords the username is limited (429), also for the right password.
8. The redirect to HTTPS leads only to a name or address of the system: `localhost`, `127.0.0.1` and those in `GEOASSETS_HOST`. Any other name gets 400 and no redirect (D-042).

The end after 30 minutes without activity is proved by TC-21.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · Docker, Production · steps 1 to 4 and 7 | Pass | — |
| 2026-12-29 | cf2df09 · step 5: none of these headers on the pages; only the photo has `nosniff`, and only the first page of a guest has `X-Frame-Options` | Fail | BUG-20 |
| 2026-12-29 | cf2df09 · step 6: ends in the browser itself; a copy of the cookie still opens pages and is renewed | Fail | BUG-21 |
| 2026-12-29 | cf2df09 · step 8: the redirect repeats any host name of the request | Fail | BUG-24 |
| 2026-12-29 | b3eba40 + BUG-21 fix · Docker, Production · steps 6 and 7: the copy and a second device go to sign-in, another user stays signed in | Pass | BUG-21 (fixed) |
| 2026-12-29 | Steps 5 and 8 were not run again: their bugs are open | Fail | BUG-20, BUG-24 |
| 2026-12-29 | 820c44f + fixes · step 5: `HardeningTests`, and all screens in Edge in Arabic and English on Docker (Development, HTTP): no policy violation | Pass | BUG-20 (fixed) |
| 2026-12-29 | Step 8 was not run again: the fix is put off to T-21 | Fail | BUG-24 |
| 2026-12-29 | Step 8: the fix is prepared on the branch of T-21 and not run yet | Fail | BUG-24 |
| 2026-12-29 | d97ce73 · Ubuntu 24.04.5 (WSL), Docker 29.10.2, Production · step 8: own names get 307 to themselves, another name gets 400 without a redirect, over HTTP and HTTPS. `HardeningTests` failed before the fix and passes with it | Pass | BUG-24 (fixed) |
