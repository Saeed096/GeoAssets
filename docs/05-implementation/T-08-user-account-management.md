# T-08 implementation notes — User-account management
Task: [T-08](../04-planning/T-08-user-account-management.md) · Features: F-02, F-01 · Decisions: D-015, D-017, D-020 (no new decision)
Date: 2026-12-29 · Tests: TC-26 to TC-29

## What was built
| Item | Where | Serves |
|---|---|---|
| Users list, 25 per page, ordered by name | `Features/Users/List.cshtml` | F-02.AC-01, AC-10, AC-15 |
| Create and edit forms | `Features/Users/Create.cshtml`, `Edit.cshtml` | F-02.AC-02 to AC-04 |
| Deactivate, reactivate, reset password (POST only, behind dialogs) | `Features/Users/UserActions.cs` | F-02.AC-05, AC-06 |
| The one way to change an existing account: BR-15 to BR-18 | `Shared/Security/AccountChanges.cs` | F-02.AC-03, AC-07 to AC-09 |
| Account events 1111 to 1113 in the security log | `Shared/Security/SecurityLog.cs` | F-13.AC-08 |
| Message shown once after a save (encrypted cookie, TempData) | `Features/Users/UserMessages.cs` | AX-6 |

## How BR-15 holds
A change runs in one transaction that locks every administrator row and the account itself, always in the same order. A second request waits, then sees the result of the first. Without the lock, the test ends with no administrator at all (TC-27).

## Choices made inside the decisions (no new D-xxx needed)
- **Test administrators do not count for BR-15.** At least one active administrator whose name does not start with `synthetic-` must remain. Loading the test data again without a password deactivates all test accounts, which would leave nobody. Effect: a test administrator cannot remove the last real one, and test administrators can always be deactivated while a real one is active.
- **Names that start with `synthetic-` are refused** on create and rename. The test data command would overwrite such an account, and BR-15 would not count it.
- **A reset sets a normal password, not a one-time one.** D-017 limits the forced change to the first setup and `recover`. A reset also clears a one-time password that is still open.
- **You cannot reset your own password** (F-02.AC-06 says "any other user"; FP-21).
- **A rename does not end the session.** The per-request check puts the new name in the session, so the header and the log are right at the next request.
- **Reactivation also changes the security stamp**, so an old session never comes back.
- **The form after a refusal** keeps the name, role and state, never the password.

## New screen states (approved by the user, 2026-12-29)
They had no prototype. Built from NDS components and added to `docs/03-design/ui/components.html`.
- the confirmation dialogs for deactivation and reactivation;
- the success message, and the "own account" refusal.

## Deviations from the plan
- One endpoint file holds activate, deactivate and reset, not one slice each. They are a few lines each, and the rules are in `AccountChanges`.
- The page links use the NDS "Links" variant. The prototype shows buttons, which need a script.

## Verification (2026-12-29)
- Full test suite: 270 of 270 pass (215 before this task). The new tests were written first and failed before the code.
- Browser: TC-29.

## Follow-ups for later tasks (not done here)
- **T-09, T-12, T-14, T-15:** repeat TC-28 for their own pages. F-01.AC-10 and AC-11 stay partial until then.
- **T-18:** real phone, real zoom, contrast and screen reader (F-02.AC-16). On a phone the actions column is reached by scrolling the table sideways.
- **T-21:** the runbook should advise two real active administrators (D-017).
