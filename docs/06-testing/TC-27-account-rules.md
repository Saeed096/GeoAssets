# TC-27 — The account rules hold on the server (BR-14 to BR-19)
Criteria: F-02.AC-05, F-02.AC-06, F-02.AC-07, F-02.AC-08, F-02.AC-09, F-01.AC-12, F-13.AC-01 (partial), F-13.AC-08 (partial) · Task: T-08 · Kind: Automated (`AccountRulesTests`, trait `TC=TC-27`)
Languages / devices: AR (the English texts are in TC-26) · not device-dependent

Why partial: for F-13, this proves the account changes only. TC-24 proves sign-in and refusals.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-27"`; Docker must be running). Each test has its own database, because BR-15 depends on every administrator in it.
1. BR-14: an account is deactivated and reactivated. A deactivated user cannot sign in. There is no delete address.
2. BR-16: direct requests to deactivate your own account, change your own role, or reset your own password are refused with a message, and nothing changes. The controls are disabled. Your own name can change.
3. BR-15: a test administrator (`synthetic-`) cannot deactivate or demote the last real active administrator, from the list or from the form.
4. BR-15: two administrators who deactivate or demote each other at the same moment leave exactly one active administrator. Eight rounds for each action.
5. BR-18: a deactivation, a role change or a password reset changes the security stamp, and the user's open session ends at the next request. Reactivating does not bring it back.
6. BR-19: a reset replaces the password, and the page never shows it. A one-time password (D-017) is replaced too, and no change is asked for at sign-in.
7. A password that breaks the 8 to 128 character rule opens the dialog again with the reason. Nothing changes.
8. An account that does not exist gives 404.
9. The log holds who changed which account and what, and each refusal. No password is in any line.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 9123d10 + T-08 working tree, with the row lock removed on purpose · step 4 fails with 0 administrators left, so it does test the lock | Fail (expected) | — |
| 2026-12-29 | 9123d10 + T-08 working tree · all steps; full suite, 270 of 270 pass | Pass | — |
