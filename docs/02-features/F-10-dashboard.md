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
- [ ] The dashboard shows the total number of active assets.
- [ ] It shows the number of active assets in each category, including categories with zero.
- [ ] It shows the number of active assets in each of the three statuses, including "Out of service" (BR-6).
- [ ] Deleted assets are never counted (BR-5, BR-10).
- [ ] The counts match the asset list with no filter applied (total, per category, per status).
- [ ] After an asset is added, edited or deleted, the dashboard shows updated counts the next time it is opened or refreshed.
- [ ] The dashboard opens within 3 seconds with 10,000 assets (verified in F-14).

### Language (BR-21, BR-22)
- [ ] Titles, category and status names and numbers are shown in the current interface language, with right-to-left / left-to-right layout.

### Accessibility
- [ ] AX-3: if counts are shown as a chart, each value also has a text label and number; status is never told apart by colour alone.
- [ ] AX-4, AX-5: all dashboard content can be reached with the keyboard, with visible focus.
- [ ] AX-1, AX-2, AX-7: readable text and numbers, adequate contrast, usable when zoomed to 200 %.

## Out of scope
Trends, history, export, extra reports (FP-11). Breakdown by area (FP-10). Public summary counts (FP-17).
