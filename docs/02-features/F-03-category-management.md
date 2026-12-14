# F-03 — Category management / إدارة التصنيفات
Status: Agreed
Source: Business goal — know asset counts and distribution by type ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§5 Category](../01-business-analysis/analysis.md#5-core-entities-and-lifecycle))
Priority: Must
Rules: [BR-1, BR-7, BR-8](../01-business-analysis/analysis.md#7-business-rules), BR-23 (rule 10)
Questions: Q-14 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator (manage); all users see category names

## Description
Administrators keep one flat list of asset categories (for example light poles, trees, guidance signs). Each category has an Arabic and an English name. Categories can be added, renamed and deleted; deletion is refused while any asset (active or deleted) uses the category.

## Acceptance criteria
### Functions
- [ ] An administrator sees the list of categories with both names.
- [ ] An administrator can add a category. Arabic name and English name are both mandatory (BR-7).
- [ ] A name that already exists in the same language is refused with a clear message (BR-7). The same text may appear once in each language.
- [ ] An administrator can rename a category. The new names follow the same rules, and assets keep their category.
- [ ] An administrator can delete a category that no asset has ever used.
- [ ] Deleting a category used by any asset, active or deleted, is refused with a clear message (BR-8).
- [ ] Wherever a category is shown (form, list, map details, filters, dashboard), its name appears in the current interface language.
- [ ] Wherever categories are listed (this screen, the asset form choice list, filters), they are sorted alphabetically in the interface language (BR-23, rule 10).
- [ ] Viewers cannot reach this screen or its functions (BR-1).

### Language (BR-21, BR-22)
- [ ] All labels, buttons and messages exist in Arabic and English, with right-to-left / left-to-right layout.

### Accessibility
- [ ] AX-4, AX-5: add, rename and delete work with the keyboard only, with visible focus.
- [ ] AX-6: the two name fields have visible labels that say which language each is in. Errors are clear and placed next to the field.
- [ ] AX-1, AX-2, AX-7: readable text, adequate contrast, usable when zoomed to 200 %.

## Out of scope
Sub-categories and category-specific fields (FP-09). Nearby distance per category (FP-16).

## History
- 2026-12-14 — Changed by [CHG-01](../changes/CHG-01-arabic-search-rules.md) (client answer Q-40, option 1): categories sorted alphabetically in the interface language (BR-23, rule 10).
