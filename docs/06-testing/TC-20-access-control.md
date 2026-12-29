# TC-20 — Deny by default, roles, and changes at the next request
Criteria: F-01.AC-01, F-01.AC-06, F-01.AC-09 (partial), F-01.AC-11 (partial), F-01.AC-12, F-13.AC-02 (partial), F-13.AC-12, F-13.AC-13 · Task: T-07 · Kind: Automated (`AccessControlTests`, trait `TC=TC-20`)
Languages / devices: AR + EN · not device-dependent

Why partial: no real administrator page exists before T-08. The refusal is proved with a Development page that the test locks with the `Admin` policy. Each later task repeats it for its own pages.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-20"`; Docker must be running).
1. A guest is sent to sign-in from any address, also an unknown one, and returns to it afterwards.
2. A script request gets 401 or 403, not a page.
3. The test reads every address of the app. Only sign-in, language, session-ended and the error page are open, and every other one names a policy. A new address that is forgotten fails this test.
4. Style files open without sign-in.
5. A viewer is refused on an administrator page, by address and by a direct post. An administrator is not.
6. The access-denied and session-ended pages say what to do next, in both languages.
7. Deactivating a user, changing the role, or changing the security stamp ends the session at the next request.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 00c3840 + T-07 working tree · all steps; full suite, 215 of 215 pass | Pass | — |
