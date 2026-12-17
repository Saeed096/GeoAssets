# F-02 — User-account management / إدارة حسابات المستخدمين
Status: Agreed
Source: Business goal — only authorized staff use the register, managed by the organization itself ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§4](../01-business-analysis/analysis.md#4-stakeholders-and-roles), [§5 User account](../01-business-analysis/analysis.md#5-core-entities-and-lifecycle))
Priority: Must
Rules: [BR-1, BR-14, BR-15, BR-16, BR-17, BR-18, BR-19](../01-business-analysis/analysis.md#7-business-rules)
Questions: Q-16, Q-31, Q-32 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator only

## Description
Administrators manage user accounts: create users of either role, edit their data, change their role, deactivate and reactivate them, and reset their passwords. Accounts are never permanently deleted. The initial size is 50 accounts.

## Acceptance criteria
### Functions
- [ ] **AC-01** An administrator sees a list of all user accounts with username, role and active/deactivated state.
- [ ] **AC-02** An administrator can create an account with username, password and role (Administrator or Viewer). The new account is active.
- [ ] **AC-03** A username that already exists, in any letter case, is refused with a clear message (BR-17).
- [ ] **AC-04** An administrator can edit a user's data and change their role.
- [ ] **AC-05** An administrator can deactivate and reactivate an account. There is no permanent-delete function (BR-14).
- [ ] **AC-06** An administrator can set a new password for any other user (BR-19). The password is never displayed after it is saved.
- [ ] **AC-07** An administrator cannot deactivate their own account or change their own role; the controls are unavailable and a direct attempt is refused (BR-16).
- [ ] **AC-08** Any change that would leave no active administrator is refused with a clear message (BR-15).
- [ ] **AC-09** A deactivated user cannot sign in; a deactivation or role change applies from the user's next protected request (BR-18, tested with F-01).
- [ ] **AC-10** The list stays usable with 50 accounts.
- [ ] **AC-11** Viewers cannot reach this screen or its functions (BR-1).

### Language (BR-21, BR-22)
- [ ] **AC-12** All labels, role names, states, buttons, messages and confirmations exist in Arabic and English, with right-to-left / left-to-right layout.

### Accessibility
- [ ] **AC-13** AX-4, AX-5: every function (create, edit, deactivate, reactivate, reset password) works with the keyboard only, with visible focus.
- [ ] **AC-14** AX-6: every field has a visible label. Validation messages say what is wrong and how to fix it, and appear next to the field.
- [ ] **AC-15** AX-3: active and deactivated accounts are told apart by a text label, not colour only.
- [ ] **AC-16** AX-1, AX-2, AX-7: readable text, adequate contrast, usable when zoomed to 200 %.

## Out of scope
Self-service passwords (FP-21). External identity (FP-14). Business audit trail of account changes (FP-05).

## History
- 2026-12-17 — Criterion IDs F-02.AC-01 to F-02.AC-16 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
