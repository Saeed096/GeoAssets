# TC-77 — Every address refuses a guest, and every administrator address refuses a viewer
Criteria: F-13.AC-02 · Task: T-19 · Kind: Automated (`AllEndpointsTests`, trait `TC=TC-77`)
Languages / devices: not language-dependent

The test reads the addresses from the running app (`EndpointDataSource`). Nobody keeps a list of administrator addresses up to date by hand: everything that is not on the short list of open addresses or of addresses for viewers must refuse. TC-20 checks the names of the policies; this test sends the requests.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-77"`; Docker must be running).
1. A guest calls every address that is not open, with every method it answers. A page request goes to sign-in, and a script request gets 401.
2. A viewer with a valid antiforgery token calls every address that is not for viewers. A page request goes to access denied, and a script request gets 403.
3. The administrator addresses found are the 14 of `interfaces.md`. A new address fails here until someone decides who may use it.
4. The development pages are not registered outside Development (since the fix of BUG-23).
5. The asset, category and account that the requests aimed at are unchanged.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 + T-19 working tree · all steps | Pass | — |
| 2026-12-29 | Control: the delete of an asset without its policy, and the users list open to viewers · the test fails, as it must | Pass | — |
| 2026-12-29 | 820c44f + fixes · step 4 changed | Pass | BUG-23 (fixed) |
