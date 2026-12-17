# F-13 — Security good practice and technical logs / ممارسات الأمان الجيدة والسجلات التقنية
Status: Agreed
Source: Constraint — good practice in data protection, application security, users and permissions ([analysis §3](../01-business-analysis/analysis.md#3-scope), [§9](../01-business-analysis/analysis.md#9-constraints), [§10](../01-business-analysis/analysis.md#10-regulation-and-compliance)); supports the "reliable register" goal ([§2](../01-business-analysis/analysis.md#2-problem-and-goals))
Priority: Must
Rules: [BR-1, BR-17, BR-18](../01-business-analysis/analysis.md#7-business-rules)
Questions: Q-08, Q-10, Q-16 ([question-log](../01-business-analysis/question-log.md))
Roles: All users; logs for operators

## Description
The system applies common good practice for application security and data protection, so later formal compliance is not blocked. It keeps technical and security logs. It is not a business audit trail, and no formal compliance is required in this assignment.

## Acceptance criteria
- [ ] **AC-01** Passwords are never stored or shown in readable form, and are never written to logs.
- [ ] **AC-02** Every request for data or actions checks that the user is signed in, active and allowed for that action on the server side, not only by hiding controls (BR-1, BR-18).
- [ ] **AC-03** Repeated failed sign-ins are slowed down or temporarily limited.
- [ ] **AC-04** A signed-in session ends after a period without activity and on sign-out.
- [ ] **AC-05** Traffic between the browser and the system is encrypted.
- [ ] **AC-06** Inputs (text fields, photo files) are checked so that malicious content is not stored or executed; uploaded files are accepted only as JPG or PNG images (BR-9).
- [ ] **AC-07** Error messages shown to users do not reveal internal details.
- [ ] **AC-08** The system keeps technical and security logs: sign-in success and failure, refused actions, and system errors, with time (Saudi Arabia time) and username where known.
- [ ] **AC-09** Logs are not visible in the interface and hold the minimum personal data needed.
- [ ] **AC-10** Only the minimum user data is collected: username, password, role, active state ([go-live considerations](../01-business-analysis/go-live-considerations.md), item 5).
- [ ] **AC-11** Only synthetic data is used; no real government data (Q-08).

### Language (BR-21, BR-22)
- [ ] **AC-12** Security-related messages shown to users (session ended, access refused, too many attempts) exist in Arabic and English, with right-to-left / left-to-right layout.

### Accessibility
- [ ] **AC-13** AX-6: security messages are clear and say what the user can do next.

## Out of scope
Business audit trail and "created/edited by" display (FP-05). Formal compliance (ECC, PDPL, NDMO) — [go-live considerations](../01-business-analysis/go-live-considerations.md). External identity (FP-14).

## History
- 2026-12-17 — Criterion IDs F-13.AC-01 to F-13.AC-13 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
