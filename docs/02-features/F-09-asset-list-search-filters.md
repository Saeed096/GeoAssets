# F-09 — Asset list, search and filters / قائمة الأصول والبحث والتصفية
Status: Agreed
Source: Business goal — officials reach asset data easily ([analysis §2](../01-business-analysis/analysis.md#2-problem-and-goals), [§6 process 8](../01-business-analysis/analysis.md#6-main-processes))
Priority: Must
Rules: [BR-5, BR-6, BR-11, BR-13](../01-business-analysis/analysis.md#7-business-rules), BR-23, BR-24
Questions: Q-17, Q-21, Q-29, Q-32, Q-40, Q-42 ([question-log](../01-business-analysis/question-log.md))
Roles: Administrator, Viewer

## Description
All users see a list of active assets. They can search by asset number or name, and filter by category, status and registration-date range. Search and filters work together, and their result drives both the list and the map.

## Acceptance criteria
### List
- [ ] **AC-01** The list shows active assets only, with number, name, category, status and registration date (DD/MM/YYYY) (BR-5, BR-13).
- [ ] **AC-02** "Out of service" assets are included (BR-6).
- [ ] **AC-03** The list shows how many assets match, and handles 10,000 assets without becoming unusable (for example by pages).
- [ ] **AC-04** With no search text, the list shows the most recently registered assets first (BR-23, rule 9).
- [ ] **AC-05** Selecting an asset opens its details (F-08).

### Search and filters
- [ ] **AC-06** Search by asset number finds the asset with that number, whether typed with digits 0–9 or Arabic-Indic digits ٠–٩ (BR-23, rule 6).
- [ ] **AC-07** Search by name finds assets whose name contains every word of the search text, in any order, with or without other words between them, in Arabic or English (BR-24, rule 1). Examples: «النظم الجغرافية» and «الجغرافية النظم» both find «النظم الإدارية الجغرافية»; «النظم المالية» does not.
- [ ] **AC-08** Name search ignores these differences between the search text and the stored name (BR-23, rules 1–5, 7, 8): alef forms أ إ آ ا; final ة / ه; final ى / ي; diacritics; tatweel; extra spaces at the start, end and between words; English letter case. Examples: «احمد» finds «أحمد», «مدرسه» finds «مَدْرَسَة», "park" finds "King Park".
- [ ] **AC-09** Stored names are shown exactly as typed; the rules apply to matching only (BR-23).
- [ ] **AC-21** «ال» at the start of a search word is ignored when at least three letters remain (BR-24, rule 2). Example: «النظم الجغرافية» finds «نظم جغرافية».
- [ ] **AC-22** With search text, names that contain the whole text as one phrase come first, then the other matches; inside each group, the most recently registered first (BR-24, rule 3). Example: for «النظم الجغرافية», «إدارة النظم الجغرافية» comes before «النظم الإدارية الجغرافية».
- [ ] **AC-10** Filter by category (one or more), status (one or more) and registration-date range (from / to, inclusive). Categories in the filter are sorted alphabetically in the interface language (BR-23, rule 10).
- [ ] **AC-11** Search and all filters combine (an asset must match all of them).
- [ ] **AC-12** The same result applies to the list and the map (BR-11).
- [ ] **AC-13** Filters can be cleared in one action, returning to all active assets.
- [ ] **AC-14** A search with no result shows a clear "no assets found" message, written as a whole sentence in each language (not built by joining translated words).
- [ ] **AC-15** Search and filtering complete within 2 seconds with 10,000 assets (verified in F-14).

### Language (BR-21, BR-22)
- [ ] **AC-16** All labels, column titles, filter names, status and category names and messages appear in the current interface language, with right-to-left / left-to-right layout. Dates are entered and shown as Gregorian DD/MM/YYYY in both languages.

### Accessibility
- [ ] **AC-17** AX-4, AX-5: search, every filter, the date range, clearing filters, moving through the list and opening an asset work with the keyboard only, with visible focus.
- [ ] **AC-18** AX-6: search and filter fields have visible labels. The result count and "no results" message are clear text.
- [ ] **AC-19** AX-3: status in the list is shown as a text label (with any colour as an extra).
- [ ] **AC-20** AX-1, AX-2, AX-7: readable text, adequate contrast, usable when zoomed to 200 %.

## Out of scope
Export (FP-11). Filter by administrative area (FP-10). Name matches on only some of the words, typing mistakes, words with the same meaning, or other forms of a word (FP-23).

## History
- 2026-12-14 — Changed by [CHG-01](../changes/CHG-01-arabic-search-rules.md) (client answer Q-40, option 1): search matching rules, Arabic-Indic digits, list order and category order (BR-23); "no results" message as a whole sentence.
- 2026-12-17 — Criterion IDs F-09.AC-01 to F-09.AC-20 added ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)). Wording and meaning unchanged.
- 2026-12-28 — Changed by [CHG-03](../changes/CHG-03-relevant-search.md) (Q-42, option 2): name search matches by words instead of one connected phrase (AC-07); newest-first order applies without search text (AC-04); new AC-21 («ال») and AC-22 (closest first) (BR-24).
