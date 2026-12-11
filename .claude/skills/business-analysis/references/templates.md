# File templates

Origin tags used across files: `[client]`, `[client, round n]`, `[research: S-n]`, `[assumption: A-xx]`.

## analysis.md
```markdown
# Business Analysis — <client / business name>
Last updated: YYYY-MM-DD (round n)
Source: sources/brief-YYYY-MM-DD.md

## 1. Business in one paragraph
## 2. Problem and goals
- Problem:
- Goals / success measures:
## 3. Scope
- In scope (POC):
- Out of scope:
- Long-term vision (if stated):
## 4. Stakeholders and roles
| Role | Who | Interest / responsibility | Origin |
## 5. Core entities and lifecycle
## 6. Main processes
(step-by-step per process; who does what, exceptions)
## 7. Business rules
## 8. Volumes, locations, timing
## 9. Constraints (budget, time, policy, stated preferences)
## 10. Regulation and compliance (see domain-primer)
## 11. Open points
Summary of open P1/P2 questions → question-log.md
## 12. Candidate feature areas (input for phase 02, not features)
```

## domain-primer.md
```markdown
# Domain Primer — <domain>, <region>
Last updated: YYYY-MM-DD

## Overview
## How the business typically works
## Key actors
## Regulation and standards
## Common risks and failure points
## What this means for our client (differences from the brief → see G-xx)
## Sources
| ID | Title | Publisher | URL | Accessed | Reliability |
```

## gap-register.md
```markdown
# Gap Register

| ID | Type | Area | Description | Evidence | Impact | Leads to | Status |
|---|---|---|---|---|---|---|---|
| G-01 | Missing | Data | ... | brief §2 / [S-3] | High | Q-01, A-01 | Open |
```
Status: Open / Resolved by Q-xx / Accepted risk / Withdrawn.

## question-log.md
```markdown
# Question Log

## P1 — blocks scope
### Q-01 — <short title>
- **Question:** ...
- **Why we ask:** ... (G-xx, [S-n])
- **What depends on it:** ...
- **Default if unanswered:** ... (A-xx)
- **Type:** Clarify | Unasked
- **Status:** Open (round 1)
- **Answer:** — 

## P2 — changes a feature's shape
## P3 — detail
```

## assumptions.md
```markdown
# Assumptions

| ID | Assumption | Basis | Linked | Status |
|---|---|---|---|---|
| A-01 | ... | default for Q-01 / [S-2] (low-confidence) / inferred from brief | Q-01, G-01 | Open |
```
Status: Open / Confirmed (round n) / Rejected (round n): <what is true> / Accepted by user (date).

## glossary.md
```markdown
# Glossary

| Term | Meaning | Client's usage / synonyms | Source |
|---|---|---|---|
| ... | ... | ... | [client] / [S-n] |
```

## future-proposals.md
```markdown
# Future Proposals

None of these is a requirement until the client approves it (then it becomes an F-xx in phase 02).

| ID | Proposal | Benefit for the business | Suggested priority | Size | Impact on the current product | Source | Status |
|---|---|---|---|---|---|---|---|
| FP-01 | ... | ... | High / Medium / Low | S / M / L | ... | Q-xx / G-xx / [S-n] / Unasked | Proposed |
```
Status: Proposed / Approved by client (round n) → F-xx / Rejected (round n) / Withdrawn.
