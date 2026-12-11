# F-09 — Asset list, search and filters / قائمة الأصول والبحث والتصفية
Status: Agreed
Source: Business goal — officials reach asset data easily ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§6 process 8](../01-business-analysis/analysis.md#6-main-processes))
Priority: Must
Rules: [BR-5, BR-6, BR-11, BR-13](../01-business-analysis/analysis.md#7-business-rules)
Questions: Q-17, Q-21, Q-29, Q-32 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator, Viewer

## Description
All users see a list of active assets. They can search by asset number or name, and filter by category, status and registration-date range. Search and filters work together, and their result drives both the list and the map.

## Acceptance criteria
### List
- [ ] The list shows active assets only, with number, name, category, status and registration date (DD/MM/YYYY) (BR-5, BR-13).
- [ ] "Out of service" assets are included (BR-6).
- [ ] The list shows how many assets match, and handles 10,000 assets without becoming unusable (for example by pages).
- [ ] Selecting an asset opens its details (F-08).

### Search and filters
- [ ] Search by asset number finds the asset with that number.
- [ ] Search by name finds assets whose name contains the search text, in Arabic or English.
- [ ] Filter by category (one or more), status (one or more) and registration-date range (from / to, inclusive).
- [ ] Search and all filters combine (an asset must match all of them).
- [ ] The same result applies to the list and the map (BR-11).
- [ ] Filters can be cleared in one action, returning to all active assets.
- [ ] A search with no result shows a clear "no assets found" message.
- [ ] Search and filtering complete within 2 seconds with 10,000 assets (verified in F-14).

### Language (BR-21, BR-22)
- [ ] All labels, column titles, filter names, status and category names and messages appear in the current interface language, with right-to-left / left-to-right layout. Dates are entered and shown as Gregorian DD/MM/YYYY in both languages.

### Accessibility
- [ ] AX-4, AX-5: search, every filter, the date range, clearing filters, moving through the list and opening an asset work with the keyboard only, with visible focus.
- [ ] AX-6: search and filter fields have visible labels. The result count and "no results" message are clear text.
- [ ] AX-3: status in the list is shown as a text label (with any colour as an extra).
- [ ] AX-1, AX-2, AX-7: readable text, adequate contrast, usable when zoomed to 200 %.

## Out of scope
Export (FP-11). Filter by administrative area (FP-10).
