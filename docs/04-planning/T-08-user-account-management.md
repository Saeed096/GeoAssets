# T-08 — User-account management
Status: Done (2026-12-29) · Notes: [T-08 implementation](../05-implementation/T-08-user-account-management.md) · Tests: TC-26 to TC-29
Features: F-02
Decisions: D-015
Size: M · Week 3 · Depends on: T-07

## What
Build the users list, create, edit, role change, deactivate and reactivate, and password reset, from the `users.html` and `user-form.html` prototypes. Enforce BR-14 to BR-19, including:
- BR-15: the last active administrator cannot be removed. Use a transaction that locks the administrator rows.
- BR-16: no change to your own role or state.

## Recommended approach and why
- **Approach.** One vertical slice per user action (create, edit, activate, deactivate, reset password). The shared administrator guard for BR-15 and BR-16 sits in `Shared/`, because several slices need it. Write a failing test for each rule (BR-14..BR-19) before the code.
- **Why it suits the business.**
  - Losing the last administrator locks the organization out of its own register.
  - The client set these rules precisely in round 2 (Q-31), so they are checked by tests, not by eye.
- **Locking for BR-15.** It prevents two administrators from demoting each other at the same moment and leaving none.
- **Rejected alternative.** Hiding the buttons only. That fails F-01's "direct attempt is refused".

## Done when
- [ ] All F-02 acceptance criteria pass, including the language and AX criteria. **Open:** AC-16 needs a person with a real phone and real zoom (T-18). The other 15 criteria pass.
- [x] Tests:
  - BR-15 holds under two simultaneous requests;
  - BR-16 is refused even by a direct request;
  - a password reset changes the security stamp and ends the user's sessions.
