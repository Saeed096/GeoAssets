# TC-24 — The security log, without passwords
Criteria: F-13.AC-01 (partial), F-13.AC-07, F-13.AC-08, F-13.AC-09 · Task: T-07 · Kind: Automated (`SecurityLogTests`, trait `TC=TC-24`)
Languages / devices: AR + EN (error page)

Why partial: the passwords an administrator sets come in T-08.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-24"`; Docker must be running).
1. Sign-in success and failure, refused actions and sign-out are logged as JSON, with Saudi time and the username. No password is in any log line.
2. A name that matches no account is not written, because it may be a password typed in the wrong box.
3. A limited sign-in and a session ended by an account change are logged.
4. An unexpected error shows a general page without details, also to a guest, and is logged.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 00c3840 + T-07 working tree · all steps; full suite, 215 of 215 pass | Pass | — |
