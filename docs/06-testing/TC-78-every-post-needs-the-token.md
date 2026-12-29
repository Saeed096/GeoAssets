# TC-78 — Every post needs the antiforgery token
Criteria: F-13.AC-02 (partial) · Task: T-19 · Kind: Automated (`AllEndpointsTests`, trait `TC=TC-78`)
Languages / devices: not language-dependent

Why partial: the token shows that the request comes from our own page. Who may send it is TC-77.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-78"`; Docker must be running). The addresses come from the running app.
1. An administrator posts to every address without the token. The answer is 400. The sign-in page opens again instead (T-07).
2. Nothing changed, and the administrator is still signed in.
3. The same requests with the token are not answered with 400, so the missing token was the reason.

`/Error` and `/health` are left out: they answer a post but have no action.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 + T-19 working tree · all steps | Pass | — |
| 2026-12-29 | Control: the delete of a category without its token check · the test fails, as it must | Pass | — |
