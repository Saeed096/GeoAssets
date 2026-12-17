# F-01 — Sign-in and role-based access / تسجيل الدخول والصلاحيات حسب الدور
Status: Agreed
Source: Business goal — a unified, reliable asset register reachable only by authorized staff ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§4](../01-business-analysis/analysis.md#4-stakeholders-and-roles))
Priority: Must
Rules: [BR-1, BR-17, BR-18, BR-20](../01-business-analysis/analysis.md#7-business-rules)
Questions: Q-04, Q-16, Q-17, Q-31 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator, Viewer

## Description
Every user signs in with a username and password before seeing anything. The system knows two roles. Administrators can do everything in scope. Viewers are read-only. There is no public access and no self-registration. The first administrator account is provided when the system is set up (the method is an engineering decision).

## Acceptance criteria
### Sign-in
- [ ] **AC-01** No screen or asset data can be reached without signing in. An unsigned user who opens any address is sent to the sign-in screen.
- [ ] **AC-02** A user signs in with username and password. The username matches regardless of letter case; the password is case-sensitive (BR-17).
- [ ] **AC-03** A wrong username or password shows one general message that does not say which of the two was wrong.
- [ ] **AC-04** A deactivated user cannot sign in and sees a clear message (BR-18).
- [ ] **AC-05** A signed-in user can sign out from any screen. After signing out, protected screens are no longer reachable without signing in again.
- [ ] **AC-06** There is no self-registration screen and no public page showing asset data.
- [ ] **AC-07** After setup, one active administrator account exists and can sign in (BR-20).

### Permissions (BR-1)
- [ ] **AC-08** An administrator can reach every function in scope: assets (add, edit, delete), categories, user accounts, map, list, search, filters, dashboard.
- [ ] **AC-09** A viewer can reach the map, asset list, asset details, search, filters and dashboard only.
- [ ] **AC-10** A viewer sees no add, edit or delete controls, and no category or user-management screens.
- [ ] **AC-11** A viewer who tries a forbidden action directly (for example by typing an address or sending a request) is refused, and nothing changes.
- [ ] **AC-12** If a user is deactivated or their role changes, this takes effect from their next protected request, without waiting for them to sign out (BR-18).

### Language (BR-21, BR-22)
- [ ] **AC-13** The sign-in screen opens in Arabic on first use, and in the language last chosen on that device afterwards. The language can be switched on the sign-in screen itself.
- [ ] **AC-14** Every label, message and error on the sign-in screen exists in Arabic and English. Arabic is shown right-to-left, English left-to-right.

### Accessibility
- [ ] **AC-15** AX-4: sign-in and sign-out can be done with the keyboard only (move between fields, submit with Enter).
- [ ] **AC-16** AX-5: the focused field or button is clearly visible.
- [ ] **AC-17** AX-6: the username and password fields have visible labels. Error messages are clear text placed near the form, not colour alone.
- [ ] **AC-18** AX-1, AX-2, AX-7: text is readable, contrast is adequate, and the screen stays usable when zoomed to 200 %.

## Out of scope
Nafath or other external identity (FP-14). Self-service password recovery and self password change (FP-21).

## History
- 2026-12-17 — Criterion IDs F-01.AC-01 to F-01.AC-18 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
