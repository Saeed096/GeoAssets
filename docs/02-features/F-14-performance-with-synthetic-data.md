# F-14 — Performance check with synthetic data / التحقق من الأداء ببيانات تجريبية
Status: Agreed
Source: Success criterion "performance targets met" ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§8](../01-business-analysis/analysis.md#8-volumes-performance-coverage))
Priority: Must
Rules: performance targets ([analysis §8](../01-business-analysis/analysis.md#8-volumes-performance-coverage)); [BR-12](../01-business-analysis/analysis.md#7-business-rules) for the synthetic data
Questions: Q-02, Q-05, Q-08, Q-15, Q-25, Q-32 ([question-log](../01-business-analysis/question-log.md))
Roles: Project team (verification); results shown to the client

## Description
The system is loaded with 10,000 synthetic assets and 50 user accounts, spread across the Kingdom, categories and statuses, and its speed is measured against the client's targets. Test conditions are documented. Synthetic data is used because no real inventory or government data is required (Q-02, Q-05, Q-08).

## Acceptance criteria
### Synthetic data
- [ ] **AC-01** A repeatable way exists to load 10,000 synthetic active assets and 50 user accounts (both roles).
- [ ] **AC-02** The synthetic assets follow all asset rules (BR-12, BR-3): mandatory fields filled, locations inside the Kingdom, spread across several regions, all categories and all three statuses; some with photos and notes; names in Arabic and in English.
- [ ] **AC-03** The synthetic data is clearly marked as not real.

### Targets (with 10,000 assets)
- [ ] **AC-04** Main pages (sign-in, map, asset list, asset details, dashboard, registration form) open within 3 seconds.
- [ ] **AC-05** Search and filtering complete within 2 seconds, measured for search by number, search by name, each filter and a combination.
- [ ] **AC-06** Each target is measured in Arabic and in English, and on a computer and on a phone browser.

### Records
- [ ] **AC-07** The test conditions, environment, device and connection, and the results per page and per action, are documented (phase 06).
- [ ] **AC-08** Concurrency test scenarios are proposed with reasons during planning (phase 04); no concurrency figure is mandatory.

## Out of scope
Growth targets beyond the initial size (Q-25: none set). Real data import (FP-07).

## History
- 2026-12-17 — Criterion IDs F-14.AC-01 to F-14.AC-08 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
