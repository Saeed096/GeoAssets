# TC-23 — The server command gives an administrator access again
Criteria: F-01.AC-07 (partial), F-13.AC-01 (partial) · Task: T-07 · Kind: Automated (`AccessRecoveryTests`, trait `TC=TC-23`)
Languages / devices: not language-dependent (server command)

Why partial: this is the D-017 way back in. The normal setup is TC-22.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-23"`; Docker must be running).
1. `recover --user <name>` gives a locked-out administrator a one-time password, activates the account, ends its sessions and its sign-in limit. The password is shown once and is not in the log. The recovery is.
2. An unknown name becomes a new administrator.
3. A viewer is refused and not changed.
4. A missing or too long name changes nothing.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 00c3840 + T-07 working tree · all steps; full suite, 215 of 215 pass | Pass | — |
