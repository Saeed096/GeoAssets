# BUG-21 — A copy of the session cookie still works after sign-out
Status: Fixed
Task: T-07 · Test case: TC-80 (step 6) · Decision: D-015, [D-037](../decisions/D-037-sign-out-ends-all-sessions.md)
Severity: Major (a part of F-13.AC-04). It needs a copy of the cookie, which scripts cannot read and which travels only over HTTPS.
Found: 2026-12-29, T-19

## Steps to reproduce
1. Sign in and keep a copy of the session cookie.
2. Sign out in the browser. The browser itself is signed out correctly.
3. Send a page request with the copy.

## Expected / Actual
- **Expected:** the session is over (F-13.AC-04: it ends "on sign-out").
- **Actual:** the page opens, and the answer renews the cookie. The T-07 notes say that a copy works until its 30 minutes end. In fact each page renews it, so it lasts as long as it is used. Deactivating the user, a new role or a password reset does end it.

**Cause:** the session is only in the cookie. The server compares the account's security stamp, and sign-out does not change it.

## Options
The user chose option A on 2026-12-29 (D-037).

| Option | Effect |
|---|---|
| **A. Sign-out changes the security stamp (chosen)** | Smallest change: `Shared/Security/SessionEndpoints.cs` and a test. Sign-out then ends the user's sessions on all devices. |
| B. A table of sessions | Ends exactly one session. A new table, a migration and a write at each sign-in. |
| C. A longest session time, for example 12 hours | Limits a copy but does not end it at sign-out. Can be added to A. |

Only the sign-out button changes the stamp. `/session-ended` stays as it is, so a forgotten tab does not end the work on another device.

## Fix
`POST /sign-out` in `Shared/Security/SessionEndpoints.cs` gives the account a new security stamp before it deletes the cookie. The check at every request then refuses all older sessions of that user.

A side effect: the limit on failed sign-ins is tied to the stamp (`SignInHandler.cs`), so a sign-out also clears the count for that username. Only a signed-in user can do that, and the limit per address stays.

## Verification
TC-21 steps 8 and 9, and TC-80 step 6, run 2026-12-29. The two tests of step 8 failed before the fix.
