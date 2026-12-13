# D-013 — How the first administrator account is created
Status: Superseded by D-017 (2026-12-13)
Date: 2026-12-13
Related: F-01, F-02, F-13; BR-15, BR-20

## Context
BR-20: the first administrator account is provided when the system is set up, and "the method is an engineering decision". There is no self-registration (F-01). At least one active administrator must always exist (BR-15). Passwords must never be stored or shown in readable form (F-13).

## Options considered
### Option A — Created on first start from setup values (environment variables or a secrets file), only if no administrator exists
- Pros:
  - Fully automatic and repeatable with `docker compose up`.
  - The password never sits in git.
  - Does nothing on later starts.
- Cons:
  - The operator must remove or rotate the setup password after first sign-in, because it stays in the environment.
### Option B — A one-time command-line command (`create-admin`) run by the operator
- Pros:
  - The password is typed once and never stored in configuration.
- Cons:
  - One more manual step on every new copy (A-28: one copy per organization).
  - Easy to forget during a demo setup.
### Option C — A setup page shown in the browser while no administrator exists
- Pros: friendly for the operator.
- Cons:
  - Anyone who reaches the address first becomes administrator.
  - It is a public page, which F-01 forbids.

## Decision
Option A, with one safety rule:
- The account is created only when the `users` table has no administrator.
- The setup password must be changed at first sign-in.

The administrator then sets a new password through user management (F-02). There is no self-service password change (FP-21), so the rule is applied by forcing the admin's own reset screen once.

## Rationale
- **Against B.** Option A is repeatable for every organization's copy and for the test environment (F-14), with no manual step to forget.
- **Against C.** Option C is unsafe and conflicts with F-01.
- **Remaining risk.** The password left in configuration is handled by the forced change at first sign-in.

## Consequences
- **Needs an agreed exception.** The forced first-sign-in change is a narrow exception to "no self password change" (FP-21). It applies to the setup account only, and needs the user's agreement.
  - The alternative is to document "sign in, then create a second administrator and deactivate the setup account". That is weaker, because the setup password stays valid until someone does it.
- **Logging.** Creation of the setup account is logged (F-13).
- **Revisit if:** external identity (FP-14, Nafath or Active Directory) is approved.

## User comment (2026-12-13, before acceptance)
The user said that users changing their own password is normal practice. The client answered in round 2 (Q-31) that it is **not** required, and it is recorded as FP-21. So this record accepts only the forced change for the setup account. A general "change my own password" function becomes a feature only after the client approves FP-21 (CLAUDE.md). The user is asked to raise FP-21 with the client; if approved, a new F-xx and a task are added.
