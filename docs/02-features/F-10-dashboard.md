# F-10 — Dashboard (three counts) / لوحة المؤشرات
Status: Agreed
Source: Business goal — officials know how many assets exist and what state they are in; accurate indicators ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§6 process 9](../01-business-analysis/analysis.md#6-main-processes))
Priority: Must
Rules: [BR-5, BR-6, BR-10](../01-business-analysis/analysis.md#7-business-rules)
Questions: Q-17, Q-20 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator, Viewer

## Description
All users see a dashboard with three counts: total active assets, active assets by category, and active assets by status.

## Acceptance criteria
- [ ] **AC-01** The dashboard shows the total number of active assets.
- [ ] **AC-02** It shows the number of active assets in each category, including categories with zero.
- [ ] **AC-03** It shows the number of active assets in each of the three statuses, including "Out of service" (BR-6).
- [ ] **AC-04** Deleted assets are never counted (BR-5, BR-10).
- [ ] **AC-05** The counts match the asset list with no filter applied (total, per category, per status).
- [ ] **AC-06** After an asset is added, edited or deleted, the dashboard shows updated counts the next time it is opened or refreshed.
- [ ] **AC-07** The dashboard opens within 3 seconds with 10,000 assets (verified in F-14).

### Language (BR-21, BR-22)
- [ ] **AC-08** Titles, category and status names and numbers are shown in the current interface language, with right-to-left / left-to-right layout.

### Accessibility
- [ ] **AC-09** AX-3: if counts are shown as a chart, each value also has a text label and number; status is never told apart by colour alone.
- [ ] **AC-10** AX-4, AX-5: all dashboard content can be reached with the keyboard, with visible focus.
- [ ] **AC-11** AX-1, AX-2, AX-7: readable text and numbers, adequate contrast, usable when zoomed to 200 %.

## Out of scope
Trends, history, export, extra reports (FP-11). Breakdown by area (FP-10). Public summary counts (FP-17).

## History
- 2026-12-17 — Criterion IDs F-10.AC-01 to F-10.AC-11 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
