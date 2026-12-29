# TC-21 — The session ends after 30 minutes without activity
Criteria: F-13.AC-04 · Task: T-07 · Kind: Automated (`SessionTests`, trait `TC=TC-21`)
Languages / devices: not language-dependent (the warning is in TC-25)

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-21"`; Docker must be running).
1. The session ends after 30 minutes without a page. Every page starts the 30 minutes again.
2. "Stay signed in" renews it, only with the antiforgery token, and not after it has ended.
3. Background data does not renew it, and keeps its browser cache.
4. Signed-in pages load the warning with 30 and 5 minutes. Guest pages do not.
5. The session-ended page closes a session that is still open.
6. The cookie is `Secure`, `HttpOnly`, `SameSite=Strict`, has no end date and holds nothing readable.
7. A new container with the same keys folder keeps the sessions. Without it, they end.
8. After sign-out a copy of the cookie is refused, and so are the other devices of the same user. Other users stay signed in, and the user can sign in again (D-037, BUG-21).
9. The end after 30 minutes in one browser leaves the other devices signed in.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 00c3840 + T-07 working tree · all steps; full suite, 215 of 215 pass | Pass | — |
| 2026-12-29 | b3eba40 + BUG-21 fix · all steps, 8 and 9 are new; full suite, 602 of 602 pass | Pass | BUG-21 |
