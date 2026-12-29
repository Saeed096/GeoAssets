# TC-22 — A clean start creates one administrator, who must change the password
Criteria: F-01.AC-07 · Task: T-07 · Kind: Automated (`FirstAdministratorTests`, trait `TC=TC-22`)
Languages / devices: AR + EN · not device-dependent

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-22"`; Docker must be running).
1. A start without an administrator creates exactly one, from the setup name and password file. A second start creates nothing.
2. Without a usable file the app starts, nobody is created, and the log says why.
3. Synthetic administrators do not count as an administrator.
4. A viewer who already has the setup name is not changed.
5. After the first sign-in, every address leads to the new-password page until a new password is saved.
6. A password that is empty, too short, not repeated correctly, or the same as the old one is refused with the reason.
7. A user without a one-time password cannot use that page (FP-21 stays out of scope).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 00c3840 + T-07 working tree · all steps; full suite, 215 of 215 pass | Pass | — |
